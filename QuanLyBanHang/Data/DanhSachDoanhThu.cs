using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyBanHang.Data
{
    public class DanhSachDoanhThu
    {
        public int ID { get; set; }
        public DateTime NgayLap { get; set; }
        public int MaHoaDon { get; set; }
        public string TenKhachHang { get; set; }
        public decimal TongTien { get; set; }
    }
}
