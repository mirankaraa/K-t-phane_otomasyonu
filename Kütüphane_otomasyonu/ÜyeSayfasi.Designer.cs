using System;

namespace Kütüphane_otomasyonu
{
    partial class ÜyeSayfasi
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
            this.grp_üyebilgi = new System.Windows.Forms.GroupBox();
            this.btn_üyekaydet = new System.Windows.Forms.Button();
            this.text_eposta = new System.Windows.Forms.TextBox();
            this.text_telefon = new System.Windows.Forms.TextBox();
            this.text_üyead = new System.Windows.Forms.TextBox();
            this.text_üyeid = new System.Windows.Forms.TextBox();
            this.lb_eposta = new System.Windows.Forms.Label();
            this.lb_telefon = new System.Windows.Forms.Label();
            this.lb_üyeid = new System.Windows.Forms.Label();
            this.lb_üyead = new System.Windows.Forms.Label();
            this.dateTimePicker1 = new System.Windows.Forms.DateTimePicker();
            this.radioButton1 = new System.Windows.Forms.RadioButton();
            this.radioButton2 = new System.Windows.Forms.RadioButton();
            this.grp_üyebilgi.SuspendLayout();
            this.SuspendLayout();
            // 
            // grp_üyebilgi
            // 
            this.grp_üyebilgi.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.grp_üyebilgi.Controls.Add(this.radioButton2);
            this.grp_üyebilgi.Controls.Add(this.radioButton1);
            this.grp_üyebilgi.Controls.Add(this.btn_üyekaydet);
            this.grp_üyebilgi.Controls.Add(this.text_eposta);
            this.grp_üyebilgi.Controls.Add(this.text_telefon);
            this.grp_üyebilgi.Controls.Add(this.text_üyead);
            this.grp_üyebilgi.Controls.Add(this.text_üyeid);
            this.grp_üyebilgi.Controls.Add(this.lb_eposta);
            this.grp_üyebilgi.Controls.Add(this.lb_telefon);
            this.grp_üyebilgi.Controls.Add(this.lb_üyeid);
            this.grp_üyebilgi.Controls.Add(this.lb_üyead);
            this.grp_üyebilgi.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.grp_üyebilgi.ForeColor = System.Drawing.Color.Blue;
            this.grp_üyebilgi.Location = new System.Drawing.Point(12, 37);
            this.grp_üyebilgi.Name = "grp_üyebilgi";
            this.grp_üyebilgi.Size = new System.Drawing.Size(830, 338);
            this.grp_üyebilgi.TabIndex = 0;
            this.grp_üyebilgi.TabStop = false;
            this.grp_üyebilgi.Text = "ÜYE BİLGİLERİ :";
            // 
            // btn_üyekaydet
            // 
            this.btn_üyekaydet.BackColor = System.Drawing.Color.Blue;
            this.btn_üyekaydet.ForeColor = System.Drawing.Color.Lavender;
            this.btn_üyekaydet.Location = new System.Drawing.Point(49, 285);
            this.btn_üyekaydet.Name = "btn_üyekaydet";
            this.btn_üyekaydet.Size = new System.Drawing.Size(681, 53);
            this.btn_üyekaydet.TabIndex = 8;
            this.btn_üyekaydet.Text = "BİLGİLERİ KAYDET";
            this.btn_üyekaydet.UseVisualStyleBackColor = false;
            this.btn_üyekaydet.Click += new System.EventHandler(this.btn_üyekaydet_Click);
            // 
            // text_eposta
            // 
            this.text_eposta.Location = new System.Drawing.Point(503, 158);
            this.text_eposta.Name = "text_eposta";
            this.text_eposta.Size = new System.Drawing.Size(284, 35);
            this.text_eposta.TabIndex = 7;
            // 
            // text_telefon
            // 
            this.text_telefon.Location = new System.Drawing.Point(22, 158);
            this.text_telefon.Name = "text_telefon";
            this.text_telefon.Size = new System.Drawing.Size(280, 35);
            this.text_telefon.TabIndex = 6;
            // 
            // text_üyead
            // 
            this.text_üyead.Location = new System.Drawing.Point(503, 71);
            this.text_üyead.Name = "text_üyead";
            this.text_üyead.Size = new System.Drawing.Size(284, 35);
            this.text_üyead.TabIndex = 5;
            // 
            // text_üyeid
            // 
            this.text_üyeid.Location = new System.Drawing.Point(22, 73);
            this.text_üyeid.Name = "text_üyeid";
            this.text_üyeid.Size = new System.Drawing.Size(280, 35);
            this.text_üyeid.TabIndex = 4;
            // 
            // lb_eposta
            // 
            this.lb_eposta.AutoSize = true;
            this.lb_eposta.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lb_eposta.ForeColor = System.Drawing.SystemColors.Desktop;
            this.lb_eposta.Location = new System.Drawing.Point(498, 130);
            this.lb_eposta.Name = "lb_eposta";
            this.lb_eposta.Size = new System.Drawing.Size(89, 25);
            this.lb_eposta.TabIndex = 3;
            this.lb_eposta.Text = "e-posta :";
            // 
            // lb_telefon
            // 
            this.lb_telefon.AutoSize = true;
            this.lb_telefon.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lb_telefon.ForeColor = System.Drawing.SystemColors.Desktop;
            this.lb_telefon.Location = new System.Drawing.Point(20, 121);
            this.lb_telefon.Name = "lb_telefon";
            this.lb_telefon.Size = new System.Drawing.Size(94, 25);
            this.lb_telefon.TabIndex = 2;
            this.lb_telefon.Text = " Telefon :";
            // 
            // lb_üyeid
            // 
            this.lb_üyeid.AutoSize = true;
            this.lb_üyeid.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lb_üyeid.ForeColor = System.Drawing.SystemColors.Desktop;
            this.lb_üyeid.Location = new System.Drawing.Point(35, 45);
            this.lb_üyeid.Name = "lb_üyeid";
            this.lb_üyeid.Size = new System.Drawing.Size(79, 25);
            this.lb_üyeid.TabIndex = 1;
            this.lb_üyeid.Text = "Üye İd :";
            // 
            // lb_üyead
            // 
            this.lb_üyead.AutoSize = true;
            this.lb_üyead.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lb_üyead.ForeColor = System.Drawing.SystemColors.Desktop;
            this.lb_üyead.Location = new System.Drawing.Point(498, 43);
            this.lb_üyead.Name = "lb_üyead";
            this.lb_üyead.Size = new System.Drawing.Size(170, 25);
            this.lb_üyead.TabIndex = 0;
            this.lb_üyead.Text = "Üye Adı - Soyadı :";
            // 
            // dateTimePicker1
            // 
            this.dateTimePicker1.Location = new System.Drawing.Point(702, 12);
            this.dateTimePicker1.Name = "dateTimePicker1";
            this.dateTimePicker1.Size = new System.Drawing.Size(245, 26);
            this.dateTimePicker1.TabIndex = 1;
            // 
            // radioButton1
            // 
            this.radioButton1.AutoSize = true;
            this.radioButton1.Location = new System.Drawing.Point(315, 226);
            this.radioButton1.Name = "radioButton1";
            this.radioButton1.Size = new System.Drawing.Size(105, 33);
            this.radioButton1.TabIndex = 9;
            this.radioButton1.Text = "Kadın";
            this.radioButton1.UseVisualStyleBackColor = true;
            // 
            // radioButton2
            // 
            this.radioButton2.AutoSize = true;
            this.radioButton2.Location = new System.Drawing.Point(448, 226);
            this.radioButton2.Name = "radioButton2";
            this.radioButton2.Size = new System.Drawing.Size(105, 33);
            this.radioButton2.TabIndex = 10;
            this.radioButton2.Text = "Erkek";
            this.radioButton2.UseVisualStyleBackColor = true;
            // 
            // ÜyeSayfasi
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(946, 453);
            this.Controls.Add(this.dateTimePicker1);
            this.Controls.Add(this.grp_üyebilgi);
            this.Name = "ÜyeSayfasi";
            this.Text = "Üye Sayfasina Hoşgeldiniz :)";
            this.grp_üyebilgi.ResumeLayout(false);
            this.grp_üyebilgi.PerformLayout();
            this.ResumeLayout(false);

        }

        private void btn_kitapbul_Click(object sender, EventArgs e)
        {
            
        }

        #endregion

        private System.Windows.Forms.GroupBox grp_üyebilgi;
        private System.Windows.Forms.Label lb_eposta;
        private System.Windows.Forms.Label lb_telefon;
        private System.Windows.Forms.Label lb_üyeid;
        private System.Windows.Forms.Label lb_üyead;
        private System.Windows.Forms.Button btn_üyekaydet;
        private System.Windows.Forms.TextBox text_eposta;
        private System.Windows.Forms.TextBox text_telefon;
        private System.Windows.Forms.TextBox text_üyead;
        private System.Windows.Forms.TextBox text_üyeid;
        private System.Windows.Forms.RadioButton radioButton2;
        private System.Windows.Forms.RadioButton radioButton1;
        private System.Windows.Forms.DateTimePicker dateTimePicker1;
    }
}