using System;
using System.IO;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEditor;
using UnityEngine;
using UnityEditor.Build;
using UnityEditor.Callbacks;
using UnityEditor.Build.Reporting;
using Debug = UnityEngine.Debug;
#if UNITY_IOS
using DG.Tweening;
using UnityEditor.iOS.Xcode;
#endif

public class Builder : MonoBehaviour, IPreprocessBuildWithReport
{
	private int _callbackOrder;
	private static string _buildPath;

	#region Public Methods

	[MenuItem("Build/Build IOS")]
	public static BuildReport BuildIOS()
	{
		if (!IsValidPlatform(BuildTarget.iOS))
		{
			SendExitCode(1);

			if (EditorUtility.DisplayDialog("Build Failed", "Invalid platform selected.", "Switch Platform", "Close"))
			{
				EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.iOS, BuildTarget.iOS);
			}

			return null;
		}

		string[] args = Environment.GetCommandLineArgs();
		string buildCode = "";
		string buildVersion = "";

		try
		{
			for (int i = 0; i < args.Length; i++)
			{
				string arg = args[i];

				if (arg == "-buildcode")
				{
					int next = i + 1;

					if (next < args.Length && args[next] != "empty" && args[next] != "null")
					{
						buildCode = args[next];
						Debug.Log("Build Code: " + buildCode);
					}
				}

				if (arg == "-buildversion")
				{
					int next = i + 1;

					if (next < args.Length && args[next] != "empty" && args[next] != "null")
					{
						buildVersion = args[next];
						Debug.Log("Build version: " + buildVersion);
					}
				}
			}
		}
		catch (Exception e)
		{
			Debug.Log("Exception in argument reading: " + e.Message);
		}

		if (!string.IsNullOrEmpty(buildVersion))
		{
			PlayerSettings.bundleVersion = buildVersion;
		}

		if (int.TryParse(buildCode, out int parsedBuildCode))
		{
			PlayerSettings.iOS.buildNumber = parsedBuildCode.ToString();
		}

		var buildPlayerOptions = new BuildPlayerOptions();
		buildPlayerOptions.scenes = GetActiveScenes();
		buildPlayerOptions.locationPathName = $"Builds/IOSBuilds/Puzzle_{PlayerSettings.bundleVersion}_{PlayerSettings.iOS.buildNumber}";
		buildPlayerOptions.target = BuildTarget.iOS;
		buildPlayerOptions.options = BuildOptions.None;

		BuildReport report = BuildPipeline.BuildPlayer(buildPlayerOptions);
		BuildSummary summary = report.summary;

