namespace NhaThuocBaoAn.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("HinhAnh")]
    public partial class HinhAnh
    {
        public int id { get; set; }

        public int? sanPhamId { get; set; }

        [StringLength(255)]
        public string duongDan { get; set; }

        public virtual SanPham SanPham { get; set; }
    }
}
