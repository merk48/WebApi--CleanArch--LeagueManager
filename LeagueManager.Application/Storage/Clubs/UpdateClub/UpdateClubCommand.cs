using LeagueManager.Application.Abstactions;

namespace LeagueManager.Application.Storage.Clubs.UpdateClub
{
    public record UpdateClubCommand(
        Guid Id,
        string Name,
        string PhotoUrl,
        string WebsiteUrl,
        Guid? UpdatedBy) : ICommand<int>;

}