		switch (summary.result)
		{
			case BuildResult.Succeeded:
				Debug.LogError(
					$"[INFO][BUILDER] IOS Build {PlayerSettings.bundleVersion} ({PlayerSettings.iOS.buildNumber}) succeeded: " +
					summary.totalSize + " bytes");
				SendExitCode(0);
				BuilderPostProcess.OpenXCode();
				return report;
			case BuildResult.Failed:
			case BuildResult.Unknown:
			case BuildResult.Cancelled:
			default:
				Debug.LogError("[ERR][BUILDER] IOS build failed");
				SendExitCode(1);
				return null;
		}
	}

	[MenuItem("Build/Build Android APK")]
	public static void BuildAndroidAPK()
	{
		BuildAndroid(false);
	}
	
	[MenuItem("Build/Build Android AAB")]
	public static void BuildAndroidAAB()
	{
		BuildAndroid(true);
	}

	[MenuItem("Build/Build Android Development")]
	public static void BuildAndroidDevelopment()
	{
		BuildAndroid(false, BuildOptions.Development);
	}

	public static BuildReport BuildAndroid(bool buildAppBundle, BuildOptions buildOptions = BuildOptions.None)
	{
		if (!IsValidPlatform(BuildTarget.Android))
		{
			SendExitCode(1);
			
			if (EditorUtility.DisplayDialog("Build Failed", "Invalid platform selected.", "Switch Platform", "Close"))
			{
				EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android);
			}

			return null;
		}

		string[] args = Environment.GetCommandLineArgs();
		string buildCode = "";
		string buildVersion = "";
		string buildType = buildAppBundle ? "aab" : "apk";

		try
		{
			for (int i = 0; i < args.Length; i++)
			{
				string arg = args[i];

				if (arg == "-buildcode")
				{
					int next = i + 1;

					if (next < args.Length && args[next] != "empty" && args[next] != "null")
					{
						buildCode = args[next];
						Debug.Log("Build Code: " + buildCode);
					}
				}

				if (arg == "-buildversion")
				{
					int next = i + 1;

					if (next < args.Length && args[next] != "empty" && args[next] != "null")
					{
						buildVersion = args[next];
						Debug.Log("Build version: " + buildVersion);
					}
				}

				if (arg == "-apk")
				{
					int next = i + 1;

					if (next < args.Length && args[next] != "empty" && args[next] != "null")
					{
						buildType = args[next];
						buildType = buildType.ToLower();
						Debug.Log("Build Type: " + buildType);
					}
				}
			}
		}
		catch (Exception e)
		{
			Debug.Log("Exception in argument reading: " + e.Message);
		}

		if (!string.IsNullOrEmpty(buildVersion))
		{
			PlayerSettings.bundleVersion = buildVersion;
		}
		
		PlayerSettings.Android.bundleVersionCode = GetBundleVersionCode();

		EditorUserBuildSettings.buildAppBundle = buildAppBundle;
		EditorUserBuildSettings.androidCreateSymbolsZip = buildAppBundle;

		var buildPlayerOptions = new BuildPlayerOptions();
		buildPlayerOptions.scenes = GetActiveScenes();
		buildPlayerOptions.locationPathName = $"Builds/AndroidBuilds/{PlayerSettings.productName}_" +
											  $"{PlayerSettings.bundleVersion}-" +
											  $"{PlayerSettings.Android.bundleVersionCode}.{buildType}";
		buildPlayerOptions.target = BuildTarget.Android;
		buildPlayerOptions.options = buildOptions;

		PlayerSettings.Android.keystorePass = "k8@hP$7Gz3L!tE#fX2rM*qA?nB^cW&vD5y";
		PlayerSettings.Android.keyaliasPass = "k8@hP$7Gz3L!tE#fX2rM*qA?nB^cW&vD5y";


		BuildReport report = BuildPipeline.BuildPlayer(buildPlayerOptions);
		BuildSummary summary = report.summary;

		switch (summary.result)
		{
			case BuildResult.Succeeded:
				Debug.LogError(
					$"[INFO][BUILDER] Build {PlayerSettings.bundleVersion} {PlayerSettings.Android.bundleVersionCode} succeeded : " +
					summary.totalSize + " bytes");
				SaveLastCreatedBuildPath(report);
				SendExitCode(0);
				return report;
			case BuildResult.Failed:
			case BuildResult.Unknown:
			case BuildResult.Cancelled:
			default:
				Debug.LogError("[ERR][BUILDER] Android Build failed");
				SendExitCode(1);
				return null;
		}
	}

	#endregion

	#region Private Methods

	private static int GetBundleVersionCode()
	{
		DateTime startingDate = new DateTime(2026, 1, 26);
		var offset = DateTime.Now - startingDate;
		return (int)offset.TotalMinutes/5;
	}
	
	private static string[] GetActiveScenes()
	{
		List<string> scenes = new List<string>();
		EditorBuildSettingsScene[] editorBuildSettingsScenes = EditorBuildSettings.scenes;

		foreach (var sceneAsset in editorBuildSettingsScenes)
		{
			if (sceneAsset.enabled)
			{
				scenes.Add(sceneAsset.path);
			}
		}

		return scenes.ToArray();
	}

	private static void SaveLastCreatedBuildPath(BuildReport report)
	{
		string buildPath = report.summary.outputPath;
		if (buildPath.ToLowerInvariant().EndsWith(".aab"))
		{
			return; // No need to save AAB builds, since we are not uploading it to the channel.
		}

		string path = Path.Combine(Application.persistentDataPath, "LastBuild.txt");

		try
		{
			File.WriteAllText(path, buildPath);
		}
		catch (Exception e)
		{
			Debug.LogError($"[ERR][BUILDER] Failed to save last build name: {e.Message}");
		}
	}

	private static bool IsValidPlatform(BuildTarget platform)
	{
		return EditorUserBuildSettings.activeBuildTarget == platform;
	}

	private static void SendExitCode(int exitCode)
    {
        if (Application.isBatchMode)
        {
			EditorApplication.Exit(exitCode);
        }
    }

	#endregion

	#region IOrderedCallback

	int IOrderedCallback.callbackOrder => _callbackOrder;

	#endregion

	#region IPreprocessBuildWithReport

	void IPreprocessBuildWithReport.OnPreprocessBuild(BuildReport report)
	{
		PlayerSettings.iOS.buildNumber = GetBundleVersionCode().ToString();
	}

	#endregion
}

