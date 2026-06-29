using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace HeThongQuanLySach.Models;

[PrimaryKey("MaDonHang", "MaSach")]
[Table("ChiTietDonHang")]
public partial class ChiTietDonHang
{
    [Key]
    public int MaDonHang { get; set; }

    [Key]
    public int MaSach { get; set; }

    public int SoLuong { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? DonGia { get; set; }

    [Column(TypeName = "decimal(29, 2)")]
    public decimal? ThanhTien { get; set; }

    [ForeignKey("MaDonHang")]
    [InverseProperty("ChiTietDonHangs")]
    public virtual DonHang MaDonHangNavigation { get; set; } = null!;

    [ForeignKey("MaSach")]
    [InverseProperty("ChiTietDonHangs")]
    public virtual Sach MaSachNavigation { get; set; } = null!;
}
