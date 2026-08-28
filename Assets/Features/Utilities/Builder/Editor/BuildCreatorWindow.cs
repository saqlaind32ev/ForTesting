using System;
using System.IO;
using System.Collections;
using System.Diagnostics;
using System.Collections.Generic;

using UnityEngine;
using UnityEditor;
using UnityEngine.Networking;
using UnityEditor.Build.Reporting;
using Unity.EditorCoroutines.Editor;

namespace Utilities
{
    public class BuildCreatorWindow : EditorWindow
    {
        #region User Names

        public enum UserName
        {
            AbdulQadir,
            AliZarar,
            AmeenaHameed,
            AnsNaveed,
            ArsalanAwan,
            AsharZafar,
            AwaisMehmood,
            BilalAhmed,
            FahadHassan,
            MahaHaroon,
            MalihaMajeed,
            Mehreen,
            MuhammadAffanZahid,
            MuhammadUmerNadeem,
            MuhammadUsmanQureshi,
            QasimMAssad,
            SaadAwan,
            SalihaTariqBajwa,
            SaqlainNawaz,
            ShayanFaisal,
            UmairMehmood,
            HuzaifaFarrukh,
        }

        private static readonly Dictionary<UserName, string> UserNamesMap = new()
        {
            { UserName.AbdulQadir, "U07NM3P65T6" },
            { UserName.AmeenaHameed, "U0452TFFARJ" },
            { UserName.AnsNaveed, "U02B9FZ5Y59" },
            { UserName.AliZarar, "U093T706MV1" },
            { UserName.ArsalanAwan, "U077G2M3PT3" },
            { UserName.AsharZafar, "U07EF5A56D9" },
            { UserName.AwaisMehmood, "URWNQCBSS" },
            { UserName.BilalAhmed, "U08JA6D7BUH" },
            { UserName.FahadHassan, "U076WPA9PV4" },
            { UserName.MahaHaroon, "U038WSA0DM1" },
            { UserName.MalihaMajeed, "U06BM2VQY87" },
            { UserName.Mehreen, "U015URW4WN5" },
            { UserName.MuhammadAffanZahid, "U07D84PQ78E" },
            { UserName.MuhammadUmerNadeem, "U05KNMFKF6F" },
            { UserName.MuhammadUsmanQureshi, "U05KNQQ6SD8" },
            { UserName.QasimMAssad, "U2FT0CS13" },
            { UserName.SaadAwan, "U06LBN5LGAE" },
            { UserName.SalihaTariqBajwa, "U03L7V1SPM3" },
            { UserName.SaqlainNawaz, "U07DEP7NWTU" },
            { UserName.ShayanFaisal, "U07ETU5BMKK" },
            { UserName.UmairMehmood, "UQD90B96Z" },
            { UserName.HuzaifaFarrukh, "U093YP0ME3F" }
        };

        #endregion

        // private const string CHANNEL_ID = "C094F8H049Z";    // #test-build-upload
        private const string CHANNEL_ID = "C09K7A0D3M1";    // #p42-builds
        private const string UPLOAD_URL = "https://tools.mindstormstudios.com/upload-build";
        private readonly string[] BUILD_PLATFORMS = { "android" };
        private readonly string[] BUILD_TYPES = { "Development", "Release" };

        private static string _buildPath;
        private static int _buildTypeIndex;
        private static string _releaseNotes;
        private static int _buildPlatformIndex;
        private static int _peopleToNotifyMask;
        private static bool _canGenerateAIReleaseNotes;
        private static UserName _developer = UserName.MuhammadUmerNadeem;
        private static bool _canBuildAAB;
        private static bool _canBuildAddressables;
        private static bool _isUploading;
        private static string _bundleVersion;
        private static float _uploadProgress;
        private static BuildReport _buildReport;
        private static EditorCoroutine _coroutine;

        private Vector2 _scroll;
        private string _branchName;
        private UnityWebRequest _webRequest;

        [MenuItem("Build/Build And Upload")]
        public static void ShowWindow()
        {
            var window = GetWindow<BuildCreatorWindow>("Build Creator");
            window.Init();
        }

        private void Init()
        {
            minSize = new Vector2(500, 480);
            _bundleVersion = PlayerSettings.bundleVersion;
            LoadUserData();
        }

