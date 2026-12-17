using System;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Reflection;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using Microsoft.Win32;

internal static class Program
{
	private const string AppName = "影匣";
	private const string AppVer = "1.26";
	private const string RegPath = @"Software\Microsoft\Windows\CurrentVersion\Uninstall\YingXia";

	private static string DefDir = @"C:\Program Files\影匣";

	private static bool busy;
	private static bool done;

	[STAThread]
	private static void Main(string[] args)
	{
		bool silent = false;
		bool uninstall = false;
		for (int i = 0; i < args.Length; i++)
		{
			string a = args[i];
			if (a.Equals("/S", StringComparison.OrdinalIgnoreCase) || a.Equals("/silent", StringComparison.OrdinalIgnoreCase))
			{
				silent = true;
			}
			if (a.Equals("/uninstall", StringComparison.OrdinalIgnoreCase) || a.Equals("/u", StringComparison.OrdinalIgnoreCase))
			{
				uninstall = true;
			}
			if (a.StartsWith("/dir=", StringComparison.OrdinalIgnoreCase))
			{
				DefDir = a.Substring(5).Trim('"');
			}
		}
		if (uninstall)
		{
			DoUninstall(silent);
			return;
		}
		if (silent)
		{
			try
			{
				DoInstall(DefDir, true, true, null);
			}
			catch (Exception ex)
			{
				try
				{
					File.AppendAllText(Path.Combine(Path.GetTempPath(), "vl_setup.log"), DateTime.Now + " " + ex + "\r\n");
				}
				catch
				{
				}
				Environment.Exit(1);
			}
			Environment.Exit(0);
		}
		RunUi();
	}

	private static string ReadText(string resource)
	{
		using (Stream s = Assembly.GetExecutingAssembly().GetManifestResourceStream(resource))
		{
			if (s == null)
			{
				throw new Exception("缺少资源：" + resource);
			}
			using (StreamReader r = new StreamReader(s, System.Text.Encoding.UTF8))
			{
				return r.ReadToEnd();
			}
		}
	}

