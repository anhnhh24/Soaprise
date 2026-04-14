namespace Domain.Models;

public partial class Usertoken
{
    public Guid Id { get; set; }

    public ulong? IsRememberPassword { get; set; }

    public string? Token { get; set; }

    /// <summary>
    /// Thời gian hết hạn
    /// </summary>
    public DateTime? ExpiredDate { get; set; }

    /// <summary>
    /// Thời gian tạo
    /// </summary>
    public DateTime? CreateAt { get; set; }

    public Guid? UserId { get; set; }

    /// <summary>
    /// Trạng thái : 0.Chưa xóa 1.Đã xóa
    /// </summary>
    public ulong? IsDelete { get; set; }

    /// <summary>
    /// Lần cuối cập nhật
    /// </summary>
    public DateTime? UpdatedAt { get; set; }

    public virtual User? User { get; set; }
}
