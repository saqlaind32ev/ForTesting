using UnityEngine;
using TMPro;

/// <summary>
/// GC-optimized CurvedText for Unity 6 / TMP 4.x.
/// - No per-frame allocations (except unavoidable TMP allocations when text/mesh changes)
/// - Safe checks to avoid index exceptions
/// - Rotates quads using manual sin/cos math (no Quaternion.Euler)
/// </summary>
[ExecuteAlways]
[RequireComponent(typeof(TextMeshProUGUI))]
public class CurvedTextTMP_Optimized : MonoBehaviour
{
    [Tooltip("Curve time will be mapped across rect width (first key at 0, last key moved to rect.width).")]
    public AnimationCurve curve = AnimationCurve.Linear(0, 0, 1, 10);

    [Tooltip("Height multiplier applied to curve evaluation.")]
    public float curveMultiplier = 1f;

    private TextMeshProUGUI tmp;
    private RectTransform rect;

    // Snapshot of original TMP mesh (created only when text/mesh changes)
    private TMP_MeshInfo[] cachedMeshInfo;

    // Reusable buffers sized to current character capacity (grow-only)
    private int charCapacity = 0;

    // These arrays are reused every frame (no allocations in LateUpdate)
    private float[] workMidX;     // character mid X
    private float[] workAngleCos; // cos of rotation for each char
    private float[] workAngleSin; // sin of rotation for each char
    private float[] workYOffset;  // y offset for each char

    // Cached last textId so we only recache when TMP changes (TMP provides text change event)
    private int lastTextHash = 0;
    private bool initialized = false;

    void OnEnable()
    {
        tmp = GetComponent<TextMeshProUGUI>();
        rect = GetComponent<RectTransform>();

        // Register TMP dirty callback so we recache when TMP rebuilds
        if (tmp != null)
            tmp.RegisterDirtyVerticesCallback(OnTmpVerticesDirty);

        // Try to force TMP to build immediately (prefer synchronous)
        tmp?.ForceMeshUpdate(true, true);

        // Initial cache if possible
        TryCacheMeshIfReady();
    }

    void OnDisable()
    {
        if (tmp != null)
            tmp.UnregisterDirtyVerticesCallback(OnTmpVerticesDirty);
    }

    void OnTmpVerticesDirty()
    {
        // TMP rebuilt vertices — refresh cache and buffers
        TryCacheMeshIfReady();
    }

    // Attempt to capture an up-to-date snapshot; safe and guarded
    void TryCacheMeshIfReady()
    {
        if (tmp == null) return;

        // Force TMP to ensure textInfo is ready
        tmp.ForceMeshUpdate();

        var ti = tmp.textInfo;
        if (ti == null) return;
        if (ti.meshInfo == null || ti.meshInfo.Length == 0) return;

        // If there are no characters, clear cache
        if (ti.characterCount == 0)
        {
            cachedMeshInfo = null;
            initialized = false;
            return;
        }

        // Copy mesh data (TMP method) - this allocates but only when text/mesh changes
        cachedMeshInfo = ti.CopyMeshInfoVertexData();

        // Ensure our working buffers are large enough (grow only)
        if (ti.characterCount > charCapacity)
        {
            ResizeWorkingBuffers(ti.characterCount);
        }

        // Precompute per-character midX, offsets, angles into our arrays
        PrecomputeCharacterSamples();

        initialized = true;
        // Apply immediately so there's no visible delay
        ApplyCurveInternal();
    }

    void ResizeWorkingBuffers(int requiredChars)
    {
        // Grow to required size; keep existing data (not necessary, but safe)
        charCapacity = requiredChars;
        workMidX = new float[charCapacity];
        workAngleCos = new float[charCapacity];
        workAngleSin = new float[charCapacity];
        workYOffset = new float[charCapacity];
    }