	private static void RunUi()
	{
		Application app = new Application();
		app.ShutdownMode = ShutdownMode.OnMainWindowClose;
		Window win = (Window)XamlReader.Parse(ReadText("setup.xaml"));
		win.Title = AppName + " 安装程序";

		FrameworkElement head = (FrameworkElement)win.FindName("head");
		head.MouseLeftButtonDown += delegate(object s, MouseButtonEventArgs e)
		{
			if (e.ButtonState == MouseButtonState.Pressed)
			{
				try
				{
					win.DragMove();
				}
				catch
				{
				}
			}
		};

		Button btnX = (Button)win.FindName("btnX");
		Button btnBrowse = (Button)win.FindName("btnBrowse");
		Button btnInstall = (Button)win.FindName("btnInstall");
		Button btnCancel = (Button)win.FindName("btnCancel");
		Button btnRun = (Button)win.FindName("btnRun");
		TextBox txtDir = (TextBox)win.FindName("txtDir");
		CheckBox chkDesk = (CheckBox)win.FindName("chkDesk");
		CheckBox chkMenu = (CheckBox)win.FindName("chkMenu");
		ProgressBar prog = (ProgressBar)win.FindName("prog");
		TextBlock lblProg = (TextBlock)win.FindName("lblProg");
		TextBlock lblState = (TextBlock)win.FindName("lblState");
		TextBlock lblVer = (TextBlock)win.FindName("lblVer");
		StackPanel progBox = (StackPanel)win.FindName("progBox");

		win.Title = "影匣 安装程序 v" + AppVer;
		lblVer.Text = "版本 v" + AppVer + "  ·  影匣";
		txtDir.Text = DefDir;

		btnX.Click += delegate
		{
			if (!busy)
			{
				win.Close();
			}
		};
		btnCancel.Click += delegate
		{
			if (!busy)
			{
				win.Close();
			}
		};
		btnBrowse.Click += delegate
		{
			using (System.Windows.Forms.FolderBrowserDialog dlg = new System.Windows.Forms.FolderBrowserDialog())
			{
				dlg.Description = "选择「影匣」的安装位置";
				dlg.SelectedPath = txtDir.Text;
				if (dlg.ShowDialog() == System.Windows.Forms.DialogResult.OK)
				{
					txtDir.Text = dlg.SelectedPath;
				}
			}
		};
		btnRun.Click += delegate
		{
			string tag = btnRun.Tag as string;
			if (!string.IsNullOrEmpty(tag))
			{
				try
				{
					Process.Start(Path.Combine(tag, AppName + ".exe"));
				}
				catch
				{
				}
			}
			win.Close();
		};
		btnInstall.Click += delegate
		{
			if (done)
			{
				win.Close();
				return;
			}
			string dir = txtDir.Text.Trim();
			if (dir.Length < 3)
			{
				MessageBox.Show("请先选择安装位置。", AppName);
				return;
			}
			try
			{
				Directory.CreateDirectory(dir);
			}
			catch (Exception ex)
			{
				MessageBox.Show("这个目录没法写入：\n" + ex.Message, AppName);
				return;
			}
			busy = true;
			btnInstall.IsEnabled = false;
			btnCancel.IsEnabled = false;
			btnBrowse.IsEnabled = false;
			txtDir.IsEnabled = false;
			chkDesk.IsEnabled = false;
			chkMenu.IsEnabled = false;
			progBox.Visibility = Visibility.Visible;
			prog.Value = 0.0;
			lblProg.Text = "准备中…";
			lblState.Text = "";

			bool desk = chkDesk.IsChecked == true;
			bool menu = chkMenu.IsChecked == true;
			ThreadPool.QueueUserWorkItem(delegate
			{
				string err = null;
				try
				{
					DoInstall(dir, desk, menu, delegate(double pct, string name)
					{
						win.Dispatcher.BeginInvoke(new Action(delegate
						{
							prog.Value = pct;
							lblProg.Text = name + "   " + ((int)(pct * 100.0)).ToString() + "%";
						}));
					});
				}
				catch (Exception ex)
				{
					err = ex.Message;
				}
				win.Dispatcher.BeginInvoke(new Action(delegate
				{
					busy = false;
					if (err != null)
					{
						lblProg.Text = "安装失败";
						lblState.Text = err;
						btnInstall.IsEnabled = true;
						btnCancel.IsEnabled = true;
						btnBrowse.IsEnabled = true;
						txtDir.IsEnabled = true;
						chkDesk.IsEnabled = true;
						chkMenu.IsEnabled = true;
						return;
					}
					done = true;
					prog.Value = 1.0;
					lblProg.Text = "安装完成";
					lblState.Text = "已装到 " + dir;
					btnInstall.Content = "完成";
					btnInstall.IsEnabled = true;
					btnCancel.Visibility = Visibility.Collapsed;
					btnRun.Tag = dir;
					btnRun.Visibility = Visibility.Visible;
				}));
			});
		};

		app.Run(win);
	}

