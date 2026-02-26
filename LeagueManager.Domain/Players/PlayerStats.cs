namespace LeagueManager.Domain.Players
{
    public record PlayerStats(
        int Apprerance,
        int Goals,
        int Assists) : IValueObject;
}
