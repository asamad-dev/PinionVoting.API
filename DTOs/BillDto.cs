namespace PinionVoting.API.DTOs;

public class BillDto
{
    public int BillId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsActive { get; set; }
    public List<BillOptionDto> Options { get; set; } = new();
}

public class BillOptionDto
{
    public int OptionId { get; set; }
    public string OptionText { get; set; } = string.Empty;
    public int DisplayOrder { get; set; }
}
