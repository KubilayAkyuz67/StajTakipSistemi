namespace StajTakipUygulama
{
    partial class FrmAna
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            tabAna = new TabControl();
            tpStajlar = new TabPage();
            dgvStajlar = new DataGridView();
            btnTamamla = new Button();
            btnReddet = new Button();
            btnOnayla = new Button();
            btnListele = new Button();
            cmbDurumFiltre = new ComboBox();
            lblFiltre = new Label();
            tpYeniBasvuru = new TabPage();
            grpYeniFirma = new GroupBox();
            btnFirmaEkle = new Button();
            nudKontenjan = new NumericUpDown();
            lblFirmaKontenjan = new Label();
            txtFirmaSehir = new TextBox();
            lblFirmaSehir = new Label();
            txtFirmaAd = new TextBox();
            lblFirmaAd = new Label();
            grpYeniOgrenci = new GroupBox();
            btnOgrEkle = new Button();
            cmbOgrBolum = new ComboBox();
            lblOgrBolum = new Label();
            txtOgrSoyad = new TextBox();
            lblOgrSoyad = new Label();
            txtOgrAd = new TextBox();
            lblOgrAd = new Label();
            txtOgrNo = new TextBox();
            lblOgrNo = new Label();
            lblGecmisBaslik = new Label();
            dgvGecmis = new DataGridView();
            lblSonuc = new Label();
            btnBasvuruYap = new Button();
            dtpBitis = new DateTimePicker();
            lblBitis = new Label();
            dtpBaslangic = new DateTimePicker();
            lblBaslangic = new Label();
            cmbDanisman = new ComboBox();
            lblDanisman = new Label();
            cmbFirma = new ComboBox();
            lblFirma = new Label();
            cmbOgrenci = new ComboBox();
            lblOgrenci = new Label();
            tpRaporLog = new TabPage();
            dgvLog = new DataGridView();
            lblLogBaslik = new Label();
            dgvBolumRapor = new DataGridView();
            lblBolumBaslik = new Label();
            dgvAktif = new DataGridView();
            lblAktifBaslik = new Label();
            stsMesaj = new StatusStrip();
            lblDurum = new ToolStripStatusLabel();
            tabAna.SuspendLayout();
            tpStajlar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvStajlar).BeginInit();
            tpYeniBasvuru.SuspendLayout();
            grpYeniFirma.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudKontenjan).BeginInit();
            grpYeniOgrenci.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvGecmis).BeginInit();
            tpRaporLog.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLog).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvBolumRapor).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvAktif).BeginInit();
            stsMesaj.SuspendLayout();
            SuspendLayout();
            // 
            // tabAna
            // 
            tabAna.Controls.Add(tpStajlar);
            tabAna.Controls.Add(tpYeniBasvuru);
            tabAna.Controls.Add(tpRaporLog);
            tabAna.Dock = DockStyle.Fill;
            tabAna.Location = new Point(0, 0);
            tabAna.Name = "tabAna";
            tabAna.SelectedIndex = 0;
            tabAna.Size = new Size(1050, 616);
            tabAna.TabIndex = 0;
            tabAna.SelectedIndexChanged += tabAna_SelectedIndexChanged;
            // 
            // tpStajlar
            // 
            tpStajlar.Controls.Add(dgvStajlar);
            tpStajlar.Controls.Add(btnTamamla);
            tpStajlar.Controls.Add(btnReddet);
            tpStajlar.Controls.Add(btnOnayla);
            tpStajlar.Controls.Add(btnListele);
            tpStajlar.Controls.Add(cmbDurumFiltre);
            tpStajlar.Controls.Add(lblFiltre);
            tpStajlar.Location = new Point(4, 24);
            tpStajlar.Name = "tpStajlar";
            tpStajlar.Padding = new Padding(10);
            tpStajlar.Size = new Size(1042, 588);
            tpStajlar.TabIndex = 0;
            tpStajlar.Text = "Stajlar";
            tpStajlar.UseVisualStyleBackColor = true;
            // 
            // lblFiltre
            // 
            lblFiltre.AutoSize = true;
            lblFiltre.Location = new Point(15, 19);
            lblFiltre.Name = "lblFiltre";
            lblFiltre.Size = new Size(80, 15);
            lblFiltre.TabIndex = 0;
            lblFiltre.Text = "Durum Filtresi:";
            // 
            // cmbDurumFiltre
            // 
            cmbDurumFiltre.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDurumFiltre.FormattingEnabled = true;
            cmbDurumFiltre.Items.AddRange(new object[] { "Tümü", "Başvuruldu", "Onaylandı", "Reddedildi", "Tamamlandı" });
            cmbDurumFiltre.Location = new Point(102, 15);
            cmbDurumFiltre.Name = "cmbDurumFiltre";
            cmbDurumFiltre.Size = new Size(160, 23);
            cmbDurumFiltre.TabIndex = 1;
            // 
            // btnListele
            // 
            btnListele.Location = new Point(272, 14);
            btnListele.Name = "btnListele";
            btnListele.Size = new Size(95, 26);
            btnListele.TabIndex = 2;
            btnListele.Text = "Listele";
            btnListele.UseVisualStyleBackColor = true;
            btnListele.Click += btnListele_Click;
            // 
            // btnOnayla
            // 
            btnOnayla.Location = new Point(660, 14);
            btnOnayla.Name = "btnOnayla";
            btnOnayla.Size = new Size(115, 26);
            btnOnayla.TabIndex = 3;
            btnOnayla.Text = "Onayla";
            btnOnayla.UseVisualStyleBackColor = true;
            btnOnayla.Click += btnOnayla_Click;
            // 
            // btnReddet
            // 
            btnReddet.Location = new Point(783, 14);
            btnReddet.Name = "btnReddet";
            btnReddet.Size = new Size(115, 26);
            btnReddet.TabIndex = 4;
            btnReddet.Text = "Reddet";
            btnReddet.UseVisualStyleBackColor = true;
            btnReddet.Click += btnReddet_Click;
            // 
            // btnTamamla
            // 
            btnTamamla.Location = new Point(906, 14);
            btnTamamla.Name = "btnTamamla";
            btnTamamla.Size = new Size(115, 26);
            btnTamamla.TabIndex = 5;
            btnTamamla.Text = "Tamamla";
            btnTamamla.UseVisualStyleBackColor = true;
            btnTamamla.Click += btnTamamla_Click;
            // 
            // dgvStajlar
            // 
            dgvStajlar.AllowUserToAddRows = false;
            dgvStajlar.AllowUserToDeleteRows = false;
            dgvStajlar.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvStajlar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvStajlar.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvStajlar.Location = new Point(15, 52);
            dgvStajlar.MultiSelect = false;
            dgvStajlar.Name = "dgvStajlar";
            dgvStajlar.ReadOnly = true;
            dgvStajlar.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvStajlar.Size = new Size(1006, 520);
            dgvStajlar.TabIndex = 6;
            // 
            // tpYeniBasvuru
            // 
            tpYeniBasvuru.Controls.Add(grpYeniFirma);
            tpYeniBasvuru.Controls.Add(grpYeniOgrenci);
            tpYeniBasvuru.Controls.Add(lblGecmisBaslik);
            tpYeniBasvuru.Controls.Add(dgvGecmis);
            tpYeniBasvuru.Controls.Add(lblSonuc);
            tpYeniBasvuru.Controls.Add(btnBasvuruYap);
            tpYeniBasvuru.Controls.Add(dtpBitis);
            tpYeniBasvuru.Controls.Add(lblBitis);
            tpYeniBasvuru.Controls.Add(dtpBaslangic);
            tpYeniBasvuru.Controls.Add(lblBaslangic);
            tpYeniBasvuru.Controls.Add(cmbDanisman);
            tpYeniBasvuru.Controls.Add(lblDanisman);
            tpYeniBasvuru.Controls.Add(cmbFirma);
            tpYeniBasvuru.Controls.Add(lblFirma);
            tpYeniBasvuru.Controls.Add(cmbOgrenci);
            tpYeniBasvuru.Controls.Add(lblOgrenci);
            tpYeniBasvuru.Location = new Point(4, 24);
            tpYeniBasvuru.Name = "tpYeniBasvuru";
            tpYeniBasvuru.Padding = new Padding(10);
            tpYeniBasvuru.Size = new Size(1042, 588);
            tpYeniBasvuru.TabIndex = 1;
            tpYeniBasvuru.Text = "Yeni Başvuru";
            tpYeniBasvuru.UseVisualStyleBackColor = true;
            // 
            // lblOgrenci
            // 
            lblOgrenci.AutoSize = true;
            lblOgrenci.Location = new Point(20, 22);
            lblOgrenci.Name = "lblOgrenci";
            lblOgrenci.Size = new Size(51, 15);
            lblOgrenci.TabIndex = 0;
            lblOgrenci.Text = "Öğrenci:";
            // 
            // cmbOgrenci
            // 
            cmbOgrenci.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            cmbOgrenci.AutoCompleteSource = AutoCompleteSource.ListItems;
            cmbOgrenci.DropDownStyle = ComboBoxStyle.DropDown;
            cmbOgrenci.FormattingEnabled = true;
            cmbOgrenci.Location = new Point(125, 18);
            cmbOgrenci.Name = "cmbOgrenci";
            cmbOgrenci.Size = new Size(340, 23);
            cmbOgrenci.TabIndex = 1;
            cmbOgrenci.SelectedIndexChanged += cmbOgrenci_SelectedIndexChanged;
            // 
            // lblFirma
            // 
            lblFirma.AutoSize = true;
            lblFirma.Location = new Point(20, 58);
            lblFirma.Name = "lblFirma";
            lblFirma.Size = new Size(40, 15);
            lblFirma.TabIndex = 2;
            lblFirma.Text = "Firma:";
            // 
            // cmbFirma
            // 
            cmbFirma.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            cmbFirma.AutoCompleteSource = AutoCompleteSource.ListItems;
            cmbFirma.DropDownStyle = ComboBoxStyle.DropDown;
            cmbFirma.FormattingEnabled = true;
            cmbFirma.Location = new Point(125, 54);
            cmbFirma.Name = "cmbFirma";
            cmbFirma.Size = new Size(340, 23);
            cmbFirma.TabIndex = 3;
            // 
            // lblDanisman
            // 
            lblDanisman.AutoSize = true;
            lblDanisman.Location = new Point(20, 94);
            lblDanisman.Name = "lblDanisman";
            lblDanisman.Size = new Size(60, 15);
            lblDanisman.TabIndex = 4;
            lblDanisman.Text = "Danışman:";
            // 
            // cmbDanisman
            // 
            cmbDanisman.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            cmbDanisman.AutoCompleteSource = AutoCompleteSource.ListItems;
            cmbDanisman.DropDownStyle = ComboBoxStyle.DropDown;
            cmbDanisman.FormattingEnabled = true;
            cmbDanisman.Location = new Point(125, 90);
            cmbDanisman.Name = "cmbDanisman";
            cmbDanisman.Size = new Size(340, 23);
            cmbDanisman.TabIndex = 5;
            // 
            // lblBaslangic
            // 
            lblBaslangic.AutoSize = true;
            lblBaslangic.Location = new Point(510, 22);
            lblBaslangic.Name = "lblBaslangic";
            lblBaslangic.Size = new Size(92, 15);
            lblBaslangic.TabIndex = 6;
            lblBaslangic.Text = "Başlangıç Tarihi:";
            // 
            // dtpBaslangic
            // 
            dtpBaslangic.Format = DateTimePickerFormat.Short;
            dtpBaslangic.Location = new Point(615, 18);
            dtpBaslangic.Name = "dtpBaslangic";
            dtpBaslangic.Size = new Size(160, 23);
            dtpBaslangic.TabIndex = 7;
            // 
            // lblBitis
            // 
            lblBitis.AutoSize = true;
            lblBitis.Location = new Point(510, 58);
            lblBitis.Name = "lblBitis";
            lblBitis.Size = new Size(64, 15);
            lblBitis.TabIndex = 8;
            lblBitis.Text = "Bitiş Tarihi:";
            // 
            // dtpBitis
            // 
            dtpBitis.Format = DateTimePickerFormat.Short;
            dtpBitis.Location = new Point(615, 54);
            dtpBitis.Name = "dtpBitis";
            dtpBitis.Size = new Size(160, 23);
            dtpBitis.TabIndex = 9;
            // 
            // btnBasvuruYap
            // 
            btnBasvuruYap.Location = new Point(615, 90);
            btnBasvuruYap.Name = "btnBasvuruYap";
            btnBasvuruYap.Size = new Size(160, 30);
            btnBasvuruYap.TabIndex = 10;
            btnBasvuruYap.Text = "Başvuru Yap";
            btnBasvuruYap.UseVisualStyleBackColor = true;
            btnBasvuruYap.Click += btnBasvuruYap_Click;
            // 
            // lblSonuc
            // 
            lblSonuc.AutoSize = true;
            lblSonuc.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblSonuc.ForeColor = Color.DarkGreen;
            lblSonuc.Location = new Point(795, 96);
            lblSonuc.Name = "lblSonuc";
            lblSonuc.Size = new Size(0, 17);
            lblSonuc.TabIndex = 11;
            // 
            // lblGecmisBaslik
            // 
            lblGecmisBaslik.AutoSize = true;
            lblGecmisBaslik.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblGecmisBaslik.Location = new Point(20, 138);
            lblGecmisBaslik.Name = "lblGecmisBaslik";
            lblGecmisBaslik.Size = new Size(173, 17);
            lblGecmisBaslik.TabIndex = 12;
            lblGecmisBaslik.Text = "Seçili Öğrencinin Staj Geçmişi";
            // 
            // dgvGecmis
            // 
            dgvGecmis.AllowUserToAddRows = false;
            dgvGecmis.AllowUserToDeleteRows = false;
            dgvGecmis.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvGecmis.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvGecmis.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvGecmis.Location = new Point(20, 162);
            dgvGecmis.MultiSelect = false;
            dgvGecmis.Name = "dgvGecmis";
            dgvGecmis.ReadOnly = true;
            dgvGecmis.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvGecmis.Size = new Size(620, 410);
            dgvGecmis.TabIndex = 13;
            // 
            // grpYeniOgrenci
            // 
            grpYeniOgrenci.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            grpYeniOgrenci.Controls.Add(btnOgrEkle);
            grpYeniOgrenci.Controls.Add(cmbOgrBolum);
            grpYeniOgrenci.Controls.Add(lblOgrBolum);
            grpYeniOgrenci.Controls.Add(txtOgrSoyad);
            grpYeniOgrenci.Controls.Add(lblOgrSoyad);
            grpYeniOgrenci.Controls.Add(txtOgrAd);
            grpYeniOgrenci.Controls.Add(lblOgrAd);
            grpYeniOgrenci.Controls.Add(txtOgrNo);
            grpYeniOgrenci.Controls.Add(lblOgrNo);
            grpYeniOgrenci.Location = new Point(660, 162);
            grpYeniOgrenci.Name = "grpYeniOgrenci";
            grpYeniOgrenci.Size = new Size(362, 195);
            grpYeniOgrenci.TabIndex = 14;
            grpYeniOgrenci.TabStop = false;
            grpYeniOgrenci.Text = "Yeni Öğrenci Ekle (Elle Giriş)";
            // 
            lblOgrNo.AutoSize = true;
            lblOgrNo.Location = new Point(12, 26);
            lblOgrNo.Name = "lblOgrNo";
            lblOgrNo.Size = new Size(71, 15);
            lblOgrNo.Text = "Öğrenci No:";
            txtOgrNo.Location = new Point(100, 23);
            txtOgrNo.MaxLength = 10;
            txtOgrNo.Name = "txtOgrNo";
            txtOgrNo.Size = new Size(245, 23);
            // 
            lblOgrAd.AutoSize = true;
            lblOgrAd.Location = new Point(12, 56);
            lblOgrAd.Name = "lblOgrAd";
            lblOgrAd.Size = new Size(25, 15);
            lblOgrAd.Text = "Ad:";
            txtOgrAd.Location = new Point(100, 53);
            txtOgrAd.Name = "txtOgrAd";
            txtOgrAd.Size = new Size(245, 23);
            // 
            lblOgrSoyad.AutoSize = true;
            lblOgrSoyad.Location = new Point(12, 86);
            lblOgrSoyad.Name = "lblOgrSoyad";
            lblOgrSoyad.Size = new Size(42, 15);
            lblOgrSoyad.Text = "Soyad:";
            txtOgrSoyad.Location = new Point(100, 83);
            txtOgrSoyad.Name = "txtOgrSoyad";
            txtOgrSoyad.Size = new Size(245, 23);
            // 
            lblOgrBolum.AutoSize = true;
            lblOgrBolum.Location = new Point(12, 116);
            lblOgrBolum.Name = "lblOgrBolum";
            lblOgrBolum.Size = new Size(45, 15);
            lblOgrBolum.Text = "Bölüm:";
            cmbOgrBolum.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbOgrBolum.Location = new Point(100, 113);
            cmbOgrBolum.Name = "cmbOgrBolum";
            cmbOgrBolum.Size = new Size(245, 23);
            // 
            btnOgrEkle.Location = new Point(215, 148);
            btnOgrEkle.Name = "btnOgrEkle";
            btnOgrEkle.Size = new Size(130, 30);
            btnOgrEkle.Text = "Öğrenci Ekle";
            btnOgrEkle.UseVisualStyleBackColor = true;
            btnOgrEkle.Click += btnOgrEkle_Click;
            // 
            // grpYeniFirma
            // 
            grpYeniFirma.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            grpYeniFirma.Controls.Add(btnFirmaEkle);
            grpYeniFirma.Controls.Add(nudKontenjan);
            grpYeniFirma.Controls.Add(lblFirmaKontenjan);
            grpYeniFirma.Controls.Add(txtFirmaSehir);
            grpYeniFirma.Controls.Add(lblFirmaSehir);
            grpYeniFirma.Controls.Add(txtFirmaAd);
            grpYeniFirma.Controls.Add(lblFirmaAd);
            grpYeniFirma.Location = new Point(660, 370);
            grpYeniFirma.Name = "grpYeniFirma";
            grpYeniFirma.Size = new Size(362, 175);
            grpYeniFirma.TabIndex = 15;
            grpYeniFirma.TabStop = false;
            grpYeniFirma.Text = "Yeni Firma Ekle (Elle Giriş)";
            // 
            lblFirmaAd.AutoSize = true;
            lblFirmaAd.Location = new Point(12, 26);
            lblFirmaAd.Name = "lblFirmaAd";
            lblFirmaAd.Size = new Size(63, 15);
            lblFirmaAd.Text = "Firma Adı:";
            txtFirmaAd.Location = new Point(100, 23);
            txtFirmaAd.Name = "txtFirmaAd";
            txtFirmaAd.Size = new Size(245, 23);
            // 
            lblFirmaSehir.AutoSize = true;
            lblFirmaSehir.Location = new Point(12, 56);
            lblFirmaSehir.Name = "lblFirmaSehir";
            lblFirmaSehir.Size = new Size(36, 15);
            lblFirmaSehir.Text = "Şehir:";
            txtFirmaSehir.Location = new Point(100, 53);
            txtFirmaSehir.Name = "txtFirmaSehir";
            txtFirmaSehir.Size = new Size(245, 23);
            // 
            lblFirmaKontenjan.AutoSize = true;
            lblFirmaKontenjan.Location = new Point(12, 86);
            lblFirmaKontenjan.Name = "lblFirmaKontenjan";
            lblFirmaKontenjan.Size = new Size(63, 15);
            lblFirmaKontenjan.Text = "Kontenjan:";
            nudKontenjan.Location = new Point(100, 83);
            nudKontenjan.Maximum = 50;
            nudKontenjan.Minimum = 1;
            nudKontenjan.Name = "nudKontenjan";
            nudKontenjan.Size = new Size(90, 23);
            nudKontenjan.Value = 2;
            // 
            btnFirmaEkle.Location = new Point(215, 125);
            btnFirmaEkle.Name = "btnFirmaEkle";
            btnFirmaEkle.Size = new Size(130, 30);
            btnFirmaEkle.Text = "Firma Ekle";
            btnFirmaEkle.UseVisualStyleBackColor = true;
            btnFirmaEkle.Click += btnFirmaEkle_Click;
            // 
            // tpRaporLog
            // 
            tpRaporLog.Controls.Add(dgvLog);
            tpRaporLog.Controls.Add(lblLogBaslik);
            tpRaporLog.Controls.Add(dgvBolumRapor);
            tpRaporLog.Controls.Add(lblBolumBaslik);
            tpRaporLog.Controls.Add(dgvAktif);
            tpRaporLog.Controls.Add(lblAktifBaslik);
            tpRaporLog.Location = new Point(4, 24);
            tpRaporLog.Name = "tpRaporLog";
            tpRaporLog.Padding = new Padding(10);
            tpRaporLog.Size = new Size(1042, 588);
            tpRaporLog.TabIndex = 2;
            tpRaporLog.Text = "Rapor ve Log";
            tpRaporLog.UseVisualStyleBackColor = true;
            // 
            // lblAktifBaslik
            // 
            lblAktifBaslik.AutoSize = true;
            lblAktifBaslik.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblAktifBaslik.Location = new Point(15, 10);
            lblAktifBaslik.Name = "lblAktifBaslik";
            lblAktifBaslik.Size = new Size(165, 15);
            lblAktifBaslik.TabIndex = 0;
            lblAktifBaslik.Text = "Aktif Stajlar (vw_AktifStajlar)";
            // 
            // dgvAktif
            // 
            dgvAktif.AllowUserToAddRows = false;
            dgvAktif.AllowUserToDeleteRows = false;
            dgvAktif.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dgvAktif.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvAktif.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAktif.Location = new Point(15, 28);
            dgvAktif.MultiSelect = false;
            dgvAktif.Name = "dgvAktif";
            dgvAktif.ReadOnly = true;
            dgvAktif.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAktif.Size = new Size(1006, 165);
            dgvAktif.TabIndex = 1;
            // 
            // lblBolumBaslik
            // 
            lblBolumBaslik.AutoSize = true;
            lblBolumBaslik.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblBolumBaslik.Location = new Point(15, 202);
            lblBolumBaslik.Name = "lblBolumBaslik";
            lblBolumBaslik.Size = new Size(187, 15);
            lblBolumBaslik.TabIndex = 2;
            lblBolumBaslik.Text = "Bölümlere Göre Stajlar (Sorgu 3.2)";
            // 
            // dgvBolumRapor
            // 
            dgvBolumRapor.AllowUserToAddRows = false;
            dgvBolumRapor.AllowUserToDeleteRows = false;
            dgvBolumRapor.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dgvBolumRapor.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBolumRapor.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvBolumRapor.Location = new Point(15, 220);
            dgvBolumRapor.MultiSelect = false;
            dgvBolumRapor.Name = "dgvBolumRapor";
            dgvBolumRapor.ReadOnly = true;
            dgvBolumRapor.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBolumRapor.Size = new Size(1006, 150);
            dgvBolumRapor.TabIndex = 3;
            // 
            // lblLogBaslik
            // 
            lblLogBaslik.AutoSize = true;
            lblLogBaslik.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblLogBaslik.Location = new Point(15, 378);
            lblLogBaslik.Name = "lblLogBaslik";
            lblLogBaslik.Size = new Size(192, 15);
            lblLogBaslik.TabIndex = 4;
            lblLogBaslik.Text = "Staj Durum Logları (Son 50 Kayıt)";
            // 
            // dgvLog
            // 
            dgvLog.AllowUserToAddRows = false;
            dgvLog.AllowUserToDeleteRows = false;
            dgvLog.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvLog.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvLog.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvLog.Location = new Point(15, 396);
            dgvLog.MultiSelect = false;
            dgvLog.Name = "dgvLog";
            dgvLog.ReadOnly = true;
            dgvLog.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvLog.Size = new Size(1006, 178);
            dgvLog.TabIndex = 5;
            // 
            // stsMesaj
            // 
            stsMesaj.Items.AddRange(new ToolStripItem[] { lblDurum });
            stsMesaj.Location = new Point(0, 616);
            stsMesaj.Name = "stsMesaj";
            stsMesaj.Size = new Size(1050, 22);
            stsMesaj.TabIndex = 1;
            // 
            // lblDurum
            // 
            lblDurum.Name = "lblDurum";
            lblDurum.Size = new Size(34, 17);
            lblDurum.Text = "Hazır";
            // 
            // FrmAna
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1050, 638);
            Controls.Add(tabAna);
            Controls.Add(stsMesaj);
            MinimumSize = new Size(920, 580);
            Name = "FrmAna";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Staj Takip Sistemi";
            Load += FrmAna_Load;
            tabAna.ResumeLayout(false);
            tpStajlar.ResumeLayout(false);
            tpStajlar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvStajlar).EndInit();
            tpYeniBasvuru.ResumeLayout(false);
            tpYeniBasvuru.PerformLayout();
            grpYeniFirma.ResumeLayout(false);
            grpYeniFirma.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudKontenjan).EndInit();
            grpYeniOgrenci.ResumeLayout(false);
            grpYeniOgrenci.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvGecmis).EndInit();
            tpRaporLog.ResumeLayout(false);
            tpRaporLog.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLog).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvBolumRapor).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvAktif).EndInit();
            stsMesaj.ResumeLayout(false);
            stsMesaj.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        private TabControl tabAna;
        private TabPage tpStajlar;
        private Label lblFiltre;
        private ComboBox cmbDurumFiltre;
        private Button btnListele;
        private Button btnOnayla;
        private Button btnReddet;
        private Button btnTamamla;
        private DataGridView dgvStajlar;
        private TabPage tpYeniBasvuru;
        private Label lblOgrenci;
        private ComboBox cmbOgrenci;
        private Label lblFirma;
        private ComboBox cmbFirma;
        private Label lblDanisman;
        private ComboBox cmbDanisman;
        private Label lblBaslangic;
        private DateTimePicker dtpBaslangic;
        private Label lblBitis;
        private DateTimePicker dtpBitis;
        private Button btnBasvuruYap;
        private Label lblSonuc;
        private Label lblGecmisBaslik;
        private DataGridView dgvGecmis;
        private GroupBox grpYeniOgrenci;
        private Label lblOgrNo;
        private TextBox txtOgrNo;
        private Label lblOgrAd;
        private TextBox txtOgrAd;
        private Label lblOgrSoyad;
        private TextBox txtOgrSoyad;
        private Label lblOgrBolum;
        private ComboBox cmbOgrBolum;
        private Button btnOgrEkle;
        private GroupBox grpYeniFirma;
        private Label lblFirmaAd;
        private TextBox txtFirmaAd;
        private Label lblFirmaSehir;
        private TextBox txtFirmaSehir;
        private Label lblFirmaKontenjan;
        private NumericUpDown nudKontenjan;
        private Button btnFirmaEkle;
        private TabPage tpRaporLog;
        private Label lblAktifBaslik;
        private DataGridView dgvAktif;
        private Label lblBolumBaslik;
        private DataGridView dgvBolumRapor;
        private Label lblLogBaslik;
        private DataGridView dgvLog;
        private StatusStrip stsMesaj;
        private ToolStripStatusLabel lblDurum;
    }
}
