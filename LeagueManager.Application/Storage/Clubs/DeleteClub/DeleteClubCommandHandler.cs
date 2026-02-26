using LeagueManager.Application.Abstactions;
using LeagueManager.Domain.Clubs;


namespace LeagueManager.Application.Storage.Clubs.DeleteClub
internal class DeleteClubCommandHandler(
      IClubRepository clubRepository) : ICommandHandler<DeleteClubCommand, int>
{
    public async Task<int> Handle(DeleteClubCommand request, CancellationToken cancellationToken)
    {
        var club = await clubRepository.GetByIdAsync(request.Id);

        club.MarkAsDeleted(request.UpdatedBy);

        return await clubRepository.CommitAsync();
    }
}
}


