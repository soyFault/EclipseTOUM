using Eclipse.Assets;
using Eclipse.Modules.Ghoul;
using Eclipse.Options.Modifiers.Universal;
using MiraAPI.GameOptions;
using MiraAPI.Hud;
using MiraAPI.Modifiers;
using MiraAPI.Networking;
using MiraAPI.Utilities;
using TownOfUs.Modifiers;
using TownOfUs.Networking;
using UnityEngine;

namespace Eclipse.Modifiers.Game.Universal;

public sealed class ClumsyFallModifier(int variant, bool deadly) : BaseModifier
{
    private const float FallSoundVolume = 0.35f;
    private const float FallSoundPitchVariation = 0.12f;
    private const float DefaultPlayerScale = 0.7f;
    private const float SizePitchStrength = 1f;
    private const float FallSoundMaxDistance = 6f;
    private const float DeathAdvance = 0.15f;
    private const float SafetyMargin = 1.5f;
    private AnimationClip? _clip;
    private bool _finishedNaturally;
    private bool _deathSent;
    private float _elapsed;
    private List<CustomActionButton>? _pausedButtons;

    public override string ModifierName => "Clumsy Fall";
    public override bool HideOnUi => true;

    public override void OnActivate()
    {
        _clip = ChooseClip();
        
        if (Player.Data.IsDead || MeetingHud.Instance || Player.MyPhysics.DoingCustomAnimation)
        {
            RemoveSelf();
            return;
        }
 
        Player.MyPhysics.body.velocity = Vector2.zero;
        Player.NetTransform.Halt();

        if (Player.AmOwner && OptionGroupSingleton<ClumsyOptions>.Instance.AffectsCooldowns.Value)
        {
            _pausedButtons = PauseButtons();
        }

        Player.cosmetics.SetBodyCosmeticsVisible(false);
        Player.AnimateCustom(_clip);

        PlayFallSound();

        if (!Player.MyPhysics.DoingCustomAnimation)
        {
            RemoveSelf();
        }
    }

    public override void FixedUpdate()
    {
        base.FixedUpdate();

        if (_clip == null)
        {
            return;
        }

        _elapsed += Time.fixedDeltaTime;

        if (deadly && !_deathSent && _elapsed >= _clip.length - DeathAdvance)
        {
            _deathSent = true;
            KillIfHost();
        }

        if (!Player.MyPhysics.DoingCustomAnimation || _elapsed > _clip.length + SafetyMargin)
        {
            _finishedNaturally = true;
            RemoveSelf();
        }
    }

    public override void OnDeactivate()
    {
        CancelAnimation();

        if (_pausedButtons == null)
        {
            return;
        }

        ResumeButtons(_pausedButtons);

        if (_finishedNaturally && !deadly && !Player.Data.IsDead)
        {
            var seconds = OptionGroupSingleton<ClumsyOptions>.Instance.CooldownPenalty.Value;
            ApplyButtonPenalty(_pausedButtons, seconds);
            ApplyKillPenalty(seconds);
        }

        _pausedButtons = null;
    }

    public override void OnDeath(DeathReason reason) => RemoveSelf();

    public override void OnMeetingStart() => RemoveSelf();

    private AnimationClip ChooseClip()
    {
        if (GhoulAppearance.LooksGhoul(Player))
        {
            return (variant == 2 ? EclipseAnimations.ClumsyFall2Ghoul : EclipseAnimations.ClumsyFall1Ghoul).LoadAsset();
        }

        return (variant == 2 ? EclipseAnimations.ClumsyFall2 : EclipseAnimations.ClumsyFall1).LoadAsset();
    }

    private void CancelAnimation()
    {
        if (Player && Player.MyPhysics && Player.MyPhysics.DoingCustomAnimation)
        {
            Player.MyPhysics.Animations.Animator.Stop();
        }
    }

    private void PlayFallSound()
    {
        EclipseAudio.PlaySoundAt(EclipseAudio.ClumsyFallThud, Player.GetTruePosition(), 0f, FallSoundMaxDistance,
            volume: FallSoundVolume, pitchVariation: FallSoundPitchVariation, pitch: GetSizePitch());
    }
    
    private float GetSizePitch()
    {
        var ratio = DefaultPlayerScale / Mathf.Max(0.01f, Player.transform.localScale.x);
        return Mathf.Clamp(Mathf.Pow(ratio, SizePitchStrength), 0.5f, 2f);
    }

    private void KillIfHost()
    {
        if (!PlayerControl.LocalPlayer.IsHost())
        {
            return;
        }

        if (Player.Data.IsDead || MeetingHud.Instance || ExileController.Instance || Player.HasModifier<InvulnerabilityModifier>())
        {
            return;
        }

        Player.RpcSpecialMurder(
            Player,
            MeetingCheck.OutsideMeeting,
            isIndirect: true,
            ignoreShield: true,
            resetKillTimer: false,
            teleportMurderer: false,
            showKillAnim: false,
            playKillSound: false,
            causeOfDeath: "Clumsy");
    }
    
    private static List<CustomActionButton> PauseButtons()
    {
        var paused = new List<CustomActionButton>();
        var role = PlayerControl.LocalPlayer.Data.Role;

        foreach (var button in CustomButtonManager.Buttons)
        {
            if (button.Button == null || !button.Button.isActiveAndEnabled || !button.Enabled(role))
            {
                continue;
            }

            if (button.TimerPaused || button.EffectActive)
            {
                continue;
            }

            button.SetTimerPaused(true);
            paused.Add(button);
        }

        return paused;
    }

    private static void ResumeButtons(List<CustomActionButton> paused)
    {
        foreach (var button in paused)
        {
            button.SetTimerPaused(false);
        }
    }

    private static void ApplyButtonPenalty(List<CustomActionButton> buttons, float seconds)
    {
        foreach (var button in buttons)
        {
            if (button.Timer <= 0f && (!button.LimitedUses || button.UsesLeft > 0))
            {
                button.SetTimer(seconds);
            }
        }
    }

    private static void ApplyKillPenalty(float seconds)
    {
        var player = PlayerControl.LocalPlayer;
        if (player.Data.Role.CanUseKillButton && player.killTimer <= 0f)
        {
            player.SetKillTimer(seconds);
        }
    }
}