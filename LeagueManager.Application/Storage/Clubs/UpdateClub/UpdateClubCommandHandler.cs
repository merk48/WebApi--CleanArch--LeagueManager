using LeagueManager.Application.Abstactions;
using LeagueManager.Domain.Clubs;

namespace LeagueManager.Application.Storage.Clubs.UpdateClub
{
    internal class UpdateClubCommandHandler(
          IClubRepository clubRepository) : ICommandHandler<UpdateClubCommand, int>
    {
        public async Task<int> Handle(UpdateClubCommand request, CancellationToken cancellationToken)
        {
            var club = await clubRepository.GetByIdAsync(request.Id);

            club.Update(
                request.Name,
                request.PhotoUrl,
                request.WebsiteUrl,
                request.UpdatedBy);

            return await clubRepository.CommitAsync();
        }
    }
}
