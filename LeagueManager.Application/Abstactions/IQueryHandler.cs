using MediatR;

namespace LeagueManager.Application.Abstactions
{
    public interface IQueryHandler<in TQuery,TResponse> : IRequestHandler<TQuery, TResponse>
      where TQuery : IQuery<TResponse>
    {


    }
}
