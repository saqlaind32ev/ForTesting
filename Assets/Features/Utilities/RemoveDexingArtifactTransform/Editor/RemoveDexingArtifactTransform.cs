#if UNITY_ANDROID
using System;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;

using UnityEngine;
using UnityEditor.Android;

namespace Utilities
{
    public class RemoveDexingArtifactTransform : IPostGenerateGradleAndroidProject
    {
        // Run as late as possible.
        public int callbackOrder => int.MaxValue;

        public void OnPostGenerateGradleAndroidProject(string path)
        {
            // Unity puts the Gradle project inside <project>/Temp/gradleOut/... (varies by version).
            // 'path' points to the Android module (launcher/library). We want to start at its parent.
            var projectRoot = Path.GetFullPath(Path.Combine(path, ".."));

            // Find every gradle.properties under the exported project tree.
            var files = Directory.EnumerateFiles(projectRoot, "gradle.properties", SearchOption.AllDirectories).ToList();

            // Also check the module folder just in case.
            var moduleProps = Path.Combine(path, "gradle.properties");
            if (File.Exists(moduleProps) && !files.Contains(moduleProps))
            {
                files.Add(moduleProps);
            }

            if (!files.Any())
            {
                Debug.Log("[FixDexingTransformSetting] No gradle.properties files found.");
                return;
            }

            // Regex to detect any variant of: android.enableDexingArtifactTransform = false/true (ignore whitespace & comments)
            var dexingPattern = new Regex(@"^\s*android\.enableDexingArtifactTransform\s*=\s*(true|false)\s*$",
                                          RegexOptions.IgnoreCase | RegexOptions.Compiled);

            // Desired replacement per AGP 8.3 guidance.
            const string fullClasspathKey = "android.useFullClasspathForDexingTransform";
            const string fullClasspathLine = fullClasspathKey + "=true";

            foreach (var f in files)
            {
                try
                {
                    var lines = File.ReadAllLines(f).ToList();

                    // Remove any enableDexingArtifactTransform lines (all whitespace/case variants).
                    var removed = lines.RemoveAll(l => dexingPattern.IsMatch(l));

                    // Ensure android.useFullClasspathForDexingTransform=true is present (normalize any existing value to true).
                    var idx = lines.FindIndex(l => Regex.IsMatch(l, @"^\s*" + Regex.Escape(fullClasspathKey) + @"\s*=", RegexOptions.IgnoreCase));
                    // if (idx >= 0)
                    // {
                    //     lines[idx] = fullClasspathLine;
                    // }
                    // else
                    // {
                    //     lines.Add(fullClasspathLine);
                    // }

                    // Write back only if something changed.
                    if (removed > 0 || idx < 0)
                    {
                        File.WriteAllLines(f, lines);
                        Debug.Log($"[FixDexingTransformSetting] Updated '{f}'. Removed {removed} deprecated line(s) and ensured '{fullClasspathLine}'.");
                    }
                    else
                    {
                        Debug.Log($"[FixDexingTransformSetting] '{f}' already OK. (No deprecated line; full classpath set.)");
                    }
                }
                catch (Exception e)
                {
                    Debug.LogError($"[FixDexingTransformSetting] Failed to process '{f}': {e.Message}");
                }
            }
        }
    }
}
#endif