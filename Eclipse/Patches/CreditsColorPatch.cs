using HarmonyLib;
using Reactor.Utilities;

namespace Eclipse.Patches;

[HarmonyPatch(typeof(ReactorCredits), "GetText")]
public static class CreditsColorPatch
{
    public const string CreditsColor = "#00AFFF";
    
    private static readonly string ReactorLine =
        $"<color=#fff><noparse>{EclipsePlugin.Name} {EclipsePlugin.Version}</noparse></color>";

    private static readonly string EclipseLine =
        $"<color={CreditsColor}><noparse>{EclipsePlugin.Name} {EclipsePlugin.Version}</noparse></color>";

    public static void Postfix(ref string? __result)
    {
        if (__result != null) __result = __result.Replace(ReactorLine, EclipseLine);
    }
}