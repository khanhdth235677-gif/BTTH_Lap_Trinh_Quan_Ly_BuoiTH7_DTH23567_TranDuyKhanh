using Microsoft.Reporting.WinForms;
using QuanLyBanHang.Data;
using System;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Data;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using static QuanLyBanHang.Reports.QLBHDataSet;

namespace QuanLyBanHang.Reports
{
    public partial class frmThongKeDoanhThu : Form
    {
        QLBHDbContext context = new QLBHDbContext();
        QLBHDataSet.DanhSachDoanhThuDataTable danhSachDoanhThuDataTable = new QLBHDataSet.DanhSachDoanhThuDataTable();
        string reportsFolder = Application.StartupPath.Replace("bin\\Debug\\net5.0-windows", "Reports");
        public frmThongKeDoanhThu()
        {
            InitializeComponent();
        }

        private void frmThongKeDoanhThu_Load(object sender, EventArgs e)
        {
            var danhSachDoanhThu = context.DanhSachDoanhThu.Select(r => new DanhSachDoanhThu
            {
                ID = r.ID,
                NgayLap = r.NgayLap,
                MaHoaDon = r.MaHoaDon,
                TenKhachHang = r.TenKhachHang,
                TongTien = r.TongTien
            }).ToList();
            danhSachDoanhThuDataTable.Clear();
            foreach (var row in danhSachDoanhThu)
            {
                danhSachDoanhThuDataTable.AddDanhSachDoanhThuRow(
                row.ID,
                row.NgayLap,
                row.MaHoaDon.ToString(),
                row.TenKhachHang,
                (int)row.TongTien);
            }
            ReportDataSource reportDataSource = new ReportDataSource();
            reportDataSource.Name = "DanhSachDoanhThu";
            reportDataSource.Value = danhSachDoanhThuDataTable;
            reportViewer.LocalReport.DataSources.Clear();
            reportViewer.LocalReport.DataSources.Add(reportDataSource);
            reportViewer.LocalReport.ReportPath = Path.Combine(reportsFolder, "rptThongKeDoanhThu.rdlc");
            reportViewer.SetDisplayMode(Microsoft.Reporting.WinForms.DisplayMode.PrintLayout);
            reportViewer.ZoomMode = ZoomMode.Percent;
            reportViewer.ZoomPercent = 100;
            reportViewer.RefreshReport();
        }
    }
}
