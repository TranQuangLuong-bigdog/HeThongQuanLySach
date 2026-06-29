using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace HeThongQuanLySach.Models;

[Table("NhaXuatBan")]
public partial class NhaXuatBan
{
    [Key]
    [Column("MaNXB")]
    public int MaNxb { get; set; }

    [Column("TenNXB")]
    [StringLength(150)]
    public string TenNxb { get; set; } = null!;

    [StringLength(255)]
    public string? DiaChi { get; set; }

    [Column("SDT")]
    [StringLength(15)]
    [Unicode(false)]
    public string? Sdt { get; set; }

    [InverseProperty("MaNxbNavigation")]
    public virtual ICollection<Sach> Saches { get; set; } = new List<Sach>();
}
