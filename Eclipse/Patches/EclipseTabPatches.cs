using System.Reflection;
using Eclipse.Options;
using HarmonyLib;
using MiraAPI;
using MiraAPI.LocalSettings;

namespace Eclipse.Patches;

[HarmonyPatch]
public static class EclipseTabPatches
{
    private static readonly FieldInfo? AvailableTabsField =
        AccessTools.Field(typeof(LocalSettingsManager), "AvailableTabs");

    [HarmonyPatch(typeof(OptionsMenuBehaviour), nameof(OptionsMenuBehaviour.Start))]
    [HarmonyPrefix]
    public static void StartPrefix()
    {
        if (AvailableTabsField?.GetValue(null) is not List<LocalSettingsTab> tabs) return;

        var eclipse = LocalSettingsTabSingleton<EclipseLocalSettings>.Instance;
        if (!tabs.Remove(eclipse)) return;

        tabs.Add(eclipse);
        EclipseLocalSettings.HiddenFromMira = true;
    }

    [HarmonyPatch(typeof(OptionsMenuBehaviour), nameof(OptionsMenuBehaviour.Start))]
    [HarmonyPostfix]
    [HarmonyAfter(MiraApiPlugin.Id)]
    public static void StartPostfix(OptionsMenuBehaviour __instance)
    {
        if (!EclipseLocalSettings.HiddenFromMira) return;

        EclipseLocalSettings.HiddenFromMira = false;

        var tabs = (List<LocalSettingsTab>)AvailableTabsField!.GetValue(null)!;
        var eclipse = LocalSettingsTabSingleton<EclipseLocalSettings>.Instance;
        var tabIdx = tabs.IndexOf(eclipse);
        var offset = 0f;

        var button = eclipse.CreateTabButton(__instance, ref tabIdx, ref offset);
        button.GetComponent<TabGroup>().Content = eclipse.Content;
        button.SetActive(true);
    }
}