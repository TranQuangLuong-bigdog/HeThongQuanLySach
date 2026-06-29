using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace HeThongQuanLySach.Models;

[Table("Sach")]
public partial class Sach
{
    [Key]
    public int MaSach { get; set; }

    [StringLength(200)]
    public string TenSach { get; set; } = null!;

    public int MaTacGia { get; set; }

    public int MaTheLoai { get; set; }

    [Column("MaNXB")]
    public int MaNxb { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? GiaNhap { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? GiaBan { get; set; }

    public int? SoLuongTon { get; set; }

    public int? NamXuatBan { get; set; }

    public string? MoTa { get; set; }

    [StringLength(255)]
    public string? AnhBia { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? NgayThem { get; set; }

    [InverseProperty("MaSachNavigation")]
    public virtual ICollection<ChiTietDonHang> ChiTietDonHangs { get; set; } = new List<ChiTietDonHang>();

    [InverseProperty("MaSachNavigation")]
    public virtual ICollection<DanhGium> DanhGia { get; set; } = new List<DanhGium>();

    [ForeignKey("MaNxb")]
    [InverseProperty("Saches")]
    public virtual NhaXuatBan MaNxbNavigation { get; set; } = null!;

    [ForeignKey("MaTacGia")]
    [InverseProperty("Saches")]
    public virtual TacGium MaTacGiaNavigation { get; set; } = null!;

    [ForeignKey("MaTheLoai")]
    [InverseProperty("Saches")]
    public virtual TheLoai MaTheLoaiNavigation { get; set; } = null!;
}
