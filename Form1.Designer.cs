namespace FileReorderWindows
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
            this.rbRenameByModifiedTime = new System.Windows.Forms.RadioButton();
            this.btnGo = new System.Windows.Forms.Button();
            this.txtFileList = new System.Windows.Forms.TextBox();
            this.btnChooseDir = new System.Windows.Forms.Button();
            this.txtOutput = new System.Windows.Forms.TextBox();
            this.rbRenameByCreatedTime = new System.Windows.Forms.RadioButton();
            this.rbStripLeadingChars = new System.Windows.Forms.RadioButton();
            this.numericUpDownCharsToStrip = new System.Windows.Forms.NumericUpDown();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.rbReplaceChars = new System.Windows.Forms.RadioButton();
            this.lblReplaceWith = new System.Windows.Forms.Label();
            this.txtReplace1 = new System.Windows.Forms.TextBox();
            this.txtReplace2 = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownCharsToStrip)).BeginInit();
            this.SuspendLayout();
            // 
            // rbRenameByModifiedTime
            // 
            this.rbRenameByModifiedTime.AutoSize = true;
            this.rbRenameByModifiedTime.Checked = true;
            this.rbRenameByModifiedTime.Location = new System.Drawing.Point(12, 39);
            this.rbRenameByModifiedTime.Name = "rbRenameByModifiedTime";
            this.rbRenameByModifiedTime.Size = new System.Drawing.Size(234, 17);
            this.rbRenameByModifiedTime.TabIndex = 0;
            this.rbRenameByModifiedTime.TabStop = true;
            this.rbRenameByModifiedTime.Text = "Prefix filename with the date-time MODIFIED";
            this.rbRenameByModifiedTime.UseVisualStyleBackColor = true;
            // 
            // btnGo
            // 
            this.btnGo.Location = new System.Drawing.Point(97, 457);
            this.btnGo.Name = "btnGo";
            this.btnGo.Size = new System.Drawing.Size(75, 23);
            this.btnGo.TabIndex = 1;
            this.btnGo.Text = "Go";
            this.btnGo.UseVisualStyleBackColor = true;
            this.btnGo.Click += new System.EventHandler(this.btnGo_Click);
            // 
            // txtFileList
            // 
            this.txtFileList.Location = new System.Drawing.Point(12, 13);
            this.txtFileList.Name = "txtFileList";
            this.txtFileList.ReadOnly = true;
            this.txtFileList.Size = new System.Drawing.Size(234, 20);
            this.txtFileList.TabIndex = 2;
            // 
            // btnChooseDir
            // 
            this.btnChooseDir.Location = new System.Drawing.Point(252, 13);
            this.btnChooseDir.Name = "btnChooseDir";
            this.btnChooseDir.Size = new System.Drawing.Size(28, 23);
            this.btnChooseDir.TabIndex = 3;
            this.btnChooseDir.Text = "...";
            this.btnChooseDir.UseVisualStyleBackColor = true;
            this.btnChooseDir.Click += new System.EventHandler(this.btnChooseDir_Click);
            // 
            // txtOutput
            // 
            this.txtOutput.Location = new System.Drawing.Point(12, 149);
            this.txtOutput.Multiline = true;
            this.txtOutput.Name = "txtOutput";
            this.txtOutput.ReadOnly = true;
            this.txtOutput.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.txtOutput.Size = new System.Drawing.Size(268, 293);
            this.txtOutput.TabIndex = 4;
            this.txtOutput.WordWrap = false;
            // 
            // rbRenameByCreatedTime
            // 
            this.rbRenameByCreatedTime.AutoSize = true;
            this.rbRenameByCreatedTime.Location = new System.Drawing.Point(12, 62);
            this.rbRenameByCreatedTime.Name = "rbRenameByCreatedTime";
            this.rbRenameByCreatedTime.Size = new System.Drawing.Size(233, 17);
            this.rbRenameByCreatedTime.TabIndex = 5;
            this.rbRenameByCreatedTime.Text = "Prefix filename with the date-time CREATED";
            this.rbRenameByCreatedTime.UseVisualStyleBackColor = true;
            // 
            // rbStripLeadingChars
            // 
            this.rbStripLeadingChars.AutoSize = true;
            this.rbStripLeadingChars.Location = new System.Drawing.Point(12, 85);
            this.rbStripLeadingChars.Name = "rbStripLeadingChars";
            this.rbStripLeadingChars.Size = new System.Drawing.Size(175, 17);
            this.rbStripLeadingChars.TabIndex = 6;
            this.rbStripLeadingChars.Text = "Strip chars from start of filename";
            this.rbStripLeadingChars.UseVisualStyleBackColor = true;
            // 
            // numericUpDownCharsToStrip
            // 
            this.numericUpDownCharsToStrip.Location = new System.Drawing.Point(193, 85);
            this.numericUpDownCharsToStrip.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numericUpDownCharsToStrip.Name = "numericUpDownCharsToStrip";
            this.numericUpDownCharsToStrip.Size = new System.Drawing.Size(58, 20);
            this.numericUpDownCharsToStrip.TabIndex = 7;
            this.numericUpDownCharsToStrip.Value = new decimal(new int[] {
            15,
            0,
            0,
            0});
            // 
            // openFileDialog1
            // 
            this.openFileDialog1.AddExtension = false;
            this.openFileDialog1.FileName = "openFileDialog1";
            this.openFileDialog1.Multiselect = true;
            this.openFileDialog1.ReadOnlyChecked = true;
            this.openFileDialog1.SupportMultiDottedExtensions = true;
            // 
            // rbReplaceChars
            // 
            this.rbReplaceChars.AutoSize = true;
            this.rbReplaceChars.Location = new System.Drawing.Point(12, 108);
            this.rbReplaceChars.Name = "rbReplaceChars";
            this.rbReplaceChars.Size = new System.Drawing.Size(65, 17);
            this.rbReplaceChars.TabIndex = 8;
            this.rbReplaceChars.Text = "Replace";
            this.rbReplaceChars.UseVisualStyleBackColor = true;
            // 
            // lblReplaceWith
            // 
            this.lblReplaceWith.AutoSize = true;
            this.lblReplaceWith.Location = new System.Drawing.Point(161, 110);
            this.lblReplaceWith.Name = "lblReplaceWith";
            this.lblReplaceWith.Size = new System.Drawing.Size(26, 13);
            this.lblReplaceWith.TabIndex = 9;
            this.lblReplaceWith.Text = "with";
            // 
            // txtReplace1
            // 
            this.txtReplace1.Location = new System.Drawing.Point(83, 105);
            this.txtReplace1.Name = "txtReplace1";
            this.txtReplace1.Size = new System.Drawing.Size(72, 20);
            this.txtReplace1.TabIndex = 10;
            // 
            // txtReplace2
            // 
            this.txtReplace2.Location = new System.Drawing.Point(193, 107);
            this.txtReplace2.Name = "txtReplace2";
            this.txtReplace2.Size = new System.Drawing.Size(86, 20);
            this.txtReplace2.TabIndex = 11;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(291, 492);
            this.Controls.Add(this.txtReplace2);
            this.Controls.Add(this.txtReplace1);
            this.Controls.Add(this.lblReplaceWith);
            this.Controls.Add(this.rbReplaceChars);
            this.Controls.Add(this.numericUpDownCharsToStrip);
            this.Controls.Add(this.rbStripLeadingChars);
            this.Controls.Add(this.rbRenameByCreatedTime);
            this.Controls.Add(this.txtOutput);
            this.Controls.Add(this.btnChooseDir);
            this.Controls.Add(this.txtFileList);
            this.Controls.Add(this.btnGo);
            this.Controls.Add(this.rbRenameByModifiedTime);
            this.Name = "Form1";
            this.Text = "File ReOrderer";
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownCharsToStrip)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

		}

		#endregion

		private System.Windows.Forms.RadioButton rbRenameByModifiedTime;
		private System.Windows.Forms.Button btnGo;
		private System.Windows.Forms.TextBox txtFileList;
		private System.Windows.Forms.Button btnChooseDir;
		private System.Windows.Forms.TextBox txtOutput;
		private System.Windows.Forms.RadioButton rbRenameByCreatedTime;
		private System.Windows.Forms.RadioButton rbStripLeadingChars;
		private System.Windows.Forms.NumericUpDown numericUpDownCharsToStrip;
		private System.Windows.Forms.OpenFileDialog openFileDialog1;
        private System.Windows.Forms.RadioButton rbReplaceChars;
        private System.Windows.Forms.Label lblReplaceWith;
        private System.Windows.Forms.TextBox txtReplace1;
        private System.Windows.Forms.TextBox txtReplace2;
	}
}

