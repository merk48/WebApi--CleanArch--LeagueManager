using LeagueManager.Application.Abstactions;


namespace LeagueManager.Application.Storage.Clubs.DeleteClub
public record DeleteClubCommand(
      Guid Id,
      Guid? UpdatedBy) : ICommand<int>;
}


