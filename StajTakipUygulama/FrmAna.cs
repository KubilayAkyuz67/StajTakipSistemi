using Microsoft.Data.SqlClient;
using StajTakipUygulama.Data;

namespace StajTakipUygulama
{
    public partial class FrmAna : Form
    {
        public FrmAna()
        {
            InitializeComponent();
        }

        private void FrmAna_Load(object sender, EventArgs e)
        {
            try
            {
                if (Db.BaglantiTestEt())
                {
                    lblDurum.Text = "Veritabanına bağlandı.";
                }
            }
            catch (SqlException ex)
            {
                lblDurum.Text = "Veritabanı bağlantısı kurulamadı.";
                MessageBox.Show("SQL bağlantı hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                lblDurum.Text = "Beklenmeyen hata.";
                MessageBox.Show("Hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
