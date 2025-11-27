namespace MyMinimalAPI.Models;

public class Tournament
{
    public int Id { get; set; }
    public int MaxTeams { get; set; }
    public string Name { get; set; }
    public string Format { get; set; }
}