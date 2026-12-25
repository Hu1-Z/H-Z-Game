using UnityEngine;

namespace HZ.Core
{
    public static class FoundationLog
    {
        public static void Info(string subsystem, string message)
        {
            Debug.Log($"[HZ/{subsystem}] {message}");
        }
    }
}
