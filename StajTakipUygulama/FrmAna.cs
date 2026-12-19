using System.Data;
using Microsoft.Data.SqlClient;
using StajTakipUygulama.Data;

namespace StajTakipUygulama
{
    public partial class FrmAna : Form
    {
        private bool yukleniyor = false;

        public FrmAna()
        {
            InitializeComponent();
        }

        private void FrmAna_Load(object sender, EventArgs e)
        {
            cmbDurumFiltre.SelectedIndex = 0; // Tumu
            dtpBaslangic.Value = DateTime.Today;
            dtpBitis.Value = DateTime.Today.AddDays(30);

            VerileriYukle();
        }

        private void VerileriYukle()
        {
            try
            {
                yukleniyor = true;

                StajListesiniYenile();
                BasvuruListeleriniDoldur();
                RaporVeLogYenile();

                lblDurum.Text = "Veriler yüklendi.";
            }
            catch (SqlException ex)
            {
                SqlHatasiGoster(ex);
            }
            catch (Exception ex)
            {
                lblDurum.Text = "Beklenmeyen hata oluştu.";
                MessageBox.Show("Beklenmeyen hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                yukleniyor = false;
            }
        }

        private void StajListesiniYenile()
        {
            string seciliDurum = "Tümü";
            if (cmbDurumFiltre.SelectedItem != null)
            {
                string? metin = cmbDurumFiltre.SelectedItem.ToString();
                if (metin != null)
                {
                    seciliDurum = metin;
                }
            }
            dgvStajlar.DataSource = Db.StajListele(seciliDurum);
        }

        private void BasvuruListeleriniDoldur()
        {
            int seciliOgrenciId = -1;
            if (cmbOgrenci.SelectedValue != null && cmbOgrenci.SelectedValue is int)
            {
                seciliOgrenciId = (int)cmbOgrenci.SelectedValue;
            }

            cmbOgrenci.DisplayMember = "GorunenAd";
            cmbOgrenci.ValueMember = "OgrenciID";
            cmbOgrenci.DataSource = Db.OgrencileriGetir();

            if (seciliOgrenciId != -1)
            {
                cmbOgrenci.SelectedValue = seciliOgrenciId;
            }

            cmbFirma.DisplayMember = "GorunenAd";
            cmbFirma.ValueMember = "FirmaID";
            cmbFirma.DataSource = Db.AktifFirmalariGetir();

            cmbDanisman.DisplayMember = "GorunenAd";
            cmbDanisman.ValueMember = "DanismanID";
            cmbDanisman.DataSource = Db.DanismanlariGetir();

            cmbOgrBolum.DisplayMember = "BolumAdi";
            cmbOgrBolum.ValueMember = "BolumID";
            cmbOgrBolum.DataSource = Db.BolumleriGetir();

            OgrenciGecmisiniYenile();
        }

        private void OgrenciGecmisiniYenile()
        {
            if (cmbOgrenci.SelectedValue != null && cmbOgrenci.SelectedValue is int)
            {
                int ogrenciId = (int)cmbOgrenci.SelectedValue;
                dgvGecmis.DataSource = Db.OgrenciGecmisiGetir(ogrenciId);
            }
        }

        private void RaporVeLogYenile()
        {
            dgvAktif.DataSource = Db.AktifStajlarViewGetir();
            dgvBolumRapor.DataSource = Db.BolumRaporuGetir();
            dgvLog.DataSource = Db.StajLogGetir();
        }

        private void btnListele_Click(object sender, EventArgs e)
        {
            try
            {
                StajListesiniYenile();
                lblDurum.Text = "Staj listesi güncellendi.";
            }
            catch (SqlException ex)
            {
                SqlHatasiGoster(ex);
            }
            catch (Exception ex)
            {
                lblDurum.Text = "Listeleme başarısız.";
                MessageBox.Show("Beklenmeyen hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnOnayla_Click(object sender, EventArgs e)
        {
            SeciliStajDurumDegistir("Onaylandı");
        }

        private void btnReddet_Click(object sender, EventArgs e)
        {
            SeciliStajDurumDegistir("Reddedildi");
        }

        private void btnTamamla_Click(object sender, EventArgs e)
        {
            SeciliStajDurumDegistir("Tamamlandı");
        }

        private void SeciliStajDurumDegistir(string yeniDurum)
        {
            if (dgvStajlar.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen listeden bir staj kaydı seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int stajId = Convert.ToInt32(dgvStajlar.SelectedRows[0].Cells["StajID"].Value);
                Db.StajDurumGuncelle(stajId, yeniDurum);

                StajListesiniYenile();
                BasvuruListeleriniDoldur();
                RaporVeLogYenile();

                lblDurum.Text = "Staj #" + stajId + " durumu '" + yeniDurum + "' olarak güncellendi.";
            }
            catch (SqlException ex)
            {
                SqlHatasiGoster(ex);
            }
            catch (Exception ex)
            {
                lblDurum.Text = "Durum güncelleme başarısız.";
                MessageBox.Show("Beklenmeyen hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cmbOgrenci_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (yukleniyor) return;

            try
            {
                OgrenciGecmisiniYenile();
            }
            catch (SqlException ex)
            {
                SqlHatasiGoster(ex);
            }
            catch (Exception ex)
            {
                lblDurum.Text = "Geçmiş yüklenemedi.";
                MessageBox.Show("Beklenmeyen hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnBasvuruYap_Click(object sender, EventArgs e)
        {
            if (cmbOgrenci.SelectedValue == null || cmbFirma.SelectedValue == null || cmbDanisman.SelectedValue == null)
            {
                MessageBox.Show("Lütfen öğrenci, firma ve danışman seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int ogrenciId = Convert.ToInt32(cmbOgrenci.SelectedValue);
                int firmaId = Convert.ToInt32(cmbFirma.SelectedValue);
                int danismanId = Convert.ToInt32(cmbDanisman.SelectedValue);

                int yeniStajId = Db.StajBasvurusuOlustur(
                    ogrenciId,
                    firmaId,
                    danismanId,
                    dtpBaslangic.Value,
                    dtpBitis.Value);

                lblSonuc.Text = "Oluşan Staj No: " + yeniStajId;
                lblDurum.Text = "Yeni staj başvurusu oluşturuldu (StajID: " + yeniStajId + ").";

                yukleniyor = true;
                BasvuruListeleriniDoldur();
                StajListesiniYenile();
                RaporVeLogYenile();
                yukleniyor = false;
            }
            catch (SqlException ex)
            {
                SqlHatasiGoster(ex);
            }
            catch (Exception ex)
            {
                lblDurum.Text = "Başvuru oluşturulamadı.";
                MessageBox.Show("Beklenmeyen hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                yukleniyor = false;
            }
        }

        private void tabAna_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tabAna.SelectedTab == tpRaporLog)
            {
                try
                {
                    RaporVeLogYenile();
                }
                catch (SqlException ex)
                {
                    SqlHatasiGoster(ex);
                }
                catch (Exception ex)
                {
                    lblDurum.Text = "Raporlar yüklenemedi.";
                    MessageBox.Show("Beklenmeyen hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void SqlHatasiGoster(SqlException ex)
        {
            lblDurum.Text = "Veritabanı işlemi başarısız.";

            if (ex.Number >= 50000)
            {
                MessageBox.Show(ex.Message, "İş Kuralı Uyarısı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                MessageBox.Show("Veritabanı bağlantı/işlem hatası:\n" + ex.Message, "Veritabanı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnOgrEkle_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtOgrNo.Text) ||
                string.IsNullOrWhiteSpace(txtOgrAd.Text) ||
                string.IsNullOrWhiteSpace(txtOgrSoyad.Text) ||
                cmbOgrBolum.SelectedValue == null)
            {
                MessageBox.Show("Lütfen öğrenci numarası, ad, soyad ve bölüm bilgilerini girin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                Db.OgrenciEkle(txtOgrNo.Text.Trim(), txtOgrAd.Text.Trim(), txtOgrSoyad.Text.Trim(), Convert.ToInt32(cmbOgrBolum.SelectedValue));
                txtOgrNo.Clear();
                txtOgrAd.Clear();
                txtOgrSoyad.Clear();
                yukleniyor = true;
                BasvuruListeleriniDoldur();
                yukleniyor = false;
                lblDurum.Text = "Yeni öğrenci eklendi.";
            }
            catch (SqlException ex)
            {
                SqlHatasiGoster(ex);
            }
            catch (Exception ex)
            {
                lblDurum.Text = "Öğrenci eklenemedi.";
                MessageBox.Show("Hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                yukleniyor = false;
            }
        }

        private void btnFirmaEkle_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFirmaAd.Text) || string.IsNullOrWhiteSpace(txtFirmaSehir.Text))
            {
                MessageBox.Show("Lütfen firma adı ve şehir girin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                Db.FirmaEkle(txtFirmaAd.Text.Trim(), txtFirmaSehir.Text.Trim(), (int)nudKontenjan.Value);
                txtFirmaAd.Clear();
                txtFirmaSehir.Clear();
                yukleniyor = true;
                BasvuruListeleriniDoldur();
                yukleniyor = false;
                lblDurum.Text = "Yeni firma eklendi.";
            }
            catch (SqlException ex)
            {
                SqlHatasiGoster(ex);
            }
            catch (Exception ex)
            {
                lblDurum.Text = "Firma eklenemedi.";
                MessageBox.Show("Hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                yukleniyor = false;
            }
        }
    }
}
