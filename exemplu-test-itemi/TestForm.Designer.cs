namespace ExempluTestItemi
{
    partial class TestForm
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
            this.btnStart = new System.Windows.Forms.Button();
            this.lblPunctaj = new System.Windows.Forms.Label();
            this.lblTip = new System.Windows.Forms.Label();
            this.lblEnunt = new System.Windows.Forms.Label();
            this.pnlTip1 = new System.Windows.Forms.Panel();
            this.pnlTip2 = new System.Windows.Forms.Panel();
            this.pnlTip3 = new System.Windows.Forms.Panel();
            this.pnlTip4 = new System.Windows.Forms.Panel();
            this.lblRaspuns = new System.Windows.Forms.Label();
            this.txtRaspuns = new System.Windows.Forms.TextBox();
            this.rbV1 = new System.Windows.Forms.RadioButton();
            this.rbV2 = new System.Windows.Forms.RadioButton();
            this.rbV3 = new System.Windows.Forms.RadioButton();
            this.rbV4 = new System.Windows.Forms.RadioButton();
            this.chkV1 = new System.Windows.Forms.CheckBox();
            this.chkV2 = new System.Windows.Forms.CheckBox();
            this.chkV3 = new System.Windows.Forms.CheckBox();
            this.chkV4 = new System.Windows.Forms.CheckBox();
            this.rbAdevarat = new System.Windows.Forms.RadioButton();
            this.rbFals = new System.Windows.Forms.RadioButton();
            this.btnRaspunde = new System.Windows.Forms.Button();
            this.btnUrmatorul = new System.Windows.Forms.Button();
            this.lblRezultat = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btnStart
            // 
            this.btnStart.Location = new System.Drawing.Point(12, 12);
            this.btnStart.Size = new System.Drawing.Size(110, 30);
            this.btnStart.Text = "Start test";
            this.btnStart.Name = "btnStart";
            this.btnStart.TabIndex = 0;
            this.btnStart.Click += new System.EventHandler(this.btnStart_Click);
            // 
            // lblPunctaj
            // 
            this.lblPunctaj.AutoSize = true;
            this.lblPunctaj.Location = new System.Drawing.Point(420, 20);
            this.lblPunctaj.Text = "Punctaj: 1";
            this.lblPunctaj.Name = "lblPunctaj";
            this.lblPunctaj.TabIndex = 1;
            // 
            // lblTip
            // 
            this.lblTip.AutoSize = true;
            this.lblTip.Location = new System.Drawing.Point(12, 58);
            this.lblTip.Text = "";
            this.lblTip.Name = "lblTip";
            this.lblTip.TabIndex = 2;
            // 
            // lblEnunt
            // 
            this.lblEnunt.Location = new System.Drawing.Point(12, 84);
            this.lblEnunt.Size = new System.Drawing.Size(496, 44);
            this.lblEnunt.Text = "Apasa Start test.";
            this.lblEnunt.Name = "lblEnunt";
            this.lblEnunt.TabIndex = 3;
            // 
            // pnlTip1
            // 
            this.pnlTip1.Location = new System.Drawing.Point(12, 136);
            this.pnlTip1.Size = new System.Drawing.Size(496, 140);
            this.pnlTip1.Visible = false;
            this.pnlTip1.Name = "pnlTip1";
            this.pnlTip1.TabIndex = 4;
            this.pnlTip1.Controls.Add(this.lblRaspuns);
            this.pnlTip1.Controls.Add(this.txtRaspuns);
            // 
            // pnlTip2
            // 
            this.pnlTip2.Location = new System.Drawing.Point(12, 136);
            this.pnlTip2.Size = new System.Drawing.Size(496, 140);
            this.pnlTip2.Visible = false;
            this.pnlTip2.Name = "pnlTip2";
            this.pnlTip2.TabIndex = 5;
            this.pnlTip2.Controls.Add(this.rbV1);
            this.pnlTip2.Controls.Add(this.rbV2);
            this.pnlTip2.Controls.Add(this.rbV3);
            this.pnlTip2.Controls.Add(this.rbV4);
            // 
            // pnlTip3
            // 
            this.pnlTip3.Location = new System.Drawing.Point(12, 136);
            this.pnlTip3.Size = new System.Drawing.Size(496, 140);
            this.pnlTip3.Visible = false;
            this.pnlTip3.Name = "pnlTip3";
            this.pnlTip3.TabIndex = 6;
            this.pnlTip3.Controls.Add(this.chkV1);
            this.pnlTip3.Controls.Add(this.chkV2);
            this.pnlTip3.Controls.Add(this.chkV3);
            this.pnlTip3.Controls.Add(this.chkV4);
            // 
            // pnlTip4
            // 
            this.pnlTip4.Location = new System.Drawing.Point(12, 136);
            this.pnlTip4.Size = new System.Drawing.Size(496, 140);
            this.pnlTip4.Visible = false;
            this.pnlTip4.Name = "pnlTip4";
            this.pnlTip4.TabIndex = 7;
            this.pnlTip4.Controls.Add(this.rbAdevarat);
            this.pnlTip4.Controls.Add(this.rbFals);
            // 
            // lblRaspuns
            // 
            this.lblRaspuns.AutoSize = true;
            this.lblRaspuns.Location = new System.Drawing.Point(3, 8);
            this.lblRaspuns.Text = "Raspuns:";
            this.lblRaspuns.Name = "lblRaspuns";
            this.lblRaspuns.TabIndex = 8;
            // 
            // txtRaspuns
            // 
            this.txtRaspuns.Location = new System.Drawing.Point(70, 5);
            this.txtRaspuns.Size = new System.Drawing.Size(300, 20);
            this.txtRaspuns.Name = "txtRaspuns";
            this.txtRaspuns.TabIndex = 9;
            // 
            // rbV1
            // 
            this.rbV1.AutoSize = true;
            this.rbV1.Location = new System.Drawing.Point(3, 5);
            this.rbV1.Text = "";
            this.rbV1.Name = "rbV1";
            this.rbV1.TabIndex = 10;
            // 
            // rbV2
            // 
            this.rbV2.AutoSize = true;
            this.rbV2.Location = new System.Drawing.Point(3, 35);
            this.rbV2.Text = "";
            this.rbV2.Name = "rbV2";
            this.rbV2.TabIndex = 11;
            // 
            // rbV3
            // 
            this.rbV3.AutoSize = true;
            this.rbV3.Location = new System.Drawing.Point(3, 65);
            this.rbV3.Text = "";
            this.rbV3.Name = "rbV3";
            this.rbV3.TabIndex = 12;
            // 
            // rbV4
            // 
            this.rbV4.AutoSize = true;
            this.rbV4.Location = new System.Drawing.Point(3, 95);
            this.rbV4.Text = "";
            this.rbV4.Name = "rbV4";
            this.rbV4.TabIndex = 13;
            // 
            // chkV1
            // 
            this.chkV1.AutoSize = true;
            this.chkV1.Location = new System.Drawing.Point(3, 5);
            this.chkV1.Text = "";
            this.chkV1.Name = "chkV1";
            this.chkV1.TabIndex = 14;
            // 
            // chkV2
            // 
            this.chkV2.AutoSize = true;
            this.chkV2.Location = new System.Drawing.Point(3, 35);
            this.chkV2.Text = "";
            this.chkV2.Name = "chkV2";
            this.chkV2.TabIndex = 15;
            // 
            // chkV3
            // 
            this.chkV3.AutoSize = true;
            this.chkV3.Location = new System.Drawing.Point(3, 65);
            this.chkV3.Text = "";
            this.chkV3.Name = "chkV3";
            this.chkV3.TabIndex = 16;
            // 
            // chkV4
            // 
            this.chkV4.AutoSize = true;
            this.chkV4.Location = new System.Drawing.Point(3, 95);
            this.chkV4.Text = "";
            this.chkV4.Name = "chkV4";
            this.chkV4.TabIndex = 17;
            // 
            // rbAdevarat
            // 
            this.rbAdevarat.AutoSize = true;
            this.rbAdevarat.Location = new System.Drawing.Point(3, 5);
            this.rbAdevarat.Text = "Adevarat";
            this.rbAdevarat.Name = "rbAdevarat";
            this.rbAdevarat.TabIndex = 18;
            // 
            // rbFals
            // 
            this.rbFals.AutoSize = true;
            this.rbFals.Location = new System.Drawing.Point(3, 35);
            this.rbFals.Text = "Fals";
            this.rbFals.Name = "rbFals";
            this.rbFals.TabIndex = 19;
            // 
            // btnRaspunde
            // 
            this.btnRaspunde.Location = new System.Drawing.Point(12, 290);
            this.btnRaspunde.Size = new System.Drawing.Size(110, 30);
            this.btnRaspunde.Visible = false;
            this.btnRaspunde.Text = "Raspunde";
            this.btnRaspunde.Name = "btnRaspunde";
            this.btnRaspunde.TabIndex = 20;
            this.btnRaspunde.Click += new System.EventHandler(this.btnRaspunde_Click);
            // 
            // btnUrmatorul
            // 
            this.btnUrmatorul.Location = new System.Drawing.Point(132, 290);
            this.btnUrmatorul.Size = new System.Drawing.Size(110, 30);
            this.btnUrmatorul.Enabled = false;
            this.btnUrmatorul.Text = "Urmatorul";
            this.btnUrmatorul.Name = "btnUrmatorul";
            this.btnUrmatorul.TabIndex = 21;
            this.btnUrmatorul.Click += new System.EventHandler(this.btnUrmatorul_Click);
            // 
            // lblRezultat
            // 
            this.lblRezultat.AutoSize = true;
            this.lblRezultat.Location = new System.Drawing.Point(12, 336);
            this.lblRezultat.Text = "";
            this.lblRezultat.Name = "lblRezultat";
            this.lblRezultat.TabIndex = 22;
            // 
            // TestForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(524, 370);
            this.Controls.Add(this.lblRezultat);
            this.Controls.Add(this.btnUrmatorul);
            this.Controls.Add(this.btnRaspunde);
            this.Controls.Add(this.pnlTip4);
            this.Controls.Add(this.pnlTip3);
            this.Controls.Add(this.pnlTip2);
            this.Controls.Add(this.pnlTip1);
            this.Controls.Add(this.lblEnunt);
            this.Controls.Add(this.lblTip);
            this.Controls.Add(this.lblPunctaj);
            this.Controls.Add(this.btnStart);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "TestForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Test geografie";
            this.Load += new System.EventHandler(this.TestForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.Label lblPunctaj;
        private System.Windows.Forms.Label lblTip;
        private System.Windows.Forms.Label lblEnunt;
        private System.Windows.Forms.Panel pnlTip1;
        private System.Windows.Forms.Panel pnlTip2;
        private System.Windows.Forms.Panel pnlTip3;
        private System.Windows.Forms.Panel pnlTip4;
        private System.Windows.Forms.Label lblRaspuns;
        private System.Windows.Forms.TextBox txtRaspuns;
        private System.Windows.Forms.RadioButton rbV1;
        private System.Windows.Forms.RadioButton rbV2;
        private System.Windows.Forms.RadioButton rbV3;
        private System.Windows.Forms.RadioButton rbV4;
        private System.Windows.Forms.CheckBox chkV1;
        private System.Windows.Forms.CheckBox chkV2;
        private System.Windows.Forms.CheckBox chkV3;
        private System.Windows.Forms.CheckBox chkV4;
        private System.Windows.Forms.RadioButton rbAdevarat;
        private System.Windows.Forms.RadioButton rbFals;
        private System.Windows.Forms.Button btnRaspunde;
        private System.Windows.Forms.Button btnUrmatorul;
        private System.Windows.Forms.Label lblRezultat;
    }
}