    // Precomputes static values per character (based on snapshot) when text/mesh changes
    void PrecomputeCharacterSamples()
    {
        if (cachedMeshInfo == null || tmp == null) return;
        var ti = tmp.textInfo;
        if (ti == null) return;

        // We'll fill workMidX here; angle/sin/cos/yOffset will be computed per frame in ApplyCurve
        // But compute midX now since it derives from cachedMeshInfo (the unmodified original)
        int charCount = ti.characterCount;

        for (int i = 0; i < charCount; ++i)
        {
            var ch = ti.characterInfo[i];
            if (!ch.isVisible)
            {
                workMidX[i] = float.NaN; // mark invisible
                continue;
            }

            int mat = ch.materialReferenceIndex;
            int vi = ch.vertexIndex;

            // safety checks for cachedMeshInfo boundaries
            if (cachedMeshInfo == null || mat < 0 || mat >= cachedMeshInfo.Length)
            {
                workMidX[i] = float.NaN;
                continue;
            }

            Vector3[] src = cachedMeshInfo[mat].vertices;
            if (src == null || src.Length <= vi + 3)
            {
                workMidX[i] = float.NaN;
                continue;
            }

            // midpoint X from original quad (stable)
            float x0 = src[vi + 0].x;
            float x1 = src[vi + 1].x;
            float x2 = src[vi + 2].x;
            float x3 = src[vi + 3].x;

            workMidX[i] = (x0 + x1 + x2 + x3) * 0.25f;
        }
    }

    // LateUpdate used so TMP has finished its own updates for the frame
    void LateUpdate()
    {
        if (!initialized || tmp == null) return;

        // If text changed (hash) maybe TMP rebuilt without callback — detect and recache
        int curHash = tmp.text.GetHashCode();
        if (curHash != lastTextHash)
        {
            lastTextHash = curHash;
            TryCacheMeshIfReady();
            // note: TryCacheMeshIfReady will call ApplyCurveInternal when it successfully caches
            return;
        }

        ApplyCurveInternal();
    }

