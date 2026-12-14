using System;
using UnityEngine;
using UnityEngine.Scripting;

// Nothing references this assembly, so without this IL2CPP code stripping removes it and the bridge never runs.
[assembly: AlwaysLinkAssembly]

namespace TapMind.CustomAdapter
{
    /// <summary>
    /// Marks the native TapMind Android adapter as installed through this Unity package.
    /// Runs by itself before the first scene loads, so the publisher calls nothing.
    /// The native adapter then reports "25.4.x.x.x" instead of "1.4.x.x.x" (native Android AdMob).
    /// </summary>
    [Preserve]
    internal static class TapMindWrapperVersionBridge
    {
        // Wrapper code for the Unity AdMob package. "1" is native Android AdMob.
        private const string UnityAdmobWrapperCode = "25";

        private const string WrapperVersionClass = "com.tapminds.sdk.WrapperVersion";

        [Preserve]
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void SetWrapperVersion()
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            try
            {
                using (var wrapperVersion = new AndroidJavaClass(WrapperVersionClass))
                {
                    wrapperVersion.CallStatic("set", UnityAdmobWrapperCode);
                }
            }
            catch (Exception e)
            {
                Debug.LogWarning("[TapMind] Could not set wrapper version: " + e.Message);
            }
#endif
        }
    }
}
