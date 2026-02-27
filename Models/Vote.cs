namespace PinionVoting.API.Models;

public class Vote
{
    public long VoteId { get; set; }
    public int BillId { get; set; }
    public int OptionId { get; set; }
    public string VoteHash { get; set; } = string.Empty;
    public DateTime VotedAt { get; set; }

    public Bill Bill { get; set; } = null!;
    public BillOption BillOption { get; set; } = null!;
}
