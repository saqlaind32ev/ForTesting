using UnityEditor;
using UnityEngine;
using UnityEditor.SceneManagement;

[ExecuteInEditMode]
public static class PlayFromFirstScene
{
    const string PLAY_FIRST_SCENE_MENU_STR = "Tools/Always Start From Scene 0 &p";

    static bool PlayFirstScene
    {
        get {
            return EditorPrefs.HasKey(PLAY_FIRST_SCENE_MENU_STR) && EditorPrefs.GetBool(PLAY_FIRST_SCENE_MENU_STR);
        }
        set {
            EditorPrefs.SetBool(PLAY_FIRST_SCENE_MENU_STR, value);
        }
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void LoadFirstSceneAtGameBegins()
    {
        if (!PlayFirstScene)
        {
            return;
        }

        if (EditorBuildSettings.scenes.Length == 0)
        {
            return;
        }

        foreach (GameObject go in Object.FindObjectsOfType<GameObject>())
        {
            go.SetActive(false);
        }

        EditorSceneManager.LoadScene(0);
    }

    [MenuItem(PLAY_FIRST_SCENE_MENU_STR, false, 150)]
    static void PlayFromFirstSceneCheckMenu()
    {
        PlayFirstScene = !PlayFirstScene;
        Menu.SetChecked(PLAY_FIRST_SCENE_MENU_STR, PlayFirstScene);

        ShowNotifyOrLog(PlayFirstScene ? "Play from scene 0" : "Play from current scene");
    }

    [MenuItem(PLAY_FIRST_SCENE_MENU_STR, true)]
    static bool PlayFromFirstSceneCheckMenuValidate()
    {
        Menu.SetChecked(PLAY_FIRST_SCENE_MENU_STR, PlayFirstScene);
        return true;
    }

    static void ShowNotifyOrLog(string msg)
    {
        if (Resources.FindObjectsOfTypeAll<SceneView>().Length > 0)
        {
            EditorWindow.GetWindow<SceneView>().ShowNotification(new GUIContent(msg));
        }
    }
}