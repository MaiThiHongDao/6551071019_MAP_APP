using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using HotelManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace HotelManagement.ThongKe
{
    /// <summary>
    /// Dashboard thống kê tình hình kinh doanh theo khoảng thời gian (Lab 3 - mục 5).
    /// Giao diện được dựng bằng code (TableLayoutPanel), biểu đồ vẽ bằng GDI+ nên không phụ thuộc thư viện ngoài.
    /// </summary>
    public partial class FormThongKe : Form
    {
        private static readonly CultureInfo ViVN = new CultureInfo("vi-VN");

        private DateTimePicker dtTuNgay = null!;
        private DateTimePicker dtDenNgay = null!;
        private Button btnXemThongKe = null!;

        private Label lblDoanhThuThue = null!;
        private Label lblDoanhThuDV = null!;
        private Label lblSoPhongDat = null!;
        private Label lblLoaiPhongDoanhThuCao = null!;
        private Label lblLoaiPhongDatNhieu = null!;
        private Label lblDichVuDoanhThuCao = null!;

        private BarChartControl chartDoanhThuThue = null!;
        private BarChartControl chartSoPhongDat = null!;
        private PieChartControl chartDichVu = null!;

        public FormThongKe()
        {
            InitializeComponent();
            KhoiTaoGiaoDien();
            btnXemThongKe.Click += btnXemThongKe_Click;
        }

        // ================= DỰNG GIAO DIỆN =================

        private void KhoiTaoGiaoDien()
        {
            var goc = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3,
                BackColor = Color.Lavender,
                Padding = new Padding(8)
            };
            goc.RowStyles.Add(new RowStyle(SizeType.Absolute, 56));
            goc.RowStyles.Add(new RowStyle(SizeType.Absolute, 104));
            goc.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            Controls.Add(goc);

            goc.Controls.Add(TaoThanhChonNgay(), 0, 0);
            goc.Controls.Add(TaoHangTheTongQuan(), 0, 1);
            goc.Controls.Add(TaoThanBieuDo(), 0, 2);
        }

        private Control TaoThanhChonNgay()
        {
            var pn = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false, Padding = new Padding(6, 8, 0, 0) };
            Font f = new Font("Microsoft Sans Serif", 11F);

            dtTuNgay = new DateTimePicker { Format = DateTimePickerFormat.Long, Width = 230, Font = f };
            dtDenNgay = new DateTimePicker { Format = DateTimePickerFormat.Long, Width = 230, Font = f };
            btnXemThongKe = new Button
            {
                Text = "Xem thống kê",
                Width = 160,
                Height = 34,
                BackColor = Color.LightSkyBlue,
                Font = new Font("Microsoft Sans Serif", 11F, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat
            };

            pn.Controls.Add(new Label { Text = "Từ ngày", AutoSize = true, Font = f, Margin = new Padding(3, 7, 6, 0) });
            pn.Controls.Add(dtTuNgay);
            pn.Controls.Add(new Label { Text = "Đến ngày", AutoSize = true, Font = f, Margin = new Padding(24, 7, 6, 0) });
            pn.Controls.Add(dtDenNgay);
            pn.Controls.Add(btnXemThongKe);
            btnXemThongKe.Margin = new Padding(24, 0, 0, 0);
            return pn;
        }

        private Control TaoHangTheTongQuan()
        {
            var tb = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 1, Margin = new Padding(0) };
            for (int i = 0; i < 3; i++) tb.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / 3));

            tb.Controls.Add(TaoTheTongQuan(Color.FromArgb(255, 128, 128), Properties.Resources.ThuePhongChart,
                "Doanh thu thuê phòng", out lblDoanhThuThue), 0, 0);
            tb.Controls.Add(TaoTheTongQuan(Color.FromArgb(190, 170, 90), Properties.Resources.DichVuChart,
                "Doanh thu dịch vụ", out lblDoanhThuDV), 1, 0);
            tb.Controls.Add(TaoTheTongQuan(Color.FromArgb(130, 190, 130), Properties.Resources.DatPhongChart,
                "Số phòng đặt", out lblSoPhongDat), 2, 0);
            return tb;
        }

        private Panel TaoTheTongQuan(Color mau, Image icon, string tieuDe, out Label lblGiaTri)
        {
            var pn = new Panel { Dock = DockStyle.Fill, BackColor = mau, Margin = new Padding(3) };
            var pic = new PictureBox
            {
                Image = icon,
                SizeMode = PictureBoxSizeMode.Zoom,
                Size = new Size(64, 64),
                Location = new Point(14, 16),
                BackColor = Color.Transparent
            };
            var lblTieuDe = new Label
            {
                Text = tieuDe,
                AutoSize = true,
                ForeColor = Color.White,
                Font = new Font("Microsoft Sans Serif", 11F),
                Location = new Point(92, 18),
                BackColor = Color.Transparent
            };
            lblGiaTri = new Label
            {
                Text = "0",
                AutoSize = true,
                ForeColor = Color.White,
                Font = new Font("Microsoft Sans Serif", 15F, FontStyle.Bold),
                Location = new Point(92, 48),
                BackColor = Color.Transparent
            };
            pn.Controls.Add(pic);
            pn.Controls.Add(lblTieuDe);
            pn.Controls.Add(lblGiaTri);
            return pn;
        }

        private Control TaoThanBieuDo()
        {
            var tb = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, Margin = new Padding(0) };
            tb.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38));
            tb.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62));

            // ---- cột trái: 3 thẻ nổi bật + biểu đồ tròn ----
            var trai = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 4, Margin = new Padding(0) };
            for (int i = 0; i < 3; i++) trai.RowStyles.Add(new RowStyle(SizeType.Absolute, 84));
            trai.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            trai.Controls.Add(TaoTheNoiBat(Properties.Resources.DoanhThu, "Loại phòng doanh thu cao nhất", out lblLoaiPhongDoanhThuCao), 0, 0);
            trai.Controls.Add(TaoTheNoiBat(Properties.Resources.SoPhongDat, "Loại phòng được đặt nhiều nhất", out lblLoaiPhongDatNhieu), 0, 1);
            trai.Controls.Add(TaoTheNoiBat(Properties.Resources.DichVu, "Dịch vụ doanh thu cao nhất", out lblDichVuDoanhThuCao), 0, 2);

            chartDichVu = new PieChartControl { Dock = DockStyle.Fill, TieuDe = "Các dịch vụ được sử dụng", Margin = new Padding(3) };
            trai.Controls.Add(chartDichVu, 0, 3);

            // ---- cột phải: 2 biểu đồ cột ----
            var phai = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2, Margin = new Padding(0) };
            phai.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
            phai.RowStyles.Add(new RowStyle(SizeType.Percent, 50));

            chartDoanhThuThue = new BarChartControl
            {
                Dock = DockStyle.Fill,
                TieuDe = "Doanh thu thuê phòng",
                TenChuThich = "Doanh thu theo loại phòng",
                LaTien = true,
                MauCot = Color.FromArgb(66, 133, 244),
                Margin = new Padding(3)
            };
            chartSoPhongDat = new BarChartControl
            {
                Dock = DockStyle.Fill,
                TieuDe = "Số phòng được đặt",
                TenChuThich = "Số lượng đặt",
                LaTien = false,
                MauCot = Color.FromArgb(66, 133, 244),
                Margin = new Padding(3)
            };
            phai.Controls.Add(chartDoanhThuThue, 0, 0);
            phai.Controls.Add(chartSoPhongDat, 0, 1);

            tb.Controls.Add(trai, 0, 0);
            tb.Controls.Add(phai, 1, 0);
            return tb;
        }

        private Panel TaoTheNoiBat(Image icon, string tieuDe, out Label lblGiaTri)
        {
            var pn = new Panel { Dock = DockStyle.Fill, BackColor = Color.Thistle, Margin = new Padding(3) };
            var pic = new PictureBox
            {
                Image = icon,
                SizeMode = PictureBoxSizeMode.Zoom,
                Size = new Size(48, 48),
                Location = new Point(12, 16),
                BackColor = Color.Transparent
            };
            var lblTieuDe = new Label
            {
                Text = tieuDe,
                AutoSize = true,
                ForeColor = Color.DarkSlateBlue,
                Font = new Font("Microsoft Sans Serif", 9.5F),
                Location = new Point(72, 16),
                BackColor = Color.Transparent
            };
            lblGiaTri = new Label
            {
                Text = "—",
                AutoSize = true,
                ForeColor = Color.MediumBlue,
                Font = new Font("Microsoft Sans Serif", 11F, FontStyle.Bold),
                Location = new Point(72, 42),
                BackColor = Color.Transparent
            };
            pn.Controls.Add(pic);
            pn.Controls.Add(lblTieuDe);
            pn.Controls.Add(lblGiaTri);
            return pn;
        }

        // ================= SỰ KIỆN =================

        private void FormThongKe_Load(object sender, EventArgs e)
        {
            // Mặc định thống kê từ đầu tháng hiện tại đến hôm nay
            DateTime homNay = DateTime.Today;
            dtDenNgay.Value = homNay;
            dtTuNgay.Value = new DateTime(homNay.Year, homNay.Month, 1);

            // Nếu tháng này chưa có dữ liệu thì mở rộng về mốc ngày đặt sớm nhất để dashboard không trống
            try
            {
                using var db = new HotelManagementContext();
                bool coDuLieuThangNay = db.Ctdps.AsNoTracking()
                    .Any(c => c.DaXoa != true && c.CheckIn >= dtTuNgay.Value.Date && c.CheckIn < homNay.AddDays(1));
                if (!coDuLieuThangNay)
                {
                    DateTime? ngaySomNhat = db.Ctdps.AsNoTracking().Where(c => c.DaXoa != true)
                        .Select(c => (DateTime?)c.CheckIn).Min();
                    DateTime? ngayMuonNhat = db.Ctdps.AsNoTracking().Where(c => c.DaXoa != true)
                        .Select(c => (DateTime?)c.CheckIn).Max();
                    if (ngaySomNhat != null && ngayMuonNhat != null)
                    {
                        dtTuNgay.Value = ngaySomNhat.Value.Date;
                        dtDenNgay.Value = ngayMuonNhat.Value.Date;
                    }
                }
            }
            catch
            {
                // lỗi kết nối sẽ được báo ở LoadThongKe
            }

            LoadThongKe();
        }

        private void btnXemThongKe_Click(object sender, EventArgs e)
        {
            LoadThongKe();
        }

        // ================= TRUY VẤN + HIỂN THỊ =================

        private static string Tien(decimal v) => v.ToString("N0", ViVN) + " VND";

        private void LoadThongKe()
        {
            DateTime tu = dtTuNgay.Value.Date;
            DateTime den = dtDenNgay.Value.Date;

            if (tu > den)
            {
                MessageBox.Show("Ngày bắt đầu không được lớn hơn ngày kết thúc!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DateTime denHetNgay = den.AddDays(1);

            try
            {
                using var db = new HotelManagementContext();

                // Các lượt đặt phòng có CheckIn trong khoảng đã chọn (bỏ bản ghi đã xóa mềm)
                var datPhong = db.Ctdps
                    .AsNoTracking()
                    .Where(c => c.DaXoa != true && c.CheckIn >= tu && c.CheckIn < denHetNgay)
                    .Select(c => new
                    {
                        LoaiPhong = c.MaPhNavigation.MaLphNavigation.TenLph,
                        ThanhTien = c.ThanhTien ?? 0m
                    })
                    .ToList();

                // Các dịch vụ khách dùng trong những lượt đặt phòng ở trên
                var dichVu = db.Ctdvs
                    .AsNoTracking()
                    .Where(v => v.DaXoa != true
                                && v.MaCtdpNavigation.DaXoa != true
                                && v.MaCtdpNavigation.CheckIn >= tu
                                && v.MaCtdpNavigation.CheckIn < denHetNgay)
                    .Select(v => new
                    {
                        TenDv = v.MaDvNavigation.TenDv,
                        v.Sl,
                        ThanhTien = v.ThanhTien ?? 0m
                    })
                    .ToList();

                // ---- 3 thẻ tổng quan ----
                decimal tongThue = datPhong.Sum(x => x.ThanhTien);
                decimal tongDV = dichVu.Sum(x => x.ThanhTien);
                lblDoanhThuThue.Text = Tien(tongThue);
                lblDoanhThuDV.Text = Tien(tongDV);
                lblSoPhongDat.Text = datPhong.Count.ToString(ViVN);

                // ---- gom theo loại phòng ----
                var theoLoai = datPhong
                    .GroupBy(x => x.LoaiPhong)
                    .Select(g => new { Loai = g.Key, DoanhThu = g.Sum(x => x.ThanhTien), SoLuot = g.Count() })
                    .OrderByDescending(x => x.DoanhThu)
                    .ToList();

                var loaiDoanhThuCao = theoLoai.OrderByDescending(x => x.DoanhThu).FirstOrDefault();
                var loaiDatNhieu = theoLoai.OrderByDescending(x => x.SoLuot).ThenByDescending(x => x.DoanhThu).FirstOrDefault();

                lblLoaiPhongDoanhThuCao.Text = loaiDoanhThuCao == null
                    ? "—" : $"{loaiDoanhThuCao.Loai} ({Tien(loaiDoanhThuCao.DoanhThu)})";
                lblLoaiPhongDatNhieu.Text = loaiDatNhieu == null
                    ? "—" : $"{loaiDatNhieu.Loai} ({loaiDatNhieu.SoLuot} lượt)";

                // ---- gom theo dịch vụ ----
                var theoDV = dichVu
                    .GroupBy(x => x.TenDv)
                    .Select(g => new { Ten = g.Key, DoanhThu = g.Sum(x => x.ThanhTien), SoLuong = g.Sum(x => x.Sl) })
                    .OrderByDescending(x => x.DoanhThu)
                    .ToList();

                var dvCao = theoDV.FirstOrDefault();
                lblDichVuDoanhThuCao.Text = dvCao == null ? "—" : $"{dvCao.Ten} ({Tien(dvCao.DoanhThu)})";

                // ---- biểu đồ ----
                chartDoanhThuThue.DatDuLieu(theoLoai.Select(x =>
                    new KeyValuePair<string, double>(x.Loai, (double)x.DoanhThu)));
                chartSoPhongDat.DatDuLieu(theoLoai.OrderByDescending(x => x.SoLuot).Select(x =>
                    new KeyValuePair<string, double>(x.Loai, x.SoLuot)));
                chartDichVu.DatDuLieu(theoDV.Select(x =>
                    new KeyValuePair<string, double>(x.Ten, x.SoLuong)));
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi load thống kê: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
