namespace Domain.Models;

public partial class Userotp
{
    public Guid Id { get; set; }

    public string Email { get; set; } = null!;

    public string? OtpCode { get; set; }

    /// <summary>
    /// Thời gian mã hết hạn
    /// </summary>
    public DateTime? ExpiredDate { get; set; }

    /// <summary>
    /// Ngày tạo mã
    /// </summary>
    public DateTime? CreateAt { get; set; }

    /// <summary>
    /// Thời gian cập nhật gần nhất
    /// </summary>
    public DateTime? UpdatedAt { get; set; }

    /// <summary>
    /// Trạng thái : 0.Chưa xóa 1.Đã xóa
    /// </summary>
    public ulong? IsDelete { get; set; }

    public int? OtpType { get; set; }

    public virtual User EmailNavigation { get; set; } = null!;
}
