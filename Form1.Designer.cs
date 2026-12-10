namespace REMEDIAL2_DESKTOP_XII_NIS_Rais_Prayata_
{
    partial class Form1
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
            this.txtKodeOrder = new System.Windows.Forms.TextBox();
            this.txtCari = new System.Windows.Forms.TextBox();
            this.txtTotalBiaya = new System.Windows.Forms.TextBox();
            this.txtBerat = new System.Windows.Forms.TextBox();
            this.txtJenisLayanan = new System.Windows.Forms.TextBox();
            this.txtNamaPelanggan = new System.Windows.Forms.TextBox();
            this.btnSimpan = new System.Windows.Forms.Button();
            this.btnHapus = new System.Windows.Forms.Button();
            this.btnBersihkan = new System.Windows.Forms.Button();
            this.btnCari = new System.Windows.Forms.Button();
            this.dgvLaundry = new System.Windows.Forms.DataGridView();
            this.lblTotalOrder = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.lblTotalPendapatan = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLaundry)).BeginInit();
            this.SuspendLayout();
            // 
            // txtKodeOrder
            // 
            this.txtKodeOrder.Location = new System.Drawing.Point(59, 39);
            this.txtKodeOrder.Name = "txtKodeOrder";
            this.txtKodeOrder.Size = new System.Drawing.Size(100, 20);
            this.txtKodeOrder.TabIndex = 0;
            this.txtKodeOrder.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // txtCari
            // 
            this.txtCari.Location = new System.Drawing.Point(12, 358);
            this.txtCari.Name = "txtCari";
            this.txtCari.Size = new System.Drawing.Size(100, 20);
            this.txtCari.TabIndex = 1;
            this.txtCari.TextChanged += new System.EventHandler(this.textBox2_TextChanged);
            // 
            // txtTotalBiaya
            // 
            this.txtTotalBiaya.Location = new System.Drawing.Point(59, 143);
            this.txtTotalBiaya.Name = "txtTotalBiaya";
            this.txtTotalBiaya.Size = new System.Drawing.Size(100, 20);
            this.txtTotalBiaya.TabIndex = 2;
            // 
            // txtBerat
            // 
            this.txtBerat.Location = new System.Drawing.Point(59, 117);
            this.txtBerat.Name = "txtBerat";
            this.txtBerat.Size = new System.Drawing.Size(100, 20);
            this.txtBerat.TabIndex = 3;
            this.txtBerat.TextChanged += new System.EventHandler(this.textBox4_TextChanged);
            // 
            // txtJenisLayanan
            // 
            this.txtJenisLayanan.Location = new System.Drawing.Point(59, 91);
            this.txtJenisLayanan.Name = "txtJenisLayanan";
            this.txtJenisLayanan.Size = new System.Drawing.Size(100, 20);
            this.txtJenisLayanan.TabIndex = 4;
            // 
            // txtNamaPelanggan
            // 
            this.txtNamaPelanggan.Location = new System.Drawing.Point(59, 65);
            this.txtNamaPelanggan.Name = "txtNamaPelanggan";
            this.txtNamaPelanggan.Size = new System.Drawing.Size(100, 20);
            this.txtNamaPelanggan.TabIndex = 5;
            this.txtNamaPelanggan.TextChanged += new System.EventHandler(this.textBox6_TextChanged);
            // 
            // btnSimpan
            // 
            this.btnSimpan.Location = new System.Drawing.Point(12, 214);
            this.btnSimpan.Name = "btnSimpan";
            this.btnSimpan.Size = new System.Drawing.Size(75, 23);
            this.btnSimpan.TabIndex = 6;
            this.btnSimpan.Text = "button1";
            this.btnSimpan.UseVisualStyleBackColor = true;
            this.btnSimpan.Click += new System.EventHandler(this.btnSimpan_Click);
            // 
            // btnHapus
            // 
            this.btnHapus.Location = new System.Drawing.Point(93, 214);
            this.btnHapus.Name = "btnHapus";
            this.btnHapus.Size = new System.Drawing.Size(75, 23);
            this.btnHapus.TabIndex = 7;
            this.btnHapus.Text = "button2";
            this.btnHapus.UseVisualStyleBackColor = true;
            this.btnHapus.Click += new System.EventHandler(this.button2_Click);
            // 
            // btnBersihkan
            // 
            this.btnBersihkan.Location = new System.Drawing.Point(12, 243);
            this.btnBersihkan.Name = "btnBersihkan";
            this.btnBersihkan.Size = new System.Drawing.Size(75, 23);
            this.btnBersihkan.TabIndex = 8;
            this.btnBersihkan.Text = "button3";
            this.btnBersihkan.UseVisualStyleBackColor = true;
            this.btnBersihkan.Click += new System.EventHandler(this.btnBersihkan_Click);
            // 
            // btnCari
            // 
            this.btnCari.Location = new System.Drawing.Point(118, 358);
            this.btnCari.Name = "btnCari";
            this.btnCari.Size = new System.Drawing.Size(75, 23);
            this.btnCari.TabIndex = 9;
            this.btnCari.Text = "button4";
            this.btnCari.UseVisualStyleBackColor = true;
            this.btnCari.Click += new System.EventHandler(this.button4_click);
            // 
            // dgvLaundry
            // 
            this.dgvLaundry.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvLaundry.Location = new System.Drawing.Point(199, 13);
            this.dgvLaundry.Name = "dgvLaundry";
            this.dgvLaundry.Size = new System.Drawing.Size(578, 403);
            this.dgvLaundry.TabIndex = 10;
            this.dgvLaundry.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvLaundry_CellContentClick);
            // 
            // lblTotalOrder
            // 
            this.lblTotalOrder.AutoSize = true;
            this.lblTotalOrder.Location = new System.Drawing.Point(133, 273);
            this.lblTotalOrder.Name = "lblTotalOrder";
            this.lblTotalOrder.Size = new System.Drawing.Size(35, 13);
            this.lblTotalOrder.TabIndex = 11;
            this.lblTotalOrder.Text = "label1";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(13, 273);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(35, 13);
            this.label2.TabIndex = 12;
            this.label2.Text = "label2";
            // 
            // lblTotalPendapatan
            // 
            this.lblTotalPendapatan.AutoSize = true;
            this.lblTotalPendapatan.Location = new System.Drawing.Point(133, 297);
            this.lblTotalPendapatan.Name = "lblTotalPendapatan";
            this.lblTotalPendapatan.Size = new System.Drawing.Size(35, 13);
            this.lblTotalPendapatan.TabIndex = 13;
            this.lblTotalPendapatan.Text = "label3";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(13, 297);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(35, 13);
            this.label4.TabIndex = 14;
            this.label4.Text = "label4";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.lblTotalPendapatan);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.lblTotalOrder);
            this.Controls.Add(this.dgvLaundry);
            this.Controls.Add(this.btnCari);
            this.Controls.Add(this.btnBersihkan);
            this.Controls.Add(this.btnHapus);
            this.Controls.Add(this.btnSimpan);
            this.Controls.Add(this.txtNamaPelanggan);
            this.Controls.Add(this.txtJenisLayanan);
            this.Controls.Add(this.txtBerat);
            this.Controls.Add(this.txtTotalBiaya);
            this.Controls.Add(this.txtCari);
            this.Controls.Add(this.txtKodeOrder);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvLaundry)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtKodeOrder;
        private System.Windows.Forms.TextBox txtCari;
        private System.Windows.Forms.TextBox txtTotalBiaya;
        private System.Windows.Forms.TextBox txtBerat;
        private System.Windows.Forms.TextBox txtJenisLayanan;
        private System.Windows.Forms.TextBox txtNamaPelanggan;
        private System.Windows.Forms.Button btnSimpan;
        private System.Windows.Forms.Button btnHapus;
        private System.Windows.Forms.Button btnBersihkan;
        private System.Windows.Forms.Button btnCari;
        private System.Windows.Forms.DataGridView dgvLaundry;
        private System.Windows.Forms.Label lblTotalOrder;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblTotalPendapatan;
        private System.Windows.Forms.Label label4;
    }
}

