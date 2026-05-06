using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NhaThuocBaoAn.Models
{
    [Table("HoSoSucKhoe")]
    public partial class HoSoSucKhoe
    {
        public HoSoSucKhoe()
        {
            DonHangChiTiets = new HashSet<DonHangChiTiet>();
        }

        public int id { get; set; }

        public int? nguoiDungId { get; set; }

        [StringLength(100)]
        public string hoTen { get; set; }

        public DateTime? ngaySinh { get; set; }

        [StringLength(20)]
        public string gioiTinh { get; set; }

        public double? chieuCao { get; set; }

        public double? canNang { get; set; }

        [StringLength(10)]
        public string nhomMau { get; set; }

        [StringLength(500)]
        public string diUng { get; set; }

        [StringLength(500)]
        public string benhNen { get; set; }

        [StringLength(50)]
        public string moiQuanHe { get; set; }
        [StringLength(100)]
        public string thuocDangDung { get; set; }

        [StringLength(1000)]
        public string ghiChu { get; set; }

        public DateTime? ngayTao { get; set; }

        public virtual NguoiDung NguoiDung { get; set; }

        public virtual ICollection<DonHangChiTiet> DonHangChiTiets { get; set; }
    }
}