    // Core, allocation-free per-frame apply
    void ApplyCurveInternal()
    {
        // Safety
        if (cachedMeshInfo == null || tmp == null) return;
        var ti = tmp.textInfo;
        if (ti == null || ti.characterCount == 0) return;

        int charCount = ti.characterCount;
        float pivotOffset = rect != null ? rect.rect.width * rect.pivot.x : 0f;

        // Precompute last key mapping: ensure curve spans width (small, cheap ops)
        EnsureCurveBounds(); // does not allocate

        // We'll compute y offset and sin/cos for each char using workMidX (no allocations)
        for (int i = 0; i < charCount; ++i)
        {
            float mid = workMidX[i];
            if (float.IsNaN(mid))
            {
                workYOffset[i] = float.NaN;
                workAngleSin[i] = 0f;
                workAngleCos[i] = 1f;
                continue;
            }

            float xInput = pivotOffset + mid;
            // Evaluate curve — AnimationCurve.Evaluate is not allocating here
            float y = curve.Evaluate(xInput) * curveMultiplier;
            workYOffset[i] = y;

            // Estimate derivative with small delta (dx)
            // Use a small dx relative to width but constant; dx is in same units as xInput.
            const float dx = 0.5f; // tuned for stability; tweak if you need smoother rotation
            float yPrev = curve.Evaluate(xInput - dx) * curveMultiplier;
            float yNext = curve.Evaluate(xInput + dx) * curveMultiplier;
            float slope = (yNext - yPrev) / (dx * 2f);

            // angle in radians
            float angleRad = Mathf.Atan(slope);
            workAngleCos[i] = Mathf.Cos(angleRad);
            workAngleSin[i] = Mathf.Sin(angleRad);
        }

        // Now write modified vertex positions back into TMP vertex buffers (dst)
        // No allocations, plain math; update each material submesh when done
        var meshInfoArray = ti.meshInfo;
        int meshInfoLen = meshInfoArray != null ? meshInfoArray.Length : 0;

        // Process each visible character
        for (int i = 0; i < charCount; ++i)
        {
            var ch = ti.characterInfo[i];
            if (!ch.isVisible) continue;

            int mat = ch.materialReferenceIndex;
            int vi = ch.vertexIndex;

            // Safety checks — do not assume arrays exist
            if (cachedMeshInfo == null) continue;
            if (mat < 0 || mat >= cachedMeshInfo.Length) continue;
            if (mat < 0 || mat >= meshInfoLen) continue;

            Vector3[] src = cachedMeshInfo[mat].vertices;
            Vector3[] dst = meshInfoArray[mat].vertices;
            if (src == null || dst == null) continue;
            if (src.Length <= vi + 3 || dst.Length <= vi + 3) continue;

            // Read original verts from cached snapshot (structs -> no GC)
            Vector3 s0 = src[vi + 0];
            Vector3 s1 = src[vi + 1];
            Vector3 s2 = src[vi + 2];
            Vector3 s3 = src[vi + 3];

            float midX = workMidX[i];
            float y = workYOffset[i];

            if (float.IsNaN(midX) || float.IsNaN(y))
            {
                // fallback: copy source to dest (no change)
                dst[vi + 0] = s0;
                dst[vi + 1] = s1;
                dst[vi + 2] = s2;
                dst[vi + 3] = s3;
                continue;
            }

            // Rotation matrix components (no Quaternion allocation)
            float cosA = workAngleCos[i];
            float sinA = workAngleSin[i];

            // pivot relative to quad center X
            float pivotX = midX;
            // rotate each vertex around pivot and then add y offset
            // dst = rot * (src - pivot) + (pivotX, y)
            // we only need x and y components; z remains same

            // v0
            float rx0 = (s0.x - pivotX) * cosA - (s0.y) * sinA + pivotX;
            float ry0 = (s0.x - pivotX) * sinA + (s0.y) * cosA + y;
            dst[vi + 0].x = rx0;
            dst[vi + 0].y = ry0;
            dst[vi + 0].z = s0.z;

            // v1
            float rx1 = (s1.x - pivotX) * cosA - (s1.y) * sinA + pivotX;
            float ry1 = (s1.x - pivotX) * sinA + (s1.y) * cosA + y;
            dst[vi + 1].x = rx1;
            dst[vi + 1].y = ry1;
            dst[vi + 1].z = s1.z;

            // v2
            float rx2 = (s2.x - pivotX) * cosA - (s2.y) * sinA + pivotX;
            float ry2 = (s2.x - pivotX) * sinA + (s2.y) * cosA + y;
            dst[vi + 2].x = rx2;
            dst[vi + 2].y = ry2;
            dst[vi + 2].z = s2.z;

            // v3
            float rx3 = (s3.x - pivotX) * cosA - (s3.y) * sinA + pivotX;
            float ry3 = (s3.x - pivotX) * sinA + (s3.y) * cosA + y;
            dst[vi + 3].x = rx3;
            dst[vi + 3].y = ry3;
            dst[vi + 3].z = s3.z;
        }

        // Push modified meshes back to TMP - this is required and internal TMP may allocate
        // but these calls themselves do not allocate from our side.
        for (int m = 0; m < meshInfoLen; ++m)
        {
            var mi = meshInfoArray[m];
            if (mi.mesh == null) continue;
            if (mi.vertices == null) continue;

            mi.mesh.vertices = mi.vertices;
            tmp.UpdateGeometry(mi.mesh, m);
        }

        // Final vertex update flag (does not allocate here)
        tmp.UpdateVertexData(TMP_VertexDataUpdateFlags.Vertices);
    }

    // Ensure curve keys map to [0, rect.width]
    void EnsureCurveBounds()
    {
        if (rect == null || curve == null || curve.length == 0) return;

        Keyframe k0 = curve[0];
        if (!Mathf.Approximately(k0.time, 0f))
        {
            k0.time = 0f;
            curve.MoveKey(0, k0);
        }

        Keyframe kl = curve[curve.length - 1];
        float desired = rect.rect.width;
        if (!Mathf.Approximately(kl.time, desired))
        {
            kl.time = desired;
            curve.MoveKey(curve.length - 1, kl);
        }
    }
}
