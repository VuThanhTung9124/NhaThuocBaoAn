namespace NhaThuocBaoAn.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("DiaChi")]
    public partial class DiaChi
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public DiaChi()
        {
            DonHangs = new HashSet<DonHang>();
        }

        public int id { get; set; }

        public int? nguoiDungId { get; set; }

        [StringLength(100)]
        public string tenNguoiNhan { get; set; }

        [StringLength(15)]
        public string soDienThoai { get; set; }

        [StringLength(255)]
        public string diaChiCuThe { get; set; }

        [StringLength(100)]
        public string tinhThanh { get; set; }

        [StringLength(100)]
        public string quanHuyen { get; set; }

        [StringLength(100)]
        public string phuongXa { get; set; }

        public virtual NguoiDung NguoiDung { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<DonHang> DonHangs { get; set; }
    }
}
