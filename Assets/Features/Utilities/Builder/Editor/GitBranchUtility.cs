using System.IO;

using UnityEngine;

namespace Utilities
{
    public static class GitBranchUtility
    {
        public static string GetBranchName()
        {
            // Path from Assets folder up to the .git folder
            var gitHeadPath = Path.GetFullPath(Path.Combine(Application.dataPath, "..", ".git", "HEAD"));
            if (!File.Exists(gitHeadPath))
            {
                Debug.LogWarning($".git/HEAD not found at {gitHeadPath}");
                return "unknown";
            }

            var head = File.ReadAllText(gitHeadPath).Trim();
            const string prefix = "ref: refs/heads/";
            if (head.StartsWith(prefix))
            {
                return head.Substring(prefix.Length);
            }

            return head;
        }
    }
}