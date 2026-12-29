using System.Globalization;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Unity.IL2CPP;
using CorsacCosmetics;
using Eclipse.Cosmetics;
using Eclipse.Modules;
using Eclipse.Options;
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
    public static CultureInfo Culture => TownOfUsPlugin.Culture;

    public static bool IsDevBuild => Version.Contains("-dev", StringComparison.OrdinalIgnoreCase);

    public Harmony Harmony { get; } = new(Id);
    
    public string OptionsTitleText => "Eclipse";
    
    public string CustomOptionMenuNameOne => "Eclipse.Options.Menu.Maps";

    public ConfigFile GetConfigFile()
    {
        return Config;
    }

    public override void Load()
    {
        ReactorCredits.Register(Name, Version, IsDevBuild, ReactorCredits.AlwaysShow);
        MiraLocaleManager.Register("fault.eclipse", typeof(EclipsePlugin).Assembly);
        BlueTheme.Enabled = Config.Bind(EclipseLocalSettings.InterfaceSection, EclipseLocalSettings.BlueThemeKey, true).Value;
        Harmony.PatchAll();
        EclipsePets.Register();
    }
}