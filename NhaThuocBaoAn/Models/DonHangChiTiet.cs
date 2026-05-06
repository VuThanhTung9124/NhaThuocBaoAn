namespace NhaThuocBaoAn.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("DonHangChiTiet")]
    public partial class DonHangChiTiet
    {
        public int id { get; set; }

        public int? donHangId { get; set; }

        public int? sanPhamChiTietId { get; set; }
        public int? hoSoSucKhoeId { get; set; }

        public decimal? gia { get; set; }

        public int? soLuong { get; set; }

        public virtual DonHang DonHang { get; set; }

        public virtual SanPhamChiTiet SanPhamChiTiet { get; set; }
        public virtual HoSoSucKhoe HoSoSucKhoe { get; set; }
    }
}
