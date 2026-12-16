using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

// Oyun kapaliyken (Edit modu) arka plani Scene ve Game pencerelerinde gosterir.
// Onizleme objesi sahneye KAYDEDILMEZ (HideFlags.DontSave): SampleScene dosyasi degismez.
// Play'e basinca onizleme kaldirilir, oyunun kendi arka plani kurulur.
[InitializeOnLoad]
static class SkyBackgroundEditorPreview
{
    const string GameSceneName = "SampleScene";
    const string PreviewName = "Background (onizleme, kaydedilmez)";

    static SkyBackgroundEditorPreview()
    {
        EditorSceneManager.sceneOpened += (scene, mode) => Refresh();
        EditorSceneManager.sceneClosing += (scene, removing) => Remove();
        EditorApplication.playModeStateChanged += OnPlayModeChanged;
        EditorApplication.delayCall += Refresh;
    }

    static void OnPlayModeChanged(PlayModeStateChange state)
    {
        if (state == PlayModeStateChange.ExitingEditMode) Remove();
        else if (state == PlayModeStateChange.EnteredEditMode) Refresh();
    }

    static void Refresh()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) return;

        Remove();
        if (SceneManager.GetActiveScene().name != GameSceneName) return;

        GameObject go = new GameObject(PreviewName);
        go.hideFlags = HideFlags.DontSave | HideFlags.NotEditable;
        go.AddComponent<SkyBackground>();
    }

    static void Remove()
    {
        foreach (SkyBackground bg in Resources.FindObjectsOfTypeAll<SkyBackground>())
        {
            if (bg == null || EditorUtility.IsPersistent(bg)) continue;
            if ((bg.gameObject.hideFlags & HideFlags.DontSave) != 0)
            {
                Object.DestroyImmediate(bg.gameObject);
            }
        }
    }
}
