using OpenCvSharp;
using OpenCvSharp.Extensions;

namespace OpenCvApp;

public partial class Form1 : Form
{
    private Mat? _orijinal;
    private Mat? _islenmiş;
    private VideoCapture? _kamera;
    private System.Windows.Forms.Timer? _kameraTimer;

    public Form1()
    {
        InitializeComponent();
        WireEvents();
    }

    // ── Olay Bağlama ─────────────────────────────────────────────────
    private void WireEvents()
    {
        btnAc.Click      += BtnAc_Click;
        btnKamera.Click  += BtnKamera_Click;
        btnKapat.Click   += BtnKapat_Click;

        btnGray.Click    += (_, _) => UygulaFiltre(Gri);
        btnBlur.Click    += (_, _) => UygulaFiltre(Bulanik);
        btnCanny.Click   += (_, _) => UygulaFiltre(KenarTespiti);
        btnEsitle.Click  += (_, _) => UygulaFiltre(HistogramEsitle);
        btnRotate.Click  += (_, _) => UygulaFiltre(Dondur);
        btnFlip.Click    += (_, _) => UygulaFiltre(Cevir);

        btnSifirla.Click += BtnSifirla_Click;
        btnKaydet.Click  += BtnKaydet_Click;

        FormClosing += (_, _) => KameraKapat();
    }

