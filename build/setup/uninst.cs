using System;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Windows;
using Microsoft.Win32;

internal static class Uninst
{
	private const string AppName = "影匣";
	private const string RegPath = @"Software\Microsoft\Windows\CurrentVersion\Uninstall\YingXia";

	[STAThread]
	private static void Main(string[] args)
	{
		bool silent = false;
		for (int i = 0; i < args.Length; i++)
		{
			if (args[i].Equals("/S", StringComparison.OrdinalIgnoreCase))
			{
				silent = true;
			}
		}
		string dir = AppDomain.CurrentDomain.BaseDirectory.TrimEnd(Path.DirectorySeparatorChar);
		if (!silent)
		{
			MessageBoxResult r = MessageBox.Show("确定卸载「" + AppName + "」吗？\n\n安装目录：" + dir + "\n\n注意：媒体库索引、缩略图缓存、设置和网页登录状态都保存在这个目录里，会一并删除；你自己下载到别处的视频文件不受影响。\n\n如需保留索引，请先取消，在软件「设置 → 数据」里导出 CSV 备份。", "卸载 " + AppName, MessageBoxButton.OKCancel, MessageBoxImage.Warning);
			if (r != MessageBoxResult.OK)
			{
				return;
			}
		}
		foreach (Process p in Process.GetProcessesByName(AppName))
		{
			try
			{
				if (string.Equals(Path.GetDirectoryName(p.MainModule.FileName), dir, StringComparison.OrdinalIgnoreCase))
				{
					p.Kill();
					p.WaitForExit(4000);
				}
			}
			catch
			{
			}
		}
		try
		{
			Registry.CurrentUser.DeleteSubKeyTree(RegPath, false);
		}
		catch
		{
		}
		try
		{
			Registry.CurrentUser.DeleteSubKeyTree(@"Software\Microsoft\Windows\CurrentVersion\Uninstall\VideoLibrary", false);
		}
		catch
		{
		}
		try
		{
			string deskLink = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), AppName + ".lnk");
			if (File.Exists(deskLink))
			{
				File.Delete(deskLink);
			}
		}
		catch
		{
		}
		try
		{
			string menuDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Programs), AppName);
			if (Directory.Exists(menuDir))
			{
				Directory.Delete(menuDir, true);
			}
		}
		catch
		{
		}
		string self = Assembly.GetExecutingAssembly().Location;
		try
		{
			foreach (string f in Directory.GetFiles(dir, "*", SearchOption.AllDirectories))
			{
				if (string.Equals(f, self, StringComparison.OrdinalIgnoreCase))
				{
					continue;
				}
				try
				{
					File.Delete(f);
				}
				catch
				{
				}
			}
		}
		catch
		{
		}
		try
		{
			ProcessStartInfo psi = new ProcessStartInfo("cmd.exe", "/c ping -n 4 127.0.0.1 >nul & for /L %i in (1,1,20) do @(rd /s /q \"" + dir + "\" 2>nul & if not exist \"" + dir + "\" exit /b)");
			psi.WindowStyle = ProcessWindowStyle.Hidden;
			psi.CreateNoWindow = true;
			psi.UseShellExecute = false;
			Process.Start(psi);
		}
		catch
		{
		}
		if (!silent)
		{
			MessageBox.Show("已经卸载。目录会在几秒后清空。", AppName);
		}
	}
}