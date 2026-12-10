using System.Linq;
using HarmonyLib;
using UnityEngine;

namespace Eclipse.Patches;

[HarmonyPatch(typeof(MainMenuManager), nameof(MainMenuManager.Start))]
public static class MainMenuPatch
{
    private const string TownOfUsHarmonyId = "auavengers.tou.mira";
    
    private static readonly string[] IgnoredButtons = ["AchievementsMenuButton"];
    private static readonly Color BackgroundColor = new(0f, 0.5f, 0.8f, 1f);
    private static readonly Color ButtonColor = new(0f, 0.75f, 1.5f, 1f);
    private static readonly Color ButtonPanelColor = new(0f, 0.9f, 1.1f, 1f);

    [HarmonyAfter(TownOfUsHarmonyId)]
    [HarmonyPostfix]
    public static void Postfix(MainMenuManager __instance)
    {
        var background = __instance.transform.Find("MainUI/AspectScaler/BackgroundTexture");
        var backgroundRenderer = background != null ? background.GetComponent<SpriteRenderer>() : null;
        if (backgroundRenderer != null)
        {
            backgroundRenderer.color = BackgroundColor;
        }
        foreach (var button in __instance.GetComponentsInChildren<PassiveButton>())
        {
            TintButton(button);
        }
        TintGroup(__instance.gameModeButtons);
        TintGroup(__instance.accountButtons);
        TintGroup(__instance.onlineButtons);

        if (__instance.mainButtons is { Count: > 0 } && __instance.mainButtons[0] != null)
        {
            var column = __instance.mainButtons[0].transform.parent;
            var panel = column != null ? column.parent : null;
            if (panel != null)
            {
                Tint(panel.gameObject, ButtonPanelColor);
            }
        }
        TintFriendsButton();
    }
    
    private static void TintGroup(GameObject? group)
    {
        if (group == null)
        {
            return;
        }

        foreach (var button in group.GetComponentsInChildren<PassiveButton>(true))
        {
            TintButton(button);
        }
    }
    
    private static bool TintButton(PassiveButton button)
    {
        if (IgnoredButtons.Contains(button.gameObject.name))
        {
            return false;
        }

        var inactiveTinted = Tint(button.inactiveSprites, ButtonColor);
        var activeTinted = Tint(button.activeSprites, ButtonColor);
        return inactiveTinted || activeTinted;
    }
    
    private static void TintFriendsButton()
    {
        if (!DestroyableSingleton<AccountManager>.InstanceExists)
        {
            return;
        }

        var accountTab = DestroyableSingleton<AccountManager>.Instance.accountTab;
        var signInStatus = accountTab != null ? accountTab.signInStatusComponent : null;
        var friendsButton = signInStatus != null ? signInStatus.friendsButton : null;
        if (friendsButton == null)
        {
            return;
        }

        var tinted = false;
        foreach (var button in friendsButton.GetComponentsInChildren<PassiveButton>(true))
        {
            tinted |= TintButton(button);
        }
        
        if (!tinted)
        {
            Tint(friendsButton, ButtonColor);
        }
    }
    
    private static bool Tint(GameObject? target, Color color)
    {
        var renderer = target != null ? target.GetComponent<SpriteRenderer>() : null;
        if (renderer == null)
        {
            return false;
        }

        renderer.material.color = color;
        return true;
    }
}