public class BuilderPostProcess
{
	[PostProcessBuildAttribute(999999)]
	public static void OnPostProcessBuild(BuildTarget buildTarget, string buildPath)
	{
	#if UNITY_IOS
	    // Your existing post-build logic here
	    var plistPath = Path.Combine(buildPath, "Info.plist");
	    var plist = new PlistDocument();
	    plist.ReadFromFile(plistPath);
	    plist.root.SetBoolean("ITSAppUsesNonExemptEncryption", false);
	    
	    var locationInfo = "For Better Ads Serving";
	    plist.root.SetString("NSLocationWhenInUseUsageDescription", locationInfo);
	    File.WriteAllText(plistPath, plist.WriteToString());

	    // Disable Bitcode (your existing logic)
	    DisableBitCode(buildPath);
		
	    // Custom automation after the build is complete
	    AutomatePostBuildSteps(buildPath);
	    _buildPath = buildPath;

#endif
	}

	private static string _buildPath;
	
	private static void AutomatePostBuildSteps(string buildPath)
	{
	    // Construct the path to the necessary directory
	    string podsPath = Path.Combine(buildPath, "Pods", "MolocoSDKiOS");

	    // Ensure the path exists
	    if (Directory.Exists(podsPath))
	    {
	        try
	        {
	            // Command to remove the signature
	            string command = "codesign --remove-signature MolocoSDK.xcframework";

	            // Start the process to execute the command
	            ProcessStartInfo processStartInfo = new ProcessStartInfo()
	            {
	                FileName = "bash",
	                Arguments = $"-c \"cd {podsPath} && {command}\"",
	                RedirectStandardOutput = true,
	                RedirectStandardError = true,
	                UseShellExecute = false,
	                CreateNoWindow = true
	            };

	            using (Process process = Process.Start(processStartInfo))
	            {
	                process.WaitForExit();

	                // Optionally, you can log the output and errors
	                string output = process.StandardOutput.ReadToEnd();
	                string error = process.StandardError.ReadToEnd();

	                Debug.Log($"Post-build script output: {output}");
	                if (!string.IsNullOrEmpty(error))
	                {
	                    Debug.LogError($"Post-build script error: {error}");
	                }
	            }
	        }
	        catch (Exception e)
	        {
	            Debug.LogError($"Failed to execute post-build commands: {e.Message}");
	        }
	    }
	    else
	    {
	        Debug.LogError("Pod directory for MolocoSDKiOS not found.");
	    }
	}

	public static void OpenXCode()
	{
		try
		{
			string buildPath = _buildPath;
			string workspacePath = Path.Combine(buildPath, "Unity-iPhone.xcworkspace");
			
			
			if (Directory.Exists(workspacePath))
			{
				ProcessStartInfo openProcessStartInfo = new ProcessStartInfo()
				{
					FileName = "open",
					Arguments = workspacePath,
					UseShellExecute = false
				};

				using (Process openProcess = Process.Start(openProcessStartInfo))
				{
					openProcess.WaitForExit();
					Debug.Log($"Successfully opened Xcode workspace: {workspacePath}");
				}
			}
			else
			{
				Debug.LogError("Xcode workspace (Unity-iPhone.xcworkspace) not found.");
			}
		}
		catch (Exception e)
		{
			Debug.LogError($"Failed to open Xcode workspace: {e.Message}");
		}
	}


	private static void DisableBitCode(string buildPath)
	{
#if UNITY_IOS
		//Disable BitCode
		string projectPath = buildPath + "/Unity-iPhone.xcodeproj/project.pbxproj";

		PBXProject pbxProject = new();
		pbxProject.ReadFromFile(projectPath);

		//Disabling Bitcode on all targets
		//Main
		string target = pbxProject.GetUnityMainTargetGuid();
		pbxProject.SetBuildProperty(target, "ENABLE_BITCODE", "NO");

		//Unity Tests
		target = pbxProject.TargetGuidByName(PBXProject.GetUnityTestTargetName());
		pbxProject.SetBuildProperty(target, "ENABLE_BITCODE", "NO");

		//Unity Framework
		target = pbxProject.GetUnityFrameworkTargetGuid();
		pbxProject.SetBuildProperty(target, "ENABLE_BITCODE", "NO");

		target = pbxProject.GetUnityFrameworkTargetGuid();
		pbxProject.SetBuildProperty(target, "ALWAYS_EMBED_SWIFT_STANDARD_LIBRARIES", "NO");

		pbxProject.WriteToFile(projectPath);
#endif

	}
}