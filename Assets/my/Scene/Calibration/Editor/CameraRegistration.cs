using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using static UnityEngine.GraphicsBuffer;

[InitializeOnLoad]
public static class CameraRegistration{
    static CameraRegistration()
    {
        var acp = Object.FindAnyObjectByType<AlignCameraPosition>();
        if (acp != null)
        {
            acp.loadCameraPosition.Load();
            SceneView.duringSceneGui += OnSceneGUI;
            EditorApplication.playModeStateChanged += OnPlayModeChanged;
        }
    }

    private static void OnPlayModeChanged(PlayModeStateChange state)
    {
        if (state == PlayModeStateChange.EnteredEditMode)
        {
            var acp = Object.FindAnyObjectByType<AlignCameraPosition>();
            if (acp != null)
            {
                acp.loadCameraPosition.Load();
            }
        }
    }



    private static void OnSceneGUI(SceneView sceneView)
    {
        if (!EditorApplication.isPlaying) return;

        var acp = Object.FindObjectOfType<AlignCameraPosition>();
        if (acp == null) return;

        Event e = Event.current;
        if (e.type == EventType.KeyDown && e.keyCode != KeyCode.None)
        {
            //Debug.Log($"KeyDown Event: keyCode={e.keyCode}, character={e.character}, modifiers={e.modifiers}, rawType={e.rawType}");
            acp.KeyInput(e.keyCode);
            if (acp.UsedKey(e.keyCode))
                e.Use();
        }

        Handles.BeginGUI();
        GUIStyle style = new GUIStyle(GUI.skin.label);
        style.fontSize = 14;
        style.normal.textColor = Color.white;
        style.alignment = TextAnchor.UpperLeft;
        GUI.Label(new Rect(10, 10, 500, 50), acp.GetInfomationDevice(), style);
        GUI.Label(new Rect(10, 60, 500, 200), acp.GetInfomationInstruction(), style);
        Handles.EndGUI();
    }
}
