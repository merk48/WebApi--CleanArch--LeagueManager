using LeagueManager.Application.Abstactions;

namespace LeagueManager.Application.Storage.Clubs.CreateClub
{
    public record CreateClubCommand(
    string Name,
    string PhotoUrl,
    string WebsiteUrl,
    Guid? CreatedBy) : ICommand<int>;
}
