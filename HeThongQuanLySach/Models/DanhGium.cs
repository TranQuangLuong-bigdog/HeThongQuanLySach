using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace HeThongQuanLySach.Models;

public partial class DanhGium
{
    [Key]
    public int MaDanhGia { get; set; }

    [Column("MaKH")]
    public int MaKh { get; set; }

    public int MaSach { get; set; }

    public int? SoSao { get; set; }

    public string? NoiDung { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? NgayDanhGia { get; set; }

    [ForeignKey("MaKh")]
    [InverseProperty("DanhGia")]
    public virtual KhachHang MaKhNavigation { get; set; } = null!;

    [ForeignKey("MaSach")]
    [InverseProperty("DanhGia")]
    public virtual Sach MaSachNavigation { get; set; } = null!;
}
