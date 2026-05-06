namespace NhaThuocBaoAn.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("SanPham")]
    public partial class SanPham
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public SanPham()
        {
            HinhAnhs = new HashSet<HinhAnh>();
            SanPhamChiTiets = new HashSet<SanPhamChiTiet>();
        }

        public int id { get; set; }

        [StringLength(255)]
        public string tenSanPham { get; set; }

        public string moTa { get; set; }

        public string thanhPhan { get; set; }

        public string doiTuongSuDung { get; set; }

        public decimal? giaCoBan { get; set; }

        public int? loaiSanPhamId { get; set; }

        public int? thuongHieuId { get; set; }

        public int? donViTinhId { get; set; }

        public bool? trangThai { get; set; }

        public virtual DonViTinh DonViTinh { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<HinhAnh> HinhAnhs { get; set; }

        public virtual LoaiSanPham LoaiSanPham { get; set; }

        public virtual ThuongHieu ThuongHieu { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<SanPhamChiTiet> SanPhamChiTiets { get; set; }
    }
}
