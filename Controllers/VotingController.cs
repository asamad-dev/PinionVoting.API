using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PinionVoting.API.DTOs;
using PinionVoting.API.Services;
using System.Security.Claims;

namespace PinionVoting.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class VotingController : ControllerBase
{
    private readonly IVotingService _votingService;
    private readonly IUserService _userService;
    private readonly ILogger<VotingController> _logger;

    public VotingController(
        IVotingService votingService,
        IUserService userService,
        ILogger<VotingController> logger)
    {
        _votingService = votingService;
        _userService = userService;
        _logger = logger;
    }

    [HttpGet("bills")]
    public async Task<ActionResult<IEnumerable<BillDto>>> GetActiveBills()
    {
        var bills = await _votingService.GetActiveBillsAsync();
        return Ok(bills);
    }

    [HttpGet("bills/{billId}/results")]
    public async Task<ActionResult<VoteResultDto>> GetVoteResults(int billId)
    {
        var results = await _votingService.GetVoteResultsAsync(billId);
        
        if (results == null)
            return NotFound(new { error = "Bill not found" });

        return Ok(results);
    }

    [HttpPost("vote")]
    public async Task<IActionResult> CastVote([FromBody] CastVoteRequest request)
    {
        var oid = User.FindFirstValue("oid") ?? User.FindFirstValue(ClaimTypes.NameIdentifier);
        
        if (string.IsNullOrEmpty(oid))
            return Unauthorized(new { error = "Invalid token" });

        var user = await _userService.GetUserByEntraObjectIdAsync(oid);
        
        if (user == null)
            return Unauthorized(new { error = "User not found" });

        var success = await _votingService.CastVoteAsync(user.UserId, request.BillId, request.OptionId);
        
        if (!success)
            return BadRequest(new { error = "Failed to cast vote" });

        return Ok(new { message = "Vote cast successfully" });
    }

    [HttpGet("bills/{billId}/has-voted")]
    public async Task<ActionResult<bool>> HasUserVoted(int billId)
    {
        var oid = User.FindFirstValue("oid") ?? User.FindFirstValue(ClaimTypes.NameIdentifier);
        
        if (string.IsNullOrEmpty(oid))
            return Unauthorized(new { error = "Invalid token" });

        var user = await _userService.GetUserByEntraObjectIdAsync(oid);
        
        if (user == null)
            return Unauthorized(new { error = "User not found" });

        var hasVoted = await _votingService.HasUserVotedAsync(user.UserId, billId);
        
        return Ok(new { hasVoted });
    }
}
