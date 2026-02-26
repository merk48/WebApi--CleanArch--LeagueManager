namespace LeagueManager.Application.Storage.Clubs.GetClubsDetails
{
    public record GetClubsDetailsDto(
        Guid Id,
        string Name,
        string PhotoUrl,
        string WebsiteUrl);

}
