using LeagueManager.Application.Abstactions;

namespace LeagueManager.Application.Storage.Clubs.GetClubsDetails
{
    public record GetClubsDetailsQuery(Guid Id) : IQuery<GetClubsDetailsDto>;

}
