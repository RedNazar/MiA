namespace MyMinimalAPI.Models;
using System.ComponentModel.DataAnnotations;

public class Team
{
    public int Id { get; set; }
    public string Name { get; set; }
    public int MaxPlayers { get; set; }
}