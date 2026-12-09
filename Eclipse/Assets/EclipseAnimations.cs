using MiraAPI.Utilities.Assets;
using UnityEngine;

namespace Eclipse.Assets;


public static class EclipseAnimations
{
    // Clumsy (Torpe) 
    // These are intentionally wrong bc I named them wrong at first and found it to be easier to just change it here instead of renaming lol
    public static LoadableAsset<AnimationClip> ClumsyFall1 { get; } =
        new LoadableBundleAsset<AnimationClip>("ClumsyFall2.anim", EclipseAssets.EcBundle);
    public static LoadableAsset<AnimationClip> ClumsyFall2 { get; } =
        new LoadableBundleAsset<AnimationClip>("ClumsyFall1.anim", EclipseAssets.EcBundle);
    
    // Clumsy as Ghoul
    public static LoadableAsset<AnimationClip> ClumsyFall1Ghoul { get; } =
        new LoadableBundleAsset<AnimationClip>("ClumsyFall2-Ghoul.anim", EclipseAssets.EcBundle);
    public static LoadableAsset<AnimationClip> ClumsyFall2Ghoul { get; } =
        new LoadableBundleAsset<AnimationClip>("ClumsyFall1-Ghoul.anim", EclipseAssets.EcBundle);
    
}