    // ── Dosya Açma ───────────────────────────────────────────────────
    private void BtnAc_Click(object? sender, EventArgs e)
    {
        using var dlg = new OpenFileDialog
        {
            Filter = "Resim Dosyaları|*.jpg;*.jpeg;*.png;*.bmp;*.tiff;*.webp|Tümü|*.*",
            Title  = "Resim Seç"
        };

        if (dlg.ShowDialog() != DialogResult.OK) return;

        KameraKapat();
        _orijinal?.Dispose();
        _islenmiş?.Dispose();

        _orijinal = Cv2.ImRead(dlg.FileName, ImreadModes.Color);
        if (_orijinal.Empty())
        {
            MessageBox.Show("Görüntü yüklenemedi!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        _islenmiş = _orijinal.Clone();
        GosterGoruntu(picOrijinal, _orijinal);
        GosterGoruntu(picIslenmiş, _islenmiş);
        BilgileriGunelle(dlg.FileName, _orijinal);
        lblDurum.Text = $"Yüklendi: {Path.GetFileName(dlg.FileName)}";
    }

    // ── Kamera ───────────────────────────────────────────────────────
    private void BtnKamera_Click(object? sender, EventArgs e)
    {
        if (_kamera != null)
        {
            KameraKapat();
            btnKamera.Text      = "Kamera Aç";
            btnKamera.BackColor = Color.FromArgb(0, 153, 76);
            lblDurum.Text       = "Kamera kapatıldı";
            return;
        }

        _kamera = new VideoCapture(0);
        if (!_kamera.IsOpened())
        {
            MessageBox.Show("Kamera açılamadı!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            _kamera.Dispose();
            _kamera = null;
            return;
        }

        _kameraTimer          = new System.Windows.Forms.Timer { Interval = 33 };
        _kameraTimer.Tick    += KameraFrame_Tick;
        _kameraTimer.Start();

        btnKamera.Text      = "Kamera Kapat";
        btnKamera.BackColor = Color.FromArgb(200, 60, 0);
        lblDurum.Text       = "Kamera aktif (33 ms/kare)";
    }

    private void KameraFrame_Tick(object? sender, EventArgs e)
    {
        var frame = new Mat();
        if (!(_kamera?.Read(frame) ?? false) || frame.Empty())
        {
            frame.Dispose();
            return;
        }

        _orijinal?.Dispose();
        _orijinal = frame;

        GosterGoruntu(picOrijinal, _orijinal);

        _islenmiş?.Dispose();
        _islenmiş = _orijinal.Clone();
        GosterGoruntu(picIslenmiş, _islenmiş);
    }

    private void KameraKapat()
    {
        _kameraTimer?.Stop();
        _kameraTimer?.Dispose();
        _kameraTimer = null;
        _kamera?.Dispose();
        _kamera = null;
    }

    private void BtnKapat_Click(object? sender, EventArgs e)
    {
        KameraKapat();
        _orijinal?.Dispose(); _orijinal = null;
        _islenmiş?.Dispose(); _islenmiş = null;
        picOrijinal.Image?.Dispose(); picOrijinal.Image = null;
        picIslenmiş.Image?.Dispose(); picIslenmiş.Image = null;
        lblDosyaAdi.Text = "Dosya: -";
        lblBoyut.Text    = "Boyut: -";
        lblDeger1.Text   = "Kanal: -";
        lblDeger2.Text   = "Tip: -";
        btnKamera.Text      = "Kamera Aç";
        btnKamera.BackColor = Color.FromArgb(0, 153, 76);
        lblDurum.Text = "Kapatıldı";
    }

    // ── Filtre Uygulama ───────────────────────────────────────────────
    private void UygulaFiltre(Func<Mat, Mat> filtre)
    {
        if (_orijinal == null || _orijinal.Empty())
        {
            lblDurum.Text = "Önce bir görüntü yükleyin.";
            return;
        }

        try
        {
            var sonuc = filtre(_orijinal);
            _islenmiş?.Dispose();
            _islenmiş = sonuc;
            GosterGoruntu(picIslenmiş, _islenmiş);
            lblDurum.Text = "Filtre uygulandı.";
        }
        catch (Exception ex)
        {
            lblDurum.Text = $"Hata: {ex.Message}";
        }
    }

    // ── Filtre Metodları ─────────────────────────────────────────────
    private static Mat Gri(Mat src)
    {
        var dst = new Mat();
        Cv2.CvtColor(src, dst, ColorConversionCodes.BGR2GRAY);
        return dst;
    }

    private static Mat Bulanik(Mat src)
    {
        var dst = new Mat();
        Cv2.GaussianBlur(src, dst, new OpenCvSharp.Size(15, 15), 0);
        return dst;
    }

    private static Mat KenarTespiti(Mat src)
    {
        var gray = new Mat();
        var dst  = new Mat();
        Cv2.CvtColor(src, gray, ColorConversionCodes.BGR2GRAY);
        Cv2.Canny(gray, dst, 50, 150);
        gray.Dispose();
        return dst;
    }

    private static Mat HistogramEsitle(Mat src)
    {
        var gray  = new Mat();
        var dst   = new Mat();
        Cv2.CvtColor(src, gray, ColorConversionCodes.BGR2GRAY);
        Cv2.EqualizeHist(gray, dst);
        gray.Dispose();
        return dst;
    }

    private static Mat Dondur(Mat src)
    {
        var dst = new Mat();
        Cv2.Rotate(src, dst, RotateFlags.Rotate90Clockwise);
        return dst;
    }

    private static Mat Cevir(Mat src)
    {
        var dst = new Mat();
        Cv2.Flip(src, dst, FlipMode.Y);
        return dst;
    }

    // ── Yardımcı Metodlar ────────────────────────────────────────────
    private static void GosterGoruntu(PictureBox pb, Mat mat)
    {
        var eski = pb.Image;
        pb.Image = BitmapConverter.ToBitmap(mat);
        eski?.Dispose();
    }

    private void BilgileriGunelle(string dosyaYolu, Mat mat)
    {
        lblDosyaAdi.Text = $"Dosya: {Path.GetFileName(dosyaYolu)}";
        lblBoyut.Text    = $"Boyut: {mat.Width} x {mat.Height}";
        lblDeger1.Text   = $"Kanal: {mat.Channels()}";
        lblDeger2.Text   = $"Tip: {mat.Type()}";
    }

    private void BtnSifirla_Click(object? sender, EventArgs e)
    {
        if (_orijinal == null || _orijinal.Empty()) return;
        _islenmiş?.Dispose();
        _islenmiş = _orijinal.Clone();
        GosterGoruntu(picIslenmiş, _islenmiş);
        lblDurum.Text = "Görüntü sıfırlandı.";
    }

    private void BtnKaydet_Click(object? sender, EventArgs e)
    {
        if (_islenmiş == null || _islenmiş.Empty())
        {
            lblDurum.Text = "Kaydedilecek görüntü yok.";
            return;
        }

        using var dlg = new SaveFileDialog
        {
            Filter   = "PNG|*.png|JPEG|*.jpg|BMP|*.bmp",
            FileName = "islenmiş_goruntu",
            Title    = "Görüntüyü Kaydet"
        };

        if (dlg.ShowDialog() != DialogResult.OK) return;

        Cv2.ImWrite(dlg.FileName, _islenmiş);
        lblDurum.Text = $"Kaydedildi: {dlg.FileName}";
    }
}
