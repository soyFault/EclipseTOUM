using System.Globalization;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Unity.IL2CPP;
using CorsacCosmetics;
using Eclipse.Cosmetics;
using HarmonyLib;
using MiraAPI;
using MiraAPI.PluginLoading;
using Reactor;
using Reactor.Networking;
using Reactor.Networking.Attributes;
using Reactor.Utilities;
using TownOfUs;

namespace Eclipse;

[BepInAutoPlugin("fault.eclipse", "Eclipse")]
[BepInProcess("Among Us.exe")]
[BepInDependency(ReactorPlugin.Id)]
[BepInDependency(MiraApiPlugin.Id)]
[BepInDependency(TownOfUsPlugin.Id)]
[BepInDependency(CorsacCosmeticsPlugin.Id)]
[ReactorModFlags(ModFlags.RequireOnAllClients)]
public partial class EclipsePlugin : BasePlugin, IMiraPlugin
{
    /// <summary>
    ///     Gets the specified Culture for string manipulations.
    /// </summary>
    public static CultureInfo Culture => TownOfUsPlugin.Culture;

    /// <summary>
    ///     Determines if the current build is a dev build or not. This will change certain visuals as well as always grab news
    ///     locally to be up to date.
    /// </summary>
    public static bool IsDevBuild => true;

    public Harmony Harmony { get; } = new(Id);

    /// <inheritdoc />
    public string OptionsTitleText => "Eclipse";

    /// <inheritdoc />
    public ConfigFile GetConfigFile()
    {
        return Config;
    }

    public override void Load()
    {
        ReactorCredits.Register("Eclipse", Version, IsDevBuild, ReactorCredits.AlwaysShow);
        MiraLocaleManager.Register("fault.eclipse", typeof(EclipsePlugin).Assembly);
        Harmony.PatchAll();
        EclipsePets.Register();
    }
}