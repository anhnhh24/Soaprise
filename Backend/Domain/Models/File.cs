namespace Domain.Models;

public partial class File
{
    public Guid Id { get; set; }

    public string FileName { get; set; } = null!;

    public string FilePath { get; set; } = null!;

    public string? FileType { get; set; }

    public long? FileSize { get; set; }

    public Guid? UploadedBy { get; set; }

    public DateTime CreatedAt { get; set; }
}
