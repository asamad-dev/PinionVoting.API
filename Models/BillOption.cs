namespace PinionVoting.API.Models;

public class BillOption
{
    public int OptionId { get; set; }
    public int BillId { get; set; }
    public string OptionText { get; set; } = string.Empty;
    public int DisplayOrder { get; set; }

    public Bill Bill { get; set; } = null!;
    public ICollection<Vote> Votes { get; set; } = new List<Vote>();
}
