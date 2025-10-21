using System.Diagnostics;
using IOFile = System.IO.File;
using IWshRuntimeLibrary;

namespace openBrowserApps
{
	/// <summary>
	/// Handles the actual creation of the launcher executable
	/// and (optionally) a desktop shortcut.
	/// </summary>
	public static class ExecutableGenerator
	{
		/// <summary>
		/// Creates a temporary C# project, fills it with a launcher Program.cs,
		/// runs `dotnet publish` to compile it, and moves the EXE to outputDir.
		/// </summary>
		/// <param name="exeName">Name of the generated EXE.</param>
		/// <param name="programs">List of program paths to run.</param>
		/// <param name="websites">List of websites to open.</param>
		/// <param name="outputDir">Target directory for the EXE.</param>
		/// <param name="saveLog">Whether to save the publish log to file.</param>
		/// <returns>Full path of the final generated EXE.</returns>
		public static string GenerateExecutable(
			string exeName,
			string[] programs,
			string[] websites,
			string outputDir,
			bool saveLog = true)
		{
			// Temp workspace
			string tempDir = Path.Combine(Path.GetTempPath(), "LauncherGen_" + Guid.NewGuid().ToString("N"));
			Directory.CreateDirectory(tempDir);

			string projectFile = Path.Combine(tempDir, "Launcher.csproj");
			string programFile = Path.Combine(tempDir, "Program.cs");

			try
			{
				// Minimal project file targeting .NET 8
				IOFile.WriteAllText(projectFile, @"
<Project Sdk=""Microsoft.NET.Sdk"">
  <PropertyGroup>
    <OutputType>Exe</OutputType>
    <TargetFramework>net8.0</TargetFramework>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
  </PropertyGroup>
</Project>
");

				// Generate Program.cs dynamically
				var code = new System.Text.StringBuilder();
				code.AppendLine("using System;");
				code.AppendLine("using System.Diagnostics;");
				code.AppendLine("class Program");
				code.AppendLine("{");
				code.AppendLine("    static void Main()");
				code.AppendLine("    {");

				// Add website launching
				foreach (string url in websites)
				{
					code.AppendLine($"        try {{ Process.Start(new ProcessStartInfo(\"{url}\") {{ UseShellExecute = true }}); }}");
					code.AppendLine("        catch (Exception ex) { Console.WriteLine(\"Failed: \" + ex.Message); }");
				}

				// Add program launching
				foreach (string prog in programs)
				{
					code.AppendLine($"        try {{ Process.Start(@\"{prog}\"); }}");
					code.AppendLine("        catch (Exception ex) { Console.WriteLine(\"Failed: \" + ex.Message); }");
				}

				code.AppendLine("    }");
				code.AppendLine("}");
				IOFile.WriteAllText(programFile, code.ToString());

				// Use dotnet CLI to compile the EXE
				var psi = new ProcessStartInfo("dotnet")
				{
					Arguments = $"publish \"{projectFile}\" -r win-x64 --self-contained true -c Release -o \"{outputDir}\"",
					RedirectStandardOutput = true,
					RedirectStandardError = true,
					UseShellExecute = false,
					CreateNoWindow = true
				};

				using var proc = Process.Start(psi);
				string output = proc.StandardOutput.ReadToEnd();
				string error = proc.StandardError.ReadToEnd();
				proc.WaitForExit();

				// Optionally write log
				if (saveLog)
				{
					IOFile.WriteAllText(Path.Combine(outputDir, "publish_log.txt"), output + error);
				}

				// Check success
				if (proc.ExitCode != 0)
				{
					throw new Exception("❌ dotnet publish failed:\n" + error);
				}

				// Rename final exe
				string publishedExe = Path.Combine(outputDir, "Launcher.exe");
				string finalExe = Path.Combine(outputDir, exeName + ".exe");

				if (IOFile.Exists(finalExe)) IOFile.Delete(finalExe);
				IOFile.Move(publishedExe, finalExe);

				return finalExe;
			}
			finally
			{
				// Always try to clean up temp files
				try { if (Directory.Exists(tempDir)) Directory.Delete(tempDir, true); }
				catch { /* ignored */ }
			}
		}

		/// <summary>
		/// Creates a Windows desktop shortcut (.lnk) pointing to the generated EXE.
		/// </summary>
		/// <param name="exeName">Name of the shortcut (same as exe name).</param>
		/// <param name="exePath">Path to the exe the shortcut should run.</param>
		public static void CreateDesktopShortcut(string exeName, string exePath)
		{
			string desktop = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
			string shortcutPath = Path.Combine(desktop, exeName + ".lnk");

			var shell = new WshShell();
			IWshShortcut shortcut = (IWshShortcut)shell.CreateShortcut(shortcutPath);
			shortcut.TargetPath = exePath;
			shortcut.WorkingDirectory = Path.GetDirectoryName(exePath);
			shortcut.IconLocation = exePath; // use exe’s own icon
			shortcut.Save();
		}
	}
}
