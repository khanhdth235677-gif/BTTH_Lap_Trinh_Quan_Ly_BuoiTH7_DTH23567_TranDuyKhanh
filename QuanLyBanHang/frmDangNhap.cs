using DocumentFormat.OpenXml.InkML;
using QuanLyBanHang.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyBanHang
{
    public partial class frmDangNhap : Form
    {

        QLBHDbContext context = new QLBHDbContext();
        public frmDangNhap()
        {
            InitializeComponent();
        }

        private void btnDangNhap_Click(object sender, EventArgs e)
        {

            string user = txtTenDangNhap.Text.Trim();
            string pass = txtMatKhau.Text.Trim();

            var tk = context.NhanVien
                .SingleOrDefault(x => x.TenDangNhap == user);

            if (tk != null && BCrypt.Net.BCrypt.Verify(pass, tk.MatKhau))
            {
                MessageBox.Show("Đăng nhập thành công!");

                this.DialogResult = DialogResult.OK;  // QUAN TRỌNG
                this.Close();                         // đóng form đăng nhập
            }
            else
            {
                MessageBox.Show("Sai tên đăng nhập hoặc mật khẩu!");
            }
        }

        private void btnHuyBo_Click(object sender, EventArgs e)
        {
            txtTenDangNhap.Clear();
            txtMatKhau.Clear();
            txtTenDangNhap.Focus();
        }
    }
}
