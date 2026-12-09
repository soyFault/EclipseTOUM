using MiraAPI.GameOptions;
using MiraAPI.Hud;
using MiraAPI.Keybinds;
using MiraAPI.Networking;
using MiraAPI.Utilities.Assets;
using Eclipse.Options.Roles.Impostor;
using Eclipse.Roles.Impostor.ImpostorPower;
using TownOfUs;
using TownOfUs.Assets;
using TownOfUs.Buttons;
using TownOfUs.Utilities;
using UnityEngine;

namespace Eclipse.Buttons.Impostor;

public sealed class MarksmanKillButton : TownOfUsKillRoleButton<MarksmanRole, PlayerControl>, IDiseaseableButton,
    IKillButton, ILegacyCapable
{
    public override string Name => TranslationController.Instance.GetStringWithDefault(StringNames.KillLabel, "Kill");
    public override BaseKeybind Keybind => Keybinds.PrimaryAction;
    public override Color TextOutlineColor => TownOfUsColors.Impostor;
    public override float Cooldown => PlayerControl.LocalPlayer.GetKillCooldown();

    public override LoadableAsset<Sprite> Sprite =>
        LegacyAssets.IsLegacy ? LegacyVanillaAssets.KillSprite : TouAssets.KillSprite;

    public override bool ZeroIsInfinite { get; set; } = true;

    public static bool SharedCooldown
    {
        get
        {
            var options = OptionGroupSingleton<MarksmanOptions>.Instance;
            return options.CanKillWithoutShooting && options.SharedCooldown.Value;
        }
    }

    public override bool Enabled(RoleBehaviour? role)
    {
        return base.Enabled(role) && OptionGroupSingleton<MarksmanOptions>.Instance.CanKillWithoutShooting;
    }

    public static void ApplySharedCooldown()
    {
        if (SharedCooldown)
        {
            CustomButtonSingleton<MarksmanKillButton>.Instance.ResetCooldownAndOrEffect();
        }
    }

    public void SetDiseasedTimer(float multiplier)
    {
        SetTimer(Cooldown * multiplier);
    }

    public override PlayerControl? GetTarget()
    {
        return MiscUtils.GetImpostorTarget(Distance);
    }

    protected override void OnClick()
    {
        if (Target == null)
        {
            return;
        }

        PlayerControl.LocalPlayer.RpcCustomMurder(Target, MeetingCheck.OutsideMeeting);

        if (SharedCooldown)
        {
            var rifle = CustomButtonSingleton<MarksmanRifleButton>.Instance;
            if (!rifle.EffectActive)
            {
                rifle.SetTimer(rifle.Cooldown);
            }
        }
    }
}