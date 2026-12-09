using MiraAPI.GameOptions;
using MiraAPI.GameOptions.Attributes;
using MiraAPI.GameOptions.OptionTypes;
using MiraAPI.Utilities;
using Eclipse.Roles.Impostor.ImpostorPower;

namespace Eclipse.Options.Roles.Impostor;

/// <summary>
/// Opciones del Marksman (Tirador) que salen en el menú de ajustes de la partida.
/// </summary>
/// <remarks>
/// <para>
/// <c>AbstractOptionGroup&lt;MarksmanRole&gt;</c> (Mira API) agrupa las opciones bajo el rol: Mira las registra, las guarda
/// y las sincroniza con todos los jugadores. Para leerlas: <c>OptionGroupSingleton&lt;MarksmanOptions&gt;.Instance.X</c>.
/// </para>
/// <para>
/// Hay DOS estilos de opción, y aquí se usan los dos:
/// <list type="bullet">
/// <item><b>Atributo</b> (<c>[ModdedNumberOption(...)]</c> sobre una propiedad <c>float</c>/<c>bool</c>): el estilo de
/// siempre en Eclipse. Se lee directamente (<c>Instance.ReloadTime</c>).</item>
/// <item><b>Instancia</b> (<c>= new ModdedNumberOption(...) { Visible = ... }</c>): hace falta cuando la opción solo debe
/// verse si otra está activa, porque <c>Visible</c> no se puede poner con un atributo. Se lee con <c>.Value</c>
/// (<c>Instance.Shots.Value</c>). Es el estilo que usa TOUM en <c>PuppeteerOptions</c> y <c>UndertakerOptions</c>.</item>
/// </list>
/// </para>
/// <para>
/// El cooldown del rol NO es una opción propia: es el cooldown de matar normal de los impostores
/// (<c>GetKillCooldown()</c> de TOUM, que ya aplica los ajustes por mapa), como el <c>ScavengerKillButton</c> de TOUM.
/// </para>
/// <para>
/// Ojo: al cambiar el nombre de una opción se pierde el valor guardado de esa opción (Mira las guarda por nombre). Las
/// antiguas <c>ReloadCooldown</c>, <c>ShootCooldown</c> y <c>ZoomRadius</c> se quitaron en la guía 18.
/// </para>
/// </remarks>
public sealed class MarksmanOptions : AbstractOptionGroup<MarksmanRole>
{
    public override string GroupName => MiraLocaleManager.Get("Eclipse.Role.Marksman", "Marksman");

    /// <summary>Segundos que el Marksman se queda QUIETO al pulsar «Recargar» (1–5, por defecto 3).</summary>
    [ModdedNumberOption("Eclipse.Option.Marksman.ReloadTime", 1f, 5f, 0.5f, MiraNumberSuffixes.Seconds)]
    public float ReloadTime { get; set; } = 3f;

    /// <summary>
    /// Segundos que tiene para elegir objetivo con la cámara alejada (5–8, por defecto 5). Si se acaban sin disparar, pierde
    /// la bala y vuelve a «Recargar».
    /// </summary>
    [ModdedNumberOption("Eclipse.Option.Marksman.AimTime", 5f, 8f, 0.5f, MiraNumberSuffixes.Seconds)]
    public float AimTime { get; set; } = 5f;

    /// <summary>
    /// Cuánto se aleja la cámara al apuntar (×1,5 a ×4, de 0,25 en 0,25; por defecto ×2,5). La cámara normal del juego mide 3;
    /// ×2,5 = 7,5. Referencia: el zoom de los fantasmas de TOUM llega a 12 (×4).
    /// </summary>
    [ModdedNumberOption("Eclipse.Option.Marksman.ZoomSize", 1.5f, 4f, 0.25f, MiraNumberSuffixes.Multiplier, "0.00")]
    public float ZoomSize { get; set; } = 2.5f;

    /// <summary>
    /// El radio del círculo en el que ve (sin paredes) y puede disparar mientras apunta: su visión normal multiplicada por esto
    /// (×1,5 a ×6, de 0,25 en 0,25; por defecto ×2,5, igual que el zoom, que es como se probó la primera versión).
    /// </summary>
    /// <remarks>
    /// Es independiente del zoom: si el círculo es más grande que la pantalla alejada, lo que sobra no se ve (y lo que no se
    /// ve en pantalla no lleva mira). Al ser un multiplicador de SU visión, respeta la visión de impostor y los sabotajes de
    /// luces que TOUM ya haya aplicado.
    /// </remarks>
    [ModdedNumberOption("Eclipse.Option.Marksman.AimVision", 1.5f, 6f, 0.25f, MiraNumberSuffixes.Multiplier, "0.00")]
    public float AimVision { get; set; } = 2.5f;

    /// <summary>Si está activa, además del rifle tiene un botón de matar normal (de cerca).</summary>
    [ModdedToggleOption("Eclipse.Option.Marksman.CanKillWithoutShooting")]
    public bool CanKillWithoutShooting { get; set; }

    /// <summary>
    /// Solo con «Puede matar sin disparar»: si está activa, matar o disparar reinicia el cooldown de los DOS botones; si no,
    /// cada botón lleva su propio cooldown.
    /// </summary>
    public ModdedToggleOption SharedCooldown { get; set; } = new("Eclipse.Option.Marksman.SharedCooldown", true)
    {
        Visible = () => OptionGroupSingleton<MarksmanOptions>.Instance.CanKillWithoutShooting,
    };

    /// <summary>
    /// Solo con «Puede matar sin disparar»: disparos con los que empieza la partida (1–5, por defecto 2, como las dos cargas
    /// del Sniper de Super Sus). Sin esa opción los disparos son ilimitados.
    /// </summary>
    public ModdedNumberOption Shots { get; set; } = new("Eclipse.Option.Marksman.Shots", 2f, 1f, 5f, 1f, MiraNumberSuffixes.None, "0")
    {
        Visible = () => OptionGroupSingleton<MarksmanOptions>.Instance.CanKillWithoutShooting,
    };

    /// <summary>Solo con «Puede matar sin disparar»: disparos que gana con cada muerte normal (0–3, por defecto 1).</summary>
    public ModdedNumberOption ShotsPerKill { get; set; } = new("Eclipse.Option.Marksman.ShotsPerKill", 1f, 0f, 3f, 1f, MiraNumberSuffixes.None, "0")
    {
        Visible = () => OptionGroupSingleton<MarksmanOptions>.Instance.CanKillWithoutShooting,
    };

    /// <summary>
    /// Cuánto dura la flecha que señala (y sigue) al Marksman tras disparar: de 3 a 10 s, de 0,5 en 0,5; por defecto 5,
    /// como la flecha fija de la primera versión. Incluye el último segundo, en el que se desvanece.
    /// </summary>
    [ModdedNumberOption("Eclipse.Option.Marksman.RevealDuration", 3f, 10f, 0.5f, MiraNumberSuffixes.Seconds)]
    public float RevealDuration { get; set; } = 5f;
    
    [ModdedNumberOption("Eclipse.Option.Marksman.ArrowUpdateInterval", 0f, 5f, 0.5f, MiraNumberSuffixes.Seconds)]
    public float ArrowUpdateInterval { get; set; }

    [ModdedToggleOption("Eclipse.Option.Marksman.SeesOwnArrow")]
    public bool SeesOwnArrow { get; set; } = true;

    [ModdedToggleOption("Eclipse.Option.Marksman.CanVent")]
    public bool CanVent { get; set; }
    
    [ModdedToggleOption("Eclipse.Option.Marksman.ImpostorVision")]
    public bool ImpostorVision { get; set; } = true;
}