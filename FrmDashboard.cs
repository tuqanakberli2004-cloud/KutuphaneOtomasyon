using System;
using System.Drawing;
using System.Windows.Forms;
using Kutuphane.BLL;
using ZedGraph;

namespace Kutuphane.UI
{
    public class FrmDashboard : Form
    {
        private ZedGraphControl zgc = null!;
        private readonly BookService _bookService = new BookService();
        private readonly LoanService _loanService = new LoanService();
        private int _total;
        private int _loaned;
        private int _available;

        public FrmDashboard()
        {
            Text = "Kütüphane Dashboard";
            Size = new Size(1200, 750);
            StartPosition = FormStartPosition.CenterScreen;
            Font = new Font("Segoe UI", 10F);
            Initialize();
            LoadData();
        }

        private void Initialize()
        {
            zgc = new ZedGraphControl 
            { 
                Dock = DockStyle.Fill,
                IsEnableHZoom = true,
                IsEnableVZoom = true,
                IsEnableHPan = true,
                IsEnableVPan = true
            };
            zgc.ContextMenuBuilder += Zgc_ContextMenuBuilder;
            zgc.MouseMoveEvent += Zgc_MouseMoveEvent;
            Controls.Add(zgc);
        }

        private void Zgc_ContextMenuBuilder(ZedGraphControl control, ContextMenuStrip menuStrip, Point mousePt, ZedGraphControl.ContextMenuObjectState objState)
        {
            menuStrip.Items.Add(new ToolStripSeparator());
            
            var resetItem = new ToolStripMenuItem("Yakınlaştırmayı Sıfırla");
            resetItem.Click += (s, e) => 
            { 
                control.ZoomOutAll(control.GraphPane);
                control.Refresh();
            };
            
            var zoomInItem = new ToolStripMenuItem("Yakınlaştır (+)");
            zoomInItem.Click += (s, e) => 
            { 
                control.ZoomPane(control.GraphPane, 1.3, mousePt, true);
                control.Refresh();
            };
            
            var zoomOutItem = new ToolStripMenuItem("Uzaklaştır (-)");
            zoomOutItem.Click += (s, e) => 
            { 
                control.ZoomPane(control.GraphPane, 1.0 / 1.3, mousePt, true);
                control.Refresh();
            };

            menuStrip.Items.Add(zoomInItem);
            menuStrip.Items.Add(zoomOutItem);
            menuStrip.Items.Add(resetItem);
        }

        private bool Zgc_MouseMoveEvent(ZedGraphControl control, MouseEventArgs e)
        {
            return false;
        }

        private void LoadData()
        {
            try
            {
                var books = _bookService.GetAllBooks();
                var total = books?.Rows.Count ?? 0;
                var loaned = _loanService.GetActiveLoanCount();
                var available = Math.Max(0, total - loaned);

                _total = total;
                _loaned = loaned;
                _available = available;
                
                Console.WriteLine($"Dashboard: Total={total}, Loaned={loaned}, Available={available}");
                UpdateGraph();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Dashboard LoadData Error: {ex.Message}\n{ex.StackTrace}");
                MessageBox.Show("Dashboard yüklenirken hata: " + ex.Message);
            }
        }

