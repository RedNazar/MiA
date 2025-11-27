namespace MyWebAPI2.Models
{
    public class TournamentItem
    {
        public int Id { get; set; }
        public int MaxTeams { get; set; }
        public string Name { get; set; } = "";
        public string Format { get; set; } = "";
    }
}