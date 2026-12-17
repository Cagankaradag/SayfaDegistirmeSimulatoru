using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace SayfaDegistirmeSimulatoru
{
    public partial class Form1 : Form
    {
        TextBox txtDizi;
        NumericUpDown numFrame;
        Button btnHesapla;
        Button btnRastgele;

        Label lblFifoSonuc;
        Label lblLruSonuc;
        Label lblOptSonuc;

        DataGridView gridFifo;
        DataGridView gridLru;
        DataGridView gridOpt;

        public Form1()
        {
            InitializeComponent();
            FormuHazirla();
            Hesapla();
        }

        private void FormuHazirla()
        {
            this.Text = "Sayfa Degistirme Algoritmalari Simulatoru";
            this.Size = new Size(1100, 670);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.WhiteSmoke;
            this.Font = new Font("Segoe UI", 9.5f);
            this.Controls.Clear();

            // Ust giris alani
            Label lblDizi = new Label();
            lblDizi.Text = "Referans Dizisi:";
            lblDizi.Location = new Point(20, 20);
            lblDizi.AutoSize = true;
            this.Controls.Add(lblDizi);

            txtDizi = new TextBox();
            txtDizi.Text = "7, 0, 1, 2, 0, 3, 0, 4, 2, 3, 0, 3, 2";
            txtDizi.Location = new Point(125, 17);
            txtDizi.Size = new Size(370, 25);
            this.Controls.Add(txtDizi);

            Label lblFrame = new Label();
            lblFrame.Text = "Frame Sayisi:";
            lblFrame.Location = new Point(515, 20);
            lblFrame.AutoSize = true;
            this.Controls.Add(lblFrame);

            numFrame = new NumericUpDown();
            numFrame.Minimum = 1;
            numFrame.Maximum = 6;
            numFrame.Value = 3;
            numFrame.Location = new Point(605, 17);
            numFrame.Size = new Size(55, 25);
            this.Controls.Add(numFrame);

            btnHesapla = new Button();
            btnHesapla.Text = "Simulasyonu Baslat";
            btnHesapla.Location = new Point(680, 14);
            btnHesapla.Size = new Size(155, 30);
            btnHesapla.BackColor = Color.SteelBlue;
            btnHesapla.ForeColor = Color.White;
            btnHesapla.Click += new EventHandler(btnHesapla_Click);
            this.Controls.Add(btnHesapla);

            btnRastgele = new Button();
            btnRastgele.Text = "Rastgele Dizi Uret";
            btnRastgele.Location = new Point(845, 14);
            btnRastgele.Size = new Size(145, 30);
            btnRastgele.Click += new EventHandler(btnRastgele_Click);
            this.Controls.Add(btnRastgele);

            // Sonuc ozet etiketleri
            lblFifoSonuc = OzetLabelOlustur(20, 62, Color.LightSteelBlue);
            lblLruSonuc = OzetLabelOlustur(370, 62, Color.Khaki);
            lblOptSonuc = OzetLabelOlustur(720, 62, Color.LightGreen);

            this.Controls.Add(lblFifoSonuc);
            this.Controls.Add(lblLruSonuc);
            this.Controls.Add(lblOptSonuc);

            // Algoritma tablolari
            gridFifo = TabloOlustur("1) FIFO (Ilk Giren Ilk Cikar)", 118);
            gridLru = TabloOlustur("2) LRU (En Az Yakin Zamanda Kullanilan)", 288);
            gridOpt = TabloOlustur("3) Optimal (Ileride En Gec Kullanilacak)", 458);
        }

        private Label OzetLabelOlustur(int x, int y, Color renk)
        {
            Label lbl = new Label();
            lbl.Location = new Point(x, y);
            lbl.Size = new Size(340, 42);
            lbl.BackColor = renk;
            lbl.BorderStyle = BorderStyle.FixedSingle;
            lbl.TextAlign = ContentAlignment.MiddleCenter;
            lbl.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            return lbl;
        }

        private DataGridView TabloOlustur(string baslik, int y)
        {
            Label lbl = new Label();
            lbl.Text = baslik;
            lbl.Location = new Point(20, y);
            lbl.AutoSize = true;
            lbl.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            this.Controls.Add(lbl);

            DataGridView grid = new DataGridView();
            grid.Location = new Point(20, y + 22);
            grid.Size = new Size(1040, 138);
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.ReadOnly = true;
            grid.RowHeadersWidth = 85;
            grid.BackgroundColor = Color.White;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            grid.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.DarkSlateGray;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersHeight = 28;

            this.Controls.Add(grid);
            return grid;
        }

        private void btnHesapla_Click(object sender, EventArgs e)
        {
            Hesapla();
        }

        private void btnRastgele_Click(object sender, EventArgs e)
        {
            Random rnd = new Random();
            string yeniDizi = "";

            for (int i = 0; i < 13; i++)
            {
                yeniDizi += rnd.Next(0, 8);
                if (i < 12)
                {
                    yeniDizi += ", ";
                }
            }

            txtDizi.Text = yeniDizi;
            Hesapla();
        }

        private void Hesapla()
        {
            // Kullanicinin girdigi metni sayilara cevir
            string[] parcalar = txtDizi.Text.Split(new char[] { ',', ' ', ';' }, StringSplitOptions.RemoveEmptyEntries);

            if (parcalar.Length == 0)
            {
                MessageBox.Show("Lutfen referans dizisi girin.");
                return;
            }

            int[] sayfalar = new int[parcalar.Length];
            for (int i = 0; i < parcalar.Length; i++)
            {
                int sayi;
                if (!int.TryParse(parcalar[i], out sayi))
                {
                    MessageBox.Show("Gecersiz sayi girdiniz: " + parcalar[i]);
                    return;
                }
                sayfalar[i] = sayi;
            }

            int frameSayisi = (int)numFrame.Value;

            Sonuc fifo = FifoCalistir(sayfalar, frameSayisi);
            Sonuc lru = LruCalistir(sayfalar, frameSayisi);
            Sonuc opt = OptimalCalistir(sayfalar, frameSayisi);

            TabloDoldur(gridFifo, sayfalar, frameSayisi, fifo);
            TabloDoldur(gridLru, sayfalar, frameSayisi, lru);
            TabloDoldur(gridOpt, sayfalar, frameSayisi, opt);

            double fifoOran = (double)fifo.HitSayisi / sayfalar.Length * 100;
            double lruOran = (double)lru.HitSayisi / sayfalar.Length * 100;
            double optOran = (double)opt.HitSayisi / sayfalar.Length * 100;

            lblFifoSonuc.Text = "FIFO | Fault: " + fifo.FaultSayisi + " - Hit: " + fifo.HitSayisi + " (%" + fifoOran.ToString("0.0") + ")";
            lblLruSonuc.Text = "LRU | Fault: " + lru.FaultSayisi + " - Hit: " + lru.HitSayisi + " (%" + lruOran.ToString("0.0") + ")";
            lblOptSonuc.Text = "Optimal | Fault: " + opt.FaultSayisi + " - Hit: " + opt.HitSayisi + " (%" + optOran.ToString("0.0") + ")";
        }

        private void TabloDoldur(DataGridView grid, int[] sayfalar, int frameSayisi, Sonuc sonuc)
        {
            grid.Columns.Clear();
            grid.Rows.Clear();

            for (int i = 0; i < sayfalar.Length; i++)
            {
                grid.Columns.Add("c" + i, (i + 1) + ": [" + sayfalar[i] + "]");
            }

            for (int f = 0; f < frameSayisi; f++)
            {
                int satir = grid.Rows.Add();
                grid.Rows[satir].HeaderCell.Value = "Frame " + (f + 1);

                for (int i = 0; i < sayfalar.Length; i++)
                {
                    if (sonuc.Adimlar[i, f] == -1)
                        grid.Rows[satir].Cells[i].Value = "-";
                    else
                        grid.Rows[satir].Cells[i].Value = sonuc.Adimlar[i, f].ToString();
                }
            }

            int durumSatiri = grid.Rows.Add();
            grid.Rows[durumSatiri].HeaderCell.Value = "Durum";

            for (int i = 0; i < sayfalar.Length; i++)
            {
                if (sonuc.HitMi[i])
                {
                    grid.Rows[durumSatiri].Cells[i].Value = "HIT";
                    grid.Rows[durumSatiri].Cells[i].Style.BackColor = Color.LightGreen;
                }
                else
                {
                    grid.Rows[durumSatiri].Cells[i].Value = "FAULT";
                    grid.Rows[durumSatiri].Cells[i].Style.BackColor = Color.LightCoral;
                }
            }

            grid.ClearSelection();
        }

        private bool BellekteVarMi(int[] frames, int arananSayfa)
        {
            for (int i = 0; i < frames.Length; i++)
            {
                if (frames[i] == arananSayfa)
                    return true;
            }
            return false;
        }

        private int BosYerBul(int[] frames)
        {
            for (int i = 0; i < frames.Length; i++)
            {
                if (frames[i] == -1)
                    return i;
            }
            return -1;
        }

        private Sonuc FifoCalistir(int[] sayfalar, int frameSayisi)
        {
            int[,] adimlar = new int[sayfalar.Length, frameSayisi];
            bool[] hitMi = new bool[sayfalar.Length];
            int[] frames = new int[frameSayisi];
            for (int i = 0; i < frameSayisi; i++) frames[i] = -1;

            int sira = 0;
            int fault = 0;
            int hit = 0;

            for (int i = 0; i < sayfalar.Length; i++)
            {
                if (BellekteVarMi(frames, sayfalar[i]))
                {
                    hitMi[i] = true;
                    hit++;
                }
                else
                {
                    hitMi[i] = false;
                    fault++;
                    // En eski giren sayfayi degistir
                    frames[sira] = sayfalar[i];
                    sira = (sira + 1) % frameSayisi;
                }

                for (int f = 0; f < frameSayisi; f++)
                {
                    adimlar[i, f] = frames[f];
                }
            }

            return new Sonuc(adimlar, hitMi, fault, hit);
        }

        private Sonuc LruCalistir(int[] sayfalar, int frameSayisi)
        {
            int[,] adimlar = new int[sayfalar.Length, frameSayisi];
            bool[] hitMi = new bool[sayfalar.Length];
            int[] frames = new int[frameSayisi];
            int[] sonKullanim = new int[frameSayisi];

            for (int i = 0; i < frameSayisi; i++)
            {
                frames[i] = -1;
                sonKullanim[i] = -1;
            }

            int fault = 0;
            int hit = 0;

            for (int i = 0; i < sayfalar.Length; i++)
            {
                int bulunanIndex = -1;
                for (int f = 0; f < frameSayisi; f++)
                {
                    if (frames[f] == sayfalar[i])
                    {
                        bulunanIndex = f;
                        break;
                    }
                }

                if (bulunanIndex != -1)
                {
                    hitMi[i] = true;
                    hit++;
                    sonKullanim[bulunanIndex] = i;
                }
                else
                {
                    hitMi[i] = false;
                    fault++;

                    int bosIndex = BosYerBul(frames);
                    if (bosIndex != -1)
                    {
                        frames[bosIndex] = sayfalar[i];
                        sonKullanim[bosIndex] = i;
                    }
                    else
                    {
                        // En uzun suredir kullanilmayan frame'i bul
                        int enEskiIndex = 0;
                        for (int f = 1; f < frameSayisi; f++)
                        {
                            if (sonKullanim[f] < sonKullanim[enEskiIndex])
                            {
                                enEskiIndex = f;
                            }
                        }
                        frames[enEskiIndex] = sayfalar[i];
                        sonKullanim[enEskiIndex] = i;
                    }
                }

                for (int f = 0; f < frameSayisi; f++)
                {
                    adimlar[i, f] = frames[f];
                }
            }

            return new Sonuc(adimlar, hitMi, fault, hit);
        }

        private Sonuc OptimalCalistir(int[] sayfalar, int frameSayisi)
        {
            int[,] adimlar = new int[sayfalar.Length, frameSayisi];
            bool[] hitMi = new bool[sayfalar.Length];
            int[] frames = new int[frameSayisi];
            for (int i = 0; i < frameSayisi; i++) frames[i] = -1;

            int fault = 0;
            int hit = 0;

            for (int i = 0; i < sayfalar.Length; i++)
            {
                if (BellekteVarMi(frames, sayfalar[i]))
                {
                    hitMi[i] = true;
                    hit++;
                }
                else
                {
                    hitMi[i] = false;
                    fault++;

                    int bosIndex = BosYerBul(frames);
                    if (bosIndex != -1)
                    {
                        frames[bosIndex] = sayfalar[i];
                    }
                    else
                    {
                        // Ileride en gec kullanilacak (veya hic kullanilmayacak) sayfayi bul
                        int degisecekIndex = 0;
                        int enUzak = -1;

                        for (int f = 0; f < frameSayisi; f++)
                        {
                            int sonrakiIndex = int.MaxValue;
                            for (int k = i + 1; k < sayfalar.Length; k++)
                            {
                                if (sayfalar[k] == frames[f])
                                {
                                    sonrakiIndex = k;
                                    break;
                                }
                            }

                            if (sonrakiIndex > enUzak)
                            {
                                enUzak = sonrakiIndex;
                                degisecekIndex = f;
                            }
                        }

                        frames[degisecekIndex] = sayfalar[i];
                    }
                }

                for (int f = 0; f < frameSayisi; f++)
                {
                    adimlar[i, f] = frames[f];
                }
            }

            return new Sonuc(adimlar, hitMi, fault, hit);
        }

        class Sonuc
        {
            public int[,] Adimlar;
            public bool[] HitMi;
            public int FaultSayisi;
            public int HitSayisi;

            public Sonuc(int[,] adimlar, bool[] hitMi, int faultSayisi, int hitSayisi)
            {
                Adimlar = adimlar;
                HitMi = hitMi;
                FaultSayisi = faultSayisi;
                HitSayisi = hitSayisi;
            }
        }
    }
}