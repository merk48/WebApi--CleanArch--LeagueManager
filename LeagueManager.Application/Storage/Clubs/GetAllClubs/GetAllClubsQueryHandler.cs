using LeagueManager.Application.Abstactions;
using Dapper;

namespace LeagueManager.Application.Storage.Clubs.GetAllClubs
{
    internal class GetAllClubsQueryHandler(
         ISqlConnectionFactory sqlConnectionFactory) : IQueryHandler<GetAllClubsQuery, List<GetAllClubsDto>>
    {
        public async Task<List<GetAllClubsDto>> Handle(
            GetAllClubsQuery request, CancellationToken cancellationToken)
        {
            const string sql = $"""
                 SELECT 
                      Id,
                      Name,
                      PhotoUrl,
                      WebsiteUrl
                 FROM Clubs
                 ORDER BY Name
                 """;

            using var connection = sqlConnectionFactory.GetOpenConnection();
            return (await connection.QueryAsync<GetAllClubsDto>(sql)).AsList();
        }
    }
}
