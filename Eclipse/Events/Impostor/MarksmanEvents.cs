using MiraAPI.Events;
using MiraAPI.Events.Vanilla.Gameplay;
using MiraAPI.Events.Vanilla.Meeting;
using MiraAPI.GameOptions;
using Eclipse.Options.Roles.Impostor;
using Eclipse.Roles.Impostor.ImpostorPower;

namespace Eclipse.Events.Impostor;

[RegisterEventContainer]
public static class MarksmanEvents
{

    [RegisterEvent]
    public static void StartMeetingEventHandler(StartMeetingEvent @event)
    {
        var player = PlayerControl.LocalPlayer;
        if (player != null && player.Data != null && player.Data.Role is MarksmanRole role)
        {
            role.ResetToEmpty();
        }
    }


    [RegisterEvent]
    public static void AfterMurderEventHandler(AfterMurderEvent @event)
    {
        var source = @event.Source;
        if (source == null || !source.AmOwner || source.Data == null || source.Data.Role is not MarksmanRole role || MeetingHud.Instance != null)
        {
            return;
        }

        var target = @event.Target;
        if (target != null && target.PlayerId == role.LastShotTargetId)
        {
            role.LastShotTargetId = byte.MaxValue;
            return;
        }

        role.AddShots((int)OptionGroupSingleton<MarksmanOptions>.Instance.ShotsPerKill.Value);
    }
}