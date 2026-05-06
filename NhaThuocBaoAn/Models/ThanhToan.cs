namespace NhaThuocBaoAn.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("ThanhToan")]
    public partial class ThanhToan
    {
        public int id { get; set; }

        public int? donHangId { get; set; }

        [StringLength(100)]
        public string phuongThuc { get; set; }

        [StringLength(100)]
        public string trangThai { get; set; }

        public DateTime? ngayThanhToan { get; set; }

        public virtual DonHang DonHang { get; set; }
    }
}
