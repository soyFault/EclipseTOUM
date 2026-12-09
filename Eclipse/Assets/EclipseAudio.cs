using MiraAPI.Utilities.Assets;
using UnityEngine;

namespace Eclipse.Assets;

public static class EclipseAudio
{
    private static readonly HashSet<LoadableAsset<AudioClip>> MissingWarned = [];

    // ---- Clumsy ----
    public static LoadableAsset<AudioClip> ClumsyFallThud { get; } =
        new LoadableBundleAsset<AudioClip>("ClumsyFallThud", EclipseAssets.EcBundle);

    // ---- Marksman ----

    // Disparo
    public static LoadableAsset<AudioClip> MarksmanShot { get; } =
        new LoadableBundleAsset<AudioClip>("MarksmanShot", EclipseAssets.EcBundle);

    // Recarga
    public static LoadableAsset<AudioClip> MarksmanReload { get; } =
        new LoadableBundleAsset<AudioClip>("MarksmanReloadSound", EclipseAssets.EcBundle);

    // Viento en bucle
    public static LoadableAsset<AudioClip> MarksmanWind { get; } =
        new LoadableBundleAsset<AudioClip>("MarksmanWind", EclipseAssets.EcBundle);
    
    public static LoadableAsset<AudioClip> MarksmanIntro { get; } =
        new LoadableBundleAsset<AudioClip>("MarksmanIntro", EclipseAssets.EcBundle);
    
    public static AudioSource? PlaySound(
        LoadableAsset<AudioClip> sound,
        float volume = 1f,
        float pitchVariation = 0f,
        float pitch = 1f,
        bool loop = false)
    {
        if (!Constants.ShouldPlaySfx())
        {
            return null;
        }
        var clip = LoadClip(sound);
        if (clip == null)
        {
            return null;
        }
        var source = SoundManager.Instance.PlaySound(clip, loop, volume, SoundManager.Instance.SfxChannel);
        if (source == null)
        {
            return null;
        }
        var variation = pitchVariation > 0f ? 1f + UnityEngine.Random.Range(-pitchVariation, pitchVariation) : 1f;
        source.pitch = pitch * variation;

        return source;
    }
    
    public static AudioSource? PlaySoundAt(
        LoadableAsset<AudioClip> sound,
        Vector2 position,
        float falloffStart,
        float falloffEnd,
        float minVolume = 0f,
        float volume = 1f,
        float pitchVariation = 0f,
        float pitch = 1f)
    {
        var local = PlayerControl.LocalPlayer;
        if (local == null)
        {
            return null;
        }

        var distanceVolume = SoundManager.GetSoundVolume(position, local.GetTruePosition(), falloffStart, falloffEnd, minVolume);
        return PlaySound(sound, volume * distanceVolume, pitchVariation, pitch);
    }
    
    private static AudioClip? LoadClip(LoadableAsset<AudioClip> sound)
    {
        AudioClip? clip;
        try
        {
            clip = sound.LoadAsset();
        }
        catch (System.Exception ex)
        {
            if (MissingWarned.Add(sound))
            {
                Warning($"EclipseAudio: no se pudo cargar un sonido del bundle: {ex.Message}");
            }

            return null;
        }

        if (clip == null && MissingWarned.Add(sound))
        {
            Warning("EclipseAudio: un sonido no está en el bundle; no se reproduce.");
        }

        return clip;
    }
}