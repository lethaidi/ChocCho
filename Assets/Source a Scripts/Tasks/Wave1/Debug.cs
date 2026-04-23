using UnityEngine;
using UnityEngine.SceneManagement;
using System.Diagnostics;
using Debug = UnityEngine.Debug;

public class DestroyLogger : MonoBehaviour
{
    void OnDestroy()
    {
        string reason = "Không rõ";

        if (!gameObject.scene.isLoaded)
            reason = "Scene bị unload";
        else if (transform.parent == null)
            reason = "Obj root bị Destroy trực tiếp";
        else
            reason = $"Có thể bị huỷ theo cha: {transform.parent.name}";

        StackTrace trace = new StackTrace(true);
        Debug.LogError(
            $"[DestroyLogger] {gameObject.name} bị Destroy lúc {Time.time} giây\n" +
            $"Nguyên nhân: {reason}\n" +
            $"Scene: {gameObject.scene.name}\n" +
            $"Callstack:\n{trace}"
        );
    }
}
