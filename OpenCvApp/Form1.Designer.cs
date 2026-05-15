namespace OpenCvApp;

partial class Form1
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
            components.Dispose();
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        // ── Ana Panel Düzeni ──────────────────────────────────────────
        pnlLeft       = new Panel();
        pnlRight      = new Panel();
        pnlBottom     = new Panel();

        // ── Sol Panel: Kontroller ─────────────────────────────────────
        grpDosya      = new GroupBox();
        btnAc         = new Button();
        btnKamera     = new Button();
        btnKapat      = new Button();

        grpFiltreler  = new GroupBox();
        btnGray       = new Button();
        btnBlur       = new Button();
        btnCanny      = new Button();
        btnEsitle      = new Button();
        btnRotate     = new Button();
        btnFlip       = new Button();

        grpBilgi      = new GroupBox();
        lblDosyaAdi   = new Label();
        lblBoyut      = new Label();
        lblDeger1     = new Label();
        lblDeger2     = new Label();

        btnSifirla    = new Button();
        btnKaydet     = new Button();

        // ── Sağ Panel: Görüntüler ─────────────────────────────────────
        lblOrijinal   = new Label();
        picOrijinal   = new PictureBox();
        lblIslenmiş   = new Label();
        picIslenmiş   = new PictureBox();

        // ── Alt Panel: Durum çubuğu ───────────────────────────────────
        lblDurum      = new Label();
        progressBar   = new ProgressBar();

        // ─── pnlLeft ────────────────────────────────────────────────
        pnlLeft.Location  = new Point(0, 0);
        pnlLeft.Size      = new Size(220, 620);
        pnlLeft.BackColor = Color.FromArgb(45, 45, 48);
        pnlLeft.Controls.AddRange(new Control[]
        {
            grpDosya, grpFiltreler, grpBilgi, btnSifirla, btnKaydet
        });

        // ── grpDosya ─────────────────────────────────────────────────
        grpDosya.Text      = "Dosya İşlemleri";
        grpDosya.ForeColor = Color.White;
        grpDosya.Location  = new Point(10, 10);
        grpDosya.Size      = new Size(200, 120);
        StyleGroupBox(grpDosya);

        StyleButton(btnAc,     "Resim Aç",    new Point(10, 25), Color.FromArgb(0, 122, 204));
        StyleButton(btnKamera, "Kamera Aç",   new Point(10, 60), Color.FromArgb(0, 153, 76));
        StyleButton(btnKapat,  "Kapat",        new Point(10, 95), Color.FromArgb(180, 50, 50));
        btnAc.Size = btnKamera.Size = btnKapat.Size = new Size(180, 28);
        grpDosya.Controls.AddRange(new Control[] { btnAc, btnKamera, btnKapat });

        // ── grpFiltreler ─────────────────────────────────────────────
        grpFiltreler.Text      = "Filtreler & İşlemler";
        grpFiltreler.ForeColor = Color.White;
        grpFiltreler.Location  = new Point(10, 140);
        grpFiltreler.Size      = new Size(200, 225);
        StyleGroupBox(grpFiltreler);

        StyleButton(btnGray,   "Gri Ton",       new Point(10, 25),  Color.FromArgb(80, 80, 80));
        StyleButton(btnBlur,   "Bulanıklaştır", new Point(10, 60),  Color.FromArgb(80, 80, 80));
        StyleButton(btnCanny,  "Kenar Tespiti", new Point(10, 95),  Color.FromArgb(80, 80, 80));
        StyleButton(btnEsitle, "Histogram Eşit", new Point(10, 130), Color.FromArgb(80, 80, 80));
        StyleButton(btnRotate, "90° Döndür",    new Point(10, 165), Color.FromArgb(80, 80, 80));
        StyleButton(btnFlip,   "Yatay Çevir",   new Point(10, 200), Color.FromArgb(80, 80, 80));

        foreach (var btn in new[] { btnGray, btnBlur, btnCanny, btnEsitle, btnRotate, btnFlip })
            btn.Size = new Size(180, 28);

        grpFiltreler.Controls.AddRange(new Control[]
        {
            btnGray, btnBlur, btnCanny, btnEsitle, btnRotate, btnFlip
        });

        // ── grpBilgi ─────────────────────────────────────────────────
        grpBilgi.Text      = "Görüntü Bilgisi";
        grpBilgi.ForeColor = Color.White;
        grpBilgi.Location  = new Point(10, 375);
        grpBilgi.Size      = new Size(200, 110);
        StyleGroupBox(grpBilgi);

        StyleLabel(lblDosyaAdi, "Dosya: -",   new Point(10, 25));
        StyleLabel(lblBoyut,    "Boyut: -",   new Point(10, 48));
        StyleLabel(lblDeger1,   "Kanal: -",   new Point(10, 70));
        StyleLabel(lblDeger2,   "Tip: -",     new Point(10, 92));
        grpBilgi.Controls.AddRange(new Control[] { lblDosyaAdi, lblBoyut, lblDeger1, lblDeger2 });

        // ── Alt Butonlar ──────────────────────────────────────────────
        StyleButton(btnSifirla, "Sıfırla",   new Point(10, 495), Color.FromArgb(180, 130, 0));
        StyleButton(btnKaydet,  "Kaydet",    new Point(115, 495), Color.FromArgb(0, 122, 204));
        btnSifirla.Size = new Size(95, 32);
        btnKaydet.Size  = new Size(95, 32);

        // ─── pnlRight ───────────────────────────────────────────────
        pnlRight.Location  = new Point(220, 0);
        pnlRight.Size      = new Size(860, 620);
        pnlRight.BackColor = Color.FromArgb(30, 30, 30);
        pnlRight.Controls.AddRange(new Control[]
        {
            lblOrijinal, picOrijinal, lblIslenmiş, picIslenmiş
        });

        lblOrijinal.Text      = "Orijinal Görüntü";
        lblOrijinal.ForeColor = Color.LightGray;
        lblOrijinal.Font      = new Font("Segoe UI", 10, FontStyle.Bold);
        lblOrijinal.Location  = new Point(10, 5);
        lblOrijinal.Size      = new Size(400, 22);
        lblOrijinal.TextAlign = ContentAlignment.MiddleCenter;

        picOrijinal.Location  = new Point(10, 30);
        picOrijinal.Size      = new Size(415, 580);
        picOrijinal.SizeMode  = PictureBoxSizeMode.Zoom;
        picOrijinal.BackColor = Color.FromArgb(20, 20, 20);
        picOrijinal.BorderStyle = BorderStyle.FixedSingle;

        lblIslenmiş.Text      = "İşlenmiş Görüntü";
        lblIslenmiş.ForeColor = Color.LightGray;
        lblIslenmiş.Font      = new Font("Segoe UI", 10, FontStyle.Bold);
        lblIslenmiş.Location  = new Point(435, 5);
        lblIslenmiş.Size      = new Size(415, 22);
        lblIslenmiş.TextAlign = ContentAlignment.MiddleCenter;

        picIslenmiş.Location  = new Point(435, 30);
        picIslenmiş.Size      = new Size(415, 580);
        picIslenmiş.SizeMode  = PictureBoxSizeMode.Zoom;
        picIslenmiş.BackColor = Color.FromArgb(20, 20, 20);
        picIslenmiş.BorderStyle = BorderStyle.FixedSingle;

        // ─── pnlBottom ──────────────────────────────────────────────
        pnlBottom.Location  = new Point(0, 620);
        pnlBottom.Size      = new Size(1080, 30);
        pnlBottom.BackColor = Color.FromArgb(0, 122, 204);
        pnlBottom.Controls.Add(lblDurum);
        pnlBottom.Controls.Add(progressBar);

        lblDurum.Text      = "Hazır";
        lblDurum.ForeColor = Color.White;
        lblDurum.Location  = new Point(10, 6);
        lblDurum.Size      = new Size(700, 18);
        lblDurum.Font      = new Font("Segoe UI", 9);

        progressBar.Location = new Point(750, 4);
        progressBar.Size     = new Size(320, 22);
        progressBar.Visible  = false;

        // ─── Form ────────────────────────────────────────────────────
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode       = AutoScaleMode.Font;
        ClientSize          = new Size(1080, 650);
        Text                = "OpenCV Görüntü İşleme - C#";
        BackColor           = Color.FromArgb(30, 30, 30);
        MinimumSize         = new Size(1080, 650);

        Controls.Add(pnlLeft);
        Controls.Add(pnlRight);
        Controls.Add(pnlBottom);
    }

    // ── Yardımcı stil metodları ───────────────────────────────────────
    private static void StyleButton(Button btn, string text, Point loc, Color backColor)
    {
        btn.Text      = text;
        btn.Location  = loc;
        btn.BackColor = backColor;
        btn.ForeColor = Color.White;
        btn.FlatStyle = FlatStyle.Flat;
        btn.FlatAppearance.BorderSize  = 0;
        btn.Font      = new Font("Segoe UI", 9, FontStyle.Bold);
        btn.Cursor    = Cursors.Hand;
    }

    private static void StyleLabel(Label lbl, string text, Point loc)
    {
        lbl.Text      = text;
        lbl.Location  = loc;
        lbl.ForeColor = Color.LightGray;
        lbl.Font      = new Font("Segoe UI", 8);
        lbl.AutoSize  = true;
    }

    private static void StyleGroupBox(GroupBox grp)
    {
        grp.BackColor = Color.FromArgb(45, 45, 48);
        grp.FlatStyle = FlatStyle.Flat;
        grp.Font      = new Font("Segoe UI", 9, FontStyle.Bold);
    }

    #endregion

    // ── Kontrol tanımları ─────────────────────────────────────────────
    private Panel      pnlLeft, pnlRight, pnlBottom;
    private GroupBox   grpDosya, grpFiltreler, grpBilgi;
    private Button     btnAc, btnKamera, btnKapat;
    private Button     btnGray, btnBlur, btnCanny, btnEsitle, btnRotate, btnFlip;
    private Button     btnSifirla, btnKaydet;
    private Label      lblDosyaAdi, lblBoyut, lblDeger1, lblDeger2;
    private Label      lblOrijinal, lblIslenmiş, lblDurum;
    private PictureBox picOrijinal, picIslenmiş;
    private ProgressBar progressBar;
}
