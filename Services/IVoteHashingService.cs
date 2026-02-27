namespace PinionVoting.API.Services;

public interface IVoteHashingService
{
    Task<string> GenerateVoteHashAsync(Guid userId, int billId);
    Task<bool> VerifyVoteHashAsync(string voteHash, Guid userId, int billId);
}
