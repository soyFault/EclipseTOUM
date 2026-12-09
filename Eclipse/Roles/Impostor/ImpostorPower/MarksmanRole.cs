using System.Collections;
using Il2CppInterop.Runtime.Attributes;
using MiraAPI.GameOptions;
using MiraAPI.Hud;
using MiraAPI.Networking;
using MiraAPI.Patches.Stubs;
using MiraAPI.Roles;
using MiraAPI.Utilities.Assets;
using Eclipse.Assets;
using Eclipse.Buttons.Impostor;
using Eclipse.Modifiers.Impostor;
using Eclipse.Modules.Marksman;
using Eclipse.Options.Roles.Impostor;
using Reactor.Networking.Attributes;
using Reactor.Networking.Rpc;
using Reactor.Utilities;
using TownOfUs.Extensions;
using TownOfUs.Modules.Wiki;
using TownOfUs.Networking;
using TownOfUs.Roles;
using TownOfUs.Utilities;
using UnityEngine;

namespace Eclipse.Roles.Impostor.ImpostorPower;

public sealed class MarksmanRole(IntPtr cppPtr)
    : ImpostorRole(cppPtr), ITownOfUsRole, IWikiDiscoverable, IDoomable
{
    private bool _frozeMovement;
    private MarksmanZoom? _zoom;
    private MarksmanScope? _scope;
    private AudioSource? _wind;
    private readonly MarksmanWalls _walls = new();

    private const float ZoomOutSeconds = 0.5f;
    private const float ZoomBackSeconds = 0.45f;
    
    private const float ShotFalloffStart = 7f;
    private const float ShotFalloffEnd = 50f;
    private const float ShotMinVolume = 0.5f;
    
    public DoomableType DoomHintType => DoomableType.Hunter;
    public string IdPrefix => "Eclipse.Role";
    public string IdPart => "Marksman";

    public Color RoleColor => Palette.ImpostorRed;
    public ModdedRoleTeams Team => ModdedRoleTeams.Impostor;
    public RoleAlignment RoleAlignment => RoleAlignment.ImpostorPower;

    public CustomRoleConfiguration Configuration => new(this)
    {
        CanUseVent = OptionGroupSingleton<MarksmanOptions>.Instance.CanVent,
        UseVanillaKillButton = false,
        IntroSound = EclipseAudio.MarksmanIntro,
        IconTmp = TmpSpriteUtils.CreateSpriteAsset(EclipseRoleIcons.Marksman.LoadAsset(), "Eclipse.Role.Impostor.Marksman", 1.45f),
        Icon = EclipseRoleIcons.Marksman,
        MaxRoleCount = 1,
    };

    public bool HasImpostorVision => OptionGroupSingleton<MarksmanOptions>.Instance.ImpostorVision;

    [HideFromIl2Cpp]
    public MarksmanPhase Phase { get; private set; } = MarksmanPhase.Empty;
    
    public bool IsAiming => Phase == MarksmanPhase.Aiming;

    public float AimVisionFactor =>
        IsAiming && _zoom != null
            ? Mathf.Lerp(1f, OptionGroupSingleton<MarksmanOptions>.Instance.AimVision, _zoom.Progress)
            : 1f;
    public int ShotsLeft { get; private set; }
    
    public byte LastShotTargetId { get; set; } = byte.MaxValue;

    public static bool LimitedShots => OptionGroupSingleton<MarksmanOptions>.Instance.CanKillWithoutShooting;

    public string GetAdvancedDescription()
    {
        return MiraLocaleManager.Get($"{IdPrefix}.{IdPart}.WikiDescription") + MiscUtils.AppendOptionsText(GetType());
    }

    [HideFromIl2Cpp]
    public List<CustomButtonWikiDescription> Abilities =>
    [
        new(MiraLocaleManager.Get($"{IdPrefix}.{IdPart}.Reload", "Reload"),
            MiraLocaleManager.Get($"{IdPrefix}.{IdPart}.Reload.WikiDescription"),
            EclipseImpAssets.MarksmanReloadSprite),
        new(MiraLocaleManager.Get($"{IdPrefix}.{IdPart}.Shoot", "Shoot"),
            MiraLocaleManager.Get($"{IdPrefix}.{IdPart}.Shoot.WikiDescription"),
            EclipseImpAssets.MarksmanShootSprite),
    ];

    public override void Initialize(PlayerControl player)
    {
        RoleBehaviourStubs.Initialize(this, player);
        Phase = MarksmanPhase.Empty;
        LastShotTargetId = byte.MaxValue;
        ShotsLeft = (int)OptionGroupSingleton<MarksmanOptions>.Instance.Shots.Value;
    }

    public override void OnDeath(DeathReason reason)
    {
        RoleBehaviourStubs.OnDeath(this, reason);
        ResetToEmpty();
    }

    public override void Deinitialize(PlayerControl targetPlayer)
    {
        RoleBehaviourStubs.Deinitialize(this, targetPlayer);
        ResetToEmpty();
    }

    [HideFromIl2Cpp]
    public void StartReload()
    {
        Phase = MarksmanPhase.Reloading;
        Freeze();
        EclipseAudio.PlaySound(EclipseAudio.MarksmanReload, 0.8f);
    }

    [HideFromIl2Cpp]
    public void FinishReload()
    {
        Phase = MarksmanPhase.Loaded;
        Unfreeze();
    }

    [HideFromIl2Cpp]
    public void StartAiming()
    {
        Phase = MarksmanPhase.Aiming;
        Freeze();

        _zoom?.Restore();
        _zoom = new MarksmanZoom();
        _zoom.Begin();
        _walls.Hide();

        _wind = EclipseAudio.PlaySound(EclipseAudio.MarksmanWind, 0.6f, loop: true);
        
        CustomButtonSingleton<MarksmanRifleButton>.Instance.SetTimerPaused(true);

        Coroutines.Start(CoAim());
    }

    [HideFromIl2Cpp]
    public void EndAiming(bool animate)
    {
        _scope?.Destroy();
        _scope = null;

        _walls.Restore();

        if (_wind != null)
        {
            _wind.Stop();
            _wind = null;
        }

        if (Player != null && Player.AmOwner)
        {
            CustomButtonSingleton<MarksmanRifleButton>.Instance.SetTimerPaused(false);
        }
        
        var multiplier = OptionGroupSingleton<MarksmanOptions>.Instance.ZoomSize;
        var wasAiming = Phase == MarksmanPhase.Aiming;
        Unfreeze();
        Phase = MarksmanPhase.Empty;

        if (_zoom == null)
        {
            return;
        }

        if (animate && wasAiming && _zoom.IsZoomed)
        {
            Coroutines.Start(_zoom.CoZoomBack(multiplier, ZoomBackSeconds));
        }
        else
        {
            _zoom.Restore();
            _zoom = null;
        }
    }

    [HideFromIl2Cpp]
    public void ResetToEmpty()
    {
        EndAiming(animate: false);
    }

    [HideFromIl2Cpp]
    public void AddShots(int amount)
    {
        if (LimitedShots && amount > 0)
        {
            ShotsLeft += amount;
        }
    }
    
    [HideFromIl2Cpp]
    private bool CanShoot(PlayerControl target)
    {
        var me = Player;
        if (Phase != MarksmanPhase.Aiming || me == null || target == null || target.Data == null || target == me)
        {
            return false;
        }

        if (!IsValidTarget(target.Data))
        {
            return false;
        }

        if (target.IsInTargetingAnimState())
        {
            return false;
        }

        if (IsInSporeCloud(target))
        {
            return false;
        }

        var from = me.GetTruePosition();
        var to = target.GetTruePosition();
        var viewDistance = me.lightSource != null ? me.lightSource.ViewDistance : 0f;
        return Vector2.Distance(from, to) <= viewDistance;
    }
    
    private static bool IsInSporeCloud(PlayerControl target)
    {
        var fungle = ShipStatus.Instance != null ? ShipStatus.Instance.TryCast<FungleShipStatus>() : null;
        if (fungle == null)
        {
            return false;
        }

        var feet = target.GetTruePosition();
        foreach (var mushroom in fungle.sporeMushrooms.Values)
        {
            if (mushroom == null || mushroom.sporeMask == null || !mushroom.sporeMask.activeInHierarchy)
            {
                continue;
            }

            var mask = mushroom.sporeMask.GetComponentInChildren<Renderer>();
            if (mask == null)
            {
                continue;
            }

            var bounds = mask.bounds;
            var offset = new Vector2((feet.x - bounds.center.x) / bounds.extents.x, (feet.y - bounds.center.y) / bounds.extents.y);
            if (offset.sqrMagnitude <= 1f)
            {
                return true;
            }
        }

        return false;
    }

    [MethodRpc((uint)EclipseRpc.MarksmanShot, LocalHandling = RpcLocalHandling.Before)]
    private static void RpcMarksmanShot(PlayerControl marksman)
    {
        if (marksman == null || marksman.Data == null || marksman.Data.IsDead || marksman.Data.Role is not MarksmanRole)
        {
            return;
        }

        EclipseAudio.PlaySoundAt(EclipseAudio.MarksmanShot, marksman.GetTruePosition(), ShotFalloffStart, ShotFalloffEnd, ShotMinVolume);

        MarksmanRevealedModifier.Reveal(marksman);
    }

    [HideFromIl2Cpp]
    public void Shoot(PlayerControl target)
    {
        if (!CanShoot(target))
        {
            return;
        }

        RpcMarksmanShot(Player);

        if (LimitedShots)
        {
            ShotsLeft = Mathf.Max(0, ShotsLeft - 1);
        }

        LastShotTargetId = target.PlayerId;
        
        Player.RpcSpecialMurder(
            target,
            MeetingCheck.OutsideMeeting,
            isIndirect: false,
            ignoreShield: false,
            resetKillTimer: false,
            teleportMurderer: false,
            causeOfDeath: "Marksman");

        CustomButtonSingleton<MarksmanRifleButton>.Instance.ResetCooldownAndOrEffect();
        MarksmanKillButton.ApplySharedCooldown();
    }
    
    [HideFromIl2Cpp]
    private IEnumerator CoAim()
    {
        var zoom = _zoom;
        var options = OptionGroupSingleton<MarksmanOptions>.Instance;

        if (zoom != null)
        {
            var zoomOut = zoom.CoZoomOut(options.ZoomSize, ZoomOutSeconds);
            while (Phase == MarksmanPhase.Aiming && zoomOut.MoveNext())
            {
                HoldStill();
                _walls.KeepHidden();
                yield return zoomOut.Current;
            }
        }

        if (Phase != MarksmanPhase.Aiming || Player == null)
        {
            yield break;
        }

        CustomButtonSingleton<MarksmanRifleButton>.Instance.SetTimerPaused(false);
        _scope = new MarksmanScope(options.ZoomSize, CanShoot);

        yield return null;

        while (Phase == MarksmanPhase.Aiming && _scope != null && Player != null)
        {
            HoldStill();
            _walls.KeepHidden();

            var hit = _scope.Frame();
            if (hit != null)
            {
                Shoot(hit);
            }

            yield return null;
        }
    }
    
    private void Freeze()
    {
        if (Player == null || !Player.AmOwner)
        {
            return;
        }

        if (Player.moveable)
        {
            Player.moveable = false;
            _frozeMovement = true;
        }

        HoldStill();
        Player.NetTransform.Halt();
    }

    private void HoldStill()
    {
        if (Player != null && Player.MyPhysics != null && Player.MyPhysics.body != null)
        {
            Player.MyPhysics.body.velocity = Vector2.zero;
        }
    }

    private void Unfreeze()
    {
        if (_frozeMovement && Player != null)
        {
            Player.moveable = true;
        }

        _frozeMovement = false;
    }
}

public enum MarksmanPhase
{
    Empty,
    Reloading,
    Loaded,
    Aiming,
}