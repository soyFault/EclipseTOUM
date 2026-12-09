using MiraAPI.GameOptions;
using MiraAPI.Modifiers;
using MiraAPI.Modifiers.Types;
using Eclipse.Modules.Marksman;
using Eclipse.Options.Roles.Impostor;
using TownOfUs.Utilities;

namespace Eclipse.Modifiers.Impostor;

public sealed class MarksmanRevealedModifier : TimedModifier
{
    private MarksmanRevealArrow? _arrow;

    private const float ArrowDelay = 0.5f;
    private bool _fading;
    private bool _arrowTried;
    public override string ModifierName => "Marksman Revealed";
    public override float Duration => OptionGroupSingleton<MarksmanOptions>.Instance.RevealDuration;

    public override bool HideOnUi => true;

    public static void Reveal(PlayerControl marksman)
    {
        if (marksman.TryGetModifier<MarksmanRevealedModifier>(out var existing))
        {
            existing.Restart();
            return;
        }

        marksman.AddModifier<MarksmanRevealedModifier>();
    }

    public override void OnActivate()
    {
        base.OnActivate();
        _fading = false;
        _arrowTried = false;
    }

    public override void FixedUpdate()
    {
        base.FixedUpdate();

        if (!_arrowTried)
        {
            if (TimerActive && Duration - TimeRemaining >= ArrowDelay)
            {
                _arrowTried = true;
                TryCreateArrow();
            }

            return;
        }

        if (_arrow != null && !_fading && IsBlockedForLocalPlayer())
        {
            _fading = true;
            _arrow.FadeOut();
        }
    }

    public override void OnDeath(DeathReason reason)
    {
        base.OnDeath(reason);
        RemoveArrow();
        _arrowTried = true;
        RemoveSelf();
    }

    public override void OnMeetingStart()
    {
        base.OnMeetingStart();
        RemoveArrow();
        RemoveSelf();
    }

    public override void OnDeactivate()
    {
        base.OnDeactivate();

        if (_arrow != null && TimerActive && !_fading)
        {
            UnityEngine.Object.Destroy(_arrow.gameObject);
        }

        _arrow = null;
    }

    private void Restart()
    {
        ResetTimer();
        StartTimer();

        _fading = false;
        if (_arrow != null)
        {
            _arrow.Restart(Duration);
            _arrow.Snap();
        }
        else
        {
            _arrowTried = false;
        }
    }

    private void TryCreateArrow()
    {
        var options = OptionGroupSingleton<MarksmanOptions>.Instance;
        if (Player.Data.IsDead || (Player.AmOwner && !options.SeesOwnArrow) || IsBlockedForLocalPlayer())
        {
            return;
        }

        _arrow = MarksmanRevealArrow.Create(Player, TimeRemaining, Player.AmOwner, options.ArrowUpdateInterval);
    }

    private void RemoveArrow()
    {
        if (_arrow != null)
        {
            UnityEngine.Object.Destroy(_arrow.gameObject);
        }

        _arrow = null;
    }

    private static bool IsBlockedForLocalPlayer()
    {
        var local = PlayerControl.LocalPlayer;
        if (local.AreCommsAffected() || local.IsHysteria())
        {
            return true;
        }

        return ShipStatus.Instance != null
               && ShipStatus.Instance.Systems.TryGetValue(SystemTypes.MushroomMixupSabotage, out var system)
               && system.TryCast<MushroomMixupSabotageSystem>() is { IsActive: true };
    }
}