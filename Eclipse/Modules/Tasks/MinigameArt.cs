using UnityEngine;

namespace Eclipse.Modules.Tasks;

internal static class MinigameArt
{
    private const string Frames = "Frames";

    public static void SetFrame(Transform piece, string name)
    {
        Show(piece, piece.Find(Frames + "/" + name));
    }

    public static void SetFrame(Transform piece, int index)
    {
        Show(piece, piece.Find(Frames).GetChild(index));
    }

    public static int FrameCount(Transform piece)
    {
        return piece.Find(Frames).childCount;
    }

    private static void Show(Transform piece, Transform frame)
    {
        piece.GetComponent<SpriteRenderer>().sprite = frame.GetComponent<SpriteRenderer>().sprite;
    }
}