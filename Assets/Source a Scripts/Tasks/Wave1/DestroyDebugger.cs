using UnityEngine;
using System.Diagnostics;
using Debug = UnityEngine.Debug;

public static class DestroyDebugger
{
    public static void SafeDestroy(Object obj)
    {
        StackTrace trace = new StackTrace(true);
        Debug.LogError($"[DestroyDebugger] Destroy được gọi cho {obj.name} lúc {Time.time}\n{trace}");
        Object.Destroy(obj);
    }
}
