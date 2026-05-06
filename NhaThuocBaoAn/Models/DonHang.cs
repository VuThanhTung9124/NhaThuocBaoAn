namespace NhaThuocBaoAn.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("DonHang")]
    public partial class DonHang
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public DonHang()
        {
            DonHangChiTiets = new HashSet<DonHangChiTiet>();
            ThanhToans = new HashSet<ThanhToan>();
        }

        public int id { get; set; }

        public int? nguoiDungId { get; set; }

        public int? diaChiId { get; set; }

        public int? maGiamGiaId { get; set; }

        public int? trangThaiId { get; set; }

        public decimal? tongTien { get; set; }

        public decimal? giamGia { get; set; }

        public DateTime? ngayDat { get; set; }

        public virtual DiaChi DiaChi { get; set; }

        public virtual MaGiamGia MaGiamGia { get; set; }

        public virtual NguoiDung NguoiDung { get; set; }

        public virtual TrangThaiDonHang TrangThaiDonHang { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<DonHangChiTiet> DonHangChiTiets { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<ThanhToan> ThanhToans { get; set; }
    }
}