        private void UpdateGraph()
        {
            var pane = zgc.GraphPane;
            pane.CurveList.Clear();
            pane.GraphObjList.Clear();

            // Başlık - Büyük, kalın, koyu renk
            pane.Title.Text = "Kütüphane - Kitap İstatistikleri (Toplam: " + _total + " | Ödünç: " + _loaned + " | Mevcut: " + _available + ")";
            pane.Title.FontSpec.Size = 16;
            pane.Title.FontSpec.IsBold = true;
            pane.Title.FontSpec.FontColor = Color.FromArgb(25, 25, 112);  // Midnight Blue

            // Eksen başlıkları - daha kalın ve büyük
            pane.XAxis.Title.Text = "Kitap Durumu";
            pane.XAxis.Title.FontSpec.Size = 12;
            pane.XAxis.Title.FontSpec.IsBold = true;
            pane.XAxis.Title.FontSpec.FontColor = Color.FromArgb(40, 40, 40);
            
            pane.YAxis.Title.Text = "Kitap Sayısı";
            pane.YAxis.Title.FontSpec.Size = 12;
            pane.YAxis.Title.FontSpec.IsBold = true;
            pane.YAxis.Title.FontSpec.FontColor = Color.FromArgb(40, 40, 40);

            string[] labels = new[] { "İstatistikler" };

            var listTotal = new PointPairList();
            var listLoaned = new PointPairList();
            var listAvailable = new PointPairList();

            // Aynı X pozisyonunda barları göster (clustered)
            listTotal.Add(0, _total);
            listLoaned.Add(0, _loaned);
            listAvailable.Add(0, _available);

            // Daha canlı ve saturated renkler
            var barTotal = pane.AddBar("Toplam Kitaplar", listTotal, Color.FromArgb(70, 130, 180));      // Steel Blue
            var barLoan = pane.AddBar("Ödünç Verilmiş", listLoaned, Color.FromArgb(255, 165, 0));         // Darker Orange
            var barAvail = pane.AddBar("Mevcut", listAvailable, Color.FromArgb(34, 150, 34)); // Brighter Green

            pane.BarSettings.Type = BarType.Cluster;
            pane.BarSettings.ClusterScaleWidth = 0.60;

            // Bar genlikleri ve stilini ayarla
            barTotal.Bar.Border.IsVisible = true;
            barTotal.Bar.Border.Color = Color.FromArgb(50, 100, 150);
            barLoan.Bar.Border.IsVisible = true;
            barLoan.Bar.Border.Color = Color.FromArgb(200, 130, 0);
            barAvail.Bar.Border.IsVisible = true;
            barAvail.Bar.Border.Color = Color.FromArgb(20, 100, 20);

            // X ekseni - metin etiketleri, dönüş ile iyileştirildi
            pane.XAxis.Type = AxisType.Text;
            pane.XAxis.Scale.TextLabels = labels;
            pane.XAxis.MajorTic.IsBetweenLabels = true;
            pane.XAxis.MajorTic.Size = 5f;
            pane.XAxis.Scale.FontSpec.Size = 12;
            pane.XAxis.Scale.FontSpec.IsBold = true;

            // Y ekseni - kalın yazı
            pane.YAxis.Scale.Min = 0;
            pane.YAxis.Scale.MajorStep = CalculateMajorStep(Math.Max(_total, Math.Max(_loaned, _available)));
            pane.YAxis.MinorTic.IsOutside = false;
            pane.YAxis.MajorTic.IsOutside = false;
            pane.YAxis.Scale.FontSpec.Size = 11;
            pane.YAxis.Scale.FontSpec.IsBold = true;

            // Legend - kalın, sağ üst, daha görünür
            pane.Legend.IsVisible = true;
            pane.Legend.Location.AlignH = AlignH.Right;
            pane.Legend.Location.AlignV = AlignV.Top;
            pane.Legend.FontSpec.Size = 11;
            pane.Legend.FontSpec.IsBold = true;
            pane.Legend.FontSpec.IsItalic = false;
            pane.Legend.Fill = new Fill(Color.FromArgb(255, 255, 255, 220));  // Yarı şeffaf beyaz arka plan

            // Arka plan - beyaz grafik, hafif gri panel
            pane.Chart.Fill = new Fill(Color.White);
            pane.Fill = new Fill(Color.FromArgb(250, 250, 250));  // Daha açık gri

            // Grid çizgileri - hafif, göze hoş
            pane.YAxis.MajorGrid.IsVisible = true;
            pane.YAxis.MajorGrid.DashOff = 5;
            pane.YAxis.MajorGrid.Color = Color.FromArgb(200, 200, 200);

            // Kenar boşlukları
            pane.Margin.Left = 70;
            pane.Margin.Right = 30;
            pane.Margin.Top = 80;
            pane.Margin.Bottom = 60;

            zgc.AxisChange();
            zgc.Invalidate();
        }

        private double CalculateMajorStep(int maxValue)
        {
            if (maxValue <= 5) return 1;
            if (maxValue <= 10) return 2;
            if (maxValue <= 50) return 10;
            if (maxValue <= 100) return 20;
            if (maxValue <= 500) return 50;
            return 100;
        }
    }
}