        private void OnGUI()
        {
            var width = EditorGUIUtility.labelWidth;
            EditorGUIUtility.labelWidth = 220f;

            GUILayout.Space(4);
            var msg = _isUploading
                ? $"Uploading {Path.GetFileName(_buildPath)}"
                : "Fill in the details below and press Build & Upload to push the build.";
            EditorGUILayout.HelpBox(msg, MessageType.Info);

            _scroll = EditorGUILayout.BeginScrollView(_scroll);

            DrawFields();
            EditorGUILayout.EndScrollView();
            GUILayout.Space(4);

            if (_isUploading)
            {
                DrawProgressBar();
            }

            DrawCanBuildAddressablesButton();
            _canBuildAAB = EditorGUILayout.Toggle("Also build Android App Bundle (AAB)", _canBuildAAB);
            GUILayout.Space(6);
            DrawButtons();

            EditorGUIUtility.labelWidth = width;
        }

        private void DrawFields()
        {
            EditorGUILayout.BeginVertical("box");

            _branchName = GitBranchUtility.GetBranchName();
            GUI.enabled = false;
            EditorGUILayout.TextField("Branch:", _branchName);
            GUI.enabled = true;

            if (_isUploading)
            {
                GUI.enabled = false;
            }

            _bundleVersion = EditorGUILayout.TextField("Build Version", _bundleVersion);
            _buildPlatformIndex = EditorGUILayout.Popup("Build Platform", _buildPlatformIndex, BUILD_PLATFORMS);
            _developer = (UserName)EditorGUILayout.EnumPopup("Developer Name", _developer);
            _buildTypeIndex = EditorGUILayout.Popup("Build Type", _buildTypeIndex, BUILD_TYPES);
            _peopleToNotifyMask = EditorGUILayout.MaskField("People to Notify", _peopleToNotifyMask,
                System.Enum.GetNames(typeof(UserName)));
            _canGenerateAIReleaseNotes =
                EditorGUILayout.Toggle("Can Generate AI Release Notes", _canGenerateAIReleaseNotes);

            EditorGUILayout.LabelField("Release Notes");
            _releaseNotes = EditorGUILayout.TextArea(_releaseNotes, GUILayout.MinHeight(80));

            if (_isUploading)
            {
                GUI.enabled = true;
            }

            EditorGUILayout.EndVertical();
        }

        private void DrawButtons()
        {
            if (_isUploading)
            {
                GUI.backgroundColor = new Color(0.85f, 0.25f, 0.25f);
                if (GUILayout.Button("Cancel", GUILayout.Height(26)))
                {
                    Cancel();
                }
            }
            else
            {
                GUI.backgroundColor = new Color(0.25f, 0.75f, 0.35f);
                if (GUILayout.Button("Build & Upload", GUILayout.Height(26)))
                {
                    StartBuild();
                }

                if (IsLastCreatedBuildAvailable())
                {
                    GUI.backgroundColor = new Color(0.4f, 0.6f, 0.92f);
                    if (GUILayout.Button($"Upload {Path.GetFileName(_buildPath)}", GUILayout.Height(26)))
                    {
                        UploadLastCreatedBuild();
                    }
                }
            }

            GUI.backgroundColor = Color.white;
        }

        private void DrawProgressBar()
        {
            var r = GUILayoutUtility.GetRect(50, 10000, 20, 20);
            EditorGUI.ProgressBar(r, _uploadProgress, $"{_uploadProgress * 100f:F1}%");
        }

        private void DrawCanBuildAddressablesButton()
        {
            if (_isUploading)
            {
                GUI.enabled = false;
            }

            _canBuildAddressables = EditorGUILayout.Toggle("Also build Addressables", _canBuildAddressables);

            GUI.enabled = true;
        }

        private bool IsLastCreatedBuildAvailable()
        {
            string path = Path.Combine(Application.persistentDataPath, "LastBuild.txt");

            if (File.Exists(path))
            {
                _buildPath = File.ReadAllText(path);
                if (!string.IsNullOrWhiteSpace(_buildPath) && File.Exists(_buildPath))
                {
                    return true;
                }
            }

            return false;
        }

        private void Cancel()
        {
            if (!_isUploading)
            {
                return;
            }

            if (_webRequest != null && !_webRequest.isDone)
            {
                _webRequest.Abort();
            }

            _webRequest = null;
            _isUploading = false;
            _uploadProgress = 0f;

            if (_coroutine != null)
            {
                EditorCoroutineUtility.StopCoroutine(_coroutine);
                _coroutine = null;
            }

            Repaint();
        }

        private void UploadLastCreatedBuild()
        {
            string path = Path.Combine(Application.persistentDataPath, "LastBuild.txt");

            if (File.Exists(path))
            {
                _buildPath = File.ReadAllText(path);
                if (!string.IsNullOrWhiteSpace(_buildPath) && File.Exists(_buildPath))
                {
                    StartUpload();
                }
                else
                {
                    EditorUtility.DisplayDialog($"Last created build file not found at path: {_buildPath}", _webRequest.error, "OK");
                }
            }
        }

