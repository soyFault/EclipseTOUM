using System.Linq;
using Eclipse.Modules;
using Eclipse.Options;
using HarmonyLib;
using UnityEngine;

namespace Eclipse.Patches;

[HarmonyPatch(typeof(MainMenuManager), nameof(MainMenuManager.Start))]
public static class MainMenuPatch
{
    private const string TownOfUsHarmonyId = "auavengers.tou.mira";
    
    private static readonly string[] IgnoredButtons = ["AchievementsMenuButton"];
    private static readonly Color BackgroundColor = new(0f, 0.5f, 0.8f, 1f);
    internal static readonly Color ButtonColor = new(0f, 0.75f, 1.5f, 1f);
    private static readonly Color ButtonPanelColor = new(0f, 0.9f, 1.1f, 1f);
    private static readonly Color BackgroundOnBlueColor = new(1f, 0.667f, 0.533f, 1f);
    private static readonly SpritePartSwap MenuParts = new("EclipseMenu");

    [HarmonyAfter(TownOfUsHarmonyId)]
    [HarmonyPostfix]
    public static void Postfix(MainMenuManager __instance)
    {
        UiTextureSwap.Apply();

        var background = __instance.transform.Find("MainUI/AspectScaler/BackgroundTexture").GetComponent<SpriteRenderer>();
        background.color = IsSwapped(background) ? BackgroundOnBlueColor : BackgroundColor;

        foreach (var button in __instance.GetComponentsInChildren<PassiveButton>())
        {
            TintButton(button);
        }
        TintGroup(__instance.gameModeButtons);
        TintGroup(__instance.accountButtons);

        TintScreen(__instance.onlineButtons);
        TintScreen(__instance.enterCodeButtons);
        TintScreen(__instance.redeemCodeContainer.gameObject);

        foreach (var renderer in __instance.onlineButtons.GetComponentsInChildren<SpriteRenderer>(true))
        {
            MenuParts.Apply(renderer);
        }

        Tint(__instance.mainButtons[0].transform.parent.parent.gameObject, ButtonPanelColor);

        var friendsButton = DestroyableSingleton<AccountManager>.Instance.accountTab.signInStatusComponent.friendsButton;
        TintButton(friendsButton.GetComponent<PassiveButton>());
    }

    private static void TintScreen(GameObject screen)
    {
        TintGroup(screen);
        foreach (var rollover in screen.GetComponentsInChildren<ButtonRolloverHandler>(true))
        {
            TintRenderer(rollover.Target);
            TintRenderer(rollover.Target2);
        }
    }

    internal static void TintRenderer(SpriteRenderer? renderer)
    {
        if (renderer != null && !IsSwapped(renderer))
        {
            renderer.material.color = ButtonColor;
        }
    }

    private static bool IsSwapped(SpriteRenderer renderer)
    {
        return renderer.sprite != null && UiTextureSwap.IsSwapped(renderer.sprite.texture);
    }
    
    private static void TintGroup(GameObject group)
    {
        foreach (var button in group.GetComponentsInChildren<PassiveButton>(true))
        {
            TintButton(button);
        }
    }
    
    private static void TintButton(PassiveButton button)
    {
        if (IgnoredButtons.Contains(button.gameObject.name))
        {
            return;
        }

        Tint(button.inactiveSprites, ButtonColor);
        Tint(button.activeSprites, ButtonColor);
    }

    private static void Tint(GameObject? target, Color color)
    {
        var renderer = target != null ? target.GetComponent<SpriteRenderer>() : null;
        if (renderer != null && !IsSwapped(renderer))
        {
            renderer.material.color = color;
        }
    }
}