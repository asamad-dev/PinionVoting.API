namespace PinionVoting.API.DTOs;

public class CastVoteRequest
{
    public int BillId { get; set; }
    public int OptionId { get; set; }
}
