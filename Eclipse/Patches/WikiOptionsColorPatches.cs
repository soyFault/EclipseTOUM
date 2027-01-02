using System.Reflection;
using Eclipse.Modules;
using HarmonyLib;
using MiraAPI.Utilities;

namespace Eclipse.Patches;

[HarmonyPatch]
public static class WikiOptionsColorPatches
{
    private const string MiraTurquoise = "#29D7B5";
    private const string ThemeBlue = "#00AFFF";
    
    [HarmonyPrepare]
    public static bool Prepare()
    {
        return BlueTheme.Enabled;
    }
    
// Yeah, I'm lazy and I don't want to keep adding overloads to the patches for a single word written in turquoise every time Mira API adds another GetOptionsText lol so I'm targeting all of em with this    

    [HarmonyTargetMethods]
    public static IEnumerable<MethodBase> TargetMethods()
    {
        return AccessTools.GetDeclaredMethods(typeof(Helpers))
            .Where(method => method.Name == nameof(Helpers.GetOptionsText));
    }

    [HarmonyPostfix]
    public static void Postfix(ref string __result)
    {
        __result = __result.Replace(MiraTurquoise, ThemeBlue, StringComparison.Ordinal);
    }
}