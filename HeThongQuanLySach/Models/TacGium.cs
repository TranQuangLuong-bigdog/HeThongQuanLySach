using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace HeThongQuanLySach.Models;

public partial class TacGium
{
    [Key]
    public int MaTacGia { get; set; }

    [StringLength(100)]
    public string TenTacGia { get; set; } = null!;

    [StringLength(50)]
    public string? QuocTich { get; set; }

    public string? MoTa { get; set; }

    [InverseProperty("MaTacGiaNavigation")]
    public virtual ICollection<Sach> Saches { get; set; } = new List<Sach>();
}
