namespace NhaThuocBaoAn.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("NguoiDung")]
    public partial class NguoiDung
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public NguoiDung()
        {
            DiaChis = new HashSet<DiaChi>();
            DonHangs = new HashSet<DonHang>();
            GioHangs = new HashSet<GioHang>();
            HoSoSucKhoes = new HashSet<HoSoSucKhoe>();
        }

        public int id { get; set; }

        [StringLength(50)]
        public string tenDangNhap { get; set; }

        [StringLength(255)]
        public string matKhau { get; set; }

        [StringLength(100)]
        public string hoTen { get; set; }

        [StringLength(100)]
        public string email { get; set; }

        [StringLength(15)]
        public string soDienThoai { get; set; }

        [StringLength(20)]
        public string vaiTro { get; set; }

        public bool? trangThai { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<DiaChi> DiaChis { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<DonHang> DonHangs { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<GioHang> GioHangs { get; set; }
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<HoSoSucKhoe> HoSoSucKhoes { get; set; }
    }
}
