using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace HeThongQuanLySach.Models;

[Table("TheLoai")]
public partial class TheLoai
{
    [Key]
    public int MaTheLoai { get; set; }

    [StringLength(100)]
    public string TenTheLoai { get; set; } = null!;

    [InverseProperty("MaTheLoaiNavigation")]
    public virtual ICollection<Sach> Saches { get; set; } = new List<Sach>();
}
