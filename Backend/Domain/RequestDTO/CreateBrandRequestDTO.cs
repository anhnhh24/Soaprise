namespace Domain.RequestDTO
{
    public class CreateBrandRequestDTO
    {
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        public string? Country { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
