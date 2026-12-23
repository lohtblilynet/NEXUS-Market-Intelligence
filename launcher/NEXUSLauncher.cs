using System;
using System.Diagnostics;
using System.IO;
using System.Windows.Forms;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        string appDir = AppDomain.CurrentDomain.BaseDirectory;
        string entry = Path.Combine(appDir, "desktop_main.py");
        string pythonw = Path.Combine(appDir, ".venv", "Scripts", "pythonw.exe");
        string python = Path.Combine(appDir, ".venv", "Scripts", "python.exe");

        if (!File.Exists(entry))
        {
            MessageBox.Show(
                "Не найдена desktop_main.py.\n\nРасположите NEXUS.exe в основной папке NEXUS, рядом с desktop_main.py.",
                "NEXUS",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
            return;
        }

        if (!File.Exists(pythonw))
        {
            MessageBox.Show(
                "Не найдено виртуальное окружение NEXUS (.venv).\n\nОдин раз выполните setup_desktop.bat, затем запускайте NEXUS.exe.",
                "NEXUS",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
            return;
        }

        try
        {
            var start = new ProcessStartInfo
            {
                FileName = pythonw,
                Arguments = "\"" + entry + "\"",
                WorkingDirectory = appDir,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            string appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            start.EnvironmentVariables["NEXUS_HOME"] = Path.Combine(appData, "NEXUS");
            Directory.CreateDirectory(start.EnvironmentVariables["NEXUS_HOME"]);

            Process.Start(start);
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "Не удалось запустить NEXUS.\n\n" + ex.Message,
                "NEXUS",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }
}
