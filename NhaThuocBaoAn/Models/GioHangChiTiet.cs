namespace NhaThuocBaoAn.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("GioHangChiTiet")]
    public partial class GioHangChiTiet
    {
        public int id { get; set; }

        public int? gioHangId { get; set; }

        public int? sanPhamChiTietId { get; set; }

        public int? soLuong { get; set; }

        public virtual GioHang GioHang { get; set; }

        public virtual SanPhamChiTiet SanPhamChiTiet { get; set; }
    }
}
