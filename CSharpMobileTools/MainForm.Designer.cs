namespace CSharpMobileTools
{
    partial class MainForm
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
            this.tabControlMain = new System.Windows.Forms.TabControl();
            this.tabPageMtk = new System.Windows.Forms.TabPage();
            this.tabPageSprd = new System.Windows.Forms.TabPage();
            this.tabPageQualcomm = new System.Windows.Forms.TabPage();
            this.btnTestAsync = new System.Windows.Forms.Button();
            this.lblStatus = new System.Windows.Forms.Label();
            this.btnReadInfoSprd = new System.Windows.Forms.Button();
            this.txtLogSprd = new System.Windows.Forms.TextBox();
            this.txtImei = new System.Windows.Forms.TextBox();
            this.btnRepairImei = new System.Windows.Forms.Button();
            this.btnRemoveFrp = new System.Windows.Forms.Button();
            this.txtLogMtk = new System.Windows.Forms.TextBox();
            this.tabControlMain.SuspendLayout();
            this.tabPageMtk.SuspendLayout();
            this.tabPageSprd.SuspendLayout();
            this.SuspendLayout();
            //
            // tabControlMain
            //
            this.tabControlMain.Controls.Add(this.tabPageMtk);
            this.tabControlMain.Controls.Add(this.tabPageSprd);
            this.tabControlMain.Controls.Add(this.tabPageQualcomm);
            this.tabControlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControlMain.Location = new System.Drawing.Point(0, 0);
            this.tabControlMain.Name = "tabControlMain";
            this.tabControlMain.SelectedIndex = 0;
            this.tabControlMain.Size = new System.Drawing.Size(800, 450);
            this.tabControlMain.TabIndex = 0;
            //
            // tabPageMtk
            //
            this.tabPageMtk.Controls.Add(this.txtLogMtk);
            this.tabPageMtk.Controls.Add(this.btnRemoveFrp);
            this.tabPageMtk.Controls.Add(this.btnRepairImei);
            this.tabPageMtk.Controls.Add(this.txtImei);
            this.tabPageMtk.Location = new System.Drawing.Point(4, 22);
            this.tabPageMtk.Name = "tabPageMtk";
            this.tabPageMtk.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageMtk.Size = new System.Drawing.Size(792, 424);
            this.tabPageMtk.TabIndex = 0;
            this.tabPageMtk.Text = "MTK";
            this.tabPageMtk.UseVisualStyleBackColor = true;
            //
            // tabPageSprd
            //
            this.tabPageSprd.Controls.Add(this.txtLogSprd);
            this.tabPageSprd.Controls.Add(this.btnReadInfoSprd);
            this.tabPageSprd.Controls.Add(this.lblStatus);
            this.tabPageSprd.Controls.Add(this.btnTestAsync);
            this.tabPageSprd.Location = new System.Drawing.Point(4, 22);
            this.tabPageSprd.Name = "tabPageSprd";
            this.tabPageSprd.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageSprd.Size = new System.Drawing.Size(792, 424);
            this.tabPageSprd.TabIndex = 1;
            this.tabPageSprd.Text = "SPRD";
            this.tabPageSprd.UseVisualStyleBackColor = true;
            //
            // tabPageQualcomm
            //
            this.tabPageQualcomm.Location = new System.Drawing.Point(4, 22);
            this.tabPageQualcomm.Name = "tabPageQualcomm";
            this.tabPageQualcomm.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageQualcomm.Size = new System.Drawing.Size(792, 424);
            this.tabPageQualcomm.TabIndex = 2;
            this.tabPageQualcomm.Text = "Qualcomm";
            this.tabPageQualcomm.UseVisualStyleBackColor = true;
            //
            // btnTestAsync
            //
            this.btnTestAsync.Location = new System.Drawing.Point(8, 6);
            this.btnTestAsync.Name = "btnTestAsync";
            this.btnTestAsync.Size = new System.Drawing.Size(75, 23);
            this.btnTestAsync.TabIndex = 0;
            this.btnTestAsync.Text = "Test Async";
            this.btnTestAsync.UseVisualStyleBackColor = true;
            this.btnTestAsync.Click += new System.EventHandler(this.btnTestAsync_Click);
            //
            // lblStatus
            //
            this.lblStatus.AutoSize = true;
            this.lblStatus.Location = new System.Drawing.Point(89, 11);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(24, 13);
            this.lblStatus.TabIndex = 1;
            this.lblStatus.Text = "Idle";
            //
            // btnReadInfoSprd
            //
            this.btnReadInfoSprd.Location = new System.Drawing.Point(8, 35);
            this.btnReadInfoSprd.Name = "btnReadInfoSprd";
            this.btnReadInfoSprd.Size = new System.Drawing.Size(75, 23);
            this.btnReadInfoSprd.TabIndex = 2;
            this.btnReadInfoSprd.Text = "Read Info";
            this.btnReadInfoSprd.UseVisualStyleBackColor = true;
            this.btnReadInfoSprd.Click += new System.EventHandler(this.btnReadInfoSprd_Click);
            //
            // txtLogSprd
            //
            this.txtLogSprd.Location = new System.Drawing.Point(8, 64);
            this.txtLogSprd.Multiline = true;
            this.txtLogSprd.Name = "txtLogSprd";
            this.txtLogSprd.ReadOnly = true;
            this.txtLogSprd.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.txtLogSprd.Size = new System.Drawing.Size(776, 352);
            this.txtLogSprd.TabIndex = 3;
            //
            // txtImei
            //
            this.txtImei.Location = new System.Drawing.Point(8, 6);
            this.txtImei.Name = "txtImei";
            this.txtImei.Size = new System.Drawing.Size(150, 20);
            this.txtImei.TabIndex = 0;
            //
            // btnRepairImei
            //
            this.btnRepairImei.Location = new System.Drawing.Point(164, 4);
            this.btnRepairImei.Name = "btnRepairImei";
            this.btnRepairImei.Size = new System.Drawing.Size(75, 23);
            this.btnRepairImei.TabIndex = 1;
            this.btnRepairImei.Text = "Repair IMEI";
            this.btnRepairImei.UseVisualStyleBackColor = true;
            this.btnRepairImei.Click += new System.EventHandler(this.btnRepairImei_Click);
            //
            // btnRemoveFrp
            //
            this.btnRemoveFrp.Location = new System.Drawing.Point(8, 32);
            this.btnRemoveFrp.Name = "btnRemoveFrp";
            this.btnRemoveFrp.Size = new System.Drawing.Size(75, 23);
            this.btnRemoveFrp.TabIndex = 2;
            this.btnRemoveFrp.Text = "Remove FRP";
            this.btnRemoveFrp.UseVisualStyleBackColor = true;
            this.btnRemoveFrp.Click += new System.EventHandler(this.btnRemoveFrp_Click);
            //
            // txtLogMtk
            //
            this.txtLogMtk.Location = new System.Drawing.Point(8, 61);
            this.txtLogMtk.Multiline = true;
            this.txtLogMtk.Name = "txtLogMtk";
            this.txtLogMtk.ReadOnly = true;
            this.txtLogMtk.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.txtLogMtk.Size = new System.Drawing.Size(776, 357);
            this.txtLogMtk.TabIndex = 3;
            //
            // MainForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.tabControlMain);
            this.Name = "MainForm";
            this.Text = "C# Mobile Tools";
            this.tabControlMain.ResumeLayout(false);
            this.tabPageMtk.ResumeLayout(false);
            this.tabPageMtk.PerformLayout();
            this.tabPageSprd.ResumeLayout(false);
            this.tabPageSprd.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.TabControl tabControlMain;
        private System.Windows.Forms.TabPage tabPageMtk;
        private System.Windows.Forms.TabPage tabPageSprd;
        private System.Windows.Forms.TabPage tabPageQualcomm;
        private System.Windows.Forms.Button btnTestAsync;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Button btnReadInfoSprd;
        private System.Windows.Forms.TextBox txtLogSprd;
        private System.Windows.Forms.TextBox txtImei;
        private System.Windows.Forms.Button btnRepairImei;
        private System.Windows.Forms.Button btnRemoveFrp;
        private System.Windows.Forms.TextBox txtLogMtk;
    }
}
