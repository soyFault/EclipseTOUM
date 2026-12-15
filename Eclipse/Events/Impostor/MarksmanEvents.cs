using Eclipse.Options.Roles.Impostor;
using Eclipse.Roles.Impostor.ImpostorPower;
using MiraAPI.Events;
using MiraAPI.Events.Vanilla.Gameplay;
using MiraAPI.Events.Vanilla.Meeting;
using MiraAPI.GameOptions;

namespace Eclipse.Events.Impostor;

[RegisterEventContainer]
public static class MarksmanEvents
{
    [RegisterEvent]
    public static void StartMeetingEventHandler(StartMeetingEvent @event)
    {
        if (PlayerControl.LocalPlayer.Data.Role is MarksmanRole role) role.ResetToEmpty();
    }
    
    [RegisterEvent]
    public static void AfterMurderEventHandler(AfterMurderEvent @event)
    {
        var source = @event.Source;
        if (!source.AmOwner || source.Data == null || source.Data.Role is not MarksmanRole role ||
            MeetingHud.Instance != null) return;
        
        if (@event.Target.PlayerId == role.LastShotTargetId)
        {
            role.LastShotTargetId = byte.MaxValue;
            return;
        }

        role.AddShots((int)OptionGroupSingleton<MarksmanOptions>.Instance.ShotsPerKill.Value);
    }
}