	private static void DoInstall(string dir, bool desk, bool menu, Action<double, string> prog)
	{
		Directory.CreateDirectory(dir);
		string exe = Path.Combine(dir, AppName + ".exe");
		Assembly asm = Assembly.GetExecutingAssembly();
		using (Stream zs = asm.GetManifestResourceStream("payload.zip"))
		{
			if (zs == null)
			{
				throw new Exception("安装包损坏：缺少 payload");
			}
			using (ZipArchive zip = new ZipArchive(zs, ZipArchiveMode.Read))
			{
				long total = 0L;
				foreach (ZipArchiveEntry e0 in zip.Entries)
				{
					total += e0.Length;
				}
				long doneBytes = 0L;
				foreach (ZipArchiveEntry e in zip.Entries)
				{
					string rel = e.FullName.Replace('/', Path.DirectorySeparatorChar);
					if (rel.EndsWith(Path.DirectorySeparatorChar.ToString()))
					{
						continue;
					}
					string target = Path.Combine(dir, rel);
					if (string.Equals(rel, "app.exe", StringComparison.OrdinalIgnoreCase))
					{
						target = exe;
					}
					string sub = Path.GetDirectoryName(target);
					if (!string.IsNullOrEmpty(sub))
					{
						Directory.CreateDirectory(sub);
					}
					using (Stream src = e.Open())
					{
						using (FileStream dst = new FileStream(target, FileMode.Create, FileAccess.Write, FileShare.None, 1048576))
						{
							byte[] buf = new byte[1048576];
							int n;
							while ((n = src.Read(buf, 0, buf.Length)) > 0)
							{
								dst.Write(buf, 0, n);
								doneBytes += (long)n;
								if (prog != null)
								{
									prog(total > 0L ? ((double)doneBytes / (double)total) : 0.0, Path.GetFileName(target));
								}
							}
						}
					}
				}
			}
		}

		string un = Path.Combine(dir, "uninstall.exe");
		bool freed = false;
		try
		{
			using (Stream us = asm.GetManifestResourceStream("uninst.exe"))
			{
				if (us != null)
				{
					using (FileStream fo = new FileStream(un, FileMode.Create, FileAccess.Write, FileShare.None))
					{
						us.CopyTo(fo, 65536);
					}
					freed = true;
				}
			}
		}
		catch
		{
		}
		if (!freed)
		{
			try
			{
				string self = Assembly.GetExecutingAssembly().Location;
				if (!string.Equals(self, un, StringComparison.OrdinalIgnoreCase))
				{
					File.Copy(self, un, true);
				}
			}
			catch
			{
			}
		}

		try
		{
			string deskLink = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), AppName + ".lnk");
			if (desk)
			{
				MakeShortcut(deskLink, exe, dir);
			}
			else if (File.Exists(deskLink))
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
			if (menu)
			{
				Directory.CreateDirectory(menuDir);
				MakeShortcut(Path.Combine(menuDir, AppName + ".lnk"), exe, dir);
				MakeShortcut(Path.Combine(menuDir, "卸载 " + AppName + ".lnk"), Path.Combine(dir, "uninstall.exe"), dir);
			}
			else if (Directory.Exists(menuDir))
			{
				Directory.Delete(menuDir, true);
			}
		}
		catch
		{
		}

		try
		{
			using (RegistryKey k = Registry.CurrentUser.CreateSubKey(RegPath))
			{
				k.SetValue("DisplayName", AppName + "（本地视频播放库）");
				k.SetValue("DisplayVersion", AppVer);
				k.SetValue("Publisher", "影匣");
				k.SetValue("DisplayIcon", exe);
				k.SetValue("InstallLocation", dir);
				k.SetValue("UninstallString", "\"" + Path.Combine(dir, "uninstall.exe") + "\"");
				k.SetValue("NoModify", 1, RegistryValueKind.DWord);
				k.SetValue("NoRepair", 1, RegistryValueKind.DWord);
				try
				{
					long sz = 0L;
					foreach (string f in Directory.GetFiles(dir, "*", SearchOption.AllDirectories))
					{
						sz += new FileInfo(f).Length;
					}
					k.SetValue("EstimatedSize", (int)Math.Min((long)int.MaxValue, sz / 1024L), RegistryValueKind.DWord);
				}
				catch
				{
				}
			}
		}
		catch
		{
		}

		if (prog != null)
		{
			prog(1.0, "安装完成");
		}
	}

	private static void MakeShortcut(string linkPath, string target, string workDir)
	{
		Type shellType = Type.GetTypeFromProgID("WScript.Shell");
		object shell = Activator.CreateInstance(shellType);
		object sc = shellType.InvokeMember("CreateShortcut", BindingFlags.InvokeMethod, null, shell, new object[]
		{
			linkPath
		});
		Type scType = sc.GetType();
		scType.InvokeMember("TargetPath", BindingFlags.SetProperty, null, sc, new object[]
		{
			target
		});
		scType.InvokeMember("WorkingDirectory", BindingFlags.SetProperty, null, sc, new object[]
		{
			workDir
		});
		scType.InvokeMember("IconLocation", BindingFlags.SetProperty, null, sc, new object[]
		{
			target + ",0"
		});
		scType.InvokeMember("Description", BindingFlags.SetProperty, null, sc, new object[]
		{
			"本地 · 哔哩哔哩 · 抖音 · 浏览器多标签 · 内嵌播放"
		});
		scType.InvokeMember("Save", BindingFlags.InvokeMethod, null, sc, null);
	}

	private static void DoUninstall(bool silent)
	{
		string dir = AppDomain.CurrentDomain.BaseDirectory.TrimEnd(Path.DirectorySeparatorChar);
		if (!silent)
		{
			MessageBoxResult r = MessageBox.Show("确定卸载「" + AppName + "」吗？\n\n安装目录：" + dir + "\n\n注意：媒体库索引、缩略图缓存、设置和网页登录状态都保存在这个目录里，会一并删除；你自己下载到别处的视频文件不受影响。\n\n如需保留索引，请先取消，在软件「设置 → 数据」里导出 CSV 备份。", "卸载 " + AppName, MessageBoxButton.OKCancel, MessageBoxImage.Warning);
			if (r != MessageBoxResult.OK)
			{
				return;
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
			ProcessStartInfo psi = new ProcessStartInfo("cmd.exe", "/c ping -n 3 127.0.0.1 >nul & rd /s /q \"" + dir + "\"");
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