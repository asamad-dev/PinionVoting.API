using Microsoft.EntityFrameworkCore;
using PinionVoting.API.Data;
using PinionVoting.API.DTOs;
using PinionVoting.API.Models;

namespace PinionVoting.API.Services;

public class VotingService : IVotingService
{
    private readonly VotingDbContext _context;
    private readonly IVoteHashingService _hashingService;
    private readonly ILogger<VotingService> _logger;

    public VotingService(
        VotingDbContext context,
        IVoteHashingService hashingService,
        ILogger<VotingService> logger)
    {
        _context = context;
        _hashingService = hashingService;
        _logger = logger;
    }

    public async Task<bool> CastVoteAsync(Guid userId, int billId, int optionId)
    {
        var bill = await _context.Bills
            .Include(b => b.BillOptions)
            .FirstOrDefaultAsync(b => b.BillId == billId && b.IsActive);

        if (bill == null)
        {
            _logger.LogWarning("Bill {BillId} not found or inactive", billId);
            return false;
        }

        if (!bill.BillOptions.Any(o => o.OptionId == optionId))
        {
            _logger.LogWarning("Option {OptionId} not valid for bill {BillId}", optionId, billId);
            return false;
        }

        var voteHash = await _hashingService.GenerateVoteHashAsync(userId, billId);

        var existingVote = await _context.Votes
            .FirstOrDefaultAsync(v => v.VoteHash == voteHash);

        if (existingVote != null)
        {
            existingVote.OptionId = optionId;
            existingVote.VotedAt = DateTime.UtcNow;
            _logger.LogInformation("Vote updated for hash {VoteHash}", voteHash);
        }
        else
        {
            var vote = new Vote
            {
                BillId = billId,
                OptionId = optionId,
                VoteHash = voteHash,
                VotedAt = DateTime.UtcNow
            };

            _context.Votes.Add(vote);
            _logger.LogInformation("New vote cast for bill {BillId}", billId);
        }

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> HasUserVotedAsync(Guid userId, int billId)
    {
        var voteHash = await _hashingService.GenerateVoteHashAsync(userId, billId);
        return await _context.Votes.AnyAsync(v => v.VoteHash == voteHash);
    }

    public async Task<VoteResultDto?> GetVoteResultsAsync(int billId)
    {
        var bill = await _context.Bills
            .Include(b => b.BillOptions)
            .FirstOrDefaultAsync(b => b.BillId == billId);

        if (bill == null)
            return null;

        var optionResults = await _context.BillOptions
            .Where(o => o.BillId == billId)
            .Select(o => new OptionResultDto
            {
                OptionId = o.OptionId,
                OptionText = o.OptionText,
                VoteCount = o.Votes.Count,
                DisplayOrder = o.DisplayOrder
            })
            .OrderBy(o => o.DisplayOrder)
            .ToListAsync();

        var totalVotes = optionResults.Sum(o => o.VoteCount);

        foreach (var option in optionResults)
        {
            option.Percentage = totalVotes > 0 
                ? Math.Round((double)option.VoteCount / totalVotes * 100, 2) 
                : 0;
        }

        return new VoteResultDto
        {
            BillId = bill.BillId,
            Title = bill.Title,
            Description = bill.Description,
            TotalVotes = totalVotes,
            Options = optionResults
        };
    }

    public async Task<IEnumerable<BillDto>> GetActiveBillsAsync()
    {
        return await _context.Bills
            .Where(b => b.IsActive)
            .Select(b => new BillDto
            {
                BillId = b.BillId,
                Title = b.Title,
                Description = b.Description,
                IsActive = b.IsActive,
                Options = b.BillOptions.Select(o => new BillOptionDto
                {
                    OptionId = o.OptionId,
                    OptionText = o.OptionText,
                    DisplayOrder = o.DisplayOrder
                }).OrderBy(o => o.DisplayOrder).ToList()
            })
            .ToListAsync();
    }
}
