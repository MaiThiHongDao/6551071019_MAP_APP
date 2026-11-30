using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Windows.Forms;

namespace HotelManagement.ThongKe
{
    /// <summary>Biểu đồ cột vẽ bằng GDI+ (không cần thư viện ngoài).</summary>
    public class BarChartControl : Control
    {
        public string TieuDe { get; set; } = "";
        public string TenChuThich { get; set; } = "";
        public Color MauCot { get; set; } = Color.FromArgb(66, 133, 244);
        public bool LaTien { get; set; } = false;
        private List<KeyValuePair<string, double>> _duLieu = new List<KeyValuePair<string, double>>();

        public BarChartControl()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer
                     | ControlStyles.ResizeRedraw | ControlStyles.UserPaint, true);
            BackColor = Color.White;
            Font = new Font("Microsoft Sans Serif", 9F);
        }

        public void DatDuLieu(IEnumerable<KeyValuePair<string, double>> duLieu)
        {
            _duLieu = new List<KeyValuePair<string, double>>(duLieu);
            Invalidate();
        }

        private static double LamTronTran(double max)
        {
            if (max <= 0) return 1;
            double mu = Math.Pow(10, Math.Floor(Math.Log10(max)));
            double f = max / mu;
            double nf = f <= 1 ? 1 : f <= 2 ? 2 : f <= 5 ? 5 : 10;
            return nf * mu;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(BackColor);

            using (var penKhung = new Pen(Color.Silver))
                g.DrawRectangle(penKhung, 0, 0, Width - 1, Height - 1);

            using (var fTieuDe = new Font(Font.FontFamily, 11F, FontStyle.Bold))
                g.DrawString(TieuDe, fTieuDe, Brushes.DimGray, 10, 6);

            if (_duLieu.Count == 0)
            {
                using (var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                    g.DrawString("Không có dữ liệu trong khoảng thời gian đã chọn", Font, Brushes.Gray,
                        new RectangleF(0, 0, Width, Height), sf);
                return;
            }

            int trai = 70, phai = 20, tren = 56, duoi = 36;
            Rectangle vung = new Rectangle(trai, tren, Math.Max(10, Width - trai - phai), Math.Max(10, Height - tren - duoi));

            double max = 0;
            foreach (var kv in _duLieu) max = Math.Max(max, kv.Value);
            double tran = LamTronTran(max);
            int soNac = 5;

            // chú thích (legend)
            if (!string.IsNullOrEmpty(TenChuThich))
            {
                SizeF kt = g.MeasureString(TenChuThich, Font);
                float x = Width - kt.Width - 30;
                using (var b = new SolidBrush(MauCot)) g.FillRectangle(b, x, 12, 12, 12);
                g.DrawString(TenChuThich, Font, Brushes.DimGray, x + 16, 8);
            }

            // lưới + nhãn trục tung
            using (var penLuoi = new Pen(Color.Gainsboro))
            using (var sfPhai = new StringFormat { Alignment = StringAlignment.Far, LineAlignment = StringAlignment.Center })
            {
                for (int i = 0; i <= soNac; i++)
                {
                    float y = vung.Bottom - (float)vung.Height * i / soNac;
                    g.DrawLine(penLuoi, vung.Left, y, vung.Right, y);
                    double giaTri = tran * i / soNac;
                    string nhan = giaTri.ToString(LaTien ? "N0" : "0.##", CultureInfo.InvariantCulture);
                    g.DrawString(nhan, Font, Brushes.DimGray, new RectangleF(0, y - 10, trai - 6, 20), sfPhai);
                }
            }
            g.DrawRectangle(Pens.Gray, vung);

            // cột
            int n = _duLieu.Count;
            float rongNhom = (float)vung.Width / n;
            float rongCot = Math.Min(70f, rongNhom * 0.5f);
            using (var bCot = new SolidBrush(MauCot))
            using (var sfGiua = new StringFormat { Alignment = StringAlignment.Center })
            {
                for (int i = 0; i < n; i++)
                {
                    double v = _duLieu[i].Value;
                    float cao = (float)(v / tran * vung.Height);
                    float x = vung.Left + rongNhom * i + (rongNhom - rongCot) / 2;
                    float y = vung.Bottom - cao;
                    g.FillRectangle(bCot, x, y, rongCot, cao);

                    string giaTri = v.ToString(LaTien ? "N0" : "0.##", CultureInfo.InvariantCulture);
                    g.DrawString(giaTri, Font, Brushes.DimGray, new RectangleF(x - 20, y - 18, rongCot + 40, 18), sfGiua);
                    g.DrawString(_duLieu[i].Key, Font, Brushes.Black,
                        new RectangleF(vung.Left + rongNhom * i, vung.Bottom + 4, rongNhom, 20), sfGiua);
                }
            }
        }
    }

    /// <summary>Biểu đồ tròn vẽ bằng GDI+ kèm chú thích bên phải.</summary>
    public class PieChartControl : Control
    {
        public string TieuDe { get; set; } = "";
        private List<KeyValuePair<string, double>> _duLieu = new List<KeyValuePair<string, double>>();

        private static readonly Color[] BangMau =
        {
            Color.FromArgb(66, 133, 244), Color.FromArgb(244, 160, 40), Color.FromArgb(150, 150, 150),
            Color.FromArgb(31, 78, 140), Color.FromArgb(219, 68, 85), Color.FromArgb(52, 168, 83),
            Color.FromArgb(171, 71, 188), Color.FromArgb(0, 172, 193)
        };

        public PieChartControl()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer
                     | ControlStyles.ResizeRedraw | ControlStyles.UserPaint, true);
            BackColor = Color.White;
            Font = new Font("Microsoft Sans Serif", 9F);
        }

        public void DatDuLieu(IEnumerable<KeyValuePair<string, double>> duLieu)
        {
            _duLieu = new List<KeyValuePair<string, double>>(duLieu);
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(BackColor);

            using (var penKhung = new Pen(Color.Silver))
                g.DrawRectangle(penKhung, 0, 0, Width - 1, Height - 1);

            double tong = 0;
            foreach (var kv in _duLieu) tong += kv.Value;

            if (tong <= 0)
            {
                using (var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                    g.DrawString("Không có dữ liệu", Font, Brushes.Gray, new RectangleF(0, 0, Width, Height), sf);
                return;
            }

            int duongKinh = Math.Max(20, Math.Min(Width / 2 - 10, Height - 30));
            Rectangle hinhTron = new Rectangle(12, (Height - duongKinh) / 2, duongKinh, duongKinh);

            float goc = -90f;
            for (int i = 0; i < _duLieu.Count; i++)
            {
                double v = _duLieu[i].Value;
                if (v <= 0) continue;
                float quet = (float)(v / tong * 360.0);
                using (var b = new SolidBrush(BangMau[i % BangMau.Length]))
                    g.FillPie(b, hinhTron, goc, quet);

                // số liệu trên từng lát
                double rad = (goc + quet / 2) * Math.PI / 180.0;
                float tx = hinhTron.Left + hinhTron.Width / 2f + (float)(Math.Cos(rad) * duongKinh * 0.32);
                float ty = hinhTron.Top + hinhTron.Height / 2f + (float)(Math.Sin(rad) * duongKinh * 0.32);
                using (var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                    g.DrawString(v.ToString("0.##", CultureInfo.InvariantCulture), Font, Brushes.White, tx, ty, sf);
                goc += quet;
            }
            g.DrawEllipse(Pens.White, hinhTron);

            // chú thích
            int xCT = hinhTron.Right + 16;
            int yCT = Math.Max(10, (Height - _duLieu.Count * 22) / 2);
            for (int i = 0; i < _duLieu.Count; i++)
            {
                using (var b = new SolidBrush(BangMau[i % BangMau.Length]))
                    g.FillRectangle(b, xCT, yCT + i * 22 + 3, 12, 12);
                g.DrawString(_duLieu[i].Key, Font, Brushes.DimGray, xCT + 18, yCT + i * 22);
            }
        }
    }
}
