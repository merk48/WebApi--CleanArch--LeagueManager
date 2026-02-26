using LeagueManager.Application.Abstactions;

namespace LeagueManager.Application.Storage.Clubs.GetAllClubs
{
    public record GetAllClubsQuery : IQuery<List<GetAllClubsDto>>;
}
