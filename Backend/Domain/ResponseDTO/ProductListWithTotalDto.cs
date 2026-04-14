namespace Domain.ResponseDTO;
public class ProductListWithTotalDto
{
    public IEnumerable<ProductResponseDto> Products { get; set; } = [];
    public int TotalCounts { get; set; }
}
