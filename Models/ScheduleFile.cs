using ScheduleBot.Models;

public class ScheduleFile

{

    public List<GroupSchedule> Groups { get; set; } = new();

    public GroupSchedule? GetGroup(string groupName)
    {
        return Groups?.FirstOrDefault(g =>
            g.Group.Equals(groupName, StringComparison.OrdinalIgnoreCase));
    }

}