namespace openBrowserApps
{
	/// <summary>
	/// Main form that allows the user to build a custom launcher EXE
	/// with programs and websites, and optionally create a desktop shortcut.
	/// </summary>
	public partial class BootCreator : Form
	{
		public BootCreator()
		{
			InitializeComponent();

			// Ensure UI starts in a clean state
			progressBar.Visible = false;
			lblStatus.Text = "Ready.";
		}

		/// <summary>
		/// Updates the status label with a given message.
		/// </summary>
		private void ShowStatus(string message)
		{
			lblStatus.Text = message;
			lblStatus.Refresh(); // force update immediately
		}

		/// <summary>
		/// Removes the currently selected item from a ListBox (programs/websites).
		/// </summary>
		private void RemoveSelected(ListBox listBox)
		{
			if (listBox.SelectedItem != null)
				listBox.Items.Remove(listBox.SelectedItem);
		}

		/// <summary>
		/// Opens a file dialog to let the user select a program (EXE) to add.
		/// </summary>
		private void addProgram_Click(object sender, EventArgs e)
		{
			using OpenFileDialog dlg = new OpenFileDialog();
			dlg.Filter = "Executable files (*.exe)|*.exe|All files (*.*)|*.*";
			if (dlg.ShowDialog() == DialogResult.OK)
				listBoxPrograms.Items.Add(dlg.FileName);
		}

		/// <summary>
		/// Deletes the selected program from the list.
		/// </summary>
		private void deleteProgram_Click(object sender, EventArgs e) => RemoveSelected(listBoxPrograms);

		/// <summary>
		/// Adds a website URL from the input textbox into the list.
		/// If no protocol is present, it prepends https:// by default.
		/// </summary>
		private void AddUrlFromInput()
		{
			string url = websiteTextBox.Text.Trim();

			if (string.IsNullOrWhiteSpace(url))
				return;

			// Auto-fix missing http/https scheme
			if (!url.StartsWith("http://", StringComparison.OrdinalIgnoreCase) &&
				!url.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
			{
				url = "https://" + url;
			}

			listBoxWebsites.Items.Add(url);
			websiteTextBox.Clear();
		}

		/// <summary>
		/// Handles pressing Enter inside the website input textbox.
		/// Adds the URL instead of requiring a button click.
		/// </summary>
		private void websiteTextBox_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Enter)
			{
				AddUrlFromInput();
				e.SuppressKeyPress = true; // prevent ding sound
			}
		}

		/// <summary>
		/// Adds a website when the "Add" button is clicked.
		/// </summary>
		private void addWebsite_Click(object sender, EventArgs e) => AddUrlFromInput();

		/// <summary>
		/// Deletes the selected website from the list.
		/// </summary>
		private void deleteWebsite_Click(object sender, EventArgs e) => RemoveSelected(listBoxWebsites);

		/// <summary>
		/// Allows the user to replace a selected program with another file path.
		/// </summary>
		private void modifyProgram_Click(object sender, EventArgs e)
		{
			if (listBoxPrograms.SelectedItem != null)
			{
				using (OpenFileDialog openFileDialog = new OpenFileDialog())
				{
					openFileDialog.Filter = "Executable Files (*.exe)|*.exe";
					openFileDialog.Title = "Select a Program";

					if (openFileDialog.ShowDialog() == DialogResult.OK)
					{
						string filePath = openFileDialog.FileName;

						// Replace the selected item with the new full path
						int index = listBoxPrograms.SelectedIndex;
						listBoxPrograms.Items[index] = filePath;
					}
				}
			}
		}

		/// <summary>
		/// Allows the user to edit a website URL directly using an input box.
		/// </summary>
		private void modifyWebsite_Click(object sender, EventArgs e)
		{
			if (listBoxWebsites.SelectedItem != null)
			{
				string oldValue = listBoxWebsites.SelectedItem.ToString();
				string newValue = Microsoft.VisualBasic.Interaction.InputBox(
					"Modify Website URL:", "Edit Item", oldValue);

				if (!string.IsNullOrWhiteSpace(newValue))
				{
					int index = listBoxWebsites.SelectedIndex;
					listBoxWebsites.Items[index] = newValue;
				}
			}
		}

		/// <summary>
		/// Main "Generate EXE" button.
		/// Collects programs/websites, validates inputs,
		/// generates the executable, and optionally creates a desktop shortcut.
		/// </summary>
		private async void generateEXE_Click(object sender, EventArgs e)
		{
			// Ensure user named the exe
			if (string.IsNullOrWhiteSpace(exeName.Text))
			{
				MessageBox.Show("Please enter a name for the executable.");
				return;
			}

			// Collect items from listboxes
			string[] programs = listBoxPrograms.Items.Cast<string>().ToArray();
			string[] websites = listBoxWebsites.Items.Cast<string>().ToArray();

			// Ensure there’s something to launch
			if (programs.Length == 0 && websites.Length == 0)
			{
				MessageBox.Show("Please add at least one program or website.");
				return;
			}

			// Ask user where to save
			using var fbd = new FolderBrowserDialog();
			fbd.Description = "Select a folder to save the generated EXE";
			if (fbd.ShowDialog() != DialogResult.OK) return;

			// Each generation gets its own unique folder
			string outputDir = Path.Combine(fbd.SelectedPath, "GeneratedLauncher_" + Guid.NewGuid().ToString("N"));
			Directory.CreateDirectory(outputDir);

			try
			{
				progressBar.Visible = true;
				progressBar.Style = ProgressBarStyle.Marquee;
				ShowStatus("Generating executable...");

				string finalExe = null;

				// Run the generator on a background thread
				await Task.Run((Action)(() =>
				{
					finalExe = ExecutableGenerator.GenerateExecutable(
						exeName.Text.Trim(),
						programs,
						websites,
						outputDir
					);
				}));

				ShowStatus("Executable generated successfully!");

				// If user checked "Create Shortcut"
				if (chkCreateShortcut.Checked)
				{
					ExecutableGenerator.CreateDesktopShortcut(exeName.Text.Trim(), finalExe);
					ShowStatus("Shortcut created on Desktop.");
				}

				MessageBox.Show($"✅ Executable generated at:\n{finalExe}", "Success");
			}
			catch (Exception ex)
			{
				ShowStatus("Error during generation.");
				MessageBox.Show("❌ Error: " + ex.Message);
			}
			finally
			{
				progressBar.Visible = false;
				progressBar.Value = 0;
			}
		}
	}
}
