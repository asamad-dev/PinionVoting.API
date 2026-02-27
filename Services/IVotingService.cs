using PinionVoting.API.DTOs;

namespace PinionVoting.API.Services;

public interface IVotingService
{
    Task<bool> CastVoteAsync(Guid userId, int billId, int optionId);
    Task<bool> HasUserVotedAsync(Guid userId, int billId);
    Task<VoteResultDto?> GetVoteResultsAsync(int billId);
    Task<IEnumerable<BillDto>> GetActiveBillsAsync();
}
