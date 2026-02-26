using Dapper;
using LeagueManager.Application.Abstactions;

namespace LeagueManager.Application.Storage.Clubs.GetClubsDetails
{
    public class GetClubsDetailsQueryHandler(
        ISqlConnectionFactory sqlConnectionFactory) : IQueryHandler<GetClubsDetailsQuery, GetClubsDetailsDto>
    {
        public async Task<GetClubsDetailsDto> Handle(GetClubsDetailsQuery request, CancellationToken cancellationToken)
        {
            const string sql = $"""
                 SELECT 
                      Id,
                      Name,
                      PhotoUrl,
                      WebsiteUrl
                 FROM Clubs
                 WHERE Id = @ClubId
                 """;

            using var connection = sqlConnectionFactory.GetOpenConnection();
            return await connection.QuerySingleAsync<GetClubsDetailsDto>(sql, new { request.ClubId });
        }
    }

}
