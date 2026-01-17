using System;

namespace FiveMErrorLogger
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
            this.lstErrorLogs = new System.Windows.Forms.ListBox();
            this.btnStartLogging = new System.Windows.Forms.Button();
            this.lblStatus = new System.Windows.Forms.Label();
            this.btnStopLogging = new System.Windows.Forms.Button();
            this.cmbErrorSource = new System.Windows.Forms.ComboBox();
            this.lblErrorCount = new System.Windows.Forms.Label();
            this.btnSaveLogs = new System.Windows.Forms.Button();
            this.btnLoadLogs = new System.Windows.Forms.Button();
            this.btnOpenSummary = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lstErrorLogs
            // 
            this.lstErrorLogs.FormattingEnabled = true;
            this.lstErrorLogs.Location = new System.Drawing.Point(157, 219);
            this.lstErrorLogs.Name = "lstErrorLogs";
            this.lstErrorLogs.Size = new System.Drawing.Size(573, 121);
            this.lstErrorLogs.TabIndex = 0;
            // 
            // btnStartLogging
            // 
            this.btnStartLogging.Location = new System.Drawing.Point(157, 356);
            this.btnStartLogging.Name = "btnStartLogging";
            this.btnStartLogging.Size = new System.Drawing.Size(87, 23);
            this.btnStartLogging.TabIndex = 1;
            this.btnStartLogging.Text = "Start Logging";
            this.btnStartLogging.UseVisualStyleBackColor = true;
            this.btnStartLogging.Click += new System.EventHandler(this.btnStartLogging_Click);
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStatus.Location = new System.Drawing.Point(154, 190);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(90, 20);
            this.lblStatus.TabIndex = 2;
            this.lblStatus.Text = "Status: Idle";
            this.lblStatus.Click += new System.EventHandler(this.lblStatus_Click);
            // 
            // btnStopLogging
            // 
            this.btnStopLogging.Location = new System.Drawing.Point(250, 356);
            this.btnStopLogging.Name = "btnStopLogging";
            this.btnStopLogging.Size = new System.Drawing.Size(86, 23);
            this.btnStopLogging.TabIndex = 3;
            this.btnStopLogging.Text = "Stop Logging";
            this.btnStopLogging.UseVisualStyleBackColor = true;
            this.btnStopLogging.Click += new System.EventHandler(this.btnStopLogging_Click);
            // 
            // cmbErrorSource
            // 
            this.cmbErrorSource.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbErrorSource.FormattingEnabled = true;
            this.cmbErrorSource.Location = new System.Drawing.Point(609, 189);
            this.cmbErrorSource.Name = "cmbErrorSource";
            this.cmbErrorSource.Size = new System.Drawing.Size(121, 25);
            this.cmbErrorSource.TabIndex = 4;
            this.cmbErrorSource.Text = "Select";
            // 
            // lblErrorCount
            // 
            this.lblErrorCount.AutoSize = true;
            this.lblErrorCount.BackColor = System.Drawing.Color.Transparent;
            this.lblErrorCount.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblErrorCount.ForeColor = System.Drawing.Color.DarkBlue;
            this.lblErrorCount.Location = new System.Drawing.Point(491, 192);
            this.lblErrorCount.Name = "lblErrorCount";
            this.lblErrorCount.Size = new System.Drawing.Size(96, 19);
            this.lblErrorCount.TabIndex = 5;
            this.lblErrorCount.Text = "Error Count: 0";
            // 
            // btnSaveLogs
            // 
            this.btnSaveLogs.Location = new System.Drawing.Point(655, 356);
            this.btnSaveLogs.Name = "btnSaveLogs";
            this.btnSaveLogs.Size = new System.Drawing.Size(75, 23);
            this.btnSaveLogs.TabIndex = 6;
            this.btnSaveLogs.Text = "Save Logs";
            this.btnSaveLogs.UseVisualStyleBackColor = true;
            this.btnSaveLogs.Click += new System.EventHandler(this.btnSaveLogs_Click);
            // 
            // btnLoadLogs
            // 
            this.btnLoadLogs.Location = new System.Drawing.Point(574, 356);
            this.btnLoadLogs.Name = "btnLoadLogs";
            this.btnLoadLogs.Size = new System.Drawing.Size(75, 23);
            this.btnLoadLogs.TabIndex = 7;
            this.btnLoadLogs.Text = "Load Logs";
            this.btnLoadLogs.UseVisualStyleBackColor = true;
            this.btnLoadLogs.Click += new System.EventHandler(this.btnLoadLogs_Click);
            // 
            // btnOpenSummary
            // 
            this.btnOpenSummary.Location = new System.Drawing.Point(481, 356);
            this.btnOpenSummary.Name = "btnOpenSummary";
            this.btnOpenSummary.Size = new System.Drawing.Size(87, 23);
            this.btnOpenSummary.TabIndex = 8;
            this.btnOpenSummary.Text = "Open Summary";
            this.btnOpenSummary.UseVisualStyleBackColor = true;
            this.btnOpenSummary.Click += new System.EventHandler(this.btnOpenSummary_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnOpenSummary);
            this.Controls.Add(this.btnLoadLogs);
            this.Controls.Add(this.btnSaveLogs);
            this.Controls.Add(this.lblErrorCount);
            this.Controls.Add(this.cmbErrorSource);
            this.Controls.Add(this.btnStopLogging);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.btnStartLogging);
            this.Controls.Add(this.lstErrorLogs);
            this.Name = "Form1";
            this.Text = "FiveMErrorLogger";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private void lblStatus_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        #endregion

        private System.Windows.Forms.ListBox lstErrorLogs;
        private System.Windows.Forms.Button btnStartLogging;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Button btnStopLogging;
        private System.Windows.Forms.ComboBox cmbErrorSource;
        private System.Windows.Forms.Label lblErrorCount;
        private System.Windows.Forms.Button btnSaveLogs;
        private System.Windows.Forms.Button btnLoadLogs;
        private System.Windows.Forms.Button btnOpenSummary;
    }
}

