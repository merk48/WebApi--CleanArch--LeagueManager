using MediatR;

namespace LeagueManager.Application.Abstactions
{
    public interface ICommand : IRequest
    {

    }

    public interface ICommand<out TResponse> : IRequest<TResponse>
    {

    }

}
