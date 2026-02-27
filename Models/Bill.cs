namespace PinionVoting.API.Models;

public class Bill
{
    public int BillId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsActive { get; set; }

    public ICollection<BillOption> BillOptions { get; set; } = new List<BillOption>();
    public ICollection<Vote> Votes { get; set; } = new List<Vote>();
}
