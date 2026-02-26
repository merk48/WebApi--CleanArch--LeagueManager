namespace LeagueManager.Domain.Matches
{
    public record MatchScore(
    int HomeGoals,
    int AwayGoals) : IValueObject;
}
