using AmongUs.QuickChat;
using HarmonyLib;
using UnityEngine;

namespace Eclipse.Patches;

[HarmonyPatch]
public static class UiColorPatches
{
    private static readonly Color RoomCodeColor = new(0.2f, 0.7f, 1f, 1f);

    private static readonly Color ShineColor = new(0.7f, 0.9f, 1.15f, 1f);

    private static readonly Color StartColor = new(0f, 0.68f, 1f, 1f);
    private static readonly Color StartHighlightColor = new(0.45f, 0.85f, 1f, 1f);

    [HarmonyPatch(typeof(CreateGameOptions), nameof(CreateGameOptions.Start))]
    [HarmonyPostfix]
    public static void CreateGameOptionsStartPostfix(CreateGameOptions __instance)
    {
        foreach (var button in __instance.GetComponentsInChildren<PassiveButton>(true))
        {
            switch (button.name)
            {
                case "BackButton":
                case "CreateGame":
                    TintStates(button.transform, "Inactive", "Highlight");
                    break;

                case "GeneralButton":
                case "ChatButton":
                    TintStates(button.transform, "Inactive", "Highlight", "SelectedInactive", "SelectedIHighlight");
                    break;
            }
        }

        foreach (var renderer in __instance.GetComponentsInChildren<SpriteRenderer>(true))
        {
            var isRegionList = renderer.name == "Background" && renderer.transform.parent.name == "ServerDropdown";
            if (renderer.name is "Check" or "UI_Scrollbar" || isRegionList)
            {
                MainMenuPatch.TintRenderer(renderer);
            }
        }
    }

    [HarmonyPatch(typeof(GameOptionsMapPicker), nameof(GameOptionsMapPicker.SetupMapButtons))]
    [HarmonyPostfix]
    public static void SetupMapButtonsPostfix(GameOptionsMapPicker __instance)
    {
        foreach (var mapButton in __instance.MapButtons)
        {
            foreach (var state in new[] { "Selected", "SelectedInactive", "Hover" })
            {
                var child = mapButton.transform.Find(state);

                MainMenuPatch.TintRenderer(child.GetComponent<SpriteRenderer>());

                var check = child.Find("Check");
                if (check != null)
                {
                    MainMenuPatch.TintRenderer(check.GetComponent<SpriteRenderer>());
                }
            }
        }
    }

    [HarmonyPatch(typeof(LanguagePicker), nameof(LanguagePicker.SetupLanguageButtons))]
    [HarmonyPostfix]
    public static void SetupLanguageButtonsPostfix(LanguagePicker __instance)
    {
        foreach (var renderer in __instance.GetComponentsInChildren<SpriteRenderer>(true))
        {
            if (renderer.name == "Check")
            {
                MainMenuPatch.TintRenderer(renderer);
            }
        }
    }

    [HarmonyPatch(typeof(GameStartManager), nameof(GameStartManager.Start))]
    [HarmonyPostfix]
    public static void GameStartManagerStartPostfix(GameStartManager __instance)
    {
        UiTextureSwap.Apply();

        var start = __instance.StartButton.transform;
        start.Find("Inactive").GetComponent<SpriteRenderer>().color = StartColor;
        start.Find("Highlight").GetComponent<SpriteRenderer>().color = StartHighlightColor;
        TintShine(start.Find("Inactive"));
        TintShine(start.Find("Highlight"));

        foreach (var buttons in new[] { __instance.HostInfoPanelButtons, __instance.ClientInfoPanelButtons })
        {
            foreach (var button in buttons.GetComponentsInChildren<PassiveButton>(true))
            {
                TintStates(button.transform, "Inactive", "Highlight", "Selected");
            }
        }

        TintStates(__instance.GameRoomButton.transform, "Inactive", "Active");
        __instance.GameRoomNameCode.color = RoomCodeColor;
    }

    private static readonly HashSet<int> TintedScrollbars = new();

    [HarmonyPatch(typeof(Scroller), nameof(Scroller.UpdateScrollBars))]
    [HarmonyPostfix]
    public static void UpdateScrollBarsPostfix(Scroller __instance)
    {
        TintScrollbar(__instance.ScrollbarY);
        TintScrollbar(__instance.ScrollbarX);
    }

