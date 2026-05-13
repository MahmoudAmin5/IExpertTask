using IExpertTravel.Features.Wiatlist.Dtos.Requests;

namespace IExpertTravel.Domain.Contracts.Service
{
    public interface IWaitListService
    {
        Task<bool> AddToWaitList(WaitlistRequestDto request, CancellationToken cancellationToken = default);
    }
}
