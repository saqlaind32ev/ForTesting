#if UNITY_IOS
using UnityEditor;
using UnityEditor.Callbacks;
using UnityEditor.iOS.Xcode;
using System.IO;

public class AddStoreKitAndIAPCapability
{
    [PostProcessBuild(999)]
    public static void OnPostProcessBuild(BuildTarget buildTarget, string path)
    {
        if (buildTarget != BuildTarget.iOS)
            return;

        string projPath = PBXProject.GetPBXProjectPath(path);
        PBXProject proj = new PBXProject();
        proj.ReadFromFile(projPath);

#if UNITY_2020_1_OR_NEWER
        string target = proj.GetUnityMainTargetGuid();
        string frameworkTarget = proj.GetUnityFrameworkTargetGuid();
#else
        string target = proj.TargetGuidByName("Unity-iPhone");
        string frameworkTarget = target;
#endif

        // Link StoreKit.framework (optional=true)
        proj.AddFrameworkToProject(frameworkTarget, "StoreKit.framework", false);

        // Write updated project
        proj.WriteToFile(projPath);

        // Add In-App Purchase capability
        string entitlementsFile = path + "/Unity-IAP.entitlements";
        PlistDocument plist = new PlistDocument();
        plist.root.SetBoolean("com.apple.InAppPurchase", true);
        File.WriteAllText(entitlementsFile, plist.WriteToString());

        //  Link entitlements to the project
        string projPlistPath = path + "/Info.plist";
        var capManager = new ProjectCapabilityManager(projPath, "Unity-IAP.entitlements", null, target);
        capManager.AddInAppPurchase();
        capManager.WriteToFile();
    }
}
#endif