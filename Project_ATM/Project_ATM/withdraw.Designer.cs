using System;

namespace Project_ATM
{
    partial class withdraw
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.guna2Panel2 = new Guna.UI2.WinForms.Guna2Panel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnlogout = new Guna.UI2.WinForms.Guna2Button();
            this.btnchange = new Guna.UI2.WinForms.Guna2Button();
            this.btnAmount = new System.Windows.Forms.Label();
            this.tbamountwithdraw = new Guna.UI2.WinForms.Guna2TextBox();
            this.textwithdraw = new System.Windows.Forms.Label();
            this.guna2BorderlessForm1 = new Guna.UI2.WinForms.Guna2BorderlessForm(this.components);
            this.label3 = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // guna2ControlBox1
            // 
            this.guna2ControlBox1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.guna2ControlBox1.BorderRadius = 5;
            this.guna2ControlBox1.FillColor = System.Drawing.Color.White;
            this.guna2ControlBox1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(95)))), ((int)(((byte)(56)))));
            this.guna2ControlBox1.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(95)))), ((int)(((byte)(56)))));
            this.guna2ControlBox1.Location = new System.Drawing.Point(915, 3);
            this.guna2ControlBox1.Name = "guna2ControlBox1";
            this.guna2ControlBox1.Size = new System.Drawing.Size(45, 29);
            this.guna2ControlBox1.TabIndex = 13;
            this.guna2ControlBox1.Click += new System.EventHandler(this.guna2ControlBox1_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 22.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(152, 18);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(480, 42);
            this.label1.TabIndex = 1;
            this.label1.Text = "ATM Management System";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 22.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(95)))), ((int)(((byte)(56)))));
            this.label2.Location = new System.Drawing.Point(385, 97);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(181, 42);
            this.label2.TabIndex = 41;
            this.label2.Text = "Withdraw";
            // 
            // guna2Panel2
            // 
            this.guna2Panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(95)))), ((int)(((byte)(56)))));
            this.guna2Panel2.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.guna2Panel2.Location = new System.Drawing.Point(0, 541);
            this.guna2Panel2.Name = "guna2Panel2";
            this.guna2Panel2.Size = new System.Drawing.Size(963, 10);
            this.guna2Panel2.TabIndex = 40;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(95)))), ((int)(((byte)(56)))));
            this.panel1.Controls.Add(this.guna2ControlBox1);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(963, 83);
            this.panel1.TabIndex = 34;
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
            this.btnlogout.IndicateFocus = true;
            this.btnlogout.Location = new System.Drawing.Point(501, 427);
            this.btnlogout.Name = "btnlogout";
            this.btnlogout.Size = new System.Drawing.Size(180, 45);
            this.btnlogout.TabIndex = 39;
            this.btnlogout.Text = "Back";
            this.btnlogout.Click += new System.EventHandler(this.btnlogout_Click);
            // 
            // btnchange
            // 
            this.btnchange.Animated = true;
            this.btnchange.BorderRadius = 10;
            this.btnchange.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnchange.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnchange.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnchange.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnchange.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(95)))), ((int)(((byte)(56)))));
            this.btnchange.Font = new System.Drawing.Font("Segoe UI", 16.2F, System.Drawing.FontStyle.Bold);
            this.btnchange.ForeColor = System.Drawing.Color.White;
            this.btnchange.IndicateFocus = true;
            this.btnchange.Location = new System.Drawing.Point(274, 427);
            this.btnchange.Name = "btnchange";
            this.btnchange.Size = new System.Drawing.Size(180, 45);
            this.btnchange.TabIndex = 38;
            this.btnchange.Text = "Deposit";
            this.btnchange.Click += new System.EventHandler(this.btnchange_Click);
            // 
            // btnAmount
            // 
            this.btnAmount.AutoSize = true;
            this.btnAmount.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAmount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(95)))), ((int)(((byte)(56)))));
            this.btnAmount.Location = new System.Drawing.Point(256, 263);
            this.btnAmount.Name = "btnAmount";
            this.btnAmount.Size = new System.Drawing.Size(134, 36);
            this.btnAmount.TabIndex = 36;
            this.btnAmount.Text = "Amount :";
            // 
            // tbamountwithdraw
            // 
            this.tbamountwithdraw.Animated = true;
            this.tbamountwithdraw.BackColor = System.Drawing.SystemColors.Control;
            this.tbamountwithdraw.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(95)))), ((int)(((byte)(56)))));
            this.tbamountwithdraw.BorderRadius = 10;
            this.tbamountwithdraw.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.tbamountwithdraw.DefaultText = "";
            this.tbamountwithdraw.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.tbamountwithdraw.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.tbamountwithdraw.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.tbamountwithdraw.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.tbamountwithdraw.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.tbamountwithdraw.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.tbamountwithdraw.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(95)))), ((int)(((byte)(56)))));
            this.tbamountwithdraw.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.tbamountwithdraw.Location = new System.Drawing.Point(248, 306);
            this.tbamountwithdraw.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.tbamountwithdraw.Name = "tbamountwithdraw";
            this.tbamountwithdraw.PlaceholderForeColor = System.Drawing.Color.Black;
            this.tbamountwithdraw.PlaceholderText = "";
            this.tbamountwithdraw.SelectedText = "";
            this.tbamountwithdraw.Size = new System.Drawing.Size(456, 39);
            this.tbamountwithdraw.TabIndex = 35;
            // 
            // textwithdraw
            // 
            this.textwithdraw.AutoSize = true;
            this.textwithdraw.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.textwithdraw.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textwithdraw.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(95)))), ((int)(((byte)(56)))));
            this.textwithdraw.Location = new System.Drawing.Point(501, 194);
            this.textwithdraw.Name = "textwithdraw";
            this.textwithdraw.Size = new System.Drawing.Size(254, 38);
            this.textwithdraw.TabIndex = 42;
            this.textwithdraw.Text = "Available Balance";
            this.textwithdraw.Click += new System.EventHandler(this.label3_Click);
            // 
            // guna2BorderlessForm1
            // 
            this.guna2BorderlessForm1.BorderRadius = 20;
            this.guna2BorderlessForm1.ContainerControl = this;
            this.guna2BorderlessForm1.DockIndicatorTransparencyValue = 0.6D;
            this.guna2BorderlessForm1.TransparentWhileDrag = true;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(95)))), ((int)(((byte)(56)))));
            this.label3.Location = new System.Drawing.Point(203, 194);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(268, 36);
            this.label3.TabIndex = 43;
            this.label3.Text = "Available Balance :";
            this.label3.Click += new System.EventHandler(this.label3_Click_1);
            // 
            // withdraw
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Azure;
            this.ClientSize = new System.Drawing.Size(963, 551);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.textwithdraw);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.guna2Panel2);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.btnlogout);
            this.Controls.Add(this.btnchange);
            this.Controls.Add(this.btnAmount);
            this.Controls.Add(this.tbamountwithdraw);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "withdraw";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "windows";
            this.Load += new System.EventHandler(this.withdraw_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private void load(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        #endregion

        private Guna.UI2.WinForms.Guna2ControlBox guna2ControlBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private Guna.UI2.WinForms.Guna2Panel guna2Panel2;
        private System.Windows.Forms.Panel panel1;
        private Guna.UI2.WinForms.Guna2Button btnlogout;
        private Guna.UI2.WinForms.Guna2Button btnchange;
        private System.Windows.Forms.Label btnAmount;
        private Guna.UI2.WinForms.Guna2TextBox tbamountwithdraw;
        private System.Windows.Forms.Label textwithdraw;
        private Guna.UI2.WinForms.Guna2BorderlessForm guna2BorderlessForm1;
        private System.Windows.Forms.Label label3;
    }
}