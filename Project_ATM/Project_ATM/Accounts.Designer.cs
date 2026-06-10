namespace Project_ATM
{
    partial class Accounts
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
            this.guna2ControlBox1 = new Guna.UI2.WinForms.Guna2ControlBox();
            this.guna2Panel1 = new Guna.UI2.WinForms.Guna2Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.tbaccountnumber = new Guna.UI2.WinForms.Guna2TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.tbfirstname = new Guna.UI2.WinForms.Guna2TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.tblastname = new Guna.UI2.WinForms.Guna2TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.tbadress = new Guna.UI2.WinForms.Guna2TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.tbphone = new Guna.UI2.WinForms.Guna2TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.tbPIN = new Guna.UI2.WinForms.Guna2TextBox();
            this.tbneducation = new Guna.UI2.WinForms.Guna2ComboBox();
            this.dateDOB = new Guna.UI2.WinForms.Guna2DateTimePicker();
            this.btnsignup = new Guna.UI2.WinForms.Guna2Button();
            this.btnlogin = new Guna.UI2.WinForms.Guna2Button();
            this.tbnoccupation = new Guna.UI2.WinForms.Guna2TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.tbbalance = new Guna.UI2.WinForms.Guna2TextBox();
            this.guna2BorderlessForm1 = new Guna.UI2.WinForms.Guna2BorderlessForm(this.components);
            this.guna2Panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // guna2ControlBox1
            // 
            this.guna2ControlBox1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.guna2ControlBox1.BorderRadius = 5;
            this.guna2ControlBox1.FillColor = System.Drawing.Color.White;
            this.guna2ControlBox1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(95)))), ((int)(((byte)(56)))));
            this.guna2ControlBox1.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(95)))), ((int)(((byte)(56)))));
            this.guna2ControlBox1.Location = new System.Drawing.Point(873, 5);
            this.guna2ControlBox1.Name = "guna2ControlBox1";
            this.guna2ControlBox1.Size = new System.Drawing.Size(45, 29);
            this.guna2ControlBox1.TabIndex = 3;
            this.guna2ControlBox1.Click += new System.EventHandler(this.guna2ControlBox1_Click);
            // 
            // guna2Panel1
            // 
            this.guna2Panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(95)))), ((int)(((byte)(56)))));
            this.guna2Panel1.Controls.Add(this.guna2ControlBox1);
            this.guna2Panel1.Controls.Add(this.label1);
            this.guna2Panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.guna2Panel1.Location = new System.Drawing.Point(0, 0);
            this.guna2Panel1.Name = "guna2Panel1";
            this.guna2Panel1.Size = new System.Drawing.Size(930, 63);
            this.guna2Panel1.TabIndex = 1;
            this.guna2Panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.guna2Panel1_Paint);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 22.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(214, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(480, 42);
            this.label1.TabIndex = 2;
            this.label1.Text = "ATM Management System";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(95)))), ((int)(((byte)(56)))));
            this.label4.Location = new System.Drawing.Point(528, 160);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(238, 36);
            this.label4.TabIndex = 8;
            this.label4.Text = "Account Number";
            this.label4.Click += new System.EventHandler(this.label4_Click);
            // 
            // tbaccountnumber
            // 
            this.tbaccountnumber.Animated = true;
            this.tbaccountnumber.BackColor = System.Drawing.SystemColors.Control;
            this.tbaccountnumber.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(95)))), ((int)(((byte)(56)))));
            this.tbaccountnumber.BorderRadius = 10;
            this.tbaccountnumber.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.tbaccountnumber.DefaultText = "";
            this.tbaccountnumber.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.tbaccountnumber.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.tbaccountnumber.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.tbaccountnumber.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.tbaccountnumber.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.tbaccountnumber.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.tbaccountnumber.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(95)))), ((int)(((byte)(56)))));
            this.tbaccountnumber.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.tbaccountnumber.Location = new System.Drawing.Point(528, 200);
            this.tbaccountnumber.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.tbaccountnumber.Name = "tbaccountnumber";
            this.tbaccountnumber.PlaceholderText = "";
            this.tbaccountnumber.SelectedText = "";
            this.tbaccountnumber.Size = new System.Drawing.Size(330, 39);
            this.tbaccountnumber.TabIndex = 7;
            this.tbaccountnumber.TextChanged += new System.EventHandler(this.guna2TextBox2_TextChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(95)))), ((int)(((byte)(56)))));
            this.label2.Location = new System.Drawing.Point(48, 72);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(166, 36);
            this.label2.TabIndex = 10;
            this.label2.Text = "Fitrst Name";
            // 
            // tbfirstname
            // 
            this.tbfirstname.Animated = true;
            this.tbfirstname.BackColor = System.Drawing.SystemColors.Control;
            this.tbfirstname.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(95)))), ((int)(((byte)(56)))));
            this.tbfirstname.BorderRadius = 10;
            this.tbfirstname.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.tbfirstname.DefaultText = "";
            this.tbfirstname.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.tbfirstname.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.tbfirstname.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.tbfirstname.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.tbfirstname.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.tbfirstname.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.tbfirstname.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(95)))), ((int)(((byte)(56)))));
            this.tbfirstname.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.tbfirstname.Location = new System.Drawing.Point(43, 111);
            this.tbfirstname.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.tbfirstname.Name = "tbfirstname";
            this.tbfirstname.PlaceholderText = "";
            this.tbfirstname.SelectedText = "";
            this.tbfirstname.Size = new System.Drawing.Size(344, 39);
            this.tbfirstname.TabIndex = 9;
            this.tbfirstname.TextChanged += new System.EventHandler(this.guna2TextBox1_TextChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(95)))), ((int)(((byte)(56)))));
            this.label3.Location = new System.Drawing.Point(49, 170);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(156, 36);
            this.label3.TabIndex = 12;
            this.label3.Text = "Last Name";
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // tblastname
            // 
            this.tblastname.Animated = true;
            this.tblastname.BackColor = System.Drawing.SystemColors.Control;
            this.tblastname.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(95)))), ((int)(((byte)(56)))));
            this.tblastname.BorderRadius = 10;
            this.tblastname.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.tblastname.DefaultText = "";
            this.tblastname.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.tblastname.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.tblastname.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.tblastname.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.tblastname.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.tblastname.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.tblastname.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(95)))), ((int)(((byte)(56)))));
            this.tblastname.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.tblastname.Location = new System.Drawing.Point(42, 210);
            this.tblastname.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.tblastname.Name = "tblastname";
            this.tblastname.PlaceholderText = "";
            this.tblastname.SelectedText = "";
            this.tblastname.Size = new System.Drawing.Size(344, 39);
            this.tblastname.TabIndex = 11;
            this.tblastname.TextChanged += new System.EventHandler(this.guna2TextBox3_TextChanged);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(95)))), ((int)(((byte)(56)))));
            this.label5.Location = new System.Drawing.Point(36, 399);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(126, 36);
            this.label5.TabIndex = 14;
            this.label5.Text = "Address";
            // 
            // tbadress
            // 
            this.tbadress.Animated = true;
            this.tbadress.BackColor = System.Drawing.SystemColors.Control;
            this.tbadress.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(95)))), ((int)(((byte)(56)))));
            this.tbadress.BorderRadius = 10;
            this.tbadress.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.tbadress.DefaultText = "";
            this.tbadress.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.tbadress.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.tbadress.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.tbadress.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.tbadress.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.tbadress.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.tbadress.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(95)))), ((int)(((byte)(56)))));
            this.tbadress.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.tbadress.Location = new System.Drawing.Point(30, 439);
            this.tbadress.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.tbadress.Name = "tbadress";
            this.tbadress.PlaceholderText = "";
            this.tbadress.SelectedText = "";
            this.tbadress.Size = new System.Drawing.Size(356, 161);
            this.tbadress.TabIndex = 13;
            this.tbadress.TextChanged += new System.EventHandler(this.guna2TextBox4_TextChanged);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(95)))), ((int)(((byte)(56)))));
            this.label6.Location = new System.Drawing.Point(48, 316);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(102, 36);
            this.label6.TabIndex = 16;
            this.label6.Text = "Phone";
            this.label6.Click += new System.EventHandler(this.label6_Click);
            // 
            // tbphone
            // 
            this.tbphone.Animated = true;
            this.tbphone.BackColor = System.Drawing.SystemColors.Control;
            this.tbphone.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(95)))), ((int)(((byte)(56)))));
            this.tbphone.BorderRadius = 10;
            this.tbphone.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.tbphone.DefaultText = "";
            this.tbphone.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.tbphone.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.tbphone.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.tbphone.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.tbphone.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.tbphone.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.tbphone.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(95)))), ((int)(((byte)(56)))));
            this.tbphone.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.tbphone.Location = new System.Drawing.Point(43, 354);
            this.tbphone.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.tbphone.Name = "tbphone";
            this.tbphone.PlaceholderText = "";
            this.tbphone.SelectedText = "";
            this.tbphone.Size = new System.Drawing.Size(344, 39);
            this.tbphone.TabIndex = 15;
            this.tbphone.TextChanged += new System.EventHandler(this.guna2TextBox5_TextChanged);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(95)))), ((int)(((byte)(56)))));
            this.label7.Location = new System.Drawing.Point(531, 516);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(78, 36);
            this.label7.TabIndex = 26;
            this.label7.Text = "DOB";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(95)))), ((int)(((byte)(56)))));
            this.label8.Location = new System.Drawing.Point(526, 423);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(166, 36);
            this.label8.TabIndex = 24;
            this.label8.Text = "Occupation";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(95)))), ((int)(((byte)(56)))));
            this.label9.Location = new System.Drawing.Point(528, 332);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(149, 36);
            this.label9.TabIndex = 22;
            this.label9.Text = "Education";
            this.label9.Click += new System.EventHandler(this.label9_Click);
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(95)))), ((int)(((byte)(56)))));
            this.label11.Location = new System.Drawing.Point(537, 71);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(65, 36);
            this.label11.TabIndex = 18;
            this.label11.Text = "PIN";
            // 
            // tbPIN
            // 
            this.tbPIN.Animated = true;
            this.tbPIN.BackColor = System.Drawing.SystemColors.Control;
            this.tbPIN.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(95)))), ((int)(((byte)(56)))));
            this.tbPIN.BorderRadius = 10;
            this.tbPIN.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.tbPIN.DefaultText = "";
            this.tbPIN.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.tbPIN.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.tbPIN.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.tbPIN.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.tbPIN.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.tbPIN.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.tbPIN.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(95)))), ((int)(((byte)(56)))));
            this.tbPIN.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.tbPIN.Location = new System.Drawing.Point(528, 111);
            this.tbPIN.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.tbPIN.Name = "tbPIN";
            this.tbPIN.PlaceholderText = "";
            this.tbPIN.SelectedText = "";
            this.tbPIN.Size = new System.Drawing.Size(330, 39);
            this.tbPIN.TabIndex = 17;
            // 
            // tbneducation
            // 
            this.tbneducation.BackColor = System.Drawing.Color.Transparent;
            this.tbneducation.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(95)))), ((int)(((byte)(56)))));
            this.tbneducation.BorderRadius = 10;
            this.tbneducation.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.tbneducation.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.tbneducation.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.tbneducation.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.tbneducation.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.tbneducation.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
            this.tbneducation.ItemHeight = 30;
            this.tbneducation.Items.AddRange(new object[] {
            "Non Graduate",
            "Under Graduate",
            "post Graduate"});
            this.tbneducation.Location = new System.Drawing.Point(528, 373);
            this.tbneducation.Name = "tbneducation";
            this.tbneducation.Size = new System.Drawing.Size(330, 36);
            this.tbneducation.TabIndex = 27;
            this.tbneducation.SelectedIndexChanged += new System.EventHandler(this.guna2ComboBox1_SelectedIndexChanged);
            // 
            // dateDOB
            // 
            this.dateDOB.Animated = true;
            this.dateDOB.BorderRadius = 10;
            this.dateDOB.Checked = true;
            this.dateDOB.FillColor = System.Drawing.Color.White;
            this.dateDOB.Font = new System.Drawing.Font("Segoe UI", 10.8F);
            this.dateDOB.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(95)))), ((int)(((byte)(56)))));
            this.dateDOB.Format = System.Windows.Forms.DateTimePickerFormat.Long;
            this.dateDOB.IndicateFocus = true;
            this.dateDOB.Location = new System.Drawing.Point(528, 554);
            this.dateDOB.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.dateDOB.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.dateDOB.Name = "dateDOB";
            this.dateDOB.Size = new System.Drawing.Size(330, 39);
            this.dateDOB.TabIndex = 30;
            this.dateDOB.Value = new System.DateTime(2025, 5, 2, 3, 1, 32, 895);
            // 
            // btnsignup
            // 
            this.btnsignup.Animated = true;
            this.btnsignup.BorderRadius = 10;
            this.btnsignup.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnsignup.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnsignup.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnsignup.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnsignup.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(95)))), ((int)(((byte)(56)))));
            this.btnsignup.Font = new System.Drawing.Font("Segoe UI", 16.2F, System.Drawing.FontStyle.Bold);
            this.btnsignup.ForeColor = System.Drawing.Color.White;
            this.btnsignup.IndicateFocus = true;
            this.btnsignup.Location = new System.Drawing.Point(528, 618);
            this.btnsignup.Name = "btnsignup";
            this.btnsignup.Size = new System.Drawing.Size(180, 45);
            this.btnsignup.TabIndex = 32;
            this.btnsignup.Text = "Back";
            this.btnsignup.Click += new System.EventHandler(this.btnsignup_Click);
            // 
            // btnlogin
            // 
            this.btnlogin.Animated = true;
            this.btnlogin.BorderRadius = 10;
            this.btnlogin.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnlogin.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnlogin.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnlogin.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnlogin.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(95)))), ((int)(((byte)(56)))));
            this.btnlogin.Font = new System.Drawing.Font("Segoe UI", 16.2F, System.Drawing.FontStyle.Bold);
            this.btnlogin.ForeColor = System.Drawing.Color.White;
            this.btnlogin.IndicateFocus = true;
            this.btnlogin.Location = new System.Drawing.Point(206, 618);
            this.btnlogin.Name = "btnlogin";
            this.btnlogin.Size = new System.Drawing.Size(180, 45);
            this.btnlogin.TabIndex = 31;
            this.btnlogin.Text = "Submit";
            this.btnlogin.Click += new System.EventHandler(this.btnlogin_Click);
            // 
            // tbnoccupation
            // 
            this.tbnoccupation.Animated = true;
            this.tbnoccupation.BackColor = System.Drawing.SystemColors.Control;
            this.tbnoccupation.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(95)))), ((int)(((byte)(56)))));
            this.tbnoccupation.BorderRadius = 10;
            this.tbnoccupation.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.tbnoccupation.DefaultText = "";
            this.tbnoccupation.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.tbnoccupation.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.tbnoccupation.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.tbnoccupation.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.tbnoccupation.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.tbnoccupation.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.tbnoccupation.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(95)))), ((int)(((byte)(56)))));
            this.tbnoccupation.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.tbnoccupation.Location = new System.Drawing.Point(528, 459);
            this.tbnoccupation.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.tbnoccupation.Name = "tbnoccupation";
            this.tbnoccupation.PlaceholderText = "";
            this.tbnoccupation.SelectedText = "";
            this.tbnoccupation.Size = new System.Drawing.Size(330, 39);
            this.tbnoccupation.TabIndex = 33;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(95)))), ((int)(((byte)(56)))));
            this.label10.Location = new System.Drawing.Point(528, 243);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(122, 36);
            this.label10.TabIndex = 35;
            this.label10.Text = "Balance";
            // 
            // tbbalance
            // 
            this.tbbalance.Animated = true;
            this.tbbalance.BackColor = System.Drawing.SystemColors.Control;
            this.tbbalance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(95)))), ((int)(((byte)(56)))));
            this.tbbalance.BorderRadius = 10;
            this.tbbalance.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.tbbalance.DefaultText = "";
            this.tbbalance.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.tbbalance.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.tbbalance.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.tbbalance.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.tbbalance.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.tbbalance.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.tbbalance.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(95)))), ((int)(((byte)(56)))));
            this.tbbalance.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.tbbalance.Location = new System.Drawing.Point(528, 283);
            this.tbbalance.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.tbbalance.Name = "tbbalance";
            this.tbbalance.PlaceholderText = "";
            this.tbbalance.SelectedText = "";
            this.tbbalance.Size = new System.Drawing.Size(330, 39);
            this.tbbalance.TabIndex = 34;
            // 
            // guna2BorderlessForm1
            // 
            this.guna2BorderlessForm1.ContainerControl = this;
            this.guna2BorderlessForm1.DockIndicatorTransparencyValue = 0.6D;
            this.guna2BorderlessForm1.TransparentWhileDrag = true;
            // 
            // Accounts
            // 
            this.AccessibleRole = System.Windows.Forms.AccessibleRole.None;
            this.AutoScaleDimensions = new System.Drawing.SizeF(120F, 120F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.Azure;
            this.ClientSize = new System.Drawing.Size(930, 698);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.tbbalance);
            this.Controls.Add(this.tbnoccupation);
            this.Controls.Add(this.btnsignup);
            this.Controls.Add(this.btnlogin);
            this.Controls.Add(this.dateDOB);
            this.Controls.Add(this.tbneducation);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.tbPIN);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.tbphone);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.tbadress);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.tblastname);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.tbfirstname);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.tbaccountnumber);
            this.Controls.Add(this.guna2Panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Accounts";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Accounts";
            this.Load += new System.EventHandler(this.Accounts_Load);
            this.guna2Panel1.ResumeLayout(false);
            this.guna2Panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Guna.UI2.WinForms.Guna2ControlBox guna2ControlBox1;
        private Guna.UI2.WinForms.Guna2Panel guna2Panel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label4;
        private Guna.UI2.WinForms.Guna2TextBox tbaccountnumber;
        private System.Windows.Forms.Label label2;
        private Guna.UI2.WinForms.Guna2TextBox tbfirstname;
        private System.Windows.Forms.Label label3;
        private Guna.UI2.WinForms.Guna2TextBox tblastname;
        private System.Windows.Forms.Label label5;
        private Guna.UI2.WinForms.Guna2TextBox tbadress;
        private System.Windows.Forms.Label label6;
        private Guna.UI2.WinForms.Guna2TextBox tbphone;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label11;
        private Guna.UI2.WinForms.Guna2TextBox tbPIN;
        private Guna.UI2.WinForms.Guna2ComboBox tbneducation;
        private Guna.UI2.WinForms.Guna2DateTimePicker dateDOB;
        private Guna.UI2.WinForms.Guna2Button btnsignup;
        private Guna.UI2.WinForms.Guna2Button btnlogin;
        private Guna.UI2.WinForms.Guna2TextBox tbnoccupation;
        private System.Windows.Forms.Label label10;
        private Guna.UI2.WinForms.Guna2TextBox tbbalance;
        private Guna.UI2.WinForms.Guna2BorderlessForm guna2BorderlessForm1;
    }
}