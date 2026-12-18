using System.Diagnostics.CodeAnalysis;

namespace Eclipse.Modules;

public static class UnityObjectExtensions
{
    public static bool IsAlive([NotNullWhen(true)] this UnityEngine.Object? obj)
    {
        return obj is not null && obj.m_CachedPtr != IntPtr.Zero;
    }
}