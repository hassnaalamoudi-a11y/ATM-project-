namespace Project_ATM
{
    partial class Home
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
            this.components = new System.ComponentModel.Container();
            this.guna2Panel1 = new Guna.UI2.WinForms.Guna2Panel();
            this.guna2ControlBox1 = new Guna.UI2.WinForms.Guna2ControlBox();
            this.label1 = new System.Windows.Forms.Label();
            this.btndeposit = new Guna.UI2.WinForms.Guna2Button();
            this.btnwithdraw = new Guna.UI2.WinForms.Guna2Button();
            this.guna2Button1 = new Guna.UI2.WinForms.Guna2Button();
            this.btnbalance = new Guna.UI2.WinForms.Guna2Button();
            this.btnfastcash = new Guna.UI2.WinForms.Guna2Button();
            this.btnchangepin = new Guna.UI2.WinForms.Guna2Button();
            this.guna2Panel2 = new Guna.UI2.WinForms.Guna2Panel();
            this.btnlogout = new Guna.UI2.WinForms.Guna2Button();
            this.AccNumlbl = new System.Windows.Forms.Label();
            this.guna2BorderlessForm1 = new Guna.UI2.WinForms.Guna2BorderlessForm(this.components);
            this.guna2BorderlessForm2 = new Guna.UI2.WinForms.Guna2BorderlessForm(this.components);
            this.guna2BorderlessForm3 = new Guna.UI2.WinForms.Guna2BorderlessForm(this.components);
            this.guna2BorderlessForm4 = new Guna.UI2.WinForms.Guna2BorderlessForm(this.components);
            this.guna2BorderlessForm5 = new Guna.UI2.WinForms.Guna2BorderlessForm(this.components);
            this.guna2Panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // guna2Panel1
            // 
            this.guna2Panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(95)))), ((int)(((byte)(56)))));
            this.guna2Panel1.Controls.Add(this.guna2ControlBox1);
            this.guna2Panel1.Controls.Add(this.label1);
            this.guna2Panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.guna2Panel1.Location = new System.Drawing.Point(0, 0);
            this.guna2Panel1.Name = "guna2Panel1";
            this.guna2Panel1.Size = new System.Drawing.Size(971, 63);
            this.guna2Panel1.TabIndex = 0;
            // 
            // guna2ControlBox1
            // 
            this.guna2ControlBox1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.guna2ControlBox1.BorderRadius = 5;
            this.guna2ControlBox1.FillColor = System.Drawing.Color.White;
            this.guna2ControlBox1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(95)))), ((int)(((byte)(56)))));
            this.guna2ControlBox1.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(95)))), ((int)(((byte)(56)))));
            this.guna2ControlBox1.Location = new System.Drawing.Point(914, 5);
            this.guna2ControlBox1.Name = "guna2ControlBox1";
            this.guna2ControlBox1.Size = new System.Drawing.Size(45, 29);
            this.guna2ControlBox1.TabIndex = 3;
            this.guna2ControlBox1.Click += new System.EventHandler(this.guna2ControlBox1_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 22.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(197, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(550, 42);
            this.label1.TabIndex = 2;
            this.label1.Text = "Select Your Transction Please";
            // 
            // btndeposit
            // 
            this.btndeposit.Animated = true;
            this.btndeposit.BorderRadius = 10;
            this.btndeposit.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btndeposit.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btndeposit.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btndeposit.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btndeposit.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(95)))), ((int)(((byte)(56)))));
            this.btndeposit.Font = new System.Drawing.Font("Segoe UI", 16.2F, System.Drawing.FontStyle.Bold);
            this.btndeposit.ForeColor = System.Drawing.Color.White;
            this.btndeposit.IndicateFocus = true;
            this.btndeposit.Location = new System.Drawing.Point(77, 163);
            this.btndeposit.Name = "btndeposit";
            this.btndeposit.Size = new System.Drawing.Size(242, 45);
            this.btndeposit.TabIndex = 11;
            this.btndeposit.Text = "Deposit";
            this.btndeposit.Click += new System.EventHandler(this.btndeposit_Click);
            // 
            // btnwithdraw
            // 
            this.btnwithdraw.Animated = true;
            this.btnwithdraw.BorderRadius = 10;
            this.btnwithdraw.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnwithdraw.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnwithdraw.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnwithdraw.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnwithdraw.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(95)))), ((int)(((byte)(56)))));
            this.btnwithdraw.Font = new System.Drawing.Font("Segoe UI", 16.2F, System.Drawing.FontStyle.Bold);
            this.btnwithdraw.ForeColor = System.Drawing.Color.White;
            this.btnwithdraw.IndicateFocus = true;
            this.btnwithdraw.Location = new System.Drawing.Point(614, 163);
            this.btnwithdraw.Name = "btnwithdraw";
            this.btnwithdraw.Size = new System.Drawing.Size(242, 45);
            this.btnwithdraw.TabIndex = 12;
            this.btnwithdraw.Text = "Withdraw";
            this.btnwithdraw.Click += new System.EventHandler(this.btnwithdraw_Click);
            // 
            // guna2Button1
            // 
            this.guna2Button1.Animated = true;
            this.guna2Button1.BorderRadius = 10;
            this.guna2Button1.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.guna2Button1.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.guna2Button1.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.guna2Button1.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.guna2Button1.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(95)))), ((int)(((byte)(56)))));
            this.guna2Button1.Font = new System.Drawing.Font("Segoe UI", 16.2F, System.Drawing.FontStyle.Bold);
            this.guna2Button1.ForeColor = System.Drawing.Color.White;
            this.guna2Button1.IndicateFocus = true;
            this.guna2Button1.Location = new System.Drawing.Point(614, 275);
            this.guna2Button1.Name = "guna2Button1";
            this.guna2Button1.Size = new System.Drawing.Size(242, 45);
            this.guna2Button1.TabIndex = 13;
            this.guna2Button1.Text = "Mini Statement";
            this.guna2Button1.Click += new System.EventHandler(this.guna2Button1_Click);
            // 
            // btnbalance
            // 
            this.btnbalance.Animated = true;
            this.btnbalance.BorderRadius = 10;
            this.btnbalance.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnbalance.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnbalance.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnbalance.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnbalance.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(95)))), ((int)(((byte)(56)))));
            this.btnbalance.Font = new System.Drawing.Font("Segoe UI", 16.2F, System.Drawing.FontStyle.Bold);
            this.btnbalance.ForeColor = System.Drawing.Color.White;
            this.btnbalance.IndicateFocus = true;
            this.btnbalance.Location = new System.Drawing.Point(614, 382);
            this.btnbalance.Name = "btnbalance";
            this.btnbalance.Size = new System.Drawing.Size(242, 45);
            this.btnbalance.TabIndex = 14;
            this.btnbalance.Text = "Balance";
            this.btnbalance.Click += new System.EventHandler(this.btnbalance_Click);
            // 
            // btnfastcash
            // 
            this.btnfastcash.Animated = true;
            this.btnfastcash.BorderRadius = 10;
            this.btnfastcash.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnfastcash.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnfastcash.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnfastcash.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnfastcash.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(95)))), ((int)(((byte)(56)))));
            this.btnfastcash.Font = new System.Drawing.Font("Segoe UI", 16.2F, System.Drawing.FontStyle.Bold);
            this.btnfastcash.ForeColor = System.Drawing.Color.White;
            this.btnfastcash.IndicateFocus = true;
            this.btnfastcash.Location = new System.Drawing.Point(77, 275);
            this.btnfastcash.Name = "btnfastcash";
            this.btnfastcash.Size = new System.Drawing.Size(242, 45);
            this.btnfastcash.TabIndex = 16;
            this.btnfastcash.Text = "Fast Cash";
            this.btnfastcash.Click += new System.EventHandler(this.btnfastcash_Click);
            // 
            // btnchangepin
            // 
            this.btnchangepin.Animated = true;
            this.btnchangepin.BorderRadius = 10;
            this.btnchangepin.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnchangepin.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnchangepin.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnchangepin.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnchangepin.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(95)))), ((int)(((byte)(56)))));
            this.btnchangepin.Font = new System.Drawing.Font("Segoe UI", 16.2F, System.Drawing.FontStyle.Bold);
            this.btnchangepin.ForeColor = System.Drawing.Color.White;
            this.btnchangepin.IndicateFocus = true;
            this.btnchangepin.Location = new System.Drawing.Point(77, 382);
            this.btnchangepin.Name = "btnchangepin";
            this.btnchangepin.Size = new System.Drawing.Size(242, 45);
            this.btnchangepin.TabIndex = 17;
            this.btnchangepin.Text = "Change PIN";
            this.btnchangepin.Click += new System.EventHandler(this.btnchangepin_Click);
            // 
            // guna2Panel2
            // 
            this.guna2Panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(95)))), ((int)(((byte)(56)))));
            this.guna2Panel2.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.guna2Panel2.Location = new System.Drawing.Point(0, 542);
            this.guna2Panel2.Name = "guna2Panel2";
            this.guna2Panel2.Size = new System.Drawing.Size(971, 13);
            this.guna2Panel2.TabIndex = 18;
            // 
            // btnlogout
            // 
            this.btnlogout.Animated = true;
            this.btnlogout.BorderRadius = 10;
            this.btnlogout.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnlogout.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnlogout.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnlogout.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnlogout.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(95)))), ((int)(((byte)(56)))));
            this.btnlogout.Font = new System.Drawing.Font("Segoe UI", 16.2F, System.Drawing.FontStyle.Bold);
            this.btnlogout.ForeColor = System.Drawing.Color.White;
            this.btnlogout.Location = new System.Drawing.Point(351, 475);
            this.btnlogout.Name = "btnlogout";
            this.btnlogout.Size = new System.Drawing.Size(242, 45);
            this.btnlogout.TabIndex = 19;
            this.btnlogout.Text = "Logout";
            this.btnlogout.Click += new System.EventHandler(this.btnlogout_Click);
            // 
            // AccNumlbl
            // 
            this.AccNumlbl.AutoSize = true;
            this.AccNumlbl.BackColor = System.Drawing.Color.Azure;
            this.AccNumlbl.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.AccNumlbl.Font = new System.Drawing.Font("Microsoft Sans Serif", 22.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.AccNumlbl.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(95)))), ((int)(((byte)(56)))));
            this.AccNumlbl.Location = new System.Drawing.Point(183, 77);
            this.AccNumlbl.Name = "AccNumlbl";
            this.AccNumlbl.Padding = new System.Windows.Forms.Padding(0, 10, 0, 10);
            this.AccNumlbl.Size = new System.Drawing.Size(334, 64);
            this.AccNumlbl.TabIndex = 4;
            this.AccNumlbl.Text = "Account Number :";
            this.AccNumlbl.Click += new System.EventHandler(this.AccNumlbl_Click);
            // 
            // guna2BorderlessForm1
            // 
            this.guna2BorderlessForm1.ContainerControl = this;
            this.guna2BorderlessForm1.DockIndicatorTransparencyValue = 0.6D;
            this.guna2BorderlessForm1.TransparentWhileDrag = true;
            // 
            // guna2BorderlessForm2
            // 
            this.guna2BorderlessForm2.BorderRadius = 10;
            this.guna2BorderlessForm2.ContainerControl = this;
            this.guna2BorderlessForm2.DockIndicatorColor = System.Drawing.Color.Black;
            this.guna2BorderlessForm2.DockIndicatorTransparencyValue = 0.6D;
            this.guna2BorderlessForm2.TransparentWhileDrag = true;
            // 
            // guna2BorderlessForm3
            // 
            this.guna2BorderlessForm3.BorderRadius = 20;
            this.guna2BorderlessForm3.ContainerControl = this;
            this.guna2BorderlessForm3.DockIndicatorTransparencyValue = 0.6D;
            this.guna2BorderlessForm3.TransparentWhileDrag = true;
            // 
            // guna2BorderlessForm4
            // 
            this.guna2BorderlessForm4.BorderRadius = 10;
            this.guna2BorderlessForm4.ContainerControl = this;
            this.guna2BorderlessForm4.DockIndicatorTransparencyValue = 0.6D;
            this.guna2BorderlessForm4.TransparentWhileDrag = true;
            // 
            // guna2BorderlessForm5
            // 
            this.guna2BorderlessForm5.ContainerControl = this;
            this.guna2BorderlessForm5.DockIndicatorTransparencyValue = 0.6D;
            this.guna2BorderlessForm5.TransparentWhileDrag = true;
            // 
            // Home
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(120F, 120F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.Azure;
            this.ClientSize = new System.Drawing.Size(971, 555);
            this.Controls.Add(this.AccNumlbl);
            this.Controls.Add(this.btnlogout);
            this.Controls.Add(this.guna2Panel2);
            this.Controls.Add(this.btnchangepin);
            this.Controls.Add(this.btnfastcash);
            this.Controls.Add(this.btnbalance);
            this.Controls.Add(this.guna2Button1);
            this.Controls.Add(this.btnwithdraw);
            this.Controls.Add(this.btndeposit);
            this.Controls.Add(this.guna2Panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Home";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Homecs";
            this.Load += new System.EventHandler(this.Home_Load);
            this.guna2Panel1.ResumeLayout(false);
            this.guna2Panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Guna.UI2.WinForms.Guna2Panel guna2Panel1;
        private System.Windows.Forms.Label label1;
        private Guna.UI2.WinForms.Guna2Button btndeposit;
        private Guna.UI2.WinForms.Guna2Button btnwithdraw;
        private Guna.UI2.WinForms.Guna2Button guna2Button1;
        private Guna.UI2.WinForms.Guna2Button btnbalance;
        private Guna.UI2.WinForms.Guna2Button btnfastcash;
        private Guna.UI2.WinForms.Guna2Button btnchangepin;
        private Guna.UI2.WinForms.Guna2Panel guna2Panel2;
        private Guna.UI2.WinForms.Guna2Button btnlogout;
        private Guna.UI2.WinForms.Guna2ControlBox guna2ControlBox1;
        private System.Windows.Forms.Label AccNumlbl;
        private Guna.UI2.WinForms.Guna2BorderlessForm guna2BorderlessForm1;
        private Guna.UI2.WinForms.Guna2BorderlessForm guna2BorderlessForm2;
        private Guna.UI2.WinForms.Guna2BorderlessForm guna2BorderlessForm3;
        private Guna.UI2.WinForms.Guna2BorderlessForm guna2BorderlessForm4;
        private Guna.UI2.WinForms.Guna2BorderlessForm guna2BorderlessForm5;
    }
}