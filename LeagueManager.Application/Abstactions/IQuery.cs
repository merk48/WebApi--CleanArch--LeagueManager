using MediatR;

namespace LeagueManager.Application.Abstactions
{
    public interface IQuery<out TResponse> : IRequest<TResponse>
    {

    }

}
