using FluentValidation;
using IExpertTravel.Domain.Contracts.Repos;
using IExpertTravel.Domain.Contracts.Service;
using IExpertTravel.Domain.Entities;
using IExpertTravel.Features.Wiatlist.Dtos.Requests;

namespace IExpertTravel.Features.Wiatlist.Service
{
    public class WaitListService :IWaitListService
    {
        private readonly IGenericRepository<WaitlistEntry> _waitlistRepo;
        private readonly IValidator<WaitlistRequestDto> _validator;

        public WaitListService(IGenericRepository<WaitlistEntry> waitlistRepo,IValidator<WaitlistRequestDto> validator)
        {
            _waitlistRepo = waitlistRepo;
            _validator = validator;
        }
        public async Task<bool> AddToWaitList(WaitlistRequestDto request, CancellationToken cancellationToken = default)
        {
            var entry = new WaitlistEntry
            {
                FullName = request.FullName,
                Email = request.Email,
                Destination = request.Destination,
                GroupSize = request.GroupSize
            };
            await _waitlistRepo.AddAsync(entry, cancellationToken);
            await _waitlistRepo.SaveChangesAsync(cancellationToken);
            return true;
        }
    }
}
