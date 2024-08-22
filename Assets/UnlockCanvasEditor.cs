using UnityEngine;
using UnityEditor;

public class UnlockCanvasEditor : MonoBehaviour
{
    [MenuItem("Tools/Unlock Canvas")]
    private static void UnlockCanvas()
    {
        foreach (GameObject obj in Selection.gameObjects)
        {
            obj.hideFlags = HideFlags.None;
            EditorUtility.SetDirty(obj);
        }
    }
}
