namespace Domain.RequestDTO
{
    public class UpdateCategoryRequestDTO
    {
        public string? Name { get; set; } = null!;
        public string? Description { get; set; }
        public int? SortOrder { get; set; }
        public bool? IsActive { get; set; }
        public bool? IsFeatured { get; set; }
    }

}
