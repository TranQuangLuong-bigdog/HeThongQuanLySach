using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace HeThongQuanLySach.Models;

[Table("ThanhToan")]
public partial class ThanhToan
{
    [Key]
    public int MaThanhToan { get; set; }

    public int MaDonHang { get; set; }

    [StringLength(50)]
    public string? PhuongThucThanhToan { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? SoTien { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? NgayThanhToan { get; set; }

    [StringLength(50)]
    public string? TrangThai { get; set; }

    [ForeignKey("MaDonHang")]
    [InverseProperty("ThanhToans")]
    public virtual DonHang MaDonHangNavigation { get; set; } = null!;
}
