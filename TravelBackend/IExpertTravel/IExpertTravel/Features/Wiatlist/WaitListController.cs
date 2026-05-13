using FluentValidation;
using IExpertTravel.Domain.Contracts.Service;
using IExpertTravel.Features.Wiatlist.Dtos.Requests;
using IExpertTravel.Features.Wiatlist.Validators;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace IExpertTravel.Features.Wiatlist
{
    [Route("api/[controller]")]
    [ApiController]
    public class WaitListController : ControllerBase
    {
        private readonly IValidator<WaitlistRequestDto> _validator;
        private readonly IWaitListService _waitListService;

        public WaitListController(IValidator<WaitlistRequestDto> validator, IWaitListService waitListService) 
        {
            _validator = validator;
            _waitListService = waitListService;
        }
        [HttpPost("add-to-waitlist")]
        public async Task<IActionResult> JoinWaitlist([FromBody] WaitlistRequestDto request)
        {
            var validationResult = await _validator.ValidateAsync(request);
            if (!validationResult.IsValid)
            {
                return BadRequest(validationResult.Errors);
            }

            var result = await _waitListService.AddToWaitList(request);
            if (!result)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { Message = "Failed to join the waitlist." });
            }

            return Ok(new { Message = "Successfully joined the waitlist!" });
        }
    }
}
