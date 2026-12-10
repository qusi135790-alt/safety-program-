using System;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Windows.Forms;
class SafetyProgramLauncher {
 [STAThread] static void Main() {
  string app = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "SafetyProgramPLUS");
  Directory.CreateDirectory(app);
  string page = Path.Combine(app, "Safety Program PLUS.html");
  using (Stream input = Assembly.GetExecutingAssembly().GetManifestResourceStream("SafetyPage"))
  using (FileStream output = new FileStream(page, FileMode.Create, FileAccess.Write)) input.CopyTo(output);
  string[] edges = { Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86), "Microsoft\\Edge\\Application\\msedge.exe"), Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), "Microsoft\\Edge\\Application\\msedge.exe") };
  string edge = Array.Find(edges, File.Exists);
  if (edge != null) Process.Start(edge, "--app=\"" + page + "\""); else Process.Start(new ProcessStartInfo(page) { UseShellExecute = true });
 }
}
