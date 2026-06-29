using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace HeThongQuanLySach.Models;

[Table("TaiKhoan")]
[Index("TenDangNhap", Name = "UQ__TaiKhoan__55F68FC08DB96E7A", IsUnique = true)]
public partial class TaiKhoan
{
    [Key]
    [Column("MaTK")]
    public int MaTk { get; set; }

    [StringLength(50)]
    public string TenDangNhap { get; set; } = null!;

    [StringLength(64)]
    [Unicode(false)]
    public string? MatKhau { get; set; }

    [StringLength(20)]
    public string VaiTro { get; set; } = null!;

    public bool? TrangThai { get; set; }

    [InverseProperty("MaTkNavigation")]
    public virtual KhachHang? KhachHang { get; set; }
}
