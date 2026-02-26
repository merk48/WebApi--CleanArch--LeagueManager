using LeagueManager.Application.Abstactions;
using LeagueManager.Domain.Clubs;


namespace LeagueManager.Application.Storage.Clubs.CreateClub

    internal class CreateClubCommandHandler(
          IClubRepository clubRepository) : ICommandHandler<CreateClubCommand, int>
    {
        public async Task<int> Handle(CreateClubCommand request, CancellationToken cancellationToken)
        {
            var club = Club.Create(
                request.Name,
                request.PhotoUrl,
                request.WebsiteUrl,
                request.CreatedBy);

            await clubRepository.AddAsync(club);

            return await clubRepository.CommitAsync();
        }
    }
}


