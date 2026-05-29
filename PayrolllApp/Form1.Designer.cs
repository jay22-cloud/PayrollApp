namespace PayrolllApp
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.lblNetPay = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.btnCalculateNetPay = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            this.txtContractorName = new System.Windows.Forms.TextBox();
            this.txtDependents = new System.Windows.Forms.TextBox();
            this.txtHoursWorked = new System.Windows.Forms.TextBox();
            this.lblMembershipFee = new System.Windows.Forms.Label();
            this.lblPAYEDeduction = new System.Windows.Forms.Label();
            this.lblUIFDeduction = new System.Windows.Forms.Label();
            this.lblTotalDeduction = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.lblGross = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(271, 41);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(154, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "Mzansi Tech Contractors";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(511, 142);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(113, 16);
            this.label2.TabIndex = 1;
            this.label2.Text = "PAYE Detduction:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(511, 100);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(46, 16);
            this.label3.TabIndex = 2;
            this.label3.Text = "Gross:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(511, 187);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(95, 16);
            this.label4.TabIndex = 3;
            this.label4.Text = "UIF Deduction:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(511, 223);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(112, 16);
            this.label5.TabIndex = 4;
            this.label5.Text = "Membership Fee:";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(511, 294);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(58, 16);
            this.label6.TabIndex = 5;
            this.label6.Text = "Net Pay:";
            // 
            // lblNetPay
            // 
            this.lblNetPay.AutoSize = true;
            this.lblNetPay.Location = new System.Drawing.Point(664, 294);
            this.lblNetPay.Name = "lblNetPay";
            this.lblNetPay.Size = new System.Drawing.Size(49, 16);
            this.lblNetPay.TabIndex = 6;
            this.lblNetPay.Text = "Mzansi";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(511, 257);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(102, 16);
            this.label8.TabIndex = 7;
            this.label8.Text = "Total Deduction";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(127, 210);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(148, 16);
            this.label9.TabIndex = 8;
            this.label9.Text = "Number Of Dependants";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(127, 106);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(108, 16);
            this.label10.TabIndex = 9;
            this.label10.Text = "Contractor Name";
            // 
            // btnCalculateNetPay
            // 
            this.btnCalculateNetPay.Location = new System.Drawing.Point(102, 310);
            this.btnCalculateNetPay.Name = "btnCalculateNetPay";
            this.btnCalculateNetPay.Size = new System.Drawing.Size(127, 23);
            this.btnCalculateNetPay.TabIndex = 10;
            this.btnCalculateNetPay.Text = "Calculate Net Pay";
            this.btnCalculateNetPay.UseVisualStyleBackColor = true;
            this.btnCalculateNetPay.Click += new System.EventHandler(this.btnCalculateNetPay_Click);
            // 
            // btnReset
            // 
            this.btnReset.Location = new System.Drawing.Point(248, 310);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(75, 23);
            this.btnReset.TabIndex = 11;
            this.btnReset.Text = "Reset";
            this.btnReset.UseVisualStyleBackColor = true;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // btnExit
            // 
            this.btnExit.Location = new System.Drawing.Point(350, 310);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(75, 23);
            this.btnExit.TabIndex = 12;
            this.btnExit.Text = "Exit";
            this.btnExit.UseVisualStyleBackColor = true;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // txtContractorName
            // 
            this.txtContractorName.Location = new System.Drawing.Point(325, 103);
            this.txtContractorName.Name = "txtContractorName";
            this.txtContractorName.Size = new System.Drawing.Size(100, 22);
            this.txtContractorName.TabIndex = 13;
            // 
            // txtDependents
            // 
            this.txtDependents.Location = new System.Drawing.Point(325, 204);
            this.txtDependents.Name = "txtDependents";
            this.txtDependents.Size = new System.Drawing.Size(100, 22);
            this.txtDependents.TabIndex = 14;
            // 
            // txtHoursWorked
            // 
            this.txtHoursWorked.Location = new System.Drawing.Point(325, 156);
            this.txtHoursWorked.Name = "txtHoursWorked";
            this.txtHoursWorked.Size = new System.Drawing.Size(100, 22);
            this.txtHoursWorked.TabIndex = 15;
            // 
            // lblMembershipFee
            // 
            this.lblMembershipFee.AutoSize = true;
            this.lblMembershipFee.Location = new System.Drawing.Point(664, 223);
            this.lblMembershipFee.Name = "lblMembershipFee";
            this.lblMembershipFee.Size = new System.Drawing.Size(49, 16);
            this.lblMembershipFee.TabIndex = 16;
            this.lblMembershipFee.Text = "Mzansi";
            // 
            // lblPAYEDeduction
            // 
            this.lblPAYEDeduction.AutoSize = true;
            this.lblPAYEDeduction.Location = new System.Drawing.Point(664, 142);
            this.lblPAYEDeduction.Name = "lblPAYEDeduction";
            this.lblPAYEDeduction.Size = new System.Drawing.Size(49, 16);
            this.lblPAYEDeduction.TabIndex = 17;
            this.lblPAYEDeduction.Text = "Mzansi";
            // 
            // lblUIFDeduction
            // 
            this.lblUIFDeduction.AutoSize = true;
            this.lblUIFDeduction.Location = new System.Drawing.Point(664, 187);
            this.lblUIFDeduction.Name = "lblUIFDeduction";
            this.lblUIFDeduction.Size = new System.Drawing.Size(49, 16);
            this.lblUIFDeduction.TabIndex = 18;
            this.lblUIFDeduction.Text = "Mzansi";
            // 
            // lblTotalDeduction
            // 
            this.lblTotalDeduction.AutoSize = true;
            this.lblTotalDeduction.Location = new System.Drawing.Point(664, 257);
            this.lblTotalDeduction.Name = "lblTotalDeduction";
            this.lblTotalDeduction.Size = new System.Drawing.Size(49, 16);
            this.lblTotalDeduction.TabIndex = 19;
            this.lblTotalDeduction.Text = "Mzansi";
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Location = new System.Drawing.Point(127, 159);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(94, 16);
            this.label15.TabIndex = 20;
            this.label15.Text = "Hours Worked";
            // 
            // lblGross
            // 
            this.lblGross.AutoSize = true;
            this.lblGross.Location = new System.Drawing.Point(664, 100);
            this.lblGross.Name = "lblGross";
            this.lblGross.Size = new System.Drawing.Size(49, 16);
            this.lblGross.TabIndex = 21;
            this.lblGross.Text = "Mzansi";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.lblGross);
            this.Controls.Add(this.label15);
            this.Controls.Add(this.lblTotalDeduction);
            this.Controls.Add(this.lblUIFDeduction);
            this.Controls.Add(this.lblPAYEDeduction);
            this.Controls.Add(this.lblMembershipFee);
            this.Controls.Add(this.txtHoursWorked);
            this.Controls.Add(this.txtDependents);
            this.Controls.Add(this.txtContractorName);
            this.Controls.Add(this.btnExit);
            this.Controls.Add(this.btnReset);
            this.Controls.Add(this.btnCalculateNetPay);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.lblNetPay);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label lblNetPay;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Button btnCalculateNetPay;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.TextBox txtContractorName;
        private System.Windows.Forms.TextBox txtDependents;
        private System.Windows.Forms.TextBox txtHoursWorked;
        private System.Windows.Forms.Label lblMembershipFee;
        private System.Windows.Forms.Label lblPAYEDeduction;
        private System.Windows.Forms.Label lblUIFDeduction;
        private System.Windows.Forms.Label lblTotalDeduction;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Label lblGross;
    }
}