    private static void TintScrollbar(Scrollbar? scrollbar)
    {
        if (scrollbar != null && TintedScrollbars.Add(scrollbar.GetInstanceID()))
        {
            MainMenuPatch.TintRenderer(scrollbar.graphic);
        }
    }

    [HarmonyPatch(typeof(GameOptionButton), nameof(GameOptionButton.ReceiveMouseOver))]
    [HarmonyPatch(typeof(GameOptionButton), nameof(GameOptionButton.ReceiveClickDown))]
    [HarmonyPrefix]
    public static void GameOptionButtonPrefix(GameOptionButton __instance)
    {
        __instance.interactableHoveredColor = ToBlue(__instance.interactableHoveredColor);
        __instance.interactableClickColor = ToBlue(__instance.interactableClickColor);
        __instance.uninteractableHoveredColor = ToBlue(__instance.uninteractableHoveredColor);
        __instance.uninteractableClickColor = ToBlue(__instance.uninteractableClickColor);
    }

    [HarmonyPatch(typeof(ToggleOption), nameof(ToggleOption.Initialize))]
    [HarmonyPostfix]
    public static void ToggleOptionInitializePostfix(ToggleOption __instance)
    {
        var check = __instance.CheckMark;
        check.color = ToBlue(check.color);

        var box = check.transform.parent.Find("ActiveSprite");
        if (box == null) return;

        var boxRenderer = box.GetComponent<SpriteRenderer>();
        boxRenderer.color = ToBlue(boxRenderer.color);
    }

    [HarmonyPatch(typeof(AbstractQuickChatMenuPhrasesPageButton), nameof(AbstractQuickChatMenuPhrasesPageButton.Setup))]
    [HarmonyPostfix]
    public static void QuickChatButtonSetupPostfix(AbstractQuickChatMenuPhrasesPageButton __instance)
    {
        foreach (var renderer in __instance.GetComponentsInChildren<SpriteRenderer>(true))
        {
            renderer.color = ToBlue(renderer.color);
        }

        foreach (var rollover in __instance.GetComponentsInChildren<ButtonRolloverHandler>(true))
        {
            rollover.OverColor = ToBlue(rollover.OverColor);
            rollover.OutColor = ToBlue(rollover.OutColor);
            rollover.UnselectedColor = ToBlue(rollover.UnselectedColor);
        }
    }

    [HarmonyPatch(typeof(MiraAPI.Utilities.Helpers), nameof(MiraAPI.Utilities.Helpers.GetOptionsText))]
    [HarmonyPostfix]
    public static void GetOptionsTextPostfix(ref string __result)
    {
        __result = __result.Replace("#29D7B5", "#00AFFF", StringComparison.Ordinal);
    }

    private static Color ToBlue(Color color)
    {
        Color.RGBToHSV(color, out var hue, out var saturation, out var value);
        var degrees = hue * 360f;
        if (degrees is < 150f or > 192f || saturation < 0.1f)
        {
            return color;
        }

        var paleness = Mathf.Clamp01((0.35f - saturation) / 0.1f);
        var newSaturation = Mathf.Lerp(1f, Mathf.Min(1f, saturation * 1.22f), paleness);
        var newValue = Mathf.Lerp(Mathf.Min(1f, value * 1.45f), value, paleness);
        var blue = Color.HSVToRGB((199f + degrees - 169f) / 360f, newSaturation, newValue);
        blue.a = color.a;
        return blue;
    }

    private static void TintStates(Transform button, params string[] states)
    {
        foreach (var state in states)
        {
            var child = button.Find(state);
            if (child == null)
            {
                continue;
            }

            MainMenuPatch.TintRenderer(child.GetComponent<SpriteRenderer>());
            TintShine(child);
        }
    }

    private static void TintShine(Transform state)
    {
        var shine = state.Find("Shine");
        if (shine != null)
        {
            shine.GetComponent<SpriteRenderer>().material.color = ShineColor;
        }
    }
}