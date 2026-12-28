using System;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Windows.Forms;

class SafetyProgramLauncher {
 const string RawBase = "https://raw.githubusercontent.com/qusi135790-alt/safety-program-/main";
 const string BuiltInVersion = "2.1.0";

 static string AppDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "SafetyProgramPLUS");
 static string Page = Path.Combine(AppDir, "Safety Program PLUS.html");
 static string VerFile = Path.Combine(AppDir, "installed.version");

 [STAThread] static void Main() {
  Directory.CreateDirectory(AppDir);
  try { ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072; } catch (Exception) { }

  // First run (or after a reinstall of a newer exe): put the built-in page in place.
  string installed = File.Exists(VerFile) ? File.ReadAllText(VerFile).Trim() : "";
  if (!File.Exists(Page) || Compare(BuiltInVersion, installed) > 0) {
   ExtractBuiltIn();
   File.WriteAllText(VerFile, BuiltInVersion);
   installed = BuiltInVersion;
  }

  // If GitHub has a newer version, download it BEFORE opening the page.
  try {
   using (WebClient wc = new WebClient()) {
    wc.Encoding = System.Text.Encoding.UTF8;
    wc.Headers[HttpRequestHeader.CacheControl] = "no-cache";
    string json = wc.DownloadString(RawBase + "/version.json?t=" + DateTime.UtcNow.Ticks);
    Match m = Regex.Match(json, "\"version\"\\s*:\\s*\"([0-9.]+)\"");
    if (m.Success && Compare(m.Groups[1].Value, installed) > 0) {
     string tmp = Page + ".new";
     wc.DownloadFile(RawBase + "/Safety%20Program%20PLUS.html?t=" + DateTime.UtcNow.Ticks, tmp);
     if (new FileInfo(tmp).Length > 100000) {
      File.Copy(tmp, Page, true);
      File.WriteAllText(VerFile, m.Groups[1].Value);
     }
     File.Delete(tmp);
    }
   }
  } catch (Exception) { /* no internet or GitHub down: open the current version */ }

  OpenPage();
 }

 static int Compare(string a, string b) {
  string[] x = (a ?? "").Split('.'), y = (b ?? "").Split('.');
  for (int i = 0; i < 3; i++) {
   int p = 0, q = 0;
   if (i < x.Length) int.TryParse(x[i], out p);
   if (i < y.Length) int.TryParse(y[i], out q);
   if (p != q) return p - q;
  }
  return 0;
 }

 static void ExtractBuiltIn() {
  using (Stream input = Assembly.GetExecutingAssembly().GetManifestResourceStream("SafetyPage"))
  using (FileStream output = new FileStream(Page, FileMode.Create, FileAccess.Write)) input.CopyTo(output);
 }

 static void OpenPage() {
  string[] edges = {
   Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86), "Microsoft\\Edge\\Application\\msedge.exe"),
   Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), "Microsoft\\Edge\\Application\\msedge.exe") };
  string edge = Array.Find(edges, File.Exists);
  if (edge != null) Process.Start(edge, "--app=\"" + Page + "\"");
  else Process.Start(new ProcessStartInfo(Page) { UseShellExecute = true });
 }
}
