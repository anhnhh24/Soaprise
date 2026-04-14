namespace Domain.ResponseDTO
{
    public class CategoryResponseDTO
    {
        public Guid Id { get; set; }

        public string Name { get; set; } = null!;

        public string? Description { get; set; }

        public int SortOrder { get; set; }

        public bool? IsActive { get; set; }

        public bool IsFeatured { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public int ProductCount { get; set; }
    }
}

