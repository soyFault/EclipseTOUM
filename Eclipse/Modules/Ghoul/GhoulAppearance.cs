using MiraAPI.GameOptions;
using TownOfUs.Options.Maps;
using TownOfUs.Utilities.Appearances;

namespace Eclipse.Modules.Ghoul;

public static class GhoulAppearance
{
    private static readonly Dictionary<byte, (PlayerControl Player, int ColorId)> Ghouls = new();
    private static readonly Dictionary<byte, PlayerControl> Disguises = new();

    private static PlayerControl? _local;
    private static PlayerPhysics _localPhysics = null!;

    public static bool AnyGhoul => Ghouls.Count > 0;

    public static void SetGhoul(PlayerControl player, bool isGhoul)
    {
        if (isGhoul) Ghouls[player.PlayerId] = (player, player.Data.DefaultOutfit.ColorId);
        else Ghouls.Remove(player.PlayerId);
    }

    public static void SetDisguise(PlayerControl player, PlayerControl? target)
    {
        if (target == null) Disguises.Remove(player.PlayerId);
        else Disguises[player.PlayerId] = target;
    }

    public static void Reset()
    {
        Ghouls.Clear();
        Disguises.Clear();
        _local = null;
    }

    public static bool IsGhoul(byte playerId)
    {
        return Ghouls.TryGetValue(playerId, out var ghoul) && ghoul.Player.m_CachedPtr != IntPtr.Zero;
    }

    public static bool IsGhoulColor(int colorId)
    {
        foreach (var ghoul in Ghouls.Values)
            if (ghoul.ColorId == colorId && ghoul.Player.m_CachedPtr != IntPtr.Zero) return true;

        return false;
    }

    public static bool LooksGhoul(PlayerControl? player)
    {
        if (player == null || player.Data == null) return false;

        return LooksGhoul(player, player.MyPhysics);
    }

    public static bool LooksGhoul(PlayerControl player, PlayerPhysics physics)
    {
        if (Ghouls.Count == 0) return false;

        var looksLike = player.PlayerId;
        if (Disguises.TryGetValue(looksLike, out var target) && target.m_CachedPtr != IntPtr.Zero)
            looksLike = target.PlayerId;

        if (!IsGhoul(looksLike)) return false;

        if (physics.bodyType != PlayerBodyTypes.Normal) return false;

        switch (player.GetAppearanceType())
        {
            case TownOfUsAppearances.MushroomMixUp:
                return false;

            case TownOfUsAppearances.Camouflage:
                return !OptionGroupSingleton<AdvancedSabotageOptions>.Instance.HidePlayerSizeInCamo.Value;
        }

        return true;
    }

    public static bool LocalLooksGhoul()
    {
        if (Ghouls.Count == 0) return false;

        var player = PlayerControl.LocalPlayer;
        if (player is null) return false;

        if (!ReferenceEquals(player, _local))
        {
            _local = player;
            _localPhysics = player.MyPhysics;
        }

        return LooksGhoul(player, _localPhysics);
    }
}