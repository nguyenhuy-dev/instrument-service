using MediatR;
namespace InstrumentService.Application.Interfaces.Message
{
    public interface ICommand<out TResponse> : IRequest<TResponse>
    {
    }
}
