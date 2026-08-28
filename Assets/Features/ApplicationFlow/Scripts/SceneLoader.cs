using System;
using System.Collections;

using UnityEngine;
using UnityEngine.SceneManagement;

namespace ApplicationFlow
{
    public class SceneLoader : MonoBehaviour
    {
        private static bool _isLoadingFirstTime = true;
        public delegate void SceneLoadingComplete();
        public static event SceneLoadingComplete OnSceneLoadingCompleted;
        public static IEnumerator Load(int scene)
        {
            if (Loading.SceneProgress == 1) yield break;

            var sceneLoadingOperation = SceneManager.LoadSceneAsync(scene, LoadSceneMode.Additive);
            sceneLoadingOperation.allowSceneActivation = true;
            Loading.LoadingStartTime = Time.time;
            var endTime = Time.time +0.2f;
            while (!sceneLoadingOperation.isDone || Time.time < endTime)
            {
                Loading.SceneProgress = sceneLoadingOperation.progress;
                yield return null;
            }

            var sc = SceneManager.GetSceneByBuildIndex(scene);
            SceneManager.SetActiveScene(sc);
            Loading.SceneProgress = 1;
        }
        
        public static IEnumerator LoadWithMinTime(int sceneBuildIndex, float minWait)
        {
            if (Loading.SceneProgress >= 1f) yield break;
            
            var op = SceneManager.LoadSceneAsync(sceneBuildIndex, LoadSceneMode.Additive);
            op.allowSceneActivation = false;

            Loading.LoadingStartTime = Time.time;
            float startTime = Time.time;
            float readyTime = startTime + Mathf.Max(0f, minWait);

            var isSceneLoaded = false;
            float loadProgress, timeProgress;
            while (op.progress < 0.9f || Time.time < readyTime)
            {
                loadProgress = Mathf.Clamp01(op.progress / 0.9f);
                timeProgress = (minWait <= 0f) ? 1f : Mathf.InverseLerp(startTime, readyTime, Time.time);
                Loading.SceneProgress = Mathf.Min(loadProgress, timeProgress);

                if (op.progress >= 0.9f && !isSceneLoaded)
                {
                    isSceneLoaded = true;
                    OnSceneLoadingCompleted?.Invoke();
                }

                yield return null;
            }
            
            op.allowSceneActivation = true;

            var canAddGameDelay = sceneBuildIndex == 1 && _isLoadingFirstTime;
            var endValue = canAddGameDelay ? 0.92f : 1f;
            // Finish activation
            while (!op.isDone)
            {
                Loading.SceneProgress = Mathf.Lerp(Loading.SceneProgress, endValue, 0.2f);
                yield return null;
            }

            var loadedScene = SceneManager.GetSceneByBuildIndex(sceneBuildIndex);
            if (loadedScene.IsValid())
                SceneManager.SetActiveScene(loadedScene);

            if (canAddGameDelay)
            {
                _isLoadingFirstTime = false;
                yield return new WaitForSeconds(1f);
            }

            Loading.SceneProgress = 1f;
        }

        public static void LoadCurrentScene()
        {
            Scene currentScene = SceneManager.GetActiveScene();
            SceneManager.LoadScene(currentScene.name);
        }

        public static void UnloadScene(int scene)
        {
            Scene currentScene = SceneManager.GetActiveScene();
            if (scene == currentScene.buildIndex) return;
            
            SceneManager.UnloadSceneAsync(scene);
        }
    }
}