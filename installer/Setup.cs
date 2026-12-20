// SPDX-License-Identifier: LicenseRef-XCurveLab-NonCommercial-1.0
// Copyright (c) 2026 XCurveLab contributors. See LICENSE.
using System;
using System.IO;
using System.Windows.Forms;
using System.Reflection;
using System.Security.Cryptography;
using System.Diagnostics;
using System.Threading;
using Microsoft.Win32;
using System.Drawing;
using System.Runtime.InteropServices;

[assembly: AssemblyTitle("XCurveLab Offline Setup")]
[assembly: AssemblyVersion("0.9.2.0")]
class Setup
{
    static bool ru = System.Globalization.CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "ru";
    static string T(string en, string rus)
    {
        return ru ? rus : en;
    }

    static string Folder(Environment.SpecialFolder f)
    {
        return Environment.GetFolderPath(f);
    }

    static string Hash(Stream s)
    {
        using (var h = SHA256.Create())
            return BitConverter.ToString(h.ComputeHash(s)).Replace("-", "");
    }

    static void Extract(string folder, string name, string expected)
    {
        string path = Path.Combine(folder, name), temp = path + "." + Guid.NewGuid().ToString("N");
        using (var s = Assembly.GetExecutingAssembly().GetManifestResourceStream(name))
        {
            if (s == null)
                throw new IOException(name);
            using (var f = new FileStream(temp, FileMode.CreateNew, FileAccess.ReadWrite))
            {
                s.CopyTo(f);
                f.Position = 0;
                if (expected != null && Hash(f) != expected)
                    throw new InvalidDataException(name);
            }

            if (File.Exists(path))
                File.Replace(temp, path, null);
            else
                File.Move(temp, path);
        }
    }

    static void Link(string folder, string exe)
    {
        Directory.CreateDirectory(folder);
        dynamic shell = Activator.CreateInstance(Type.GetTypeFromProgID("WScript.Shell"));
        dynamic link = shell.CreateShortcut(Path.Combine(folder, "XCurveLab.lnk"));
        link.TargetPath = exe;
        link.WorkingDirectory = Path.GetDirectoryName(exe);
        link.IconLocation = exe + ",0";
        link.Save();
    }

    static bool Installed()
    {
        using (var key = Registry.LocalMachine.OpenSubKey(@"SYSTEM\CurrentControlSet\Services\ViGEmBus"))
            return key != null && File.Exists(Path.Combine(Environment.SystemDirectory, "drivers", "ViGEmBus.sys"));
    }

    static int Driver(bool test, string dir)
    {
        if (!test && Installed())
            return 0;
        string tmp = test ? dir : Directory.CreateDirectory(Path.Combine(Path.GetTempPath(), "XCurveLab-" + Guid.NewGuid().ToString("N"))).FullName;
        string path = Path.Combine(tmp, "ViGEmBus_1.22.0.exe");
        Extract(tmp, Path.GetFileName(path), "89220A7865076B342892F98865F3499FB7C4CFD673159E89D352C360FD014C6A");
        if (test)
            return 0;
        try
        {
            using (var locked = File.Open(path, FileMode.Open, FileAccess.Read, FileShare.Read))
            {
                if (Hash(locked) != "89220A7865076B342892F98865F3499FB7C4CFD673159E89D352C360FD014C6A")
                    throw new InvalidDataException();
                var info = new ProcessStartInfo(path, "/exenoui /qn /norestart")
                {
                    UseShellExecute = true,
                    Verb = "runas",
                    WorkingDirectory = tmp
                };
                using (var p = Process.Start(info))
                {
                    p.WaitForExit();
                    return p.ExitCode;
                }
            }
        }
        finally
        {
            try
            {
                File.Delete(path);
                Directory.Delete(tmp);
            }
            catch (IOException)
            {
            }
        }
    }

    [STAThread]
    static int Main(string[] args)
    {
        bool test = args.Length == 1 && args[0] == "--test";
        Application.EnableVisualStyles();
        bool first;
        using (var gate = new Mutex(true, @"Local\XCurveLabOfflineSetup", out first))
        {
            if (!first)
                return 1;
            try
            {
                string dir = test ? Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "verification") : Path.Combine(Folder(Environment.SpecialFolder.LocalApplicationData), "Programs", "XCurveLab");
                string exe = Path.Combine(dir, "XCurveLab.exe");
                if (!test && Process.GetProcessesByName("XCurveLab").Length > 0)
                    throw new Exception(T("Close XCurveLab and run setup again.", "Закройте XCurveLab и повторите установку."));
                Directory.CreateDirectory(dir);
                Extract(dir, "ViGEmClient.dll", "2BF0CB1D809039573C922737D298A1653D4DBC61408060FF45A9BCFDE82E97D2");
                Extract(dir, "XCurveLab.exe", "__APP_SHA256__");
                Extract(dir, "README.txt", null);
                Extract(dir, "LICENSE.txt", null);
                Extract(dir, "THIRD_PARTY_NOTICES.txt", null);
                if (test)
                {
                    Driver(true, dir);
                    Link(dir, exe);
                    using (var p = Process.Start(new ProcessStartInfo(exe, "test") { WorkingDirectory = dir, UseShellExecute = false, CreateNoWindow = true }))
                    {
                        p.WaitForExit();
                        return p.ExitCode;
                    }
                }

                foreach (var folder in new[]
                {
                    Environment.SpecialFolder.DesktopDirectory,
                    Environment.SpecialFolder.Programs
                }

                )
                {
                    try
                    {
                        Link(Folder(folder), exe);
                    }
                    catch (Exception e)
                    {
                        MessageBox.Show(e.Message, "XCurveLab - Shortcut");
                    }
                }

                string msg = null;
                try
                {
                    if (Installed() || MessageBox.Show(T("Game mode needs ViGEmBus 1.22.0, a retired system driver. Install it now? Choose No to use preview only.", "Игровой режим требует системный драйвер ViGEmBus 1.22.0. Поддержка драйвера прекращена. Установить его сейчас? «Нет» оставит режим просмотра."), "XCurveLab", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
                    {
                        int code = Driver(false, dir);
                        if (code == 3010 || code == 1641)
                            msg = T("Restart Windows to finish driver setup.", "Для завершения установки драйвера перезагрузите Windows.");
                        else if (code != 0 || !Installed())
                            msg = T("Check ViGEmBus installation. Code ", "Проверьте установку ViGEmBus. Код ") + code;
                    }
                }
                catch (Exception e)
                {
                    msg = e.Message;
                }

                if (msg != null)
                    MessageBox.Show(T("XCurveLab installed. Game mode requires ViGEmBus.\n", "XCurveLab установлен. Для игрового режима нужен ViGEmBus.\n") + msg, "XCurveLab", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Process.Start(new ProcessStartInfo(exe) { WorkingDirectory = dir, UseShellExecute = false });
                return 0;
            }
            catch (Exception e)
            {
                if (test)
                    Console.Error.WriteLine(e);
                else
                    MessageBox.Show(e.Message, "XCurveLab Setup", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return 2;
            }
        }
    }
}
