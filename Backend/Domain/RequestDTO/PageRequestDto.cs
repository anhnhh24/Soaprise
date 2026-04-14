namespace Domain.RequestDTO;

public class PageRequestDto
{
    public int? PageSize { get; set; } = null;
    
    public int? PageNumber { get; set; } = null;
}