using MiraAPI.GameOptions;
using MiraAPI.Keybinds;
using MiraAPI.Utilities.Assets;
using Eclipse.Assets;
using Eclipse.Options.Roles.Impostor;
using Eclipse.Roles.Impostor.ImpostorPower;
using TownOfUs;
using TownOfUs.Buttons;
using TownOfUs.Utilities;
using UnityEngine;

namespace Eclipse.Buttons.Impostor;

public sealed class MarksmanRifleButton : TownOfUsRoleButton<MarksmanRole>, IDiseaseableButton
{
    public override string Name => HasBullet
        ? MiraLocaleManager.Get("Eclipse.Role.Marksman.Shoot", "Shoot")
        : MiraLocaleManager.Get("Eclipse.Role.Marksman.Reload", "Reload");

    public override BaseKeybind Keybind => Keybinds.SecondaryAction;

    public override Color TextOutlineColor => TownOfUsColors.Impostor;

    public override float Cooldown => PlayerControl.LocalPlayer.GetKillCooldown();

    public override float EffectDuration
    {
        get
        {
            var options = OptionGroupSingleton<MarksmanOptions>.Instance;
            return CurrentPhase is MarksmanPhase.Loaded or MarksmanPhase.Aiming ? options.AimTime : options.ReloadTime;
        }
    }

    public override LoadableAsset<Sprite> Sprite =>
        HasBullet ? EclipseImpAssets.MarksmanShootSprite : EclipseImpAssets.MarksmanReloadSprite;

    private bool? _shownBullet;

    private static MarksmanPhase CurrentPhase
    {
        get
        {
            var player = PlayerControl.LocalPlayer;
            return player != null && player.Data != null && player.Data.Role is MarksmanRole role
                ? role.Phase
                : MarksmanPhase.Empty;
        }
    }

    private static bool HasBullet => CurrentPhase is MarksmanPhase.Loaded or MarksmanPhase.Aiming;

    public void SetDiseasedTimer(float multiplier)
    {
        SetTimer(Cooldown * multiplier);
    }

    public override bool CanUse()
    {
        var role = Role;
        if (role == null || role.Phase is MarksmanPhase.Reloading or MarksmanPhase.Aiming)
        {
            return false;
        }

        if (MarksmanRole.LimitedShots && role.ShotsLeft <= 0)
        {
            return false;
        }

        return base.CanUse();
    }

    protected override void OnClick()
    {
        var role = Role;
        if (role == null)
        {
            return;
        }

        if (role.Phase == MarksmanPhase.Empty)
        {
            role.StartReload();
        }
        else if (role.Phase == MarksmanPhase.Loaded)
        {
            role.StartAiming();
        }
    }

    public override void OnEffectEnd()
    {
        var role = Role;
        if (role == null)
        {
            return;
        }

        var interrupted = MeetingHud.Instance != null || ExileController.Instance != null || PlayerControl.LocalPlayer!.HasDied();
        if (role.Phase == MarksmanPhase.Reloading && !interrupted)
        {
            role.FinishReload();
            SetTimer(0f);
            return;
        }

        if (role.Phase == MarksmanPhase.Aiming && !interrupted)
        {
            role.ResetToEmpty(animate: true);
            return;
        }

        role.ResetToEmpty();
    }

    protected override void FixedUpdate(PlayerControl playerControl)
    {
        base.FixedUpdate(playerControl);

        if (Button == null)
        {
            return;
        }

        var bullet = HasBullet;
        if (_shownBullet != bullet)
        {
            _shownBullet = bullet;
            OverrideName(Name);
            OverrideSprite(Sprite.LoadAsset());
        }

        var role = Role;
        if (MarksmanRole.LimitedShots && role != null)
        {
            Button.SetUsesRemaining(role.ShotsLeft);
        }
        else
        {
            Button.SetInfiniteUses();
        }
    }
}