namespace otoyıkama1
{
    partial class FormAnaMenu
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.btnMusteriler = new System.Windows.Forms.Button();
            this.btnIslemler = new System.Windows.Forms.Button();
            this.btnKasa = new System.Windows.Forms.Button();
            this.btnCikis = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnMusteriler
            // 
            this.btnMusteriler.Location = new System.Drawing.Point(12, 152);
            this.btnMusteriler.Name = "btnMusteriler";
            this.btnMusteriler.Size = new System.Drawing.Size(226, 121);
            this.btnMusteriler.TabIndex = 0;
            this.btnMusteriler.Text = "Müşteri ve Araç Kayıt";
            this.btnMusteriler.UseVisualStyleBackColor = true;
            // 
            // btnIslemler
            // 
            this.btnIslemler.Location = new System.Drawing.Point(282, 152);
            this.btnIslemler.Name = "btnIslemler";
            this.btnIslemler.Size = new System.Drawing.Size(226, 121);
            this.btnIslemler.TabIndex = 1;
            this.btnIslemler.Text = "Yıkama İşlemleri";
            this.btnIslemler.UseVisualStyleBackColor = true;
            // 
            // btnKasa
            // 
            this.btnKasa.Location = new System.Drawing.Point(562, 152);
            this.btnKasa.Name = "btnKasa";
            this.btnKasa.Size = new System.Drawing.Size(226, 121);
            this.btnKasa.TabIndex = 2;
            this.btnKasa.Text = "Kasa ve Raporlar";
            this.btnKasa.UseVisualStyleBackColor = true;
            // 
            // btnCikis
            // 
            this.btnCikis.Location = new System.Drawing.Point(324, 394);
            this.btnCikis.Name = "btnCikis";
            this.btnCikis.Size = new System.Drawing.Size(75, 35);
            this.btnCikis.TabIndex = 3;
            this.btnCikis.Text = "Çıkış Yap";
            this.btnCikis.UseVisualStyleBackColor = true;
            // 
            // FormAnaMenu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnCikis);
            this.Controls.Add(this.btnKasa);
            this.Controls.Add(this.btnIslemler);
            this.Controls.Add(this.btnMusteriler);
            this.Name = "FormAnaMenu";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FormAnaMenu";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnMusteriler;
        private System.Windows.Forms.Button btnIslemler;
        private System.Windows.Forms.Button btnKasa;
        private System.Windows.Forms.Button btnCikis;
    }
}