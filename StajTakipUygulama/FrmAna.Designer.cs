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
            stsMesaj = new StatusStrip();
            lblDurum = new ToolStripStatusLabel();
            stsMesaj.SuspendLayout();
            SuspendLayout();
            // 
            // stsMesaj
            // 
            stsMesaj.Items.AddRange(new ToolStripItem[] { lblDurum });
            stsMesaj.Location = new Point(0, 520);
            stsMesaj.Name = "stsMesaj";
            stsMesaj.Size = new Size(900, 22);
            stsMesaj.TabIndex = 0;
            // 
            // lblDurum
            // 
            lblDurum.Name = "lblDurum";
            lblDurum.Size = new Size(45, 17);
            lblDurum.Text = "Hazır";
            // 
            // FrmAna
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(900, 542);
            Controls.Add(stsMesaj);
            Name = "FrmAna";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Staj Takip Sistemi";
            Load += FrmAna_Load;
            stsMesaj.ResumeLayout(false);
            stsMesaj.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        private StatusStrip stsMesaj;
        private ToolStripStatusLabel lblDurum;
    }
}
