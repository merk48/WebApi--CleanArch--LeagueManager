namespace LeagueManager.Application.Storage.Clubs.GetAllClubs
{
    public record GetAllClubsDto(
        Guid Id,
        string Name,
        string PhotoUrl,
        string WebsiteUrl); 
}
