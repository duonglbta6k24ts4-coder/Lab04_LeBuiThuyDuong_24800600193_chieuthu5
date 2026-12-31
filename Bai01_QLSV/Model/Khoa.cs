using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace Bai01_QLSV.Model
{
    public class Khoa
    {
        public int Id { get; set; }

        [DisplayName("Tên Khoa")]
        public string TenKhoa { get; set; } = string.Empty;

        [DisplayName("Năm thành lập")]
        public int? NamThanhLap { get; set; }

        [DisplayName("Tổng số Giảng viên")]
        public int? TongSoGiangVien { get; set; }

        [Browsable(false)]
        public ICollection<SinhVien> SinhViens { get; set; } = new List<SinhVien>();

        public override string ToString() => TenKhoa;
    }
}
