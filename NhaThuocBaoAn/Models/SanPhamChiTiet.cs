namespace NhaThuocBaoAn.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("SanPhamChiTiet")]
    public partial class SanPhamChiTiet
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public SanPhamChiTiet()
        {
            DonHangChiTiets = new HashSet<DonHangChiTiet>();
            GioHangChiTiets = new HashSet<GioHangChiTiet>();
        }

        public int id { get; set; }

        public int? sanPhamId { get; set; }

        public int? sizeId { get; set; }

        public decimal? gia { get; set; }

        public int? soLuongTon { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<DonHangChiTiet> DonHangChiTiets { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<GioHangChiTiet> GioHangChiTiets { get; set; }

        public virtual SanPham SanPham { get; set; }

        public virtual Size Size { get; set; }
    }
}
