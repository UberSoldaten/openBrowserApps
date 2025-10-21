namespace openBrowserApps
{
    partial class BootCreator
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
		///  Required method for Designer support - do not modify
		///  the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{
			titleLabel = new Label();
			subtitle = new Label();
			generateEXE = new Button();
			listBoxPrograms = new ListBox();
			listBoxWebsites = new ListBox();
			addProgram = new Button();
			websiteTextBox = new TextBox();
			websiteLabel = new Label();
			addWebsite = new Button();
			deleteProgram = new Button();
			deleteWebsite = new Button();
			modifyWebsite = new Button();
			modifyProgram = new Button();
			exeName = new TextBox();
			progressBar = new ProgressBar();
			exeNameLabel = new Label();
			programGB = new GroupBox();
			websiteGB = new GroupBox();
			chkCreateShortcut = new CheckBox();
			lblStatus = new Label();
			programGB.SuspendLayout();
			websiteGB.SuspendLayout();
			SuspendLayout();
			// 
			// titleLabel
			// 
			titleLabel.Location = new Point(0, 0);
			titleLabel.Name = "titleLabel";
			titleLabel.Size = new Size(660, 546);
			titleLabel.TabIndex = 0;
			titleLabel.Text = "EXE Launcher Generator";
			// 
			// subtitle
			// 
			subtitle.Location = new Point(0, 0);
			subtitle.Name = "subtitle";
			subtitle.Size = new Size(100, 23);
			subtitle.TabIndex = 0;
			// 
			// generateEXE
			// 
			generateEXE.BackColor = Color.SteelBlue;
			generateEXE.FlatAppearance.BorderSize = 0;
			generateEXE.FlatAppearance.MouseDownBackColor = Color.RoyalBlue;
			generateEXE.FlatAppearance.MouseOverBackColor = Color.DodgerBlue;
			generateEXE.FlatStyle = FlatStyle.Flat;
			generateEXE.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
			generateEXE.ForeColor = Color.White;
			generateEXE.Location = new Point(270, 283);
			generateEXE.Name = "generateEXE";
			generateEXE.Size = new Size(200, 35);
			generateEXE.TabIndex = 0;
			generateEXE.Text = "Generate EXE";
			generateEXE.UseVisualStyleBackColor = false;
			generateEXE.Click += generateEXE_Click;
			// 
			// listBoxPrograms
			// 
			listBoxPrograms.BorderStyle = BorderStyle.FixedSingle;
			listBoxPrograms.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
			listBoxPrograms.FormattingEnabled = true;
			listBoxPrograms.HorizontalScrollbar = true;
			listBoxPrograms.ItemHeight = 17;
			listBoxPrograms.Location = new Point(15, 25);
			listBoxPrograms.Name = "listBoxPrograms";
			listBoxPrograms.Size = new Size(260, 104);
			listBoxPrograms.TabIndex = 1;
			// 
			// listBoxWebsites
			// 
			listBoxWebsites.BorderStyle = BorderStyle.FixedSingle;
			listBoxWebsites.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
			listBoxWebsites.FormattingEnabled = true;
			listBoxWebsites.HorizontalScrollbar = true;
			listBoxWebsites.ItemHeight = 17;
			listBoxWebsites.Location = new Point(15, 25);
			listBoxWebsites.Name = "listBoxWebsites";
			listBoxWebsites.Size = new Size(260, 87);
			listBoxWebsites.TabIndex = 2;
			// 
			// addProgram
			// 
			addProgram.BackColor = Color.SteelBlue;
			addProgram.FlatAppearance.BorderSize = 0;
			addProgram.FlatAppearance.MouseDownBackColor = Color.RoyalBlue;
			addProgram.FlatAppearance.MouseOverBackColor = Color.DodgerBlue;
			addProgram.FlatStyle = FlatStyle.Flat;
			addProgram.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
			addProgram.ForeColor = Color.White;
			addProgram.Location = new Point(15, 155);
			addProgram.Name = "addProgram";
			addProgram.Size = new Size(80, 30);
			addProgram.TabIndex = 3;
			addProgram.Text = "Add";
			addProgram.UseVisualStyleBackColor = false;
			addProgram.Click += addProgram_Click;
			// 
			// websiteTextBox
			// 
			websiteTextBox.BorderStyle = BorderStyle.FixedSingle;
			websiteTextBox.Font = new Font("Segoe UI", 9F);
			websiteTextBox.Location = new Point(15, 145);
			websiteTextBox.Name = "websiteTextBox";
			websiteTextBox.Size = new Size(170, 23);
			websiteTextBox.TabIndex = 4;
			websiteTextBox.KeyDown += websiteTextBox_KeyDown;
			// 
			// websiteLabel
			// 
			websiteLabel.AutoSize = true;
			websiteLabel.Font = new Font("Segoe UI", 9F);
			websiteLabel.ForeColor = Color.DimGray;
			websiteLabel.Location = new Point(15, 125);
			websiteLabel.Name = "websiteLabel";
			websiteLabel.Size = new Size(58, 15);
			websiteLabel.TabIndex = 5;
			websiteLabel.Text = "Enter URL";
			// 
			// addWebsite
			// 
			addWebsite.BackColor = Color.SteelBlue;
			addWebsite.FlatAppearance.BorderSize = 0;
			addWebsite.FlatAppearance.MouseDownBackColor = Color.RoyalBlue;
			addWebsite.FlatAppearance.MouseOverBackColor = Color.DodgerBlue;
			addWebsite.FlatStyle = FlatStyle.Flat;
			addWebsite.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
			addWebsite.ForeColor = Color.White;
			addWebsite.Location = new Point(15, 175);
			addWebsite.Name = "addWebsite";
			addWebsite.Size = new Size(80, 25);
			addWebsite.TabIndex = 6;
			addWebsite.Text = "Add";
			addWebsite.UseVisualStyleBackColor = false;
			addWebsite.Click += addWebsite_Click;
			// 
			// deleteProgram
			// 
			deleteProgram.BackColor = Color.SteelBlue;
			deleteProgram.FlatAppearance.BorderSize = 0;
			deleteProgram.FlatAppearance.MouseDownBackColor = Color.RoyalBlue;
			deleteProgram.FlatAppearance.MouseOverBackColor = Color.DodgerBlue;
			deleteProgram.FlatStyle = FlatStyle.Flat;
			deleteProgram.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
			deleteProgram.ForeColor = Color.White;
			deleteProgram.Location = new Point(105, 155);
			deleteProgram.Name = "deleteProgram";
			deleteProgram.Size = new Size(80, 30);
			deleteProgram.TabIndex = 7;
			deleteProgram.Text = "Delete";
			deleteProgram.UseVisualStyleBackColor = false;
			deleteProgram.Click += deleteProgram_Click;
			// 
			// deleteWebsite
			// 
			deleteWebsite.BackColor = Color.SteelBlue;
			deleteWebsite.FlatAppearance.BorderSize = 0;
			deleteWebsite.FlatAppearance.MouseDownBackColor = Color.RoyalBlue;
			deleteWebsite.FlatAppearance.MouseOverBackColor = Color.DodgerBlue;
			deleteWebsite.FlatStyle = FlatStyle.Flat;
			deleteWebsite.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
			deleteWebsite.ForeColor = Color.White;
			deleteWebsite.Location = new Point(101, 175);
			deleteWebsite.Name = "deleteWebsite";
			deleteWebsite.Size = new Size(80, 25);
			deleteWebsite.TabIndex = 8;
			deleteWebsite.Text = "Delete";
			deleteWebsite.UseVisualStyleBackColor = false;
			deleteWebsite.Click += deleteWebsite_Click;
			// 
			// modifyWebsite
			// 
			modifyWebsite.BackColor = Color.SteelBlue;
			modifyWebsite.FlatAppearance.BorderSize = 0;
			modifyWebsite.FlatAppearance.MouseDownBackColor = Color.RoyalBlue;
			modifyWebsite.FlatAppearance.MouseOverBackColor = Color.DodgerBlue;
			modifyWebsite.FlatStyle = FlatStyle.Flat;
			modifyWebsite.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
			modifyWebsite.ForeColor = Color.White;
			modifyWebsite.Location = new Point(187, 175);
			modifyWebsite.Name = "modifyWebsite";
			modifyWebsite.Size = new Size(80, 25);
			modifyWebsite.TabIndex = 9;
			modifyWebsite.Text = "Modify Selected Website";
			modifyWebsite.UseVisualStyleBackColor = false;
			modifyWebsite.Click += modifyWebsite_Click;
			// 
			// modifyProgram
			// 
			modifyProgram.BackColor = Color.SteelBlue;
			modifyProgram.FlatAppearance.BorderSize = 0;
			modifyProgram.FlatAppearance.MouseDownBackColor = Color.RoyalBlue;
			modifyProgram.FlatAppearance.MouseOverBackColor = Color.DodgerBlue;
			modifyProgram.FlatStyle = FlatStyle.Flat;
			modifyProgram.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
			modifyProgram.ForeColor = Color.White;
			modifyProgram.Location = new Point(195, 155);
			modifyProgram.Name = "modifyProgram";
			modifyProgram.Size = new Size(80, 30);
			modifyProgram.TabIndex = 10;
			modifyProgram.Text = "Modify";
			modifyProgram.UseVisualStyleBackColor = false;
			modifyProgram.Click += modifyProgram_Click;
			// 
			// exeName
			// 
			exeName.BorderStyle = BorderStyle.FixedSingle;
			exeName.Font = new Font("Segoe UI", 9F);
			exeName.Location = new Point(306, 250);
			exeName.Name = "exeName";
			exeName.Size = new Size(200, 23);
			exeName.TabIndex = 11;
			// 
			// progressBar
			// 
			progressBar.BackColor = Color.Gainsboro;
			progressBar.ForeColor = Color.SteelBlue;
			progressBar.Location = new Point(270, 328);
			progressBar.Name = "progressBar";
			progressBar.Size = new Size(200, 23);
			progressBar.Style = ProgressBarStyle.Continuous;
			progressBar.TabIndex = 12;
			progressBar.Visible = false;
			// 
			// exeNameLabel
			// 
			exeNameLabel.AutoSize = true;
			exeNameLabel.Font = new Font("Segoe UI", 9F);
			exeNameLabel.ForeColor = Color.DimGray;
			exeNameLabel.Location = new Point(200, 253);
			exeNameLabel.Name = "exeNameLabel";
			exeNameLabel.Size = new Size(89, 15);
			exeNameLabel.TabIndex = 13;
			exeNameLabel.Text = "Enter EXE name";
			// 
			// programGB
			// 
			programGB.Controls.Add(listBoxPrograms);
			programGB.Controls.Add(addProgram);
			programGB.Controls.Add(deleteProgram);
			programGB.Controls.Add(modifyProgram);
			programGB.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
			programGB.ForeColor = Color.DarkSlateGray;
			programGB.Location = new Point(20, 20);
			programGB.Name = "programGB";
			programGB.Size = new Size(300, 214);
			programGB.TabIndex = 14;
			programGB.TabStop = false;
			programGB.Text = "Programs";
			// 
			// websiteGB
			// 
			websiteGB.Controls.Add(listBoxWebsites);
			websiteGB.Controls.Add(websiteLabel);
			websiteGB.Controls.Add(websiteTextBox);
			websiteGB.Controls.Add(addWebsite);
			websiteGB.Controls.Add(deleteWebsite);
			websiteGB.Controls.Add(modifyWebsite);
			websiteGB.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
			websiteGB.ForeColor = Color.DarkSlateGray;
			websiteGB.Location = new Point(340, 20);
			websiteGB.Name = "websiteGB";
			websiteGB.Size = new Size(300, 214);
			websiteGB.TabIndex = 0;
			websiteGB.TabStop = false;
			websiteGB.Text = "Websites";
			// 
			// chkCreateShortcut
			// 
			chkCreateShortcut.AutoSize = true;
			chkCreateShortcut.Location = new Point(489, 291);
			chkCreateShortcut.Name = "chkCreateShortcut";
			chkCreateShortcut.Size = new Size(169, 21);
			chkCreateShortcut.TabIndex = 15;
			chkCreateShortcut.Text = "Create Desktop Shortcut";
			chkCreateShortcut.UseVisualStyleBackColor = true;
			// 
			// lblStatus
			// 
			lblStatus.AutoSize = true;
			lblStatus.Location = new Point(340, 354);
			lblStatus.Name = "lblStatus";
			lblStatus.Size = new Size(0, 17);
			lblStatus.TabIndex = 16;
			// 
			// BootCreator
			// 
			AutoScaleDimensions = new SizeF(7F, 17F);
			AutoScaleMode = AutoScaleMode.Font;
			BackColor = Color.WhiteSmoke;
			ClientSize = new Size(664, 403);
			Controls.Add(lblStatus);
			Controls.Add(chkCreateShortcut);
			Controls.Add(websiteGB);
			Controls.Add(programGB);
			Controls.Add(exeNameLabel);
			Controls.Add(progressBar);
			Controls.Add(exeName);
			Controls.Add(generateEXE);
			Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
			FormBorderStyle = FormBorderStyle.FixedDialog;
			MaximizeBox = false;
			Name = "BootCreator";
			StartPosition = FormStartPosition.CenterScreen;
			Text = "Launcher Generator";
			programGB.ResumeLayout(false);
			websiteGB.ResumeLayout(false);
			websiteGB.PerformLayout();
			ResumeLayout(false);
			PerformLayout();
		}

		#endregion

		private Button generateEXE;
		private ListBox listBoxPrograms;
		private ListBox listBoxWebsites;
		private Button addProgram;
		private TextBox websiteTextBox;
		private Label websiteLabel;
		private Button addWebsite;
		private Button deleteProgram;
		private Button deleteWebsite;
		private Button modifyWebsite;
		private Button modifyProgram;
		private TextBox exeName;
		private ProgressBar progressBar;
		private Label exeNameLabel;
		private Label titleLabel;
		private Label subtitle;
		private GroupBox programGB;
		private GroupBox websiteGB;
		private CheckBox chkCreateShortcut;
		private Label lblStatus;
	}
}