        private void StartBuild()
        {
            SaveUserData();
            PlayerSettings.bundleVersion = _bundleVersion;

            var report = Builder.BuildAndroid(false);
            if (report == null)
            {
                return;
            }

            _buildReport = report;
            _buildPath = _buildReport.summary.outputPath;

            StartUpload();
        }

        private void StartUpload()
        {
            _isUploading = true;
            _uploadProgress = 0f;
            _coroutine = EditorCoroutineUtility.StartCoroutineOwnerless(UploadCoroutine());
        }

        private IEnumerator UploadCoroutine()
        {
            using var webRequest = UnityWebRequest.Post(UPLOAD_URL, GetForm());

            _webRequest = webRequest;
            _webRequest.SendWebRequest();

            while (!_webRequest.isDone)
            {
                _uploadProgress = _webRequest.uploadProgress;
                Repaint();
                yield return null;
            }

            yield return EditorCoroutineUtility.StartCoroutineOwnerless(HandleCompletion());
        }

        private IEnumerator HandleCompletion()
        {
            if (_webRequest.result != UnityWebRequest.Result.Success)
            {
                EditorUtility.DisplayDialog("Upload Failed", _webRequest.error, "OK");
            }
            else
            {
                if (_canBuildAAB)
                {
                    var aabReport = Builder.BuildAndroid(true);
                    if (aabReport != null)
                    {
                        var msg =
                            $"APK uploaded and will be available soon. Also, AAB built successfully. AAB file name: {Path.GetFileName(aabReport.summary.outputPath)}\n";

                        if (EditorUtility.DisplayDialog("Success", msg, "Open", "Close"))
                        {
                            var folderPath = Path.GetDirectoryName(aabReport.summary.outputPath);
                            Process.Start("open", $"\"{folderPath}\"");
                        }
                    }
                }
                else
                {
                    EditorUtility.DisplayDialog("Success", "Build uploaded, will be available soon.", "OK");
                }
            }

            _isUploading = false;
            _uploadProgress = 0f;
            _webRequest = null;
            _coroutine = null;
            Repaint();
            yield break;
        }

        private WWWForm GetForm()
        {
            var form = new WWWForm();
            form.AddField("branch", _branchName);
            form.AddField("build_type", BUILD_TYPES[_buildTypeIndex]);
            form.AddField("notify_people", GetPeoplesToNotify());
            form.AddField("release_notes", _releaseNotes);
            form.AddField("platform", BUILD_PLATFORMS[_buildPlatformIndex]);
            form.AddField("channel_id", CHANNEL_ID);
            form.AddField("user_id", UserNamesMap[_developer]);
            form.AddField("use_ai_release_notes", _canGenerateAIReleaseNotes.ToString().ToLowerInvariant());

            var bytes = File.ReadAllBytes(_buildPath);
            form.AddBinaryData("file", bytes, Path.GetFileName(_buildPath), "application/vnd.android.package-archive");

            return form;
        }

        private string GetPeoplesToNotify()
        {
            var list = new List<UserName>();
            var count = Enum.GetValues(typeof(UserName)).Length;
            for (int i = 0; i < count; i++)
            {
                if ((_peopleToNotifyMask & (1 << i)) != 0)
                {
                    list.Add((UserName)i);
                }
            }

            if (list.Count == 0)
            {
                return "";
            }

            var ids = list.ConvertAll(u => UserNamesMap[u]);
            return string.Join(",", ids);
        }

        private string UserDataPath
        {
            get
            {
                return Application.persistentDataPath + Path.AltDirectorySeparatorChar + "BuildCreatorWindowUserData.json";
            }
        }

        private void SaveUserData()
        {
            var userData = new BuildCreatorWindowUserData
            {
                DeveloperName = _developer
            };

            var json = JsonUtility.ToJson(userData);
            using StreamWriter streamWriter = new(UserDataPath);
            streamWriter.Write(json);
        }

        private void LoadUserData()
        {
            if (File.Exists(UserDataPath))
            {
                using StreamReader streamReader = new(UserDataPath);
                var json = streamReader.ReadToEnd();

                if (!string.IsNullOrWhiteSpace(json))
                {
                    var userData = JsonUtility.FromJson<BuildCreatorWindowUserData>(json);
                    _developer = userData.DeveloperName;
                }
            }
        }

        [Serializable]
        public class BuildCreatorWindowUserData
        {
            public UserName DeveloperName;
        }
    }
}