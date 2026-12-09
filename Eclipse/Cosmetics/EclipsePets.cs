using System.Collections;
using CorsacCosmetics.Cosmetics;
using CorsacCosmetics.Cosmetics.AssetReaders;
using CorsacCosmetics.Cosmetics.Pets;
using CorsacCosmetics.Cosmetics.Sources;
using Eclipse.Assets;
using Reactor.Utilities;
using Reactor.Utilities.Extensions;
using UnityEngine;

namespace Eclipse.Cosmetics;

public static class EclipsePets
{
    private const string SourceId = "EclipsePetsSource";
    private const string Group = "Eclipse";

    private static readonly PetMetadata[] Pets =
    [
        new() { Name = "Mini Ghoul", ReferenceName = "GhoulMini.prefab", MatchPlayerColor = true },
    ];
    
    public static void Register()
    {
        var bundle = EclipseAssets.EcBundle;
        var assetNames = bundle.GetAllAssetNames();
        var reader = new AssetBundleReader(bundle);
        var descriptors = new List<CosmeticDescriptor>();

        foreach (var pet in Pets)
        {
            if (!assetNames.Any(name => string.Equals(Path.GetFileName(name), pet.ReferenceName, StringComparison.OrdinalIgnoreCase)))
            {
                Warning($"EclipsePets: el bundle no contiene '{pet.ReferenceName}'. La mascota '{pet.Name}' no se registra.");
                continue;
            }

            var descriptor = new CosmeticDescriptor(SourceId, Group, pet.Name, CorsacCosmetics.Cosmetics.CosmeticType.Pet, pet, reader);
            descriptors.Add(descriptor);
        }
        SourceRegistry.Instance.RegisterSource(new ManualCosmeticSource(descriptors));
        Coroutines.Start(CoUsePlayerMaterial());
    }
    
    private static IEnumerator CoUsePlayerMaterial()
    {
        while (!DestroyableSingleton<HatManager>.InstanceExists)
        {
            yield return null;
        }

        var playerMaterial = DestroyableSingleton<HatManager>.Instance.PlayerMaterial;
        foreach (var pet in Pets)
        {
            if (!pet.MatchPlayerColor)
            {
                continue;
            }

            var prefab = EclipseAssets.EcBundle.LoadAsset<GameObject>(pet.ReferenceName);
            var behaviour = prefab != null ? prefab.GetComponent<PetBehaviour>() : null;
            if (behaviour == null)
            {
                Warning($"EclipsePets: no se pudo cargar '{pet.ReferenceName}' para ponerle el material de jugador. '{pet.Name}' saldrá sin tu color.");
                continue;
            }

            prefab!.hideFlags |= HideFlags.DontUnloadUnusedAsset;
            foreach (var renderer in behaviour.renderers)
            {
                if (renderer.sharedMaterial.shader.name == "Sprites/Default")
                {
                    renderer.sharedMaterial = playerMaterial;
                }
            }
        }
    }
}