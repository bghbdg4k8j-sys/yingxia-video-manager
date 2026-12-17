using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.IO.Pipes;
using System.Reflection;
using System.Threading;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using Microsoft.VisualBasic.FileIO;
using Microsoft.Win32;

[assembly: CompilationRelaxations(8)]
[assembly: RuntimeCompatibility(WrapNonExceptionThrows = true)]
[assembly: AssemblyVersion("0.0.0.0")]
namespace VideoLib
{
using System.Net;
using System.Net.Sockets;

internal static class Program
{
		private static System.Reflection.Assembly ResolveWv2(object sender, ResolveEventArgs args)
	{
		try
		{
			string name = new AssemblyName(args.Name).Name;
			if (name != "Microsoft.Web.WebView2.Core" && name != "Microsoft.Web.WebView2.Wpf")
			{
				return null;
			}
			using Stream stream = System.Reflection.Assembly.GetExecutingAssembly().GetManifestResourceStream(name + ".dll");
			if (stream == null)
			{
				return null;
			}
			byte[] array = new byte[stream.Length];
			stream.Read(array, 0, array.Length);
			return System.Reflection.Assembly.Load(array);
		}
		catch
		{
			return null;
		}
	}

	[STAThread]
	private static void Main()
	{
		AppDomain.CurrentDomain.AssemblyResolve += ResolveWv2;
		AppDomain.CurrentDomain.UnhandledException += delegate(object s0, System.UnhandledExceptionEventArgs e0)
		{
			try
			{
				System.IO.File.WriteAllText(System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "err.log"), ((System.Exception)e0.ExceptionObject).ToString(), Encoding.UTF8);
			}
			catch
			{
			}
		};
		System.Windows.Application application = new System.Windows.Application();
		application.ShutdownMode = ShutdownMode.OnMainWindowClose;
		System.Windows.Application application2 = application;
		MainWindow mainWindow = new MainWindow();
		mainWindow.Window.Loaded += delegate
		{
			try
			{
				Native.FixMaximize(new System.Windows.Interop.WindowInteropHelper(mainWindow.Window).Handle);
			}
			catch
			{
			}
			mainWindow.OpenDouyinOnStart();
			string[] cargs = System.Environment.GetCommandLineArgs();
			if (cargs.Length > 1)
			{
				string cp = cargs[1];
				if (!string.IsNullOrEmpty(cp) && System.IO.File.Exists(cp))
				{
					try
					{
						System.Windows.Threading.DispatcherTimer cliT = new System.Windows.Threading.DispatcherTimer();
						cliT.Interval = System.TimeSpan.FromMilliseconds(1200.0);
						cliT.Tick += delegate
						{
							cliT.Stop();
							mainWindow.PreviewLocalPath(cp);
						};
						cliT.Start();
					}
					catch (System.Exception ce)
					{
						MainWindow.MpvLog("cli play err: " + ce.Message);
					}
				}
			}
		};
		application2.Run(mainWindow.Window);
	}
}

internal static class Loc
{
	public static string Lang = "zh";

	private static readonly Dictionary<string, string> En = new Dictionary<string, string>(StringComparer.Ordinal);

	static Loc()
	{
		Add("所有视频 · 一个窗口", "All videos in one window");
		Add("最小化", "Minimize");
		Add("最大化", "Maximize");
		Add("关闭", "Close");
		Add("设置", "Settings");
		Add("搜索文件名 / 拼音", "Search filename / pinyin");
		Add("哔哩哔哩", "Bilibili");
		Add("抖音", "Douyin");
		Add("浏览器", "Browser");
		Add("粘贴视频直链或网页链接，交给内置播放器", "Paste a direct video link or webpage URL; built-in player handles it");
		Add("打开链接", "Open link");
		Add("本地", "Local");
		Add("折叠/展开本地分类", "Collapse / expand local groups");
		Add("下载", "Downloads");
		Add("重复文件", "Duplicates");
		Add("收藏", "Favorites");
		Add("长视频", "Long videos");
		Add("大文件", "Large files");
		Add("最近播放", "Recently played");
		Add("今天改动过", "Changed today");
		Add("高分", "Top rated");
		Add("我的列表", "My lists");
		Add("新建一个列表", "Create a new list");
		Add("右键任意视频 →「移动到列表」", "Right-click any video → Move to list");
		Add("全部视频", "All videos");
		Add("标签", "Tags");
		Add("还没给视频打标签", "No tags yet");
		Add("扫描范围", "Scan folders");
		Add("自定义文件夹", "Custom folder");
		Add("选择文件夹", "Choose folder");
		Add("手动添加", "Add manually");
		Add("选择视频加入列表", "Pick a video to add");
		Add("入库条件", "Import rule");
		Add("≥ 1 分钟　或　≥ 40 MB", "≥ 1 min or ≥ 40 MB");
		Add("扫描条件", "Scan conditions");
		Add("时长 ≥", "Duration ≥");
		Add("分钟", "min");
		Add("大小 ≥", "Size ≥");
		Add("勾选的条件满足任一即入库", "Import if any checked condition matches");
		Add("自动追踪文件夹变化", "Watch folder changes automatically");
		Add("建立 / 刷新媒体库", "Build / Refresh library");
		Add("待扫描", "Waiting to scan");
		Add("粘贴视频链接", "Paste video link");
		Add("支持 B站 / 抖音网页链接（自动解析），以及 .m3u8 / .mp4 直链", "Supports Bilibili / Douyin links (auto-parsed) and .m3u8 / .mp4 direct links");
		Add("播放", "Play");
		Add("输入网址后回车", "Press Enter after entering URL");
		Add("前往", "Go");
		Add("收藏当前页", "Bookmark current page");
		Add("历史记录 / 收藏夹", "History / Bookmarks");
		Add("下载任务：进度 / 速度 / 暂停 / 取消", "Downloads: progress / speed / pause / cancel");
		Add("⤓ 下载本页视频", "⤓ Download this video");
		Add("把当前页面的视频下载到「下载」文件夹（B站 / 抖音）", "Download the current video to Downloads folder (Bilibili / Douyin)");
		Add("后退", "Back");
		Add("回到首页", "Home");
		Add("刷新", "Refresh");
		Add("新建标签", "New tab");
		Add("浏览历史", "History");
		Add("收藏夹", "Bookmarks");
		Add("清空", "Clear");
		Add("✕ 关闭", "✕ Close");
		Add("本地媒体库", "Local library");
		Add("⤓ 导出 CSV", "⤓ Export CSV");
		Add("▦ 图标视图", "▦ Icon view");
		Add("排序", "Sort");
		Add("按大小 ↓", "By size ↓");
		Add("按时长 ↓", "By duration ↓");
		Add("按修改时间 ↓", "By modified ↓");
		Add("按文件名 A→Z", "By name A→Z");
		Add("按播放历史 ↓", "By play history ↓");
		Add("按评分 ↓", "By rating ↓");
		Add("手动排序（拖动）", "Manual sort (drag)");
		Add("▥ 详情", "▥ Details");
		Add("展开/收起右侧详情栏", "Expand / collapse details panel");
		Add("☾ 深色", "☾ Dark");
		Add("🧹 清理重复", "🧹 Clean duplicates");
		Add("每组重复保留修改时间最新的一份，其余移到回收站", "Keep the newest copy of each duplicate; move the rest to Recycle Bin");
		Add("隐私列表", "Private list");
		Add("内容默认隐身。确认环境安全后再进入。", "Content hidden by default. Enter only when it's safe.");
		Add("进入这个列表", "Enter this list");
		Add("点开之后才显示条目，关掉窗口即恢复隐身", "Items appear only after entering; hiding resumes when closed.");
		Add("名称", "Name");
		Add("时长", "Duration");
		Add("大小", "Size");
		Add("修改", "Modified");
		Add("最近播放", "Last played");
		Add("路径", "Path");
		Add("⚡ 高清", "⚡ HD");
		Add("画质增强（ewa_lanczos 超分 + 锐化 + 去色带）", "Quality boost (ewa_lanczos upscale + sharpen + deband)");
		Add("静音（M）", "Mute (M)");
		Add("音量（上下键 / 滚轮）", "Volume (arrows / wheel)");
		Add("倍速（[ ] 调节）", "Speed ([ ])");
		Add("全屏（F）", "Fullscreen (F)");
		Add("媒体库为空", "Library is empty");
		Add("详情", "Details");
		Add("内嵌预览", "Built-in preview");
		Add("在文件夹中显示", "Show in folder");
		Add("复制完整路径", "Copy full path");
		Add("加入收藏", "Add to favorites");
		Add("评分", "Rating");
		Add("未评分", "Unrated");
		Add("标签（逗号分隔）", "Tags (comma-separated)");
		Add("备注", "Notes");
		Add("移到回收站", "Move to Recycle Bin");
		Add("未选择条目", "No item selected");
		Add("在左侧选一条视频，这里显示它的全部信息", "Select a video on the left to see its details here");
		Add("常规", "General");
		Add("关闭窗口时缩到托盘", "Minimize to tray on close");
		Add("勾上后点右上角关闭只是把窗口藏起来，程序继续在右下角托盘常驻，下载任务和网页登录都不断。双击托盘图标回到窗口，右键可以彻底退出。", "When enabled, closing hides the window; the app keeps running in the tray and downloads/web sessions continue. Double-click the tray icon to restore; right-click to exit.");
		Add("网页分区自动收起分区栏和工具条", "Auto-hide sidebar and toolbar in web views");
		Add("在哔哩哔哩、抖音、浏览器里看片时，左栏和顶部工具条自动收起，鼠标移到窗口左边缘或顶部才滑出来，移开 1 秒再收起。关掉就保持常显。", "In Bilibili/Douyin/Browser, the sidebar and toolbar hide automatically; move the pointer to the left edge or top to reveal, they hide again after 1s. Disable to keep them visible.");
		Add("外观", "Appearance");
		Add("主题", "Theme");
		Add("浅色", "Light");
		Add("深色", "Dark");
		Add("列表密度", "List density");
		Add("舒适", "Comfortable");
		Add("紧凑", "Compact");
		Add("列表中显示缩略图", "Show thumbnails in list");
		Add("关掉后列表更清爽，滚动也更省资源。", "Disabling makes the list cleaner and saves resources while scrolling.");
		Add("扫描与入库", "Scan & import");
		Add("时长筛选", "Duration filter");
		Add("大小筛选", "Size filter");
		Add("自动追踪文件夹变化", "Watch folder changes automatically");
		Add("两个条件勾选后满足任一即入库；改动条件后需要重新扫描才会生效。", "Import if any checked condition matches; rescan after changing conditions.");
		Add("播放", "Playback");
		Add("高清增强（超分 + 锐化 + 去色带）", "HD boost (upscale + sharpen + deband)");
		Add("用 GPU 做 ewa_lanczos 超分，4K 屏上低码率片源提升明显。", "GPU ewa_lanczos upscale; helps low-bitrate sources on 4K screens.");
		Add("播完自动播下一条", "Auto-play next after finish");
		Add("按当前筛选和排序往下走，播到末尾就停。", "Continues by current filter/sort; stops at the end.");
		Add("浏览器主页", "Browser home");
		Add("打开时显示", "Open with");
		Add("影匣主页", "YingXia home");
		Add("自定义地址（填了就用它，留空跟随上面的选择）", "Custom URL (if set, overrides the selection above)");
		Add("打开", "Open");
		Add("新标签页、点主页面按钮、地址栏空着回车，三处都按这里走。影匣主页是本地的，不联网；WeTab 是在线的，要登录和网络。", "Applies to new tabs, home button, and empty address-bar Enter. YingXia home is local/offline; WeTab is online and needs login/network.");
		Add("网页下载", "Web downloads");
		Add("保存位置", "Save location");
		Add("选择位置…", "Choose location…");
		Add("打开下载目录", "Open downloads folder");
		Add("浏览器里抓到的 m3u8 / mp4，在右下角面板点 ⤓ 就存到这里。", "m3u8 / mp4 grabbed in the browser are saved here when you tap ⤓ in the bottom-right panel.");
		Add("数据", "Data");
		Add("导出全部条目为 CSV", "Export all items to CSV");
		Add("导出当前列表为 m3u 播放列表", "Export current list to m3u");
		Add("打开数据目录（索引 / 缩略图 / 引擎）", "Open data folder (index / thumbnails / engine)");
		Add("清理缩略图缓存", "Clear thumbnail cache");
		Add("手机上看（同一 WiFi）", "Watch on phone (same WiFi)");
		Add("语言", "Language");
		Add("检查更新", "Check for updates");
		Add("已是最新版本", "You're on the latest version");
		Add("当前版本", "Current version");
		Add("语言已切换，重启程序后生效。", "Language changed. Restart the app to apply.");
		Add("发现新版本：", "New version: ");
		Add("检查更新失败，请稍后再试。", "Failed to check for updates. Please try again later.");
		Add("打开下载页", "Open download page");
		Add("下载并安装", "Download and install");
		Add("正在下载更新包，请稍候…", "Downloading update, please wait…");
		Add("下载完成，正在启动安装程序…", "Download complete, launching installer…");
		Add("更新包下载失败：", "Failed to download update: ");
		Add("是否打开网页下载页？", "Open the download page in your browser?");
		Add("是：下载并安装　否：打开网页下载页", "Yes: download & install　No: open download page");
		Add("影匣 1.25 版", "YingXia v1.29");
		Add("影匣", "YingXia");
		Add("应用", "Apply");
		Add("列表名称", "List name");
		Add("确定", "OK");
		Add("取消", "Cancel");
		Add("重命名列表", "Rename list");
		Add("批量重命名", "Batch rename");
		Add("未分组（全部视频）", "Ungrouped (all videos)");
		Add("★ 收藏", "★ Favorites");
		Add("≥ 10 分钟", "≥ 10 min");
		Add("看过的", "Watched");
		Add("今天改动", "Changed today");
		Add("★4 以上", "★4+");
		Add("✕ 清空筛选", "✕ Clear filters");
		Add("标签筛选：", "Tag filter:");
		Add("只看标了「", "Show only tagged “");
		Add("」的视频", "”");
		Add("☀ 浅色", "☀ Light");
		Add("▤ 列表视图", "▤ List view");
		Add("HLS 合集", "HLS bundle");
		Add("文件", "File");
		Add("HLS 切片", "HLS parts");
		Add("直连播放", "Direct play");
		Add("在线源 · 需联网", "Online source · needs network");
		Add("缺分片 · 可能播不了", "Missing parts · may not play");
		Add("视频", "Video");
		Add("是", "Yes");
		Add("不限，全部入库", "No limit; import everything");
		Add("已清理 ", "Cleaned up ");
		Add(" 个缩略图文件，滚动列表会自动重新生成。", " thumbnail files; they regenerate on scroll.");
		Add("关闭窗口只会缩到托盘；右键托盘图标可以彻底退出", "Closing only minimizes to tray; right-click the tray icon to exit.");
		Add("没找到 PotPlayer，请先安装它，或直接用「内嵌」。", "PotPlayer not found. Install it first, or use Built-in preview.");
		Add("已记下外部播放器。想看外放，用播放窗右上角「外部播放」按钮，双击一律内嵌。", "External player saved. For external playback use the 'External player' button top-right; double-click always embeds.");
		Add("选择网页视频的保存位置", "Choose where to save web videos");
		Add("已进入隐私列表，离开这个列表后自动重新隐身", "Entered private list. Hidden again after you leave.");
		Add("自动追踪已关闭", "Folder watch off");
		Add("手动排序：在表格里按住某一行上下拖动，松手即改顺序", "Manual sort: drag a row up or down; release to reorder.");
		Add("影匣还在后台", "YingXia is still running in the background");
		Add("双击托盘图标回到窗口，右键可以彻底退出。", "Double-click the tray icon to restore; right-click to exit.");
		Add("缩略图 ", "Thumbnails ");
		Add(" · 已扫完并存盘（thumbs 文件夹，下次秒开）", " · scanned and saved (thumbs folder; instant next time)");
		Add(" · 已扫 ", " · scanned ");
		Add(" 条，生成一张存一张，关掉也不丢", " items; saved one by one, kept after close");
		Add("只按时长筛，大小不参与", "Filter by duration only; size ignored");
		Add("只按大小筛，时长不参与", "Filter by size only; duration ignored");
		Add("两个都没勾 —— 至少选一个才能扫", "Neither is checked — check at least one to scan");
		Add("已上移一条", "Moved one up");
		Add("已下移一条", "Moved one down");
		Add("（手动排序下，Ctrl+↑ / Ctrl+↓ 可连续调）", "(In manual sort, Ctrl+↑ / Ctrl+↓ move continuously)");
		Add("顺序已调整（只在手动排序下有效）", "Order changed (only in manual sort)");
		Add("列表顺序已调整", "List order changed");
		Add("列表顺序已调整（拖动「我的列表」里的条目即可重排）", "List order changed (drag items under My Lists to reorder)");
		Add("新列表", "New list");
		Add("新建列表", "New list");
		Add("已经有同名列表了：“", "A list with this name already exists: “");
		Add("」，右键视频 →「移动到列表」就能往里放", "”; right-click a video → Move to list to add it.");
		Add("已新建列表「", "Created list “");
		Add("列表已改名为「", "List renamed to “");
		Add("」已取消隐私，内容重新回到全部视频", "” privacy removed; content back to all videos");
		Add("」已设为隐私列表：里面的视频不再出现在全部视频、筛选和搜索里", "” set private; its videos no longer appear in all videos, filters or search");
		Add("已删除列表「", "Deleted list “");
		Add("已移出列表：", "Removed from list:");
		Add("已移到「", "Moved to “");
		Add("已纳入下载库：", "Added to download library:");
		Add(" 个文件", " files");
		Add("选择要纳入列表的视频文件", "Pick video files to add to the list");
		Add("手动添加完成：新增 ", "Manual add done: added ");
		Add("，已存在 ", ", already exist ");
		Add(" 个非视频文件", " non-video files");
		Add("，跳过 ", ", skipped ");
		Add("选择要纳入媒体库的文件夹", "Pick folders to add to the library");
		Add("还没播放过", "Not played yet");
		Add("    ·    上次看到 ", "    ·    last seen at ");
		Add("，下次自动续播", ", resumes next time");
		Add("取消收藏", "Unfavorite");
		Add("删除整部（含分片）", "Delete whole bundle (incl. parts)");
		Add("已选 ", "Selected ");
		Add(" 条 · 右键批量移动 / 删除，Delete 直接删", " items · right-click to batch move/delete, Delete to remove directly");
		Add("移动到列表", "Move to list");
		Add("＋ 新建列表并移入…", "＋ New list and move…");
		Add("在文件夹", "In folder");
		Add("重命名", "Rename");
		Add("选择全部", "Select all");
		Add("批量", "Batch");
		Add("已复制 ", "Copied ");
		Add(" 条完整路径", " full paths");
		Add("已取消收藏 ", "Unfavorited ");
		Add("已收藏 ", "Favorited ");
		Add("新文件名（扩展名可留可不留）：", "New filename (extension optional):");
		Add("已重命名为 ", "Renamed to ");
		Add("（缩略图下次扫描刷新）", "(Thumbnails refresh on next scan)");
		Add("共 {0} 条待改名（{1} 条 HLS 自动跳过）。\n统一前缀（后面自动加 01、02…）：", "{0} items to rename ({1} HLS skipped automatically).\nCommon prefix (01, 02… appended):");
		Add("批量重命名完成：成功 {0} 条{1}　例：{2}", "Batch rename done: {0} succeeded{1}  e.g. {2}");
		Add("，失败 ", ", failed ");
		Add("列表播到末尾了", "Reached the end of the list");
		Add("自动连播 → ", "Auto-play next → ");
		Add("已截图 → shots\\", "Screenshot saved → shots\\");
		Add("已下载并入列表「", "Downloaded & added to list \u201c");
		Add("」：", "\u201d: ");
		Add("已经到这一栏的", "Reached the ");
		Add("最上面", "top");
		Add("最下面", "bottom");
		Add("了", "");
		Add("这条走的是系统播放内核，抓不到帧", "This uses the system player; frame capture unavailable");
		Add("已导出播放列表 ", "Exported playlist ");
		Add("拖的是文件夹，请用左下「选择文件夹」把它加进扫描范围", "You dropped a folder; use 'Choose folder' at bottom-left to add it to scan scope");
		Add("已加入媒体库：", "Added to library:");
		Add("拖入失败：", "Drop failed:");
		Add(" 条移到回收站，可释放约 ", " items to Recycle Bin, freeing about ");
		Add(" 组重复，每组保留修改时间最新的一份。\n\n将把 ", " duplicate groups, keeping the newest copy of each.\n\nWill move ");
		Add("。\n回收站里随时能还原。", ".\nYou can restore from the Recycle Bin anytime.");
		Add(" 条失败", " failed");
		Add(" 条重复", " duplicates");
		Add(" 条视频都移到回收站？", " videos to the Recycle Bin?");
		Add("把这 ", "Move these ");
		Add("已移入回收站 ", "Moved to Recycle Bin: ");
		Add(" 条失败（可能被占用）", " failed (may be in use)");
		Add("已保存这条的评分 / 标签 / 备注", "Saved rating / tags / notes for this item");
		Add(" 条 → ", " items → ");
		Add("已导出 ", "Exported ");
		Add("已从备份恢复索引：", "Index restored from backup:");
		Add("正在解析哔哩哔哩链接…", "Parsing Bilibili link…");
		Add("正在解析抖音链接…", "Parsing Douyin link…");
		Add("哔哩哔哩 · 解析中", "Bilibili · parsing");
		Add("抖音 · 解析中", "Douyin · parsing");
		Add(" 次）…", " times)…");
		Add("这个节点连不上，正在换一批节点重试（第 ", "Node unreachable, switching to another node (attempt ");
		Add("解析出的节点连不上（CDN 抽风），请再点一次链接按钮重试。", "Parsed nodes unreachable (CDN hiccup); tap the link button again to retry.");
		Add("解析失败", "Parse failed");
		Add("解析失败 · ", "Parse failed · ");
		Add("哔哩哔哩 · 在线播放", "Bilibili · online");
		Add("抖音 · 在线播放", "Douyin · online");
		Add("解析超时（40 秒），网络可能不通", "Parse timed out (40s); network may be unreachable");
		Add(" 条 · 双击任意一条即可打开", " items · double-click any to open");
		Add("历史记录", "History");
		Add("已加入收藏夹", "Added to bookmarks");
		Add("已取消收藏", "Removed from bookmarks");
		Add("抖音视频", "Douyin video");
		Add("已加入下载任务：", "Added to download queue:");
		Add("当前页没有可下载的视频，先打开 B站 / 抖音 的视频页再点", "No downloadable video on this page; open a Bilibili / Douyin video page first");
		Add("正在识别当前抖音视频…", "Recognizing current Douyin video…");
		Add("解析组件解压失败，检查目录是否可写", "Parser component failed to extract; check the folder is writable");
		Add("下载启动失败：", "Failed to start download:");
		Add("已下载：", "Downloaded:");
		Add("下载失败：", "Download failed:");
		Add("连接反复中断，已停止", "Connection dropped repeatedly; stopped");
		Add("aria2 下载未完成，可能是链接已过期，重新点一次下载", "aria2 download incomplete; the link may have expired, tap download again");
		Add("找不到 yt-dlp.exe", "yt-dlp.exe not found");
		Add("已取消", "Cancelled");
		Add("yt-dlp 没有产出文件", "yt-dlp produced no file");
		Add("网页模式    ·    历史 🕘 / 收藏 ☆ 在地址栏右边    ·    抓到的视频列在右下角，点一下交给内置播放器", "Web mode    ·    History 🕘 / Bookmarks ☆ next to the address bar    ·    grabbed videos appear bottom-right; tap to hand to built-in player");
		Add("正在启动内核…", "Starting engine…");
		Add("缺少 WebView2 运行组件", "WebView2 runtime missing");
		Add("内核启动失败：", "Engine failed to start:");
		Add("网页区需要 WebView2 运行库（装一下 Microsoft Edge WebView2 Runtime）", "The web area needs WebView2 Runtime (install Microsoft Edge WebView2 Runtime)");
		Add("」。往下滑一条再点", ". Scroll to the next item and tap again");
		Add("」，你在看的是「", "; you are viewing “");
		Add("没敢下：识别到的是「", "Not downloaded: recognized “");
		Add("没拿到抖音直链，稍等两秒再点一次", "No Douyin direct link yet; wait two seconds and tap again");
		Add("没认出当前视频：抖音播放器还没加载出来，等画面出现再点一次", "Current video not recognized; the Douyin player hasn't loaded yet, wait until the picture appears");
		Add("已交给内置播放器（网页留在后台）", "Handed to built-in player (web stays in background)");
		Add("已就绪", "Ready");
		Add("双击关闭这个标签，右键设为主页", "Double-click to close this tab; right-click to set as home");
		Add("新标签", "New tab");
		Add("这不是链接", "Not a link");
		Add("网络流 · ", "Network stream · ");
		Add("首次使用内嵌引擎，正在准备解码器…", "First use: preparing the built-in engine…");
		Add("内嵌引擎不可用，播不了网络流", "Built-in engine unavailable; cannot play network stream");
		Add("画面容器创建失败", "Failed to create video container");
		Add("画面容器超时", "Video container timed out");
		Add("网络流启动失败（地址失效或需要鉴权）", "Network stream failed to start (link expired or needs auth)");
		Add("打不开 · ", "Cannot open · ");
		Add("网络流播放中", "Playing network stream");
		Add("打不开：", "Cannot open:");
		Add("系统解码器放不了这个格式 —— 点右边「用 PotPlayer 播」", "System decoder can't play this format — tap 'Play in PotPlayer' on the right");
		Add("个文件夹", " folders");
		Add("自动追踪已开启，监控 ", "Folder watch on, monitoring ");
		Add("自动追踪：新增 ", "Watch: added ");
		Add("，移除 ", ", removed ");
		Add("首次使用内嵌引擎，正在准备解码器（约 120MB，一次就好）…", "First use: preparing the built-in engine (~120MB, once)…");
		Add("  ·  准备引擎…", "  ·  Preparing engine…");
		Add("内嵌引擎就绪", "Built-in engine ready");
		Add("内嵌引擎不可用，改用本地解密播放", "Built-in engine unavailable; falling back to local decryption");
		Add("内嵌引擎启动失败，改用本地解密播放", "Built-in engine failed to start; falling back to local decryption");
		Add("内嵌引擎播放中（mpv 内核）", "Playing in built-in engine (mpv core)");
		Add("正在解密合并分片（首次要几秒）…", "Decrypting and merging parts (a few seconds first time)…");
		Add("  ·  准备中…", "  ·  Preparing…");
		Add("HLS 合集已解密，可内嵌播放", "HLS bundle decrypted; can play inline");
		Add("分片解密失败", "Part decryption failed");
		Add(" —— 点右边用 PotPlayer 播", " — tap 'Play in PotPlayer' on the right");
		Add("解密失败：", "Decryption failed:");
		Add("密钥在网络上，本地解密不支持", "The key is online; local decryption is not supported");
		Add("播放列表里没有分片", "No parts in the playlist");
		Add("倍速 ", "Speed ");
		Add("⚡ 高清 开", "⚡ HD On");
		Add("高清 关", "HD Off");
		Add("⏮ 已到片头", "⏮ Beginning reached");
		Add("⏭ 已到片尾", "⏭ End reached");
		Add("没找到可播的 m3u8 / mp4。", "No playable m3u8 / mp4 found.");
		Add("8790-8799 端口都被占了。", "Ports 8790-8799 are all occupied.");
		Add("看过 ", "Watched ");
		Add(" 条", " items");
		Add(" 条已不在原处，已略过）", " items no longer at their location, skipped)");
		Add("\n扫描条件与上次不同，点上面按钮按新条件重筛（时长走缓存，不会重读）", "\nScan conditions differ from last time; tap the button above to rescan (duration cached, not reread)");
		Add("\n点上面按钮做增量刷新", "\nTap the button above for an incremental refresh");
		Add("已载入上次结果 ", "Loaded last results ");
		Add("  ·  剩 ", "  ·  left ");
		Add("⚡ 画质增强 已开启", "⚡ Quality boost On");
		Add("画质增强 已关闭", "Quality boost Off");
		Add(" 个", " items");
		Add("正在枚举目录… 已看 ", "Enumerating folders… seen ");
		Add("正在枚举目录…", "Enumerating folders…");
		Add(" 个目录，正在识别…", " folders, recognizing…");
		Add("已枚举 ", "Enumerated ");
		Add("识别中… 已看 ", "Recognizing… seen ");
		Add(" 个候选，正在核对时长…", " candidates, checking duration…");
		Add("共 ", "Total ");
		Add("核对时长 ", "Checking duration ");
		Add("（复用 ", "(reusing ");
		Add(" 条 · 共查 ", " items · checked ");
		Add("已停止（当前为已扫描部分）", "Stopped (scanned part only)");
		Add("已入库 ", "Imported ");
		Add("\n（HLS 分片合集，双击按整部片处理）", "\n(HLS bundle; double-click treats it as the whole file)");
		Add(" 条）", " items)");
		Add("{0} 个视频    ·    总时长 {1}    ·    共 {2}    ·    收藏 {3}    ·    库内合计 {4} 条{5}", "{0} videos    ·    total duration {1}    ·    {2} items    ·    favorites {3}    ·    {4} items in library{5}");
		Add("（隐私隐藏 ", "(hidden privately: ");
		Add("哔哩", "Bili");
		Add("显示主窗口", "Show main window");
		Add("退出影匣", "Exit YingXia");
		Add("重命名…", "Rename…");
		Add("取消隐私（内容回到全部视频）", "Unprivate (restore to all videos)");
		Add("设为隐私列表（从全部视频隐藏）", "Set as private list (hide from all videos)");
		Add("上移一位", "Move up");
		Add("下移一位", "Move down");
		Add("删除列表（视频不删）", "Delete list (keep videos)");
		Add("播放（从上次位置继续）", "Play (resume from last position)");
		Add("从头播放", "Play from start");
		Add("收藏 / 取消收藏", "Favorite / Unfavorite");
		Add("重命名…  F2", "Rename…  F2");
		Add("批量重命名…", "Batch rename…");
		Add("导出当前列表 CSV…", "Export current list as CSV…");
		Add("从索引备份恢复…", "Restore from index backup…");
		Add("选择全部（Ctrl+A）", "Select all (Ctrl+A)");
		Add("取消选择", "Deselect");
		Add("移到回收站  Delete", "Move to Recycle Bin  Delete");
		Add("移出列表", "Remove from list");
		Add("把这一页设为主页", "Set this page as home");
		Add("设为主页：影匣本地主页", "Home: YingXia local page");
		Add("设为主页：WeTab 在线", "Home: WeTab online");
		Add("复制这个地址", "Copy this address");
		Add("关闭这个标签", "Close this tab");
		Add("这个不太像视频链接。\n\n支持：B站 / 抖音网页链接（自动解析），以及 .m3u8 / .mp4 等直链。", "This doesn't look like a video link.\n\nSupports Bilibili / Douyin links (auto-parsed) and .m3u8 / .mp4 direct links.");
		Add("删除列表「", "Remove list “");
		Add("」？\n视频文件不会被删除，只是移出这个列表。", "”?\nThe video files are not deleted; they are only removed from this list.");
		Add("文件夹不存在：\n", "Folder does not exist:\n");
		Add("至少勾选一个磁盘，或选择一个文件夹。", "Check at least one drive or pick a folder.");
		Add("时长和大小两个条件都没勾。至少勾一个，不然没法筛。", "Neither duration nor size is checked. Check at least one to filter.");
		Add("时长阈值填个不小于 0 的数字。", "Enter a duration threshold of 0 or above.");
		Add("大小阈值填个不小于 0 的数字。", "Enter a size threshold of 0 or above.");
		Add("这个目录里找不到 .m3u8 播放清单，可能已被改动。\n\n", "No .m3u8 playlist found in this folder; it may have changed.\n\n");
		Add("没有能直接打开 .m3u8 的程序。装个 VLC（或 PotPlayer），把 .m3u8 关联给它，就能整部播放了。\n\n", "No app can open .m3u8 directly. Install VLC (or PotPlayer) and associate .m3u8 with it to play the whole file.\n\n");
		Add("没有能打开该格式的播放器：\n", "No player can open this format:\n");
		Add("HLS 分片合集的名称来自文件夹，改不了。", "An HLS bundle is named after its folder; it cannot be renamed.");
		Add("文件名里有不允许的字符。", "The filename contains invalid characters.");
		Add("同目录已有同名文件：\n", "A file with the same name already exists in this folder:\n");
		Add("重命名失败：\n", "Rename failed:\n");
		Add("先在列表里选上要改名的多条（按住 Ctrl 或 Shift 点选）。", "Select multiple items to rename in the list first (hold Ctrl or Shift to pick).");
		Add("选中的全是 HLS 分片合集，名称来自文件夹，改不了。", "All selected items are HLS bundles named after their folders; they cannot be renamed.");
		Add("前缀里含不允许的字符。", "The prefix contains invalid characters.");
		Add("将把 {0} 条改名为「{1}01」「{1}02」…，确定？", "Rename {0} items to “{1}01”, “{1}02”, …? Are you sure?");
		Add("当前列表是空的。", "The current list is empty.");
		Add("导出失败：\n", "Export failed:\n");
		Add("没有可清理的重复项。", "No duplicates to clean up.");
		Add("\n\n确定执行？", "\n\nAre you sure?");
		Add("清理重复文件", "Clean duplicates");
		Add(" 条没能移动，通常是被播放器或下载工具占用着。", " items could not be moved; they are likely in use by a player or downloader.");
		Add("\n\n回收站里可以还原。", "\n\nYou can restore them from the Recycle Bin.");
		Add("移入回收站", "Move to Recycle Bin");
		Add(" 条没能删除，通常是被播放器占用着。关掉播放器再试一次。", " items could not be deleted; they are likely in use by a player. Close the player and try again.");
		Add("当前列表是空的，没东西可导。", "The current list is empty; nothing to export.");
		Add("还没有索引备份（程序在第一次改写索引前会自动留一份 library.bak.tsv）。", "No index backup yet (the app saves a library.bak.tsv before rewriting the index for the first time).");
		Add("用上次启动时的索引备份覆盖当前索引？\n\n当前库里的收藏 / 评分 / 标签 / 备注都会回到备份那一刻的状态。", "Overwrite the current index with the backup from the last launch?\n\nFavorites, ratings, tags and notes will revert to the state at backup time.");
		Add("恢复索引", "Restore index");
		Add("恢复失败：\n", "Restore failed:\n");
		Add("这个链接要联网解析（B站 / 抖音），但解析组件解压失败。\n\n请确认目录可写：\n", "This link needs online parsing (Bilibili / Douyin), but the parser failed to extract.\n\nMake sure the folder is writable:\n");
		Add("这是个网页地址，只支持能解析的站点。\n\n目前支持：哔哩哔哩（b23.tv / bilibili.com）、抖音（v.douyin.com / douyin.com），以及直链 .m3u8 / .mp4 / .flv / .ts / .webm / .mkv / .mov。", "This is a webpage URL; only supported sites can be parsed.\n\nSupported: Bilibili (b23.tv / bilibili.com), Douyin (v.douyin.com / douyin.com), and direct links .m3u8 / .mp4 / .flv / .ts / .webm / .mkv / .mov.");
		Add("解析失败。\n\n", "Parsing failed.\n\n");
		Add("未知原因", "Unknown reason");
		Add("\n\n提示：B站 1080P 以上、抖音部分内容需要登录，可把浏览器 cookies 导出后放到引擎目录再用。", "\n\nTip: Bilibili above 1080P and some Douyin content require login. Export your browser cookies and place them in the engine folder.");
		Add("手机上看已关闭。", "Watch on phone is off.");
		Add("库里没有可播的 m3u8 / mp4，先抓几个网页视频再来。", "No playable m3u8 / mp4 in the library; grab some web videos first.");
		Add("手机上看", "Watch on phone");
		Add("服务没起来：", "Service failed to start: ");
		Add("没检测到局域网 IP —— 电脑先连上 WiFi 或网线。", "No LAN IP detected — connect the PC to WiFi or Ethernet first.");
		Add("已开启，手机和电脑连同一个 WiFi，Safari 打开：\n\n", "Enabled. Keep phone and PC on the same WiFi, then open in Safari:\n\n");
		Add("\n\n（地址已填在设置里，按 Ctrl+C 直接复制）\n共 ", "\n\n(the address is saved in Settings; press Ctrl+C to copy)\n");
		Add(" 个可播。\n第一次开如果有 Windows 防火墙弹窗，点「允许访问」。\n再点一次这个按钮就是关掉。", " playable files. If a Windows firewall prompt appears the first time, click “Allow access”. Tap this button again to turn it off.");
		Add("文件已不在原处：\n", "The file is no longer at its original location:\n");
		Add("这是 HLS 分片合集，删除会连同整个文件夹一起移入回收站：\n\n", "This is an HLS bundle; deleting it moves the whole folder to the Recycle Bin:\n\n");
		Add("把这条视频移到回收站？\n\n", "Move this video to the Recycle Bin?\n\n");
		Add("删除整部", "Delete whole bundle");
		Add("删除失败（可能正被占用）：\n", "Delete failed (may be in use):\n");
		Add("这个合集里没找到 .m3u8 播放列表：\n", "No .m3u8 playlist found in this bundle:\n");
		Add("\n\n先用 PotPlayer 播吧。", "\n\nUse PotPlayer to play it for now.");

		// ---- HTML 面板（下载 / 历史收藏 / 主页 / 手机看） ----
		Add("下载", "Downloads");
		Add("个进行中", " in progress");
		Add("进行中", "In progress");
		Add("已下载", "Downloaded");
		Add("打开目录", "Open folder");
		Add("全部暂停/继续", "Pause all / Resume");
		Add("已暂停", "Paused");
		Add("已完成", "Done");
		Add("失败", "Failed");
		Add("已取消", "Canceled");
		Add("等待", "Waiting");
		Add("已保存", "Saved");
		Add("下载失败", "Download failed");
		Add("已取消，临时文件已删", "Canceled, temp file removed");
		Add("未知", "Unknown");
		Add("连接中…", "Connecting…");
		Add("剩余", "left");
		Add("暂停", "Pause");
		Add("继续", "Resume");
		Add("取消", "Cancel");
		Add("打开", "Open");
		Add("开始", "Start");
		Add("删除", "Delete");
		Add("播放", "Play");
		Add("定位", "Reveal");
		Add("重新下载", "Retry");
		Add("确认删除", "Confirm delete");
		Add("还没有下载任务 · 在网页右下角点", "No downloads yet · Tap the ⤓ at bottom right");
		Add("还没有下载完成的文件 · 下完自动出现在这里", "No completed files · They appear here after download");
		Add("还没有下载完成的文件", "No completed files");
		Add("下完自动出现在这里", "Appears here after download");
		Add("还没有下载任务", "No downloads yet");
		Add("在网页右下角点", "Tap the ⤓ at bottom right");
		Add("这里还没有记录", "No records yet");
		Add("历史记录", "History");
		Add("搜索历史记录", "Search history");
		Add("历史", "History");
		Add("收藏夹", "Favorites");
		Add("搜索收藏", "Search favorites");
		Add("搜索，或输入网址直接打开（按 / 聚焦）", "Search, or type a URL to open (press /)");
		Add("搜索", "Search");
		Add("右键图标：当前页打开 / 新标签页打开 / 编辑主页 / 编辑图标 / 删除 · 拖动可排序 · 滚轮翻页", "Right-click icon: Open here / Open in new tab / Edit home / Edit icon / Delete · Drag to reorder · Scroll to page");
		Add("主页设置", "Home settings");
		Add("添加图标", "Add icon");
		Add("网址", "URL");
		Add("名称", "Name");
		Add("填了网址会自动填", "Auto-filled from URL");
		Add("在线图标", "Online icons");
		Add("纯色图标", "Solid color");
		Add("本地上传", "Upload local");
		Add("填个网址，我从网站里把图标抓出来，能用的都列这儿", "Enter a URL; icons will be fetched from the site");
		Add("或直接粘贴图标图片链接", "Or paste an icon image link");
		Add("重新抓", "Re-fetch");
		Add("选一张本地图片", "Choose a local image");
		Add("会压缩成 96px 存本机", "Compressed to 96px and saved locally");
		Add("完成", "Done");
		Add("图标大小", "Icon size");
		Add("小", "S");
		Add("中", "M");
		Add("大", "L");
		Add("每行数量", "Columns per row");
		Add("自动 = 按区域宽度排", "Auto = fit to width");
		Add("自动", "Auto");
		Add("图标区域宽度", "Icon area width");
		Add("图标形状", "Icon shape");
		Add("圆角", "Rounded");
		Add("圆形", "Circle");
		Add("方形", "Square");
		Add("图标底色", "Icon background");
		Add("白色", "White");
		Add("彩色", "Color");
		Add("透明", "Transparent");
		Add("显示图标名称", "Show icon names");
		Add("显示「添加」图标", "Show Add icon");
		Add("图标自动抓取网站图标", "Auto-fetch site icons");
		Add("联网抓 favicon，失败则用首字", "Fetch favicon online; fall back to first letter");
		Add("顶栏", "Top bar");
		Add("显示时钟", "Show clock");
		Add("12 小时制", "12-hour clock");
		Add("关闭为 24 小时制", "Off = 24-hour clock");
		Add("显示日期", "Show date");
		Add("显示搜索框", "Show search box");
		Add("行为", "Behavior");
		Add("点击打开方式", "Click open mode");
		Add("当前页", "Current tab");
		Add("新标签页", "New tab");
		Add("滚轮切换页面", "Scroll to switch pages");
		Add("一页放不下时用滚轮翻", "Scroll when more than one page");
		Add("壁纸", "Wallpaper");
		Add("自定义图片地址（填了就优先用它，留空用上面选的）", "Custom image URL (takes priority; leave blank to use selected above)");
		Add("数据", "Data");
		Add("备份 / 恢复", "Backup / Restore");
		Add("导出成文本，换机粘贴回来", "Export to text; paste back on another device");
		Add("导出", "Export");
		Add("导入", "Import");
		Add("把导出的内容粘到这里，点应用", "Paste exported content here, then Apply");
		Add("应用", "Apply");
		Add("恢复默认图标", "Restore default icons");
		Add("你加的和排序都会没", "Your additions and order will be lost");
		Add("恢复", "Restore");
		Add("关闭", "Close");
		Add("影匣 · 主页", "YingXia · Home");
		Add("当前页面打开", "Open here");
		Add("新标签页打开", "Open in new tab");
		Add("编辑主页", "Edit home");
		Add("编辑图标", "Edit icon");
		Add("搜索图标", "Search icon");
		Add("添加", "Add");
		Add("正在抓取…", "Fetching…");
		Add("这网站没给现成图标，切「纯色图标」或「本地上传」自己配一个", "No icon available; use Solid color or Upload local");
		Add("编辑：", "Edit: ");
		Add("图标", "Icons");
		Add("格式不对，检查一下粘贴的内容", "Invalid format; check the pasted content");
		Add("恢复成默认图标？你加的、排的顺序都会没。", "Restore default icons? Your additions and order will be lost.");
		Add("影匣 · 手机看", "YingXia · Mobile");
		Add(" 个 · 同一 WiFi", " items · Same WiFi");
		Add("影匣", "YingXia");
		Add("返回", "Back");
		Add("周日", "Sunday");
		Add("周一", "Monday");
		Add("周二", "Tuesday");
		Add("周三", "Wednesday");
		Add("周四", "Thursday");
		Add("周五", "Friday");
		Add("周六", "Saturday");
		Add(" 年 ", " / ");
		Add(" 月 ", " / ");
		Add(" 日 · ", ", ");
	}

	private static void Add(string zh, string en) { En[zh] = en; }

	public static string T(string zh)
	{
		if (Lang != "en" || string.IsNullOrEmpty(zh)) { return zh; }
		return En.TryGetValue(zh, out var en) ? en : zh;
	}

		public static string ApplyXaml(string xaml)
		{
			if (Lang != "en" || string.IsNullOrEmpty(xaml)) { return xaml; }
			var keys = new List<string>(En.Keys);
			keys.Sort((a, b) => b.Length.CompareTo(a.Length));
			foreach (string k in keys)
			{
				string v = En[k]
					.Replace("&", "&amp;")
					.Replace("<", "&lt;")
					.Replace(">", "&gt;")
					.Replace("\"", "&quot;");
				xaml = xaml.Replace(k, v);
			}
			return xaml;
		}

		public static string ApplyHtml(string html)
		{
			if (Lang != "en" || string.IsNullOrEmpty(html)) { return html; }
			var keys = new List<string>(En.Keys);
			keys.Sort((a, b) => b.Length.CompareTo(a.Length));
			foreach (string k in keys)
			{
				html = html.Replace(k, En[k]);
			}
			return html;
		}
}

internal static class Native
{
	[DllImport("ntdll.dll")]
	public static extern int NtSuspendProcess(IntPtr hProcess);

	[DllImport("ntdll.dll")]
	public static extern int NtResumeProcess(IntPtr hProcess);

	[StructLayout(LayoutKind.Sequential)]
	private struct PT
	{
		public int X;
		public int Y;
	}

	[StructLayout(LayoutKind.Sequential)]
	private struct MINMAXINFO
	{
		public PT ptReserved;
		public PT ptMaxSize;
		public PT ptMaxPosition;
		public PT ptMinTrackSize;
		public PT ptMaxTrackSize;
	}

	[StructLayout(LayoutKind.Sequential)]
	private struct RC
	{
		public int left;
		public int top;
		public int right;
		public int bottom;
	}

	[StructLayout(LayoutKind.Sequential)]
	private struct MONINFO
	{
		public int cbSize;
		public RC rcMonitor;
		public RC rcWork;
		public int dwFlags;
	}

	[DllImport("user32.dll")]
	private static extern IntPtr MonitorFromWindow(IntPtr hwnd, int flags);

	[DllImport("user32.dll")]
	private static extern bool GetMonitorInfo(IntPtr hmon, ref MONINFO mi);

	public static bool FullMode;

	[DllImport("user32.dll")]
	private static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

	[DllImport("user32.dll")]
	private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);

	[DllImport("user32.dll")]
	private static extern bool SetWindowPos(IntPtr hWnd, IntPtr hInsertAfter, int x, int y, int cx, int cy, uint flags);

	[DllImport("user32.dll")]
	private static extern bool GetWindowRect(IntPtr hWnd, out RC lpRect);

	private static RC pvSavedRect;
	private static bool pvHasRect;

	public static void SavePvRect(IntPtr hwnd)
	{
		RC rC = default(RC);
		if (GetWindowRect(hwnd, out rC))
		{
			pvSavedRect = rC;
			pvHasRect = true;
		}
	}

	public static void ClearTopMost(IntPtr hwnd)
	{
		SetWindowPos(hwnd, new IntPtr(-2), 0, 0, 0, 0, 19u);
	}

	public static void RestorePvRect(IntPtr hwnd)
	{
		SetWindowPos(hwnd, new IntPtr(-2), 0, 0, 0, 0, 19u);
		if (pvHasRect)
		{
			SetWindowPos(hwnd, IntPtr.Zero, pvSavedRect.left, pvSavedRect.top, pvSavedRect.right - pvSavedRect.left, pvSavedRect.bottom - pvSavedRect.top, 0x0040u);
			pvHasRect = false;
		}
	}

	public static void SetFullScreen(IntPtr hwnd, bool on)
	{
		FullMode = on;
		if (!on)
		{
			return;
		}
		ShowWindow(hwnd, 9);
		IntPtr hmon = MonitorFromWindow(hwnd, 2);
		MONINFO mi = default(MONINFO);
		mi.cbSize = Marshal.SizeOf(typeof(MONINFO));
		if (GetMonitorInfo(hmon, ref mi))
		{
			RC r = mi.rcMonitor;
			SetWindowPos(hwnd, new IntPtr(-1), r.left, r.top, r.right - r.left, r.bottom - r.top, 0x0040u);
		}
		else
		{
			ShowWindow(hwnd, 3);
		}
	}

	public static void LeaveFullScreen(IntPtr hwnd, bool restoreMaximized)
	{
		ShowWindow(hwnd, 9);
		FullMode = false;
		if (restoreMaximized)
		{
			ShowWindow(hwnd, 3);
		}
	}

	public static void FixMaximize(IntPtr hwnd)
	{
		try
		{
			System.Windows.Interop.HwndSource source = System.Windows.Interop.HwndSource.FromHwnd(hwnd);
			if (source == null)
			{
				return;
			}
			source.AddHook(delegate(IntPtr h, int msg, IntPtr w, IntPtr l, ref bool handled)
			{
				if (msg != 36 || l == IntPtr.Zero)
				{
					return IntPtr.Zero;
				}
				try
				{
					MINMAXINFO mINMAXINFO = (MINMAXINFO)Marshal.PtrToStructure(l, typeof(MINMAXINFO));
					IntPtr intPtr = MonitorFromWindow(h, 2);
					MONINFO mONINFO = default(MONINFO);
					mONINFO.cbSize = Marshal.SizeOf(typeof(MONINFO));
					if (GetMonitorInfo(intPtr, ref mONINFO))
					{
							RC rC = Native.FullMode ? mONINFO.rcMonitor : mONINFO.rcWork;
							mINMAXINFO.ptMaxPosition.X = rC.left - mONINFO.rcMonitor.left;
							mINMAXINFO.ptMaxPosition.Y = rC.top - mONINFO.rcMonitor.top;
							mINMAXINFO.ptMaxSize.X = rC.right - rC.left;
							mINMAXINFO.ptMaxSize.Y = rC.bottom - rC.top;
							mINMAXINFO.ptMaxTrackSize.X = mINMAXINFO.ptMaxSize.X;
							mINMAXINFO.ptMaxTrackSize.Y = mINMAXINFO.ptMaxSize.Y;
						Marshal.StructureToPtr(mINMAXINFO, l, true);
					}
				}
				catch
				{
				}
				return IntPtr.Zero;
			});
		}
		catch
		{
		}
	}

	[DllImport("dwmapi.dll")]
	private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int value, int size);

	public static void SetTitleBar(IntPtr hwnd, bool dark)
	{
		try
		{
			int value = (dark ? 1 : 0);
			DwmSetWindowAttribute(hwnd, 20, ref value, 4);
			DwmSetWindowAttribute(hwnd, 19, ref value, 4);
		}
		catch
		{
		}
	}
}
internal static class ShellThumb
{
	private struct SIZE
	{
		public int cx;

		public int cy;
	}

	[Flags]
	private enum SIIGBF
	{
		BIGGERSIZEOK = 1,
		THUMBNAILONLY = 8
	}

	[ComImport]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[Guid("bcc18b79-ba16-442f-80c4-8a59c30c463b")]
	private interface IShellItemImageFactory
	{
		void GetImage(SIZE size, SIIGBF flags, out IntPtr phbm);
	}

	[DllImport("shell32.dll", CharSet = CharSet.Unicode, PreserveSig = false)]
	private static extern void SHCreateItemFromParsingName([MarshalAs(UnmanagedType.LPWStr)] string path, IntPtr pbc, ref Guid riid, [MarshalAs(UnmanagedType.Interface)] out IShellItemImageFactory item);

	[DllImport("gdi32.dll")]
	private static extern bool DeleteObject(IntPtr hObject);

	public static BitmapSource Get(string path, int w, int h)
	{
		IntPtr phbm = IntPtr.Zero;
		try
		{
			Guid riid = typeof(IShellItemImageFactory).GUID;
			IShellItemImageFactory item = null;
			SHCreateItemFromParsingName(path, IntPtr.Zero, ref riid, out item);
			item.GetImage(new SIZE
			{
				cx = w,
				cy = h
			}, SIIGBF.BIGGERSIZEOK | SIIGBF.THUMBNAILONLY, out phbm);
			if (phbm == IntPtr.Zero)
			{
				return null;
			}
			BitmapSource bitmapSource = Imaging.CreateBitmapSourceFromHBitmap(phbm, IntPtr.Zero, Int32Rect.Empty, BitmapSizeOptions.FromEmptyOptions());
			int num = bitmapSource.PixelWidth * ((bitmapSource.Format.BitsPerPixel + 7) / 8);
			byte[] pixels = new byte[num * bitmapSource.PixelHeight];
			bitmapSource.CopyPixels(pixels, num, 0);
			BitmapSource bitmapSource2 = BitmapSource.Create(bitmapSource.PixelWidth, bitmapSource.PixelHeight, 96.0, 96.0, bitmapSource.Format, bitmapSource.Palette, pixels, num);
			if (bitmapSource2.PixelWidth > 640)
			{
				double num2 = 328.0 / (double)bitmapSource2.PixelWidth;
				TransformedBitmap transformedBitmap = new TransformedBitmap(bitmapSource2, new ScaleTransform(num2, num2));
				bitmapSource2 = transformedBitmap;
			}
			bitmapSource2.Freeze();
			return bitmapSource2;
		}
		catch
		{
			return null;
		}
		finally
		{
			if (phbm != IntPtr.Zero)
			{
				DeleteObject(phbm);
			}
		}
	}
}
internal class MainWindow
{
	private class Seen
	{
		public long Bytes;

		public long Ticks;

		public double Secs;
	}

	private class Cand
	{
		public string Kind;

		public string Path;

		public string Name;

		public string Open;

		public long Size;

		public long Ticks;

		public double Secs = -2.0;
	}

	private static readonly HashSet<string> VideoExts = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
	{
		".mp4", ".mkv", ".avi", ".mov", ".wmv", ".flv", ".ts", ".m4v", ".rmvb", ".rm",
		".mpg", ".mpeg", ".webm", ".3gp", ".f4v", ".vob", ".m2ts", ".mts", ".asf", ".ogv",
		".divx", ".mxf", ".qt", ".mpe"
	};

	private static readonly string[] SkipFragments = new string[6] { "\\$Recycle.Bin\\", "System Volume Information", "\\Windows\\WinSxS\\", "\\Windows\\servicing\\", "\\AppData\\Local\\Temp\\", "node_modules" };

	private DataTable table;

	private DataView view;

	private System.Windows.Controls.DataGrid grid;

	private DataGridColumn colPlayed;

	private System.Windows.Controls.TextBox txtSearch;

	private System.Windows.Controls.TextBox txtMin;

	private System.Windows.Controls.TextBox txtMB;

	private System.Windows.Controls.TextBox txtCustom;

	private TextBlock ph;

	private TextBlock phCustom;

	private TextBlock lblHint;
	private TextBlock lblSel;
	private Border lockGate;
	private TextBlock lblGateTitle;
	private System.Windows.Controls.Button btnGate;
	private string gateOpen = "";
	private bool gateJustOpened;
	private string dragGroupId = "";
	private string dragPrevFilter = "";
	private string dragMovedGid = "";
	private System.Windows.Point dragGroupPoint;
	private DataRowView dragOrdRow;
	private System.Windows.Point dragOrdPoint;

	private TextBlock lblStats;

	private TextBlock lblRule;

	private System.Windows.Controls.CheckBox chkUseDur;

	private System.Windows.Controls.CheckBox chkUseMB;

	private TextBlock dName;

	private TextBlock dPath;

	private TextBlock dDur;

	private TextBlock dSize;

	private TextBlock dTime;

	private TextBlock dExt;

	private TextBlock dDurBig;

	private TextBlock dPlayed;

	private System.Windows.Controls.ComboBox cmbRate;

	private System.Windows.Controls.TextBox txtTags;

	private System.Windows.Controls.TextBox txtNote;

	private System.Windows.Controls.Button btnExport;

	private System.Windows.Controls.RadioButton navDupe;

	private System.Windows.Controls.RadioButton navTop;

	private bool metaGuard;

	private bool backupDone;

	private System.Windows.Controls.Button btnPreview;

	private Border previewHost;

	private MediaElement pvPlayer;

	private Slider pvSeek;

	private TextBlock pvTime;

	private TextBlock pvTitle;

	private System.Windows.Controls.Button btnPvPlay;

	private System.Windows.Controls.Button btnPvClose;

	private System.Windows.Controls.Button btnPvPot;

	private System.Windows.Controls.Button btnPvHq;

	private System.Windows.Controls.Button btnPvMute;

	private System.Windows.Controls.Button btnPvSpeed;

	private System.Windows.Controls.Button btnPvFull;

	private Slider pvVol;

	private TextBlock pvVolLabel;

	private TextBlock pvVolText;

	private TextBlock pvOsdText;

	private System.Windows.Controls.Primitives.Popup popPvVol;

	private System.Windows.Controls.Primitives.Popup popPvSpeed;

	private System.Windows.Controls.Primitives.Popup popPvOsd;

	private Border pvTopBar;

	private Border pvCtrlBar;

	private StackPanel pvSpeedPanel;

	private DispatcherTimer pvPopTimer;

	private DispatcherTimer pvOsdTimer;

	private DispatcherTimer pvBarTimer;

	private int pvBarIdle;

	private int pvLastCx = -1;

	private int pvLastCy = -1;

	private Grid rootGrid;

	private Grid chromeRoot;

	private Border titleBar;

	private Border btnMin;

	private Border btnMax;

	private Border btnClose;

	private TextBlock maxGlyph;

	private GridLength savedTitleRow = new GridLength(46.0);

	private Grid centerGrid;

	private double pvVolume = 100.0;

	private bool pvMuted;

	private double pvSpeedVal = 1.0;

	private bool pvFull;
	private System.Windows.Visibility savedNavVis = System.Windows.Visibility.Visible;
	private System.Windows.WindowState pvSavedWinState = System.Windows.WindowState.Normal;
	private double pvSavedLeft;
	private double pvSavedTop;
	private double pvSavedWidth;
	private double pvSavedHeight;

	private bool pvHq = true;

	private GridLength savedColLeft;

	private GridLength savedColRight;

	private GridLength savedRowTop;

	private GridLength savedRowBottom;

	private Thickness savedPvMargin;

	private Thickness savedPvBorder;

	private DispatcherTimer pvTimer;

	private bool pvDragging;

	private DataRowView previewRow;

	private System.Windows.Controls.CheckBox chkWatch;

	private bool autoWatch;

	private readonly List<FileSystemWatcher> watchers = new List<FileSystemWatcher>();

	private readonly HashSet<string> pendingPaths = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

	private DispatcherTimer watchTimer;

	private System.Windows.Controls.ProgressBar bar;

	private System.Windows.Controls.Button btnScan;

	private System.Windows.Controls.Button btnPlay;

	private System.Windows.Controls.Button btnReveal;

	private System.Windows.Controls.Button btnCopy;

	private System.Windows.Controls.Button btnFav;

	private System.Windows.Controls.Button btnDelete;

	private System.Windows.Controls.Button btnBrowse;
	private System.Windows.Controls.Button btnAddVideo;
	private System.Windows.Controls.ComboBox cboAddGroup;

	private System.Windows.Controls.ComboBox cmbSort;
	private System.Windows.Controls.TextBlock lblZone;
	private System.Windows.Controls.TextBlock lblSort;
	private System.Windows.Controls.Button btnOpenLink;

	private StackPanel diskPanel;

	private StackPanel emptyPanel;

	private FrameworkElement detailPanel;

	private System.Windows.Controls.RadioButton navAll;
	private System.Windows.Controls.RadioButton navLocal;
	private System.Windows.Controls.Button btnNavFold;
	private System.Windows.Controls.TextBlock lblNavFold;
	private System.Windows.Controls.StackPanel navSubHost;
	private bool navSubOpen = true;
	private bool webShowing;
	private bool webHostWasVisible;
	private bool showDetail;
	private System.Windows.Controls.ColumnDefinition colDetail;
	private System.Windows.FrameworkElement detailPane;
	private System.Windows.Controls.Button btnDetail;
	private System.Windows.Controls.StackPanel tagPanel;
	private System.Windows.Controls.StackPanel libPanel;
	private System.Windows.FrameworkElement scanBox;
	private System.Windows.Controls.RadioButton navBili;
		private System.Windows.Controls.Button btnSaveVid;
	private System.Windows.Controls.RadioButton navDy;
	private System.Windows.Controls.Grid webHost;
	private System.Windows.Controls.Grid webViewSlot;
	private System.Windows.Controls.TextBlock webTitle;
	private System.Windows.Controls.TextBlock webState;
	private System.Windows.Controls.Button btnWebBack;
	private System.Windows.Controls.Button btnWebHome;
	private System.Windows.Controls.Button btnWebReload;
	private Microsoft.Web.WebView2.Wpf.WebView2 webView;
	private System.Windows.Controls.Button btnNewTab;
	private System.Collections.Generic.Dictionary<string, Microsoft.Web.WebView2.Wpf.WebView2> zoneViews = new System.Collections.Generic.Dictionary<string, Microsoft.Web.WebView2.Wpf.WebView2>();
	private System.Collections.Generic.List<GenTab> genTabs = new System.Collections.Generic.List<GenTab>();
	private GenTab genActive;
	private System.Windows.Controls.StackPanel tabStack;
	private System.Windows.Controls.Border tabStrip;
	private System.Windows.Controls.RowDefinition rowTabStrip;

	private class GenTab
	{
		public Microsoft.Web.WebView2.Wpf.WebView2 view;
		public System.Windows.Controls.Border chip;
		public System.Windows.Controls.TextBlock label;
		public string url;
	}
	private Microsoft.Web.WebView2.Core.CoreWebView2Environment webEnv;
	private string webWhich;
	private System.Windows.Controls.RadioButton navWeb;
	private System.Windows.Controls.StackPanel urlBar;
	private System.Windows.Controls.TextBox txtUrl;
	private System.Windows.Controls.Button btnGo;
	private System.Windows.Controls.Grid histHost;
	private System.Windows.Controls.ListBox histList;
	private System.Windows.Controls.TextBlock histTitle;
	private System.Windows.Controls.TextBlock histCount;
	private System.Windows.Controls.Button btnHistTab;
	private System.Windows.Controls.Button btnHistClear;
	private System.Windows.Controls.Button btnHistClose;
	private System.Windows.Controls.Button btnBmk;
	private System.Windows.Controls.Button btnHist;
	private bool histShowing;
	private bool histIsBmk;
	private System.Data.DataTable histTable;
	private string webHomeUrl = "https://web.wetab.link/";
	private Border pillHomeWetab;
	private Border pillHomeLocal;
	private TextBlock pillHomeWetabT;
	private TextBlock pillHomeLocalT;
	private System.Windows.Controls.TextBox txtSetHome;
	private System.Windows.Controls.Button btnSetHomeGo;

	private bool returnToWeb;

	private System.Windows.Controls.RadioButton navRecent;

	private System.Windows.Controls.WrapPanel tagCloud;

	private System.Windows.Controls.TextBlock lblTagEmpty;

	private System.Windows.Controls.RadioButton navFav;
	private System.Windows.Controls.RadioButton navDl;

	private System.Windows.Controls.RadioButton navLong;

	private System.Windows.Controls.RadioButton navBig;

	private System.Windows.Controls.RadioButton navToday;


	private System.Windows.Controls.Button btnTheme;

	private System.Windows.Controls.Button btnView;

	private System.Windows.Controls.ListBox icons;

	private Border gridHost;

	private Border iconHost;

	private bool iconMode;

	private bool syncGuard;

	private bool darkMode;

	private DispatcherTimer thumbTimer;

	private readonly HashSet<string> thumbTried = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

	private readonly List<System.Windows.Controls.CheckBox> driveBoxes = new List<System.Windows.Controls.CheckBox>();

	private readonly Dictionary<string, object> nsCache = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase);

	private string currentFilter = "all";

	private string tagFilter = "";

	private bool cancelRequested;

	private bool scanning;

	private dynamic shellApp;

	private static readonly string[][] LightPalette = new string[29][]
	{
		new string[2] { "Bg", "#F3F6FD" },
		new string[2] { "Sidebar", "#FFFFFF" },
		new string[2] { "Card", "#FFFFFF" },
		new string[2] { "InputBg", "#F5F8FE" },
		new string[2] { "Line", "#2E7C90B8" },
		new string[2] { "LineSoft", "#1F8FA6C9" },
		new string[2] { "BorderStrong", "#8099A9C4" },
		new string[2] { "Text", "#1F2937" },
		new string[2] { "TextSoft", "#566173" },
		new string[2] { "TextDim", "#7B8697" },
		new string[2] { "TextFaint", "#9AA3B2" },
		new string[2] { "Gold", "#3E6AE8" },
		new string[2] { "GoldHover", "#5680F0" },
		new string[2] { "GoldPress", "#2E56C8" },
		new string[2] { "GoldDeep", "#FFFFFF" },
		new string[2] { "GoldFocus", "#A9BEF7" },
		new string[2] { "Hover", "#66FFFFFF" },
		new string[2] { "NavSel", "#DCE9FF" },
		new string[2] { "RowSel", "#DBE7FF" },
		new string[2] { "RowSelText", "#12203F" },
		new string[2] { "Danger", "#D2453B" },
		new string[2] { "StarOff", "#C9D2E0" },
		new string[2] { "Thumb", "#C6CDDA" },
		new string[2] { "SelBrush", "#BFD3F8" },
		new string[2] { "Accent2", "#3FB6A8" },
		new string[2] { "GlassSide", "#8FFFFFFF" },
		new string[2] { "GlassCard", "#9CFFFFFF" },
		new string[2] { "GlassTop", "#7AFFFFFF" },
		new string[2] { "NavCard", "#A8FFFFFF" }
	};

	private static readonly string[][] DarkPalette = new string[29][]
	{
		new string[2] { "Bg", "#0B0E14" },
		new string[2] { "Sidebar", "#121722" },
		new string[2] { "Card", "#121722" },
		new string[2] { "InputBg", "#1A2130" },
		new string[2] { "Line", "#33A9BEDB" },
		new string[2] { "LineSoft", "#1FA0B4D0" },
		new string[2] { "BorderStrong", "#803A4658" },
		new string[2] { "Text", "#E9EDF5" },
		new string[2] { "TextSoft", "#A7B0C0" },
		new string[2] { "TextDim", "#7B8598" },
		new string[2] { "TextFaint", "#5A6478" },
		new string[2] { "Gold", "#5B84FF" },
		new string[2] { "GoldHover", "#7A9CFF" },
		new string[2] { "GoldPress", "#3E63E0" },
		new string[2] { "GoldDeep", "#08101F" },
		new string[2] { "GoldFocus", "#3B548F" },
		new string[2] { "Hover", "#26FFFFFF" },
		new string[2] { "NavSel", "#3A528A" },
		new string[2] { "RowSel", "#2E3A5A8A" },
		new string[2] { "RowSelText", "#EAF1FF" },
		new string[2] { "Danger", "#E0705F" },
		new string[2] { "StarOff", "#38414F" },
		new string[2] { "Thumb", "#2C3542" },
		new string[2] { "SelBrush", "#2E4260" },
		new string[2] { "Accent2", "#43B49A" },
		new string[2] { "GlassSide", "#B3121722" },
		new string[2] { "GlassCard", "#C4121722" },
		new string[2] { "GlassTop", "#B30B0E14" },
		new string[2] { "NavCard", "#222C3C" }
	};

	private string libCriteria = "";

	private string playerPath = "";

	private bool innerPlayer = true;

	private Grid setMask;

	private Border setPanel;

	private Border btnSetClose;

	private Border pillLight;

	private Border pillDark;

	private Border pillRowComfort;

	private Border pillRowDense;

	private Border pillInner;

	private Border pillPot;

	private TextBlock pillLightT;

	private TextBlock pillDarkT;

	private TextBlock pillRowComfortT;

	private TextBlock pillRowDenseT;

	private TextBlock pillInnerT;

	private TextBlock pillPotT;

	private TextBlock lblAbout;

	private Border pillLangZh;
	private Border pillLangEn;
	private TextBlock pillLangZhT;
	private TextBlock pillLangEnT;
	private System.Windows.Controls.Button btnCheckUpdate;
	private System.Windows.Controls.Button btnApplyLang;

	private System.Windows.Controls.CheckBox chkSetThumb;
	private System.Windows.Controls.CheckBox chkSetTray;
	private System.Windows.Forms.NotifyIcon trayIcon;
	private bool trayOn;
	private bool trayQuit;
	private bool trayTipped;
	private bool traySyncing;
	private System.Windows.Controls.ColumnDefinition colNav;
	private System.Windows.Controls.RowDefinition rowTitle;
	private System.Windows.Controls.RowDefinition rowTool;
	private System.Windows.Controls.RowDefinition rowStatus;
	private System.Windows.Controls.RowDefinition rowWebBar;
	private System.Windows.Controls.Border navPane;
	private System.Windows.Controls.Border navHot;
	private System.Windows.Controls.Border barHot;
	private System.Windows.Controls.Border statusBar;
	private System.Windows.Controls.Border webBar;
	private System.Windows.Controls.StackPanel toolRowContent;
	private System.Windows.Controls.CheckBox chkSetImmersive;
	private System.Windows.Threading.DispatcherTimer immTimer;
	private System.DateTime immNavWait = System.DateTime.MinValue;
	private System.DateTime immBarWait = System.DateTime.MinValue;
	private bool immersiveOn = true;
	private bool immersiveSync;
	private bool winFull;
	private bool prevTopmost;
	private double prevLeft;
	private double prevTop;
	private double prevWidth;
	private double prevHeight;
	private WindowStyle prevWinStyle;
	private WindowState prevWinState;
	private RECT prevRectPhys;
	private System.Windows.Media.TranslateTransform navSlide;
	private System.Windows.Controls.Border navPull;
	private System.Windows.Threading.DispatcherTimer navAnimTimer;
	private double navColFrom;
	private double navColTo;
	private int navColMs = 290;
	private System.DateTime navColStart;
	private bool navShown = true;



	private System.Windows.Controls.CheckBox chkSetDur;

	private System.Windows.Controls.CheckBox chkSetMB;

	private System.Windows.Controls.CheckBox chkSetAuto;

	private System.Windows.Controls.CheckBox chkSetHq;

	private System.Windows.Controls.CheckBox chkSetNext;

	private System.Windows.Controls.TextBox txtSetMin;

	private System.Windows.Controls.TextBox txtSetMB;

	private System.Windows.Controls.Button btnSetExport;

	private System.Windows.Controls.Button btnSetOpenDir;

	private System.Windows.Controls.Button btnSetCleanThumb;
	private System.Windows.Controls.TextBlock lblDlDir;
	private System.Windows.Controls.Button btnDl;
	private System.Windows.Controls.Button btnSetDlDir;
	private System.Windows.Controls.Button btnSetOpenDl;
		private System.Windows.Controls.TextBox txtLanUrl;
	private string dlDir = "";

	private System.Windows.Controls.Button btnDedupe;

	private bool showThumb = true;

	private bool thumbColGuard;

	private bool autoNext = true;

	private TextBlock lblCond;

	private bool rowDense;

	private bool settingsReady;

	private Process playProc;

	private DateTime playStart;

	private DataRowView playRow;

	private DispatcherTimer playTimer;

	private static readonly string[] HlsClipDirs = new string[7] { "index", "hls", "video", "videos", "streams", "ts", "seg" };

	public Window Window { get; private set; }

	private static string SettingsPath
	{
		get
		{
			try
			{
				return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "settings.ini");
			}
			catch
			{
				return null;
			}
		}
	}

	private static string LibraryPath
	{
		get
		{
			try
			{
				return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "library.tsv");
			}
			catch
			{
				return null;
			}
		}
	}

	private void ReadLangOnly()
	{
		try
		{
			string settingsPath = SettingsPath;
			if (settingsPath == null || !File.Exists(settingsPath)) { return; }
			foreach (string line in File.ReadAllLines(settingsPath, Encoding.UTF8))
			{
				string t = line.Trim();
				int i = t.IndexOf('=');
				if (i <= 0) { continue; }
				if (t.Substring(0, i).Trim().Equals("lang", StringComparison.OrdinalIgnoreCase))
				{
					Loc.Lang = t.Substring(i + 1).Trim().Equals("en", StringComparison.OrdinalIgnoreCase) ? "en" : "zh";
					return;
				}
			}
		}
		catch { }
	}

	private void LoadTheme()
	{
		string settingsPath = SettingsPath;
		if (settingsPath == null || !File.Exists(settingsPath))
		{
			return;
		}
		try
		{
			string[] array = File.ReadAllLines(settingsPath, Encoding.UTF8);
			foreach (string text in array)
			{
				string text2 = text.Trim();
				if (text2.Length == 0)
				{
					continue;
				}
				int num = text2.IndexOf('=');
				if (num <= 0)
				{
					continue;
				}
				string text3 = text2.Substring(0, num).Trim();
				string text4 = text2.Substring(num + 1).Trim();
				switch (text3.ToLowerInvariant())
				{
				case "theme":
					darkMode = text4.Equals("dark", StringComparison.OrdinalIgnoreCase);
					break;
				case "usedur":
					chkUseDur.IsChecked = text4 == "1";
					break;
				case "usemb":
					chkUseMB.IsChecked = text4 == "1";
					break;
				case "min":
					if (text4.Length > 0)
					{
						txtMin.Text = text4;
					}
					break;
				case "mb":
					if (text4.Length > 0)
					{
						txtMB.Text = text4;
					}
					break;
				case "libcrit":
					libCriteria = text4;
					break;
				case "view":
					iconMode = text4.Equals("icon", StringComparison.OrdinalIgnoreCase);
					break;
				case "player":
					innerPlayer = true;
					playerPath = "";
					break;
				case "hq":
					pvHq = (text4 != "0");
					break;
				case "auto":
					autoWatch = text4 == "1";
					break;
				case "rowh":
					rowDense = text4 == "dense";
					break;
				case "next":
					autoNext = text4 != "0";
					break;
				case "vol":
					try { pvVolume = Math.Max(0.0, Math.Min(130.0, double.Parse(text4, System.Globalization.CultureInfo.InvariantCulture))); } catch { }
					break;
				case "speed":
					try { pvSpeedVal = Math.Max(0.25, Math.Min(4.0, double.Parse(text4, System.Globalization.CultureInfo.InvariantCulture))); } catch { }
					break;
				case "thumb":
					showThumb = text4 != "0";
					break;
				case "detail":
					showDetail = (text4 == "1");
					break;
				case "tray":
					trayOn = text4 == "1";
					break;
				case "immersive":
					immersiveOn = text4 != "0";
					break;

				case "dl":
					dlDir = text4;
					break;
				case "home":
					webHomeUrl = text4.Equals("local", StringComparison.OrdinalIgnoreCase) ? "" : text4;
					break;
				case "lang":
					Loc.Lang = text4.Equals("en", StringComparison.OrdinalIgnoreCase) ? "en" : "zh";
					break;
				}
			}
			RefreshDlLabel();
			MpvLog("settings loaded: thumb=" + showThumb + " icon=" + iconMode);
		}
		catch
		{
		}
	}

	private string CriteriaText()
	{
		return ((chkUseDur.IsChecked == true) ? "1" : "0") + "|" + txtMin.Text.Trim() + "|" + ((chkUseMB.IsChecked == true) ? "1" : "0") + "|" + txtMB.Text.Trim();
	}

	private bool CriteriaChanged()
	{
		if (libCriteria.Length == 0)
		{
			return false;
		}
		return !string.Equals(libCriteria, CriteriaText(), StringComparison.Ordinal);
	}

	private void SaveSettings()
	{
		string settingsPath = SettingsPath;
		if (settingsPath == null)
		{
			return;
		}
		try
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("theme=" + (darkMode ? "dark" : "light"));
			stringBuilder.AppendLine("useDur=" + ((chkUseDur.IsChecked == true) ? "1" : "0"));
			stringBuilder.AppendLine("useMB=" + ((chkUseMB.IsChecked == true) ? "1" : "0"));
			stringBuilder.AppendLine("min=" + txtMin.Text.Trim());
			stringBuilder.AppendLine("mb=" + txtMB.Text.Trim());
			stringBuilder.AppendLine("libCrit=" + libCriteria);
			stringBuilder.AppendLine("view=" + (iconMode ? "icon" : "list"));
			stringBuilder.AppendLine("auto=" + (autoWatch ? "1" : "0"));
			stringBuilder.AppendLine("hq=" + (pvHq ? "1" : "0"));
			stringBuilder.AppendLine("rowh=" + (rowDense ? "dense" : "comfort"));
			stringBuilder.AppendLine("thumb=" + (showThumb ? "1" : "0"));
			stringBuilder.AppendLine("tray=" + (trayOn ? "1" : "0"));
			stringBuilder.AppendLine("home=" + (string.IsNullOrEmpty(webHomeUrl) ? "local" : webHomeUrl));
			stringBuilder.AppendLine("lang=" + Loc.Lang);
		stringBuilder.AppendLine("immersive=" + (immersiveOn ? "1" : "0"));
			stringBuilder.AppendLine("detail=" + (showDetail ? "1" : "0"));
			if (!string.IsNullOrEmpty(dlDir))
			{
				stringBuilder.AppendLine("dl=" + dlDir);
			}
			stringBuilder.AppendLine("next=" + (autoNext ? "1" : "0"));
			stringBuilder.AppendLine("vol=" + pvVolume.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture));
			stringBuilder.AppendLine("speed=" + pvSpeedVal.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture));
			stringBuilder.AppendLine("player=inner");
			File.WriteAllText(settingsPath, stringBuilder.ToString(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
			UpdateCondLabel();
		}
		catch
		{
		}
	}

	private static SolidColorBrush Brush(string hex)
	{
		SolidColorBrush solidColorBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString(hex));
		solidColorBrush.Freeze();
		return solidColorBrush;
	}

	private static System.Windows.Media.Brush BackdropGrad(bool dark)
	{
		System.Windows.Media.LinearGradientBrush g = new System.Windows.Media.LinearGradientBrush();
		g.StartPoint = new System.Windows.Point(0.0, 0.0);
		g.EndPoint = new System.Windows.Point(1.0, 1.0);
		g.GradientStops.Add(new System.Windows.Media.GradientStop((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString(dark ? "#090C12" : "#F2F6FF"), 0.0));
		g.GradientStops.Add(new System.Windows.Media.GradientStop((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString(dark ? "#121A2A" : "#DFE9FB"), 0.55));
		g.GradientStops.Add(new System.Windows.Media.GradientStop((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString(dark ? "#0B1019" : "#D2E0F8"), 1.0));
		g.Freeze();
		return g;
	}

	private void ApplyTheme(bool persist)
	{
		string[][] array = (darkMode ? DarkPalette : LightPalette);
		foreach (string[] array2 in array)
		{
			Window.Resources[array2[0]] = Brush(array2[1]);
		}
		Window.Resources["BgGrad"] = BackdropGrad(darkMode);
		if (btnTheme != null)
		{
			btnTheme.Content = (darkMode ? Loc.T("☀ 浅色") : Loc.T("☾ 深色"));
		}
		IntPtr handle = new WindowInteropHelper(Window).Handle;
		if (handle != IntPtr.Zero)
		{
			Native.SetTitleBar(handle, darkMode);
		}
		if (persist)
		{
			SaveSettings();
		}
	}

	private void UpdateCondLabel()
	{
		if (lblCond == null)
		{
			return;
		}
		string text = "";
		if (chkUseDur != null && chkUseDur.IsChecked == true && txtMin.Text.Trim().Length > 0)
		{
			text = "≥ " + txtMin.Text.Trim() + " 分钟";
		}
		if (chkUseMB != null && chkUseMB.IsChecked == true && txtMB.Text.Trim().Length > 0)
		{
			text = ((text.Length == 0) ? ("≥ " + txtMB.Text.Trim() + " MB") : (text + "　或　≥ " + txtMB.Text.Trim() + " MB"));
		}
		lblCond.Text = ((text.Length == 0) ? Loc.T("不限，全部入库") : text);
	}

	private void ApplyListDensity()
	{
		if (grid != null)
		{
			grid.RowHeight = (rowDense ? 38.0 : 46.0);
		}
	}

	private void SetHome(string url)
	{
		string t = (url == null) ? "" : url.Trim();
		if (t.Length > 0 && !t.StartsWith("http://", StringComparison.OrdinalIgnoreCase) && !t.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
		{
			t = "https://" + t;
		}
		webHomeUrl = t;
		try { SaveSettings(); } catch { }
		RefreshHomePills();
		MpvLog("home=" + (string.IsNullOrEmpty(webHomeUrl) ? "local" : webHomeUrl));
	}

	private void RefreshHomePills()
	{
		bool wetab = webHomeUrl.IndexOf("wetab.link", StringComparison.OrdinalIgnoreCase) >= 0;
		bool local = string.IsNullOrEmpty(webHomeUrl) || webHomeUrl.IndexOf("yingxia.home", StringComparison.OrdinalIgnoreCase) >= 0;
		if (pillHomeWetab != null)
		{
			SetPill(pillHomeWetab, pillHomeWetabT, wetab);
		}
		if (pillHomeLocal != null)
		{
			SetPill(pillHomeLocal, pillHomeLocalT, local);
		}
		if (txtSetHome != null && !txtSetHome.IsFocused)
		{
			txtSetHome.Text = local ? "" : webHomeUrl;
		}
	}

	private void SetPill(Border bd, TextBlock tx, bool on)
	{
		if (bd == null || tx == null)
		{
			return;
		}
		bd.Background = (on ? (Brush)Window.Resources["Gold"] : (Brush)Window.Resources["Hover"]);
		tx.Foreground = (on ? Brush("#FFFFFF") : (Brush)Window.Resources["TextSoft"]);
	}

	private void SyncSetPills()
	{
		bool flag = false;
		SetPill(pillLight, pillLightT, !darkMode);
		SetPill(pillDark, pillDarkT, darkMode);
		SetPill(pillRowComfort, pillRowComfortT, !rowDense);
		SetPill(pillRowDense, pillRowDenseT, rowDense);
		SetPill(pillInner, pillInnerT, !flag);
		SetPill(pillPot, pillPotT, flag);
		SetPill(pillLangZh, pillLangZhT, Loc.Lang != "en");
		SetPill(pillLangEn, pillLangEnT, Loc.Lang == "en");
	}

	public void OpenDouyinOnStart()
	{
		try
		{
			if (navDy != null)
			{
				navDy.IsChecked = true;
			}
		}
		catch
		{
		}
	}

	private void OpenSettings()
	{
		if (setMask == null)
		{
			return;
		}
		chkSetThumb.IsChecked = showThumb;
		chkSetDur.IsChecked = (chkUseDur.IsChecked == true);
		chkSetMB.IsChecked = (chkUseMB.IsChecked == true);
		txtSetMin.Text = txtMin.Text;
		txtSetMB.Text = txtMB.Text;
		chkSetAuto.IsChecked = autoWatch;
		chkSetHq.IsChecked = pvHq;
		traySyncing = true;
		chkSetTray.IsChecked = trayOn;
		traySyncing = false;
		immersiveSync = true;
		if (chkSetImmersive != null)
		{
			chkSetImmersive.IsChecked = immersiveOn;
		}
		immersiveSync = false;
		SyncSetPills();
		if (lblAbout != null)
		{
			lblAbout.Text = Loc.T("影匣 ") + AppVersion;
		}
		webHostWasVisible = (webHost != null && webHost.Visibility == Visibility.Visible);
		setMask.Visibility = Visibility.Visible;
		if (webHost != null) webHost.Visibility = Visibility.Collapsed;
	}

	private void CloseSettings()
	{
		if (setMask != null)
		{
			setMask.Visibility = Visibility.Collapsed;
			if (webHost != null && webHostWasVisible) webHost.Visibility = Visibility.Visible;
		}
	}

	private const string AppVersion = "1.29";
	private const string RepoOwner = "bghbdg4k8j-sys";
	private const string RepoName = "yingxia-video-manager";
	private const string RepoApi = "https://api.github.com/repos/bghbdg4k8j-sys/yingxia-video-manager/releases/latest";
	private const string RepoPage = "https://github.com/bghbdg4k8j-sys/yingxia-video-manager/releases";
	private const string RepoLatestHtml = "https://github.com/bghbdg4k8j-sys/yingxia-video-manager/releases/latest";

	private void RestartApp()
	{
		try
		{
			ProcessStartInfo psi = new ProcessStartInfo();
			psi.FileName = Process.GetCurrentProcess().MainModule.FileName;
			psi.UseShellExecute = true;
			Process.Start(psi);
		}
		catch { }
		Environment.Exit(0);
	}

	private void CheckForUpdate()
	{
		System.Threading.ThreadPool.QueueUserWorkItem(delegate
		{
			System.Net.ServicePointManager.SecurityProtocol |= (System.Net.SecurityProtocolType)3072 | (System.Net.SecurityProtocolType)12288;
			string latest = null;
			string page = RepoPage;
			string setupUrl = null;
			bool got = false;
			bool failed = false;
			string failReason = null;
			// 渠道 1：GitHub API（可直接拿到附件直链）
			string apiErr = null;
			try
			{
				var req = (System.Net.HttpWebRequest)System.Net.WebRequest.Create(RepoApi);
				req.UserAgent = "YingXia-CheckUpdate";
				req.Accept = "application/vnd.github+json";
				req.Timeout = 12000;
				req.ReadWriteTimeout = 12000;
				req.AllowAutoRedirect = true;
				using (var resp = (System.Net.HttpWebResponse)req.GetResponse())
				using (var sr = new StreamReader(resp.GetResponseStream(), Encoding.UTF8))
				{
					string json = sr.ReadToEnd();
					latest = RegexExtract(json, "\"tag_name\"\\s*:\\s*\"([^\"]+)\"");
					var u = RegexExtract(json, "\"html_url\"\\s*:\\s*\"([^\"]+)\"");
					if (!string.IsNullOrEmpty(u)) { page = u; }
					setupUrl = ExtractSetupUrl(json);
					got = !string.IsNullOrEmpty(latest);
				}
			}
			catch (System.Exception ex)
			{
				apiErr = ex.Message;
			}

			// 渠道 2：API 被匿名限流 / 失败时，回退 releases/latest 网页重定向取 tag
			if (!got)
			{
				try
				{
					var req2 = (System.Net.HttpWebRequest)System.Net.WebRequest.Create(RepoLatestHtml);
					req2.UserAgent = "YingXia-CheckUpdate";
					req2.Timeout = 12000;
					req2.ReadWriteTimeout = 12000;
					req2.AllowAutoRedirect = true;
					using (var resp2 = (System.Net.HttpWebResponse)req2.GetResponse())
					{
						string final = resp2.ResponseUri.ToString();
						latest = RegexExtract(final, "tag/([^/?#]+)");
						if (!string.IsNullOrEmpty(latest)) { page = final; got = true; }
					}
				}
				catch (System.Exception ex2)
				{
					failed = true;
					failReason = apiErr ?? ex2.Message;
				}
			}

			if (string.IsNullOrEmpty(setupUrl) && !string.IsNullOrEmpty(latest))
			{
				setupUrl = "https://github.com/" + RepoOwner + "/" + RepoName + "/releases/download/" + latest + "/YingXia-Setup-" + latest + ".exe";
			}

			Window.Dispatcher.BeginInvoke(new Action(delegate
			{
				if (failed)
				{
					System.Windows.MessageBox.Show(Loc.T("检查更新失败，请稍后再试。") + (failReason != null ? "\n" + failReason : ""), Loc.T("影匣"));
					return;
				}
				if (!got)
				{
					System.Windows.MessageBox.Show(Loc.T("已是最新版本") + "（" + AppVersion + "）", Loc.T("影匣"));
					return;
				}
				string remote = NormalizeVer(latest);
				if (CompareVer(remote, AppVersion) > 0)
				{
					var msg = Loc.T("发现新版本：") + remote + "\n" + Loc.T("当前版本") + " " + AppVersion + "\n\n" + Loc.T("是：下载并安装　否：打开网页下载页");
					var r = System.Windows.MessageBox.Show(msg, Loc.T("影匣"), MessageBoxButton.YesNo);
					if (r == MessageBoxResult.Yes)
					{
						if (!string.IsNullOrEmpty(setupUrl)) { BeginDownloadInstall(setupUrl, remote, page); }
						else { try { Process.Start(page); } catch { } }
					}
					else
					{
						try { Process.Start(page); } catch { }
					}
				}
				else
				{
					System.Windows.MessageBox.Show(Loc.T("已是最新版本") + "（" + AppVersion + "）", Loc.T("影匣"));
				}
			}));
		});
	}

	private static string ExtractSetupUrl(string json)
	{
		string firstExe = null;
		var ms = System.Text.RegularExpressions.Regex.Matches(json, "\"browser_download_url\"\\s*:\\s*\"([^\"]+)\"");
		foreach (System.Text.RegularExpressions.Match m in ms)
		{
			string u = m.Groups[1].Value;
			int slash = u.LastIndexOf('/');
			string fn = slash >= 0 ? u.Substring(slash + 1) : u;
			if (fn.IndexOf("Setup", StringComparison.OrdinalIgnoreCase) >= 0) { return u; }
			if (firstExe == null && fn.EndsWith(".exe", StringComparison.OrdinalIgnoreCase)) { firstExe = u; }
		}
		return firstExe;
	}

	private void BeginDownloadInstall(string url, string ver, string page)
	{
		System.Threading.ThreadPool.QueueUserWorkItem(delegate
		{
			string tmp = null;
			try
			{
				System.Net.ServicePointManager.SecurityProtocol |= (System.Net.SecurityProtocolType)3072 | (System.Net.SecurityProtocolType)12288;
				tmp = Path.Combine(Path.GetTempPath(), "YingXiaSetup-" + ver + ".exe");
				var req = (System.Net.HttpWebRequest)System.Net.WebRequest.Create(url);
				req.UserAgent = "YingXia-Updater";
				req.Timeout = 120000;
				req.ReadWriteTimeout = 120000;
				req.AllowAutoRedirect = true;
				using (var resp = (System.Net.HttpWebResponse)req.GetResponse())
				using (var fs = File.Create(tmp))
				{
					var buf = new byte[81920];
					int n;
					while ((n = resp.GetResponseStream().Read(buf, 0, buf.Length)) > 0)
					{
						fs.Write(buf, 0, n);
					}
				}
				var fi = new FileInfo(tmp);
				if (fi.Length < 1000000) { throw new Exception("update package too small"); }

				Window.Dispatcher.BeginInvoke(new Action(delegate
				{
					System.Windows.MessageBox.Show(Loc.T("下载完成，正在启动安装程序…"), Loc.T("影匣"));
					try
					{
						var psi = new System.Diagnostics.ProcessStartInfo(tmp) { UseShellExecute = true };
						Process.Start(psi);
					}
					catch { }
					Environment.Exit(0);
				}));
			}
			catch (System.Exception ex)
			{
				Window.Dispatcher.BeginInvoke(new Action(delegate
				{
					var r = System.Windows.MessageBox.Show(Loc.T("更新包下载失败：") + ex.Message + "\n" + Loc.T("是否打开网页下载页？"), Loc.T("影匣"), MessageBoxButton.YesNo);
					if (r == MessageBoxResult.Yes) { try { Process.Start(page); } catch { } }
				}));
			}
		});
	}

	private static string RegexExtract(string json, string pat)
	{
		if (string.IsNullOrEmpty(json)) { return null; }
		var m = System.Text.RegularExpressions.Regex.Match(json, pat);
		return m.Success ? m.Groups[1].Value : null;
	}

	private static string NormalizeVer(string v)
	{
		return string.IsNullOrEmpty(v) ? "" : v.Trim().TrimStart('v', 'V');
	}

	private static int CompareVer(string a, string b)
	{
		var pa = (a ?? "").Split('.');
		var pb = (b ?? "").Split('.');
		int n = Math.Max(pa.Length, pb.Length);
		for (int i = 0; i < n; i++)
		{
			int x = 0, y = 0;
			int.TryParse(i < pa.Length ? pa[i] : "", System.Globalization.NumberStyles.Integer, System.Globalization.CultureInfo.InvariantCulture, out x);
			int.TryParse(i < pb.Length ? pb[i] : "", System.Globalization.NumberStyles.Integer, System.Globalization.CultureInfo.InvariantCulture, out y);
			if (x != y) { return x.CompareTo(y); }
		}
		return 0;
	}

	public void UpdateThumbCols()
	{
		if (table == null)
		{
			return;
		}
		double num = (showThumb ? 48.0 : 0.0);
		Thickness thickness = (showThumb ? new Thickness(0.0, 0.0, 9.0, 0.0) : new Thickness(0.0));
		thumbColGuard = true;
		try
		{
			foreach (DataRow row in table.Rows)
			{
				row["ThumbW"] = num;
				row["ThumbPad"] = thickness;
			}
		}
		catch
		{
		}
		finally
		{
			thumbColGuard = false;
		}
	}

	private void CleanThumbs()
	{
		int num = 0;
		try
		{
			string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "thumbs");
			if (Directory.Exists(path))
			{
				string[] files = Directory.GetFiles(path, "*.jpg");
				foreach (string path2 in files)
				{
					try
					{
						File.Delete(path2);
						num++;
					}
					catch
					{
					}
				}
				try
				{
					string[] array2 = Directory.GetFiles(path, "*.miss");
					foreach (string path3 in array2)
					{
						try
						{
							File.Delete(path3);
						}
						catch
						{
						}
					}
				}
				catch
				{
				}
			}
			thumbTried.Clear();
		thumbReady = 0;
			foreach (DataRow row in table.Rows)
			{
				row["Thumb"] = null;
			}
			grid.Items.Refresh();
			if (lblAbout != null)
			{
				lblAbout.Text = Loc.T("已清理 ") + num + Loc.T(" 个缩略图文件，滚动列表会自动重新生成。");
			}
		}
		catch
		{
		}
	}

	private void WireDropAndShot()
	{
		Window.AllowDrop = true;
		Window.DragOver += delegate(object s0, System.Windows.DragEventArgs e)
		{
			e.Effects = (e.Data.GetDataPresent(System.Windows.DataFormats.FileDrop) ? System.Windows.DragDropEffects.Copy : System.Windows.DragDropEffects.None);
			e.Handled = true;
		};
		Window.Drop += delegate(object s0, System.Windows.DragEventArgs e)
		{
			if (!e.Data.GetDataPresent(System.Windows.DataFormats.FileDrop))
			{
				return;
			}
			try
			{
				string[] array = (string[])e.Data.GetData(System.Windows.DataFormats.FileDrop);
				HandleDrop(array);
			}
			catch
			{
			}
		};
		System.Windows.Controls.Button button2 = (System.Windows.Controls.Button)Window.FindName("btnSetM3u");
		if (button2 != null)
		{
			button2.Click += delegate
			{
				ExportM3u();
			};
		}
		chkSetNext = (System.Windows.Controls.CheckBox)Window.FindName("chkSetNext");
		if (chkSetNext != null)
		{
			chkSetNext.IsChecked = autoNext;
			chkSetNext.Checked += delegate
			{
				autoNext = true;
				SaveSettings();
			};
			chkSetNext.Unchecked += delegate
			{
				autoNext = false;
				SaveSettings();
			};
		}
	}

	private Canvas hoverLayer;

	private Grid hoverHost;

	private Border hoverBox;

	private MpvSurface hoverSurface;

	private Process hoverProc;

	private DispatcherTimer hoverDelay;

	private DispatcherTimer hoverLife;

	private DataRowView hoverRow;

	private void WireHoverPreview()
	{
		hoverLayer = (Canvas)Window.FindName("hoverLayer");
		hoverHost = (Grid)Window.FindName("hoverHost");
		hoverBox = (Border)Window.FindName("hoverBox");
		MpvLog("hover wire: layer=" + (hoverLayer != null) + " host=" + (hoverHost != null) + " grid=" + (grid != null));
		if (hoverLayer == null || hoverHost == null || grid == null)
		{
			return;
		}
		hoverDelay = new DispatcherTimer();
		hoverDelay.Interval = TimeSpan.FromMilliseconds(700.0);
		hoverDelay.Tick += delegate
		{
			hoverDelay.Stop();
			HoverShow(hoverRow);
		};
		hoverLife = new DispatcherTimer();
		hoverLife.Interval = TimeSpan.FromSeconds(6.0);
		hoverLife.Tick += delegate
		{
			hoverLife.Stop();
			HoverStop();
		};
		grid.AddHandler(System.Windows.Input.Mouse.MouseMoveEvent, new System.Windows.Input.MouseEventHandler(delegate(object s0, System.Windows.Input.MouseEventArgs e)
		{
			HoverTrack(e);
		}), true);
		grid.MouseLeave += delegate
		{
			HoverStop();
		};
		grid.PreviewMouseDown += delegate
		{
			HoverStop();
		};
		grid.PreviewMouseWheel += delegate
		{
			HoverStop();
		};
		HoverSelfTest();
	}

	private void LinkSelfTest()
	{
		string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "link_selftest.flag");
		if (!File.Exists(path))
		{
			return;
		}
		string text = "";
		try
		{
			text = File.ReadAllText(path).Trim();
		}
		catch
		{
		}
		if (text.Length == 0)
		{
			return;
		}
		DispatcherTimer dispatcherTimer = new DispatcherTimer();
		dispatcherTimer.Interval = TimeSpan.FromSeconds(3.0);
		dispatcherTimer.Tick += delegate
		{
			dispatcherTimer.Stop();
			try
			{
				MpvLog("link selftest -> " + text);
				PlayUrl(text);
			}
			catch (Exception ex)
			{
				MpvLog("link selftest err: " + ex.Message);
			}
		};
		dispatcherTimer.Start();
	}

	private void HoverSelfTest()
	{
		string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "hover_selftest.flag");
		if (!File.Exists(path))
		{
			LinkSelfTest();
			return;
		}
		DispatcherTimer dispatcherTimer = new DispatcherTimer();
		dispatcherTimer.Interval = TimeSpan.FromSeconds(3.0);
		dispatcherTimer.Tick += delegate
		{
			dispatcherTimer.Stop();
			try
			{
				DataRowView dataRowView = null;
				foreach (object obj in view)
				{
					DataRowView dataRowView2 = obj as DataRowView;
					if (dataRowView2 != null && (string)dataRowView2["Kind"] == "h")
					{
						dataRowView = dataRowView2;
						break;
					}
				}
				if (dataRowView == null)
				{
					dataRowView = view[0] as DataRowView;
				}
				if (dataRowView == null)
				{
					return;
				}
				Canvas.SetLeft(hoverBox, 60.0);
				Canvas.SetTop(hoverBox, 60.0);
				hoverRow = dataRowView;
				HoverShow(dataRowView);
				MpvLog("hover selftest fired");
			}
			catch (Exception ex2)
			{
				MpvLog("hover selftest err: " + ex2.Message);
			}
		};
		dispatcherTimer.Start();
	}

	private DataRowView HoverRowAt(DependencyObject src)
	{
		DependencyObject dependencyObject = src;
		while (dependencyObject != null && !(dependencyObject is DataGridRow))
		{
			if (dependencyObject is System.Windows.Controls.Primitives.ScrollBar)
			{
				break;
			}
			dependencyObject = VisualTreeHelper.GetParent(dependencyObject);
		}
		DataGridRow dataGridRow = dependencyObject as DataGridRow;
		if (dataGridRow == null)
		{
			return null;
		}
		return dataGridRow.Item as DataRowView;
	}

	private void HoverTrack(System.Windows.Input.MouseEventArgs e)
	{
		if (previewHost != null && previewHost.Visibility == Visibility.Visible)
		{
			HoverStop();
			return;
		}
		DataRowView dataRowView = HoverRowAt(grid.InputHitTest(e.GetPosition(grid)) as DependencyObject);
		if (dataRowView == null)
		{
			dataRowView = HoverRowAt(e.OriginalSource as DependencyObject);
		}
		if (dataRowView == null)
		{
			HoverStop();
			return;
		}
		if (hoverRow != null && object.ReferenceEquals(dataRowView, hoverRow) && (hoverDelay.IsEnabled || hoverLayer.Visibility == Visibility.Visible))
		{
			return;
		}
		HoverStop();
		hoverRow = dataRowView;
		MpvLog("hover track row=" + ((dataRowView["Name"] as string) ?? "?"));
		try
		{
			Point position = e.GetPosition(hoverLayer);
			double num = Math.Max(0.0, hoverLayer.ActualWidth - 344.0);
			double num2 = Math.Max(0.0, hoverLayer.ActualHeight - 197.0);
			Canvas.SetLeft(hoverBox, Math.Min(position.X + 26.0, num));
			Canvas.SetTop(hoverBox, Math.Min(position.Y + 20.0, num2));
		}
		catch
		{
		}
		hoverDelay.Start();
	}

	private void HoverShow(DataRowView row)
	{
		MpvLog("hover show attempt");
		if (row == null || !File.Exists(MpvEngineFile))
		{
			MpvLog("hover abort: row/engine");
			return;
		}
		string text = (string)row["Kind"];
		bool flag = text == "h";
		string text2 = (string)row["Path"];
		if (text2 == null || (flag ? (!Directory.Exists(text2) && !File.Exists(text2)) : (!File.Exists(text2))))
		{
			return;
		}
		string text5 = text2;
		if (flag)
		{
			text5 = ResolveHls(text2);
			if (text5 == null)
			{
				return;
			}
		}
		try
		{
			if (hoverSurface == null)
			{
				hoverSurface = new MpvSurface();
				hoverHost.Children.Add(hoverSurface);
			}
			hoverLayer.Visibility = Visibility.Visible;
		}
		catch
		{
			return;
		}
		double num = 6.0;
		try
		{
			if (row["Pos"] != DBNull.Value && row["Pos"] != null)
			{
				double num2 = Convert.ToDouble(row["Pos"]);
				double num3 = Convert.ToDouble(row["Secs"]);
				if (num2 > 2.0 && num3 > 20.0 && num2 < num3 - 10.0)
				{
					num = num2 + 2.0;
				}
			}
		}
		catch
		{
		}
		DataRowView rowAtStart = row;
		double startAt = num;
		Window.Dispatcher.BeginInvoke(new Action(delegate
		{
			if (hoverRow == null || !object.ReferenceEquals(hoverRow, rowAtStart) || hoverSurface == null || hoverSurface.Child == IntPtr.Zero)
			{
				return;
			}
			try
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append("--no-config --no-terminal --really-quiet --no-audio --mute=yes --no-osc --no-osd-bar --no-input-default-bindings ");
				if (flag)
				{
					stringBuilder.Append("--loop-file=no --cache=yes --demuxer-readahead-secs=2 --demuxer=lavf --demuxer-lavf-format=hls --demuxer-lavf-o=allowed_extensions=ALL ");
				}
				else
				{
					stringBuilder.Append("--loop-file=inf --cache=no --demuxer-readahead-secs=1 ");
				}
				stringBuilder.Append("--hwdec=auto-safe --volume=0 --panscan=1.0 ");
				stringBuilder.Append("--wid=" + hoverSurface.Child.ToInt64().ToString(CultureInfo.InvariantCulture) + " ");
				stringBuilder.Append("--start=" + startAt.ToString("0.###", CultureInfo.InvariantCulture) + " ");
				stringBuilder.Append("\"" + text5 + "\"");
				ProcessStartInfo processStartInfo = new ProcessStartInfo(MpvEngineFile, stringBuilder.ToString());
				processStartInfo.UseShellExecute = false;
				processStartInfo.CreateNoWindow = true;
				processStartInfo.WorkingDirectory = Path.GetDirectoryName(MpvEngineFile);
				hoverProc = Process.Start(processStartInfo);
			}
			catch
			{
				hoverProc = null;
			}
		}), DispatcherPriority.Background);
		hoverLife.Stop();
		hoverLife.Interval = TimeSpan.FromSeconds(flag ? 15.0 : 6.0);
		hoverLife.Start();
	}

	private void HoverStop()
	{
		try
		{
			if (hoverDelay != null)
			{
				hoverDelay.Stop();
			}
			if (hoverLife != null)
			{
				hoverLife.Stop();
			}
		}
		catch
		{
		}
		hoverRow = null;
		if (hoverProc != null)
		{
			try
			{
				if (!hoverProc.HasExited)
				{
					hoverProc.Kill();
				}
			}
			catch
			{
			}
			try
			{
				hoverProc.Dispose();
			}
			catch
			{
			}
			hoverProc = null;
		}
		try
		{
			if (hoverLayer != null)
			{
				hoverLayer.Visibility = Visibility.Collapsed;
			}
		}
		catch
		{
		}
	}

	private void WireSettingsPanel()
	{
		if (setMask == null)
		{
			return;
		}
		System.Windows.Controls.Button button = (System.Windows.Controls.Button)Window.FindName("btnSettings");
		if (button != null)
		{
			button.Click += delegate
			{
				OpenSettings();
			};
		}
		btnSetClose.MouseLeftButtonDown += delegate(object s0, System.Windows.Input.MouseButtonEventArgs e)
		{
			e.Handled = true;
			CloseSettings();
		};
		setMask.MouseLeftButtonDown += delegate(object s1, System.Windows.Input.MouseButtonEventArgs e)
		{
			if (object.ReferenceEquals(e.OriginalSource, setMask))
			{
				CloseSettings();
			}
		};
		pillLight.MouseLeftButtonDown += delegate
		{
			if (darkMode)
			{
				darkMode = false;
				ApplyTheme(true);
				SyncSetPills();
			}
		};
		pillDark.MouseLeftButtonDown += delegate
		{
			if (!darkMode)
			{
				darkMode = true;
				ApplyTheme(true);
				SyncSetPills();
			}
		};
		pillRowComfort.MouseLeftButtonDown += delegate
		{
			if (rowDense)
			{
				rowDense = false;
				ApplyListDensity();
				SaveSettings();
				SyncSetPills();
			}
		};
		pillRowDense.MouseLeftButtonDown += delegate
		{
			if (!rowDense)
			{
				rowDense = true;
				ApplyListDensity();
				SaveSettings();
				SyncSetPills();
			}
		};
		pillLangZh.MouseLeftButtonDown += delegate
		{
			if (Loc.Lang != "zh")
			{
				Loc.Lang = "zh";
				SyncSetPills();
			}
		};
		pillLangEn.MouseLeftButtonDown += delegate
		{
			if (Loc.Lang != "en")
			{
				Loc.Lang = "en";
				SyncSetPills();
			}
		};
		if (btnApplyLang != null)
		{
			btnApplyLang.Click += delegate
			{
				SaveSettings();
				RestartApp();
			};
		}
		if (btnCheckUpdate != null)
		{
			btnCheckUpdate.Click += delegate { CheckForUpdate(); };
		}
		chkSetThumb.Checked += delegate
		{
			showThumb = true;
			UpdateThumbCols();
			SaveSettings();
		};
		chkSetThumb.Unchecked += delegate
		{
			showThumb = false;
			UpdateThumbCols();
			SaveSettings();
		};
		chkSetDur.Checked += delegate
		{
			chkUseDur.IsChecked = true;
			SaveSettings();
		};
		chkSetDur.Unchecked += delegate
		{
			chkUseDur.IsChecked = false;
			SaveSettings();
		};
		chkSetMB.Checked += delegate
		{
			chkUseMB.IsChecked = true;
			SaveSettings();
		};
		chkSetMB.Unchecked += delegate
		{
			chkUseMB.IsChecked = false;
			SaveSettings();
		};
		txtSetMin.TextChanged += delegate
		{
			if (txtSetMin.Text != txtMin.Text)
			{
				txtMin.Text = txtSetMin.Text;
				SaveSettings();
			}
		};
		txtSetMB.TextChanged += delegate
		{
			if (txtSetMB.Text != txtMB.Text)
			{
				txtMB.Text = txtSetMB.Text;
				SaveSettings();
			}
		};
		if (chkSetTray != null)
		{
			chkSetTray.Checked += delegate
			{
				if (traySyncing)
				{
					return;
				}
				trayOn = true;
				SaveSettings();
				EnsureTrayIcon();
				lblHint.Text = Loc.T("关闭窗口只会缩到托盘；右键托盘图标可以彻底退出");
			};
			chkSetTray.Unchecked += delegate
			{
				if (traySyncing)
				{
					return;
				}
				trayOn = false;
				trayTipped = false;
				SaveSettings();
				DisposeTrayIcon();
			};
		}

				if (chkSetImmersive != null)
		{
			chkSetImmersive.Checked += delegate
			{
				if (immersiveSync)
				{
					return;
				}
				immersiveOn = true;
				SaveSettings();
				ApplyImmersive();
			};
			chkSetImmersive.Unchecked += delegate
			{
				if (immersiveSync)
				{
					return;
				}
				immersiveOn = false;
				SaveSettings();
				ApplyImmersive();
			};
		}

		chkSetAuto.Checked += delegate
		{
			autoWatch = true;
			SaveSettings();
			if (chkWatch != null)
			{
				chkWatch.IsChecked = true;
			}
		};
		chkSetAuto.Unchecked += delegate
		{
			autoWatch = false;
			SaveSettings();
			if (chkWatch != null)
			{
				chkWatch.IsChecked = false;
			}
		};
		if (pillInner != null)
		{
			pillInner.MouseLeftButtonDown += delegate
			{
				innerPlayer = true;
				playerPath = "";
				SaveSettings();
				SyncSetPills();
			};
		}
		if (pillPot != null) pillPot.MouseLeftButtonDown += delegate
		{
			string text = ResolvePlayer();
			if (string.IsNullOrEmpty(text))
			{
				innerPlayer = true;
				playerPath = "";
				if (lblAbout != null)
				{
					lblAbout.Text = Loc.T("没找到 PotPlayer，请先安装它，或直接用「内嵌」。");
				}
			}
			else
			{
				playerPath = text;
				if (lblAbout != null)
				{
					lblAbout.Text = Loc.T("已记下外部播放器。想看外放，用播放窗右上角「外部播放」按钮，双击一律内嵌。");
				}
			}
			SaveSettings();
			SyncSetPills();
		};
		chkSetHq.Checked += delegate
		{
			pvHq = true;
			UpdatePvHqUi();
			SaveSettings();
		};
		chkSetHq.Unchecked += delegate
		{
			pvHq = false;
			UpdatePvHqUi();
			SaveSettings();
		};
		btnSetExport.Click += delegate
		{
			ExportCsv();
		};
		btnSetOpenDir.Click += delegate
		{
			try
			{
				Process.Start("explorer.exe", AppDomain.CurrentDomain.BaseDirectory);
			}
			catch
			{
			}
		};
		btnSetCleanThumb.Click += delegate
		{
			CleanThumbs();
		};
		if (lblDlDir != null)
		{
			lblDlDir.Text = DlDir();
		}
		if (btnSetDlDir != null)
		{
			btnSetDlDir.Click += delegate
			{
				try
				{
					using (System.Windows.Forms.FolderBrowserDialog dlg = new System.Windows.Forms.FolderBrowserDialog())
					{
						dlg.Description = Loc.T("选择网页视频的保存位置");
						dlg.SelectedPath = DlDir();
						if (dlg.ShowDialog() == System.Windows.Forms.DialogResult.OK)
						{
							dlDir = dlg.SelectedPath;
							if (lblDlDir != null) { lblDlDir.Text = dlDir; }
							SaveSettings();
						}
					}
				}
				catch (Exception ex)
				{
				}
			};
		}
		if (btnSetOpenDl != null)
		{
			btnSetOpenDl.Click += delegate
			{
				try
				{
					Directory.CreateDirectory(DlDir());
					Process.Start("explorer.exe", DlDir());
				}
				catch
				{
				}
			};
		}
		txtLanUrl = (System.Windows.Controls.TextBox)Window.FindName("txtLanUrl");
		System.Windows.Controls.Button btnLanSet = (System.Windows.Controls.Button)Window.FindName("btnSetLan");
		if (btnLanSet != null)
		{
			btnLanSet.Click += delegate
			{
				ToggleLanCast();
			};
		}
		Window.Closed += delegate
		{
			LanCast.Stop();
		};
	}

	private static string FindPlaylist(string dir)
	{
		try
		{
			string[] files = Directory.GetFiles(dir, "*.m3u8");
			if (files.Length == 0)
			{
				return null;
			}
			string[] array = files;
			foreach (string text in array)
			{
				if (Path.GetFileName(text).IndexOf("index", StringComparison.OrdinalIgnoreCase) >= 0)
				{
					return text;
				}
			}
			return files[0];
		}
		catch
		{
			return null;
		}
	}

	private static string HlsName(string dir)
	{
		string text = dir.TrimEnd('\\');
		string fileName = Path.GetFileName(text);
		string directoryName = Path.GetDirectoryName(text);
		if (string.IsNullOrEmpty(fileName))
		{
			return text;
		}
		if (!string.IsNullOrEmpty(directoryName))
		{
			string[] hlsClipDirs = HlsClipDirs;
			foreach (string b in hlsClipDirs)
			{
				if (string.Equals(fileName, b, StringComparison.OrdinalIgnoreCase))
				{
					return Path.GetFileName(directoryName);
				}
			}
		}
		return fileName;
	}

	private static double PlaylistSeconds(string m3u8, int depth)
	{
		if (depth > 2)
		{
			return -1.0;
		}
		try
		{
			string[] array = File.ReadAllLines(m3u8, Encoding.UTF8);
			string directoryName = Path.GetDirectoryName(m3u8);
			for (int i = 0; i < array.Length; i++)
			{
				string text = array[i].Trim();
				if (!text.StartsWith("#EXT-X-STREAM-INF", StringComparison.OrdinalIgnoreCase))
				{
					continue;
				}
				for (int j = i + 1; j < array.Length; j++)
				{
					string text2 = array[j].Trim();
					if (text2.Length != 0 && !text2.StartsWith("#"))
					{
						string text3 = Path.Combine(directoryName, text2.Replace('/', '\\'));
						if (!File.Exists(text3))
						{
							return -1.0;
						}
						return PlaylistSeconds(text3, depth + 1);
					}
				}
			}
			double num = 0.0;
			bool flag = false;
			string[] array2 = array;
			foreach (string text4 in array2)
			{
				string text5 = text4.Trim();
				if (text5.StartsWith("#EXTINF:", StringComparison.OrdinalIgnoreCase))
				{
					string text6 = text5.Substring(8);
					int num2 = text6.IndexOf(',');
					if (num2 >= 0)
					{
						text6 = text6.Substring(0, num2);
					}
					double result;
					if (double.TryParse(text6.Trim(), NumberStyles.Any, CultureInfo.InvariantCulture, out result))
					{
						num += result;
						flag = true;
					}
				}
			}
			return flag ? num : (-1.0);
		}
		catch
		{
			return -1.0;
		}
	}

	private Cand BuildHls(string dir, string playlist)
	{
		try
		{
			long num = 0L;
			long num2 = 0L;
			string[] files = Directory.GetFiles(dir, "*", System.IO.SearchOption.AllDirectories);
			foreach (string fileName in files)
			{
				try
				{
					FileInfo fileInfo = new FileInfo(fileName);
					num += fileInfo.Length;
					if (fileInfo.LastWriteTime.Ticks > num2)
					{
						num2 = fileInfo.LastWriteTime.Ticks;
					}
				}
				catch
				{
				}
			}
			if (num <= 0)
			{
				return null;
			}
			Cand cand = new Cand();
			cand.Kind = "h";
			cand.Path = dir;
			cand.Name = HlsName(dir);
			cand.Open = playlist;
			cand.Size = num;
			cand.Ticks = num2;
			cand.Secs = PlaylistSeconds(playlist, 0);
			return cand;
		}
		catch
		{
			return null;
		}
	}

	private void LoadLibrary()
	{
		string libraryPath = LibraryPath;
		if (libraryPath == null || !File.Exists(libraryPath))
		{
			return;
		}
		int num = 0;
		int num2 = 0;
		try
		{
			string[] array = File.ReadAllLines(libraryPath, Encoding.UTF8);
			foreach (string text in array)
			{
				if (text.Trim().Length == 0)
				{
					continue;
				}
				string[] array2 = text.Split('\t');
				if (array2.Length < 6)
				{
					continue;
				}
				string text2 = array2[0];
				long result;
				long result2;
				if (!long.TryParse(array2[1], out result) || !long.TryParse(array2[2], out result2))
				{
					continue;
				}
				double result3;
				if (!double.TryParse(array2[3], NumberStyles.Any, CultureInfo.InvariantCulture, out result3))
				{
					result3 = -1.0;
				}
				bool flag = array2[4].Trim() == "1";
				string text3 = array2[5].Trim();
				long result4 = 0L;
				if (array2.Length > 6)
				{
					long.TryParse(array2[6].Trim(), out result4);
				}
				object value = ((result4 > 0) ? ((object)new DateTime(result4)) : DBNull.Value);
				string value2 = ((result4 > 0) ? (Loc.T("看过 ") + new DateTime(result4).ToString("MM-dd HH:mm")) : "");
				double posSec = 0.0;
				if (array2.Length > 7)
				{
					double.TryParse(array2[7].Trim(), NumberStyles.Any, CultureInfo.InvariantCulture, out posSec);
				}
				string text5 = ((array2.Length > 8) ? Unesc(array2[8]) : "");
				int result5 = 0;
				if (array2.Length > 9)
				{
					int.TryParse(array2[9].Trim(), out result5);
				}
				string text6 = ((array2.Length > 10) ? Unesc(array2[10]) : "");
				if (text3 == "h")
				{
					if (!Directory.Exists(text2))
					{
						num2++;
						continue;
					}
					string text4 = FindPlaylist(text2);
					DataRow dataRow = table.NewRow();
					dataRow["Fav"] = flag;
					dataRow["Name"] = HlsName(text2);
					dataRow["Dur"] = FormatDuration(result3);
					dataRow["Secs"] = ((result3 >= 0.0) ? result3 : 0.0);
					dataRow["MB"] = Math.Round((double)result / 1024.0 / 1024.0, 1);
					dataRow["Bytes"] = result;
					dataRow["Ticks"] = result2;
					dataRow["Modified"] = new DateTime(result2);
					dataRow["Path"] = text2;
					dataRow["Kind"] = "h";
					dataRow["Open"] = text4 ?? "";
					dataRow["Played"] = value;
					dataRow["PlayedShort"] = value2;
					dataRow["Pos"] = posSec;
					dataRow["Tags"] = text5;
					dataRow["Rating"] = result5;
					dataRow["Note"] = text6;
					dataRow["Dl"] = IsInDlDir(text2);
					dataRow["Grp"] = ((array2.Length > 11) ? Unesc(array2[11]) : "");
					int ordv = 0;
					if (array2.Length > 12)
					{
						int.TryParse(array2[12], out ordv);
					}
					dataRow["Ord"] = ordv;
					dataRow["Manual"] = (array2.Length > 13 && array2[13].Trim() == "1");
					table.Rows.Add(dataRow);
					num++;
				}
				else if (!File.Exists(text2))
				{
					num2++;
				}
				else if (!VideoExts.Contains(Path.GetExtension(text2)))
				{
					num2++;
				}
				else
				{
					DataRow dataRow2 = table.NewRow();
					dataRow2["Fav"] = flag;
					dataRow2["Name"] = Path.GetFileName(text2);
					dataRow2["Dur"] = FormatDuration(result3);
					dataRow2["Secs"] = ((result3 >= 0.0) ? result3 : 0.0);
					dataRow2["MB"] = Math.Round((double)result / 1024.0 / 1024.0, 1);
					dataRow2["Bytes"] = result;
					dataRow2["Ticks"] = result2;
					dataRow2["Modified"] = new DateTime(result2);
					dataRow2["Path"] = text2;
					dataRow2["Kind"] = "f";
					dataRow2["Open"] = text2;
					dataRow2["Played"] = value;
					dataRow2["PlayedShort"] = value2;
					dataRow2["Pos"] = posSec;
					dataRow2["Tags"] = text5;
					dataRow2["Rating"] = result5;
					dataRow2["Note"] = text6;
					dataRow2["Dl"] = IsInDlDir(text2);
					dataRow2["Grp"] = ((array2.Length > 11) ? Unesc(array2[11]) : "");
					int ordv2 = 0;
					if (array2.Length > 12)
					{
						int.TryParse(array2[12], out ordv2);
					}
					dataRow2["Ord"] = ordv2;
					dataRow2["Manual"] = (array2.Length > 13 && array2[13].Trim() == "1");
					table.Rows.Add(dataRow2);
					num++;
				}
			}
			table.AcceptChanges();
		}
		catch
		{
		}
		lblHint.Text = ((num == 0) ? Loc.T("待扫描") : (Loc.T("已载入上次结果 ") + num + Loc.T(" 条") + ((num2 > 0) ? ("（" + num2 + Loc.T(" 条已不在原处，已略过）")) : "") + (CriteriaChanged() ? Loc.T("\n扫描条件与上次不同，点上面按钮按新条件重筛（时长走缓存，不会重读）") : Loc.T("\n点上面按钮做增量刷新"))));
	}

	private void SaveLibrary()
	{
		string libraryPath = LibraryPath;
		if (libraryPath == null)
		{
			return;
		}
		if (!backupDone && File.Exists(libraryPath))
		{
			try
			{
				File.Copy(libraryPath, BackupPath, true);
			}
			catch
			{
			}
		}
		backupDone = true;
		try
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (DataRow row in table.Rows)
			{
				stringBuilder.Append((string)row["Path"]).Append('\t').Append(Convert.ToInt64(row["Bytes"]))
					.Append('\t')
					.Append(Convert.ToInt64(row["Ticks"]))
					.Append('\t')
					.Append(Convert.ToDouble(row["Secs"]).ToString("R", CultureInfo.InvariantCulture))
					.Append('\t')
					.Append(((bool)row["Fav"]) ? "1" : "0")
					.Append('\t')
					.Append((string)row["Kind"])
					.Append('\t')
					.Append((row["Played"] == DBNull.Value) ? "0" : ((DateTime)row["Played"]).Ticks.ToString())
					.Append('\t')
					.Append(Convert.ToDouble(row["Pos"]).ToString("F0", CultureInfo.InvariantCulture))
					.Append('\t')
					.Append(Esc((string)row["Tags"]))
					.Append('\t')
					.Append(Convert.ToInt32(row["Rating"]))
					.Append('\t')
					.Append(Esc((string)row["Note"]))
					.Append('\t')
					.Append(Esc((row["Grp"] == DBNull.Value) ? "" : ((string)row["Grp"] ?? "")))
					.Append('\t')
					.Append(((row["Ord"] == DBNull.Value) ? 0 : Convert.ToInt32(row["Ord"])))
					.Append('\t').Append((row["Manual"] == DBNull.Value || !(bool)row["Manual"]) ? "0" : "1")
					.Append('\n');
			}
			File.WriteAllText(libraryPath, stringBuilder.ToString(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
		}
		catch
		{
		}
	}

	public MainWindow()
	{
		ReadLangOnly();
		LoadUi();
		BuildTable();
		BuildDrives();
		WireEvents();
		LoadTheme();
		settingsReady = true;
		ApplyTheme(persist: false);
		LoadLibrary();
		LoadGroups();
		RecomputeHidden();
		BuildGroupNav();
		BuildChips();
		icons.ItemsSource = view;
		UpdateViewMode(persist: false);
		ApplyFilter();
		CleanOldHlsCache();
		ThreadPool.QueueUserWorkItem(delegate
		{
			EnsureMpvEngine();
		});
		chkWatch.IsChecked = autoWatch;
		SetupWatchers();
		Window window = Window;
		EventHandler value = delegate
		{
			Native.SetTitleBar(new WindowInteropHelper(Window).Handle, darkMode);
		};
		window.SourceInitialized += value;
		UpdateStats();
	}

	private void LoadUi()
	{
		Assembly executingAssembly = Assembly.GetExecutingAssembly();
		string xamlText;
		using (Stream stream = executingAssembly.GetManifestResourceStream("ui.xaml"))
		{
			using StreamReader streamReader = new StreamReader(stream, Encoding.UTF8);
			xamlText = Loc.ApplyXaml(streamReader.ReadToEnd());
		}
		Window = (Window)XamlReader.Parse(xamlText);
		grid = (System.Windows.Controls.DataGrid)Window.FindName("grid");
		colPlayed = (DataGridColumn)Window.FindName("colPlayed");
		txtSearch = (System.Windows.Controls.TextBox)Window.FindName("txtSearch");
		txtMin = (System.Windows.Controls.TextBox)Window.FindName("txtMin");
		txtMB = (System.Windows.Controls.TextBox)Window.FindName("txtMB");
		txtCustom = (System.Windows.Controls.TextBox)Window.FindName("txtCustom");
		ph = (TextBlock)Window.FindName("ph");
		phCustom = (TextBlock)Window.FindName("phCustom");
		lblHint = (TextBlock)Window.FindName("lblHint");
		lblSel = (TextBlock)Window.FindName("lblSel");
		lockGate = (Border)Window.FindName("lockGate");
		lblGateTitle = (TextBlock)Window.FindName("lblGateTitle");
		btnGate = (System.Windows.Controls.Button)Window.FindName("btnGate");
		if (btnGate != null)
		{
			btnGate.Click += delegate
			{
				gateOpen = currentFilter;
				gateJustOpened = true;
				ApplyFilter();
				lblHint.Text = Loc.T("已进入隐私列表，离开这个列表后自动重新隐身");
			};
		}
		lblStats = (TextBlock)Window.FindName("lblStats");
		btnDl = (System.Windows.Controls.Button)Window.FindName("btnDl");
		lblDlDir = (TextBlock)Window.FindName("lblDlDir");
		btnSetDlDir = (System.Windows.Controls.Button)Window.FindName("btnSetDlDir");
		btnSetOpenDl = (System.Windows.Controls.Button)Window.FindName("btnSetOpenDl");
		lblRule = (TextBlock)Window.FindName("lblRule");
		chkUseDur = (System.Windows.Controls.CheckBox)Window.FindName("chkUseDur");
		chkUseMB = (System.Windows.Controls.CheckBox)Window.FindName("chkUseMB");
		dName = (TextBlock)Window.FindName("dName");
		dPath = (TextBlock)Window.FindName("dPath");
		dDur = (TextBlock)Window.FindName("dDur");
		dSize = (TextBlock)Window.FindName("dSize");
		dTime = (TextBlock)Window.FindName("dTime");
		dExt = (TextBlock)Window.FindName("dExt");
		dDurBig = (TextBlock)Window.FindName("dDurBig");
		dPlayed = (TextBlock)Window.FindName("dPlayed");
		bar = (System.Windows.Controls.ProgressBar)Window.FindName("bar");
		btnScan = (System.Windows.Controls.Button)Window.FindName("btnScan");
		btnPlay = (System.Windows.Controls.Button)Window.FindName("btnPlay");
		btnReveal = (System.Windows.Controls.Button)Window.FindName("btnReveal");
		btnCopy = (System.Windows.Controls.Button)Window.FindName("btnCopy");
		btnFav = (System.Windows.Controls.Button)Window.FindName("btnFav");
		btnDelete = (System.Windows.Controls.Button)Window.FindName("btnDelete");
		btnBrowse = (System.Windows.Controls.Button)Window.FindName("btnBrowse");
		btnAddVideo = (System.Windows.Controls.Button)Window.FindName("btnAddVideo");
		cboAddGroup = (System.Windows.Controls.ComboBox)Window.FindName("cboAddGroup");
		cmbSort = (System.Windows.Controls.ComboBox)Window.FindName("cmbSort");
		diskPanel = (StackPanel)Window.FindName("diskPanel");
		emptyPanel = (StackPanel)Window.FindName("emptyPanel");
		detailPanel = (FrameworkElement)Window.FindName("detailPanel");
		navAll = (System.Windows.Controls.RadioButton)Window.FindName("navAll");
		navFav = (System.Windows.Controls.RadioButton)Window.FindName("navFav");
		navDl = (System.Windows.Controls.RadioButton)Window.FindName("navDl");
		groupList = (System.Windows.Controls.StackPanel)Window.FindName("groupList");
		btnNewGroup = (System.Windows.Controls.Button)Window.FindName("btnNewGroup");
		lblGroupEmpty = (System.Windows.Controls.TextBlock)Window.FindName("lblGroupEmpty");
		chipBar = (System.Windows.Controls.WrapPanel)Window.FindName("chipBar");
		navLong = (System.Windows.Controls.RadioButton)Window.FindName("navLong");
		navBig = (System.Windows.Controls.RadioButton)Window.FindName("navBig");
		navToday = (System.Windows.Controls.RadioButton)Window.FindName("navToday");
		navRecent = (System.Windows.Controls.RadioButton)Window.FindName("navRecent");
		tagCloud = (System.Windows.Controls.WrapPanel)Window.FindName("tagCloud");
		lblTagEmpty = (System.Windows.Controls.TextBlock)Window.FindName("lblTagEmpty");
		navDupe = (System.Windows.Controls.RadioButton)Window.FindName("navDupe");
		navTop = (System.Windows.Controls.RadioButton)Window.FindName("navTop");
		navLocal = (System.Windows.Controls.RadioButton)Window.FindName("navLocal");
		btnNavFold = (System.Windows.Controls.Button)Window.FindName("btnNavFold");
		lblNavFold = (System.Windows.Controls.TextBlock)Window.FindName("lblNavFold");
		navSubHost = (System.Windows.Controls.StackPanel)Window.FindName("navSubHost");
		colDetail = (System.Windows.Controls.ColumnDefinition)Window.FindName("colDetail");
		detailPane = (System.Windows.FrameworkElement)Window.FindName("detailPane");
		btnDetail = (System.Windows.Controls.Button)Window.FindName("btnDetail");
		if (btnDetail != null)
		{
			btnDetail.Click += delegate
			{
				showDetail = !showDetail;
				ApplyDetail();
				SaveSettings();
			};
		}
		ApplyDetail();
		tagPanel = (System.Windows.Controls.StackPanel)Window.FindName("tagPanel");
		libPanel = (System.Windows.Controls.StackPanel)Window.FindName("libPanel");
		scanBox = (System.Windows.FrameworkElement)Window.FindName("localZone");
		navBili = (System.Windows.Controls.RadioButton)Window.FindName("navBili");
		navDy = (System.Windows.Controls.RadioButton)Window.FindName("navDy");
		navWeb = (System.Windows.Controls.RadioButton)Window.FindName("navWeb");
		urlBar = (System.Windows.Controls.StackPanel)Window.FindName("urlBar");
		btnSaveVid = (System.Windows.Controls.Button)Window.FindName("btnSaveVid");
		if (btnSaveVid != null)
		{
			btnSaveVid.Click += delegate
			{
				SaveCurrentVideo();
			};
		}
		txtUrl = (System.Windows.Controls.TextBox)Window.FindName("txtUrl");
		btnGo = (System.Windows.Controls.Button)Window.FindName("btnGo");
		histHost = (System.Windows.Controls.Grid)Window.FindName("histHost");
		histList = (System.Windows.Controls.ListBox)Window.FindName("histList");
		histTitle = (System.Windows.Controls.TextBlock)Window.FindName("histTitle");
		histCount = (System.Windows.Controls.TextBlock)Window.FindName("histCount");
		btnHistTab = (System.Windows.Controls.Button)Window.FindName("btnHistTab");
		btnHistClear = (System.Windows.Controls.Button)Window.FindName("btnHistClear");
		btnHistClose = (System.Windows.Controls.Button)Window.FindName("btnHistClose");
		btnBmk = (System.Windows.Controls.Button)Window.FindName("btnBmk");
		if (btnDl != null)
		{
			btnDl.Click += delegate
			{
				ShowDlOverlay();
			};
		}
		btnHist = (System.Windows.Controls.Button)Window.FindName("btnHist");
		if (btnHist != null)
		{
			btnHist.Click += delegate
			{
				ShowHistOverlay(false);
			};
		}
		if (btnHistTab != null)
		{
			btnHistTab.Click += delegate
			{
				ShowHist(!histIsBmk);
			};
		}
		if (btnHistClose != null)
		{
			btnHistClose.Click += delegate
			{
				CloseHist();
			};
		}
		if (btnHistClear != null)
		{
			btnHistClear.Click += delegate
			{
				try
				{
					string text9 = HistFilePath(histIsBmk);
					if (File.Exists(text9))
					{
						File.WriteAllText(text9, "", new UTF8Encoding(false));
					}
				}
				catch
				{
				}
				ShowHist(histIsBmk);
			};
		}
		if (btnBmk != null)
		{
			btnBmk.Click += delegate
			{
				ToggleBookmark();
			};
		}
		if (histList != null)
		{
			histList.MouseDoubleClick += delegate
			{
				try
				{
					System.Data.DataRowView dataRowView = histList.SelectedItem as System.Data.DataRowView;
					if (dataRowView == null)
					{
						return;
					}
					string text9 = (string)dataRowView["Url"];
					CloseHist();
					if (webView != null && webView.CoreWebView2 != null)
					{
						webView.CoreWebView2.Navigate(text9);
					}
				}
				catch (Exception ex9)
				{
					MpvLog("hist open err: " + ex9.Message);
				}
			};
		}
		if (navWeb != null)
		{
			navWeb.Checked += delegate
			{
				OpenWebPage("gen");
			};
			navWeb.PreviewMouseDown += delegate
			{
				HideWebPage();
			};
		}
		if (btnGo != null)
		{
			btnGo.Click += delegate
			{
				GoAddress();
			};
		}
		if (txtUrl != null)
		{
			txtUrl.KeyDown += delegate(object ks, System.Windows.Input.KeyEventArgs ke)
			{
				if (ke.Key == System.Windows.Input.Key.Enter)
				{
					GoAddress();
				}
			};
		}
		webHost = (System.Windows.Controls.Grid)Window.FindName("webHost");
		webViewSlot = (System.Windows.Controls.Grid)Window.FindName("webViewSlot");
		tabStack = (System.Windows.Controls.StackPanel)Window.FindName("tabStack");
		tabStrip = (System.Windows.Controls.Border)Window.FindName("tabStrip");
		rowTabStrip = (System.Windows.Controls.RowDefinition)Window.FindName("rowTabStrip");
		webTitle = (System.Windows.Controls.TextBlock)Window.FindName("webTitle");
		webState = (System.Windows.Controls.TextBlock)Window.FindName("webState");
		btnWebBack = (System.Windows.Controls.Button)Window.FindName("btnWebBack");
		btnWebHome = (System.Windows.Controls.Button)Window.FindName("btnWebHome");
		btnWebReload = (System.Windows.Controls.Button)Window.FindName("btnWebReload");
		btnNewTab = (System.Windows.Controls.Button)Window.FindName("btnNewTab");
		cmbRate = (System.Windows.Controls.ComboBox)Window.FindName("cmbRate");
		txtTags = (System.Windows.Controls.TextBox)Window.FindName("txtTags");
		txtNote = (System.Windows.Controls.TextBox)Window.FindName("txtNote");
		btnExport = (System.Windows.Controls.Button)Window.FindName("btnExport");
		btnPreview = (System.Windows.Controls.Button)Window.FindName("btnPreview");
		chkWatch = (System.Windows.Controls.CheckBox)Window.FindName("chkWatch");
		previewHost = (Border)Window.FindName("previewHost");
		pvPlayer = (MediaElement)Window.FindName("pvPlayer");
		pvSeek = (Slider)Window.FindName("pvSeek");
		pvTime = (TextBlock)Window.FindName("pvTime");
		pvTitle = (TextBlock)Window.FindName("pvTitle");
		btnPvPlay = (System.Windows.Controls.Button)Window.FindName("btnPvPlay");
		btnPvClose = (System.Windows.Controls.Button)Window.FindName("btnPvClose");
		btnPvPot = (System.Windows.Controls.Button)Window.FindName("btnPvPot");
		btnPvHq = (System.Windows.Controls.Button)Window.FindName("btnPvHq");
		btnPvMute = (System.Windows.Controls.Button)Window.FindName("btnPvMute");
		btnPvSpeed = (System.Windows.Controls.Button)Window.FindName("btnPvSpeed");
		btnPvFull = (System.Windows.Controls.Button)Window.FindName("btnPvFull");
		pvVol = (Slider)Window.FindName("pvVol");
		pvVolLabel = (TextBlock)Window.FindName("pvVolLabel");
		pvVolText = (TextBlock)Window.FindName("pvVolText");
		pvOsdText = (TextBlock)Window.FindName("pvOsdText");
		popPvVol = (System.Windows.Controls.Primitives.Popup)Window.FindName("popPvVol");
		popPvSpeed = (System.Windows.Controls.Primitives.Popup)Window.FindName("popPvSpeed");
		popPvOsd = (System.Windows.Controls.Primitives.Popup)Window.FindName("popPvOsd");
		pvTopBar = (Border)Window.FindName("pvTopBar");
		pvCtrlBar = (Border)Window.FindName("pvCtrlBar");
		pvSpeedPanel = (StackPanel)Window.FindName("pvSpeedPanel");
		InitPvTimers();
		UpdatePvHqUi();
		rootGrid = (Grid)Window.FindName("rootGrid");
		chromeRoot = (Grid)Window.FindName("chromeRoot");
		titleBar = (Border)Window.FindName("titleBar");
		btnMin = (Border)Window.FindName("btnMin");
		btnMax = (Border)Window.FindName("btnMax");
		btnClose = (Border)Window.FindName("btnClose");
		maxGlyph = (TextBlock)Window.FindName("maxGlyph");
		centerGrid = (Grid)Window.FindName("centerGrid");
		btnTheme = (System.Windows.Controls.Button)Window.FindName("btnTheme");
		btnView = (System.Windows.Controls.Button)Window.FindName("btnView");
		icons = (System.Windows.Controls.ListBox)Window.FindName("icons");
		gridHost = (Border)Window.FindName("gridHost");
		iconHost = (Border)Window.FindName("iconHost");
		setMask = (Grid)Window.FindName("setMask");
		setPanel = (Border)Window.FindName("setPanel");
		btnSetClose = (Border)Window.FindName("btnSetClose");
		pillLight = (Border)Window.FindName("pillLight");
		pillDark = (Border)Window.FindName("pillDark");
		pillRowComfort = (Border)Window.FindName("pillRowComfort");
		pillRowDense = (Border)Window.FindName("pillRowDense");
		pillInner = (Border)Window.FindName("pillInner");
		pillPot = (Border)Window.FindName("pillPot");
		pillLightT = (TextBlock)Window.FindName("pillLightT");
		pillHomeWetab = (Border)Window.FindName("pillHomeWetab");
		pillHomeLocal = (Border)Window.FindName("pillHomeLocal");
		pillHomeWetabT = (TextBlock)Window.FindName("pillHomeWetabT");
		pillHomeLocalT = (TextBlock)Window.FindName("pillHomeLocalT");
		txtSetHome = (System.Windows.Controls.TextBox)Window.FindName("txtSetHome");
		btnSetHomeGo = (System.Windows.Controls.Button)Window.FindName("btnSetHomeGo");
		if (pillHomeWetab != null)
		{
			pillHomeWetab.MouseLeftButtonDown += delegate { SetHome("https://web.wetab.link/"); };
		}
		if (pillHomeLocal != null)
		{
			pillHomeLocal.MouseLeftButtonDown += delegate { SetHome(""); };
		}
		if (txtSetHome != null)
		{
			txtSetHome.LostFocus += delegate { SetHome(txtSetHome.Text); };
			txtSetHome.KeyDown += delegate(object snd, System.Windows.Input.KeyEventArgs ke)
			{
				if (ke.Key == System.Windows.Input.Key.Enter)
				{
					SetHome(txtSetHome.Text);
					ke.Handled = true;
				}
			};
		}
		if (btnSetHomeGo != null)
		{
			btnSetHomeGo.Click += delegate
			{
				try
				{
					if (webView != null && webView.CoreWebView2 != null)
					{
						webView.CoreWebView2.Navigate(string.IsNullOrEmpty(webHomeUrl) ? HomePage.UrlPath() : webHomeUrl);
					}
				}
				catch
				{
				}
			};
		}
		RefreshHomePills();
		pillDarkT = (TextBlock)Window.FindName("pillDarkT");
		pillRowComfortT = (TextBlock)Window.FindName("pillRowComfortT");
		pillRowDenseT = (TextBlock)Window.FindName("pillRowDenseT");
		pillInnerT = (TextBlock)Window.FindName("pillInnerT");
		pillPotT = (TextBlock)Window.FindName("pillPotT");
		lblAbout = (TextBlock)Window.FindName("lblAbout");
		pillLangZh = (Border)Window.FindName("pillLangZh");
		pillLangEn = (Border)Window.FindName("pillLangEn");
		pillLangZhT = (TextBlock)Window.FindName("pillLangZhT");
		pillLangEnT = (TextBlock)Window.FindName("pillLangEnT");
		btnCheckUpdate = (System.Windows.Controls.Button)Window.FindName("btnCheckUpdate");
		btnApplyLang = (System.Windows.Controls.Button)Window.FindName("btnApplyLang");
		lblCond = (TextBlock)Window.FindName("lblCond");
		chkSetThumb = (System.Windows.Controls.CheckBox)Window.FindName("chkSetThumb");
		chkSetDur = (System.Windows.Controls.CheckBox)Window.FindName("chkSetDur");
		chkSetMB = (System.Windows.Controls.CheckBox)Window.FindName("chkSetMB");
		chkSetAuto = (System.Windows.Controls.CheckBox)Window.FindName("chkSetAuto");
		chkSetHq = (System.Windows.Controls.CheckBox)Window.FindName("chkSetHq");
		chkSetTray = (System.Windows.Controls.CheckBox)Window.FindName("chkSetTray");
		colNav = (System.Windows.Controls.ColumnDefinition)Window.FindName("colNav");
		rowTitle = (System.Windows.Controls.RowDefinition)Window.FindName("rowTitle");
		rowTool = (System.Windows.Controls.RowDefinition)Window.FindName("rowTool");
		rowStatus = (System.Windows.Controls.RowDefinition)Window.FindName("rowStatus");
		rowWebBar = (System.Windows.Controls.RowDefinition)Window.FindName("rowWebBar");
		navPane = (System.Windows.Controls.Border)Window.FindName("navPane");
		navHot = (System.Windows.Controls.Border)Window.FindName("navHot");
		barHot = (System.Windows.Controls.Border)Window.FindName("barHot");
		statusBar = (System.Windows.Controls.Border)Window.FindName("statusBar");
		webBar = (System.Windows.Controls.Border)Window.FindName("webBar");
		toolRowContent = (System.Windows.Controls.StackPanel)Window.FindName("toolRowContent");
		chkSetImmersive = (System.Windows.Controls.CheckBox)Window.FindName("chkSetImmersive");
		navSlide = (System.Windows.Media.TranslateTransform)Window.FindName("navSlide");
		navPull = (System.Windows.Controls.Border)Window.FindName("navPull");
		WireImmersive();
		txtSetMin = (System.Windows.Controls.TextBox)Window.FindName("txtSetMin");
		txtSetMB = (System.Windows.Controls.TextBox)Window.FindName("txtSetMB");
		btnSetExport = (System.Windows.Controls.Button)Window.FindName("btnSetExport");
		btnSetOpenDir = (System.Windows.Controls.Button)Window.FindName("btnSetOpenDir");
		btnSetCleanThumb = (System.Windows.Controls.Button)Window.FindName("btnSetCleanThumb");
		btnDedupe = (System.Windows.Controls.Button)Window.FindName("btnDedupe");
		if (btnDedupe != null)
		{
			btnDedupe.Click += delegate
			{
				DedupeAll();
			};
		}
		ApplyListDensity();
		UpdateThumbCols();
		UpdateCondLabel();
		WireSettingsPanel();
		WireDropAndShot();
		WireHoverPreview();
	}

	private void BuildTable()
	{
		table = new DataTable("Videos");
		table.Columns.Add("Fav", typeof(bool));
		table.Columns.Add("Name", typeof(string));
		table.Columns.Add("Dur", typeof(string));
		table.Columns.Add("Secs", typeof(double));
		table.Columns.Add("MB", typeof(double));
		table.Columns.Add("Modified", typeof(DateTime));
		table.Columns.Add("Path", typeof(string));
		table.Columns.Add("Bytes", typeof(long));
		table.Columns.Add("Ticks", typeof(long));
		table.Columns.Add("Kind", typeof(string));
		table.Columns.Add("Open", typeof(string));
		table.Columns.Add("Thumb", typeof(object));
		table.Columns.Add("ThumbW", typeof(double));
		table.Columns.Add("ThumbPad", typeof(Thickness));
		table.Columns.Add("Played", typeof(DateTime));
		table.Columns.Add("PlayedShort", typeof(string));
		table.Columns.Add("Pos", typeof(double));
		table.Columns.Add("Tags", typeof(string));
		table.Columns.Add("Rating", typeof(int));
		table.Columns.Add("Note", typeof(string));
		table.Columns.Add("Py", typeof(string));
		table.Columns.Add("Dl", typeof(bool));
		table.Columns.Add("Grp", typeof(string));
		table.Columns.Add("Hid", typeof(bool));
		table.Columns.Add("Ord", typeof(int));
		table.Columns.Add("Manual", typeof(bool));
		table.Columns["MB"].DefaultValue = 0.0;
		table.Columns["Secs"].DefaultValue = 0.0;
		table.Columns["Bytes"].DefaultValue = 0L;
		table.Columns["Ticks"].DefaultValue = 0L;
		table.Columns["Kind"].DefaultValue = "f";
		table.Columns["Open"].DefaultValue = "";
		table.Columns["Pos"].DefaultValue = 0.0;
		table.Columns["Tags"].DefaultValue = "";
		table.Columns["Rating"].DefaultValue = 0;
		table.Columns["Note"].DefaultValue = "";
		table.Columns["Py"].DefaultValue = "";
		table.Columns["Dl"].DefaultValue = false;
		table.Columns["Grp"].DefaultValue = "";
		table.Columns["Hid"].DefaultValue = false;
		table.Columns["Ord"].DefaultValue = 0;
		table.Columns["Manual"].DefaultValue = false;
		table.Columns["ThumbW"].DefaultValue = 48.0;
		table.Columns["ThumbPad"].DefaultValue = new Thickness(0.0, 0.0, 9.0, 0.0);
		table.RowChanged += delegate(object s0, DataRowChangeEventArgs e)
		{
			if (thumbColGuard || e.Action != DataRowAction.Add)
			{
				return;
			}
			thumbColGuard = true;
			try
			{
				e.Row["ThumbW"] = (showThumb ? 48.0 : 0.0);
				e.Row["ThumbPad"] = (showThumb ? new Thickness(0.0, 0.0, 9.0, 0.0) : new Thickness(0.0));
				e.Row["Py"] = PyInitials((e.Row["Name"] as string) ?? "");
			}
			catch
			{
			}
			finally
			{
				thumbColGuard = false;
			}
		};
		view = table.DefaultView;
		view.Sort = "MB DESC";
		grid.ItemsSource = view;
		RebuildPy();
	}

	private void RebuildPy()
	{
		try
		{
			foreach (DataRow row in table.Rows)
			{
				string text = (row["Name"] as string) ?? "";
				if (((row["Py"] as string) ?? "").Length == 0 && text.Length > 0)
				{
					row["Py"] = PyInitials(text);
				}
			}
			table.AcceptChanges();
		}
		catch
		{
		}
	}

	private void BuildDrives()
	{
		DriveInfo[] drives = DriveInfo.GetDrives();
		foreach (DriveInfo driveInfo in drives)
		{
			if (driveInfo.IsReady && (driveInfo.DriveType == DriveType.Fixed || driveInfo.DriveType == DriveType.Removable))
			{
				System.Windows.Controls.CheckBox checkBox = new System.Windows.Controls.CheckBox();
				checkBox.Style = (Style)Window.Resources["DiskCheck"];
				checkBox.Content = driveInfo.Name.TrimEnd('\\') + Loc.T("  ·  剩 ") + SizeText(driveInfo.AvailableFreeSpace);
				checkBox.Tag = driveInfo.RootDirectory.FullName;
				checkBox.IsChecked = driveInfo.DriveType == DriveType.Fixed;
				System.Windows.Controls.CheckBox checkBox2 = checkBox;
				diskPanel.Children.Add(checkBox2);
				driveBoxes.Add(checkBox2);
			}
		}
	}

	private void WireEvents()
	{
		grid.SelectionChanged += delegate
		{
			ShowDetail();
			if (iconMode && !syncGuard && icons.SelectedItem != grid.SelectedItem)
			{
				syncGuard = true;
				icons.SelectedItem = grid.SelectedItem;
				icons.ScrollIntoView(grid.SelectedItem);
				syncGuard = false;
			}
		};
		grid.MouseDoubleClick += delegate
		{
			DataRowView dataRowView6 = CurrentRow();
			if (dataRowView6 != null)
			{
				PlayRow(dataRowView6);
			}
		};
		grid.PreviewMouseLeftButtonUp += delegate(object s, MouseButtonEventArgs e)
		{
			if (e.OriginalSource is TextBlock textBlock && !(textBlock.Text != "★"))
			{
				DataRowView dataRowView5 = CurrentRow();
				if (dataRowView5 != null)
				{
					dataRowView5["Fav"] = !(bool)dataRowView5["Fav"];
					table.AcceptChanges();
					SaveLibrary();
					ShowDetail();
					ApplyFilter();
				}
			}
		};
		btnPlay.Click += delegate
		{
			DataRowView dataRowView4 = CurrentRow();
			if (dataRowView4 != null)
			{
				PlayRow(dataRowView4);
			}
		};
		btnReveal.Click += delegate
		{
			DataRowView dataRowView3 = CurrentRow();
			if (dataRowView3 != null)
			{
				bool flag = (string)dataRowView3["Kind"] == "h";
				string text = (string)dataRowView3["Path"];
				if (flag)
				{
					if (Directory.Exists(text))
					{
						Process.Start("explorer.exe", "\"" + text + "\"");
					}
				}
				else if (File.Exists(text))
				{
					Process.Start("explorer.exe", "/select,\"" + text + "\"");
				}
			}
		};
		btnCopy.Click += delegate
		{
			DataRowView dataRowView2 = CurrentRow();
			if (dataRowView2 == null)
			{
				return;
			}
			try
			{
				System.Windows.Clipboard.SetText((string)dataRowView2["Path"]);
			}
			catch
			{
			}
		};
		btnFav.Click += delegate
		{
			DataRowView dataRowView = CurrentRow();
			if (dataRowView != null)
			{
				dataRowView["Fav"] = !(bool)dataRowView["Fav"];
				table.AcceptChanges();
				SaveLibrary();
				ShowDetail();
				ApplyFilter();
			}
		};
		btnDelete.Click += delegate
		{
			DeleteCurrent();
		};
		btnScan.Click += delegate
		{
			StartScan();
		};
		btnBrowse.Click += delegate
		{
			BrowseFolder();
		};
		btnAddVideo.Click += delegate
		{
			ManualAddVideos();
		};
		btnTheme.Click += delegate
		{
			darkMode = !darkMode;
			ApplyTheme(persist: true);
		};
		btnMin.MouseLeftButtonUp += delegate
		{
			Window.WindowState = WindowState.Minimized;
		};
		if (titleBar != null)
		{
			btnMin.MouseLeftButtonDown += delegate(object s, System.Windows.Input.MouseButtonEventArgs e)
			{
				e.Handled = true;
			};
			btnMax.MouseLeftButtonDown += delegate(object s, System.Windows.Input.MouseButtonEventArgs e)
			{
				e.Handled = true;
			};
			btnClose.MouseLeftButtonDown += delegate(object s, System.Windows.Input.MouseButtonEventArgs e)
			{
				e.Handled = true;
			};
			titleBar.MouseLeftButtonDown += delegate(object s, System.Windows.Input.MouseButtonEventArgs e)
			{
				try
				{
					if (e.ClickCount == 2)
					{
						Window.WindowState = (Window.WindowState == WindowState.Maximized) ? WindowState.Normal : WindowState.Maximized;
					}
					else if (e.ButtonState == System.Windows.Input.MouseButtonState.Pressed)
					{
						Window.DragMove();
					}
				}
				catch
				{
				}
			};
		}
		btnMax.MouseLeftButtonUp += delegate
		{
			Window.WindowState = (Window.WindowState == WindowState.Maximized) ? WindowState.Normal : WindowState.Maximized;
		};
		btnClose.MouseLeftButtonUp += delegate
		{
			Window.Close();
		};
		Window.StateChanged += delegate
		{
			try
			{
				if (Window.WindowState == WindowState.Minimized)
				{
					PauseAllViews();
				}
				else if (webShowing)
				{
					ResumeView(webView);
				}
				if (maxGlyph != null)
				{
					maxGlyph.Text = ((Window.WindowState == WindowState.Maximized) ? "❐" : "□");
					if (webView != null)
					{
						webView.InvalidateMeasure();
						webView.UpdateLayout();
					}
				}
				if (chromeRoot != null)
				{
					chromeRoot.Margin = new Thickness(0.0);
				}
			}
			catch
			{
			}
		};
		chkUseDur.Checked += delegate
		{
			SyncRule();
		};
		chkUseDur.Unchecked += delegate
		{
			SyncRule();
		};
		chkUseMB.Checked += delegate
		{
			SyncRule();
		};
		chkUseMB.Unchecked += delegate
		{
			SyncRule();
		};
		txtMin.LostFocus += delegate
		{
			if (settingsReady)
			{
				SaveSettings();
			}
		};
		txtMB.LostFocus += delegate
		{
			if (settingsReady)
			{
				SaveSettings();
			}
		};
		SyncRule();
		btnView.Click += delegate
		{
			iconMode = !iconMode;
			UpdateViewMode(persist: true);
		};
		icons.SelectionChanged += delegate
		{
			if (!syncGuard && icons.SelectedItem is DataRowView selectedItem)
			{
				syncGuard = true;
				grid.SelectedItem = selectedItem;
				syncGuard = false;
				ShowDetail();
			}
		};
		icons.MouseDoubleClick += delegate
		{
			if (icons.SelectedItem is DataRowView r)
			{
				PlayRow(r);
			}
		};
		txtSearch.GotFocus += delegate
		{
			ph.Visibility = Visibility.Collapsed;
		};
		txtSearch.LostFocus += delegate
		{
			if (string.IsNullOrWhiteSpace(txtSearch.Text))
			{
				ph.Visibility = Visibility.Visible;
			}
		};
		txtSearch.TextChanged += delegate
		{
			ApplyFilter();
		};
		txtSearch.KeyDown += delegate(object s0, System.Windows.Input.KeyEventArgs e)
		{
			if (e.Key != System.Windows.Input.Key.Enter)
			{
				return;
			}
			string text = txtSearch.Text.Trim();
			if (!IsLink(text))
			{
				return;
			}
			e.Handled = true;
			txtSearch.Text = "";
			PlayUrl(text);
		};
		lblZone = (System.Windows.Controls.TextBlock)Window.FindName("lblZone");
		lblSort = (System.Windows.Controls.TextBlock)Window.FindName("lblSort");
		btnOpenLink = (System.Windows.Controls.Button)Window.FindName("btnOpenLink");
		if (btnOpenLink != null)
		{
			btnOpenLink.Click += delegate
			{
				string text = "";
				try
				{
					if (System.Windows.Clipboard.ContainsText())
					{
						text = System.Windows.Clipboard.GetText();
					}
				}
				catch
				{
				}
				if (IsLink(text))
				{
					PlayUrl(text);
					return;
				}
				System.Windows.Controls.Primitives.Popup popup = (System.Windows.Controls.Primitives.Popup)Window.FindName("popLink");
				System.Windows.Controls.TextBox textBox = (System.Windows.Controls.TextBox)Window.FindName("txtLinkIn");
				if (popup != null && textBox != null)
				{
					popup.PlacementTarget = btnOpenLink;
					textBox.Text = "";
					popup.IsOpen = true;
					textBox.Focus();
				}
			};
		}
		System.Windows.Controls.Button button = (System.Windows.Controls.Button)Window.FindName("btnLinkGo");
		if (button != null)
		{
			button.Click += delegate
			{
				SubmitLinkInput();
			};
		}
		System.Windows.Controls.TextBox textBox2 = (System.Windows.Controls.TextBox)Window.FindName("txtLinkIn");
		if (textBox2 != null)
		{
			textBox2.KeyDown += delegate(object s8, System.Windows.Input.KeyEventArgs e8)
			{
				if (e8.Key == System.Windows.Input.Key.Enter)
				{
					e8.Handled = true;
					SubmitLinkInput();
				}
			};
		}
		txtCustom.GotFocus += delegate
		{
			phCustom.Visibility = Visibility.Collapsed;
		};
		txtCustom.LostFocus += delegate
		{
			if (string.IsNullOrWhiteSpace(txtCustom.Text))
			{
				phCustom.Visibility = Visibility.Visible;
			}
		};
		navAll.Checked += delegate
		{
			HideWebPage();
			currentFilter = "all";
			ApplyFilter();
		};
		navDl.Checked += delegate
		{
			HideWebPage();
			AdoptDlDir();
			currentFilter = "dl";
			cmbSort.SelectedIndex = 2;
			ApplyFilter();
		};
		navFav.Checked += delegate
		{
			HideWebPage();
			currentFilter = "fav";
			ApplyFilter();
		};
		navLong.Checked += delegate
		{
			HideWebPage();
			currentFilter = "long";
			ApplyFilter();
		};
		navBig.Checked += delegate
		{
			HideWebPage();
			currentFilter = "big";
			ApplyFilter();
		};
		navRecent.Checked += delegate
		{
			HideWebPage();
			currentFilter = "recent";
			cmbSort.SelectedIndex = 4;
			ApplyFilter();
		};
		navToday.Checked += delegate
		{
			HideWebPage();
			currentFilter = "today";
			ApplyFilter();
		};
		navDupe.Checked += delegate
		{
			HideWebPage();
			currentFilter = "dupe";
			ApplyFilter();
		};
		navTop.Checked += delegate
		{
			HideWebPage();
			currentFilter = "top";
			ApplyFilter();
		};
		navLocal.Checked += delegate
		{
			if (navAll != null && navAll.IsChecked != true)
			{
				navAll.IsChecked = true;
			}
			else
			{
				currentFilter = "all";
				ApplyFilter();
			}
			HideWebPage();
		};
		System.Windows.Controls.RadioButton[] navSubs = new System.Windows.Controls.RadioButton[9] { navAll, navDl, navFav, navLong, navBig, navRecent, navToday, navDupe, navTop };
		foreach (System.Windows.Controls.RadioButton radioButton in navSubs)
		{
			radioButton.PreviewMouseDown += delegate
			{
				HideWebPage();
			};
		}
		navLocal.PreviewMouseDown += delegate
		{
			HideWebPage();
		};
		if (btnNewGroup != null)
		{
			btnNewGroup.Click += delegate
			{
				CreateGroup();
			};
		}
		btnNavFold.Click += delegate
		{
			navSubOpen = !navSubOpen;
			ApplyLocalZone();
		};
		navBili.Checked += delegate
		{
			OpenWebPage("bili");
		};
		navDy.Checked += delegate
		{
			OpenWebPage("dy");
		};
		btnWebBack.Click += delegate
		{
			try
			{
				if (webView != null && webView.CoreWebView2.CanGoBack)
				{
					webView.CoreWebView2.GoBack();
				}
			}
			catch
			{
			}
		};
		btnWebHome.Click += delegate
		{
			try
			{
				if (webView != null)
				{
					webView.CoreWebView2.Navigate((webWhich == "dy") ? "https://www.douyin.com/" : (webWhich == "gen" ? (string.IsNullOrEmpty(webHomeUrl) ? HomePage.UrlPath() : webHomeUrl) : "https://www.bilibili.com/"));
				}
			}
			catch
			{
			}
		};
		btnWebReload.Click += delegate
		{
			try
			{
				if (webView != null)
				{
					webView.CoreWebView2.Reload();
				}
			}
			catch
			{
			}
		};
		btnNewTab.Click += delegate
		{
			try
			{
				AddGenTab(string.IsNullOrEmpty(webHomeUrl) ? HomePage.UrlPath() : webHomeUrl);
			}
			catch
			{
			}
		};
		cmbRate.SelectionChanged += delegate
		{
			SaveMeta();
		};
		txtTags.LostFocus += delegate
		{
			SaveMeta();
		};
		txtNote.LostFocus += delegate
		{
			SaveMeta();
		};
		btnExport.Click += delegate
		{
			ExportCsv();
		};
		btnPreview.Click += delegate
		{
			PreviewRow(CurrentRow());
		};
		btnPvPlay.Click += delegate
		{
			try
			{
				if (mpvActive)
				{
					mpvPaused = !mpvPaused;
					SendMpv(mpvPaused ? "{\"command\":[\"set_property\",\"pause\",true]}" : "{\"command\":[\"set_property\",\"pause\",false]}");
					btnPvPlay.Content = (mpvPaused ? "▶" : "⏸");
					return;
				}
				if (pvPlayer.IsBuffering || btnPvPlay.Content as string == "⏸")
				{
					pvPlayer.Pause();
					btnPvPlay.Content = "▶";
				}
				else
				{
					pvPlayer.Play();
					btnPvPlay.Content = "⏸";
				}
			}
			catch
			{
			}
		};
		btnPvClose.Click += delegate
		{
			ClosePreview(save: true);
			if (returnToWeb && webHost != null)
			{
				webHost.Visibility = Visibility.Visible;
				returnToWeb = false;
				if (webWhich == "dy")
				{
					navDy.IsChecked = true;
				}
				else if (webWhich == "bili")
				{
					navBili.IsChecked = true;
				}
			}
		};
		pvVol.ValueChanged += delegate
		{
			if (Math.Abs(pvVolume - pvVol.Value) < 0.01)
			{
				return;
			}
			pvVolume = pvVol.Value;
			if (pvVolume > 0.0)
			{
				pvMuted = false;
			}
			RefreshPvVolumeUi();
			ApplyPvVolume();
		};
		btnPvMute.Click += delegate
		{
			pvMuted = !pvMuted;
			RefreshPvVolumeUi();
			ApplyPvVolume();
		};
		SetupPvSpeedPanel();
		pvVolLabel.MouseEnter += delegate
		{
			OpenPvVolPop();
		};
		btnPvMute.MouseEnter += delegate
		{
			OpenPvVolPop();
		};
		btnPvSpeed.MouseEnter += delegate
		{
			OpenPvSpeedPop();
		};
		btnPvSpeed.Click += delegate
		{
			OpenPvSpeedPop();
		};
		pvVolLabel.MouseLeftButtonUp += delegate
		{
			OpenPvVolPop();
		};
		pvVolLabel.MouseLeave += delegate
		{
			ScheduleClosePvPop();
		};
		btnPvMute.MouseLeave += delegate
		{
			ScheduleClosePvPop();
		};
		btnPvSpeed.MouseLeave += delegate
		{
			ScheduleClosePvPop();
		};
		if (popPvVol.Child != null)
		{
			popPvVol.Child.MouseEnter += delegate
			{
				pvPopTimer.Stop();
			};
			popPvVol.Child.MouseLeave += delegate
			{
				ScheduleClosePvPop();
			};
		}
		if (popPvSpeed.Child != null)
		{
			popPvSpeed.Child.MouseEnter += delegate
			{
				pvPopTimer.Stop();
			};
			popPvSpeed.Child.MouseLeave += delegate
			{
				ScheduleClosePvPop();
			};
		}
		btnPvFull.Click += delegate
		{
			TogglePvFull();
		};
		pvSeek.PreviewMouseWheel += delegate(object s, System.Windows.Input.MouseWheelEventArgs e)
		{
			if (previewHost.Visibility != Visibility.Visible)
			{
				return;
			}
			if (e.Delta > 0)
			{
				SetPvVolume(pvVolume + 5.0);
			}
			else
			{
				SetPvVolume(pvVolume - 5.0);
			}
			e.Handled = true;
		};
		btnPvHq.Click += delegate
		{
			pvHq = !pvHq;
			SaveSettings();
			UpdatePvHqUi();
			ShowPvOsd(pvHq ? Loc.T("⚡ 画质增强 已开启") : Loc.T("画质增强 已关闭"));
			DataRowView curRow = previewRow;
			if (curRow != null && mpvActive)
			{
				ClosePreview(save: true);
				PreviewRow(curRow);
			}
		};
		pvSeek.AddHandler(System.Windows.UIElement.PreviewMouseLeftButtonDownEvent, new MouseButtonEventHandler(delegate
		{
			pvDragging = true;
		}));
		pvSeek.AddHandler(System.Windows.UIElement.PreviewMouseLeftButtonUpEvent, new MouseButtonEventHandler(delegate
		{
			pvDragging = false;
			try
			{
				if (mpvActive)
				{
					SendMpv("{\"command\":[\"seek\"," + pvSeek.Value.ToString("0.###", CultureInfo.InvariantCulture) + ",\"absolute\"]}");
					return;
				}
				if (pvPlayer.Source != null)
				{
					pvPlayer.Position = TimeSpan.FromSeconds(pvSeek.Value);
				}
			}
			catch
			{
			}
		}));
		pvSeek.ValueChanged += delegate
		{
			if (pvSeekInternal || !pvDragging)
			{
				return;
			}
			if (true)
			{
				try
				{
					if (mpvActive)
					{
						SendMpv("{\"command\":[\"seek\"," + pvSeek.Value.ToString("0.###", CultureInfo.InvariantCulture) + ",\"absolute\"]}");
						mpvPos = pvSeek.Value;
						ShowPvOsd("⏩ " + PvClock(pvSeek.Value) + " / " + PvClock(mpvDur));
					}
					else if (pvPlayer.Source != null)
					{
						pvPlayer.Position = TimeSpan.FromSeconds(pvSeek.Value);
					}
				}
				catch
				{
				}
			}
		};
		pvPlayer.MediaEnded += delegate
		{
			PlayNextAuto();
		};
		pvPlayer.MediaOpened += delegate
		{
			PreviewOpened();
		};
		pvPlayer.MediaFailed += delegate
		{
			PreviewFailed();
		};
		chkWatch.Checked += delegate
		{
			autoWatch = true;
			if (settingsReady)
			{
				SaveSettings();
				SetupWatchers();
			}
		};
		chkWatch.Unchecked += delegate
		{
			autoWatch = false;
			if (settingsReady)
			{
				SaveSettings();
				SetupWatchers();
				lblHint.Text = Loc.T("自动追踪已关闭");
			}
		};
		cmbSort.SelectionChanged += delegate
		{
			switch (cmbSort.SelectedIndex)
			{
			case 0:
				view.Sort = "MB DESC";
				break;
			case 1:
				view.Sort = "Secs DESC";
				break;
			case 2:
				view.Sort = "Modified DESC";
				break;
			case 3:
				view.Sort = "Name ASC";
				break;
			case 4:
				view.Sort = "Played DESC";
				break;
			case 5:
				view.Sort = "Rating DESC, MB DESC";
				break;
			case 6:
				EnsureOrdValues();
				view.Sort = "Ord ASC";
				lblHint.Text = Loc.T("手动排序：在表格里按住某一行上下拖动，松手即改顺序");
				break;
			}
			if (colPlayed != null)
			{
				colPlayed.Visibility = ((cmbSort.SelectedIndex == 4) ? Visibility.Visible : Visibility.Collapsed);
			}
			ApplyFilter();
		};
		txtMin.TextChanged += delegate
		{
			if (settingsReady)
			{
				ApplyFilter();
			}
		};
		txtMB.TextChanged += delegate
		{
			if (settingsReady)
			{
				ApplyFilter();
			}
		};
		grid.AllowDrop = true;
		grid.PreviewMouseLeftButtonDown += delegate(object s0, MouseButtonEventArgs e0)
		{
			dragOrdRow = null;
			if (cmbSort.SelectedIndex != 6)
			{
				return;
			}
			DataGridRow r0 = FindRow(e0.OriginalSource as DependencyObject);
			if (r0 != null)
			{
				dragOrdRow = (r0.Item as DataRowView);
				dragOrdPoint = e0.GetPosition(grid);
			}
		};
		grid.PreviewMouseMove += delegate(object s1, System.Windows.Input.MouseEventArgs e1)
		{
			if (dragOrdRow == null || cmbSort.SelectedIndex != 6 || e1.LeftButton != MouseButtonState.Pressed)
			{
				return;
			}
			System.Windows.Point p1 = e1.GetPosition(grid);
			if (Math.Abs(p1.Y - dragOrdPoint.Y) < 8.0 && Math.Abs(p1.X - dragOrdPoint.X) < 8.0)
			{
				return;
			}
			DataRowView dv0 = dragOrdRow;
			dragOrdRow = null;
			try
			{
				System.Windows.DragDrop.DoDragDrop(grid, dv0, System.Windows.DragDropEffects.Move);
			}
			catch
			{
			}
		};
		grid.DragOver += delegate(object s2, System.Windows.DragEventArgs e2)
		{
			e2.Effects = ((cmbSort.SelectedIndex == 6) ? System.Windows.DragDropEffects.Move : System.Windows.DragDropEffects.None);
			e2.Handled = true;
		};
		grid.Drop += delegate(object s3, System.Windows.DragEventArgs e3)
		{
			try
			{
				if (cmbSort.SelectedIndex != 6)
				{
					return;
				}
				DataRowView dv1 = e3.Data.GetData(typeof(DataRowView)) as DataRowView;
				if (dv1 == null)
				{
					return;
				}
				System.Windows.Point p3 = e3.GetPosition(grid);
				DataGridRow r3 = FindRow(grid.InputHitTest(p3) as DependencyObject);
				if (r3 == null)
				{
					return;
				}
				DataRowView dv3 = r3.Item as DataRowView;
				if (dv3 == null || object.ReferenceEquals(dv3, dv1))
				{
					return;
				}
				System.Windows.Point mid = r3.TranslatePoint(new System.Windows.Point(0.0, r3.ActualHeight / 2.0), grid);
				ReorderRows(dv1, dv3, p3.Y > mid.Y);
			}
			catch
			{
			}
		};
		grid.SelectionMode = DataGridSelectionMode.Extended;
		icons.SelectionMode = System.Windows.Controls.SelectionMode.Extended;
		grid.SelectionChanged += delegate
		{
			ShowSelCount();
		};
		icons.SelectionChanged += delegate
		{
			ShowSelCount();
		};
		grid.PreviewMouseRightButtonDown += delegate(object s, MouseButtonEventArgs e)
		{
			SelectUnderMouse(e.OriginalSource as DependencyObject);
		};
		icons.PreviewMouseRightButtonDown += delegate(object s, MouseButtonEventArgs e)
		{
			SelectUnderMouse(e.OriginalSource as DependencyObject);
		};
		BuildRowMenu();
		System.Windows.Input.KeyEventHandler handler = delegate(object s, System.Windows.Input.KeyEventArgs e)
		{
			if (txtSearch.IsKeyboardFocusWithin || txtCustom.IsKeyboardFocusWithin || txtMin.IsKeyboardFocusWithin || txtMB.IsKeyboardFocusWithin)
			{
				return;
			}
			if (e.Key == System.Windows.Input.Key.Escape && previewHost.Visibility == Visibility.Visible)
			{
				if (pvFull)
				{
					ExitPvFull();
				}
				else
				{
					ClosePreview(save: true);
				}
				e.Handled = true;
				return;
			}
			if (previewHost.Visibility == Visibility.Visible)
			{
				bool shift = (System.Windows.Input.Keyboard.Modifiers & System.Windows.Input.ModifierKeys.Shift) == System.Windows.Input.ModifierKeys.Shift;
				double num = shift ? 30.0 : 5.0;
				if (e.Key == System.Windows.Input.Key.Right)
				{
					SeekPreviewBy(num);
					e.Handled = true;
					return;
				}
				if (e.Key == System.Windows.Input.Key.Left)
				{
					SeekPreviewBy(0.0 - num);
					e.Handled = true;
					return;
				}
				if (e.Key == System.Windows.Input.Key.Up)
				{
					SetPvVolume(pvVolume + 5.0);
					e.Handled = true;
					return;
				}
				if (e.Key == System.Windows.Input.Key.Down)
				{
					SetPvVolume(pvVolume - 5.0);
					e.Handled = true;
					return;
				}
				if (e.Key == System.Windows.Input.Key.M)
				{
					btnPvMute.RaiseEvent(new RoutedEventArgs(System.Windows.Controls.Primitives.ButtonBase.ClickEvent));
					e.Handled = true;
					return;
				}
				if (e.Key == System.Windows.Input.Key.F)
				{
					TogglePvFull();
					e.Handled = true;
					return;
				}
				if (e.Key == System.Windows.Input.Key.OemOpenBrackets)
				{
					StepPvSpeed(-1);
					e.Handled = true;
					return;
				}
				if (e.Key == System.Windows.Input.Key.OemCloseBrackets)
				{
					StepPvSpeed(1);
					e.Handled = true;
					return;
				}
			}
			if (e.Key == System.Windows.Input.Key.MediaPlayPause)
			{
				if (previewHost.Visibility == Visibility.Visible)
				{
					btnPvPlay.RaiseEvent(new RoutedEventArgs(System.Windows.Controls.Primitives.ButtonBase.ClickEvent));
				}
				else
				{
					DataRowView dataRowViewMedia = CurrentRow();
					if (dataRowViewMedia != null)
					{
						PlayRow(dataRowViewMedia);
					}
				}
				e.Handled = true;
				return;
			}
			if (e.Key == System.Windows.Input.Key.MediaNextTrack && previewHost.Visibility == Visibility.Visible)
			{
				SeekPreviewBy(10.0);
				e.Handled = true;
				return;
			}
			if (e.Key == System.Windows.Input.Key.MediaPreviousTrack && previewHost.Visibility == Visibility.Visible)
			{
				SeekPreviewBy(-10.0);
				e.Handled = true;
				return;
			}
			if (e.Key == System.Windows.Input.Key.Space && previewHost.Visibility == Visibility.Visible)
			{
				btnPvPlay.RaiseEvent(new RoutedEventArgs(System.Windows.Controls.Primitives.ButtonBase.ClickEvent));
				e.Handled = true;
				return;
			}
			if (e.Key == System.Windows.Input.Key.Space || e.Key == System.Windows.Input.Key.Enter)
			{
				DataRowView dataRowView7 = CurrentRow();
				if (dataRowView7 != null)
				{
					PlayRow(dataRowView7);
					e.Handled = true;
				}
			}
			else if (e.Key == System.Windows.Input.Key.A && (System.Windows.Input.Keyboard.Modifiers & System.Windows.Input.ModifierKeys.Control) == System.Windows.Input.ModifierKeys.Control && !webShowing && !txtSearch.IsKeyboardFocusWithin)
			{
				SelectAllRows();
				e.Handled = true;
			}
			else if (cmbSort != null && cmbSort.SelectedIndex == 6 && (System.Windows.Input.Keyboard.Modifiers & System.Windows.Input.ModifierKeys.Control) == System.Windows.Input.ModifierKeys.Control && (e.Key == System.Windows.Input.Key.Up || e.Key == System.Windows.Input.Key.Down))
			{
				MoveRowBy((e.Key == System.Windows.Input.Key.Up) ? (-1) : 1);
				e.Handled = true;
			}
			else if (e.Key == System.Windows.Input.Key.Delete)
			{
				DeleteSelected();
				e.Handled = true;
			}
			else if (e.Key == System.Windows.Input.Key.F2)
			{
				RenameSelected();
				e.Handled = true;
			}
		};
		Window.PreviewKeyDown += handler;
		Window.PreviewKeyDown += delegate(object s9, System.Windows.Input.KeyEventArgs e9)
		{
			if (!webShowing || webWhich != "gen")
			{
				return;
			}
			if ((System.Windows.Input.Keyboard.Modifiers & System.Windows.Input.ModifierKeys.Control) != System.Windows.Input.ModifierKeys.Control)
			{
				return;
			}
			if (e9.Key == System.Windows.Input.Key.T)
			{
				e9.Handled = true;
				AddGenTab(string.IsNullOrEmpty(webHomeUrl) ? HomePage.UrlPath() : webHomeUrl);
			}
			else if (e9.Key == System.Windows.Input.Key.W)
			{
				e9.Handled = true;
				CloseGenTab(genActive);
			}
		};
		Window.Closing += delegate(object sender, System.ComponentModel.CancelEventArgs ce)
		{
			if (trayOn && !trayQuit)
			{
				ce.Cancel = true;
				HideToTray();
				return;
			}
			DisposeTrayIcon();
			FinishPlayTrack();
			StopMpv();
			HoverStop();
			try
			{
				if (pvTimer != null)
				{
					pvTimer.Stop();
				}
				pvPlayer.Stop();
				pvPlayer.Source = null;
				for (int i = 0; i < watchers.Count; i++)
				{
					watchers[i].EnableRaisingEvents = false;
					watchers[i].Dispose();
				}
				watchers.Clear();
			}
			catch
			{
			}
		};
		cmbSort.SelectedIndex = 0;
	}

	private void SubmitLinkInput()
	{
		try
		{
			System.Windows.Controls.TextBox textBox = (System.Windows.Controls.TextBox)Window.FindName("txtLinkIn");
			System.Windows.Controls.Primitives.Popup popup = (System.Windows.Controls.Primitives.Popup)Window.FindName("popLink");
			if (textBox == null)
			{
				return;
			}
			string text = textBox.Text.Trim();
			if (!IsLink(text))
			{
				System.Windows.MessageBox.Show(Loc.T("这个不太像视频链接。\n\n支持：B站 / 抖音网页链接（自动解析），以及 .m3u8 / .mp4 等直链。"), Loc.T("影匣"));
				return;
			}
			if (popup != null)
			{
				popup.IsOpen = false;
			}
			textBox.Text = "";
			PlayUrl(text);
		}
		catch (Exception ex)
		{
			MpvLog("link input err: " + ex.Message);
		}
	}

	private void WireImmersive()
	{
		immTimer = new System.Windows.Threading.DispatcherTimer();
		immTimer.Interval = TimeSpan.FromMilliseconds(80.0);
		immTimer.Tick += delegate
		{
			ImmTick();
		};
		immTimer.Start();
	}

	private bool ImmCursor(out int cx, out int cy, out int l, out int t, out int r, out int b)
	{
		cx = 0;
		cy = 0;
		l = 0;
		t = 0;
		r = 0;
		b = 0;
		try
		{
			POINT pOINT = default(POINT);
			if (!GetCursorPos(out pOINT))
			{
				return false;
			}
			IntPtr handle = new System.Windows.Interop.WindowInteropHelper(Window).Handle;
			if (handle == IntPtr.Zero)
			{
				return false;
			}
			RECT rECT = default(RECT);
			if (!GetWindowRect(handle, out rECT))
			{
				return false;
			}
			cx = pOINT.x;
			cy = pOINT.y;
			l = rECT.left;
			t = rECT.top;
			r = rECT.right;
			b = rECT.bottom;
			return true;
		}
		catch
		{
			return false;
		}
	}

	private bool ImmPos(out double dx, out bool inWin)
	{
		dx = 9999.0;
		inWin = false;
		try
		{
			POINT pOINT = default(POINT);
			if (!GetCursorPos(out pOINT))
			{
				return false;
			}
			System.Windows.Point point = Window.PointFromScreen(new System.Windows.Point((double)pOINT.x, (double)pOINT.y));
			dx = point.X;
			inWin = (point.X >= 0.0 && point.Y >= 0.0 && point.X < Window.ActualWidth && point.Y < Window.ActualHeight);
			return true;
		}
		catch
		{
			return false;
		}
	}

	private bool ImmMouseInNav()
	{
		double dx;
		bool inWin;
		if (!ImmPos(out dx, out inWin))
		{
			return false;
		}
		return inWin && dx < 214.0;
	}

private void ImmTick()
	{
		if (navHot == null || barHot == null)
		{
			return;
		}
		if (pvFull)
		{
			return;
		}
		if (!webShowing || !immersiveOn || winFull)
		{
			if (!navShown)
			{
				ShowNavNow();
			}
			if (rowTool != null && rowTool.Height.Value < 1.0)
			{
				ShowBarNow();
			}
			immNavWait = System.DateTime.MinValue;
			return;
		}
		int cx;
		int cy;
		int l;
		int t;
		int r;
		int b;
		if (!ImmCursor(out cx, out cy, out l, out t, out r, out b))
		{
			return;
		}
		bool inWin = (cx >= l && cx < r && cy >= t && cy < b);
		System.DateTime now = System.DateTime.Now;
		double scale = (double)(r - l) / Math.Max(1.0, (Window.ActualWidth > 1.0) ? Window.ActualWidth : 1.0);
		if (scale < 0.2)
		{
			scale = 1.0;
		}
		double dx;
		bool _posIn;
		if (!ImmPos(out dx, out _posIn))
		{
			dx = 9999.0;
		}
		inWin = _posIn;
		bool navOpen = navShown;
		if (inWin && dx < 16.0)
		{
			if (!navOpen)
			{
				ShowNavNow();
			}
			immNavWait = System.DateTime.MinValue;
		}
		else if (navOpen && (inWin && dx < 214.0
			|| (navPane != null && navPane.IsMouseOver)))
		{
			immNavWait = System.DateTime.MinValue;
		}
		else if (navOpen)
		{
			if (immNavWait == System.DateTime.MinValue)
			{
				immNavWait = now;
			}
			else if ((now - immNavWait).TotalMilliseconds >= 1000.0)
			{
				HideNavNow();
				immNavWait = System.DateTime.MinValue;
			}
		}
		else
		{
			immNavWait = System.DateTime.MinValue;
		}
	}

	private void AnimateNav(bool open)
	{
		if (navPane == null)
		{
			return;
		}
		navShown = open;
		navPane.Visibility = Visibility.Visible;
		if (navSlide != null)
		{
			System.Windows.Media.Animation.CubicEase cubicEase = new System.Windows.Media.Animation.CubicEase();
			cubicEase.EasingMode = System.Windows.Media.Animation.EasingMode.EaseInOut;
			System.Windows.Media.Animation.DoubleAnimation doubleAnimation = new System.Windows.Media.Animation.DoubleAnimation(open ? 0.0 : -208.0, TimeSpan.FromMilliseconds(290.0));
			doubleAnimation.EasingFunction = cubicEase;
			navSlide.BeginAnimation(System.Windows.Media.TranslateTransform.XProperty, doubleAnimation);
			if (navPull != null)
			{
				System.Windows.Media.Animation.DoubleAnimation doubleAnimation2 = new System.Windows.Media.Animation.DoubleAnimation(open ? 0.0 : 0.60, TimeSpan.FromMilliseconds(290.0));
				doubleAnimation2.EasingFunction = cubicEase;
				navPull.BeginAnimation(UIElement.OpacityProperty, doubleAnimation2);
			}
		}
		AnimateNavCol(open ? 208.0 : 9.0);
	}

	private void AnimateNavCol(double target)
	{
		if (colNav == null)
		{
			return;
		}
		navColFrom = colNav.Width.Value;
		navColTo = target;
		navColStart = System.DateTime.Now;
		if (navAnimTimer == null)
		{
			navAnimTimer = new System.Windows.Threading.DispatcherTimer();
			navAnimTimer.Interval = TimeSpan.FromMilliseconds(16.0);
			navAnimTimer.Tick += delegate
			{
				NavColTick();
			};
		}
		if (!navAnimTimer.IsEnabled)
		{
			navAnimTimer.Start();
		}
	}

	private void NavColTick()
	{
		double num = (System.DateTime.Now - navColStart).TotalMilliseconds / Math.Max(1.0, (double)navColMs);
		if (num >= 1.0)
		{
			num = 1.0;
			navAnimTimer.Stop();
		}
		double num2 = ((num < 0.5) ? (4.0 * num * num * num) : (1.0 - Math.Pow(-2.0 * num + 2.0, 3.0) / 2.0));
		if (colNav != null)
		{
			colNav.Width = new GridLength(navColFrom + (navColTo - navColFrom) * num2);
		}
	}

	private void HideNavNow()
	{
		AnimateNav(false);
		if (navHot != null)
		{
			navHot.Visibility = ((webShowing && immersiveOn && !winFull) ? Visibility.Visible : Visibility.Collapsed);
		}
	}

	private void ShowNavNow()
	{
		AnimateNav(true);
		if (navHot != null)
		{
			navHot.Visibility = Visibility.Collapsed;
		}
	}

	private void HideBarNow()
	{
		if (rowTitle != null)
		{
			rowTitle.Height = new GridLength(0.0);
		}
		if (rowTool != null)
		{
			rowTool.Height = new GridLength(0.0);
		}
		if (rowWebBar != null)
		{
			rowWebBar.Height = new GridLength(0.0);
		}
		if (rowStatus != null)
		{
			rowStatus.Height = new GridLength(0.0);
		}
		if (barHot != null)
		{
			barHot.Visibility = ((webShowing && immersiveOn && !winFull) ? Visibility.Visible : Visibility.Collapsed);
		}
	}

	private void ShowBarNow()
	{
		if (rowTitle != null)
		{
			rowTitle.Height = new GridLength(40.0);
		}
		if (rowTool != null)
		{
			rowTool.Height = new GridLength(webShowing ? 0.0 : 62.0);
		}
		if (rowWebBar != null)
		{
			rowWebBar.Height = GridLength.Auto;
		}
		if (rowStatus != null)
		{
			rowStatus.Height = new GridLength(webShowing ? 0.0 : 34.0);
		}
		if (barHot != null)
		{
			barHot.Visibility = Visibility.Collapsed;
		}
	}

	private void ApplyImmersive()
	{
		if (navHot == null || barHot == null)
		{
			return;
		}
		if (rowTitle != null && !winFull)
		{
			rowTitle.Height = new GridLength(40.0);
		}
		if (rowTool != null && !winFull)
		{
			rowTool.Height = new GridLength(webShowing ? 0.0 : 62.0);
		}
		if (rowStatus != null && !winFull)
		{
			rowStatus.Height = new GridLength(webShowing ? 0.0 : 34.0);
		}
		immNavWait = System.DateTime.MinValue;
		if (!(webShowing && immersiveOn && !winFull))
		{
			navHot.Visibility = Visibility.Collapsed;
			ShowNavNow();
			return;
		}
		if (!navShown)
		{
			HideNavNow();
		}
		else
		{
			immNavWait = System.DateTime.MinValue;
		}
	}

	private void EnterWindowFull()
	{
		if (winFull)
		{
			return;
		}
		winFull = true;
		if (immTimer != null)
		{
			immTimer.Stop();
		}
		HideNavNow();
		if (navAnimTimer != null)
		{
			navAnimTimer.Stop();
		}
		if (colNav != null)
		{
			colNav.Width = new GridLength(0.0);
		}
		HideBarNow();
		if (navHot != null)
		{
			navHot.Visibility = Visibility.Collapsed;
		}
		if (barHot != null)
		{
			barHot.Visibility = Visibility.Collapsed;
		}
		try
		{
			IntPtr handle = new System.Windows.Interop.WindowInteropHelper(Window).Handle;
			RECT rECT = default(RECT);
			GetWindowRect(handle, out rECT);
			prevRectPhys = rECT;
			prevWinState = Window.WindowState;
			prevTopmost = Window.Topmost;
			Native.SetFullScreen(handle, true);
			Window.Topmost = true;
			MpvLog("web full: on");
		}
		catch (Exception ex)
		{
			MpvLog("web full on err: " + ex.Message);
		}
	}

	private void ExitWindowFull()
	{
		if (!winFull)
		{
			return;
		}
		winFull = false;
		try
		{
			IntPtr handle = new System.Windows.Interop.WindowInteropHelper(Window).Handle;
			Native.LeaveFullScreen(handle, prevWinState == WindowState.Maximized);
			Window.Topmost = prevTopmost;
			if (prevWinState != WindowState.Maximized)
			{
				int num = prevRectPhys.right - prevRectPhys.left;
				int num2 = prevRectPhys.bottom - prevRectPhys.top;
				if (num >= 320 && num2 >= 240)
				{
					SetWindowPos(handle, IntPtr.Zero, prevRectPhys.left, prevRectPhys.top, num, num2, 20u);
				}
			}
			if (immTimer != null && !immTimer.IsEnabled)
			{
				immTimer.Start();
			}
			ApplyImmersive();
			ShowBarNow();
			MpvLog("web full: off");
		}
		catch (Exception ex)
		{
			MpvLog("web full off err: " + ex.Message);
		}
	}

	[System.Runtime.InteropServices.DllImport("user32.dll")]
	private static extern bool GetCursorPos(out POINT lpPoint);

	[System.Runtime.InteropServices.DllImport("user32.dll")]
	private static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

	[System.Runtime.InteropServices.DllImport("user32.dll")]
	private static extern bool GetWindowRect(IntPtr hWnd, out RECT lpRect);

	[System.Runtime.InteropServices.DllImport("user32.dll")]
	private static extern IntPtr MonitorFromWindow(IntPtr hwnd, uint flags);

	[System.Runtime.InteropServices.DllImport("user32.dll")]
	private static extern bool GetMonitorInfo(IntPtr hMonitor, ref MONITORINFO lpmi);

	[System.Runtime.InteropServices.DllImport("user32.dll")]
	private static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int x, int y, int cx, int cy, uint uFlags);

	[System.Runtime.InteropServices.StructLayout(System.Runtime.InteropServices.LayoutKind.Sequential)]
	private struct POINT
	{
		public int x;

		public int y;
	}

	[System.Runtime.InteropServices.StructLayout(System.Runtime.InteropServices.LayoutKind.Sequential)]
	private struct MONITORINFO
	{
		public int cbSize;

		public RECT rcMonitor;

		public RECT rcWork;

		public uint dwFlags;
	}

	[System.Runtime.InteropServices.StructLayout(System.Runtime.InteropServices.LayoutKind.Sequential)]
	private struct RECT
	{
		public int left;

		public int top;

		public int right;

		public int bottom;
	}

	private static System.Drawing.Icon TrayIco()
	{
		try
		{
			System.Drawing.Icon icon = System.Drawing.Icon.ExtractAssociatedIcon(System.Reflection.Assembly.GetExecutingAssembly().Location);
			if (icon != null)
			{
				return icon;
			}
		}
		catch
		{
		}
		return System.Drawing.SystemIcons.Application;
	}

	private void EnsureTrayIcon()
	{
		if (trayIcon != null)
		{
			try
			{
				trayIcon.Visible = true;
			}
			catch
			{
			}
			return;
		}
		try
		{
			System.Windows.Forms.NotifyIcon notifyIcon = new System.Windows.Forms.NotifyIcon();
			notifyIcon.Icon = TrayIco();
			notifyIcon.Text = Loc.T("影匣");
			System.Windows.Forms.ContextMenuStrip menu = new System.Windows.Forms.ContextMenuStrip();
			System.Windows.Forms.ToolStripMenuItem showItem = new System.Windows.Forms.ToolStripMenuItem(Loc.T("显示主窗口"));
			showItem.Click += delegate
			{
				ShowFromTray();
			};
			System.Windows.Forms.ToolStripMenuItem quitItem = new System.Windows.Forms.ToolStripMenuItem(Loc.T("退出影匣"));
			quitItem.Click += delegate
			{
				QuitFromTray();
			};
			menu.Items.Add(showItem);
			menu.Items.Add(new System.Windows.Forms.ToolStripSeparator());
			menu.Items.Add(quitItem);
			notifyIcon.ContextMenuStrip = menu;
			notifyIcon.MouseClick += delegate(object clickSender, System.Windows.Forms.MouseEventArgs clickArgs)
			{
				if (clickArgs.Button == System.Windows.Forms.MouseButtons.Left)
				{
					ShowFromTray();
				}
			};

			notifyIcon.DoubleClick += delegate
			{
				ShowFromTray();
			};
			notifyIcon.BalloonTipTitle = Loc.T("影匣还在后台");
			notifyIcon.BalloonTipText = Loc.T("双击托盘图标回到窗口，右键可以彻底退出。");
			notifyIcon.Visible = true;
			trayIcon = notifyIcon;
		}
		catch (Exception ex)
		{
			MpvLog("tray init err: " + ex.Message);
		}
	}

	private void DisposeTrayIcon()
	{
		if (trayIcon == null)
		{
			return;
		}
		try
		{
			trayIcon.Visible = false;
			trayIcon.Dispose();
		}
		catch
		{
		}
		trayIcon = null;
	}

	private void HideToTray()
	{
		try
		{
			Window.Hide();
			PauseAllViews();
			EnsureTrayIcon();
			if (trayIcon != null && !trayTipped)
			{
				trayIcon.ShowBalloonTip(2800);
				trayTipped = true;
			}
			MpvLog("tray: window hidden");
		}
		catch (Exception ex)
		{
			MpvLog("tray hide err: " + ex.Message);
		}
	}

	private void ShowFromTray()
	{
		try
		{
			Window.Show();
			if (Window.WindowState == WindowState.Minimized)
			{
				Window.WindowState = WindowState.Normal;
			}
			ResumeView(webView);
			Window.Activate();
			Window.Topmost = true;
			Window.Topmost = false;
			Window.Focus();
			MpvLog("tray: window shown");
		}
		catch (Exception ex)
		{
			MpvLog("tray show err: " + ex.Message);
		}
	}

	private void QuitFromTray()
	{
		trayQuit = true;
		DisposeTrayIcon();
		try
		{
			Window.Show();
			Window.Close();
		}
		catch
		{
			Environment.Exit(0);
		}
	}

	private static string SizeText(double bytes)
	{
		if (bytes >= 1073741824.0)
		{
			return (bytes / 1024.0 / 1024.0 / 1024.0).ToString("N1") + " GB";
		}
		if (bytes >= 1048576.0)
		{
			return (bytes / 1024.0 / 1024.0).ToString("N0") + " MB";
		}
		if (bytes >= 1024.0)
		{
			return (bytes / 1024.0).ToString("N0") + " KB";
		}
		return (long)bytes + " B";
	}

	private static string FormatDuration(double secs)
	{
		if (secs < 0.0)
		{
			return "—";
		}
		TimeSpan timeSpan = TimeSpan.FromSeconds(secs);
		if (timeSpan.TotalHours >= 1.0)
		{
			return string.Format("{0}:{1:00}:{2:00}", (int)Math.Floor(timeSpan.TotalHours), timeSpan.Minutes, timeSpan.Seconds);
		}
		return string.Format("{0:00}:{1:00}", timeSpan.Minutes, timeSpan.Seconds);
	}

	private static void DoEvents()
	{
		DispatcherFrame frame = new DispatcherFrame();
		Dispatcher.CurrentDispatcher.BeginInvoke(DispatcherPriority.Background, (Action)delegate
		{
			frame.Continue = false;
		});
		Dispatcher.PushFrame(frame);
	}

	private double ShellDuration(string dir, string name)
	{
		try
		{
			if (shellApp == null)
			{
				Type typeFromProgID = Type.GetTypeFromProgID("Shell.Application");
				if (typeFromProgID == null)
				{
					return -1.0;
				}
				shellApp = Activator.CreateInstance(typeFromProgID);
			}
			object value;
			if (!nsCache.TryGetValue(dir, out value))
			{
				value = shellApp.Namespace(dir);
				nsCache[dir] = value;
			}
			if (value == null)
			{
				return -1.0;
			}
			dynamic val = value;
			dynamic val2 = val.ParseName(name);
			if (val2 == null)
			{
				return -1.0;
			}
			object obj = val2.ExtendedProperty("System.Media.Duration");
			if (obj == null)
			{
				return -1.0;
			}
			return Convert.ToDouble(obj) / 10000000.0;
		}
		catch
		{
			return -1.0;
		}
	}

	private List<string> CollectDirs(string root, ref int scanned, Action<string> tick)
	{
		List<string> list = new List<string>();
		Stack<string> stack = new Stack<string>();
		stack.Push(root);
		while (stack.Count > 0)
		{
			string text = stack.Pop();
			list.Add(text);
			scanned++;
			if (scanned % 200 == 0)
			{
				tick(Loc.T("正在枚举目录… 已看 ") + scanned + Loc.T(" 个"));
			}
			string[] array;
			try
			{
				array = Directory.GetDirectories(text);
			}
			catch
			{
				array = new string[0];
			}
			string[] array2 = array;
			foreach (string text2 in array2)
			{
				bool flag = false;
				string[] skipFragments = SkipFragments;
				foreach (string value in skipFragments)
				{
					if (text2.IndexOf(value, StringComparison.OrdinalIgnoreCase) >= 0)
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					stack.Push(text2);
				}
			}
		}
		return list;
	}

	private void UpdateViewMode(bool persist)
	{
		gridHost.Visibility = (iconMode ? Visibility.Collapsed : Visibility.Visible);
		iconHost.Visibility = ((!iconMode) ? Visibility.Collapsed : Visibility.Visible);
		btnView.Content = (iconMode ? Loc.T("▤ 列表视图") : Loc.T("▦ 图标视图"));
		StartThumbs();
		if (persist)
		{
			SaveSettings();
		}
	}

	private void StartThumbs()
	{
		if (thumbTimer == null)
		{
			thumbTimer = new DispatcherTimer
			{
				Interval = TimeSpan.FromMilliseconds(70.0)
			};
			thumbTimer.Tick += delegate
			{
				PumpThumbs();
			};
		}
		thumbTimer.Start();
	}

	private void StopThumbs()
	{
		if (thumbTimer != null)
		{
			thumbTimer.Stop();
		}
	}

	private int thumbRunning;

	private int thumbReady;

	private static readonly object thumbHeavyLock = new object();

	private void PumpThumbs()
	{
		bool flag = gridHost != null && gridHost.Visibility == Visibility.Visible;
		if (!iconMode && !flag)
		{
			StopThumbs();
			return;
		}
		if (thumbRunning >= 2)
		{
			return;
		}
		DataRowView dataRowView = null;
		foreach (DataRowView item in view)
		{
			if (!thumbTried.Contains((string)item["Path"]))
			{
				dataRowView = item;
				break;
			}
		}
		if (dataRowView == null)
		{
			StopThumbs();
			return;
		}
		string text = (string)dataRowView["Path"];
		thumbTried.Add(text);
		long ticks = 0L;
		try
		{
			ticks = Convert.ToInt64(dataRowView["Ticks"]);
		}
		catch
		{
		}
		string kind = (string)dataRowView["Kind"];
		double secsRow = 0.0;
		try
		{
			secsRow = Convert.ToDouble(dataRowView["Secs"]);
		}
		catch
		{
		}
		DataRowView row = dataRowView;
		string path = text;
		thumbRunning++;
		System.Threading.Tasks.Task.Factory.StartNew((Action)delegate
		{
			BitmapSource bs = null;
			try
			{
				if (kind == "h")
				{
					bs = HlsThumb(path, secsRow, ThumbCachePath(path, ticks));
				}
				else
				{
					bs = LoadThumbCore(path, ticks, secsRow);
				}
			}
			catch
			{
			}
			System.Windows.Application app = System.Windows.Application.Current;
			if (app == null)
			{
				thumbRunning--;
				return;
			}
			app.Dispatcher.BeginInvoke(System.Windows.Threading.DispatcherPriority.Background, new Action(delegate
			{
				try
				{
					row["Thumb"] = ((bs != null) ? bs : LoadThumb(row));
				}
				catch
				{
				}
				thumbRunning--;
				try
				{
					if (bs != null)
					{
						thumbReady++;
					}
					if (lblHint != null && iconMode)
					{
						int num3 = view.Count;
						int num4 = thumbTried.Count;
						if (num4 >= num3)
						{
							lblHint.Text = Loc.T("缩略图 ") + thumbReady + " / " + num3 + Loc.T(" · 已扫完并存盘（thumbs 文件夹，下次秒开）");
						}
						else
						{
							lblHint.Text = Loc.T("缩略图 ") + thumbReady + " / " + num3 + Loc.T(" · 已扫 ") + num4 + Loc.T(" 条，生成一张存一张，关掉也不丢");
						}
					}
				}
				catch
				{
				}
			}));
		});
	}

	private string ThumbCachePath(string path, long ticks)
	{
		try
		{
			string text = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "thumbs");
			if (!Directory.Exists(text))
			{
				Directory.CreateDirectory(text);
			}
			using SHA1 sHA = SHA1.Create();
			byte[] array = sHA.ComputeHash(Encoding.UTF8.GetBytes(path + "|" + ticks));
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < 8; i++)
			{
				stringBuilder.Append(array[i].ToString("x2"));
			}
			return Path.Combine(text, stringBuilder.ToString() + ".jpg");
		}
		catch
		{
			return null;
		}
	}

	private BitmapSource LoadThumb(DataRowView r)
	{
		try
		{
			string text0 = (string)r["Path"];
			double secs = 0.0;
			try
			{
				secs = Convert.ToDouble(r["Secs"]);
			}
			catch
			{
			}
			long ticks0 = Convert.ToInt64(r["Ticks"]);
			if ((string)r["Kind"] == "h")
			{
				return HlsThumb(text0, secs, ThumbCachePath(text0, ticks0));
			}
			return LoadThumbCore(text0, ticks0, secs);
		}
		catch
		{
			return null;
		}
	}

	private static bool ThumbMissed(string cachePath)
	{
		if (string.IsNullOrEmpty(cachePath))
		{
			return false;
		}
		try
		{
			string path = cachePath + ".miss";
			if (!File.Exists(path))
			{
				return false;
			}
			return DateTime.Now - File.GetLastWriteTime(path) < TimeSpan.FromDays(7.0);
		}
		catch
		{
			return false;
		}
	}

	private static void MarkThumbMiss(string cachePath)
	{
		if (string.IsNullOrEmpty(cachePath))
		{
			return;
		}
		try
		{
			File.WriteAllText(cachePath + ".miss", DateTime.Now.ToString("s"));
		}
		catch
		{
		}
	}

	private BitmapSource HlsThumb(string path, double secs, string cachePath)
	{
		if (cachePath != null && File.Exists(cachePath))
		{
			return HlsThumbCore(path, secs, cachePath);
		}
		if (ThumbMissed(cachePath))
		{
			return null;
		}
		BitmapSource bitmapSource = HlsThumbCore(path, secs, cachePath);
		if (bitmapSource == null)
		{
			MarkThumbMiss(cachePath);
		}
		return bitmapSource;
	}

	private BitmapSource HlsThumbCore(string path, double secs, string cachePath)
	{
		string text = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "_thumptmp");
		string text2 = null;
		try
		{
			if (cachePath != null && File.Exists(cachePath))
			{
				BitmapImage bitmapImage = new BitmapImage();
				bitmapImage.BeginInit();
				bitmapImage.CacheOption = BitmapCacheOption.OnLoad;
				bitmapImage.UriSource = new Uri(cachePath);
				bitmapImage.EndInit();
				bitmapImage.Freeze();
				return bitmapImage;
			}
			if (!File.Exists(MpvEngineFile))
			{
				return null;
			}
			string text3 = ResolveHls(path);
			if (text3 == null)
			{
				return null;
			}
			if (!Directory.Exists(text))
			{
				Directory.CreateDirectory(text);
			}
			text2 = Path.Combine(text, "h" + Guid.NewGuid().ToString("N").Substring(0, 8) + ".png");
			double num = ((secs > 20.0) ? (secs * 0.3) : 5.0);
			string text4 = string.Concat(new string[7]
			{
				"--no-config --no-terminal --no-audio --frames=1 --start=",
				num.ToString("0.###", CultureInfo.InvariantCulture),
				" --vf=scale=328:184:force_original_aspect_ratio=decrease,pad=328:184:(ow-iw)/2:(oh-ih)/2:color=0x000000 --o=\"",
				text2,
				"\" --of=image2 --hwdec=no --cache=yes --demuxer=lavf --demuxer-lavf-format=hls --demuxer-lavf-o=allowed_extensions=ALL \"",
				text3,
				"\""
			});
			try
			{
				ProcessStartInfo processStartInfo = new ProcessStartInfo(MpvEngineFile, text4);
				processStartInfo.UseShellExecute = false;
				processStartInfo.CreateNoWindow = true;
				processStartInfo.WorkingDirectory = Path.GetDirectoryName(MpvEngineFile);
				using Process process = Process.Start(processStartInfo);
				if (process != null)
				{
					process.WaitForExit(20000);
				}
			}
			catch
			{
			}
			if (text2 == null || !File.Exists(text2))
			{
				return null;
			}
			BitmapSource bitmapSource = null;
			try
			{
				using (System.Drawing.Image image = System.Drawing.Image.FromFile(text2))
				{
					using System.Drawing.Bitmap bitmap = new System.Drawing.Bitmap(328, 184);
					using (System.Drawing.Graphics graphics = System.Drawing.Graphics.FromImage(bitmap))
					{
						graphics.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
						graphics.DrawImage(image, new System.Drawing.Rectangle(0, 0, 328, 184));
					}
					if (cachePath != null)
					{
						try
						{
							bitmap.Save(cachePath, System.Drawing.Imaging.ImageFormat.Jpeg);
						}
						catch
						{
						}
					}
				}
			}
			catch
			{
			}
			if (cachePath == null || !File.Exists(cachePath))
			{
				return null;
			}
			BitmapImage bitmapImage2 = new BitmapImage();
			bitmapImage2.BeginInit();
			bitmapImage2.CacheOption = BitmapCacheOption.OnLoad;
			bitmapImage2.UriSource = new Uri(cachePath);
			bitmapImage2.EndInit();
			bitmapImage2.Freeze();
			return bitmapImage2;
		}
		catch
		{
			return null;
		}
		finally
		{
			if (text2 != null)
			{
				try
				{
					File.Delete(text2);
				}
				catch
				{
				}
			}
		}
	}

	private BitmapSource LoadThumbCore(string path, long ticks, double secs = 0.0)
	{
		string text = ThumbCachePath(path, ticks);
		try
		{
			if (text != null && File.Exists(text))
			{
				BitmapImage bitmapImage = new BitmapImage();
				bitmapImage.BeginInit();
				bitmapImage.CacheOption = BitmapCacheOption.OnLoad;
				bitmapImage.DecodePixelWidth = 328;
				bitmapImage.UriSource = new Uri(text);
				bitmapImage.EndInit();
				bitmapImage.Freeze();
				return bitmapImage;
			}
			BitmapSource bitmapSource = null;
			if (bitmapSource == null)
			{
				lock (thumbHeavyLock)
				{
					bitmapSource = ShellThumb.Get(path, 328, 184);
				}
			}
			if (bitmapSource == null)
			{
				return null;
			}
			if (text != null)
			{
				try
				{
					JpegBitmapEncoder jpegBitmapEncoder = new JpegBitmapEncoder();
					jpegBitmapEncoder.QualityLevel = 78;
					JpegBitmapEncoder jpegBitmapEncoder2 = jpegBitmapEncoder;
					jpegBitmapEncoder2.Frames.Add(BitmapFrame.Create(bitmapSource));
					using FileStream stream = File.Create(text);
					jpegBitmapEncoder2.Save(stream);
				}
				catch
				{
				}
			}
			return bitmapSource;
		}
		catch
		{
			return null;
		}
	}

	private void SyncRule()
	{
		bool flag = chkUseDur.IsChecked == true;
		bool flag2 = chkUseMB.IsChecked == true;
		txtMin.IsEnabled = flag;
		txtMin.Opacity = (flag ? 1.0 : 0.35);
		txtMB.IsEnabled = flag2;
		txtMB.Opacity = (flag2 ? 1.0 : 0.35);
		if (flag && flag2)
		{
			lblRule.Text = Loc.T("勾选的条件满足任一即入库");
		}
		else if (flag)
		{
			lblRule.Text = Loc.T("只按时长筛，大小不参与");
		}
		else if (flag2)
		{
			lblRule.Text = Loc.T("只按大小筛，时长不参与");
		}
		else
		{
			lblRule.Text = Loc.T("两个都没勾 —— 至少选一个才能扫");
		}
		if (settingsReady)
		{
			SaveSettings();
		}
	}

	private void ApplyFilter()
	{
		List<string> list = new List<string>();
		bool inGroup = (currentFilter != null && currentFilter.StartsWith("g:", StringComparison.Ordinal));
		if (inGroup)
		{
			list.Add("Grp = '" + Quote(currentFilter.Substring(2)) + "'");
		}
		switch (inGroup ? "" : currentFilter)
		{
		case "dl":
			list.Add("Dl = true");
			break;
		case "fav":
			list.Add("Fav = true");
			break;
		case "long":
			list.Add("Secs >= 600");
			break;
		case "big":
			list.Add("MB >= 1024");
			break;
		case "played":
			list.Add("Played IS NOT NULL");
			break;
		case "recent":
			list.Add("Played IS NOT NULL");
			break;
		case "tag":
			list.Add((string.IsNullOrEmpty(tagFilter) ? "1 = 0" : "Tags LIKE '%" + Quote(tagFilter) + "%'"));
			break;
		case "today":
			list.Add("Modified >= #" + DateTime.Today.ToString("yyyy-MM-dd") + "#");
			break;
		case "top":
			list.Add("Rating >= 4");
			break;
		case "dupe":
			string text4 = DupeExpr();
			list.Add((text4 == null) ? "1 = 0" : text4);
			break;
		}
		foreach (string ck in chipOn)
		{
			switch (ck)
			{
			case "fav":
				list.Add("Fav = true");
				break;
			case "long":
				list.Add("Secs >= 600");
				break;
			case "big":
				list.Add("MB >= 1024");
				break;
			case "played":
				list.Add("Played IS NOT NULL");
				break;
			case "today":
				list.Add("Modified >= #" + DateTime.Today.ToString("yyyy-MM-dd") + "#");
				break;
			case "top":
				list.Add("Rating >= 4");
				break;
			}
		}
		if (!inGroup)
		{
			list.Add("Hid = false");
		}
		string text = txtSearch.Text.Trim();
		if (text.Length > 0)
		{
			string[] array = text.Split(new char[2] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
			foreach (string text5 in array)
			{
				string text6 = SearchTerm(text5);
				if (text6 != null)
				{
					list.Add(text6);
				}
			}
		}
		string rule = RuleExpr();
		if (rule != null)
		{
			list.Add(rule);
		}
		if (gateOpen.Length > 0 && (gateOpen != currentFilter || !gateJustOpened))
		{
			gateOpen = "";
		}
		gateJustOpened = false;
		string gateGid = (inGroup ? currentFilter.Substring(2) : "");
		bool gateOn = (inGroup && IsPrivateGroup(gateGid) && gateOpen != currentFilter);
		if (gateOn)
		{
			list.Clear();
			list.Add("1 = 0");
		}
		try
		{
			view.RowFilter = ((list.Count > 0) ? string.Join(" AND ", list) : "");
		}
		catch
		{
			view.RowFilter = "";
		}
		try
		{
			string expr0 = ((list.Count > 0) ? string.Join(" AND ", list) : "");
			if (currentFilter == "dl" || inGroup)
			{
				dlView = new DataView(table, expr0, view.Sort, DataViewRowState.CurrentRows);
				if (grid != null)
				{
					grid.ItemsSource = dlView;
				}
				if (icons != null)
				{
					icons.ItemsSource = dlView;
				}
			}
			else
			{
				dlView = null;
				if (grid != null && !object.ReferenceEquals(grid.ItemsSource, view))
				{
					grid.ItemsSource = view;
				}
				if (icons != null && !object.ReferenceEquals(icons.ItemsSource, view))
				{
					icons.ItemsSource = view;
				}
			}
		}
		catch
		{
		}
		if (colPlayed != null)
		{
			colPlayed.Visibility = ((cmbSort.SelectedIndex != 4) ? Visibility.Collapsed : Visibility.Visible);
		}
		if (iconMode)
		{
			StartThumbs();
		}
		if (btnDedupe != null)
		{
			btnDedupe.Visibility = ((currentFilter == "dupe" && DupeCount() > 0) ? Visibility.Visible : Visibility.Collapsed);
		}
		ShowGate(gateOn, gateGid);
		UpdateStats();
		BuildTagCloud();
	}

	private DataGridRow FindRow(DependencyObject d)
	{
		DependencyObject dependencyObject = d;
		while (dependencyObject != null && !(dependencyObject is DataGridRow))
		{
			dependencyObject = VisualTreeHelper.GetParent(dependencyObject);
		}
		return dependencyObject as DataGridRow;
	}

	private void EnsureOrdValues()
	{
		try
		{
			int max = 0;
			foreach (DataRow r in table.Rows)
			{
				int v = ((r["Ord"] == DBNull.Value) ? 0 : Convert.ToInt32(r["Ord"]));
				if (v > max)
				{
					max = v;
				}
			}
			DataView cv = ((dlView != null) ? dlView : view);
			List<DataRowView> list = new List<DataRowView>();
			foreach (DataRowView rv in cv)
			{
				list.Add(rv);
			}
			bool changed = false;
			foreach (DataRowView rv2 in list)
			{
				int v2 = ((rv2.Row["Ord"] == DBNull.Value) ? 0 : Convert.ToInt32(rv2.Row["Ord"]));
				if (v2 <= 0)
				{
					max++;
					rv2.Row["Ord"] = max;
					changed = true;
				}
			}
			if (changed)
			{
				table.AcceptChanges();
				SaveLibrary();
			}
		}
		catch
		{
		}
	}

	private void MoveRowBy(int dir)
	{
		try
		{
			EnsureOrdValues();
			DataRowView cur = CurrentRow();
			if (cur == null)
			{
				return;
			}
			DataView cv = ((dlView != null) ? dlView : view);
			List<DataRowView> list = new List<DataRowView>();
			foreach (DataRowView rv in cv)
			{
				list.Add(rv);
			}
			int idx = list.IndexOf(cur);
			int to = idx + dir;
			if (idx < 0 || to < 0 || to >= list.Count)
			{
				lblHint.Text = Loc.T("已经到这一栏的") + ((dir < 0) ? Loc.T("最上面") : Loc.T("最下面")) + Loc.T("了");
				return;
			}
			int a = ((list[idx].Row["Ord"] == DBNull.Value) ? 0 : Convert.ToInt32(list[idx].Row["Ord"]));
			int b = ((list[to].Row["Ord"] == DBNull.Value) ? 0 : Convert.ToInt32(list[to].Row["Ord"]));
			list[idx].Row["Ord"] = b;
			list[to].Row["Ord"] = a;
			table.AcceptChanges();
			SaveLibrary();
			ApplyFilter();
			lblHint.Text = ((dir < 0) ? Loc.T("已上移一条") : Loc.T("已下移一条")) + Loc.T("（手动排序下，Ctrl+↑ / Ctrl+↓ 可连续调）");
		}
		catch
		{
		}
	}

	private void ReorderRows(DataRowView src, DataRowView target, bool after)
	{
		try
		{
			DataView cv = ((dlView != null) ? dlView : view);
			List<DataRowView> list = new List<DataRowView>();
			foreach (DataRowView rv in cv)
			{
				list.Add(rv);
			}
			list.Remove(src);
			int idx = list.IndexOf(target);
			if (idx < 0)
			{
				list.Add(src);
			}
			else
			{
				list.Insert(after ? (idx + 1) : idx, src);
			}
			int i = 1;
			foreach (DataRowView rv2 in list)
			{
				rv2.Row["Ord"] = i++;
			}
			table.AcceptChanges();
			SaveLibrary();
			ApplyFilter();
			lblHint.Text = Loc.T("顺序已调整（只在手动排序下有效）");
		}
		catch
		{
		}
	}

	private void ShowGate(bool on, string gid)
	{
		try
		{
			if (lockGate == null)
			{
				return;
			}
			lockGate.Visibility = (on ? Visibility.Visible : Visibility.Collapsed);
			if (on && lblGateTitle != null)
			{
				lblGateTitle.Text = "🔒 " + GroupNameOf(gid);
			}
		}
		catch
		{
		}
	}

	private static string Quote(string s)
	{
		return s.Replace("'", "''");
	}

	private static string NumExpr(string field, string rest)
	{
		rest = rest.Trim();
		string text = "=";
		string[] array = new string[5] { ">=", "<=", ">", "<", "=" };
		foreach (string text2 in array)
		{
			if (rest.StartsWith(text2, StringComparison.Ordinal))
			{
				text = text2;
				rest = rest.Substring(text2.Length).Trim();
				break;
			}
		}
		double result;
		if (!double.TryParse(rest, NumberStyles.Any, CultureInfo.InvariantCulture, out result))
		{
			return null;
		}
		return field + " " + text + " " + result.ToString("R", CultureInfo.InvariantCulture);
	}

	private static string SearchTerm(string term)
	{
		string text = term.ToLowerInvariant();
		if (text.StartsWith("ext:", StringComparison.Ordinal))
		{
			string text2 = term.Substring(4).Trim().TrimStart('.');
			if (text2.Length == 0)
			{
				return null;
			}
			return "Path LIKE '%." + Quote(text2) + "'";
		}
		if (text.StartsWith("size:", StringComparison.Ordinal))
		{
			return NumExpr("MB", term.Substring(5));
		}
		if (text.StartsWith("dur:", StringComparison.Ordinal))
		{
			string text3 = NumExpr("0", term.Substring(4));
			if (text3 == null)
			{
				return null;
			}
			string[] array = text3.Split(' ');
			double result;
			if (!double.TryParse(array[2], NumberStyles.Any, CultureInfo.InvariantCulture, out result))
			{
				return null;
			}
			return "Secs " + array[1] + " " + (result * 60.0).ToString("R", CultureInfo.InvariantCulture);
		}
		if (text.StartsWith("rate:", StringComparison.Ordinal))
		{
			return NumExpr("Rating", term.Substring(5));
		}
		if (text.StartsWith("fav:", StringComparison.Ordinal))
		{
			string text4 = term.Substring(4).Trim();
			return (!(text4 == "0")) ? "Fav = true" : "Fav = false";
		}
		if (text.StartsWith("tag:", StringComparison.Ordinal))
		{
			string text5 = term.Substring(4).Trim();
			if (text5.Length == 0)
			{
				return null;
			}
			return "Tags LIKE '%" + Quote(text5) + "%'";
		}
		if (IsPyQuery(term))
		{
			return "(Py LIKE '%" + Quote(text) + "%' OR Name LIKE '%" + Quote(term) + "%' OR Path LIKE '%" + Quote(term) + "%')";
		}
		return "(Name LIKE '%" + Quote(term) + "%' OR Path LIKE '%" + Quote(term) + "%' OR Tags LIKE '%" + Quote(term) + "%')";
	}

	private static bool IsPyQuery(string term)
	{
		if (term.Length < 1 || term.Length > 24)
		{
			return false;
		}
		foreach (char c in term)
		{
			if (!((c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z')))
			{
				return false;
			}
		}
		return true;
	}

	private static string pyTable;

	private static string PyTable
	{
		get
		{
			if (pyTable == null)
			{
				try
				{
					using Stream manifestResourceStream = System.Reflection.Assembly.GetExecutingAssembly().GetManifestResourceStream("py.dat");
					if (manifestResourceStream != null)
					{
						using StreamReader streamReader = new StreamReader(manifestResourceStream, Encoding.ASCII);
						pyTable = streamReader.ReadToEnd();
					}
					else
					{
						pyTable = "";
					}
				}
				catch
				{
					pyTable = "";
				}
			}
			return pyTable;
		}
	}

	private static string PyInitials(string s)
	{
		if (string.IsNullOrEmpty(s))
		{
			return "";
		}
		string text = PyTable;
		StringBuilder stringBuilder = new StringBuilder(s.Length + 4);
		foreach (char c in s)
		{
			if (c >= '\u4e00' && c <= '\u9fa5' && text.Length > 0)
			{
				int num = c - 19968;
				if (num >= 0 && num < text.Length && text[num] != '?')
				{
					stringBuilder.Append(text[num]);
				}
			}
			else if ((c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z') || (c >= '0' && c <= '9'))
			{
				stringBuilder.Append(char.ToLowerInvariant(c));
			}
			else if (c == ' ')
			{
				stringBuilder.Append(' ');
			}
		}
		return stringBuilder.ToString();
	}

	private string DupeExpr()
	{
		Dictionary<string, int> dictionary = new Dictionary<string, int>(StringComparer.Ordinal);
		Dictionary<string, double> dictionary2 = new Dictionary<string, double>(StringComparer.Ordinal);
		foreach (DataRow row in table.Rows)
		{
			double num = Convert.ToDouble(row["Secs"]);
			string text = Convert.ToInt64(row["Bytes"]) + "|" + ((int)Math.Round(num));
			dictionary[text] = (dictionary.ContainsKey(text) ? (dictionary[text] + 1) : 1);
			if (!dictionary2.ContainsKey(text))
			{
				dictionary2[text] = num;
			}
		}
		List<string> list = new List<string>();
		List<string> list2 = new List<string>();
		List<string> list3 = new List<string>();
		foreach (KeyValuePair<string, int> item in dictionary)
		{
			if (item.Value > 1)
			{
				string[] array = item.Key.Split('|');
				if (!list.Contains(array[0]))
				{
					list.Add(array[0]);
				}
				if (!list3.Contains(array[1]))
				{
					list3.Add(array[1]);
				}
				string text2 = dictionary2[item.Key].ToString("R", System.Globalization.CultureInfo.InvariantCulture);
				if (!list2.Contains(text2))
				{
					list2.Add(text2);
				}
			}
		}
		if (list.Count == 0)
		{
			return null;
		}
		return "(Bytes IN (" + string.Join(",", list.ToArray()) + ") AND (Secs IN (" + string.Join(",", list2.ToArray()) + ") OR Secs IN (" + string.Join(",", list3.ToArray()) + ")))";
	}

	private int DupeCount()
	{
		Dictionary<string, int> dictionary = new Dictionary<string, int>(StringComparer.Ordinal);
		foreach (DataRow row in table.Rows)
		{
			string key = Convert.ToInt64(row["Bytes"]) + "|" + ((int)Math.Round(Convert.ToDouble(row["Secs"])));
			dictionary[key] = (dictionary.ContainsKey(key) ? (dictionary[key] + 1) : 1);
		}
		int num = 0;
		foreach (KeyValuePair<string, int> item in dictionary)
		{
			if (item.Value > 1)
			{
				num += item.Value;
			}
		}
		return num;
	}
	private System.Windows.Controls.Button btnTagActive;

	private void BuildTagCloud()
	{
		if (tagCloud == null)
		{
			return;
		}
		tagCloud.Children.Clear();
		btnTagActive = null;
		Dictionary<string, int> dictionary = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
		foreach (DataRow dataRow in table.Rows)
		{
			string text = (dataRow["Tags"] as string) ?? "";
			if (text.Trim().Length == 0)
			{
				continue;
			}
			string[] array = text.Split(new char[3] { ',', '，', ' ' }, StringSplitOptions.RemoveEmptyEntries);
			foreach (string text2 in array)
			{
				string text3 = text2.Trim().TrimStart('#');
				if (text3.Length != 0)
				{
					if (!dictionary.ContainsKey(text3))
					{
						dictionary[text3] = 0;
					}
					dictionary[text3]++;
				}
			}
		}
		List<KeyValuePair<string, int>> list = new List<KeyValuePair<string, int>>(dictionary);
		list.Sort(delegate(KeyValuePair<string, int> a, KeyValuePair<string, int> b)
		{
			int num = b.Value.CompareTo(a.Value);
			return (num != 0) ? num : string.Compare(a.Key, b.Key, StringComparison.OrdinalIgnoreCase);
		});
		if (lblTagEmpty != null)
		{
			lblTagEmpty.Visibility = ((list.Count == 0) ? Visibility.Visible : Visibility.Collapsed);
		}
		int num2 = 0;
		foreach (KeyValuePair<string, int> item in list)
		{
			if (num2++ >= 14)
			{
				break;
			}
			string tag = item.Key;
			System.Windows.Controls.Button button = new System.Windows.Controls.Button();
			button.Content = string.Format("{0} {1}", tag, item.Value);
			button.Style = (Style)Window.FindResource("GhostButton");
			button.Height = 24.0;
			button.FontSize = 11.5;
			button.Padding = new Thickness(9.0, 0.0, 9.0, 0.0);
			button.Margin = new Thickness(0.0, 0.0, 6.0, 6.0);
			button.Cursor = System.Windows.Input.Cursors.Hand;
			button.ToolTip = Loc.T("只看标了「") + tag + Loc.T("」的视频");
			if (currentFilter == "tag" && string.Equals(tagFilter, tag, StringComparison.OrdinalIgnoreCase))
			{
				btnTagActive = button;
			}
			button.Click += delegate
			{
				if (currentFilter == "tag" && string.Equals(tagFilter, tag, StringComparison.OrdinalIgnoreCase))
				{
					navAll.IsChecked = true;
					return;
				}
				tagFilter = tag;
				currentFilter = "tag";
				ApplyFilter();
				lblHint.Text = Loc.T("标签筛选：") + tag;
			};
			tagCloud.Children.Add(button);
		}
		if (btnTagActive != null)
		{
			btnTagActive.Background = (System.Windows.Media.Brush)Window.Resources["NavSel"];
			btnTagActive.Foreground = (System.Windows.Media.Brush)Window.Resources["Gold"];
			btnTagActive.FontWeight = FontWeights.SemiBold;
		}
	}

	private void UpdateStats()
	{
		DataView statView = ((dlView != null) ? dlView : view);
		int count = statView.Count;
		double num = 0.0;
		double num2 = 0.0;
		int num3 = 0;
		foreach (DataRowView item in statView)
		{
			num += Convert.ToDouble(item["Secs"]);
			num2 += Convert.ToDouble(item["MB"]) * 1024.0 * 1024.0;
			if ((bool)item["Fav"])
			{
				num3++;
			}
		}
		TimeSpan timeSpan = TimeSpan.FromSeconds(num);
		string text = ((num >= 3600.0) ? (timeSpan.TotalHours.ToString("N1") + " 小时") : (timeSpan.TotalMinutes.ToString("N0") + " 分钟"));
		int hidN = 0;
		try
		{
			hidN = table.Select("Hid = true").Length;
		}
		catch
		{
		}
		lblStats.Text = string.Format(Loc.T("{0} 个视频    ·    总时长 {1}    ·    共 {2}    ·    收藏 {3}    ·    库内合计 {4} 条{5}"), count, text, SizeText(num2), num3, table.Rows.Count, (hidN > 0) ? (Loc.T("（隐私隐藏 ") + hidN + Loc.T(" 条）")) : "");
		navAll.Tag = (table.Rows.Count - table.Select("Hid = true").Length).ToString();
		navFav.Tag = num3.ToString();
		navLong.Tag = table.Select("Secs >= 600").Length.ToString();
		navRecent.Tag = table.Select("Played IS NOT NULL").Length.ToString();
		navBig.Tag = table.Select("MB >= 1024").Length.ToString();
		navToday.Tag = table.Select("Modified >= #" + DateTime.Today.ToString("yyyy-MM-dd") + "#").Length.ToString();
		navDupe.Tag = DupeCount().ToString();
		navTop.Tag = table.Select("Rating >= 4").Length.ToString();
		if (navDl != null)
		{
			navDl.Tag = DlCount().ToString();
		}
	}

	private string GroupsPath
	{
		get
		{
			return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "groups.tsv");
		}
	}

	private string NextGroupId()
	{
		int n = 1;
		while (groupIds.Contains("g" + n))
		{
			n++;
		}
		return "g" + n;
	}

	private void LoadGroups()
	{
		groupIds.Clear();
		groupNames.Clear();
		groupPriv.Clear();
		try
		{
			string p0 = GroupsPath;
			if (!File.Exists(p0))
			{
				return;
			}
			foreach (string ln in File.ReadAllLines(p0, Encoding.UTF8))
			{
				if (ln.Trim().Length == 0)
				{
					continue;
				}
				string[] a = ln.Split('\t');
				string id;
				string name;
				bool pv;
				if (a.Length >= 3)
				{
					id = a[0].Trim();
					name = a[1].Trim();
					pv = (a[2].Trim() == "1");
				}
				else
				{
					id = "";
					name = a[0].Trim();
					pv = (a.Length > 1 && a[1].Trim() == "1");
				}
				if (name.Length == 0)
				{
					continue;
				}
				if (id.Length == 0 || !id.StartsWith("g", StringComparison.Ordinal) || groupIds.Contains(id))
				{
					id = NextGroupId();
				}
				if (groupNames.Contains(name))
				{
					continue;
				}
				groupIds.Add(id);
				groupNames.Add(name);
				groupPriv[id] = pv;
			}
		}
		catch
		{
		}
	}

	private void SaveGroups()
	{
		try
		{
			StringBuilder sb = new StringBuilder();
			for (int i = 0; i < groupIds.Count && i < groupNames.Count; i++)
			{
				string id = groupIds[i];
				sb.Append(id).Append('\t').Append(groupNames[i]).Append('\t').Append((IsPrivateGroup(id) ? "1" : "0")).Append('\n');
			}
			File.WriteAllText(GroupsPath, sb.ToString(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
		}
		catch
		{
		}
	}

	private bool IsPrivateGroup(string id)
	{
		return !string.IsNullOrEmpty(id) && groupPriv.ContainsKey(id) && groupPriv[id];
	}

	private string GroupNameOf(string id)
	{
		int i = groupIds.IndexOf(id);
		return (i >= 0 && i < groupNames.Count) ? groupNames[i] : "";
	}

	private int GroupCount(string id)
	{
		try
		{
			return table.Select("Grp = '" + Quote(id) + "'").Length;
		}
		catch
		{
			return 0;
		}
	}

	private string PrivateExpr()
	{
		List<string> q = new List<string>();
		foreach (string id in groupIds)
		{
			if (IsPrivateGroup(id))
			{
				q.Add("'" + Quote(id) + "'");
			}
		}
		if (q.Count == 0)
		{
			return null;
		}
		return "(Grp IS NULL OR Grp = '' OR (NOT (Grp IN (" + string.Join(", ", q.ToArray()) + "))))";
	}

	private void RecomputeHidden()
	{
		try
		{
			foreach (DataRow r in table.Rows)
			{
				string g = (r["Grp"] == DBNull.Value) ? "" : ((string)r["Grp"] ?? "");
				bool hid = IsPrivateGroup(g);
				if ((bool)r["Hid"] != hid)
				{
					r["Hid"] = hid;
				}
			}
			table.AcceptChanges();
		}
		catch
		{
		}
	}

	private string PromptText(string title, string def)
	{
		Window w = new Window();
		w.Title = title;
		w.Width = 400.0;
		w.Height = 172.0;
		w.WindowStartupLocation = WindowStartupLocation.CenterOwner;
		w.Owner = Window;
		w.ResizeMode = ResizeMode.NoResize;
		StackPanel sp = new StackPanel();
		sp.Margin = new Thickness(18.0);
		TextBlock tb = new TextBlock();
		tb.Text = Loc.T("列表名称");
		tb.FontSize = 14;
		sp.Children.Add(tb);
		System.Windows.Controls.TextBox box = new System.Windows.Controls.TextBox();
		box.Text = (def == null) ? "" : def;
		box.Height = 30.0;
		box.Margin = new Thickness(0.0, 10.0, 0.0, 0.0);
		box.Padding = new Thickness(8.0, 0.0, 8.0, 0.0);
		box.VerticalContentAlignment = System.Windows.VerticalAlignment.Center;
		sp.Children.Add(box);
		StackPanel btns = new StackPanel();
		btns.Orientation = System.Windows.Controls.Orientation.Horizontal;
		btns.HorizontalAlignment = System.Windows.HorizontalAlignment.Right;
		btns.Margin = new Thickness(0.0, 14.0, 0.0, 0.0);
		System.Windows.Controls.Button ok = new System.Windows.Controls.Button();
		ok.Content = Loc.T("确定");
		ok.Width = 78.0;
		ok.Height = 28.0;
		System.Windows.Controls.Button cancel = new System.Windows.Controls.Button();
		cancel.Content = Loc.T("取消");
		cancel.Width = 78.0;
		cancel.Height = 28.0;
		cancel.Margin = new Thickness(8.0, 0.0, 0.0, 0.0);
		btns.Children.Add(ok);
		btns.Children.Add(cancel);
		sp.Children.Add(btns);
		w.Content = sp;
		string result = null;
		ok.Click += delegate
		{
			result = box.Text.Trim();
			w.Close();
		};
		cancel.Click += delegate
		{
			w.Close();
		};
		box.KeyDown += delegate(object s0, System.Windows.Input.KeyEventArgs e0)
		{
			if (e0.Key == System.Windows.Input.Key.Enter)
			{
				result = box.Text.Trim();
				w.Close();
			}
		};
		w.Loaded += delegate
		{
			box.Focus();
			box.SelectAll();
		};
		w.ShowDialog();
		return result;
	}

	private void BuildChips()
	{
		if (chipBar == null)
		{
			return;
		}
		chipBar.Children.Clear();
		string[,] defs = new string[6, 2]
		{
			{ "fav", Loc.T("★ 收藏") },
			{ "long", Loc.T("≥ 10 分钟") },
			{ "big", "≥ 1 GB" },
			{ "played", Loc.T("看过的") },
			{ "today", Loc.T("今天改动") },
			{ "top", Loc.T("★4 以上") }
		};
		for (int i = 0; i < defs.GetLength(0); i++)
		{
			string key = defs[i, 0];
			string txt = defs[i, 1];
			System.Windows.Controls.Button b = new System.Windows.Controls.Button();
			b.Content = txt;
			b.Style = (Style)Window.Resources["GhostButton"];
			b.Height = 26.0;
			b.Padding = new Thickness(11.0, 0.0, 11.0, 0.0);
			b.Margin = new Thickness(0.0, 0.0, 6.0, 0.0);
			b.FontSize = 12.5;
			b.Tag = key;
			if (chipOn.Contains(key))
			{
				b.Background = new SolidColorBrush(Color.FromRgb(62, 106, 232));
				b.Foreground = Brushes.White;
				b.BorderBrush = new SolidColorBrush(Color.FromRgb(62, 106, 232));
			}
			b.Click += delegate(object s0, RoutedEventArgs e0)
			{
				System.Windows.Controls.Button bb = (System.Windows.Controls.Button)s0;
				string k = (string)bb.Tag;
				if (chipOn.Contains(k))
				{
					chipOn.Remove(k);
				}
				else
				{
					chipOn.Add(k);
				}
				BuildChips();
				ApplyFilter();
			};
			chipBar.Children.Add(b);
		}
		if (chipOn.Count > 0)
		{
			System.Windows.Controls.Button clr = new System.Windows.Controls.Button();
			clr.Content = Loc.T("✕ 清空筛选");
			clr.Style = (Style)Window.Resources["GhostButton"];
			clr.Height = 26.0;
			clr.Padding = new Thickness(11.0, 0.0, 11.0, 0.0);
			clr.FontSize = 12.5;
			clr.Click += delegate
			{
				chipOn.Clear();
				BuildChips();
				ApplyFilter();
			};
			chipBar.Children.Add(clr);
		}
	}

	private void BuildGroupNav()
	{
		try
		{
			if (groupList == null)
			{
				return;
			}
			groupList.Children.Clear();
			for (int i = 0; i < groupIds.Count && i < groupNames.Count; i++)
			{
				string gid = groupIds[i];
				string gname = groupNames[i];
				string label = ((IsPrivateGroup(gid) ? "\U0001F512 " : "") + gname);
				System.Windows.Controls.RadioButton rb = new System.Windows.Controls.RadioButton();
				rb.Style = (Style)Window.Resources["NavSub"];
				rb.GroupName = "nav";
				rb.Content = label;
				rb.Uid = gid;
				rb.Tag = GroupCount(gid).ToString();
				rb.Checked += delegate(object s0, RoutedEventArgs e0)
				{
					System.Windows.Controls.RadioButton rb2 = (System.Windows.Controls.RadioButton)s0;
					HideWebPage();
					currentFilter = "g:" + rb2.Uid;
					ApplyFilter();
				};
				System.Windows.Controls.ContextMenu cm = new System.Windows.Controls.ContextMenu();
				cm.Padding = new Thickness(0.0, 4.0, 0.0, 4.0);
				string gidCap = gid;
				cm.Opened += delegate
				{
					cm.Items.Clear();
					cm.Items.Add(MakeMenuItem(Loc.T("重命名…"), delegate
					{
						RenameGroup(gidCap);
					}));
					cm.Items.Add(MakeMenuItem((IsPrivateGroup(gidCap) ? Loc.T("取消隐私（内容回到全部视频）") : Loc.T("设为隐私列表（从全部视频隐藏）")), delegate
					{
						ToggleGroupPrivate(gidCap);
					}));
					cm.Items.Add(MakeMenuItem(Loc.T("上移一位"), delegate
					{
						ShiftGroup(gidCap, -1);
					}));
					cm.Items.Add(MakeMenuItem(Loc.T("下移一位"), delegate
					{
						ShiftGroup(gidCap, 1);
					}));
					cm.Items.Add(new Separator());
					cm.Items.Add(MakeMenuItem(Loc.T("删除列表（视频不删）"), delegate
					{
						DeleteGroup(gidCap);
					}));
				};
				rb.ContextMenu = cm;
				rb.AllowDrop = true;
				rb.PreviewMouseLeftButtonDown += delegate(object s0, System.Windows.Input.MouseButtonEventArgs e0)
				{
					dragGroupId = ((System.Windows.Controls.RadioButton)s0).Uid;
					dragPrevFilter = currentFilter;
					dragGroupPoint = e0.GetPosition(groupList);
				};
				rb.PreviewMouseMove += delegate(object s0, System.Windows.Input.MouseEventArgs e0)
				{
					if (e0.LeftButton != System.Windows.Input.MouseButtonState.Pressed || dragGroupId.Length == 0)
					{
						return;
					}
					System.Windows.Point pt0 = e0.GetPosition(groupList);
					if (Math.Abs(pt0.Y - dragGroupPoint.Y) < 6.0 && Math.Abs(pt0.X - dragGroupPoint.X) < 6.0)
					{
						return;
					}
					System.Windows.Controls.RadioButton src = (System.Windows.Controls.RadioButton)s0;
					dragGroupId = "";
					MpvLog("groupdrag start: " + src.Uid);
					try
					{
						System.Windows.DragDrop.DoDragDrop(src, src.Uid, System.Windows.DragDropEffects.Move);
					}
					catch
					{
					}
					if (dragMovedGid.Length > 0)
					{
						dragMovedGid = "";
						RestoreGroupSel(dragPrevFilter);
					}
				};
				rb.DragOver += delegate(object s0, System.Windows.DragEventArgs e0)
				{
					e0.Effects = (e0.Data.GetDataPresent(System.Windows.DataFormats.Text) ? System.Windows.DragDropEffects.Move : System.Windows.DragDropEffects.None);
					e0.Handled = true;
				};
				rb.Drop += delegate(object s0, System.Windows.DragEventArgs e0)
				{
					try
					{
						object data0 = e0.Data.GetData(System.Windows.DataFormats.Text);
						string sid = ((data0 == null) ? "" : data0.ToString());
						System.Windows.Controls.RadioButton tgt = (System.Windows.Controls.RadioButton)s0;
						if (sid.Length == 0 || tgt.Uid == sid)
						{
							return;
						}
						System.Windows.Point pp = e0.GetPosition(tgt);
						MpvLog("groupdrop: " + sid + " -> " + tgt.Uid + " y=" + pp.Y.ToString("0.#"));
						MoveGroupTo(sid, tgt.Uid, pp.Y > tgt.ActualHeight / 2.0);
					}
					catch
					{
					}
				};
				groupList.Children.Add(rb);
			}
			if (lblGroupEmpty != null)
			{
				lblGroupEmpty.Visibility = ((groupIds.Count == 0) ? Visibility.Visible : Visibility.Collapsed);
			}
			RefreshAddGroupCombo();
		}
		catch
		{
		}
	}

	private void RestoreGroupSel(string f)
	{
		try
		{
			if (string.IsNullOrEmpty(f) || groupList == null)
			{
				return;
			}
			foreach (object o in groupList.Children)
			{
				System.Windows.Controls.RadioButton rb = (o as System.Windows.Controls.RadioButton);
				if (rb == null)
				{
					continue;
				}
				if (f == ("g:" + rb.Uid))
				{
					rb.IsChecked = true;
					return;
				}
			}
		}
		catch
		{
		}
	}

	private void ShiftGroup(string gid, int dir)
	{
		try
		{
			int a = groupIds.IndexOf(gid);
			int b = a + dir;
			if (a < 0 || b < 0 || b >= groupIds.Count)
			{
				lblHint.Text = Loc.T("已经到这一栏的") + ((dir < 0) ? Loc.T("最上面") : Loc.T("最下面")) + Loc.T("了");
				return;
			}
			string id = groupIds[a];
			string nm = groupNames[a];
			bool pv = IsPrivateGroup(id);
			groupIds.RemoveAt(a);
			groupNames.RemoveAt(a);
			groupIds.Insert(b, id);
			groupNames.Insert(b, nm);
			groupPriv[id] = pv;
			SaveGroups();
			BuildGroupNav();
			lblHint.Text = Loc.T("列表顺序已调整");
		}
		catch
		{
		}
	}

	private void MoveGroupTo(string src, string target, bool after)
	{
		try
		{
			if (src == target || src.Length == 0)
			{
				return;
			}
			int a = groupIds.IndexOf(src);
			if (a < 0 || groupIds.IndexOf(target) < 0)
			{
				return;
			}
			string id = groupIds[a];
			string nm = groupNames[a];
			bool pv = IsPrivateGroup(id);
			groupIds.RemoveAt(a);
			groupNames.RemoveAt(a);
			int t = groupIds.IndexOf(target);
			int at = (after ? (t + 1) : t);
			if (at < 0)
			{
				at = 0;
			}
			if (at > groupIds.Count)
			{
				at = groupIds.Count;
			}
			groupIds.Insert(at, id);
			groupNames.Insert(at, nm);
			groupPriv[id] = pv;
			SaveGroups();
			BuildGroupNav();
			dragMovedGid = "1";
			lblHint.Text = Loc.T("列表顺序已调整（拖动「我的列表」里的条目即可重排）");
		}
		catch
		{
		}
	}

	private string CreateGroupId(string name)
	{
		if (string.IsNullOrEmpty(name))
		{
			return null;
		}
		if (groupNames.Contains(name))
		{
			return groupIds[groupNames.IndexOf(name)];
		}
		string id = NextGroupId();
		groupIds.Add(id);
		groupNames.Add(name);
		groupPriv[id] = false;
		SaveGroups();
		BuildGroupNav();
		return id;
	}

	private string EnsureGroupByName(string keyword, string defaultName)
	{
		for (int i = 0; i < groupNames.Count && i < groupIds.Count; i++)
		{
			if (groupNames[i] == defaultName)
			{
				return groupIds[i];
			}
		}
		for (int j = 0; j < groupNames.Count && j < groupIds.Count; j++)
		{
			string gnm = groupNames[j];
			if (gnm != null && gnm.Length > 0 && gnm.IndexOf(keyword, StringComparison.Ordinal) >= 0)
			{
				return groupIds[j];
			}
		}
		return CreateGroupId(defaultName);
	}

	private void AutoGroupDownload(string path, string src)
	{
		try
		{
			if (string.IsNullOrEmpty(src) || src == "web" || string.IsNullOrEmpty(path))
			{
				return;
			}
			string gid = (src == "dy") ? EnsureGroupByName("抖音", "抖音") : EnsureGroupByName("哔哩", "哔哩哔哩");
			MpvLog("autogroup: src=" + src + " gid=" + gid);
			if (string.IsNullOrEmpty(gid))
				{
					return;
				}
			DataRow row = FindRowByPath(path);
			if (row == null)
			{
				return;
			}
			string cur = (row["Grp"] is DBNull) ? "" : ((row["Grp"] as string) ?? "");
			if (cur.Length > 0)
			{
				return;
			}
			row["Grp"] = gid;
			table.AcceptChanges();
			RecomputeHidden();
			SaveLibrary();
			BuildGroupNav();
			MpvLog("autogroup ok: " + path);
			lblHint.Text = Loc.T("已下载并入列表「") + GroupNameOf(gid) + Loc.T("」：") + Path.GetFileName(path);
		}
		catch
		{
		}
	}

	private void CreateGroup()
	{
		string nn = PromptText(Loc.T("新建列表"), Loc.T("新列表"));
		if (string.IsNullOrEmpty(nn))
		{
			return;
		}
		if (groupNames.Contains(nn))
		{
			lblHint.Text = Loc.T("已经有同名列表了：“") + nn + "”";
			return;
		}
		CreateGroupId(nn);
		lblHint.Text = Loc.T("已新建列表「") + nn + Loc.T("」，右键视频 →「移动到列表」就能往里放");
	}

	private void RenameGroup(string gid)
	{
		string oldName = GroupNameOf(gid);
		string nn = PromptText(Loc.T("重命名列表"), oldName);
		if (string.IsNullOrEmpty(nn) || nn == oldName)
		{
			return;
		}
		if (groupNames.Contains(nn))
		{
			lblHint.Text = Loc.T("已经有同名列表了：“") + nn + "”";
			return;
		}
		int idx = groupIds.IndexOf(gid);
		if (idx < 0)
		{
			return;
		}
		groupNames[idx] = nn;
		SaveGroups();
		BuildGroupNav();
		ApplyFilter();
		lblHint.Text = Loc.T("列表已改名为「") + nn + "」";
	}

	private void ToggleGroupPrivate(string gid)
	{
		if (string.IsNullOrEmpty(gid))
		{
			return;
		}
		groupPriv[gid] = !IsPrivateGroup(gid);
		SaveGroups();
		RecomputeHidden();
		BuildGroupNav();
		ApplyFilter();
		string nm = GroupNameOf(gid);
		lblHint.Text = (IsPrivateGroup(gid) ? ("「" + nm + Loc.T("」已设为隐私列表：里面的视频不再出现在全部视频、筛选和搜索里")) : ("「" + nm + Loc.T("」已取消隐私，内容重新回到全部视频")));
	}

	private void DeleteGroup(string gid)
	{
		string nm = GroupNameOf(gid);
		if (System.Windows.MessageBox.Show(Loc.T("删除列表「") + nm + Loc.T("」？\n视频文件不会被删除，只是移出这个列表。"), Loc.T("影匣"), MessageBoxButton.OKCancel) != MessageBoxResult.OK)
		{
			return;
		}
		try
		{
			foreach (DataRow r in table.Select("Grp = '" + Quote(gid) + "'"))
			{
				r["Grp"] = "";
			}
			table.AcceptChanges();
		}
		catch
		{
		}
		int idx = groupIds.IndexOf(gid);
		if (idx >= 0)
		{
			groupIds.RemoveAt(idx);
			if (idx < groupNames.Count)
			{
				groupNames.RemoveAt(idx);
			}
		}
		groupPriv.Remove(gid);
		SaveGroups();
		RecomputeHidden();
		SaveLibrary();
		BuildGroupNav();
		if (currentFilter == "g:" + gid)
		{
			currentFilter = "all";
			if (navAll != null)
			{
				navAll.IsChecked = true;
			}
			ApplyFilter();
		}
		lblHint.Text = Loc.T("已删除列表「") + nm + "」";
	}

	private void MoveSelectedToGroup(string gidOrEmpty)
	{
		List<DataRowView> rows = SelectedRows();
		if (rows.Count == 0)
		{
			return;
		}
		try
		{
			foreach (DataRowView rv in rows)
			{
				rv.Row["Grp"] = (gidOrEmpty ?? "");
			}
			table.AcceptChanges();
			RecomputeHidden();
			SaveLibrary();
			BuildGroupNav();
			ApplyFilter();
			lblHint.Text = (string.IsNullOrEmpty(gidOrEmpty) ? (Loc.T("已移出列表：") + rows.Count + Loc.T(" 条")) : (Loc.T("已移到「") + GroupNameOf(gidOrEmpty) + "」：" + rows.Count + Loc.T(" 条")));
		}
		catch
		{
		}
	}

	private void AdoptDlDir()
	{
		try
		{
			string dir = DlDir();
			if (!Directory.Exists(dir))
			{
				return;
			}
			int added = 0;
			foreach (string f in Directory.GetFiles(dir))
			{
				if (VideoExts.Contains(Path.GetExtension(f)) && AddFileToLibrary(f))
				{
					added++;
				}
			}
			if (added > 0)
			{
				lblHint.Text = Loc.T("已纳入下载库：") + added + Loc.T(" 个文件");
			}
		}
		catch
		{
		}
	}

	private bool IsInDlDir(string path)
	{
		try
		{
			string d = Path.GetFullPath(DlDir()).TrimEnd('\\') + "\\";
			string p2 = Path.GetFullPath(path);
			return p2.StartsWith(d, StringComparison.OrdinalIgnoreCase);
		}
		catch
		{
			return false;
		}
	}

	private int DlCount()
	{
		try
		{
			string dir = DlDir();
			if (!Directory.Exists(dir))
			{
				return 0;
			}
			int n = 0;
			foreach (string f in Directory.GetFiles(dir))
			{
				if (VideoExts.Contains(Path.GetExtension(f)) && !Path.GetFileName(f).StartsWith("."))
				{
					n++;
				}
			}
			return n;
		}
		catch
		{
			return 0;
		}
	}

	private bool AddFileToLibrary(string path, string grp = "", bool manual = false)
	{
		try
		{
			if (string.IsNullOrEmpty(path) || !File.Exists(path))
			{
				return false;
			}
			if (!VideoExts.Contains(Path.GetExtension(path)))
			{
				return false;
			}
			if (FindRowByPath(path) != null)
			{
				return false;
			}
			long length = new FileInfo(path).Length;
			double secs = ShellDuration(Path.GetDirectoryName(path), Path.GetFileName(path));
			if (secs < 0.0)
			{
				secs = 0.0;
			}
			DataRow r = table.NewRow();
			r["Fav"] = false;
			r["Name"] = Path.GetFileName(path);
			r["Dur"] = FormatDuration(secs);
			r["Secs"] = secs;
			r["MB"] = Math.Round((double)length / 1024.0 / 1024.0, 1);
			r["Bytes"] = length;
			r["Ticks"] = File.GetLastWriteTime(path).Ticks;
			r["Modified"] = File.GetLastWriteTime(path);
			r["Path"] = path;
			r["Kind"] = "f";
			r["Open"] = path;
			r["Pos"] = 0.0;
			r["Tags"] = "";
			r["Rating"] = 0;
			r["Note"] = "";
			r["Dl"] = IsInDlDir(path);
			r["Grp"] = grp ?? "";
			r["Hid"] = IsPrivateGroup(grp);
			r["Ord"] = NextOrd();
			r["Played"] = DBNull.Value;
			r["PlayedShort"] = "";
			r["Manual"] = manual;
			table.Rows.Add(r);
			table.AcceptChanges();
			SaveLibrary();
			return true;
		}
		catch
		{
			return false;
		}
	}

	private string BuildVideoFilter()
	{
		StringBuilder sb = new StringBuilder();
		bool first = true;
		foreach (string e in VideoExts)
		{
			if (!first) sb.Append(";");
			sb.Append("*").Append(e);
			first = false;
		}
		string exts = sb.ToString();
		return "视频文件 (" + exts + ")|" + exts + "|所有文件 (*.*)|*.*";
	}

	private int NextOrd()
	{
		int m = 0;
		foreach (DataRow x in table.Rows)
		{
			try { int o = Convert.ToInt32(x["Ord"]); if (o > m) m = o; } catch { }
		}
		return m + 1;
	}

	private void RefreshAddGroupCombo()
	{
		if (cboAddGroup == null) return;
		string prev = "";
		System.Windows.Controls.ComboBoxItem p0 = cboAddGroup.SelectedItem as System.Windows.Controls.ComboBoxItem;
		if (p0 != null && p0.Tag is string) prev = (string)p0.Tag;
		cboAddGroup.Items.Clear();
		System.Windows.Controls.ComboBoxItem all = new System.Windows.Controls.ComboBoxItem();
		all.Content = Loc.T("未分组（全部视频）");
		all.Tag = "";
		cboAddGroup.Items.Add(all);
		for (int i = 0; i < groupIds.Count && i < groupNames.Count; i++)
		{
			System.Windows.Controls.ComboBoxItem ci = new System.Windows.Controls.ComboBoxItem();
			ci.Content = (IsPrivateGroup(groupIds[i]) ? "\U0001F512 " : "") + groupNames[i];
			ci.Tag = groupIds[i];
			cboAddGroup.Items.Add(ci);
		}
		bool restored = false;
		foreach (object o in cboAddGroup.Items)
		{
			System.Windows.Controls.ComboBoxItem ci = o as System.Windows.Controls.ComboBoxItem;
			if (ci != null && ci.Tag is string && (string)ci.Tag == prev) { cboAddGroup.SelectedItem = ci; restored = true; break; }
		}
		if (!restored) cboAddGroup.SelectedIndex = 0;
	}

	private void ManualAddVideos()
	{
		if (cboAddGroup == null) return;
		string gid = "";
		System.Windows.Controls.ComboBoxItem it = cboAddGroup.SelectedItem as System.Windows.Controls.ComboBoxItem;
		if (it != null && it.Tag is string) gid = (string)it.Tag;
		System.Windows.Forms.OpenFileDialog dlg = new System.Windows.Forms.OpenFileDialog();
		dlg.Multiselect = true;
		dlg.Filter = BuildVideoFilter();
		dlg.Title = Loc.T("选择要纳入列表的视频文件");
		if (dlg.ShowDialog() != System.Windows.Forms.DialogResult.OK) return;
		int added = 0, dup = 0, bad = 0;
		foreach (string f in dlg.FileNames)
		{
			if (!File.Exists(f)) { bad++; continue; }
			if (!VideoExts.Contains(Path.GetExtension(f))) { bad++; continue; }
			if (FindRowByPath(f) != null) { dup++; continue; }
			if (AddFileToLibrary(f, gid, true)) added++; else dup++;
		}
		BuildGroupNav();
		ApplyFilter();
		string msg = Loc.T("手动添加完成：新增 ") + added + Loc.T(" 条");
		if (dup > 0) msg += Loc.T("，已存在 ") + dup + Loc.T(" 条");
		if (bad > 0) msg += Loc.T("，跳过 ") + bad + Loc.T(" 个非视频文件");
		if (lblHint != null) lblHint.Text = msg;
	}

	private void BrowseFolder()
	{
		using FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog();
		folderBrowserDialog.Description = Loc.T("选择要纳入媒体库的文件夹");
		if (folderBrowserDialog.ShowDialog() == DialogResult.OK)
		{
			txtCustom.Text = folderBrowserDialog.SelectedPath;
			phCustom.Visibility = Visibility.Collapsed;
		}
	}

	private void StartScan()
	{
		if (scanning)
		{
			return;
		}
		List<string> list = new List<string>();
		foreach (System.Windows.Controls.CheckBox driveBox in driveBoxes)
		{
			if (driveBox.IsChecked == true)
			{
				list.Add((string)driveBox.Tag);
			}
		}
		string text = txtCustom.Text.Trim();
		if (text.Length > 0)
		{
			if (!Directory.Exists(text))
			{
				System.Windows.MessageBox.Show(Loc.T("文件夹不存在：\n") + text, Loc.T("影匣"));
				return;
			}
			list.Add(text);
		}
		if (list.Count == 0)
		{
			System.Windows.MessageBox.Show(Loc.T("至少勾选一个磁盘，或选择一个文件夹。"), Loc.T("影匣"));
			return;
		}
		double result = 0.0;
		double result2 = 0.0;
		bool flag = chkUseDur.IsChecked == true;
		bool flag2 = chkUseMB.IsChecked == true;
		if (!flag && !flag2)
		{
			System.Windows.MessageBox.Show(Loc.T("时长和大小两个条件都没勾。至少勾一个，不然没法筛。"), Loc.T("影匣"));
			return;
		}
		if (flag && (!double.TryParse(txtMin.Text.Trim(), out result) || result < 0.0))
		{
			System.Windows.MessageBox.Show(Loc.T("时长阈值填个不小于 0 的数字。"), Loc.T("影匣"));
			return;
		}
		if (flag2 && (!double.TryParse(txtMB.Text.Trim(), out result2) || result2 < 0.0))
		{
			System.Windows.MessageBox.Show(Loc.T("大小阈值填个不小于 0 的数字。"), Loc.T("影匣"));
			return;
		}
		double num = result * 60.0;
		double num2 = result2 * 1024.0 * 1024.0;
		scanning = true;
		cancelRequested = false;
		nsCache.Clear();
		btnScan.IsEnabled = false;
		bar.Value = 0.0;
		lblHint.Text = Loc.T("正在枚举目录…");
		DoEvents();
		int scanned = 0;
		List<string> list2 = new List<string>();
		foreach (string item2 in list)
		{
			if (!cancelRequested)
			{
				list2.AddRange(CollectDirs(item2, ref scanned, delegate(string s)
				{
					lblHint.Text = s;
					DoEvents();
				}));
				continue;
			}
			break;
		}
		lblHint.Text = Loc.T("已枚举 ") + list2.Count + Loc.T(" 个目录，正在识别…");
		DoEvents();
		Dictionary<string, string> dictionary = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
		foreach (string item3 in list2)
		{
			if (!cancelRequested)
			{
				string text2 = FindPlaylist(item3);
				if (text2 != null)
				{
					dictionary[item3] = text2;
				}
				continue;
			}
			break;
		}
		HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		foreach (string key in dictionary.Keys)
		{
			hashSet.Add(key);
			try
			{
				string[] directories = Directory.GetDirectories(key);
				foreach (string item in directories)
				{
					hashSet.Add(item);
				}
			}
			catch
			{
			}
		}
		List<Cand> list3 = new List<Cand>();
		int num3 = 0;
		foreach (string item4 in list2)
		{
			if (cancelRequested)
			{
				break;
			}
			string value;
			if (dictionary.TryGetValue(item4, out value))
			{
				Cand cand = BuildHls(item4, value);
				if (cand != null)
				{
					list3.Add(cand);
				}
			}
			string[] array;
			try
			{
				array = Directory.GetFiles(item4);
			}
			catch
			{
				array = new string[0];
			}
			string[] array2 = array;
			foreach (string text3 in array2)
			{
				num3++;
				if (num3 % 500 == 0)
				{
					lblHint.Text = Loc.T("识别中… 已看 ") + num3 + Loc.T(" 个文件");
					DoEvents();
				}
				string extension = Path.GetExtension(text3);
				if (extension.Equals(".m3u8", StringComparison.OrdinalIgnoreCase) || extension.Equals(".key", StringComparison.OrdinalIgnoreCase) || (hashSet.Contains(item4) && extension.Equals(".ts", StringComparison.OrdinalIgnoreCase)) || !VideoExts.Contains(extension))
				{
					continue;
				}
				try
				{
					FileInfo fileInfo = new FileInfo(text3);
					if (fileInfo.Exists)
					{
						list3.Add(new Cand
						{
							Kind = "f",
							Path = fileInfo.FullName,
							Name = fileInfo.Name,
							Open = fileInfo.FullName,
							Size = fileInfo.Length,
							Ticks = fileInfo.LastWriteTime.Ticks
						});
					}
				}
				catch
				{
				}
			}
		}
		// 同一棵 HLS 目录树只保留最内层分片清单条目，避免外层壳目录与内部目录重复入库
		HashSet<string> dropHlsDirs = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		List<Cand> hlsCands = list3.FindAll((Cand c) => c.Kind == "h");
		foreach (Cand ca in hlsCands)
		{
			foreach (Cand cb in hlsCands)
			{
				if (!object.ReferenceEquals(ca, cb) && cb.Path.StartsWith(ca.Path + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
				{
					dropHlsDirs.Add(ca.Path);
				}
			}
		}
		if (dropHlsDirs.Count > 0)
		{
			List<Cand> keptCands = new List<Cand>();
			foreach (Cand c in list3)
			{
				if (c.Kind == "h" && dropHlsDirs.Contains(c.Path))
				{
					continue;
				}
				keptCands.Add(c);
			}
			list3 = keptCands;
		}
		if (!cancelRequested)
		{
			bar.Maximum = Math.Max(1, list3.Count);
			bar.Value = 0.0;
			lblHint.Text = Loc.T("共 ") + list3.Count + Loc.T(" 个候选，正在核对时长…");
			DoEvents();
			Dictionary<string, Seen> dictionary2 = new Dictionary<string, Seen>(StringComparer.OrdinalIgnoreCase);
			foreach (DataRow row in table.Rows)
			{
				dictionary2[(string)row["Path"]] = new Seen
				{
					Bytes = Convert.ToInt64(row["Bytes"]),
					Ticks = Convert.ToInt64(row["Ticks"]),
					Secs = Convert.ToDouble(row["Secs"])
				};
			}
			HashSet<string> hashSet2 = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			Dictionary<string, object> dictionary3 = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase);
			Dictionary<string, double> dictionary4 = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase);
			Dictionary<string, object[]> dictionary5 = new Dictionary<string, object[]>(StringComparer.OrdinalIgnoreCase);
			foreach (DataRow row2 in table.Rows)
			{
				if ((bool)row2["Fav"])
				{
					hashSet2.Add((string)row2["Path"]);
				}
				if (row2["Played"] != DBNull.Value)
				{
					dictionary3[(string)row2["Path"]] = row2["Played"];
				}
				try
				{
					if (Convert.ToDouble(row2["Pos"]) > 0.0)
					{
						dictionary4[(string)row2["Path"]] = Convert.ToDouble(row2["Pos"]);
					}
				}
				catch
				{
				}
				dictionary5[(string)row2["Path"]] = new object[3]
				{
					(string)row2["Tags"],
					Convert.ToInt32(row2["Rating"]),
					(string)row2["Note"]
				};
			}
			table.Rows.Clear();
			thumbTried.Clear();
		thumbReady = 0;
			int num4 = 0;
			int num5 = 0;
			int num6 = 0;
			foreach (Cand item5 in list3)
			{
				if (!cancelRequested)
				{
					num4++;
					if (num4 % 20 == 0 || num4 == list3.Count)
					{
						bar.Value = Math.Min(num4, bar.Maximum);
						lblHint.Text = Loc.T("核对时长 ") + num4 + " / " + list3.Count + Loc.T("（复用 ") + num5 + Loc.T(" 条）");
						DoEvents();
					}
					double num7;
					Seen value2;
			if (dictionary2.TryGetValue(item5.Path, out value2) && value2.Bytes == item5.Size && value2.Ticks == item5.Ticks)
					{
						num7 = value2.Secs;
						num5++;
					}
					else if (item5.Secs != -2.0)
					{
						num7 = item5.Secs;
						num6++;
					}
					else
					{
						num7 = ShellDuration(Path.GetDirectoryName(item5.Path), Path.GetFileName(item5.Path));
						num6++;
					}
					bool flag3 = flag2 && (double)item5.Size >= num2;
					bool flag4 = flag && num7 >= 0.0 && num7 >= num;
					if (flag3 || flag4)
					{
						DataRow dataRow3 = table.NewRow();
						dataRow3["Fav"] = hashSet2.Contains(item5.Path);
						dataRow3["Name"] = item5.Name;
						dataRow3["Dur"] = FormatDuration(num7);
						dataRow3["Secs"] = ((num7 >= 0.0) ? num7 : 0.0);
						dataRow3["MB"] = Math.Round((double)item5.Size / 1024.0 / 1024.0, 1);
						dataRow3["Bytes"] = item5.Size;
						dataRow3["Ticks"] = item5.Ticks;
						dataRow3["Modified"] = new DateTime(item5.Ticks);
						dataRow3["Path"] = item5.Path;
						dataRow3["Kind"] = item5.Kind;
						dataRow3["Open"] = item5.Open ?? "";
						object obj5 = (dataRow3["Played"] = (dictionary3.ContainsKey(item5.Path) ? dictionary3[item5.Path] : DBNull.Value));
						dataRow3["PlayedShort"] = ((obj5 == DBNull.Value) ? "" : (Loc.T("看过 ") + ((DateTime)obj5).ToString("MM-dd HH:mm")));
						if (dictionary4.ContainsKey(item5.Path))
						{
							dataRow3["Pos"] = dictionary4[item5.Path];
						}
						if (dictionary5.ContainsKey(item5.Path))
						{
							object[] array6 = dictionary5[item5.Path];
							dataRow3["Tags"] = array6[0];
							dataRow3["Rating"] = array6[1];
							dataRow3["Note"] = array6[2];
						}
						table.Rows.Add(dataRow3);
					}
					continue;
				}
				break;
			}
			table.AcceptChanges();
			SaveLibrary();
			libCriteria = CriteriaText();
			SaveSettings();
		}
		scanning = false;
		btnScan.IsEnabled = true;
		bar.Value = bar.Maximum;
		lblHint.Text = (cancelRequested ? Loc.T("已停止（当前为已扫描部分）") : (Loc.T("已入库 ") + table.Rows.Count + Loc.T(" 条 · 共查 ") + num3 + Loc.T(" 个文件")));
		ApplyFilter();
	}

	private DataRowView CurrentRow()
	{
		return grid.SelectedItem as DataRowView;
	}

	private void ShowDetail()
	{
		DataRowView dataRowView = CurrentRow();
		if (dataRowView == null)
		{
			detailPanel.Visibility = Visibility.Collapsed;
			emptyPanel.Visibility = Visibility.Visible;
			return;
		}
		detailPanel.Visibility = Visibility.Visible;
		emptyPanel.Visibility = Visibility.Collapsed;
		string text = (string)dataRowView["Path"];
		bool flag = (string)dataRowView["Kind"] == "h";
		dName.Text = (string)dataRowView["Name"];
		dPath.Text = (flag ? (text + Loc.T("\n（HLS 分片合集，双击按整部片处理）")) : text);
		dDur.Text = (string)dataRowView["Dur"];
		dDurBig.Text = (string)dataRowView["Dur"];
		double num = Convert.ToDouble(dataRowView["MB"]);
		dSize.Text = ((num >= 1024.0) ? ((num / 1024.0).ToString("N2") + " GB") : (num.ToString("N1") + " MB"));
		dTime.Text = ((DateTime)dataRowView["Modified"]).ToString("yyyy-MM-dd HH:mm");
		string text3 = ((dataRowView["Played"] == DBNull.Value) ? Loc.T("还没播放过") : ((DateTime)dataRowView["Played"]).ToString("yyyy-MM-dd HH:mm"));
		double num2 = Convert.ToDouble(dataRowView["Pos"]);
		if (num2 >= 20.0)
		{
			text3 = text3 + Loc.T("    ·    上次看到 ") + ClockText(num2) + Loc.T("，下次自动续播");
		}
		dPlayed.Text = text3;
		if (flag)
		{
			dExt.Text = "HLS";
		}
		else
		{
			string text2 = Path.GetExtension(text).TrimStart('.').ToUpperInvariant();
			dExt.Text = ((text2.Length > 0) ? text2 : "VIDEO");
		}
		btnFav.Content = (((bool)dataRowView["Fav"]) ? Loc.T("取消收藏") : Loc.T("加入收藏"));
		btnDelete.Content = (flag ? Loc.T("删除整部（含分片）") : Loc.T("移到回收站"));
		metaGuard = true;
		int num3 = Convert.ToInt32(dataRowView["Rating"]);
		cmbRate.SelectedIndex = ((num3 < 0 || num3 > 5) ? 0 : num3);
		txtTags.Text = (string)dataRowView["Tags"];
		txtNote.Text = (string)dataRowView["Note"];
		metaGuard = false;
	}

	private void PlayRow(DataRowView r)
	{
		PlayRow(r, resume: true);
	}

	private void PlayRow(DataRowView r, bool resume)
	{
		if (r == null)
		{
			return;
		}
		bool flag = (string)r["Kind"] == "h";
		double num = 0.0;
		double num2 = Convert.ToDouble(r["Pos"]);
		double num3 = Convert.ToDouble(r["Secs"]);
		if (resume && !flag && num2 >= 20.0 && (num3 <= 0.0 || num2 < num3 - 30.0))
		{
			num = num2;
		}
		StopPlayTrack();

		MarkPlayed(r);
		string text;
		if (flag)
		{
			text = ((r["Open"] == DBNull.Value) ? "" : ((string)r["Open"]));
			if (string.IsNullOrEmpty(text) || !File.Exists(text))
			{
				System.Windows.MessageBox.Show(Loc.T("这个目录里找不到 .m3u8 播放清单，可能已被改动。\n\n") + (string)r["Path"], Loc.T("影匣"));
				return;
			}
		}
		else
		{
			text = (string)r["Path"];
		}
		previewRow = r;
		PreviewRow(r);
		if (num >= 1.0)
		{
			double st = num;
			System.Windows.Threading.DispatcherTimer rt = new System.Windows.Threading.DispatcherTimer();
			rt.Interval = TimeSpan.FromMilliseconds(900.0);
			rt.Tick += delegate
			{
				rt.Stop();
				try
				{
					if (mpvActive)
					{
						SendMpv("{\"command\":[\"seek\"," + st.ToString("0.###", CultureInfo.InvariantCulture) + ",\"absolute\"]}");
					}
					else if (pvPlayer != null)
					{
						pvPlayer.Position = TimeSpan.FromSeconds(st);
					}
				}
				catch
				{
				}
			};
			rt.Start();
		}
	}

	private void MarkPlayed(DataRowView r)
	{
		try
		{
			r["Played"] = DateTime.Now;
			r["PlayedShort"] = Loc.T("看过 ") + DateTime.Now.ToString("MM-dd HH:mm");
			table.AcceptChanges();
			SaveLibrary();
			ShowDetail();
		}
		catch
		{
		}
	}

	private DataView dlView = null;
	private System.Windows.Controls.StackPanel groupList = null;
	private System.Windows.Controls.Button btnNewGroup = null;
	private System.Windows.Controls.TextBlock lblGroupEmpty = null;
	private System.Windows.Controls.WrapPanel chipBar = null;
	private List<string> groupIds = new List<string>();
	private List<string> groupNames = new List<string>();
	private Dictionary<string, bool> groupPriv = new Dictionary<string, bool>();
	private HashSet<string> chipOn = new HashSet<string>();
	private string pvReturnFilter = null;
	private bool pvFromDl = false;

	private void ApplyNavFilterNow(string f)
	{
		try
		{
			if (string.IsNullOrEmpty(f))
			{
				return;
			}
			if (f.StartsWith("g:", StringComparison.Ordinal))
			{
				string gname = f.Substring(2);
				if (groupList != null)
				{
					foreach (object o0 in groupList.Children)
					{
						System.Windows.Controls.RadioButton rb0 = o0 as System.Windows.Controls.RadioButton;
						if (rb0 != null && rb0.Uid == gname)
						{
							rb0.IsChecked = true;
							return;
						}
					}
				}
				if (navAll != null)
				{
					navAll.IsChecked = true;
				}
				return;
			}
			if (f == "dl")
			{
				if (navDl != null)
				{
					navDl.IsChecked = true;
				}
				return;
			}
			if (navAll != null)
			{
				navAll.IsChecked = true;
			}
		}
		catch
		{
		}
	}

	internal void PreviewLocalPath(string path)
	{
		try
		{
			if (!File.Exists(path))
			{
				return;
			}
			pvReturnFilter = (pvFromDl ? "dl" : currentFilter);
			if (navLocal != null)
			{
				navLocal.IsChecked = true;
			}
			ApplyNavFilterNow(pvReturnFilter);
			previewRow = null;
			curPlayFile = path;
			pvTitle.Text = System.IO.Path.GetFileName(path);
			pvTime.Text = "00:00 / --:--";
			pvSeek.Value = 0.0;
			pvSeek.Maximum = 1.0;
			previewHost.Visibility = Visibility.Visible;
			ShowPvBars();
			StopMpv();
			if (pvMpvBox == null)
			{
				pvMpvBox = (Border)Window.FindName("pvMpvBox");
			}
			if (pvMpvBox != null)
			{
				pvMpvBox.Visibility = Visibility.Collapsed;
			}
			pvPlayer.Stop();
			pvPlayer.Close();
			pvPlayer.Source = new Uri(path);
			pvPlayer.Play();
			btnPvPlay.Content = "\u23f8";
			btnPvPlay.Content = "\u23f8";
			if (pvTimer == null)
			{
				pvTimer = new DispatcherTimer();
				pvTimer.Interval = TimeSpan.FromMilliseconds(500.0);
				pvTimer.Tick += delegate
				{
					TickPreview();
				};
			}
			pvTimer.Start();
		}
		catch (Exception ex)
		{
			MpvLog("preview local err: " + ex.Message);
		}
	}

	internal void PlayFile(string path, bool hls)
	{
		PlayFile(path, hls, 0.0, null);
	}

	private void PlayFile(string path, bool hls, double startSec, DataRowView row)
	{
		if (innerPlayer && !hls && !string.IsNullOrEmpty(path) && File.Exists(path))
		{
			PreviewLocalPath(path);
			if (startSec >= 1.0)
			{
				double st = startSec;
				System.Windows.Threading.DispatcherTimer stT = new System.Windows.Threading.DispatcherTimer();
				stT.Interval = TimeSpan.FromMilliseconds(900.0);
				stT.Tick += delegate
				{
					stT.Stop();
					try
					{
						if (pvPlayer != null)
						{
							pvPlayer.Position = TimeSpan.FromSeconds(st);
						}
					}
					catch
					{
					}
				};
				stT.Start();
			}
			return;
		}
		PlayExternal(path, hls, startSec, row);
	}

	private void PlayExternal(string path, bool hls, double startSec, DataRowView row)
	{
		MpvLog("external play: " + path);
		if (!File.Exists(path))
		{
			return;
		}
		string text = ResolvePlayer();
		if (text != null)
		{
			try
			{
				string text2 = "\"" + path + "\"";
				if (startSec >= 20.0 && text.IndexOf("PotPlayer", StringComparison.OrdinalIgnoreCase) >= 0)
				{
					int num = (int)Math.Floor(startSec);
					text2 = text2 + " /seek=" + (num / 3600) + ":" + ((num % 3600) / 60).ToString("00") + ":" + (num % 60).ToString("00");
				}
				ProcessStartInfo processStartInfo = new ProcessStartInfo();
				processStartInfo.FileName = text;
				processStartInfo.Arguments = text2;
				processStartInfo.UseShellExecute = false;
				Process process = Process.Start(processStartInfo);
				if (row != null && !hls)
				{
					playProc = process;
					StartPlayTrack(row);
				}
				return;
			}
			catch
			{
			}
		}
		try
		{
			ProcessStartInfo processStartInfo2 = new ProcessStartInfo();
			processStartInfo2.FileName = path;
			processStartInfo2.UseShellExecute = true;
			Process process2 = Process.Start(processStartInfo2);
			if (row != null && !hls)
			{
				playProc = process2;
				StartPlayTrack(row);
			}
		}
		catch
		{
			System.Windows.MessageBox.Show(hls ? (Loc.T("没有能直接打开 .m3u8 的程序。装个 VLC（或 PotPlayer），把 .m3u8 关联给它，就能整部播放了。\n\n") + path) : (Loc.T("没有能打开该格式的播放器：\n") + path), Loc.T("影匣"));
		}
	}

	private void StartPlayTrack(DataRowView r)
	{
		if (playTimer != null)
		{
			playTimer.Stop();
			playTimer = null;
		}
		playRow = r;
		playStart = DateTime.Now;
		playTimer = new DispatcherTimer();
		playTimer.Interval = TimeSpan.FromSeconds(5.0);
		playTimer.Tick += delegate
		{
			if (playProc == null || playProc.HasExited)
			{
				FinishPlayTrack();
			}
		};
		playTimer.Start();
	}

	private void FinishPlayTrack()
	{
		if (playTimer != null)
		{
			playTimer.Stop();
			playTimer = null;
		}
		DataRowView dataRowView = playRow;
		playRow = null;
		playProc = null;
		if (dataRowView == null)
		{
			return;
		}
		double totalSeconds = (DateTime.Now - playStart).TotalSeconds;
		if (totalSeconds < 15.0)
		{
			return;
		}
		double num = Convert.ToDouble(dataRowView["Secs"]);
		double num2 = ((num > 0.0 && totalSeconds > num - 20.0) ? 0.0 : totalSeconds);
		try
		{
			dataRowView["Pos"] = num2;
			table.AcceptChanges();
			SaveLibrary();
			ShowDetail();
		}
		catch
		{
		}
	}

	private void StopPlayTrack()
	{
		if (playTimer != null)
		{
			playTimer.Stop();
			playTimer = null;
		}
		playRow = null;
		playProc = null;
	}
	private string ResolvePlayer()
	{
		if (!string.IsNullOrEmpty(playerPath) && File.Exists(playerPath))
		{
			return playerPath;
		}
		string[] array = new string[6] { "PotPlayerMini64.exe", "PotPlayerMini.exe", "vlc.exe", "mpc-hc64.exe", "mpc-hc.exe", "mpv.exe" };
		string[] array2 = array;
		foreach (string text in array2)
		{
			RegistryKey[] array3 = new RegistryKey[2]
			{
				Registry.LocalMachine,
				Registry.CurrentUser
			};
			foreach (RegistryKey registryKey in array3)
			{
				try
				{
					using RegistryKey registryKey2 = registryKey.OpenSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\App Paths\\" + text);
					string text2 = ((registryKey2 == null) ? null : (registryKey2.GetValue("") as string));
					if (!string.IsNullOrEmpty(text2))
					{
						text2 = text2.Trim().Trim('"').Trim();
						if (text2.StartsWith("\"", StringComparison.Ordinal))
						{
							text2 = text2.Trim('"');
						}
					}
					if (!string.IsNullOrEmpty(text2) && File.Exists(text2))
					{
						return text2;
					}
				}
				catch
				{
				}
			}
		}
		RegistryKey[] array4 = new RegistryKey[2]
		{
			Registry.LocalMachine,
			Registry.CurrentUser
		};
		foreach (RegistryKey registryKey3 in array4)
		{
			string[] array5 = new string[2] { "SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Uninstall", "SOFTWARE\\WOW6432Node\\Microsoft\\Windows\\CurrentVersion\\Uninstall" };
			foreach (string name in array5)
			{
				try
				{
					using RegistryKey registryKey4 = registryKey3.OpenSubKey(name);
					if (registryKey4 == null)
					{
						continue;
					}
					string[] subKeyNames = registryKey4.GetSubKeyNames();
					foreach (string name2 in subKeyNames)
					{
						using RegistryKey registryKey5 = registryKey4.OpenSubKey(name2);
						string text3 = ((registryKey5 == null) ? null : (registryKey5.GetValue("DisplayName") as string));
						if (text3 == null || (text3.IndexOf("PotPlayer", StringComparison.OrdinalIgnoreCase) < 0 && text3.IndexOf("VLC", StringComparison.OrdinalIgnoreCase) < 0))
						{
							continue;
						}
						string text4 = registryKey5.GetValue("InstallLocation") as string;
						if (string.IsNullOrEmpty(text4))
						{
							continue;
						}
						string[] array6 = array;
						foreach (string path in array6)
						{
							string text5 = Path.Combine(text4, path);
							if (File.Exists(text5))
							{
								return text5;
							}
						}
					}
				}
				catch
				{
				}
			}
		}
		string[] array7 = new string[7] { "C:\\Program Files\\DAUM\\PotPlayer\\PotPlayerMini64.exe", "C:\\Program Files (x86)\\DAUM\\PotPlayer\\PotPlayerMini.exe", "C:\\Program Files\\PotPlayer\\PotPlayerMini64.exe", "D:\\Program Files\\DAUM\\PotPlayer\\PotPlayerMini64.exe", "D:\\Program Files (x86)\\DAUM\\PotPlayer\\PotPlayerMini.exe", "C:\\Program Files\\VideoLAN\\VLC\\vlc.exe", "C:\\Program Files (x86)\\VideoLAN\\VLC\\vlc.exe" };
		string[] array8 = array7;
		foreach (string text6 in array8)
		{
			if (File.Exists(text6))
			{
				return text6;
			}
		}
		return null;
	}

	private static string ClockText(double seconds)
	{
		int num = (int)Math.Round(seconds);
		if (num < 0)
		{
			num = 0;
		}
		return string.Format("{0:00}:{1:00}:{2:00}", num / 3600, (num % 3600) / 60, num % 60);
	}

	private string RuleExpr()
	{
		bool flag = chkUseDur.IsChecked == true;
		bool flag2 = chkUseMB.IsChecked == true;
		double result = 0.0;
		double result2 = 0.0;
		bool flag3 = flag && double.TryParse(txtMin.Text.Trim(), out result) && result > 0.0;
		bool flag4 = flag2 && double.TryParse(txtMB.Text.Trim(), out result2) && result2 > 0.0;
		if (!flag3 && !flag4)
		{
			return null;
		}
		string text = string.Format(CultureInfo.InvariantCulture, "Secs <= 0 OR Secs >= {0}", result * 60.0);
		string text2 = string.Format(CultureInfo.InvariantCulture, "MB >= {0}", result2);
		string inner;
		if (flag3 && flag4)
		{
			inner = "(" + text + " OR " + text2 + ")";
		}
		else
		{
			inner = (flag3 ? ("(" + text + ")") : ("(" + text2 + ")"));
		}
		return "(Manual = true OR " + inner + ")";
	}

	private List<DataRowView> SelectedRows()
	{
		List<DataRowView> list = new List<DataRowView>();
		System.Collections.IList list2 = iconMode ? ((System.Collections.IList)icons.SelectedItems) : ((System.Collections.IList)grid.SelectedItems);
		if (list2 != null)
		{
			foreach (object item in list2)
			{
				if (item is DataRowView)
				{
					list.Add((DataRowView)item);
				}
			}
		}
		if (list.Count == 0)
		{
			DataRowView dataRowView = CurrentRow();
			if (dataRowView != null)
			{
				list.Add(dataRowView);
			}
		}
		return list;
	}

	private void SelectAllRows()
	{
		try
		{
			if (iconMode)
			{
				icons.SelectAll();
			}
			else
			{
				grid.SelectAll();
			}
			ShowSelCount();
		}
		catch
		{
		}
	}

	private void ShowSelCount()
	{
		try
		{
			if (lblSel == null)
			{
				return;
			}
			int n = SelectedRows().Count;
			lblSel.Text = ((n > 1) ? (Loc.T("已选 ") + n + Loc.T(" 条 · 右键批量移动 / 删除，Delete 直接删")) : "");
		}
		catch
		{
		}
	}

	private void SelectUnderMouse(DependencyObject source)
	{
		DependencyObject dependencyObject = source;
		while (dependencyObject != null && !(dependencyObject is DataGridRow) && !(dependencyObject is ListBoxItem))
		{
			dependencyObject = VisualTreeHelper.GetParent(dependencyObject);
		}
		try
		{
			if (dependencyObject is DataGridRow && !((DataGridRow)dependencyObject).IsSelected)
			{
				grid.SelectedItem = ((DataGridRow)dependencyObject).Item;
			}
			else if (dependencyObject is ListBoxItem && !((ListBoxItem)dependencyObject).IsSelected)
			{
				icons.SelectedItem = ((ListBoxItem)dependencyObject).Content;
			}
		}
		catch
		{
		}
	}

	private System.Windows.Controls.MenuItem MakeMenuItem(string header, RoutedEventHandler handler)
	{
		System.Windows.Controls.MenuItem menuItem = new System.Windows.Controls.MenuItem();
		menuItem.Header = header;
		menuItem.Padding = new Thickness(14.0, 6.0, 18.0, 6.0);
		menuItem.FontSize = 14.5;
		menuItem.Click += handler;
		return menuItem;
	}

	private void BuildRowMenu()
	{
		System.Windows.Controls.ContextMenu contextMenu = new System.Windows.Controls.ContextMenu();
		contextMenu.Padding = new Thickness(0.0, 4.0, 0.0, 4.0);
		contextMenu.Items.Add(MakeMenuItem(Loc.T("播放（从上次位置继续）"), delegate
		{
			PlayRow(CurrentRow(), resume: true);
		}));
		contextMenu.Items.Add(MakeMenuItem(Loc.T("从头播放"), delegate
		{
			PlayRow(CurrentRow(), resume: false);
		}));
		contextMenu.Items.Add(MakeMenuItem(Loc.T("内嵌预览"), delegate
		{
			PreviewRow(CurrentRow());
		}));
		contextMenu.Items.Add(new Separator());
		contextMenu.Items.Add(MakeMenuItem(Loc.T("在文件夹中显示"), delegate
		{
			RevealSelected();
		}));
		contextMenu.Items.Add(MakeMenuItem(Loc.T("复制完整路径"), delegate
		{
			CopySelectedPaths();
		}));
		contextMenu.Items.Add(new Separator());
		System.Windows.Controls.MenuItem miMove = new System.Windows.Controls.MenuItem();
		miMove.Header = Loc.T("移动到列表");
		miMove.Padding = new Thickness(14.0, 6.0, 18.0, 6.0);
		miMove.FontSize = 14.5;
		contextMenu.Items.Add(miMove);
		contextMenu.Items.Add(MakeMenuItem(Loc.T("收藏 / 取消收藏"), delegate
		{
			ToggleFavSelected();
		}));
		contextMenu.Items.Add(MakeMenuItem(Loc.T("重命名…  F2"), delegate
		{
			RenameSelected();
		}));
		contextMenu.Items.Add(MakeMenuItem(Loc.T("批量重命名…"), delegate
		{
			RenameBatch();
		}));
		contextMenu.Items.Add(MakeMenuItem(Loc.T("导出当前列表 CSV…"), delegate
		{
			ExportCsv();
		}));
		contextMenu.Items.Add(MakeMenuItem(Loc.T("从索引备份恢复…"), delegate
		{
			RestoreBackup();
		}));
		contextMenu.Items.Add(new Separator());
		contextMenu.Items.Add(MakeMenuItem(Loc.T("选择全部（Ctrl+A）"), delegate
		{
			SelectAllRows();
		}));
		contextMenu.Items.Add(MakeMenuItem(Loc.T("取消选择"), delegate
		{
			grid.UnselectAll();
			icons.UnselectAll();
		}));
		contextMenu.Items.Add(MakeMenuItem(Loc.T("移到回收站  Delete"), delegate
		{
			DeleteSelected();
		}));
		contextMenu.Opened += delegate
		{
			int count = SelectedRows().Count;
			miMove.Items.Clear();
			System.Windows.Controls.MenuItem miNewG = new System.Windows.Controls.MenuItem();
			miNewG.Header = Loc.T("＋ 新建列表并移入…");
			miNewG.Padding = new Thickness(14.0, 6.0, 18.0, 6.0);
			miNewG.FontSize = 14.5;
			miNewG.Click += delegate
			{
				string nn = PromptText(Loc.T("新建列表"), Loc.T("新列表"));
				if (string.IsNullOrEmpty(nn))
				{
					return;
				}
				string nid = CreateGroupId(nn);
				if (nid != null)
				{
					MoveSelectedToGroup(nid);
				}
			};
			miMove.Items.Add(miNewG);
			for (int gi = 0; gi < groupIds.Count && gi < groupNames.Count; gi++)
			{
				string gg = groupIds[gi];
				string gn = groupNames[gi];
				System.Windows.Controls.MenuItem mig = new System.Windows.Controls.MenuItem();
				mig.Header = ((IsPrivateGroup(gg) ? "🔒 " : "") + gn);
				mig.Padding = new Thickness(14.0, 6.0, 18.0, 6.0);
				mig.FontSize = 14.5;
				mig.Click += delegate
				{
					MoveSelectedToGroup(gg);
				};
				miMove.Items.Add(mig);
			}
			if (groupIds.Count > 0)
			{
				miMove.Items.Add(new Separator());
				miMove.Items.Add(MakeMenuItem(Loc.T("移出列表"), delegate
				{
					MoveSelectedToGroup("");
				}));
			}
			miMove.IsEnabled = (count > 0);
			foreach (object obj3 in contextMenu.Items)
			{
				System.Windows.Controls.MenuItem menuItem = obj3 as System.Windows.Controls.MenuItem;
				if (menuItem != null)
				{
					string text = (menuItem.Header as string) ?? "";
					bool flag = text.StartsWith(Loc.T("在文件夹"), StringComparison.Ordinal) || text.StartsWith(Loc.T("重命名"), StringComparison.Ordinal);
					if (text.StartsWith(Loc.T("选择全部"), StringComparison.Ordinal) || text == Loc.T("取消选择"))
					{
						menuItem.IsEnabled = true;
					}
					else if (text.StartsWith(Loc.T("批量"), StringComparison.Ordinal))
					{
						menuItem.IsEnabled = (count >= 2);
					}
					else
					{
						menuItem.IsEnabled = (flag ? (count == 1) : (count > 0));
					}
				}
			}
		};
		grid.ContextMenu = contextMenu;
		icons.ContextMenu = contextMenu;
	}

	private void RevealSelected()
	{
		List<DataRowView> list = SelectedRows();
		if (list.Count == 0)
		{
			return;
		}
		string text = (string)list[0]["Path"];
		try
		{
			if ((string)list[0]["Kind"] == "h")
			{
				if (Directory.Exists(text))
				{
					Process.Start("explorer.exe", "\"" + text + "\"");
				}
			}
			else if (File.Exists(text))
			{
				Process.Start("explorer.exe", "/select,\"" + text + "\"");
			}
		}
		catch
		{
		}
	}

	private void CopySelectedPaths()
	{
		List<DataRowView> list = SelectedRows();
		if (list.Count == 0)
		{
			return;
		}
		StringBuilder stringBuilder = new StringBuilder();
		foreach (DataRowView item in list)
		{
			stringBuilder.Append((string)item["Path"]).Append("\r\n");
		}
		try
		{
			System.Windows.Clipboard.SetText(stringBuilder.ToString().TrimEnd('\r', '\n'));
			lblHint.Text = Loc.T("已复制 ") + list.Count + Loc.T(" 条完整路径");
		}
		catch
		{
		}
	}

	private void ToggleFavSelected()
	{
		List<DataRowView> list = SelectedRows();
		if (list.Count == 0)
		{
			return;
		}
		bool flag = true;
		foreach (DataRowView item in list)
		{
			if (!(bool)item["Fav"])
			{
				flag = false;
				break;
			}
		}
		bool flag2 = !flag;
		foreach (DataRowView item2 in list)
		{
			item2["Fav"] = flag2;
		}
		table.AcceptChanges();
		SaveLibrary();
		ShowDetail();
		ApplyFilter();
		lblHint.Text = (flag2 ? (Loc.T("已收藏 ") + list.Count + Loc.T(" 条")) : (Loc.T("已取消收藏 ") + list.Count + Loc.T(" 条")));
	}

	private void RenameSelected()
	{
		List<DataRowView> list = SelectedRows();
		if (list.Count == 0)
		{
			return;
		}
		DataRowView dataRowView = list[0];
		if ((string)dataRowView["Kind"] == "h")
		{
			System.Windows.MessageBox.Show(Loc.T("HLS 分片合集的名称来自文件夹，改不了。"), Loc.T("影匣"));
			return;
		}
		string text = (string)dataRowView["Path"];
		string fileName = Path.GetFileName(text);
		string text2 = Microsoft.VisualBasic.Interaction.InputBox(Loc.T("新文件名（扩展名可留可不留）："), Loc.T("重命名"), fileName, -1, -1);
		if (string.IsNullOrEmpty(text2))
		{
			return;
		}
		text2 = text2.Trim();
		if (text2.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
		{
			System.Windows.MessageBox.Show(Loc.T("文件名里有不允许的字符。"), Loc.T("影匣"));
			return;
		}
		if (Path.GetExtension(text2).Length == 0)
		{
			text2 += Path.GetExtension(text);
		}
		if (string.Compare(text2, fileName, StringComparison.OrdinalIgnoreCase) == 0)
		{
			return;
		}
		string text3 = Path.Combine(Path.GetDirectoryName(text), text2);
		if (File.Exists(text3))
		{
			System.Windows.MessageBox.Show(Loc.T("同目录已有同名文件：\n") + text2, Loc.T("影匣"));
			return;
		}
		try
		{
			File.Move(text, text3);
			dataRowView["Path"] = text3;
			dataRowView["Name"] = text2;
			dataRowView["Open"] = text3;
			dataRowView["Py"] = PyInitials(text2);
			table.AcceptChanges();
			SaveLibrary();
			ShowDetail();
			ApplyFilter();
			lblHint.Text = Loc.T("已重命名为 ") + text2 + Loc.T("（缩略图下次扫描刷新）");
		}
		catch (Exception ex)
		{
			System.Windows.MessageBox.Show(Loc.T("重命名失败：\n") + ex.Message, Loc.T("影匣"));
		}
	}

	private void RenameBatch()
	{
		List<DataRowView> list = SelectedRows();
		if (list.Count < 2)
		{
			System.Windows.MessageBox.Show(Loc.T("先在列表里选上要改名的多条（按住 Ctrl 或 Shift 点选）。"), Loc.T("影匣"));
			return;
		}
		List<DataRowView> list2 = new List<DataRowView>();
		int num = 0;
		foreach (DataRowView item in list)
		{
			if ((string)item["Kind"] == "h")
			{
				num++;
				continue;
			}
			list2.Add(item);
		}
		list2.Sort(delegate(DataRowView a, DataRowView b)
		{
			return string.Compare((string)a["Name"], (string)b["Name"], StringComparison.OrdinalIgnoreCase);
		});
		if (list2.Count == 0)
		{
			System.Windows.MessageBox.Show(Loc.T("选中的全是 HLS 分片合集，名称来自文件夹，改不了。"), Loc.T("影匣"));
			return;
		}
		string text = Microsoft.VisualBasic.Interaction.InputBox(string.Format(Loc.T("共 {0} 条待改名（{1} 条 HLS 自动跳过）。\n统一前缀（后面自动加 01、02…）："), list2.Count, num), Loc.T("批量重命名"), Loc.T("视频"), -1, -1);
		if (string.IsNullOrEmpty(text))
		{
			return;
		}
		text = text.Trim();
		if (text.Length == 0 || text.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
		{
			System.Windows.MessageBox.Show(Loc.T("前缀里含不允许的字符。"), Loc.T("影匣"));
			return;
		}
		int num2 = Math.Max(2, list2.Count.ToString().Length);
		if (System.Windows.MessageBox.Show(string.Format(Loc.T("将把 {0} 条改名为「{1}01」「{1}02」…，确定？"), list2.Count, text), Loc.T("影匣"), MessageBoxButton.OKCancel) != MessageBoxResult.OK)
		{
			return;
		}
		int num3 = 0;
		int num4 = 0;
		string text2 = "";
		for (int i = 0; i < list2.Count; i++)
		{
			DataRowView dataRowView = list2[i];
			string text3 = (string)dataRowView["Path"];
			string extension = Path.GetExtension(text3);
			string directoryName = Path.GetDirectoryName(text3);
			string text4 = text + (i + 1).ToString("D" + num2) + extension;
			string text5 = Path.Combine(directoryName, text4);
			try
			{
				if (string.Compare(text5, text3, StringComparison.OrdinalIgnoreCase) == 0)
				{
					continue;
				}
				string text6 = Path.Combine(directoryName, "~vlibrn_" + Guid.NewGuid().ToString("N") + extension);
				File.Move(text3, text6);
				File.Move(text6, text5);
				dataRowView["Path"] = text5;
				dataRowView["Name"] = text4;
				dataRowView["Open"] = text5;
				dataRowView["Py"] = PyInitials(text4);
				num3++;
				text2 = text4;
			}
			catch (Exception ex)
			{
				num4++;
			}
		}
		try
		{
			table.AcceptChanges();
			SaveLibrary();
			ShowDetail();
			ApplyFilter();
			BuildTagCloud();
		}
		catch
		{
		}
		lblHint.Text = string.Format(Loc.T("批量重命名完成：成功 {0} 条{1}　例：{2}"), num3, (num4 > 0) ? (Loc.T("，失败 ") + num4 + Loc.T(" 条")) : "", text2);
	}

	private string FindSubtitle(string mediaPath)
	{
		try
		{
			if (previewRow != null && (string)previewRow["Kind"] == "h")
			{
				string text = (string)previewRow["Path"];
				if (Directory.Exists(text))
				{
					string[] array = Directory.GetFiles(text, "*.srt");
					if (array.Length == 0)
					{
						array = Directory.GetFiles(text, "*.ass");
					}
					if (array.Length == 0)
					{
						array = Directory.GetFiles(text, "*.ssa");
					}
					if (array.Length > 0)
					{
						return array[0];
					}
				}
				return null;
			}
			if (mediaPath == null || IsLink(mediaPath) || !File.Exists(mediaPath))
			{
				return null;
			}
			string text2 = mediaPath.Substring(0, mediaPath.Length - Path.GetExtension(mediaPath).Length);
			string[] array2 = new string[4] { ".srt", ".ass", ".ssa", ".vtt" };
			foreach (string text3 in array2)
			{
				if (File.Exists(text2 + text3))
				{
					return text2 + text3;
				}
			}
		}
		catch
		{
		}
		return null;
	}

	private void PlayNextAuto()
	{
		if (!autoNext || previewRow == null)
		{
			return;
		}
		try
		{
			int num = -1;
			for (int i = 0; i < view.Count; i++)
			{
				if (object.ReferenceEquals(view[i].Row, previewRow.Row))
				{
					num = i;
					break;
				}
			}
			if (num < 0 || num + 1 >= view.Count)
			{
				lblHint.Text = Loc.T("列表播到末尾了");
				return;
			}
			DataRowView dataRowView = view[num + 1];
			lblHint.Text = Loc.T("自动连播 → ") + (string)dataRowView["Name"];
			PreviewRow(dataRowView);
		}
		catch
		{
		}
	}

	private static string JsonStr(string s)
	{
		return "\"" + s.Replace("\\", "\\\\").Replace("\"", "\\\"") + "\"";
	}

	private void SnapshotFrame()
	{
		if (mpvActive)
		{
			string text = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "shots");
			try
			{
				Directory.CreateDirectory(text);
			}
			catch
			{
			}
			string text2 = Path.Combine(text, DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".png");
			SendMpv("{\"command\":[\"screenshot-to-file\"," + JsonStr(text2) + ",\"video\"]}");
			lblHint.Text = Loc.T("已截图 → shots\\") + Path.GetFileName(text2);
			return;
		}
		lblHint.Text = Loc.T("这条走的是系统播放内核，抓不到帧");
	}

	private void ExportM3u()
	{
		if (view.Count == 0)
		{
			System.Windows.MessageBox.Show(Loc.T("当前列表是空的。"), Loc.T("影匣"));
			return;
		}
		Microsoft.Win32.SaveFileDialog saveFileDialog = new Microsoft.Win32.SaveFileDialog();
		saveFileDialog.Filter = "播放列表|*.m3u";
		saveFileDialog.FileName = "影匣_" + DateTime.Now.ToString("yyyyMMdd_HHmm") + ".m3u";
		saveFileDialog.InitialDirectory = AppDomain.CurrentDomain.BaseDirectory;
		if (saveFileDialog.ShowDialog() != true)
		{
			return;
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("#EXTM3U");
		foreach (DataRowView item in view)
		{
			string text = (string)item["Path"];
			if ((string)item["Kind"] == "h")
			{
				string text2 = ResolveHls(text);
				if (text2 != null)
				{
					text = text2;
				}
			}
			stringBuilder.AppendLine("#EXTINF:-1," + (string)item["Name"]);
			stringBuilder.AppendLine(text);
		}
		try
		{
			File.WriteAllText(saveFileDialog.FileName, stringBuilder.ToString(), new UTF8Encoding(false));
			lblHint.Text = Loc.T("已导出播放列表 ") + view.Count + Loc.T(" 条");
		}
		catch (Exception ex)
		{
			System.Windows.MessageBox.Show(Loc.T("导出失败：\n") + ex.Message, Loc.T("影匣"));
		}
	}

	private void HandleDrop(string[] paths)
	{
		if (paths == null || paths.Length == 0)
		{
			return;
		}
		string text = null;
		foreach (string text2 in paths)
		{
			if (!File.Exists(text2))
			{
				continue;
			}
			string text3 = Path.GetExtension(text2).ToLowerInvariant();
			if (text3 == ".mp4" || text3 == ".mkv" || text3 == ".avi" || text3 == ".flv" || text3 == ".ts" || text3 == ".webm" || text3 == ".mov" || text3 == ".m4v" || text3 == ".wmv")
			{
				text = text2;
				break;
			}
		}
		if (text == null)
		{
			if (Directory.Exists(paths[0]))
			{
				lblHint.Text = Loc.T("拖的是文件夹，请用左下「选择文件夹」把它加进扫描范围");
			}
			return;
		}
		try
		{
			FileInfo fileInfo = new FileInfo(text);
			DataRow dataRow = table.NewRow();
			dataRow["Name"] = Path.GetFileName(text);
			dataRow["Path"] = text;
			dataRow["Kind"] = "f";
			dataRow["Secs"] = 0.0;
			dataRow["Bytes"] = fileInfo.Length;
			dataRow["MB"] = (double)fileInfo.Length / 1048576.0;
			dataRow["Modified"] = fileInfo.LastWriteTime;
			table.Rows.Add(dataRow);
			table.AcceptChanges();
			SaveLibrary();
			ApplyFilter();
			UpdateStats();
			foreach (DataRowView dataRowView in view)
			{
				if (object.ReferenceEquals(dataRowView.Row, dataRow))
				{
					PreviewRow(dataRowView);
					break;
				}
			}
			lblHint.Text = Loc.T("已加入媒体库：") + Path.GetFileName(text);
		}
		catch (Exception ex)
		{
			lblHint.Text = Loc.T("拖入失败：") + ex.Message;
		}
	}

	private void DedupeAll()
	{
		Dictionary<string, List<DataRow>> dictionary = new Dictionary<string, List<DataRow>>(StringComparer.Ordinal);
		foreach (DataRow row2 in table.Rows)
		{
			string key = Convert.ToInt64(row2["Bytes"]) + "|" + ((int)Math.Round(Convert.ToDouble(row2["Secs"])));
			if (!dictionary.ContainsKey(key))
			{
				dictionary[key] = new List<DataRow>();
			}
			dictionary[key].Add(row2);
		}
		List<DataRow> list = new List<DataRow>();
		int num = 0;
		long num2 = 0L;
		foreach (KeyValuePair<string, List<DataRow>> item in dictionary)
		{
			if (item.Value.Count < 2)
			{
				continue;
			}
			num++;
			item.Value.Sort(delegate(DataRow a, DataRow b)
			{
				return Convert.ToDateTime(b["Modified"]).CompareTo(Convert.ToDateTime(a["Modified"]));
			});
			for (int i = 1; i < item.Value.Count; i++)
			{
				list.Add(item.Value[i]);
				num2 += Convert.ToInt64(item.Value[i]["Bytes"]);
			}
		}
		if (list.Count == 0)
		{
			System.Windows.MessageBox.Show(Loc.T("没有可清理的重复项。"), Loc.T("影匣"));
			return;
		}
		string text = Loc.T("共 ") + num + Loc.T(" 组重复，每组保留修改时间最新的一份。\n\n将把 ") + list.Count + Loc.T(" 条移到回收站，可释放约 ") + SizeText(num2) + Loc.T("。\n回收站里随时能还原。");
		if (System.Windows.MessageBox.Show(text + Loc.T("\n\n确定执行？"), Loc.T("清理重复文件"), MessageBoxButton.YesNo, MessageBoxImage.Warning, MessageBoxResult.No) != MessageBoxResult.Yes)
		{
			return;
		}
		int num3 = 0;
		int num4 = 0;
		foreach (DataRow row3 in list)
		{
			try
			{
				string text2 = (string)row3["Path"];
				if ((string)row3["Kind"] == "h")
				{
					FileSystem.DeleteDirectory(text2, UIOption.OnlyErrorDialogs, RecycleOption.SendToRecycleBin);
				}
				else
				{
					FileSystem.DeleteFile(text2, UIOption.OnlyErrorDialogs, RecycleOption.SendToRecycleBin);
				}
				row3.Delete();
				num3++;
			}
			catch
			{
				num4++;
			}
		}
		table.AcceptChanges();
		SaveLibrary();
		ShowDetail();
		ApplyFilter();
		UpdateStats();
		lblHint.Text = Loc.T("已清理 ") + num3 + Loc.T(" 条重复") + ((num4 > 0) ? ("，" + num4 + Loc.T(" 条失败")) : "");
		if (num4 > 0)
		{
			System.Windows.MessageBox.Show(num4 + Loc.T(" 条没能移动，通常是被播放器或下载工具占用着。"), Loc.T("影匣"));
		}
	}

	private void DeleteSelected()
	{
		List<DataRowView> list = SelectedRows();
		if (list.Count == 0)
		{
			return;
		}
		string text = ((list.Count == 1) ? (Loc.T("把这条视频移到回收站？\n\n") + (string)list[0]["Path"]) : (Loc.T("把这 ") + list.Count + Loc.T(" 条视频都移到回收站？")));
		if (System.Windows.MessageBox.Show(text + Loc.T("\n\n回收站里可以还原。"), Loc.T("移入回收站"), MessageBoxButton.YesNo, MessageBoxImage.Question, MessageBoxResult.No) != MessageBoxResult.Yes)
		{
			return;
		}
		int num = 0;
		int num2 = 0;
		foreach (DataRowView item in list)
		{
			try
			{
				string text2 = (string)item["Path"];
				if ((string)item["Kind"] == "h")
				{
					FileSystem.DeleteDirectory(text2, UIOption.OnlyErrorDialogs, RecycleOption.SendToRecycleBin);
				}
				else
				{
					FileSystem.DeleteFile(text2, UIOption.OnlyErrorDialogs, RecycleOption.SendToRecycleBin);
				}
				item.Row.Delete();
				num++;
			}
			catch
			{
				num2++;
			}
		}
		table.AcceptChanges();
		SaveLibrary();
		ShowDetail();
		ApplyFilter();
		lblHint.Text = Loc.T("已移入回收站 ") + num + Loc.T(" 条") + ((num2 > 0) ? ("，" + num2 + Loc.T(" 条失败（可能被占用）")) : "");
		if (num2 > 0)
		{
			System.Windows.MessageBox.Show(num2 + Loc.T(" 条没能删除，通常是被播放器占用着。关掉播放器再试一次。"), Loc.T("影匣"));
		}
	}

	private static string BackupPath
	{
		get
		{
			return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "library.bak.tsv");
		}
	}

	private static string Esc(string s)
	{
		if (string.IsNullOrEmpty(s))
		{
			return "";
		}
		return s.Replace("\\", "\\\\").Replace("\t", "\\t").Replace("\r", "").Replace("\n", "\\n");
	}

	private static string Unesc(string s)
	{
		if (string.IsNullOrEmpty(s))
		{
			return "";
		}
		StringBuilder stringBuilder = new StringBuilder(s.Length);
		for (int i = 0; i < s.Length; i++)
		{
			if (s[i] == '\\' && i + 1 < s.Length)
			{
				i++;
				char c = s[i];
				if (c == 'n')
				{
					stringBuilder.Append('\n');
				}
				else if (c == 't')
				{
					stringBuilder.Append('\t');
				}
				else if (c == '\\')
				{
					stringBuilder.Append('\\');
				}
				else
				{
					stringBuilder.Append(c);
				}
			}
			else
			{
				stringBuilder.Append(s[i]);
			}
		}
		return stringBuilder.ToString();
	}

	private void SaveMeta()
	{
		if (metaGuard)
		{
			return;
		}
		DataRowView dataRowView = CurrentRow();
		if (dataRowView == null)
		{
			return;
		}
		int num = ((cmbRate.SelectedIndex < 0) ? 0 : cmbRate.SelectedIndex);
		string text = txtTags.Text.Trim();
		string text2 = txtNote.Text;
		if (num == Convert.ToInt32(dataRowView["Rating"]) && text == (string)dataRowView["Tags"] && text2 == (string)dataRowView["Note"])
		{
			return;
		}
		try
		{
			metaGuard = true;
			dataRowView["Rating"] = num;
			dataRowView["Tags"] = text;
			dataRowView["Note"] = text2;
			table.AcceptChanges();
			SaveLibrary();
			metaGuard = false;
			ApplyFilter();
			lblHint.Text = Loc.T("已保存这条的评分 / 标签 / 备注");
		}
		catch
		{
			metaGuard = false;
		}
	}

	private static string CsvField(string s)
	{
		if (s == null)
		{
			return "";
		}
		return "\"" + s.Replace("\"", "\"\"") + "\"";
	}

	private void ExportCsv()
	{
		if (view.Count == 0)
		{
			System.Windows.MessageBox.Show(Loc.T("当前列表是空的，没东西可导。"), Loc.T("影匣"));
			return;
		}
		Microsoft.Win32.SaveFileDialog saveFileDialog = new Microsoft.Win32.SaveFileDialog();
		saveFileDialog.Filter = "CSV 表格|*.csv";
		saveFileDialog.FileName = "影匣_" + DateTime.Now.ToString("yyyyMMdd_HHmm") + ".csv";
		saveFileDialog.InitialDirectory = AppDomain.CurrentDomain.BaseDirectory;
		if (saveFileDialog.ShowDialog() != true)
		{
			return;
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("名称,时长,大小(MB),修改时间,最近播放,上次位置,评分,标签,备注,收藏,类型,完整路径\r\n");
		foreach (DataRowView item in view)
		{
			double num = Convert.ToDouble(item["Pos"]);
			stringBuilder.Append(CsvField((string)item["Name"])).Append(',')
				.Append(CsvField((string)item["Dur"])).Append(',')
				.Append(Convert.ToDouble(item["MB"]).ToString("N1")).Append(',')
				.Append(CsvField(((DateTime)item["Modified"]).ToString("yyyy-MM-dd HH:mm"))).Append(',')
				.Append(CsvField((item["Played"] == DBNull.Value) ? "" : ((DateTime)item["Played"]).ToString("yyyy-MM-dd HH:mm"))).Append(',')
				.Append(CsvField((num >= 1.0) ? ClockText(num) : "")).Append(',')
				.Append(Convert.ToInt32(item["Rating"])).Append(',')
				.Append(CsvField((string)item["Tags"])).Append(',')
				.Append(CsvField((string)item["Note"])).Append(',')
				.Append(((bool)item["Fav"]) ? "是" : "").Append(',')
				.Append(((string)item["Kind"] == "h") ? "HLS合集" : "文件").Append(',')
				.Append(CsvField((string)item["Path"]))
				.Append("\r\n");
		}
		try
		{
			File.WriteAllText(saveFileDialog.FileName, stringBuilder.ToString(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
			lblHint.Text = Loc.T("已导出 ") + view.Count + Loc.T(" 条 → ") + Path.GetFileName(saveFileDialog.FileName);
		}
		catch (Exception ex)
		{
			System.Windows.MessageBox.Show(Loc.T("导出失败：\n") + ex.Message, Loc.T("影匣"));
		}
	}

	private void RestoreBackup()
	{
		string libraryPath = LibraryPath;
		if (libraryPath == null || !File.Exists(BackupPath))
		{
			System.Windows.MessageBox.Show(Loc.T("还没有索引备份（程序在第一次改写索引前会自动留一份 library.bak.tsv）。"), Loc.T("影匣"));
			return;
		}
		if (System.Windows.MessageBox.Show(Loc.T("用上次启动时的索引备份覆盖当前索引？\n\n当前库里的收藏 / 评分 / 标签 / 备注都会回到备份那一刻的状态。"), Loc.T("恢复索引"), MessageBoxButton.YesNo, MessageBoxImage.Warning, MessageBoxResult.No) != MessageBoxResult.Yes)
		{
			return;
		}
		try
		{
			File.Copy(BackupPath, libraryPath, true);
			table.Rows.Clear();
			backupDone = true;
			LoadLibrary();
			ApplyFilter();
			ShowDetail();
			lblHint.Text = Loc.T("已从备份恢复索引：") + table.Rows.Count + Loc.T(" 条");
		}
		catch (Exception ex)
		{
			System.Windows.MessageBox.Show(Loc.T("恢复失败：\n") + ex.Message, Loc.T("影匣"));
		}
	}

	private DataRow FindRowByPath(string path)
	{
		foreach (DataRow row in table.Rows)
		{
			if (string.Equals((string)row["Path"], path, StringComparison.OrdinalIgnoreCase))
			{
				return row;
			}
		}
		return null;
	}

	private static bool IsLink(string s)
	{
		if (s == null)
		{
			return false;
		}
		string text = s.Trim();
		return text.StartsWith("http://", StringComparison.OrdinalIgnoreCase) || text.StartsWith("https://", StringComparison.OrdinalIgnoreCase);
	}

	private static bool IsMediaLink(string s)
	{
		string text = (s ?? "").ToLowerInvariant();
		string text2 = text;
		if (text2.IndexOf('?') >= 0)
		{
			text2 = text2.Substring(0, text2.IndexOf('?'));
		}
		return text2.EndsWith(".m3u8") || text2.EndsWith(".mp4") || text2.EndsWith(".flv") || text2.EndsWith(".ts") || text2.EndsWith(".webm") || text2.EndsWith(".mkv") || text2.EndsWith(".mov") || text2.EndsWith(".m4v") || text2.EndsWith(".mp3") || text2.EndsWith(".aac") || text2.EndsWith(".m4a");
	}

	private static string ShortUrl(string url)
	{
		try
		{
			Uri uri = new Uri(url);
			string text = uri.AbsolutePath;
			int num = text.LastIndexOf('/');
			string text2 = ((num >= 0) ? text.Substring(num + 1) : text);
			if (text2.Length == 0)
			{
				text2 = uri.Host;
			}
			if (text2.Length > 46)
			{
				text2 = text2.Substring(0, 44) + "…";
			}
			return text2;
		}
		catch
		{
			return url;
		}
	}

	private static string extraMpvArgs;

	private bool playAsMedia;

	private string webLabel;

	private static bool UrlAlive(string u, string referer)
	{
		try
		{
			ProcessStartInfo processStartInfo = new ProcessStartInfo("curl.exe");
			processStartInfo.Arguments = "-s -o NUL -w \"%{http_code}\" --max-time 8 -r 0-2000 -H \"Referer: " + referer + "\" -H \"User-Agent: " + WebUa + "\" \"" + u + "\"";
			processStartInfo.UseShellExecute = false;
			processStartInfo.CreateNoWindow = true;
			processStartInfo.RedirectStandardOutput = true;
			using Process process = Process.Start(processStartInfo);
			string text = process.StandardOutput.ReadToEnd().Trim();
			if (!process.WaitForExit(9000))
			{
				try
				{
					process.Kill();
				}
				catch
				{
				}
				return false;
			}
			return text == "200" || text == "206";
		}
		catch
		{
			return true;
		}
	}

	private static string YtdlpFile => Path.Combine(Path.GetDirectoryName(MpvEngineFile), "yt-dlp.exe");

	private static string WebUa => "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/126.0.0.0 Safari/537.36";

	private static bool IsBiliUrl(string u)
	{
		string text = (u ?? "").ToLowerInvariant();
		return text.Contains("bilibili.com") || text.Contains("b23.tv") || text.Contains("bili2233");
	}

	private static bool IsDouyinUrl(string u)
	{
		string text = (u ?? "").ToLowerInvariant();
		return text.Contains("douyin.com") || text.Contains("iesdouyin.com");
	}

	private static bool EnsureYtdlp()
	{
		if (File.Exists(YtdlpFile))
		{
			return true;
		}
		try
		{
			string directoryName = Path.GetDirectoryName(MpvEngineFile);
			if (!Directory.Exists(directoryName))
			{
				Directory.CreateDirectory(directoryName);
			}
			using Stream stream = System.Reflection.Assembly.GetExecutingAssembly().GetManifestResourceStream("yt-dlp.exe");
			if (stream == null)
			{
				return false;
			}
			using FileStream fileStream = File.Create(YtdlpFile);
			stream.CopyTo(fileStream);
			return true;
		}
		catch (Exception ex)
		{
			MpvLog("ytdlp extract failed: " + ex.Message);
			return false;
		}
	}

	private void ResolveWebLink(string url)
	{
		if (!EnsureYtdlp())
		{
			System.Windows.MessageBox.Show(Loc.T("这个链接要联网解析（B站 / 抖音），但解析组件解压失败。\n\n请确认目录可写：\n") + Path.GetDirectoryName(MpvEngineFile), Loc.T("影匣"));
			return;
		}
		bool bili = IsBiliUrl(url);
		bool dy = IsDouyinUrl(url);
		if (!bili && !dy)
		{
			System.Windows.MessageBox.Show(Loc.T("这是个网页地址，只支持能解析的站点。\n\n目前支持：哔哩哔哩（b23.tv / bilibili.com）、抖音（v.douyin.com / douyin.com），以及直链 .m3u8 / .mp4 / .flv / .ts / .webm / .mkv / .mov。"), Loc.T("影匣"));
			return;
		}
		lblHint.Text = bili ? Loc.T("正在解析哔哩哔哩链接…") : Loc.T("正在解析抖音链接…");
		pvTitle.Text = (bili ? Loc.T("哔哩哔哩 · 解析中") : Loc.T("抖音 · 解析中"));
		string u = url;
		ThreadPool.QueueUserWorkItem(delegate
		{
			string err = null;
			string[] lines = null;
			try
			{
				string referer2 = bili ? "https://www.bilibili.com/" : "https://www.douyin.com/";
				for (int i = 0; i < 8; i++)
				{
					lines = YtdlpResolve(u, bili, out err);
					if (lines == null || lines.Length == 0)
					{
						break;
					}
					if (UrlAlive(lines[0], referer2) && (lines.Length < 2 || UrlAlive(lines[1], referer2)))
					{
						break;
					}
					MpvLog("cdn dead, retry parse #" + (i + 1));
					int num = i + 1;
					Window.Dispatcher.BeginInvoke(new Action(delegate
					{
						lblHint.Text = Loc.T("这个节点连不上，正在换一批节点重试（第 ") + num + Loc.T(" 次）…");
					}));
					lines = null;
					Thread.Sleep(300);
				}
				if (lines == null && err == null)
				{
					err = Loc.T("解析出的节点连不上（CDN 抽风），请再点一次链接按钮重试。");
				}
			}
			catch (Exception ex)
			{
				err = ex.Message;
			}
			Window.Dispatcher.BeginInvoke(new Action(delegate
			{
				if (lines == null || lines.Length == 0)
				{
					lblHint.Text = Loc.T("解析失败");
					pvTitle.Text = Loc.T("解析失败 · ") + ShortUrl(u);
					System.Windows.MessageBox.Show(Loc.T("解析失败。\n\n") + (err ?? Loc.T("未知原因")) + Loc.T("\n\n提示：B站 1080P 以上、抖音部分内容需要登录，可把浏览器 cookies 导出后放到引擎目录再用。"), Loc.T("影匣"));
					return;
				}
				string text = bili ? "https://www.bilibili.com/" : "https://www.douyin.com/";
				extraMpvArgs = "--referrer=" + text + " --user-agent=\"" + WebUa + "\" ";
				if (lines.Length >= 2)
				{
					extraMpvArgs = extraMpvArgs + "--audio-file=\"" + lines[1] + "\" ";
				}
				playAsMedia = true;
				webLabel = (bili ? Loc.T("哔哩哔哩 · 在线播放") : Loc.T("抖音 · 在线播放"));
				PlayUrl(lines[0]);
			}));
		});
	}

	private string[] YtdlpResolve(string url, bool bili, out string err)
	{
		err = null;
		string text = bili ? "bv*[height<=1080]+ba/b[height<=1080]/b" : "mp4/b";
		string text2 = bili ? "https://www.bilibili.com/" : "https://www.douyin.com/";
		ProcessStartInfo processStartInfo = new ProcessStartInfo(YtdlpFile);
		processStartInfo.Arguments = "-g --no-warnings --no-playlist --no-check-certificates -f \"" + text + "\" --referer \"" + text2 + "\" --user-agent \"" + WebUa + "\" \"" + url + "\"";
		processStartInfo.UseShellExecute = false;
		processStartInfo.CreateNoWindow = true;
		processStartInfo.RedirectStandardOutput = true;
		processStartInfo.RedirectStandardError = true;
		processStartInfo.StandardOutputEncoding = System.Text.Encoding.UTF8;
		processStartInfo.StandardErrorEncoding = System.Text.Encoding.UTF8;
		List<string> list = new List<string>();
		string text3 = "";
		try
		{
			using Process process = Process.Start(processStartInfo);
			System.Threading.Tasks.Task<string> task = process.StandardError.ReadToEndAsync();
			string text4 = process.StandardOutput.ReadToEnd();
			if (!process.WaitForExit(40000))
			{
				try
				{
					process.Kill();
				}
				catch
				{
				}
				err = Loc.T("解析超时（40 秒），网络可能不通");
				return null;
			}
			text3 = task.Result;
			foreach (string text5 in text4.Split(new string[2] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries))
			{
				string text6 = text5.Trim();
				if (text6.StartsWith("http", StringComparison.OrdinalIgnoreCase))
				{
					list.Add(text6);
				}
			}
		}
		catch (Exception ex)
		{
			err = ex.Message;
			return null;
		}
		if (list.Count == 0)
		{
			text3 = (text3 ?? "").Trim();
			if (text3.Length > 400)
			{
				text3 = text3.Substring(text3.Length - 400);
			}
			err = text3;
			return null;
		}
		err = null;
		return list.ToArray();
	}

	private static bool wvLoaderReady;

	private static readonly string AdBlockScript = @"
(function(){
  try {
    var css = [
      /* 哔哩哔哩：首页/频道推荐里的广告卡 */
      '.bili-video-card.is-rcmd .bili-video-card__info--ad',
      '.bili-video-card__info--ad',
      '.floor-single-card',
      '.ad-report',
      '[class*=""ad-floor""]',
      '[class*=""adcard""]',
      '[class*=""ad-card""]',
      '[data-loc-id^=""ad""]',
      '[class*=""bili-ad""]',
      '[class*=""ad-banner""]',
      '[class*=""advertisement""]',
      /* 播放页：暂停广告、贴片广告、右侧推广 */
      '.bpx-player-pause-ad',
      '.bilibili-player-video-pause-panel',
      '.ad-floor-exp',
      '.video-page-special-card-small',
      '.video-page-game-card-small',
      '.right-container .ad-report',
      '.bilibili-player-promote-wrap',
      /* 抖音：推广位 */
      '[class*=""ad-card""]',
      '[data-e2e=""ad-card""]',
      '[class*=""advertise""]'
    ].join(',');
    var add = function(){
      var s = document.createElement('style');
      s.setAttribute('data-vlib', '1');
      s.textContent = css + '{display:none !important;}';
      (document.head || document.documentElement).appendChild(s);
      var mo = new MutationObserver(function(){
        if (!document.querySelector('style[data-vlib=""1""]')) {
          (document.head || document.documentElement).appendChild(s);
        }
      });
      mo.observe(document.documentElement, { childList: true, subtree: false });
    };
    if (document.head) { add(); } else { document.addEventListener('DOMContentLoaded', add); }

  } catch (e) {}
})();";

	private static readonly string GrabScript = @"
(function () {
  try { if (/douyin\.com|bilibili\.com/.test(location.host)) { return; } } catch (e) { }
  if (window.__vlGrab) { return; }
  window.__vlGrab = true;
  var found = [];
  function post(m) { try { window.chrome.webview.postMessage(m); } catch (e) { } }
  function push(u) {
    if (!u || typeof u !== 'string') { return; }
    var low = u.toLowerCase();
    if (low.indexOf('blob:') === 0) { return; }
    if (low.indexOf('.m3u8') < 0 && low.indexOf('.mp4') < 0) { return; }
    if (found.indexOf(u) >= 0) { return; }
    found.push(u);
    if (found.length > 30) { found.shift(); }
    render();
  }
  var of = window.fetch;
  if (of) { window.fetch = function () { try { var a = arguments[0]; push(typeof a === 'string' ? a : (a && a.url)); } catch (e) { } return of.apply(this, arguments); }; }
  try {
    var oo = XMLHttpRequest.prototype.open;
    XMLHttpRequest.prototype.open = function (m, u) { try { push(u); } catch (e) { } return oo.apply(this, arguments); };
  } catch (e) { }
  function scan() {
    try {
      var vs = document.querySelectorAll('video');
      for (var i = 0; i < vs.length; i++) {
        var v = vs[i];
        if (v.currentSrc) { push(v.currentSrc); }
        if (v.src) { push(v.src); }
        var ss = v.querySelectorAll('source');
        for (var j = 0; j < ss.length; j++) { push(ss[j].src); }
      }
    } catch (e) { }
  }
  function render() {
    var box = document.getElementById('vl-grab-box');
    if (!box) { box = document.createElement('div'); box.id = 'vl-grab-box'; document.documentElement.appendChild(box); }
    box.style.cssText = 'position:fixed;right:18px;bottom:110px;z-index:2147483647;font:12px/1.6 system-ui,-apple-system,Segoe UI;background:rgba(18,20,26,.94);color:#fff;border-radius:10px;padding:9px 11px;max-width:300px;box-shadow:0 8px 28px rgba(0,0,0,.4)';
    var h = '<div style=""font-size:11px;opacity:.65;margin-bottom:5px"">内置播放器 · 已抓到 ' + found.length + ' 个源 · ⤓ 存本地</div>';
    var n = 0;
    for (var i = found.length - 1; i >= 0 && n < 5; i--) {
      var u = found[i];
      var s2 = u.split('?')[0];
      s2 = s2.substring(s2.lastIndexOf('/') + 1) || s2;
      if (s2.length > 26) { s2 = s2.substring(0, 24) + '…'; }
h += '<div style=""display:flex;align-items:center;gap:6px;padding:2px 0"">'
   + '<span data-a=""dl"" data-u=""' + encodeURIComponent(u) + '"" title=""下载到本地"" style=""cursor:pointer;color:#8ee6a0;flex:none"">⤓</span>'
   + '<span data-a=""play"" title=""用内置播放器播放"" data-u=""' + encodeURIComponent(u) + '"" style=""cursor:pointer;color:#79b0ff;white-space:nowrap;overflow:hidden;text-overflow:ellipsis"">▶ ' + s2 + '</span></div>';
      n++;
    }
    box.innerHTML = h;
    box.onclick = function (ev) {
      var t = ev.target;
if (!t || !t.getAttribute || !t.getAttribute('data-u')) { return; }
var uu = decodeURIComponent(t.getAttribute('data-u'));
if (t.getAttribute('data-a') === 'dl') { post('dl|' + uu); } else { post('play|' + uu); }
    };
  }
  setInterval(function () { scan(); }, 1500);
  render();
})();
";

	private static readonly string DlHtml = @"<!doctype html><html><head><meta charset=""utf-8""><style>
*{box-sizing:border-box;margin:0;padding:0}
body{font:13px/1.5 ""Segoe UI"",""Microsoft YaHei"",system-ui;background:#fff;color:#1f2329;display:flex;flex-direction:column;height:100%;overflow:hidden;overflow-x:hidden}
.hd{display:flex;align-items:center;gap:8px;padding:12px 14px 4px}
.hd b{font-size:15px;font-weight:600}
.hd .n{font-size:11px;color:#6b7280;background:#f2f4f7;border-radius:9px;padding:1px 8px}
.hd .sp{flex:1}
.x{border:0;background:transparent;font-size:15px;cursor:pointer;color:#9aa1ab;padding:2px 4px;border-radius:6px}
.x:hover{color:#1f2329;background:#f2f4f7}
.bar{display:flex;align-items:center;gap:10px;padding:0 14px 8px;font-size:11px;color:#9aa1ab;border-bottom:1px solid #f0f2f5;flex-wrap:wrap}
.bar .dir{flex:1 1 110px;min-width:0;overflow:hidden;text-overflow:ellipsis;white-space:nowrap;direction:rtl;text-align:left}
.link{color:#2b6cf6;cursor:pointer;font-size:11px;white-space:nowrap}
.link:hover{text-decoration:underline}
.list{flex:1;overflow:auto;padding:6px 8px 10px}
.tabs{display:flex;gap:14px;padding:0 14px 7px;flex-wrap:wrap}
.tabs .tab{padding:4px 0 5px;font-size:12px;color:#6b7280;cursor:pointer;border-bottom:2px solid transparent;user-select:none}
.tabs .tab.on{color:#2b6cf6;border-color:#2b6cf6;font-weight:600}
.tabs .tab b{font-size:10.5px;color:#9aa1ab;font-weight:400;margin-left:4px}
.it{padding:9px 10px;border-radius:10px}
.it:hover{background:#f7f9fc}
.r1{display:flex;align-items:center;gap:8px}
.nm{flex:1;min-width:0;font-size:12.5px;white-space:nowrap;overflow:hidden;text-overflow:ellipsis}
.st{font-size:11px;flex:none;color:#8a919b}
.st.done{color:#0f9d58}
.st.err{color:#d93025}
.st.pause{color:#b26a00}
.pb{height:4px;background:#eef0f3;border-radius:3px;margin:7px 0 6px;overflow:hidden}
.pb i{display:block;height:100%;width:0;background:linear-gradient(90deg,#3b82f6,#2563eb);border-radius:3px;transition:width .35s}
.pb.pause i{background:#c3c8d0}
.pb.done i{background:#34a853}
.meta{display:flex;align-items:center;gap:8px;font-size:10.5px;color:#9aa1ab;min-height:20px;flex-wrap:wrap}
.meta .g{flex:1;min-width:0;overflow:hidden;text-overflow:ellipsis;white-space:nowrap}
.bt{border:0;background:#f2f4f7;color:#374151;font-size:11px;padding:3px 10px;border-radius:7px;cursor:pointer;flex:none}
.bt:hover{background:#e6eaf0}
.bt.red{color:#d93025}
.bt.red:hover{background:#fdeceb}
.empty{padding:40px 0;text-align:center;color:#b6bcc4;font-size:12px}
</style></head><body>
<div class=""hd""><b>下载</b><span class=""n"" id=""cnt"">0 个进行中</span><span class=""sp""></span><button class=""x"" data-a=""close"">✕</button></div>
<div class=""tabs""><div class=""tab on"" data-a=""tab"" data-t=""a"">进行中</div><div class=""tab"" data-a=""tab"" data-t=""f"">已下载<b id=""fcnt""></b></div></div>
<div class=""bar""><span class=""dir"" id=""dir""></span><span class=""link"" data-a=""folder"">打开目录</span><span class=""link"" data-a=""pauseall"">全部暂停/继续</span></div>
<div class=""list"" id=""ls""></div>
<div class=""list"" id=""fl"" style=""display:none""></div>
</body></html>";
	private static readonly string HistHtml = @"
<!doctype html><html><head><meta charset=""utf-8""><style>
*{box-sizing:border-box;margin:0;padding:0}
html,body{height:100%}
body{font:13px/1.5 ""Segoe UI"",""Microsoft YaHei"",system-ui;background:#fff;color:#1f2329;display:flex;flex-direction:column;overflow:hidden}
.hd{display:flex;align-items:center;padding:14px 16px 8px}
.hd b{font-size:15px;font-weight:600;flex:1}
.x{border:0;background:transparent;font-size:15px;cursor:pointer;color:#9aa1ab;padding:2px 4px;border-radius:6px}
.x:hover{color:#1f2329;background:#f2f4f7}
.sw{padding:4px 16px 10px}
input{width:100%;height:34px;border:1px solid #e3e6eb;border-radius:9px;padding:0 12px;font-size:12.5px;outline:none;background:#f7f8fa;color:#1f2329}
input:focus{border-color:#2b6cf6;background:#fff}
.tabs{display:flex;gap:18px;padding:0 16px;border-bottom:1px solid #eef0f3}
.tab{padding:8px 0;font-size:12.5px;color:#6b7280;cursor:pointer;border-bottom:2px solid transparent;user-select:none}
.tab.on{color:#2b6cf6;border-color:#2b6cf6;font-weight:600}
.list{flex:1;overflow:auto;padding:4px 8px 12px}
.grp{font-size:11px;color:#9aa1ab;padding:10px 8px 5px;font-weight:600}
.it{display:flex;align-items:center;gap:10px;padding:7px 8px;border-radius:9px;cursor:pointer}
.it:hover{background:#f2f5fa}
.fav{width:18px;height:18px;border-radius:5px;flex:none;display:flex;align-items:center;justify-content:center;color:#fff;font-size:10px;font-weight:700}
.tt{flex:1;min-width:0}
.nm{font-size:12.5px;white-space:nowrap;overflow:hidden;text-overflow:ellipsis}
.host{font-size:10.5px;color:#9aa1ab;white-space:nowrap;overflow:hidden;text-overflow:ellipsis}
.wm{font-size:11px;color:#9aa1ab;flex:none}
.empty{padding:34px 0;text-align:center;color:#b6bcc4;font-size:12px}
</style></head><body>
<div class=""hd""><b id=""ttl"">历史记录</b><button class=""x"" id=""cls"">✕</button></div>
<div class=""sw""><input id=""q"" placeholder=""搜索历史记录""></div>
<div class=""tabs""><div class=""tab"" data-m=""h"">历史</div><div class=""tab"" data-m=""b"">收藏夹</div></div>
<div class=""list"" id=""ls""></div>
<script>
var D={h:__DATA_H__,b:__DATA_B__};
var mode='__MODE__';
function host(u){try{return new URL(u).host.replace(/^www[.]/,'')}catch(e){return u}}
function col(h){var s=0;for(var i=0;i<h.length;i++){s=(s*31+h.charCodeAt(i))%360}return 'hsl('+s+',60%,52%)'}
function esc(v){return (v||'').replace(/&/g,'&amp;').replace(/</g,'&lt;')}
function render(){
  var q=document.getElementById('q').value.trim().toLowerCase();
  var arr=D[mode]||[];
  var out='';
  var last='';
  for(var i=0;i<arr.length;i++){
    var o=arr[i];
    if(q && (o.t||'').toLowerCase().indexOf(q)<0 && (o.u||'').toLowerCase().indexOf(q)<0){continue;}
    if(mode==='h' && o.d && o.d!==last){last=o.d;out+='<div class=""grp"">'+esc(o.d)+'</div>';}
    var hh=host(o.u);
    out+='<div class=""it"" data-u=""'+encodeURIComponent(o.u)+'"">'
      +'<div class=""fav"" style=""background:'+col(hh)+'"">'+esc(hh.substring(0,1).toUpperCase())+'</div>'
      +'<div class=""tt""><div class=""nm"">'+esc(o.t||hh)+'</div><div class=""host"">'+esc(hh)+'</div></div>'
      +'<div class=""wm"">'+esc(o.w||'')+'</div></div>';
  }
  document.getElementById('ls').innerHTML=out||'<div class=""empty"">这里还没有记录</div>';
  document.getElementById('ttl').textContent=(mode==='h'?'历史记录':'收藏夹');
  document.getElementById('q').placeholder=(mode==='h'?'搜索历史记录':'搜索收藏');
  var ts=document.querySelectorAll('.tab');
  for(var j=0;j<ts.length;j++){ts[j].className='tab'+(ts[j].getAttribute('data-m')===mode?' on':'');}
}
document.getElementById('ls').addEventListener('click',function(e){
  var el=e.target;
  while(el&&el!==this){
    if(el.getAttribute&&el.getAttribute('data-u')){parent.postMessage('vl-nav:'+decodeURIComponent(el.getAttribute('data-u')),'*');return;}
    el=el.parentNode;
  }
});
var tabs=document.querySelectorAll('.tab');
for(var k=0;k<tabs.length;k++){tabs[k].addEventListener('click',function(){mode=this.getAttribute('data-m');render();});}
document.getElementById('q').addEventListener('input',render);
document.getElementById('cls').addEventListener('click',function(){parent.postMessage('vl-close','*');});
document.addEventListener('keydown',function(e){if(e.key==='Escape'){parent.postMessage('vl-close','*');}});
render();
</script></body></html>
";
	private static readonly string DlScript = @"window.__vlShowDl = function (html) {
  window.__vlHideDl();
  var f = document.createElement('iframe');
  f.id = 'vl-dl-frame';
  f.style.cssText = 'position:fixed;right:16px;top:14px;width:458px;height:60vh;min-height:320px;max-height:620px;border:0;z-index:2147483647;border-radius:16px;box-shadow:0 18px 60px rgba(0,0,0,.32);background:#fff;color-scheme:light';
  f.addEventListener('load', function () {
    try { xyDlBind(f); } catch (e) { }
    try { xyDlPaint(f); } catch (e) { }
  });
  f.srcdoc = html;
  document.documentElement.appendChild(f);
};
var xyDlState = null, xyDlFiles = [], xyDlMode = 'a';
window.__vlHideDl = function () {
  var f = document.getElementById('vl-dl-frame');
  if (f) { f.parentNode.removeChild(f); }
};
function xyDlFm(n) {
  n = Number(n) || 0;
  if (n <= 0) { return '0 B'; }
  var u = ['B', 'KB', 'MB', 'GB', 'TB'], i = 0, v = n;
  while (v >= 1024 && i < 4) { v /= 1024; i++; }
  return (v < 10 ? v.toFixed(1) : Math.round(v)) + ' ' + u[i];
}
function xyDlEsc(v) {
  return String(v == null ? '' : v).replace(/&/g, '&amp;').replace(/</g, '&lt;').replace(/>/g, '&gt;').replace(/""/g, '&quot;');
}
function xyDlStt(x) {
  if (x.st == 'downloading') { return ['进行中', '']; }
  if (x.st == 'paused') { return ['已暂停', 'pause']; }
  if (x.st == 'done') { return ['已完成', 'done']; }
  if (x.st == 'error') { return ['失败', 'err']; }
  if (x.st == 'canceled') { return ['已取消', '']; }
  return ['等待', ''];
}
function xyDlPaintTabs(f) {
  var d = f.contentDocument;
  if (!d) { return; }
  var tb = d.querySelectorAll('.tabs .tab');
  for (var i = 0; i < tb.length; i++) {
    var t = tb[i].getAttribute('data-t');
    tb[i].className = 'tab' + (t === xyDlMode ? ' on' : '');
  }
  var a = d.getElementById('ls'), b = d.getElementById('fl');
  if (a) { a.style.display = (xyDlMode === 'a') ? '' : 'none'; }
  if (b) { b.style.display = (xyDlMode === 'f') ? '' : 'none'; }
}
function xyDlPaintItems(f) {
  var d = f.contentDocument;
  if (!d) { return; }
  var S = xyDlState;
  var dir = d.getElementById('dir');
  if (dir) {
    dir.textContent = (S && S.dir) ? S.dir : '';
    dir.title = (S && S.dir) ? S.dir : '';
  }
  var cnt = d.getElementById('cnt');
  if (cnt) { cnt.textContent = ((S && S.act) ? S.act : 0) + ' 个进行中'; }
  var items = (S && S.items) ? S.items : [];
  var out = '';
  for (var i = 0; i < items.length; i++) {
    var x = items[i], r = xyDlStt(x); if (x.st === 'done') { continue; }
    var pct = Math.max(0, Math.min(100, Number(x.pct) || 0));
    var meta = '';
    if (x.st == 'done') { meta = xyDlFm(x.done || x.total) + ' · 已保存'; }
    else if (x.st == 'error') { meta = xyDlEsc(x.err || '下载失败'); }
    else if (x.st == 'canceled') { meta = '已取消，临时文件已删'; }
    else { meta = xyDlFm(x.done) + ' / ' + (x.total > 0 ? xyDlFm(x.total) : '未知') + ' · ' + (x.spd > 0 ? xyDlFm(x.spd) + '/s' : '连接中…') + (x.eta ? ' · 剩余 ' + xyDlEsc(x.eta) : '') + ' · ' + pct.toFixed(1) + '%'; }
    var btn = '';
    if (x.st == 'downloading') { btn += '<button class=""bt"" data-a=""pause"" data-i=""' + x.id + '"">暂停</button>'; }
    if (x.st == 'paused') { btn += '<button class=""bt"" data-a=""resume"" data-i=""' + x.id + '"">继续</button>'; }
    if (x.st == 'downloading' || x.st == 'paused') { btn += '<button class=""bt red"" data-a=""cancel"" data-i=""' + x.id + '"">取消</button>'; }
    if (x.st == 'done') { btn += '<button class=""bt"" data-a=""open"" data-i=""' + x.id + '"">打开</button>'; }
    if (x.st == 'error' || x.st == 'canceled') { btn += '<button class=""bt"" data-a=""retry"" data-i=""' + x.id + '"">重新下载</button>'; }
    if (x.st == 'queued') { btn += '<button class=""bt"" data-a=""start"" data-i=""' + x.id + '"">开始</button>'; }
    btn += '<button class=""bt red"" data-a=""remove"" data-i=""' + x.id + '"">删除</button>';
    var pc = (x.st == 'paused') ? 'pb pause' : ((x.st == 'done') ? 'pb done' : 'pb');
    out += '<div class=""it""><div class=""r1""><div class=""nm"" title=""' + xyDlEsc(x.name) + '"">' + xyDlEsc(x.name) + '</div><div class=""st ' + r[1] + '"">' + r[0] + '</div></div>'
      + '<div class=""' + pc + '""><i style=""width:' + pct + '%""></i></div>'
      + '<div class=""meta""><span class=""g"">' + meta + '</span>' + btn + '</div></div>';
  }
  var ls = d.getElementById('ls');
  if (ls) { ls.innerHTML = out || '<div class=""empty"">还没有下载任务 · 在网页右下角点 ⤓</div>'; }
}
function xyDlPaintFiles(f) {
  var d = f.contentDocument;
  if (!d) { return; }
  var arr = xyDlFiles || [];
  var out = '';
  for (var i = 0; i < arr.length; i++) {
    var x = arr[i];
    out += '<div class=""it""><div class=""r1""><div class=""nm"" title=""' + xyDlEsc(x.p) + '"">' + xyDlEsc(x.n) + '</div><div class=""st done"">已保存</div></div>'
      + '<div class=""meta""><span class=""g"">' + xyDlFm(x.sz) + ' · ' + xyDlEsc(x.t) + '</span>'
      + '<button class=""bt"" data-a=""openfile"" data-p=""' + encodeURIComponent(x.p) + '"">播放</button>'
      + '<button class=""bt"" data-a=""reveal"" data-p=""' + encodeURIComponent(x.p) + '"">定位</button>'
      + '<button class=""bt red"" data-a=""delfile"" data-p=""' + encodeURIComponent(x.p) + '"">删除</button></div></div>';
  }
  var fl = d.getElementById('fl');
  if (fl) { fl.innerHTML = out || '<div class=""empty"">还没有下载完成的文件 · 下完自动出现在这里</div>'; }
  var fc = d.getElementById('fcnt');
  if (fc) { fc.textContent = arr.length ? String(arr.length) : ''; }
}
function xyDlPaint(f) {
  try { xyDlPaintTabs(f); xyDlPaintItems(f); xyDlPaintFiles(f); } catch (e) { }
}
function xyDlBind(f) {
  var d = f.contentDocument;
  if (!d) { return; }
  d.addEventListener('click', function (e) {
    var el = e.target;
    while (el && el !== d.body && (!el.getAttribute || !el.getAttribute('data-a'))) { el = el.parentNode; }
    if (!el || !el.getAttribute) { return; }
    var a = el.getAttribute('data-a');
    if (!a) { return; }
    if (a === 'close') { window.__vlHideDl(); return; }
    if (a === 'tab') {
      xyDlMode = el.getAttribute('data-t');
      xyDlPaint(f);
      if (xyDlMode === 'f') { try { window.chrome.webview.postMessage('vldl|files'); } catch (x) { } }
      return;
    }
    if (a === 'delfile') {
      if (el.getAttribute('data-ok') !== '1') {
        el.setAttribute('data-ok', '1');
        el.textContent = '确认删除';
        setTimeout(function () { try { el.setAttribute('data-ok', '0'); el.textContent = '删除'; } catch (x) { } }, 2600);
        return;
      }
    }
    var v = el.getAttribute('data-p');
    if (!v) { v = el.getAttribute('data-i'); }
    try { window.chrome.webview.postMessage('vldl|' + (v ? a + '|' + v : a)); } catch (x) { }
  });
  d.addEventListener('keydown', function (e) { if (e.key === 'Escape') { window.__vlHideDl(); } });
}
window.__vlDlSync = function (s) {
  if (s) { xyDlState = s; }
  var f = document.getElementById('vl-dl-frame');
  if (f) { xyDlPaint(f); }
};
window.__vlDlFiles = function (a) {
  xyDlFiles = a || [];
  var f = document.getElementById('vl-dl-frame');
  if (f) { xyDlPaint(f); }
};";
	private static readonly string HistScript = @"
window.__vlShowHist = function (html) {
  window.__vlHideHist();
  var mask = document.createElement('div');
  mask.id = 'vl-hist-mask';
  mask.style.cssText = 'position:fixed;left:0;top:0;right:0;bottom:0;z-index:2147483646;background:transparent';
  mask.addEventListener('mousedown', function () { window.__vlHideHist(); });
  document.documentElement.appendChild(mask);
  var f = document.createElement('iframe');
  f.id = 'vl-hist-frame';
  f.style.cssText = 'position:fixed;right:16px;top:14px;width:436px;height:74vh;border:0;z-index:2147483647;border-radius:16px;box-shadow:0 18px 60px rgba(0,0,0,.32);background:#fff;color-scheme:light';
  f.setAttribute('allow', 'clipboard-write');
  f.srcdoc = html;
  document.documentElement.appendChild(f);
};
window.__vlHideHist = function () {
  var f = document.getElementById('vl-hist-frame');
  if (f) { f.parentNode.removeChild(f); }
  var m = document.getElementById('vl-hist-mask');
  if (m) { m.parentNode.removeChild(m); }
};
window.addEventListener('message', function (e) {
  try {
    var d = e.data;
    if (!d || typeof d !== 'string') { return; }
    if (d === 'vl-close') { window.__vlHideHist(); return; }
    if (d.indexOf('vl-nav:') === 0) {
      window.__vlHideHist();
      window.chrome.webview.postMessage('nav|' + d.substring(7));
    }
  } catch (x) { }
});
";
	private static readonly string PlayerBridgeScript = @"
(function(){
  var mk = function(){
    if (document.getElementById('vlib-play')) return;
    if (!document.body) return;
    var b = document.createElement('div');
    b.id = 'vlib-play';
    b.textContent = '▶ 用内置播放器';
    b.style.cssText = 'position:fixed;right:18px;bottom:18px;z-index:2147483000;background:linear-gradient(135deg,#3b82f6,#2563eb);color:#fff;font:600 12px/1 ""Microsoft YaHei"",sans-serif;padding:10px 15px;border-radius:20px;cursor:pointer;box-shadow:0 6px 22px rgba(37,99,235,.45);opacity:.85;transition:opacity .18s,transform .18s;user-select:none';
    b.onmouseenter = function(){ b.style.opacity = '1'; b.style.transform = 'translateY(-1px)'; };
    b.onmouseleave = function(){ b.style.opacity = '.85'; b.style.transform = 'none'; };
    b.onclick = function(){
      try {
        document.querySelectorAll('video').forEach(function (v) { try { v.pause(); v.muted = true; } catch (e) {} });
        window.chrome.webview.postMessage('play|' + location.href);
        b.textContent = '▶ 已发送';
        setTimeout(function(){ b.textContent = '▶ 用内置播放器'; }, 2500);
      } catch (e) {}
    };
    document.body.appendChild(b);
    var upd = function () {
      var e = document.getElementById('vlib-play');
      if (!e) return;
      var ok = /\/video\/|\/bangumi\/play\/|modal_id=/.test(location.href);
      e.style.display = ok ? 'block' : 'none';
    };
    upd();
    setInterval(upd, 1200);
  };
  if (document.body) mk(); else document.addEventListener('DOMContentLoaded', mk);
})();";

	private static readonly string NewTabScript = @"
(function(){
  try {
    if (!/bilibili\.com$/.test(location.hostname)) return;
    document.addEventListener('click', function (ev) {
      try {
        var t = ev.target;
        var a = (t && t.closest) ? t.closest('a[href]') : null;
        if (!a) return;
        var h = a.href || '';
        if (!/^https?:\/\/[^\/]*bilibili\.com\//.test(h)) return;
        if (/^\/(video|bangumi\/play)\//.test(location.pathname)) return;
        if (!/^https?:\/\/[^\/]*bilibili\.com\/(video|bangumi\/play|list)\//.test(h)) return;
        ev.preventDefault();
        ev.stopPropagation();
        window.chrome.webview.postMessage('newtab|' + h);
      } catch (e) {}
    }, true);
  } catch (e) {}
})();";

	private static string WvLoaderPath => Path.Combine(Path.GetDirectoryName(MpvEngineFile), "WebView2Loader.dll");

	private static bool EnsureWvLoader()
	{
		if (wvLoaderReady)
		{
			return true;
		}
		try
		{
			string text = Path.GetDirectoryName(WvLoaderPath);
			if (!Directory.Exists(text))
			{
				Directory.CreateDirectory(text);
			}
			if (!File.Exists(WvLoaderPath))
			{
				using (Stream stream = System.Reflection.Assembly.GetExecutingAssembly().GetManifestResourceStream("WebView2Loader.dll"))
				{
					if (stream == null)
					{
						return false;
					}
					using FileStream destination = File.Create(WvLoaderPath);
					stream.CopyTo(destination);
				}
			}
			Microsoft.Web.WebView2.Core.CoreWebView2Environment.SetLoaderDllFolderPath(text);
			wvLoaderReady = true;
			return true;
		}
		catch (Exception ex)
		{
			MpvLog("wv loader err: " + ex.Message);
			return false;
		}
	}


	private void ApplyDetail()
	{
		bool flag = showDetail && !webShowing;
		if (colDetail != null)
		{
			colDetail.Width = (flag ? new GridLength(292.0) : new GridLength(0.0));
		}
		if (detailPane != null)
		{
			detailPane.Visibility = (flag ? Visibility.Visible : Visibility.Collapsed);
		}
		if (btnDetail != null)
		{
			btnDetail.Visibility = (webShowing ? Visibility.Collapsed : Visibility.Visible);
			btnDetail.Opacity = (showDetail ? 1.0 : 0.55);
		}
		ApplyDetailZoneExtras();
	}

	private void ApplyDetailZoneExtras()
	{
		if (lblZone != null)
		{
			lblZone.Text = (!webShowing ? Loc.T("本地媒体库") : ((webWhich == "dy") ? Loc.T("抖音") : ((webWhich == "gen") ? Loc.T("浏览器") : Loc.T("哔哩哔哩"))));
		}
		Visibility visibility = (webShowing ? Visibility.Collapsed : Visibility.Visible);
		if (btnView != null)
		{
			btnView.Visibility = visibility;
		}
		if (cmbSort != null)
		{
			cmbSort.Visibility = visibility;
		}
		if (lblSort != null)
		{
			lblSort.Visibility = visibility;
		}
		ApplyImmersive();
	}

	private void ApplyLocalZone()
	{
		bool show = navSubOpen && !webShowing;
		if (scanBox != null) scanBox.Visibility = (show ? Visibility.Visible : Visibility.Collapsed);
		if (lblNavFold != null) lblNavFold.Text = (show ? "⌄" : "›");
		ApplyDetail();
	}
	private void HideWebPage()
	{
		webShowing = false;
		PauseAllViews();
		ApplyLocalZone();
		try
		{
			UpdateStats();
		}
		catch
		{
		}
		if (navLocal != null && navLocal.IsChecked != true)
		{
			navLocal.IsChecked = true;
		}
		if (webHost != null)
		{
			webHost.Visibility = Visibility.Collapsed;
		}
		if (gridHost != null && !iconMode)
		{
			gridHost.Visibility = Visibility.Visible;
		}
		if (iconHost != null && iconMode)
		{
			iconHost.Visibility = Visibility.Visible;
		}
	}

	private string HistFilePath(bool bookmarks)
	{
		return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, bookmarks ? "bookmarks.tsv" : "history.tsv");
	}

	private void AddHistory(string title, string url)
	{
		try
		{
			if (string.IsNullOrEmpty(url) || url.StartsWith("about:", StringComparison.OrdinalIgnoreCase) || url.StartsWith("edge:", StringComparison.OrdinalIgnoreCase) || url.IndexOf("yingxia.home", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				return;
			}
			string text = (title ?? "").Replace("\t", " ").Replace("\r", " ").Replace("\n", " ").Trim();
			if (text.Length == 0)
			{
				text = ShortUrl(url);
			}
			if (text.Length > 80)
			{
				text = text.Substring(0, 80);
			}
			List<string> list = new List<string>();
			string path = HistFilePath(false);
			if (File.Exists(path))
			{
				string[] array = File.ReadAllLines(path, Encoding.UTF8);
				foreach (string line in array)
				{
					if (line.Length != 0 && !line.EndsWith("\t" + url, StringComparison.Ordinal))
					{
						list.Add(line);
					}
				}
			}
			list.Insert(0, text + "\t" + url + "\t" + DateTime.Now.ToString("MM-dd HH:mm"));
			if (list.Count > 300)
			{
				list.RemoveRange(300, list.Count - 300);
			}
			File.WriteAllLines(path, list.ToArray(), new UTF8Encoding(false));
		}
		catch (Exception ex)
		{
			MpvLog("hist err: " + ex.Message);
		}
	}

	private void ShowHist(bool bookmarks)
	{
		histIsBmk = bookmarks;
		if (histHost == null)
		{
			return;
		}
		histTable = new System.Data.DataTable();
		histTable.Columns.Add("Title");
		histTable.Columns.Add("Url");
		histTable.Columns.Add("When");
		try
		{
			string path = HistFilePath(bookmarks);
			if (File.Exists(path))
			{
				foreach (string line in File.ReadAllLines(path, Encoding.UTF8))
				{
					if (line.Length == 0)
					{
						continue;
					}
					string[] array = line.Split('\t');
					if (array.Length >= 2)
					{
						histTable.Rows.Add(array[0], array[1], (array.Length > 2) ? array[2] : "");
					}
				}
			}
		}
		catch
		{
		}
		histList.ItemsSource = histTable.DefaultView;
		if (histTitle != null)
		{
			histTitle.Text = (bookmarks ? Loc.T("收藏夹") : Loc.T("浏览历史"));
		}
		if (histCount != null)
		{
			histCount.Text = histTable.Rows.Count + Loc.T(" 条 · 双击任意一条即可打开");
		}
		if (btnHistTab != null)
		{
			btnHistTab.Content = (bookmarks ? Loc.T("历史记录") : Loc.T("收藏夹"));
		}
		histShowing = true;
		histHost.Visibility = Visibility.Visible;
		if (webHost != null)
		{
			webHost.Visibility = Visibility.Collapsed;
		}
	}

	private void CloseHist()
	{
		histShowing = false;
		if (histHost != null)
		{
			histHost.Visibility = Visibility.Collapsed;
		}
		if (webHost != null && webShowing)
		{
			webHost.Visibility = Visibility.Visible;
		}
	}

	private void RefreshBmkStar()
	{
		try
		{
			if (btnBmk == null || webView == null || webView.CoreWebView2 == null)
			{
				return;
			}
			string text = webView.CoreWebView2.Source;
			bool flag = false;
			string path = HistFilePath(true);
			if (File.Exists(path))
			{
				foreach (string line in File.ReadAllLines(path, Encoding.UTF8))
				{
					string[] array = line.Split('\t');
					if (array.Length >= 2 && array[1] == text)
					{
						flag = true;
						break;
					}
				}
			}
			btnBmk.Content = (flag ? "★" : "☆");
		}
		catch
		{
		}
	}

	private void ToggleBookmark()
	{
		try
		{
			if (webView == null || webView.CoreWebView2 == null)
			{
				return;
			}
			string text = webView.CoreWebView2.Source;
			if (string.IsNullOrEmpty(text))
			{
				return;
			}
			string text2 = webView.CoreWebView2.DocumentTitle;
			string path = HistFilePath(true);
			List<string> list = new List<string>();
			bool flag = false;
			if (File.Exists(path))
			{
				foreach (string line in File.ReadAllLines(path, Encoding.UTF8))
				{
					if (line.Length == 0)
					{
						continue;
					}
					string[] array = line.Split('\t');
					if (array.Length >= 2 && array[1] == text)
					{
						flag = true;
					}
					else
					{
						list.Add(line);
					}
				}
			}
			if (!flag)
			{
				string text3 = (text2 ?? "").Replace("\t", " ").Trim();
				if (text3.Length == 0)
				{
					text3 = ShortUrl(text);
				}
				list.Insert(0, text3 + "\t" + text + "\t" + DateTime.Now.ToString("MM-dd HH:mm"));
			}
			File.WriteAllLines(path, list.ToArray(), new UTF8Encoding(false));
			RefreshBmkStar();
			if (webState != null)
			{
				webState.Text = (flag ? Loc.T("已取消收藏") : Loc.T("已加入收藏夹"));
			}
		}
		catch (Exception ex)
		{
			MpvLog("bmk err: " + ex.Message);
		}
	}

	private static string JsString(string v)
	{
		StringBuilder stringBuilder = new StringBuilder("\"");
		foreach (char c in v)
		{
			switch (c)
			{
			case '\\':
				stringBuilder.Append("\\\\");
				break;
			case '"':
				stringBuilder.Append("\\\"");
				break;
			case '\n':
				stringBuilder.Append("\\n");
				break;
			case '\r':
				break;
			case '\t':
				stringBuilder.Append("\\t");
				break;
			default:
				stringBuilder.Append(c);
				break;
			}
		}
		stringBuilder.Append("\"");
		return stringBuilder.ToString();
	}

	private static string EscJs(string v)
	{
		if (v == null)
		{
			return "";
		}
		return v.Replace("\\", "").Replace("'", " ").Replace("\r", " ").Replace("\n", " ");
	}

	private string HistArray(bool bookmarks)
	{
		StringBuilder stringBuilder = new StringBuilder("[");
		try
		{
			string path = HistFilePath(bookmarks);
			if (File.Exists(path))
			{
				int num = 0;
				foreach (string line in File.ReadAllLines(path, Encoding.UTF8))
				{
					if (line.Length == 0)
					{
						continue;
					}
					string[] array = line.Split('\t');
					if (array.Length < 2)
					{
						continue;
					}
					string text = (array.Length > 2) ? array[2] : "";
					string text2 = "";
					string text3 = text;
					if (text.Length >= 11)
					{
						string text4 = text.Substring(0, 5);
						text3 = text.Substring(6);
						string text5 = DateTime.Now.ToString("MM-dd");
						string text6 = DateTime.Now.AddDays(-1.0).ToString("MM-dd");
						text2 = ((text4 == text5) ? "今天" : ((text4 == text6) ? "昨天" : text4.Replace("-", "月") + "日"));
					}
					if (num > 0)
					{
						stringBuilder.Append(",");
					}
					stringBuilder.Append("{t:'").Append(EscJs(array[0])).Append("',u:'").Append(EscJs(array[1]))
						.Append("',w:'").Append(EscJs(text3)).Append("',d:'").Append(EscJs(text2)).Append("'}");
					num++;
				}
			}
		}
		catch
		{
		}
		stringBuilder.Append("]");
		return stringBuilder.ToString();
	}

		private void RefreshDlLabel()
		{
			if (lblDlDir != null)
			{
				lblDlDir.Text = DlDir();
			}
		}

		private string DlDir()
		{
			if (string.IsNullOrEmpty(dlDir))
			{
				dlDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "下载");
			}
			return dlDir;
		}

		private void LanCollectInto(List<string> files, HashSet<string> seen, string p)
		{
			try
			{
				if (string.IsNullOrEmpty(p))
				{
					return;
				}
				if (Directory.Exists(p))
				{
					string idx = Path.Combine(p, "index.m3u8");
					if (File.Exists(idx))
					{
						if (seen.Add(idx))
						{
							files.Add(idx);
						}
						return;
					}
					string[] m3 = Directory.GetFiles(p, "*.m3u8", System.IO.SearchOption.TopDirectoryOnly);
					if (m3.Length > 0)
					{
						if (seen.Add(m3[0]))
						{
							files.Add(m3[0]);
						}
						return;
					}
					string[] subs = Directory.GetDirectories(p);
					foreach (string sub in subs)
					{
						string sidx = Path.Combine(sub, "index.m3u8");
						if (File.Exists(sidx))
						{
							if (seen.Add(sidx))
							{
								files.Add(sidx);
							}
							return;
						}
						string[] sm = Directory.GetFiles(sub, "*.m3u8", System.IO.SearchOption.TopDirectoryOnly);
						if (sm.Length > 0)
						{
							if (seen.Add(sm[0]))
							{
								files.Add(sm[0]);
							}
							return;
						}
					}
					string[] mp = Directory.GetFiles(p, "*.mp4", System.IO.SearchOption.TopDirectoryOnly);
					foreach (string f2 in mp)
					{
						if (seen.Add(f2))
						{
							files.Add(f2);
						}
					}
					return;
				}
				if (!File.Exists(p))
				{
					return;
				}
				string ext = Path.GetExtension(p).ToLowerInvariant();
				if (ext == ".m3u8" || ext == ".mp4" || ext == ".hls" || ext == ".mp3")
				{
					if (seen.Add(p))
					{
						files.Add(p);
					}
				}
			}
			catch
			{
			}
		}

		private List<string> LanCollect()
		{
			List<string> files = new List<string>();
			HashSet<string> seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			try
			{
				foreach (DataRow row in table.Rows)
				{
					LanCollectInto(files, seen, Convert.ToString(row["Path"]));
				}
			}
			catch
			{
			}
			try
			{
				string dl = DlDir();
				if (Directory.Exists(dl))
				{
					foreach (string d in Directory.GetDirectories(dl))
					{
						LanCollectInto(files, seen, d);
					}
					foreach (string f in Directory.GetFiles(dl))
					{
						LanCollectInto(files, seen, f);
					}
				}
			}
			catch
			{
			}
			return files;
		}

		private void ToggleLanCast()
		{

			if (LanCast.IsRunning)
			{
				LanCast.Stop();
				if (txtLanUrl != null)
				{
					txtLanUrl.Visibility = Visibility.Collapsed;
				}
				try
				{
					System.Windows.MessageBox.Show(Loc.T("手机上看已关闭。"), Loc.T("影匣"), MessageBoxButton.OK, MessageBoxImage.Information);
				}
				catch
				{
				}
				return;
			}
			List<string> files = LanCollect();
			if (files.Count == 0)
			{
				System.Windows.MessageBox.Show(Loc.T("库里没有可播的 m3u8 / mp4，先抓几个网页视频再来。"), Loc.T("手机上看"), MessageBoxButton.OK, MessageBoxImage.Warning);
				return;
			}
			string err;
			if (!LanCast.Start(files, out err))
			{
				System.Windows.MessageBox.Show(Loc.T("服务没起来：") + err, Loc.T("手机上看"), MessageBoxButton.OK, MessageBoxImage.Warning);
				return;
			}
			string url = LanCast.Url();
			if (url.Length == 0)
			{
				System.Windows.MessageBox.Show(Loc.T("没检测到局域网 IP —— 电脑先连上 WiFi 或网线。"), Loc.T("手机上看"), MessageBoxButton.OK, MessageBoxImage.Warning);
				return;
			}
			if (txtLanUrl != null)
			{
				txtLanUrl.Text = url;
				txtLanUrl.Visibility = Visibility.Visible;
				try
				{
					txtLanUrl.Focus();
					txtLanUrl.SelectAll();
				}
				catch
				{
				}
			}
			System.Windows.MessageBox.Show(Loc.T("已开启，手机和电脑连同一个 WiFi，Safari 打开：\n\n") + url + Loc.T("\n\n（地址已填在设置里，按 Ctrl+C 直接复制）\n共 ") + files.Count.ToString() + Loc.T(" 个可播。\n第一次开如果有 Windows 防火墙弹窗，点「允许访问」。\n再点一次这个按钮就是关掉。"), Loc.T("手机上看"), MessageBoxButton.OK, MessageBoxImage.Information);
		}

		private static string DlFileName(string url)
		{
			try
			{
				string text = url;
				int num = text.IndexOf('?');
				if (num > 0)
				{
					text = text.Substring(0, num);
				}
				num = text.IndexOf('#');
				if (num > 0)
				{
					text = text.Substring(0, num);
				}
				num = text.LastIndexOf('/');
				string text2 = (num >= 0) ? text.Substring(num + 1) : text;
				try
				{
					text2 = Uri.UnescapeDataString(text2);
				}
				catch
				{
				}
				char[] invalidFileNameChars = Path.GetInvalidFileNameChars();
				foreach (char c in invalidFileNameChars)
				{
					text2 = text2.Replace(c, '_');
				}
				if (text2.Length == 0)
				{
					text2 = "video";
				}
				string text3 = text2.ToLowerInvariant();
				if (text3.EndsWith(".m3u8"))
				{
					text2 = text2.Substring(0, text2.Length - 5) + ".mp4";
				}
				else if (text3.LastIndexOf('.') <= 0)
				{
					text2 += ".mp4";
				}
				if (text2.Length > 120)
				{
					text2 = text2.Substring(text2.Length - 120);
				}
				return text2;
			}
			catch
			{
				return "video_" + DateTime.Now.ToString("HHmmss") + ".mp4";
			}
		}

		private static string DlUnique(string dir, string name)
		{
			string text = Path.Combine(dir, name);
			if (!File.Exists(text))
			{
				return text;
			}
			string text2 = Path.GetFileNameWithoutExtension(name);
			string text3 = Path.GetExtension(name);
			for (int i = 1; i < 999; i++)
			{
				text = Path.Combine(dir, text2 + " (" + i + ")" + text3);
				if (!File.Exists(text))
				{
					return text;
				}
			}
			return Path.Combine(dir, text2 + "_" + DateTime.Now.Ticks + text3);
		}

		private void UiDo(Action a)
		{
			try
			{
				Window.Dispatcher.BeginInvoke(a);
			}
			catch
			{
			}
		}

		private class DlItem
		{
			public string Id = "";
			public string Url = "";
			public string Referer = "";
			public string Name = "";
			public string Path = "";
			public string Status = "queued";
			public string Err = "";
			public string Eta = "";
			public string CookieFile = "";
			public string Fmt = "";
			public string Src = "";
			public bool Hls;
			public bool Aria;
			public long Total;
			public long Done;
			public long LastDone;
			public double Speed;
			public double Pct;
			public int Pid;
			public volatile bool Pause;
			public volatile bool Cancel;
		}

		private readonly List<DlItem> dlItems = new List<DlItem>();
		private readonly object dlLock = new object();
		private int dlSeq;
		private int dlDoneSeen = -1;
		private System.Windows.Threading.DispatcherTimer dlTimer;

		private static readonly string DyInfoJs = @"(function(){
try{
var vw=innerWidth, vh=innerHeight;
function areaOf(e){ try{ var r=e.getBoundingClientRect(); var w=Math.min(r.right,vw)-Math.max(r.left,0); var h=Math.min(r.bottom,vh)-Math.max(r.top,0); return (w>0&&h>0)?w*h:0; }catch(x){ return 0; } }
function vidOf(root){ try{ if(!root||!root.querySelector) return ''; var e=root.querySelector('[data-e2e-vid]'); if(e){ var v=e.getAttribute('data-e2e-vid')||''; if(/^\d{15,}$/.test(v)) return v; } }catch(x){} return ''; }
function itemOf(el){ var n=el; while(n&&n.getAttribute){ if(n.getAttribute('data-e2e')==='feed-item') return n; n=n.parentNode; } return null; }
var id='';
var mu=(location.href||'').match(/[?&]modal_id=(\d{15,})/) || (location.href||'').match(/\/video\/(\d{15,})/);
if(mu){ id=mu[1]; }
if(!id){
  var av=document.querySelector('[data-e2e=feed-active-video]');
  if(av){ id=vidOf(itemOf(av)) || vidOf(av.parentNode) || vidOf(av); }
}
if(!id){
  var its=[].slice.call(document.querySelectorAll('[data-e2e=feed-item]'));
  var best=null, ba=0;
  for(var i=0;i<its.length;i++){ var a=areaOf(its[i]); if(a>ba){ ba=a; best=its[i]; } }
  if(best){ id=vidOf(best); }
}
if(!id){
  var vs=[].slice.call(document.querySelectorAll('video'));
  var vb=null, va2=0;
  for(var j=0;j<vs.length;j++){ var aa=areaOf(vs[j]); if(aa>va2){ va2=aa; vb=vs[j]; } }
  if(vb){ var it2=itemOf(vb); if(it2){ id=vidOf(it2); } }
}
if(!id){
  var all=document.querySelectorAll('[data-e2e-vid]');
  for(var k=0;k<all.length;k++){ var vv=all[k].getAttribute('data-e2e-vid')||''; if(/^\d{15,}$/.test(vv)){ id=vv; break; } }
}
var curDesc='';
try{
  var av2=document.querySelector('[data-e2e=feed-active-video]');
  var host=itemOf(av2)||document;
  var dd=host.querySelector('[data-e2e=video-desc]');
  if(dd){ curDesc=(dd.innerText||'').trim(); }
  if(!curDesc){ var dd2=document.querySelector('[data-e2e=video-desc]'); if(dd2){ curDesc=(dd2.innerText||'').trim(); } }
}catch(x){}
if(!id){ window.chrome.webview.postMessage('vldy|'); return; }
var api='https://www.douyin.com/aweme/v1/web/aweme/detail/?aweme_id='+id+'&aid=6383&device_platform=webapp&version_code=170400&device_type=1&os_version=10';
fetch(api,{credentials:'include'}).then(function(r){return r.text();}).then(function(t){
var j=null; try{ j=JSON.parse(t); }catch(e){}
var d=j&&j.aweme_detail;
if(!d){ window.chrome.webview.postMessage('vldy|'); return; }
var v=d.video||{}; var pa=v.play_addr||{}; var list=pa.url_list||[];
var url=list.length?list[list.length-1]:'';
if(!url&&v.play_addr_h264&&v.play_addr_h264.url_list&&v.play_addr_h264.url_list.length){ url=v.play_addr_h264.url_list[0]; }
url=(url||'').replace('/playwm/','/play/');
var title=(d.desc||'抖音视频').replace(/\|/g,' ').replace(/[\r\n\t]/g,' ');
if(title.length>40){ title=title.slice(0,40); }
var dDesc=(d.desc||'').replace(/\s+/g,'');
var cDesc=(curDesc||'').replace(/\s+/g,'');
if(cDesc.length>8&&dDesc.length>8&&cDesc.slice(0,10)!==dDesc.slice(0,10)){
  window.chrome.webview.postMessage('vldye|'+title+'|'+(curDesc||'').replace(/\|/g,' ').replace(/[\r\n\t]/g,' ').slice(0,50));
  return;
}
if(!url){ window.chrome.webview.postMessage('vldy|'); return; }
window.chrome.webview.postMessage('vldy2|'+title+'|'+url);
}).catch(function(e){ window.chrome.webview.postMessage('vldy|'); });
}catch(e){ try{ window.chrome.webview.postMessage('vldy|'); }catch(x){} }
})();";	private void SaveDouyinDirect(string title, string url)
	{
		string nm = string.IsNullOrEmpty(title) ? Loc.T("抖音视频") : title;
		string bad = "\\/:*?\"<>|";
		foreach (char ci in bad)
		{
			nm = nm.Replace(ci.ToString(), "_");
		}
		nm = nm.Trim();
		if (nm.Length == 0)
		{
			nm = Loc.T("抖音视频");
		}
		if (nm.Length > 44)
		{
			nm = nm.Substring(0, 44);
		}
		DlItem dlItem = new DlItem();
		dlItem.Url = url;
		dlItem.Hls = false;
		dlItem.Aria = true;
		dlItem.Src = ((webWhich == "dy") ? "dy" : "web");
		dlItem.Referer = "https://www.douyin.com/";
		Directory.CreateDirectory(DlDir());
		dlItem.Path = DlUnique(DlDir(), nm + ".mp4");
		dlItem.Name = Path.GetFileName(dlItem.Path);
		dlItem.Status = "queued";
		lock (dlLock)
		{
			dlSeq++;
			dlItem.Id = "d" + dlSeq;
			dlItems.Add(dlItem);
		}
		DlTouch();
		ShowDlOverlay();
		lblHint.Text = Loc.T("已加入下载任务：") + dlItem.Name;
		MpvLog("save douyin direct queued: " + url.Substring(0, Math.Min(120, url.Length)));
		dlItem.Status = "downloading";
		DlItem it2 = dlItem;
		System.Threading.Tasks.Task.Run(delegate
		{
			DlRun(it2);
		});
	}

	private void SaveCurrentVideo()
		{
			string u = null;
			string title = null;
			try
			{
				if (webView != null && webView.CoreWebView2 != null)
				{
					u = webView.CoreWebView2.Source;
					try
					{
						title = webView.CoreWebView2.DocumentTitle;
					}
					catch
					{
					}
				}
			}
			catch
			{
			}
			if (string.IsNullOrEmpty(u) || (!IsBiliUrl(u) && !IsDouyinUrl(u)))
			{
				lblHint.Text = Loc.T("当前页没有可下载的视频，先打开 B站 / 抖音 的视频页再点");
				return;
			}
			if (IsDouyinUrl(u))
			{
				try
				{
					webView.CoreWebView2.ExecuteScriptAsync(DyInfoJs);
				}
				catch
				{
				}
				lblHint.Text = Loc.T("正在识别当前抖音视频…");
				return;
			}
			if (!EnsureYtdlp())
			{
				lblHint.Text = Loc.T("解析组件解压失败，检查目录是否可写");
				return;
			}
			string site = (IsBiliUrl(u) ? "https://www.bilibili.com/" : "https://www.douyin.com/");
			string nm = ((title == null) ? "" : title);
			nm = nm.Replace("_哔哩哔哩_bilibili", "").Replace(" - 哔哩哔哩", "").Replace("_哔哩哔哩", "").Trim();
			string bad = "\\/:*?\"<>|";
			foreach (char ci in bad)
			{
				nm = nm.Replace(ci.ToString(), "_");
			}
			if (nm.Length == 0)
			{
				nm = Loc.T("视频");
			}
			if (nm.Length > 80)
			{
				nm = nm.Substring(0, 80);
			}
			DlItem dlItem = new DlItem();
			dlItem.Url = u;
			dlItem.Hls = true;
			dlItem.Src = ((webWhich == "bili") ? "bili" : "web");
			dlItem.Referer = site;
			dlItem.Fmt = "bv*[height<=1080][vcodec^=avc1]+ba/b";
			Directory.CreateDirectory(DlDir());
			dlItem.Path = DlUnique(DlDir(), nm + ".mp4");
			dlItem.Name = Path.GetFileName(dlItem.Path);
			dlItem.Status = "queued";
			lock (dlLock)
			{
				dlSeq++;
				dlItem.Id = "d" + dlSeq;
				dlItems.Add(dlItem);
			}
			DlTouch();
			ShowDlOverlay();
			lblHint.Text = Loc.T("已加入下载任务：") + dlItem.Name;
			MpvLog("save video queued: " + u);
			try
			{
				webView.CoreWebView2.CookieManager.GetCookiesAsync(site).ContinueWith(delegate(System.Threading.Tasks.Task<System.Collections.Generic.List<Microsoft.Web.WebView2.Core.CoreWebView2Cookie>> t)
				{
					string ck = null;
					try
					{
						System.Text.StringBuilder sb = new System.Text.StringBuilder("# Netscape HTTP Cookie File\n");
						Window.Dispatcher.Invoke(new Action(delegate
						{
							foreach (Microsoft.Web.WebView2.Core.CoreWebView2Cookie c in t.Result)
							{
								long exp = 0L;
								try
								{
									if (!c.IsSession)
									{
										exp = (long)(c.Expires.ToUniversalTime() - new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc)).TotalSeconds;
									}
								}
								catch
								{
								}
								sb.Append(c.Domain).Append('\t').Append(c.Domain.StartsWith(".") ? "TRUE" : "FALSE").Append('\t');
								sb.Append(string.IsNullOrEmpty(c.Path) ? "/" : c.Path).Append('\t');
								sb.Append(c.IsSecure ? "TRUE" : "FALSE").Append('\t');
								sb.Append(exp).Append('\t').Append(c.Name).Append('\t');
								sb.Append((c.Value ?? "").Replace("\t", "").Replace("\r", "").Replace("\n", ""));
								sb.Append('\n');
							}
						}));
						ck = Path.Combine(Path.GetTempPath(), "yx_ck_" + dlItem.Id + ".txt");
						File.WriteAllText(ck, sb.ToString(), new UTF8Encoding(false));
						MpvLog("cookies exported: " + ck);
					}
					catch (Exception ex)
					{
						ck = null;
						MpvLog("cookies export fail: " + ex.Message);
					}
					dlItem.CookieFile = (ck ?? "");
					dlItem.Status = "downloading";
					DlItem it2 = dlItem;
					System.Threading.Tasks.Task.Run(delegate
					{
						DlRun(it2);
					});
				});
			}
			catch (Exception ex)
			{
				MpvLog("cookies api fail: " + ex.Message);
				dlItem.Status = "downloading";
				DlItem it3 = dlItem;
				System.Threading.Tasks.Task.Run(delegate
				{
					DlRun(it3);
				});
			}
		}

		private void StartDownload(string url)
		{
			try
			{
				if (string.IsNullOrEmpty(url))
				{
					return;
				}
				string text = DlDir();
				Directory.CreateDirectory(text);
				DlItem dlItem = new DlItem();
				dlItem.Url = url;
				dlItem.Src = "web";
				dlItem.Hls = (url.IndexOf(".m3u8", StringComparison.OrdinalIgnoreCase) >= 0);
				dlItem.Referer = ((webView != null && webView.CoreWebView2 != null) ? webView.CoreWebView2.Source : "");
				lock (dlLock)
				{
					dlSeq++;
					dlItem.Id = "d" + dlSeq;
					dlItems.Add(dlItem);
				}
				dlItem.Path = DlUnique(text, DlFileName(url));
				dlItem.Name = Path.GetFileName(dlItem.Path);
				dlItem.Status = "downloading";
				MpvLog("dl start: " + url);
				DlTouch();
				ShowDlOverlay();
				DlItem item = dlItem;
				System.Threading.Tasks.Task.Run(delegate
				{
					DlRun(item);
				});
			}
			catch (Exception ex)
			{
				MpvLog("dl start err: " + ex.Message);
				lblHint.Text = Loc.T("下载启动失败：") + ex.Message;
			}
		}

		private void DlRun(DlItem it)
		{
			try
			{
				if (it.Aria)
				{
					DlRunAria(it);
				}
				else if (it.Hls)
				{
					DlRunHls(it);
				}
				else
				{
					DlRunDirect(it);
				}
				if (it.Cancel)
				{
					it.Status = "canceled";
					DlDrop(it);
					return;
				}
				it.Status = "done";
				it.Pct = 100.0;
				MpvLog("dl done: " + it.Path);
				string donePath = it.Path;
				System.Threading.Tasks.Task.Run(delegate
				{
					UiDo(delegate
					{
						AddFileToLibrary(donePath);
						AutoGroupDownload(donePath, it.Src);
						if (currentFilter == "dl")
						{
							ApplyFilter();
						}
						UpdateStats();
					});
				});
				string text = it.Name;
				UiDo(delegate
				{
					lblHint.Text = Loc.T("已下载：") + text;
				});
			}
			catch (Exception ex)
			{
				if (it.Cancel)
				{
					it.Status = "canceled";
					DlDrop(it);
					return;
				}
				it.Status = "error";
				it.Err = ex.Message;
				MpvLog("dl fail: " + ex.Message);
				string text2 = ex.Message;
				UiDo(delegate
				{
					lblHint.Text = Loc.T("下载失败：") + text2;
				});
			}
		}

		private void DlRunDirect(DlItem it)
		{
			System.Net.ServicePointManager.SecurityProtocol |= (System.Net.SecurityProtocolType)3072 | (System.Net.SecurityProtocolType)12288;
			int num = 0;
			while (true)
			{
				if (it.Cancel)
				{
					return;
				}
				if (it.Pause)
				{
					it.Status = "paused";
					System.Threading.Thread.Sleep(150);
					continue;
				}
				it.Status = "downloading";
				long num2 = it.Done;
				System.Net.HttpWebRequest httpWebRequest = (System.Net.HttpWebRequest)System.Net.WebRequest.Create(it.Url);
				httpWebRequest.UserAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/120.0.0.0 Safari/537.36";
				httpWebRequest.Timeout = 30000;
				httpWebRequest.ReadWriteTimeout = 60000;
				httpWebRequest.AllowAutoRedirect = true;
				if (num2 > 0L)
				{
					httpWebRequest.AddRange(num2);
				}
				if (!string.IsNullOrEmpty(it.Referer))
				{
					try
					{
						httpWebRequest.Referer = it.Referer;
					}
					catch
					{
					}
				}
				bool flag = false;
				long num3 = it.Done;
				using (System.Net.HttpWebResponse httpWebResponse = (System.Net.HttpWebResponse)httpWebRequest.GetResponse())
				{
					long contentLength = httpWebResponse.ContentLength;
					bool flag2 = (httpWebResponse.StatusCode == System.Net.HttpStatusCode.PartialContent);
					if (contentLength > 0L)
					{
						it.Total = (flag2 ? (num2 + contentLength) : contentLength);
					}
					FileMode fileMode = ((num2 > 0L && flag2) ? FileMode.Append : FileMode.Create);
					if (fileMode == FileMode.Create)
					{
						it.Done = 0L;
					}
					using (Stream responseStream = httpWebResponse.GetResponseStream())
					{
						using (FileStream fileStream = new FileStream(it.Path, fileMode, FileAccess.Write, FileShare.Read))
						{
							byte[] array = new byte[262144];
							int num4;
							while ((num4 = responseStream.Read(array, 0, array.Length)) > 0)
							{
								fileStream.Write(array, 0, num4);
								it.Done += (long)num4;
								if (it.Cancel || it.Pause)
								{
									flag = true;
									break;
								}
							}
						}
					}
				}
				if (it.Cancel)
				{
					return;
				}
				if (it.Total > 0L && it.Done >= it.Total)
				{
					return;
				}
				if (it.Total <= 0L && !flag)
				{
					return;
				}
				if (flag)
				{
					continue;
				}
				if (it.Done > num3)
				{
					num = 0;
				}
				else
				{
					num++;
					if (num >= 3)
					{
						throw new Exception(Loc.T("连接反复中断，已停止"));
					}
					System.Threading.Thread.Sleep(800);
				}
			}
		}

		private void DlRunAria(DlItem it)
	{
		string ariaExe = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "_engine", "aria2c.exe");
		if (!File.Exists(ariaExe))
		{
			ariaExe = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "aria2c.exe");
		}
		if (!File.Exists(ariaExe))
		{
			DlRunDirect(it);
			return;
		}
		string dir = Path.GetDirectoryName(it.Path);
		string file = Path.GetFileName(it.Path);
		System.Text.RegularExpressions.Regex rg = new System.Text.RegularExpressions.Regex("SIZE:(\\S+)/(\\S+)\\((\\d+)%\\)");
		int tries = 0;
		while (true)
		{
			if (it.Cancel)
			{
				return;
			}
			if (it.Pause)
			{
				it.Status = "paused";
				System.Threading.Thread.Sleep(250);
				continue;
			}
			it.Status = "downloading";
			string args = "--no-conf --enable-color=false --summary-interval=1 --console-log-level=notice"
				+ " --file-allocation=none -c --allow-overwrite=true --auto-file-renaming=false"
				+ " --max-tries=3 --retry-wait=1 -x16 -s16 -j16 -k1M --check-certificate=false"
				+ " --user-agent=\"Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/120.0.0.0 Safari/537.36\""
				+ " --referer=\"https://www.douyin.com/\""
				+ " --dir=\"" + dir + "\" --out=\"" + file + "\" \"" + it.Url + "\"";
			System.Diagnostics.Process proc = new System.Diagnostics.Process();
			proc.StartInfo.FileName = ariaExe;
			proc.StartInfo.Arguments = args;
			proc.StartInfo.UseShellExecute = false;
			proc.StartInfo.CreateNoWindow = true;
			proc.StartInfo.RedirectStandardOutput = true;
			proc.StartInfo.RedirectStandardError = true;
			proc.StartInfo.StandardOutputEncoding = System.Text.Encoding.UTF8;
			try
			{
				proc.Start();
			}
			catch (Exception ex)
			{
				MpvLog("aria start fail: " + ex.Message);
				DlRunDirect(it);
				return;
			}
			it.Pid = proc.Id;
			string line;
			while (true)
			{
				try
				{
					line = proc.StandardOutput.ReadLine();
				}
				catch
				{
					line = null;
				}
				if (line == null)
				{
					break;
				}
				if (it.Cancel || it.Pause)
				{
					try
					{
						proc.Kill();
					}
					catch
					{
					}
					break;
				}
				System.Text.RegularExpressions.Match mm2 = rg.Match(line);
				if (mm2.Success)
				{
					long tt = DlParseSize(mm2.Groups[2].Value);
					long dd = DlParseSize(mm2.Groups[1].Value);
					if (tt > 0L)
					{
						it.Total = tt;
					}
					if (dd > 0L)
					{
						it.Done = dd;
					}
				}
			}
			try
			{
				proc.WaitForExit(5000);
			}
			catch
			{
			}
			if (it.Cancel)
			{
				return;
			}
			if (it.Pause)
			{
				continue;
			}
			if (File.Exists(it.Path))
			{
				long len = 0L;
				try
				{
					len = new FileInfo(it.Path).Length;
				}
				catch
				{
				}
				if (len > 0L)
				{
					it.Done = len;
					if (it.Total <= 0L || len >= it.Total)
					{
						it.Total = len;
						it.Pct = 100.0;
						return;
					}
				}
			}
			tries++;
			if (tries >= 3)
			{
				throw new Exception(Loc.T("aria2 下载未完成，可能是链接已过期，重新点一次下载"));
			}
			System.Threading.Thread.Sleep(1200);
		}
	}

	private void DlRunHls(DlItem it)
		{
			string text = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "_engine", "yt-dlp.exe");
			if (!File.Exists(text))
			{
				text = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "yt-dlp.exe");
			}
			if (!File.Exists(text))
			{
				throw new Exception(Loc.T("找不到 yt-dlp.exe"));
			}
			string directory = Path.GetDirectoryName(it.Path);
			string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(it.Path);
			string text2 = "--ffmpeg-location \"" + Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "_engine") + "\" --no-playlist --no-part --newline --no-check-certificate --retries 10 --fragment-retries 10 --no-warnings --merge-output-format mp4 -o \"" + Path.Combine(directory, fileNameWithoutExtension + ".%(ext)s") + "\"";
			text2 = text2 + " -N 16";
			string ariaExe = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "_engine", "aria2c.exe");
			if (!File.Exists(ariaExe))
			{
				ariaExe = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "aria2c.exe");
			}
			if (File.Exists(ariaExe))
			{
				text2 = text2 + " --downloader \"http:aria2c:" + ariaExe + "\" --downloader-args \"aria2c:-x8 -s8 -j16 -k1M --file-allocation=none --console-log-level=warn --allow-overwrite=true --auto-file-renaming=false --max-tries=3\"";
			}
			if (!string.IsNullOrEmpty(it.Referer))
			{
if (!string.IsNullOrEmpty(it.Fmt))
{
	text2 = text2 + " -f \"" + it.Fmt + "\"";
}
if (!string.IsNullOrEmpty(it.CookieFile))
{
	text2 = text2 + " --cookies \"" + it.CookieFile + "\"";
}
				text2 = text2 + " --referer \"" + it.Referer + "\"";
			}
			text2 = text2 + " \"" + it.Url + "\"";
			ProcessStartInfo processStartInfo = new ProcessStartInfo(text, text2);
			processStartInfo.UseShellExecute = false;
			processStartInfo.CreateNoWindow = true;
			processStartInfo.RedirectStandardOutput = true;
			processStartInfo.RedirectStandardError = true;
			System.Text.StringBuilder sbErr = new System.Text.StringBuilder();
			using (Process process = Process.Start(processStartInfo))
			{
				it.Pid = process.Id;
				process.OutputDataReceived += delegate(object s1, System.Diagnostics.DataReceivedEventArgs e1)
				{
					if (e1.Data != null)
					{
						DlParsePct(it, e1.Data);
					}
				};
				process.ErrorDataReceived += delegate(object s2, System.Diagnostics.DataReceivedEventArgs e2)
				{
					if (e2.Data != null)
					{
						sbErr.AppendLine(e2.Data);
						DlParsePct(it, e2.Data);
					}
				};
				process.BeginOutputReadLine();
				process.BeginErrorReadLine();
				bool flag = false;
				bool flag2 = false;
				while (!process.HasExited)
				{
					if (it.Cancel)
					{
						try
						{
							process.Kill();
						}
						catch
						{
						}
						flag2 = true;
						break;
					}
					if (it.Pause != flag)
					{
						flag = it.Pause;
						try
						{
							if (flag)
							{
								Native.NtSuspendProcess(process.Handle);
								it.Status = "paused";
							}
							else
							{
								Native.NtResumeProcess(process.Handle);
								it.Status = "downloading";
							}
						}
						catch
						{
						}
					}
					System.Threading.Thread.Sleep(120);
				}
				if (flag2)
				{
					throw new Exception(Loc.T("已取消"));
				}
				process.WaitForExit();
				process.WaitForExit();
				if (process.ExitCode != 0)
				{
					string text3 = sbErr.ToString().Replace("\r", "").Trim();
					string[] array = text3.Split(new char[]
					{
						'\n'
					});
					string text4 = "";
					foreach (string text6 in array)
					{
						if (text6.Trim().Length == 0)
						{
							continue;
						}
						text4 = text6.Trim();
						if (text6.IndexOf("ERROR", StringComparison.OrdinalIgnoreCase) >= 0)
						{
							break;
						}
					}
					MpvLog("ytdlp err dump: " + ((text3.Length > 900) ? text3.Substring(text3.Length - 900) : text3));
					throw new Exception((text4.Length > 140) ? text4.Substring(0, 140) : text4);
				}
			}
			if (!File.Exists(it.Path))
			{
				string[] files = Directory.GetFiles(directory, fileNameWithoutExtension + ".*");
				if (files.Length == 0)
				{
					throw new Exception(Loc.T("yt-dlp 没有产出文件"));
				}
				Array.Sort(files);
				string text7 = files[files.Length - 1];
				if (!string.Equals(text7, it.Path, StringComparison.OrdinalIgnoreCase))
				{
					File.Copy(text7, it.Path, true);
					try
					{
						File.Delete(text7);
					}
					catch
					{
					}
				}
			}
			it.Pct = 100.0;
			TryDelCookie(it.CookieFile);
		}

		private static void KillYtdlpAll()
		{
			try
			{
				ProcessStartInfo psi = new ProcessStartInfo("taskkill.exe", "/F /T /IM yt-dlp.exe");
				psi.UseShellExecute = false;
				psi.CreateNoWindow = true;
				Process tk = Process.Start(psi);
				if (tk != null)
				{
					tk.WaitForExit(4000);
				}
				MpvLog("ytdlp killed (all)");
			}
			catch (Exception ex)
			{
				MpvLog("ytdlp kill err: " + ex.Message);
			}
		}

		private static void TryDelCookie(string f)
		{
			try
			{
				if (!string.IsNullOrEmpty(f) && File.Exists(f))
				{
					File.Delete(f);
				}
			}
			catch
			{
			}
		}

		private static void DlParsePct(DlItem it, string line)
		{
			string text = line.Trim();
			if (text.IndexOf("[download]", StringComparison.Ordinal) != 0)
			{
				return;
			}
			int num = text.IndexOf('%');
			if (num > 0)
			{
				int num2 = num;
				while (num2 > 0 && ((text[num2 - 1] >= '0' && text[num2 - 1] <= '9') || text[num2 - 1] == '.'))
				{
					num2--;
				}
				double num3 = 0.0;
				if (double.TryParse(text.Substring(num2, num - num2), NumberStyles.Float, CultureInfo.InvariantCulture, out num3))
				{
					it.Pct = num3;
				}
			}
			int pOf = text.IndexOf(" of ", StringComparison.Ordinal);
			if (pOf > 0)
			{
				string rest = text.Substring(pOf + 4).TrimStart();
				int sp = rest.IndexOf(' ');
				if (sp > 0)
				{
					rest = rest.Substring(0, sp);
				}
				long total = DlParseSize(rest);
				if (total > 0L)
				{
					it.Total = total;
				}
			}
			int pAt = text.IndexOf(" at ", StringComparison.Ordinal);
			if (pAt > 0)
			{
				string rest2 = text.Substring(pAt + 4).TrimStart();
				int sp2 = rest2.IndexOf(' ');
				if (sp2 > 0)
				{
					rest2 = rest2.Substring(0, sp2);
				}
				long spd = DlParseSize(rest2);
				if (spd > 0L)
				{
					it.Speed = (double)spd;
				}
			}
			int pEta = text.LastIndexOf("ETA ", StringComparison.Ordinal);
			if (pEta > 0)
			{
				string eta = text.Substring(pEta + 4).Trim();
				int sp3 = eta.IndexOf(' ');
				if (sp3 > 0)
				{
					eta = eta.Substring(0, sp3);
				}
				it.Eta = eta;
			}
			if (it.Total > 0L)
			{
				it.Done = (long)((double)it.Total * it.Pct / 100.0);
			}
		}

		private static string FmtEta(double sec)
		{
			if (sec <= 0.0 || sec > 864000.0)
			{
				return "";
			}
			long num = (long)Math.Round(sec);
			if (num < 60L)
			{
				return num + " 秒";
			}
			long num2 = num / 60L;
			long num3 = num % 60L;
			if (num2 < 60L)
			{
				return num2 + " 分 " + num3.ToString("00") + " 秒";
			}
			return (num2 / 60L) + " 时 " + (num2 % 60L) + " 分";
		}

		private static long DlParseSize(string s)
		{
			if (string.IsNullOrEmpty(s))
			{
				return 0L;
			}
			string text = s.Trim();
			if (text.EndsWith("/s", StringComparison.OrdinalIgnoreCase))
			{
				text = text.Substring(0, text.Length - 2).Trim();
			}
			double mul = 1.0;
			string num = text;
			if (text.EndsWith("TiB", StringComparison.OrdinalIgnoreCase))
			{
				mul = 1099511627776.0;
				num = text.Substring(0, text.Length - 3);
			}
			else if (text.EndsWith("GiB", StringComparison.OrdinalIgnoreCase))
			{
				mul = 1073741824.0;
				num = text.Substring(0, text.Length - 3);
			}
			else if (text.EndsWith("MiB", StringComparison.OrdinalIgnoreCase))
			{
				mul = 1048576.0;
				num = text.Substring(0, text.Length - 3);
			}
			else if (text.EndsWith("KiB", StringComparison.OrdinalIgnoreCase))
			{
				mul = 1024.0;
				num = text.Substring(0, text.Length - 3);
			}
			else if (text.EndsWith("TB", StringComparison.OrdinalIgnoreCase))
			{
				mul = 1000000000000.0;
				num = text.Substring(0, text.Length - 2);
			}
			else if (text.EndsWith("GB", StringComparison.OrdinalIgnoreCase))
			{
				mul = 1000000000.0;
				num = text.Substring(0, text.Length - 2);
			}
			else if (text.EndsWith("MB", StringComparison.OrdinalIgnoreCase))
			{
				mul = 1000000.0;
				num = text.Substring(0, text.Length - 2);
			}
			else if (text.EndsWith("KB", StringComparison.OrdinalIgnoreCase))
			{
				mul = 1000.0;
				num = text.Substring(0, text.Length - 2);
			}
			else if (text.EndsWith("B", StringComparison.OrdinalIgnoreCase))
			{
				num = text.Substring(0, text.Length - 1);
			}
			double val = 0.0;
			if (double.TryParse(num, NumberStyles.Float, CultureInfo.InvariantCulture, out val))
			{
				return (long)(val * mul);
			}
			return 0L;
		}

		private void DlDrop(DlItem it)
		{
			try
			{
				if (File.Exists(it.Path))
				{
					File.Delete(it.Path);
				}
			}
			catch
			{
			}
			try
			{
				string dir = Path.GetDirectoryName(it.Path);
				string stem = Path.GetFileNameWithoutExtension(it.Path);
				foreach (string f in Directory.GetFiles(dir, stem + ".*"))
				{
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
		}

		private void DlReset(DlItem it)
		{
			DlDrop(it);
			it.Done = 0L;
			it.LastDone = 0L;
			it.Total = 0L;
			it.Pct = 0.0;
			it.Speed = 0.0;
			it.Err = "";
			it.Cancel = false;
			it.Pause = false;
			it.Status = "downloading";
			DlItem item = it;
			System.Threading.Tasks.Task.Run(delegate
			{
				DlRun(item);
			});
		}


		private void DlTouch()
		{
			if (dlTimer != null)
			{
				return;
			}
			dlTimer = new System.Windows.Threading.DispatcherTimer();
			dlTimer.Interval = TimeSpan.FromMilliseconds(600.0);
			dlTimer.Tick += delegate
			{
				DlTick();
			};
			dlTimer.Start();
		}

		private void DlTick()
		{
			int num = 0;
			double num2 = 0.0;
			lock (dlLock)
			{
				foreach (DlItem dlItem in dlItems)
				{
					long num3 = dlItem.Done - dlItem.LastDone;
					dlItem.LastDone = dlItem.Done;
					if (!dlItem.Hls)
					{
						dlItem.Speed = ((dlItem.Status == "downloading") ? ((double)num3 / 0.6) : 0.0);
					}
					else if (dlItem.Status != "downloading")
					{
						dlItem.Speed = 0.0;
					}
					if (dlItem.Status == "downloading" && dlItem.Total > dlItem.Done && dlItem.Speed > 1024.0)
					{
						dlItem.Eta = FmtEta((double)(dlItem.Total - dlItem.Done) / dlItem.Speed);
					}
					else if (dlItem.Status == "downloading")
					{
						dlItem.Eta = "";
					}
					if (!dlItem.Hls)
					{
						if (dlItem.Total > 0L)
						{
							dlItem.Pct = (double)dlItem.Done * 100.0 / (double)dlItem.Total;
						}
						else if (dlItem.Status == "done")
						{
							dlItem.Pct = 100.0;
						}
					}
					if (dlItem.Status == "done" && dlItem.Total <= 0L && dlItem.Done <= 0L)
					{
						try
						{
							dlItem.Total = new FileInfo(dlItem.Path).Length;
							dlItem.Done = dlItem.Total;
						}
						catch
						{
						}
					}
					if (dlItem.Status == "downloading")
					{
						num++;
						num2 += dlItem.Speed;
					}
				}
			}
			if (btnDl != null)
			{
				btnDl.Content = ((num > 0) ? ("⤓ " + num) : "⤓");
			}
			int doneCount = 0;
			lock (dlLock)
			{
				foreach (DlItem dlItem4 in dlItems)
				{
					if (dlItem4.Status == "done")
					{
						doneCount++;
					}
				}
			}
			if (webShowing && webView != null && webView.CoreWebView2 != null)
			{
				try
				{
					webView.CoreWebView2.ExecuteScriptAsync("window.__vlDlSync&&window.__vlDlSync(" + DlStateJson() + ")");
					if (doneCount != dlDoneSeen)
					{
						dlDoneSeen = doneCount;
						webView.CoreWebView2.ExecuteScriptAsync("window.__vlDlFiles&&window.__vlDlFiles(" + DlFilesJson() + ");");
					}
				}
				catch
				{
				}
			}
		}

		private string DlStateJson()
		{
			System.Text.StringBuilder stringBuilder = new System.Text.StringBuilder();
			stringBuilder.Append("{\"dir\":").Append(JsString(DlDir())).Append(",\"items\":[");
			bool flag = true;
			int num = 0;
			double num2 = 0.0;
			lock (dlLock)
			{
				foreach (DlItem dlItem in dlItems)
				{
					if (!flag)
					{
						stringBuilder.Append(",");
					}
					flag = false;
					if (dlItem.Status == "downloading")
					{
						num++;
						num2 += dlItem.Speed;
					}
					stringBuilder.Append("{\"id\":").Append(JsString(dlItem.Id));
					stringBuilder.Append(",\"name\":").Append(JsString(dlItem.Name));
					stringBuilder.Append(",\"st\":").Append(JsString(dlItem.Status));
					stringBuilder.Append(",\"done\":").Append(dlItem.Done.ToString(System.Globalization.CultureInfo.InvariantCulture));
					stringBuilder.Append(",\"total\":").Append(dlItem.Total.ToString(System.Globalization.CultureInfo.InvariantCulture));
					stringBuilder.Append(",\"pct\":").Append(Math.Round(dlItem.Pct, 1).ToString(System.Globalization.CultureInfo.InvariantCulture));
					stringBuilder.Append(",\"spd\":").Append(((long)dlItem.Speed).ToString(System.Globalization.CultureInfo.InvariantCulture));
					stringBuilder.Append(",\"hls\":").Append(dlItem.Hls ? "1" : "0");
					stringBuilder.Append(",\"eta\":").Append(JsString(dlItem.Eta));
					stringBuilder.Append(",\"err\":").Append(JsString(dlItem.Err));
					stringBuilder.Append("}");
				}
			}
			stringBuilder.Append("],\"act\":").Append(num.ToString(System.Globalization.CultureInfo.InvariantCulture));
			stringBuilder.Append(",\"sum\":").Append(((long)num2).ToString(System.Globalization.CultureInfo.InvariantCulture));
			stringBuilder.Append("}");
			return stringBuilder.ToString();
		}

		private string DlFilesJson()
		{
			System.Text.StringBuilder sb = new System.Text.StringBuilder();
			sb.Append("[");
			bool first = true;
			try
			{
				string dir = DlDir();
				if (Directory.Exists(dir))
				{
					List<string> exts = new List<string> { ".mp4", ".mkv", ".webm", ".flv", ".mov", ".m4a", ".mp3", ".aac", ".avi", ".wmv", ".mpg", ".mpeg" };
					List<FileInfo> list = new List<FileInfo>();
					foreach (string f in Directory.GetFiles(dir))
					{
						string low = Path.GetFileName(f).ToLowerInvariant();
						if (low.StartsWith(".") || low.EndsWith(".part") || low.EndsWith(".temp") || low.EndsWith(".tmp") || low.EndsWith(".ytdl"))
						{
							continue;
						}
						if (!exts.Contains(Path.GetExtension(f).ToLowerInvariant()))
						{
							continue;
						}
						try
						{
							list.Add(new FileInfo(f));
						}
						catch
						{
						}
					}
					list.Sort(delegate(FileInfo a, FileInfo b)
					{
						return b.LastWriteTime.CompareTo(a.LastWriteTime);
					});
					foreach (FileInfo fi in list)
					{
						if (!first)
						{
							sb.Append(",");
						}
						first = false;
						sb.Append("{\"n\":").Append(JsString(fi.Name));
						sb.Append(",\"p\":").Append(JsString(fi.FullName));
						sb.Append(",\"sz\":").Append(fi.Length.ToString(System.Globalization.CultureInfo.InvariantCulture));
						sb.Append(",\"t\":").Append(JsString(fi.LastWriteTime.ToString("MM-dd HH:mm")));
						sb.Append("}");
					}
				}
			}
			catch (Exception ex)
			{
				MpvLog("dl files err: " + ex.Message);
			}
			sb.Append("]");
			return sb.ToString();
		}


		private void ShowDlOverlay()
		{
			try
			{
				if (webView == null || webView.CoreWebView2 == null)
				{
					return;
				}
				webView.CoreWebView2.ExecuteScriptAsync("window.__vlDlSync&&window.__vlDlSync(" + DlStateJson() + ");window.__vlDlFiles&&window.__vlDlFiles(" + DlFilesJson() + ");");
				webView.CoreWebView2.ExecuteScriptAsync("window.__vlShowDl&&window.__vlShowDl(" + JsString(Loc.ApplyHtml(DlHtml)) + ");");
			}
			catch (Exception ex)
			{
				MpvLog("dl overlay err: " + ex.Message);
			}
		}

		private void HideDlOverlay()
		{
			try
			{
				if (webView != null && webView.CoreWebView2 != null)
				{
					webView.CoreWebView2.ExecuteScriptAsync("window.__vlHideDl&&window.__vlHideDl();");
				}
			}
			catch
			{
			}
		}

		private void DlCmd(string cmd)
		{
			try
			{
				MpvLog("dl cmd: " + cmd);
				int num = cmd.IndexOf('|');
				string text = ((num > 0) ? cmd.Substring(0, num) : cmd);
				string text2 = ((num > 0) ? cmd.Substring(num + 1) : "");
				if (text == "close")
				{
					HideDlOverlay();
					return;
				}
				if (text == "folder")
				{
					Directory.CreateDirectory(DlDir());
					Process.Start("explorer.exe", DlDir());
					return;
				}
				if (text == "pauseall")
				{
					bool flag = false;
					lock (dlLock)
					{
						foreach (DlItem dlItem in dlItems)
						{
							if (dlItem.Status == "downloading")
							{
								flag = true;
								break;
							}
						}
						foreach (DlItem dlItem2 in dlItems)
						{
							if (dlItem2.Status == "downloading" || dlItem2.Status == "paused")
							{
								dlItem2.Pause = flag;
							}
						}
					}
					return;
				}
				if (text == "files")
				{
					if (webView != null && webView.CoreWebView2 != null)
					{
						webView.CoreWebView2.ExecuteScriptAsync("window.__vlDlFiles&&window.__vlDlFiles(" + DlFilesJson() + ");");
					}
					return;
				}
				if (text == "delfile")
				{
					string delPath = Uri.UnescapeDataString(text2);
					try
					{
						if (File.Exists(delPath))
						{
							Microsoft.VisualBasic.FileIO.FileSystem.DeleteFile(delPath, Microsoft.VisualBasic.FileIO.UIOption.OnlyErrorDialogs, Microsoft.VisualBasic.FileIO.RecycleOption.SendToRecycleBin);
						}
					}
					catch
					{
					}
					if (webView != null && webView.CoreWebView2 != null)
					{
						webView.CoreWebView2.ExecuteScriptAsync("window.__vlDlFiles&&window.__vlDlFiles(" + DlFilesJson() + ");");
					}
					MpvLog("dl file deleted: " + delPath);
					return;
				}
				if (text == "openfile" || text == "reveal")
				{
					string filePath = Uri.UnescapeDataString(text2);
					if (File.Exists(filePath))
					{
						if (text == "reveal")
						{
							Process.Start("explorer.exe", "/select,\"" + filePath + "\"");
						}
						else
						{
							PlayFile(filePath, false);
						}
					}
					return;
				}

				DlItem dlItem3 = null;
				lock (dlLock)
				{
					foreach (DlItem dlItem4 in dlItems)
					{
						if (dlItem4.Id == text2)
						{
							dlItem3 = dlItem4;
							break;
						}
					}
				}
				if (dlItem3 == null)
				{
					return;
				}
				if (text == "pause")
				{
					dlItem3.Pause = true;
					dlItem3.Status = "paused";
				}
				else if (text == "resume")
				{
					dlItem3.Pause = false;
					dlItem3.Status = "downloading";
				}
				else if (text == "cancel")
				{
					dlItem3.Cancel = true;
					dlItem3.Pause = false;
					dlItem3.Status = "canceled";
					KillYtdlpAll();
				}
				else if (text == "retry")
				{
					if (dlItem3.Status == "error" || dlItem3.Status == "canceled")
					{
						DlReset(dlItem3);
					}
				}
				else if (text == "start")
				{
					if (dlItem3.Status == "queued" || dlItem3.Status == "canceled" || dlItem3.Status == "error")
					{
						DlReset(dlItem3);
					}
				}
				else if (text == "remove")
				{
					bool keep = (dlItem3.Status == "done");
					dlItem3.Cancel = true;
					dlItem3.Pause = false;
					dlItem3.Status = "removed";
					MpvLog("remove kill pid=" + dlItem3.Pid);
					KillYtdlpAll();
					lock (dlLock)
					{
						dlItems.Remove(dlItem3);
					}
					if (!keep)
					{
						DlItem rm = dlItem3;
						System.Threading.Tasks.Task.Run(delegate
						{
							try
							{
								System.Threading.Thread.Sleep(1800);
								DlDrop(rm);
								TryDelCookie(rm.CookieFile);
							}
							catch
							{
							}
						});
					}
					MpvLog("dl removed: " + dlItem3.Name);
				}
				else if (text == "open")
				{
					if (File.Exists(dlItem3.Path))
					{
						pvFromDl = true;
						try
						{
							PlayFile(dlItem3.Path, false);
						}
						finally
						{
							pvFromDl = false;
						}
					}
				}
			}
			catch (Exception ex)
			{
				MpvLog("dl cmd err: " + ex.Message);
			}
		}

	private void ShowHistOverlay(bool bookmarks)
	{
		try
		{
			if (webView == null || webView.CoreWebView2 == null)
			{
				return;
			}
			string text = Loc.ApplyHtml(HistHtml.Replace("__DATA_H__", HistArray(false)).Replace("__DATA_B__", HistArray(true))
				.Replace("__MODE__", (bookmarks ? "b" : "h")));
			webView.CoreWebView2.ExecuteScriptAsync("window.__vlShowHist(" + JsString(text) + ");");
		}
		catch (Exception ex)
		{
			MpvLog("hist overlay err: " + ex.Message);
		}
	}

	private void GoAddress()
	{
		try
		{
			if (webView == null || webView.CoreWebView2 == null)
			{
				return;
			}
			string text = (txtUrl == null ? "" : txtUrl.Text.Trim());
			if (text.Length == 0)
			{
				return;
			}
			if (!text.Contains("://"))
			{
				text = "https://" + text;
			}
			webView.CoreWebView2.Navigate(text);
		}
		catch (Exception ex)
		{
			MpvLog("go addr err: " + ex.Message);
		}
	}

		private async void OpenWebPage(string which)
	{
		webShowing = true;
		ApplyLocalZone();
		if (lblStats != null)
		{
			lblStats.Text = Loc.T("网页模式    ·    历史 🕘 / 收藏 ☆ 在地址栏右边    ·    抓到的视频列在右下角，点一下交给内置播放器");
		}
		if (webHost == null)
		{
			return;
		}
		webHost.Visibility = Visibility.Visible;
		if (gridHost != null)
		{
			gridHost.Visibility = Visibility.Collapsed;
		}
		if (iconHost != null)
		{
			iconHost.Visibility = Visibility.Collapsed;
		}
		if (previewHost != null)
		{
			previewHost.Visibility = Visibility.Collapsed;
		}
		try
		{
			StopMpv();
		}
		catch
		{
		}
		webWhich = which;
		ApplyDetailZoneExtras();
		webTitle.Text = ((which == "dy") ? Loc.T("抖音") : (which == "gen" ? Loc.T("浏览器") : Loc.T("哔哩哔哩")));
		if (urlBar != null) urlBar.Visibility = (((which == "gen") || (which == "bili")) ? Visibility.Visible : Visibility.Collapsed);
		if (tabStrip != null) tabStrip.Visibility = ((which == "gen") ? Visibility.Visible : Visibility.Collapsed);
		if (rowTabStrip != null) rowTabStrip.Height = new GridLength((which == "gen") ? 32.0 : 0.0);
		if (txtUrl != null && ((which == "gen") || (which == "bili")) && string.IsNullOrEmpty(txtUrl.Text)) txtUrl.Text = ((which == "bili") ? "https://www.bilibili.com/" : (string.IsNullOrEmpty(webHomeUrl) ? "" : webHomeUrl));
		webState.Text = Loc.T("正在启动内核…");
		if (!EnsureWvLoader())
		{
			webState.Text = Loc.T("缺少 WebView2 运行组件");
			return;
		}
		try
		{
			if (which == "gen")
			{
				if (genTabs.Count == 0)
				{
					string startUrl = (string.IsNullOrEmpty(txtUrl == null ? "" : txtUrl.Text)) ? webHomeUrl : txtUrl.Text;
					await AddGenTabAsync(startUrl, true);
					return;
				}
				ActivateGenTab((genActive != null) ? genActive : genTabs[0]);
				return;
			}
			Microsoft.Web.WebView2.Wpf.WebView2 view;
			if (zoneViews.TryGetValue(which, out view) && view != null)
			{
				ActivateView(view);
				return;
			}
			view = await BuildViewAsync();
			zoneViews[which] = view;
			ActivateView(view);
			view.CoreWebView2.Navigate((which == "dy") ? "https://www.douyin.com/" : "https://www.bilibili.com/");
		}
		catch (Exception ex)
		{
			webState.Text = (ex.Message.IndexOf("WebView2", StringComparison.OrdinalIgnoreCase) >= 0 || ex.Message.IndexOf("runtime", StringComparison.OrdinalIgnoreCase) >= 0) ? Loc.T("网页区需要 WebView2 运行库（装一下 Microsoft Edge WebView2 Runtime）") : (Loc.T("内核启动失败：") + ex.Message);
			MpvLog("webview fail: " + ex.Message);
		}
	}

	private const string MediaPauseScript = "(function(){try{var m=document.querySelectorAll('video,audio');for(var i=0;i<m.length;i++){var e=m[i];if(!e.paused){try{e.dataset.xyResume='1';}catch(x){}try{e.pause();}catch(x){}}}}catch(e){}})();";

	private const string MediaResumeScript = "(function(){try{var m=document.querySelectorAll('video,audio');for(var i=0;i<m.length;i++){var e=m[i];try{if(e.dataset&&e.dataset.xyResume){e.dataset.xyResume='';e.play();}}catch(x){}}}catch(e){}})();";

	private void PauseView(Microsoft.Web.WebView2.Wpf.WebView2 v)
	{
		try
		{
			if (v != null && v.CoreWebView2 != null)
			{
				v.CoreWebView2.ExecuteScriptAsync(MediaPauseScript);
				MpvLog("media pause");
			}
		}
		catch
		{
		}
	}

	private void ResumeView(Microsoft.Web.WebView2.Wpf.WebView2 v)
	{
		try
		{
			if (v != null && v.CoreWebView2 != null)
			{
				v.CoreWebView2.ExecuteScriptAsync(MediaResumeScript);
				MpvLog("media resume");
			}
		}
		catch
		{
		}
	}

	private void PauseAllViews()
	{
		try
		{
			if (webViewSlot == null)
			{
				return;
			}
			foreach (object obj in webViewSlot.Children)
			{
				Microsoft.Web.WebView2.Wpf.WebView2 wv = obj as Microsoft.Web.WebView2.Wpf.WebView2;
				if (wv != null)
				{
					PauseView(wv);
				}
			}
		}
		catch
		{
		}
	}

	private void ActivateView(Microsoft.Web.WebView2.Wpf.WebView2 v)
	{
		webView = v;
		if (webViewSlot == null)
		{
			return;
		}
		foreach (object obj in webViewSlot.Children)
		{
			UIElement uIElement = obj as UIElement;
			if (uIElement != null)
			{
				bool isOn = (uIElement == v);
				uIElement.Visibility = (isOn ? Visibility.Visible : Visibility.Collapsed);
				Microsoft.Web.WebView2.Wpf.WebView2 wv = uIElement as Microsoft.Web.WebView2.Wpf.WebView2;
				if (wv != null)
				{
					if (isOn)
					{
						ResumeView(wv);
					}
					else
					{
						PauseView(wv);
					}
				}
			}
		}
		if (v != null)
		{
			v.Visibility = Visibility.Visible;
		}
	}

	private async System.Threading.Tasks.Task<Microsoft.Web.WebView2.Wpf.WebView2> BuildViewAsync()
	{
		string dir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "webdata");
		if (!Directory.Exists(dir))
		{
			Directory.CreateDirectory(dir);
		}
		if (webEnv == null)
		{
			string extraArgs = Environment.GetEnvironmentVariable("WEBVIEW2_ADDITIONAL_BROWSER_ARGUMENTS");
			string browserArgs = "--autoplay-policy=no-user-gesture-required --disable-features=PreloadMediaEngagementData,MediaEngagementBypassAutoplayPolicies";
			if (!string.IsNullOrEmpty(extraArgs))
			{
				browserArgs = browserArgs + " " + extraArgs;
			}
			Microsoft.Web.WebView2.Core.CoreWebView2EnvironmentOptions envOpts = new Microsoft.Web.WebView2.Core.CoreWebView2EnvironmentOptions(browserArgs);
			webEnv = await Microsoft.Web.WebView2.Core.CoreWebView2Environment.CreateAsync(null, dir, envOpts);
			MpvLog("webview args: " + browserArgs);
		}
		Microsoft.Web.WebView2.Wpf.WebView2 v = new Microsoft.Web.WebView2.Wpf.WebView2();
		v.HorizontalAlignment = System.Windows.HorizontalAlignment.Stretch;
		v.VerticalAlignment = System.Windows.VerticalAlignment.Stretch;
		v.Visibility = Visibility.Collapsed;
		webViewSlot.Children.Add(v);
		await v.EnsureCoreWebView2Async(webEnv);
		try
		{
			HomePage.Ensure();
			v.CoreWebView2.SetVirtualHostNameToFolderMapping(HomePage.Host, HomePage.Dir(), Microsoft.Web.WebView2.Core.CoreWebView2HostResourceAccessKind.Allow);
			// webHomeUrl 为空 = 用本地影匣主页（调用处自行兜底）
		}
		catch (Exception exh)
		{
			MpvLog("home map err: " + exh.Message);
		}
		v.CoreWebView2.Settings.IsStatusBarEnabled = false;
		v.CoreWebView2.Settings.AreDefaultContextMenusEnabled = true;
		v.CoreWebView2.Settings.IsPasswordAutosaveEnabled = true;
		v.CoreWebView2.ContainsFullScreenElementChanged += delegate
		{
			try
			{
				if (v.CoreWebView2.ContainsFullScreenElement)
				{
					EnterWindowFull();
				}
				else
				{
					ExitWindowFull();
				}
			}
			catch (Exception ex)
			{
				MpvLog("web full err: " + ex.Message);
			}
		};
		try
		{
			v.CoreWebView2.AddWebResourceRequestedFilter("*", Microsoft.Web.WebView2.Core.CoreWebView2WebResourceContext.All);
			v.CoreWebView2.WebResourceRequested += delegate(object s3, Microsoft.Web.WebView2.Core.CoreWebView2WebResourceRequestedEventArgs e3)
			{
				try
				{
					string u = e3.Request.Uri.ToLowerInvariant();
					if (u.Contains("cm.bilibili.com") || u.Contains("ad.bilibili") || u.Contains("doubleclick") || u.Contains("googleads") || u.Contains("/adserver/") || u.Contains("ad.xiaoshuo") || u.Contains("gorgon.bilibili") || (u.Contains("/ad/") && u.Contains("hdslb.com")))
					{
						e3.Response = webEnv.CreateWebResourceResponse(null, 204, "No Content", "");
					}
				}
				catch
				{
				}
			};
			await v.CoreWebView2.AddScriptToExecuteOnDocumentCreatedAsync(AdBlockScript);
			await v.CoreWebView2.AddScriptToExecuteOnDocumentCreatedAsync(PlayerBridgeScript);
			await v.CoreWebView2.AddScriptToExecuteOnDocumentCreatedAsync(GrabScript);
			await v.CoreWebView2.AddScriptToExecuteOnDocumentCreatedAsync(HistScript);
			await v.CoreWebView2.AddScriptToExecuteOnDocumentCreatedAsync(Loc.ApplyHtml(DlScript));
				if (string.Equals(webWhich, "gen", StringComparison.OrdinalIgnoreCase))
				{
					await v.CoreWebView2.AddScriptToExecuteOnDocumentCreatedAsync(NewTabScript);
				}
			v.CoreWebView2.WebMessageReceived += delegate(object s5, Microsoft.Web.WebView2.Core.CoreWebView2WebMessageReceivedEventArgs e5)
			{
				try
				{
					string m = e5.TryGetWebMessageAsString();
					if (string.IsNullOrEmpty(m))
					{
						return;
					}
					if (m.StartsWith("nav|", StringComparison.Ordinal))
					{
						string navUrl = m.Substring(4).Trim();
						if (navUrl.Length > 0 && v.CoreWebView2 != null)
						{
							v.CoreWebView2.Navigate(navUrl);
						}
						return;
					}
					if (m.StartsWith("newtab|", StringComparison.Ordinal))
					{
						string nt = m.Substring(7).Trim();
						if (nt.Length > 0)
						{
							if (string.Equals(webWhich, "gen", StringComparison.OrdinalIgnoreCase))
							{
								MpvLog("open in new tab: " + nt);
								AddGenTab(nt);
							}
							else
							{
								MpvLog("newtab ignored (zone=" + webWhich + "): " + nt);
								if (v.CoreWebView2 != null)
								{
									v.CoreWebView2.Navigate(nt);
								}
							}
						}
						return;
					}
					if (m.StartsWith("dl|", StringComparison.Ordinal))
					{
						StartDownload(m.Substring(3).Trim());
						return;
					}
					if (m.StartsWith("vldye|", StringComparison.Ordinal))
					{
						string rest0 = m.Substring(6);
						int sp0 = rest0.IndexOf('|');
						string got = (sp0 > 0) ? rest0.Substring(0, sp0) : rest0;
						string watching = (sp0 > 0) ? rest0.Substring(sp0 + 1) : "";
						lblHint.Text = Loc.T("没敢下：识别到的是「") + got + Loc.T("」，你在看的是「") + watching + Loc.T("」。往下滑一条再点");
						MpvLog("dy mismatch: got=" + got + " watch=" + watching);
						return;
					}
					if (m.StartsWith("vldy2|", StringComparison.Ordinal))
					{
						string rest = m.Substring(6);
						int sp = rest.IndexOf('|');
						string dyT = (sp > 0) ? rest.Substring(0, sp) : Loc.T("抖音视频");
						string dyU = (sp > 0) ? rest.Substring(sp + 1) : "";
						if (dyU.Length > 10 && dyU.StartsWith("http", StringComparison.OrdinalIgnoreCase))
						{
							SaveDouyinDirect(dyT, dyU);
						}
						else
						{
							lblHint.Text = Loc.T("没拿到抖音直链，稍等两秒再点一次");
						}
						return;
					}
					if (m.StartsWith("vldy|", StringComparison.Ordinal))
					{
						lblHint.Text = Loc.T("没认出当前视频：抖音播放器还没加载出来，等画面出现再点一次");
						return;
					}
					if (m.StartsWith("vldl|", StringComparison.Ordinal))
					{
						DlCmd(m.Substring(5).Trim());
						return;
					}
					if (!m.StartsWith("play|", StringComparison.Ordinal))
					{
						return;
					}
					string link = m.Substring(5).Trim();
					if (!IsLink(link))
					{
						return;
					}
					MpvLog("web -> player: " + link);
					if (webHost != null)
					{
						webHost.Visibility = Visibility.Collapsed;
					}
					returnToWeb = true;
					PlayUrl(link);
					lblHint.Text = Loc.T("已交给内置播放器（网页留在后台）");
				}
				catch (Exception ex3)
				{
					MpvLog("web msg err: " + ex3.Message);
				}
			};
			MpvLog("adblock injected");
		}
		catch (Exception ex2)
		{
			MpvLog("adblock err: " + ex2.Message);
		}
		v.CoreWebView2.NewWindowRequested += delegate(object s2, Microsoft.Web.WebView2.Core.CoreWebView2NewWindowRequestedEventArgs e2)
		{
			e2.Handled = true;
			try
			{
				if (webWhich == "gen")
				{
					AddGenTab(e2.Uri);
				}
				else
				{
					v.CoreWebView2.Navigate(e2.Uri);
				}
			}
			catch
			{
			}
		};
		v.NavigationCompleted += delegate
		{
			try
			{
				if (v.CoreWebView2 == null)
				{
					return;
				}
				GenTab tab = FindGenTab(v);
				if (tab != null)
				{
					tab.url = v.CoreWebView2.Source;
					if (tab.label != null && !string.IsNullOrEmpty(v.CoreWebView2.DocumentTitle))
					{
						tab.label.Text = v.CoreWebView2.DocumentTitle;
						System.Windows.Automation.AutomationProperties.SetName(tab.chip, v.CoreWebView2.DocumentTitle);
					}
				}
				bool active = (v.Visibility == Visibility.Visible);
				if (active)
				{
					if (webState != null)
					{
						webState.Text = Loc.T("已就绪");
					}
					if (txtUrl != null && webWhich == "gen")
					{
						txtUrl.Text = v.CoreWebView2.Source;
					}
				}
				if (active && webWhich == "gen")
				{
					AddHistory(v.CoreWebView2.DocumentTitle, v.CoreWebView2.Source);
					RefreshBmkStar();
				}
			}
			catch
			{
			}
		};
		MpvLog("webview2 ready");
		return v;
	}

	private GenTab FindGenTab(Microsoft.Web.WebView2.Wpf.WebView2 v)
	{
		foreach (GenTab t in genTabs)
		{
			if (t.view == v)
			{
				return t;
			}
		}
		return null;
	}

	private void AddGenTab(string url)
	{
		AddGenTabAsync(url, true);
	}

	private async System.Threading.Tasks.Task AddGenTabAsync(string url, bool activate)
	{
		Microsoft.Web.WebView2.Wpf.WebView2 v = await BuildViewAsync();
		GenTab t = new GenTab();
		t.view = v;
		t.url = url;
		System.Windows.Controls.Border chip = new System.Windows.Controls.Border();
		chip.CornerRadius = new CornerRadius(7.0);
		chip.Padding = new Thickness(11.0, 0.0, 11.0, 0.0);
		chip.Height = 24.0;
		chip.Margin = new Thickness(0.0, 0.0, 6.0, 0.0);
		chip.Cursor = System.Windows.Input.Cursors.Hand;
		chip.Background = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromArgb(20, 0, 0, 0));
		chip.ToolTip = Loc.T("双击关闭这个标签，右键设为主页");
		{
			System.Windows.Controls.ContextMenu cm = new System.Windows.Controls.ContextMenu();
			cm.Padding = new Thickness(0.0, 4.0, 0.0, 4.0);
			string live = "";
			cm.Opened += delegate
			{
				try
				{
					live = (t.view.CoreWebView2 != null) ? t.view.CoreWebView2.Source : t.url;
				}
				catch
				{
					live = t.url;
				}
			};
			cm.Items.Add(MakeMenuItem(Loc.T("把这一页设为主页"), delegate
			{
				if (!string.IsNullOrEmpty(live))
				{
					SetHome(live);
				}
			}));
			cm.Items.Add(new Separator());
			cm.Items.Add(MakeMenuItem(Loc.T("设为主页：影匣本地主页"), delegate { SetHome(""); }));
			cm.Items.Add(MakeMenuItem(Loc.T("设为主页：WeTab 在线"), delegate { SetHome("https://web.wetab.link/"); }));
			cm.Items.Add(new Separator());
			cm.Items.Add(MakeMenuItem(Loc.T("复制这个地址"), delegate
			{
				try { System.Windows.Clipboard.SetText(live); } catch { }
			}));
			cm.Items.Add(MakeMenuItem(Loc.T("关闭这个标签"), delegate { CloseGenTab(t); }));
			chip.ContextMenu = cm;
		}
		System.Windows.Controls.TextBlock lbl = new System.Windows.Controls.TextBlock();
		lbl.FontSize = 12.5;
		lbl.MaxWidth = 150.0;
		lbl.TextTrimming = TextTrimming.CharacterEllipsis;
		lbl.VerticalAlignment = VerticalAlignment.Center;
		lbl.Foreground = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(122, 131, 148));
		lbl.Text = Loc.T("新标签");
		chip.Child = lbl;
		t.chip = chip;
		t.label = lbl;
		chip.MouseLeftButtonDown += delegate(object s, System.Windows.Input.MouseButtonEventArgs e)
		{
			if (e.ClickCount == 2)
			{
				CloseGenTab(t);
			}
			else
			{
				ActivateGenTab(t);
			}
		};
		genTabs.Add(t);
		if (tabStack != null)
		{
			tabStack.Children.Add(chip);
		}
		if (activate)
		{
			ActivateGenTab(t);
		}
		try
		{
			v.CoreWebView2.Navigate(url);
		}
		catch
		{
		}
	}

	private void ActivateGenTab(GenTab t)
	{
		if (t == null)
		{
			return;
		}
		genActive = t;
		ActivateView(t.view);
		foreach (GenTab g in genTabs)
		{
			if (g.chip == null)
			{
				continue;
			}
			bool on = (g == t);
			g.chip.Background = new System.Windows.Media.SolidColorBrush(on ? System.Windows.Media.Color.FromArgb(38, 91, 124, 250) : System.Windows.Media.Color.FromArgb(18, 0, 0, 0));
			if (g.label != null)
			{
				g.label.Foreground = new System.Windows.Media.SolidColorBrush(on ? System.Windows.Media.Color.FromRgb(40, 80, 220) : System.Windows.Media.Color.FromRgb(122, 131, 148));
				g.label.FontWeight = (on ? FontWeights.Medium : FontWeights.Normal);
			}
		}
		try
		{
			if (txtUrl != null && t.view.CoreWebView2 != null)
			{
				txtUrl.Text = t.view.CoreWebView2.Source;
			}
		}
		catch
		{
		}
	}

	private void CloseGenTab(GenTab t)
	{
		if (t == null || !genTabs.Contains(t))
		{
			return;
		}
		genTabs.Remove(t);
		if (tabStack != null && t.chip != null)
		{
			tabStack.Children.Remove(t.chip);
		}
		try
		{
			webViewSlot.Children.Remove(t.view);
			t.view.Dispose();
		}
		catch
		{
		}
		if (genActive == t)
		{
			genActive = null;
			webView = null;
			if (genTabs.Count > 0)
			{
				ActivateGenTab(genTabs[genTabs.Count - 1]);
			}
			else
			{
				AddGenTab(string.IsNullOrEmpty(webHomeUrl) ? HomePage.UrlPath() : webHomeUrl);
			}
		}
	}

	private void PlayUrl(string raw)
	{
		string text = ((raw == null) ? "" : raw.Trim());
		if (text.Length == 0)
		{
			return;
		}
		if (!IsLink(text))
		{
			lblHint.Text = Loc.T("这不是链接");
			return;
		}
		if (!playAsMedia && !IsMediaLink(text))
		{
			ResolveWebLink(text);
			return;
		}
		playAsMedia = false;
		bool forceHls = text.ToLowerInvariant().Contains(".m3u8");
		previewRow = null;
		pvTitle.Text = ((webLabel != null) ? webLabel : (Loc.T("网络流 · ") + ShortUrl(text)));
		pvTime.Text = "00:00 / --:--";
		pvSeek.Value = 0.0;
		pvSeek.Maximum = 1.0;
		previewHost.Visibility = Visibility.Visible;
		ShowPvBars();
		StopMpv();
		try
		{
			pvPlayer.Stop();
			pvPlayer.Close();
			pvPlayer.Source = null;
		}
		catch
		{
		}
		if (!File.Exists(MpvEngineFile))
		{
			lblHint.Text = Loc.T("首次使用内嵌引擎，正在准备解码器…");
			string captured = text;
			bool capturedHls = forceHls;
			ThreadPool.QueueUserWorkItem(delegate
			{
				bool flag = EnsureMpvEngine();
				Window.Dispatcher.BeginInvoke(new Action(delegate
				{
					if (flag)
					{
						PlayUrl(captured);
					}
					else
					{
						lblHint.Text = Loc.T("内嵌引擎不可用，播不了网络流");
					}
				}));
			});
			return;
		}
		try
		{
			EnsureMpvSurface();
		}
		catch (Exception ex)
		{
			MpvLog("surface create failed: " + ex.Message);
			lblHint.Text = Loc.T("画面容器创建失败");
			return;
		}
		DispatcherTimer dispatcherTimer = new DispatcherTimer();
		dispatcherTimer.Interval = TimeSpan.FromMilliseconds(80.0);
		int tries = 0;
		EventHandler handler = null;
		handler = delegate
		{
			tries++;
			if (mpvSurface == null || mpvSurface.Child == IntPtr.Zero)
			{
				if (tries < 50)
				{
					return;
				}
				dispatcherTimer.Stop();
				dispatcherTimer.Tick -= handler;
				lblHint.Text = Loc.T("画面容器超时");
				return;
			}
			dispatcherTimer.Stop();
			dispatcherTimer.Tick -= handler;
			if (!StartMpv(text, 0.0, forceHls))
			{
				lblHint.Text = Loc.T("网络流启动失败（地址失效或需要鉴权）");
				pvTitle.Text = Loc.T("打不开 · ") + ShortUrl(text);
				return;
			}
			lblHint.Text = Loc.T("网络流播放中");
			if (pvTimer == null)
			{
				pvTimer = new DispatcherTimer();
				pvTimer.Interval = TimeSpan.FromMilliseconds(500.0);
				pvTimer.Tick += delegate
				{
					TickPreview();
				};
			}
			pvTimer.Start();
			btnPvPlay.Content = "⏸";
		};
		dispatcherTimer.Tick += handler;
		dispatcherTimer.Start();
	}

	private void PreviewRow(DataRowView r)
	{
		if (r == null)
		{
			return;
		}
		if ((string)r["Kind"] == "h")
		{
			PreviewHls(r);
			return;
		}
		string text = (string)r["Path"];
		curPlayFile = text;
		if (!File.Exists(text))
		{
			System.Windows.MessageBox.Show(Loc.T("文件已不在原处：\n") + text, Loc.T("影匣"));
			return;
		}
		previewRow = r;
		pvTitle.Text = (string)r["Name"];
		pvTime.Text = "00:00 / --:--";
		pvSeek.Value = 0.0;
		pvSeek.Maximum = 1.0;
		previewHost.Visibility = Visibility.Visible;
		ShowPvBars();
		StopMpv();
		if (pvMpvBox == null)
		{
			pvMpvBox = (Border)Window.FindName("pvMpvBox");
		}
		if (pvMpvBox != null)
		{
			pvMpvBox.Visibility = Visibility.Collapsed;
		}
		try
		{
			pvPlayer.Stop();
			pvPlayer.Close();
			pvPlayer.Source = new Uri(text);
			pvPlayer.Play();
			btnPvPlay.Content = "⏸";
		}
		catch (Exception ex)
		{
			pvTitle.Text = Loc.T("打不开：") + ex.Message;
			return;
		}
		if (pvTimer == null)
		{
			pvTimer = new DispatcherTimer();
			pvTimer.Interval = TimeSpan.FromMilliseconds(500.0);
			pvTimer.Tick += delegate
			{
				TickPreview();
			};
		}
		pvTimer.Start();
		MarkPlayed(r);
	}

	private void TickPreview()
	{
		try
		{
			if (mpvActive)
			{
				pvSeekInternal = true;
				try
				{
					if (mpvDur > 0.0 && Math.Abs(pvSeek.Maximum - mpvDur) > 1.0)
					{
						pvSeek.Maximum = mpvDur;
					}
					if (!pvDragging && mpvDur > 0.0)
					{
						pvSeek.Value = Math.Min(mpvPos, pvSeek.Maximum);
					}
				}
				finally
				{
					pvSeekInternal = false;
				}
				pvTime.Text = ClockText(mpvPos) + " / " + ((mpvDur > 0.0) ? ClockText(mpvDur) : "--:--");
				btnPvPlay.Content = (mpvPaused ? "▶" : "⏸");
				return;
			}
			if (pvPlayer.Source == null)
			{
				return;
			}
			bool hasTimeSpan = pvPlayer.NaturalDuration.HasTimeSpan;
			double num = hasTimeSpan ? pvPlayer.NaturalDuration.TimeSpan.TotalSeconds : 0.0;
			pvSeekInternal = true;
			try
			{
				if (num > 0.0 && Math.Abs(pvSeek.Maximum - num) > 1.0)
				{
					pvSeek.Maximum = num;
				}
				if (!pvDragging && hasTimeSpan)
				{
					pvSeek.Value = Math.Min(pvPlayer.Position.TotalSeconds, pvSeek.Maximum);
				}
			}
			finally
			{
				pvSeekInternal = false;
			}
			pvTime.Text = ClockText(pvPlayer.Position.TotalSeconds) + " / " + (hasTimeSpan ? ClockText(num) : "--:--");
		}
		catch
		{
		}
	}

	private void PreviewOpened()
	{
		try
		{
			double num = pvPlayer.NaturalDuration.HasTimeSpan ? pvPlayer.NaturalDuration.TimeSpan.TotalSeconds : 0.0;
			if (previewRow != null)
			{
				double num2 = Convert.ToDouble(previewRow["Pos"]);
				if (num2 >= 20.0 && (num <= 0.0 || num2 < num - 15.0))
				{
					pvPlayer.Position = TimeSpan.FromSeconds(num2);
				}
			}
			pvPlayer.Play();
			btnPvPlay.Content = "⏸";
			SyncPvSettings();
		}
		catch
		{
		}
	}

	private void PreviewFailed()
	{
		pvTitle.Text = Loc.T("系统解码器放不了这个格式 —— 点右边「用 PotPlayer 播」");
		btnPvPlay.Content = "▶";
	}

	private void ClosePreview(bool save)
	{
		try
		{
			ExitPvFull();
			StopPvBarWatch();
			ClosePvPops();
			if (popPvOsd != null)
			{
				popPvOsd.IsOpen = false;
			}
			if (pvTimer != null)
			{
				pvTimer.Stop();
			}
			if (save && previewRow != null && mpvActive)
			{
				double mpvSavePos = mpvPos;
				if (mpvSavePos >= 5.0)
				{
					previewRow["Pos"] = ((mpvDur > 0.0 && mpvSavePos > mpvDur - 15.0) ? 0.0 : mpvSavePos);
					table.AcceptChanges();
					SaveLibrary();
				}
			}
			StopMpv();
			if (pvMpvBox != null)
			{
				pvMpvBox.Visibility = Visibility.Collapsed;
			}
			if (save && previewRow != null && pvPlayer.Source != null)
			{
				double totalSeconds = pvPlayer.Position.TotalSeconds;
				double num = pvPlayer.NaturalDuration.HasTimeSpan ? pvPlayer.NaturalDuration.TimeSpan.TotalSeconds : 0.0;
				if (totalSeconds >= 5.0)
				{
					previewRow["Pos"] = ((num > 0.0 && totalSeconds > num - 15.0) ? 0.0 : totalSeconds);
					table.AcceptChanges();
					SaveLibrary();
				}
			}
			pvPlayer.Stop();
			pvPlayer.Close();
			pvPlayer.Source = null;
			DataRowView dataRowView = previewRow;
			if (dataRowView != null && (string)dataRowView["Kind"] == "h")
			{
				try
				{
					string text = ResolveHls((string)dataRowView["Path"]);
					if (text != null)
					{
						DeleteHlsCacheLater(HlsCachePath(text));
					}
				}
				catch
				{
				}
			}
		}
		catch
		{
		}
		previewRow = null;
		previewHost.Visibility = Visibility.Collapsed;
		ShowDetail();
		ApplyNavFilterNow(pvReturnFilter);
	}

	private void SetupWatchers()
	{
		for (int i = 0; i < watchers.Count; i++)
		{
			try
			{
				watchers[i].EnableRaisingEvents = false;
				watchers[i].Dispose();
			}
			catch
			{
			}
		}
		watchers.Clear();
		if (!autoWatch)
		{
			return;
		}
		HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		foreach (DataRow row in table.Rows)
		{
			try
			{
				string text = Path.GetDirectoryName((string)row["Path"]);
				if (!string.IsNullOrEmpty(text) && Directory.Exists(text))
				{
					hashSet.Add(text);
				}
			}
			catch
			{
			}
		}
		int num = 0;
		foreach (string item in hashSet)
		{
			if (num >= 60)
			{
				break;
			}
			try
			{
				FileSystemWatcher fileSystemWatcher = new FileSystemWatcher(item);
				fileSystemWatcher.IncludeSubdirectories = true;
				fileSystemWatcher.InternalBufferSize = 65536;
				fileSystemWatcher.NotifyFilter = NotifyFilters.FileName | NotifyFilters.DirectoryName | NotifyFilters.Size;
				fileSystemWatcher.Created += delegate(object s, FileSystemEventArgs e)
				{
					QueueWatch(e.FullPath);
				};
				fileSystemWatcher.Renamed += delegate(object s, RenamedEventArgs e)
				{
					QueueWatch(e.FullPath);
				};
				fileSystemWatcher.Deleted += delegate(object s, FileSystemEventArgs e)
				{
					QueueWatch(e.FullPath);
				};
				fileSystemWatcher.Error += delegate
				{
				};
				fileSystemWatcher.EnableRaisingEvents = true;
				watchers.Add(fileSystemWatcher);
				num++;
			}
			catch
			{
			}
		}
		lblHint.Text = Loc.T("自动追踪已开启，监控 ") + watchers.Count + " " + Loc.T("个文件夹");
	}

	private void QueueWatch(string path)
	{
		if (!autoWatch)
		{
			return;
		}
		try
		{
			Window.Dispatcher.BeginInvoke(new Action(delegate
			{
				if (!autoWatch || scanning)
				{
					return;
				}
				lock (pendingPaths)
				{
					pendingPaths.Add(path);
				}
				if (watchTimer == null)
				{
					watchTimer = new DispatcherTimer();
					watchTimer.Interval = TimeSpan.FromSeconds(2.0);
					watchTimer.Tick += delegate
					{
						watchTimer.Stop();
						ProcessPending();
					};
				}
				watchTimer.Stop();
				watchTimer.Start();
			}));
		}
		catch
		{
		}
	}

	private void ProcessPending()
	{
		if (scanning)
		{
			return;
		}
		List<string> list;
		lock (pendingPaths)
		{
			list = new List<string>(pendingPaths);
			pendingPaths.Clear();
		}
		if (list.Count == 0)
		{
			return;
		}
		int num = 0;
		int num2 = 0;
		foreach (string item in list)
		{
			try
			{
				DataRow dataRow = FindRowByPath(item);
				if (!File.Exists(item) && !Directory.Exists(item))
				{
					if (dataRow != null)
					{
						dataRow.Delete();
						num2++;
					}
					continue;
				}
				if (Directory.Exists(item))
				{
					continue;
				}
				if (dataRow != null)
				{
					continue;
				}
				string extension = Path.GetExtension(item);
				if (!VideoExts.Contains(extension))
				{
					continue;
				}
				long length = new FileInfo(item).Length;
				double num3 = ShellDuration(Path.GetDirectoryName(item), Path.GetFileName(item));
				bool flag = chkUseMB.IsChecked == true && (double)length >= ParseNum(txtMB.Text, 0.0) * 1024.0 * 1024.0;
				bool flag2 = chkUseDur.IsChecked == true && num3 >= 0.0 && num3 >= ParseNum(txtMin.Text, 0.0) * 60.0;
				if (!flag && !flag2 && !IsInDlDir(item))
				{
					continue;
				}
				if (num3 < 0.0)
				{
					num3 = 0.0;
				}
				DataRow dataRow2 = table.NewRow();
				dataRow2["Fav"] = false;
				dataRow2["Name"] = Path.GetFileName(item);
				dataRow2["Dur"] = FormatDuration(num3);
				dataRow2["Secs"] = num3;
				dataRow2["MB"] = Math.Round((double)length / 1024.0 / 1024.0, 1);
				dataRow2["Bytes"] = length;
				dataRow2["Ticks"] = File.GetLastWriteTime(item).Ticks;
				dataRow2["Modified"] = File.GetLastWriteTime(item);
				dataRow2["Path"] = item;
				dataRow2["Kind"] = "f";
				dataRow2["Open"] = item;
				dataRow2["Pos"] = 0.0;
				dataRow2["Tags"] = "";
				dataRow2["Rating"] = 0;
				dataRow2["Note"] = "";
				dataRow2["Dl"] = IsInDlDir(item);
				table.Rows.Add(dataRow2);
				num++;
			}
			catch
			{
			}
		}
		if (num > 0 || num2 > 0)
		{
			table.AcceptChanges();
			SaveLibrary();
			ApplyFilter();
			lblHint.Text = Loc.T("自动追踪：新增 ") + num + Loc.T(" 条") + ((num2 > 0) ? (Loc.T("，移除 ") + num2 + Loc.T(" 条")) : "");
		}
	}

	private static double ParseNum(string text, double fallback)
	{
		double result;
		if (!double.TryParse((text ?? "").Trim(), NumberStyles.Any, CultureInfo.InvariantCulture, out result))
		{
			return fallback;
		}
		return result;
	}

	private void DeleteCurrent()
	{
		DataRowView dataRowView = CurrentRow();
		if (dataRowView == null)
		{
			return;
		}
		string text = (string)dataRowView["Path"];
		bool flag = (string)dataRowView["Kind"] == "h";
		MessageBoxResult messageBoxResult = System.Windows.MessageBox.Show(flag ? (Loc.T("这是 HLS 分片合集，删除会连同整个文件夹一起移入回收站：\n\n") + text + Loc.T("\n\n回收站里可以还原。")) : (Loc.T("把这条视频移到回收站？\n\n") + text + Loc.T("\n\n回收站里可以还原。")), flag ? Loc.T("删除整部") : Loc.T("移入回收站"), MessageBoxButton.YesNo, MessageBoxImage.Question, MessageBoxResult.No);
		if (messageBoxResult != MessageBoxResult.Yes)
		{
			return;
		}
		try
		{
			if (flag)
			{
				FileSystem.DeleteDirectory(text, UIOption.OnlyErrorDialogs, RecycleOption.SendToRecycleBin);
			}
			else
			{
				FileSystem.DeleteFile(text, UIOption.OnlyErrorDialogs, RecycleOption.SendToRecycleBin);
			}
			dataRowView.Row.Delete();
			table.AcceptChanges();
			SaveLibrary();
			ShowDetail();
			ApplyFilter();
		}
		catch (Exception ex)
		{
			System.Windows.MessageBox.Show(Loc.T("删除失败（可能正被占用）：\n") + ex.Message, Loc.T("影匣"));
		}
	}

private static string HlsCacheDir
	{
		get
		{
			return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "_cache");
		}
	}

	private string HlsCachePath(string playlist)
	{
		using (MD5 md = MD5.Create())
		{
			byte[] bytes = Encoding.UTF8.GetBytes(playlist.ToLowerInvariant());
			byte[] array = md.ComputeHash(bytes);
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < array.Length; i++)
			{
				stringBuilder.Append(array[i].ToString("x2"));
			}
			return Path.Combine(HlsCacheDir, stringBuilder.ToString() + ".ts");
		}
	}

	private void DeleteHlsCacheLater(string cacheFile)
	{
		if (!File.Exists(cacheFile))
		{
			return;
		}
		int attempts = 0;
		DispatcherTimer dispatcherTimer = new DispatcherTimer();
		dispatcherTimer.Interval = TimeSpan.FromMilliseconds(500.0);
		EventHandler handler = null;
		handler = delegate
		{
			attempts++;
			try
			{
				if (!File.Exists(cacheFile))
				{
					dispatcherTimer.Stop();
					dispatcherTimer.Tick -= handler;
					return;
				}
				File.Delete(cacheFile);
				dispatcherTimer.Stop();
				dispatcherTimer.Tick -= handler;
			}
			catch
			{
				if (attempts > 12)
				{
					dispatcherTimer.Stop();
					dispatcherTimer.Tick -= handler;
				}
			}
		};
		dispatcherTimer.Tick += handler;
		dispatcherTimer.Start();
	}

	private void CleanOldHlsCache()
	{
		try
		{
			if (!Directory.Exists(HlsCacheDir))
			{
				return;
			}
			DateTime dateTime = DateTime.Now.AddHours(-2.0);
			string[] files = Directory.GetFiles(HlsCacheDir, "*.ts");
			for (int i = 0; i < files.Length; i++)
			{
				try
				{
					if (File.GetCreationTime(files[i]) < dateTime)
					{
						File.Delete(files[i]);
					}
				}
				catch
				{
				}
			}
		}
		catch
		{
		}
	}

	private string ResolveHls(string path)
	{
		try
		{
			if (Directory.Exists(path))
			{
				string text = Path.Combine(path, "index.m3u8");
				if (File.Exists(text))
				{
					return text;
				}
				string[] files = Directory.GetFiles(path, "*.m3u8", System.IO.SearchOption.AllDirectories);
				if (files.Length > 0)
				{
					return files[0];
				}
				string[] array = Directory.GetFiles(path, "*.m3u", System.IO.SearchOption.AllDirectories);
				if (array.Length > 0)
				{
					return array[0];
				}
				return null;
			}
			if (File.Exists(path) && (path.EndsWith(".m3u8", StringComparison.OrdinalIgnoreCase) || path.EndsWith(".m3u", StringComparison.OrdinalIgnoreCase)))
			{
				return path;
			}
		}
		catch
		{
		}
		return null;
	}

private void PreviewHls(DataRowView r)
	{
		string text = (string)r["Path"];
		string text2 = ResolveHls(text);
		if (text2 == null)
		{
			System.Windows.MessageBox.Show(Loc.T("这个合集里没找到 .m3u8 播放列表：\n") + text + Loc.T("\n\n先用 PotPlayer 播吧。"), Loc.T("影匣"));
			return;
		}
		previewRow = r;
		pvTitle.Text = (string)r["Name"];
		pvTime.Text = "00:00 / --:--";
		pvSeek.Value = 0.0;
		pvSeek.Maximum = 1.0;
		previewHost.Visibility = Visibility.Visible;
		ShowPvBars();
		StopMpv();
		try
		{
			pvPlayer.Stop();
			pvPlayer.Close();
			pvPlayer.Source = null;
		}
		catch
		{
		}
		double num = 0.0;
		try
		{
			num = Convert.ToDouble(r["Pos"]);
		}
		catch
		{
		}
		if (num < 5.0)
		{
			num = 0.0;
		}
		MarkPlayed(r);
		if (!File.Exists(MpvEngineFile))
		{
			lblHint.Text = Loc.T("首次使用内嵌引擎，正在准备解码器（约 120MB，一次就好）…");
			pvTitle.Text = (string)r["Name"] + Loc.T("  ·  准备引擎…");
			DataRowView captured0 = r;
			ThreadPool.QueueUserWorkItem(delegate
			{
				bool flag = EnsureMpvEngine();
				Window.Dispatcher.BeginInvoke(new Action(delegate
				{
					if (previewRow != captured0)
					{
						return;
					}
					if (flag)
					{
						lblHint.Text = Loc.T("内嵌引擎就绪");
						PreviewHls(captured0);
					}
					else
					{
						lblHint.Text = Loc.T("内嵌引擎不可用，改用本地解密播放");
						PreviewHlsByDecrypt(captured0);
					}
				}));
			});
			return;
		}
		try
		{
			EnsureMpvSurface();
		}
		catch (Exception ex)
		{
			MpvLog("surface create failed: " + ex.Message);
			PreviewHlsByDecrypt(r);
			return;
		}
		DataRowView captured = r;
		double startSec = num;
		DispatcherTimer dispatcherTimer = new DispatcherTimer();
		dispatcherTimer.Interval = TimeSpan.FromMilliseconds(80.0);
		int tries = 0;
		EventHandler handler = null;
		handler = delegate
		{
			tries++;
			if (mpvSurface == null || mpvSurface.Child == IntPtr.Zero)
			{
				if (tries < 50)
				{
					return;
				}
				dispatcherTimer.Stop();
				dispatcherTimer.Tick -= handler;
				MpvLog("surface timeout, fallback decrypt");
				PreviewHlsByDecrypt(captured);
				return;
			}
			dispatcherTimer.Stop();
			dispatcherTimer.Tick -= handler;
			if (!StartMpv(text2, startSec))
			{
				MpvLog("start failed, fallback decrypt");
				lblHint.Text = Loc.T("内嵌引擎启动失败，改用本地解密播放");
				PreviewHlsByDecrypt(captured);
				return;
			}
			lblHint.Text = Loc.T("内嵌引擎播放中（mpv 内核）");
			if (pvTimer == null)
			{
				pvTimer = new DispatcherTimer();
				pvTimer.Interval = TimeSpan.FromMilliseconds(500.0);
				pvTimer.Tick += delegate
				{
					TickPreview();
				};
			}
			pvTimer.Start();
			btnPvPlay.Content = "⏸";
		};
		dispatcherTimer.Tick += handler;
		dispatcherTimer.Start();
	}

	private void PreviewHlsByDecrypt(DataRowView r)
	{
		string text = (string)r["Path"];
		string text2 = ResolveHls(text);
		if (text2 == null)
		{
			return;
		}
		previewRow = r;
		pvTitle.Text = (string)r["Name"];
		pvTime.Text = "00:00 / --:--";
		pvSeek.Value = 0.0;
		pvSeek.Maximum = 1.0;
		previewHost.Visibility = Visibility.Visible;
		ShowPvBars();
		try
		{
			pvPlayer.Stop();
			pvPlayer.Close();
			pvPlayer.Source = null;
		}
		catch
		{
		}
		string text3 = HlsCachePath(text2);
		if (File.Exists(text3) && new FileInfo(text3).Length > 1048576L)
		{
			PlayCachedHls(text3, r);
			return;
		}
		lblHint.Text = Loc.T("正在解密合并分片（首次要几秒）…");
		pvTitle.Text = (string)r["Name"] + Loc.T("  ·  准备中…");
		btnPvPlay.Content = "▶";
		DataRowView captured = r;
		ThreadPool.QueueUserWorkItem(delegate
		{
			string error = null;
			try
			{
				DecryptHls(text2, text3);
			}
			catch (Exception ex)
			{
				error = ex.Message;
			}
			Window.Dispatcher.BeginInvoke(new Action(delegate
			{
				if (previewRow != captured)
				{
					return;
				}
				if (error == null)
				{
					lblHint.Text = Loc.T("HLS 合集已解密，可内嵌播放");
					pvTitle.Text = (string)captured["Name"];
					PlayCachedHls(text3, captured);
				}
				else
				{
					lblHint.Text = Loc.T("分片解密失败");
					pvTitle.Text = Loc.T("解密失败：") + error + Loc.T(" —— 点右边用 PotPlayer 播");
				}
			}));
		});
	}

	private void PlayCachedHls(string cacheFile, DataRowView r)
	{
		try
		{
			pvPlayer.Stop();
			pvPlayer.Close();
			pvPlayer.Source = new Uri(cacheFile);
			pvPlayer.Play();
			btnPvPlay.Content = "⏸";
		}
		catch (Exception ex)
		{
			pvTitle.Text = Loc.T("打不开：") + ex.Message;
			return;
		}
		if (pvTimer == null)
		{
			pvTimer = new DispatcherTimer();
			pvTimer.Interval = TimeSpan.FromMilliseconds(500.0);
			pvTimer.Tick += delegate
			{
				TickPreview();
			};
		}
		pvTimer.Start();
	}

	private static byte[] IvFromHex(string hex)
	{
		string text = hex.Trim();
		if (text.StartsWith("0x", StringComparison.OrdinalIgnoreCase) || text.StartsWith("0X", StringComparison.OrdinalIgnoreCase))
		{
			text = text.Substring(2);
		}
		while (text.Length < 32)
		{
			text = "0" + text;
		}
		byte[] array = new byte[16];
		for (int i = 0; i < 16; i++)
		{
			array[i] = Convert.ToByte(text.Substring(i * 2, 2), 16);
		}
		return array;
	}

	private static byte[] IvFromSeq(int seq)
	{
		byte[] array = new byte[16];
		long num = (long)seq;
		for (int i = 15; i >= 8; i--)
		{
			array[i] = (byte)(num & 0xFF);
			num >>= 8;
		}
		return array;
	}

	private static string AttrValue(string line, string name)
	{
		int num = line.IndexOf(name + "=", StringComparison.OrdinalIgnoreCase);
		if (num < 0)
		{
			return null;
		}
		num += name.Length + 1;
		if (num >= line.Length)
		{
			return null;
		}
		if (line[num] == '"')
		{
			int num2 = line.IndexOf('"', num + 1);
			if (num2 < 0)
			{
				return null;
			}
			return line.Substring(num + 1, num2 - num - 1);
		}
		int num3 = line.IndexOf(',', num);
		if (num3 < 0)
		{
			num3 = line.Length;
		}
		return line.Substring(num, num3 - num).Trim();
	}

	private static void DecryptHls(string playlist, string outPath)
	{
		string directoryName = Path.GetDirectoryName(playlist);
		string[] array = File.ReadAllLines(playlist);
		List<string> list = new List<string>();
		List<byte[]> list2 = new List<byte[]>();
		byte[] array2 = null;
		byte[] array3 = null;
		bool flag = false;
		int num = 0;
		string[] array4 = array;
		foreach (string text in array4)
		{
			string text2 = text.Trim();
			if (text2.Length == 0)
			{
				continue;
			}
			if (text2.StartsWith("#EXT-X-MEDIA-SEQUENCE:", StringComparison.OrdinalIgnoreCase))
			{
				int.TryParse(text2.Substring(text2.IndexOf(':') + 1).Trim(), out num);
				continue;
			}
			if (text2.StartsWith("#EXT-X-KEY:", StringComparison.OrdinalIgnoreCase))
			{
				string text3 = AttrValue(text2, "METHOD");
				if (text3 != null && text3.ToUpperInvariant() == "NONE")
				{
					array2 = null;
					array3 = null;
					flag = false;
					continue;
				}
				string text4 = AttrValue(text2, "URI");
				if (text4 == null)
				{
					continue;
				}
				string text5 = AttrValue(text2, "IV");
				string text6 = text4;
				if (text6.StartsWith("http", StringComparison.OrdinalIgnoreCase))
				{
					throw new Exception(Loc.T("密钥在网络上，本地解密不支持"));
				}
				text6 = Uri.UnescapeDataString(text6).Replace('/', '\\');
				if (!Path.IsPathRooted(text6))
				{
					text6 = Path.Combine(directoryName, text6);
				}
				array2 = File.ReadAllBytes(text6);
				array3 = ((text5 != null && text5.Length > 0) ? IvFromHex(text5) : null);
				flag = true;
				continue;
			}
			if (text2.StartsWith("#", StringComparison.Ordinal))
			{
				continue;
			}
			list.Add(text2);
			list2.Add(flag ? (array3 ?? IvFromSeq(num)) : null);
			num++;
		}
		if (list.Count == 0)
		{
			throw new Exception(Loc.T("播放列表里没有分片"));
		}
		Directory.CreateDirectory(Path.GetDirectoryName(outPath));
		string text7 = outPath + ".part";
		using (FileStream fileStream = new FileStream(text7, FileMode.Create, FileAccess.Write, FileShare.None, 1048576))
		{
			for (int j = 0; j < list.Count; j++)
			{
				string text8 = Uri.UnescapeDataString(list[j]).Replace('/', '\\');
				if (!Path.IsPathRooted(text8))
				{
					text8 = Path.Combine(directoryName, text8);
				}
				byte[] array5 = File.ReadAllBytes(text8);
				if (list2[j] != null)
				{
					using (Aes aes = Aes.Create())
					{
						aes.Mode = CipherMode.CBC;
						aes.Padding = PaddingMode.None;
						aes.Key = array2;
						aes.IV = list2[j];
						using (ICryptoTransform cryptoTransform = aes.CreateDecryptor())
						{
							int num2 = array5.Length - array5.Length % 16;
							byte[] array6 = cryptoTransform.TransformFinalBlock(array5, 0, num2);
							fileStream.Write(array6, 0, array6.Length);
							if (num2 < array5.Length)
							{
								fileStream.Write(array5, num2, array5.Length - num2);
							}
						}
					}
				}
				else
				{
					fileStream.Write(array5, 0, array5.Length);
				}
			}
		}
		if (File.Exists(outPath))
		{
			File.Delete(outPath);
		}
		File.Move(text7, outPath);
	}

private Border pvMpvBox;
	private MpvSurface mpvSurface;
	private Process mpvProc;
	private string curPlayFile;
	private NamedPipeClientStream mpvPipe;
	private StreamWriter mpvW;
	private readonly Queue<string> mpvQueue = new Queue<string>();
	private bool mpvActive;
	private double mpvPos;
	private double mpvDur;
	private bool mpvPaused;
	private bool mpvClosing;
	private int mpvGen;
	private bool pvSeekInternal;
	private readonly object mpvWriteLock = new object();
	private static readonly string MpvLogFile = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "mpv.log");

	private static readonly object MpvLogLock = new object();

	internal static void MpvLog(string msg)
	{
		string logLine = DateTime.Now.ToString("HH:mm:ss.fff") + "  " + msg + "\r\n";
		for (int attempt = 0; attempt < 6; attempt++)
		{
			try
			{
				lock (MpvLogLock)
				{
					File.AppendAllText(MpvLogFile, logLine);
				}
				return;
			}
			catch
			{
				Thread.Sleep(10);
			}
		}
	}

	private static string MpvEngineFile
	{
		get
		{
			return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "_engine", "mpv.exe");
		}
	}

	private static bool EnsureMpvEngine()
	{
		string text = MpvEngineFile;
		if (File.Exists(text))
		{
			return true;
		}
		try
		{
			Stream manifestResourceStream = Assembly.GetExecutingAssembly().GetManifestResourceStream("mpv.exe.gz");
			if (manifestResourceStream == null)
			{
				MpvLog("resource missing");
				return false;
			}
			Directory.CreateDirectory(Path.GetDirectoryName(text));
			string text2 = text + ".part";
			using (GZipStream gzipStream = new GZipStream(manifestResourceStream, CompressionMode.Decompress))
			{
				using (FileStream fileStream = new FileStream(text2, FileMode.Create, FileAccess.Write, FileShare.None, 1048576))
				{
					gzipStream.CopyTo(fileStream);
				}
			}
			manifestResourceStream.Dispose();
			if (File.Exists(text))
			{
				File.Delete(text);
			}
			File.Move(text2, text);
			MpvLog("engine extracted ok");
			return true;
		}
		catch (Exception ex)
		{
			MpvLog("engine extract failed: " + ex.Message);
			return false;
		}
	}

	private void EnsureMpvSurface()
	{
		if (pvMpvBox == null)
		{
			pvMpvBox = (Border)Window.FindName("pvMpvBox");
		}
		pvMpvBox.Visibility = Visibility.Visible;
		if (mpvSurface == null)
		{
			mpvSurface = new MpvSurface();
			pvMpvBox.Child = mpvSurface;
		}
	}

	private bool StartMpv(string playlist, double startSec, bool forceHls = true)
	{
		if (!File.Exists(MpvEngineFile))
		{
			return false;
		}
		StopMpv();
		curPlayFile = playlist;
		string text = "videolib_" + Guid.NewGuid().ToString("N").Substring(0, 10);
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("--no-config --no-terminal --really-quiet --osd-level=0 --cache=yes --keep-open=no --hwdec=auto-safe ");
		if (!string.IsNullOrEmpty(extraMpvArgs))
		{
			stringBuilder.Append(extraMpvArgs);
			extraMpvArgs = null;
		}
		if (forceHls)
		{
			stringBuilder.Append("--demuxer=lavf --demuxer-lavf-format=hls --demuxer-lavf-o=allowed_extensions=ALL ");
		}
		if (pvHq)
		{
			stringBuilder.Append("--vo=gpu-next --scale=ewa_lanczossharp --cscale=ewa_lanczossoft --dscale=hermite --correct-downscaling=yes --linear-downscaling=yes --sigmoid-upscaling=yes --deband=yes --sharpen=0.3 ");
		}
		stringBuilder.Append("--volume=" + pvVolume.ToString("0.##", CultureInfo.InvariantCulture) + " --speed=" + pvSpeedVal.ToString("0.##", CultureInfo.InvariantCulture) + " ");
		string text3 = FindSubtitle(playlist);
		if (text3 != null)
		{
			stringBuilder.Append("--sub-file=\"" + text3 + "\" --sub-codepage=auto ");
		}
		stringBuilder.Append("--log-file=\"" + Path.Combine(Path.GetDirectoryName(MpvEngineFile), "mpv_last.log") + "\" ");
		stringBuilder.Append("--wid=" + mpvSurface.Child.ToInt64().ToString(CultureInfo.InvariantCulture) + " ");
		stringBuilder.Append("--input-ipc-server=\\\\.\\pipe\\" + text + " ");
		if (startSec >= 5.0)
		{
			stringBuilder.Append("--start=" + startSec.ToString("0.###", CultureInfo.InvariantCulture) + " ");
		}
		stringBuilder.Append("\"" + playlist + "\"");
		ProcessStartInfo processStartInfo = new ProcessStartInfo(MpvEngineFile, stringBuilder.ToString());
		processStartInfo.UseShellExecute = false;
		processStartInfo.CreateNoWindow = true;
		processStartInfo.WorkingDirectory = Path.GetDirectoryName(MpvEngineFile);
		try
		{
			mpvProc = Process.Start(processStartInfo);
		}
		catch (Exception ex)
		{
			MpvLog("process start failed: " + ex.Message);
			return false;
		}
		if (mpvProc == null)
		{
			return false;
		}
		MpvLog("process started pid=" + mpvProc.Id);
		try
		{
			mpvProc.EnableRaisingEvents = true;
			mpvProc.Exited += delegate
			{
				if (mpvClosing)
				{
					return;
				}
				Window.Dispatcher.BeginInvoke(new Action(delegate
				{
					MpvLog("mpv ended by itself");
					PlayNextAuto();
				}));
			};
		}
		catch
		{
		}
		mpvActive = true;
		mpvPos = 0.0;
		mpvDur = 0.0;
		mpvPaused = false;
		mpvClosing = false;
		mpvGen++;
		int myGen = mpvGen;
		string text2 = text;
		ThreadPool.QueueUserWorkItem(delegate
		{
			MpvIo(text2, myGen);
		});
		return true;
	}

	private void MpvIo(string pipeName, int gen)
	{
		NamedPipeClientStream namedPipeClientStream = null;
		for (int i = 0; i < 120; i++)
		{
			if (mpvClosing || gen != mpvGen)
			{
				return;
			}
			try
			{
				namedPipeClientStream = new NamedPipeClientStream(".", pipeName, PipeDirection.InOut);
				namedPipeClientStream.Connect(100);
				break;
			}
			catch
			{
				if (namedPipeClientStream != null)
				{
					try
					{
						namedPipeClientStream.Dispose();
					}
					catch
					{
					}
					namedPipeClientStream = null;
				}
				if (mpvProc == null || mpvProc.HasExited)
				{
					MpvLog("mpv exited before ipc connect");
					return;
				}
				Thread.Sleep(80);
			}
		}
		if (namedPipeClientStream == null)
		{
			MpvLog("ipc connect timeout");
			return;
		}
		mpvPipe = namedPipeClientStream;
		MpvLog("ipc connected");
		byte[] observeBytes = Encoding.UTF8.GetBytes("{\"command\":[\"observe_property\",1,\"time-pos\"]}\n{\"command\":[\"observe_property\",2,\"duration\"]}\n");
		try
		{
			namedPipeClientStream.Write(observeBytes, 0, observeBytes.Length);
			namedPipeClientStream.Flush();
			MpvLog("observers registered on read pipe");
		}
		catch (Exception exObs)
		{
			MpvLog("observe failed: " + exObs.Message);
		}
		Thread thread = new Thread((ThreadStart)delegate
		{
			while (true)
			{
				string text = null;
				lock (mpvQueue)
				{
					while (mpvQueue.Count == 0)
					{
						if (mpvClosing || gen != mpvGen)
						{
							return;
						}
						Monitor.Wait(mpvQueue, 300);
					}
					text = mpvQueue.Dequeue();
				}
				if (mpvClosing || gen != mpvGen)
				{
					return;
				}
				SendMpvDirect(pipeName, text);
			}
		});
		thread.IsBackground = true;
		thread.Start();
		SyncPvSettings();
		try
		{
			StreamReader streamReader = new StreamReader(namedPipeClientStream, Encoding.UTF8);
			MpvLog("reader start");
			string text2;
			int lineCount = 0;
			while ((text2 = streamReader.ReadLine()) != null)
			{
				lineCount++;
				if (lineCount <= 2 || lineCount % 200 == 0)
				{
					MpvLog("read#" + lineCount + " " + ((text2.Length > 90) ? text2.Substring(0, 90) : text2));
				}
				ParseMpv(text2);
			}
			MpvLog("reader eof");
		}
		catch (Exception ex3)
		{
			MpvLog("reader error: " + ex3.Message);
		}
		MpvLog("ipc reader ended");
	}

	private void SendMpv(string json)
	{
		lock (mpvQueue)
		{
			mpvQueue.Enqueue(json);
			Monitor.Pulse(mpvQueue);
		}
	}

	private void SendMpvDirect(string pipeName, string json)
	{
		string payload = json;
		try
		{
			System.Threading.Tasks.Task<bool> task = System.Threading.Tasks.Task.Factory.StartNew(delegate
			{
				try
				{
					using (NamedPipeClientStream namedPipeClientStream = new NamedPipeClientStream(".", pipeName, PipeDirection.Out))
					{
						namedPipeClientStream.Connect(400);
						byte[] bytes = Encoding.UTF8.GetBytes(payload + "\n");
						namedPipeClientStream.Write(bytes, 0, bytes.Length);
						namedPipeClientStream.Flush();
					}
					return true;
				}
				catch (Exception ex)
				{
					MpvLog("cmd error: " + ex.Message);
					return false;
				}
			});
			if (!task.Wait(1500))
			{
				MpvLog("cmd timeout: " + payload);
				return;
			}
			if (task.Result)
			{
				MpvLog("sent " + payload);
			}
		}
		catch (Exception ex2)
		{
			MpvLog("cmd outer: " + ex2.Message);
		}
	}

	private void ApplyPvVolume()
	{
		if (mpvActive)
		{
			SendMpv("{\"command\":[\"set_property\",\"volume\"," + pvVolume.ToString("0.#", CultureInfo.InvariantCulture) + "]}");
			SendMpv("{\"command\":[\"set_property\",\"mute\"," + (pvMuted ? "true" : "false") + "]}");
			return;
		}
		try
		{
			pvPlayer.Volume = (pvMuted ? 0.0 : pvVolume / 100.0);
		}
		catch
		{
		}
	}

	private void InitPvTimers()
	{
		pvPopTimer = new DispatcherTimer();
		pvPopTimer.Interval = TimeSpan.FromMilliseconds(420.0);
		pvPopTimer.Tick += delegate
		{
			pvPopTimer.Stop();
			if (popPvVol != null)
			{
				popPvVol.IsOpen = false;
			}
			if (popPvSpeed != null)
			{
				popPvSpeed.IsOpen = false;
			}
		};
		pvOsdTimer = new DispatcherTimer();
		pvOsdTimer.Interval = TimeSpan.FromMilliseconds(900.0);
		pvOsdTimer.Tick += delegate
		{
			pvOsdTimer.Stop();
			if (popPvOsd != null)
			{
				popPvOsd.IsOpen = false;
			}
		};
		pvBarTimer = new DispatcherTimer();
		pvBarTimer.Interval = TimeSpan.FromMilliseconds(200.0);
		pvBarTimer.Tick += delegate
		{
			TickPvBars();
		};
	}

	private void SetupPvSpeedPanel()
	{
		if (pvSpeedPanel == null)
		{
			return;
		}
		pvSpeedPanel.Children.Clear();
		double[] speeds = new double[6] { 2.0, 1.5, 1.25, 1.0, 0.75, 0.5 };
		foreach (double spd in speeds)
		{
			double val = spd;
			System.Windows.Controls.Button button = new System.Windows.Controls.Button();
			button.Content = spd.ToString("0.##", CultureInfo.InvariantCulture) + "×";
			button.Tag = spd;
			button.Width = 68.0;
			button.Height = 27.0;
			button.Margin = new Thickness(0.0, 1.0, 0.0, 1.0);
			button.Padding = new Thickness(0.0);
			button.FontSize = 12.5;
			button.BorderThickness = new Thickness(0.0);
			button.Cursor = System.Windows.Input.Cursors.Hand;
			button.Foreground = System.Windows.Media.Brushes.White;
			button.Background = System.Windows.Media.Brushes.Transparent;
			button.Click += delegate
			{
				SetPvSpeed(val);
				if (popPvSpeed != null)
				{
					popPvSpeed.IsOpen = false;
				}
				ShowPvOsd(Loc.T("倍速 ") + val.ToString("0.##", CultureInfo.InvariantCulture) + "×");
			};
			pvSpeedPanel.Children.Add(button);
		}
		RefreshPvSpeedPanel();
	}

	private void RefreshPvSpeedPanel()
	{
		if (pvSpeedPanel == null)
		{
			return;
		}
		foreach (object obj in pvSpeedPanel.Children)
		{
			System.Windows.Controls.Button button = obj as System.Windows.Controls.Button;
			if (button != null && button.Tag is double)
			{
				bool flag = Math.Abs((double)button.Tag - pvSpeedVal) < 0.01;
				button.Background = (flag ? new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromArgb(60, 255, 255, 255)) : System.Windows.Media.Brushes.Transparent);
				button.FontWeight = (flag ? FontWeights.SemiBold : FontWeights.Normal);
			}
		}
	}

	private void RefreshPvVolumeUi()
	{
		string text = ((int)Math.Round(pvMuted ? 0.0 : pvVolume)).ToString() + "%";
		btnPvMute.Content = ((pvMuted || pvVolume <= 0.0) ? "🔇" : "🔊");
		if (pvVolLabel != null)
		{
			pvVolLabel.Text = text;
		}
		if (pvVolText != null)
		{
			pvVolText.Text = text;
		}
	}

	private void OpenPvVolPop()
	{
		if (previewHost.Visibility != Visibility.Visible || popPvVol == null)
		{
			return;
		}
		pvPopTimer.Stop();
		if (popPvSpeed != null)
		{
			popPvSpeed.IsOpen = false;
		}
		popPvVol.PlacementTarget = pvVolLabel;
		popPvVol.Placement = System.Windows.Controls.Primitives.PlacementMode.Top;
		if (!popPvVol.IsOpen)
		{
			popPvVol.IsOpen = true;
		}
	}

	private void OpenPvSpeedPop()
	{
		if (previewHost.Visibility != Visibility.Visible || popPvSpeed == null)
		{
			return;
		}
		pvPopTimer.Stop();
		if (popPvVol != null)
		{
			popPvVol.IsOpen = false;
		}
		RefreshPvSpeedPanel();
		popPvSpeed.PlacementTarget = btnPvSpeed;
		popPvSpeed.Placement = System.Windows.Controls.Primitives.PlacementMode.Top;
		if (!popPvSpeed.IsOpen)
		{
			popPvSpeed.IsOpen = true;
		}
	}

	private void ScheduleClosePvPop()
	{
		if (pvPopTimer != null)
		{
			pvPopTimer.Stop();
			pvPopTimer.Start();
		}
	}

	private void ClosePvPops()
	{
		if (pvPopTimer != null)
		{
			pvPopTimer.Stop();
		}
		if (popPvVol != null)
		{
			popPvVol.IsOpen = false;
		}
		if (popPvSpeed != null)
		{
			popPvSpeed.IsOpen = false;
		}
	}

	private void UpdatePvHqUi()
	{
		if (btnPvHq == null)
		{
			return;
		}
		btnPvHq.Content = (pvHq ? Loc.T("⚡ 高清 开") : Loc.T("高清 关"));
		btnPvHq.Background = (pvHq ? new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromArgb(120, 110, 196, 74)) : new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromArgb(38, 255, 255, 255)));
	}

	private void ShowPvOsd(string text)
	{
		if (pvOsdText == null || popPvOsd == null)
		{
			return;
		}
		pvOsdText.Text = text;
		if (popPvOsd.PlacementTarget == null)
		{
			popPvOsd.PlacementTarget = previewHost;
			popPvOsd.Placement = System.Windows.Controls.Primitives.PlacementMode.Relative;
		}
		double pvOsdH = previewHost.ActualHeight;
		popPvOsd.HorizontalOffset = 26.0;
		popPvOsd.VerticalOffset = Math.Max(80.0, pvOsdH - 112.0);
		popPvOsd.IsOpen = false;
		popPvOsd.IsOpen = true;
		pvOsdTimer.Stop();
		pvOsdTimer.Start();
	}

	private void StartPvBarWatch()
	{
		pvBarIdle = 10;
		Point32 point;
		if (GetCursorPos(out point))
		{
			pvLastCx = point.X;
			pvLastCy = point.Y;
		}
		else
		{
			pvLastCx = -1;
			pvLastCy = -1;
		}
		if (pvBarTimer != null)
		{
			pvBarTimer.Start();
		}
		HidePvBars();
	}

	private void StopPvBarWatch()
	{
		if (pvBarTimer != null)
		{
			pvBarTimer.Stop();
		}
		ShowPvBars();
	}

	private void TickPvBars()
	{
		if (!pvFull)
		{
			pvBarTimer.Stop();
			ShowPvBars();
			return;
		}
		Point32 point;
		if (!GetCursorPos(out point))
		{
			return;
		}
		bool flag = point.X != pvLastCx || point.Y != pvLastCy;
		pvLastCx = point.X;
		pvLastCy = point.Y;
		if (flag)
		{
			pvBarIdle = 0;
			ShowPvBars();
			return;
		}
		pvBarIdle++;
		if (pvBarIdle == 10)
		{
			HidePvBars();
		}
	}

	private void HidePvBars()
	{
		if (!pvFull)
		{
			return;
		}
		if (pvCtrlBar != null && pvCtrlBar.Visibility == Visibility.Visible)
		{
			MpvLog("pv bars hidden");
		}
		ClosePvPops();
		if (pvTopBar != null)
		{
			pvTopBar.Visibility = Visibility.Collapsed;
		}
		if (pvCtrlBar != null)
		{
			pvCtrlBar.Visibility = Visibility.Collapsed;
		}
		if (pvMpvBox == null)
		{
			pvMpvBox = (Border)Window.FindName("pvMpvBox");
		}
		if (pvMpvBox != null)
		{
			pvMpvBox.Margin = new Thickness(0.0);
		}
	}

	private void ShowPvBars()
	{
		if (pvCtrlBar != null && pvCtrlBar.Visibility != Visibility.Visible)
		{
			MpvLog("pv bars shown");
		}
		if (pvTopBar != null)
		{
			pvTopBar.Visibility = Visibility.Visible;
		}
		if (pvCtrlBar != null)
		{
			pvCtrlBar.Visibility = Visibility.Visible;
		}
		if (pvMpvBox == null)
		{
			pvMpvBox = (Border)Window.FindName("pvMpvBox");
		}
		if (pvMpvBox != null)
		{
			pvMpvBox.Margin = new Thickness(0.0, 40.0, 0.0, 58.0);
		}
	}

	private static string PvClock(double sec)
	{
		if (sec < 0.0)
		{
			sec = 0.0;
		}
		int num = (int)Math.Floor(sec);
		if (num >= 3600)
		{
			return string.Format("{0:00}:{1:00}:{2:00}", num / 3600, num % 3600 / 60, num % 60);
		}
		return string.Format("{0:00}:{1:00}", num / 60, num % 60);
	}

	[StructLayout(LayoutKind.Sequential)]
	private struct Point32
	{
		public int X;

		public int Y;
	}

	[DllImport("user32.dll")]
	private static extern bool GetCursorPos(out Point32 point);

	private void SetPvVolume(double value)
	{
		if (value < 0.0)
		{
			value = 0.0;
		}
		if (value > 100.0)
		{
			value = 100.0;
		}
		pvVolume = value;
		if (pvVolume > 0.0)
		{
			pvMuted = false;
		}
		if (Math.Abs(pvVol.Value - value) > 0.01)
		{
			pvVol.Value = value;
		}
		RefreshPvVolumeUi();
		ApplyPvVolume();
	}

	private void StepPvSpeed(int dir)
	{
		double[] speeds = new double[6] { 0.5, 0.75, 1.0, 1.25, 1.5, 2.0 };
		int num = 2;
		for (int i = 0; i < speeds.Length; i++)
		{
			if (Math.Abs(speeds[i] - pvSpeedVal) < 0.01)
			{
				num = i;
				break;
			}
		}
		num += dir;
		if (num < 0)
		{
			num = 0;
		}
		if (num > speeds.Length - 1)
		{
			num = speeds.Length - 1;
		}
		SetPvSpeed(speeds[num]);
	}

	private void SeekPreviewBy(double delta)
	{
		double num;
		double num2;
		if (mpvActive)
		{
			num = mpvPos;
			num2 = mpvDur;
		}
		else
		{
			num = pvPlayer.Position.TotalSeconds;
			num2 = pvPlayer.NaturalDuration.HasTimeSpan ? pvPlayer.NaturalDuration.TimeSpan.TotalSeconds : 0.0;
		}
		double num3 = num + delta;
		if (num3 < 0.0)
		{
			num3 = 0.0;
		}
		if (num2 > 0.0 && num3 > num2 - 0.5)
		{
			num3 = num2 - 0.5;
		}
		string text;
		if (delta < 0.0 && num3 <= 0.01)
		{
			text = Loc.T("⏮ 已到片头");
		}
		else if (delta > 0.0 && num2 > 0.0 && num3 >= num2 - 0.51)
		{
			text = Loc.T("⏭ 已到片尾");
		}
		else
		{
			text = ((delta >= 0.0) ? "⏩ +" : "⏪ -") + ((int)Math.Round(Math.Abs(delta))).ToString() + " 秒";
		}
		ShowPvOsd(text + "   " + PvClock(num3) + " / " + PvClock(num2));
		if (mpvActive)
		{
			mpvPos = num3;
			SendMpv("{\"command\":[\"seek\"," + num3.ToString("0.###", CultureInfo.InvariantCulture) + ",\"absolute\"]}");
		}
		else
		{
			try
			{
				pvPlayer.Position = TimeSpan.FromSeconds(num3);
			}
			catch
			{
			}
		}
	}

	private void SetPvSpeed(double speed)
	{
		pvSpeedVal = speed;
		btnPvSpeed.Content = speed.ToString("0.##", CultureInfo.InvariantCulture) + "×";
		RefreshPvSpeedPanel();
		if (mpvActive)
		{
			SendMpv("{\"command\":[\"set_property\",\"speed\"," + speed.ToString("0.##", CultureInfo.InvariantCulture) + "]}");
			return;
		}
		try
		{
			pvPlayer.SpeedRatio = speed;
		}
		catch
		{
		}
	}

	private void SyncPvSettings()
	{
		if (mpvActive)
		{
			ApplyPvVolume();
			SendMpv("{\"command\":[\"set_property\",\"speed\"," + pvSpeedVal.ToString("0.##", CultureInfo.InvariantCulture) + "]}");
			return;
		}
		try
		{
			pvPlayer.Volume = (pvMuted ? 0.0 : pvVolume / 100.0);
			pvPlayer.SpeedRatio = pvSpeedVal;
		}
		catch
		{
		}
	}

	private void TogglePvFull()
	{
		if (pvFull)
		{
			ExitPvFull();
		}
		else
		{
			EnterPvFull();
		}
	}

	private void EnterPvFull()
	{
		if (previewHost.Visibility != Visibility.Visible || pvFull)
		{
			return;
		}
		pvFull = true;
		try
		{
			savedColLeft = rootGrid.ColumnDefinitions[0].Width;
			savedColRight = rootGrid.ColumnDefinitions[2].Width;
			savedRowTop = centerGrid.RowDefinitions[0].Height;
			savedRowBottom = centerGrid.RowDefinitions[2].Height;
			savedPvMargin = previewHost.Margin;
			if (chromeRoot != null)
			{
				savedTitleRow = chromeRoot.RowDefinitions[0].Height;
				chromeRoot.RowDefinitions[0].Height = new GridLength(0.0);
			}
			if (titleBar != null)
			{
				titleBar.Visibility = Visibility.Collapsed;
			}
			rootGrid.ColumnDefinitions[0].Width = new GridLength(0.0);
			rootGrid.ColumnDefinitions[2].Width = new GridLength(0.0);
			centerGrid.RowDefinitions[0].Height = new GridLength(0.0);
			centerGrid.RowDefinitions[2].Height = new GridLength(0.0);
			if (navPane != null)
			{
				savedNavVis = navPane.Visibility;
				navPane.Visibility = Visibility.Collapsed;
			}
			previewHost.Margin = new Thickness(0.0);
			savedPvBorder = previewHost.BorderThickness;
			previewHost.BorderThickness = new Thickness(0.0);
			previewHost.CornerRadius = new CornerRadius(0.0);
			IntPtr hPv = new System.Windows.Interop.WindowInteropHelper(Window).Handle;
			Native.SavePvRect(hPv);
			pvSavedWinState = Window.WindowState;
			pvSavedLeft = Window.Left;
			pvSavedTop = Window.Top;
			pvSavedWidth = Window.Width;
			pvSavedHeight = Window.Height;
			Window.WindowState = WindowState.Normal;
			Window.WindowStyle = WindowStyle.None;
			Window.ResizeMode = ResizeMode.NoResize;
			System.Windows.Threading.Dispatcher.CurrentDispatcher.BeginInvoke(System.Windows.Threading.DispatcherPriority.Loaded, new Action(delegate
			{
				try
				{
					Window.WindowState = WindowState.Normal;
					IntPtr hwndPv = new System.Windows.Interop.WindowInteropHelper(Window).Handle;
					Native.SetFullScreen(hwndPv, true);
					SyncPvSettings();
				}
				catch
				{
				}
			}));
			btnPvFull.Content = "⤡";
			StartPvBarWatch();
			MpvLog("entered fullscreen");
		}
		catch (Exception ex)
		{
			MpvLog("fullscreen in failed: " + ex.Message);
		}
	}

	private void ExitPvFull()
	{
		if (!pvFull)
		{
			return;
		}
		pvFull = false;
		StopPvBarWatch();
		try
		{
			IntPtr hExit = new System.Windows.Interop.WindowInteropHelper(Window).Handle;
			Native.ClearTopMost(hExit);
			Window.WindowState = WindowState.Normal;
			if (pvSavedWidth > 100.0 && pvSavedHeight > 100.0)
			{
				Window.Left = pvSavedLeft;
				Window.Top = pvSavedTop;
				Window.Width = pvSavedWidth;
				Window.Height = pvSavedHeight;
			}
			Window.WindowStyle = WindowStyle.None;
			Window.ResizeMode = ResizeMode.CanResize;
			if (pvSavedWinState == WindowState.Maximized)
			{
				Window.WindowState = WindowState.Maximized;
			}
			System.Windows.Threading.Dispatcher.CurrentDispatcher.BeginInvoke(System.Windows.Threading.DispatcherPriority.Loaded, new Action(delegate
			{
				try
				{
					if (Window.WindowState == WindowState.Minimized)
					{
						Window.WindowState = WindowState.Normal;
					}
					Window.Show();
					Window.Activate();
					SyncPvSettings();
				}
				catch
				{
				}
			}));
			rootGrid.ColumnDefinitions[0].Width = savedColLeft;
			rootGrid.ColumnDefinitions[2].Width = savedColRight;
			if (chromeRoot != null)
			{
				chromeRoot.RowDefinitions[0].Height = savedTitleRow;
			}
			if (titleBar != null)
			{
				titleBar.Visibility = Visibility.Visible;
			}
			centerGrid.RowDefinitions[0].Height = savedRowTop;
			centerGrid.RowDefinitions[2].Height = savedRowBottom;
			if (navPane != null)
			{
				navPane.Visibility = System.Windows.Visibility.Visible;
			}
			previewHost.Margin = savedPvMargin;
			previewHost.BorderThickness = savedPvBorder;
			previewHost.CornerRadius = new CornerRadius(7.0);
			btnPvFull.Content = "⛶";
			StopPvBarWatch();
			MpvLog("exited fullscreen");
		}
		catch (Exception ex)
		{
			MpvLog("fullscreen out failed: " + ex.Message);
		}
	}

	private void ParseMpv(string line)
	{
		int num = line.IndexOf("property-change", StringComparison.Ordinal);
		if (num < 0)
		{
			return;
		}
		int num2 = line.IndexOf("\"name\":\"", StringComparison.Ordinal);
		if (num2 < 0)
		{
			return;
		}
		num2 += 8;
		int num3 = line.IndexOf('"', num2);
		if (num3 <= num2)
		{
			return;
		}
		string text = line.Substring(num2, num3 - num2);
		int num4 = line.IndexOf("\"data\":", num3, StringComparison.Ordinal);
		if (num4 < 0)
		{
			return;
		}
		num4 += 7;
		int num5 = line.IndexOfAny(new char[] { ',', '}' }, num4);
		if (num5 <= num4)
		{
			return;
		}
		string text2 = line.Substring(num4, num5 - num4).Trim();
		double num6 = 0.0;
		if (!double.TryParse(text2, NumberStyles.Float, CultureInfo.InvariantCulture, out num6))
		{
			return;
		}
		if (text == "time-pos")
		{
			mpvPos = num6;
		}
		else if (text == "duration")
		{
			mpvDur = num6;
			MpvLog("duration=" + text2);
		}
	}

	private void StopMpv()
	{
		if (mpvProc == null && mpvPipe == null && !mpvActive)
		{
			return;
		}
		mpvClosing = true;
		MpvLog("stopmpv called");
		lock (mpvQueue)
		{
			Monitor.PulseAll(mpvQueue);
		}
		try
		{
			if (mpvW != null)
			{
				mpvW.Flush();
			}
		}
		catch
		{
		}
		mpvW = null;
		try
		{
			if (mpvPipe != null)
			{
				mpvPipe.Dispose();
			}
		}
		catch
		{
		}
		mpvPipe = null;
		try
		{
			if (mpvProc != null && !mpvProc.HasExited)
			{
				mpvProc.Kill();
			}
		}
		catch
		{
		}
		try
		{
			if (mpvProc != null)
			{
				mpvProc.Dispose();
			}
		}
		catch
		{
		}
		mpvProc = null;
		lock (mpvQueue)
		{
			mpvQueue.Clear();
		}
		mpvActive = false;
		mpvPaused = false;
		mpvPos = 0.0;
		mpvDur = 0.0;
	}
}

internal class MpvSurface : HwndHost
{
	public IntPtr Child;

	[DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	private static extern IntPtr CreateWindowEx(int exStyle, string className, string windowName, int style, int x, int y, int w, int h, IntPtr parent, IntPtr menu, IntPtr instance, IntPtr param);

	[DllImport("user32.dll")]
	private static extern bool DestroyWindow(IntPtr hwnd);

	protected override HandleRef BuildWindowCore(HandleRef hwndParent)
	{
		Child = CreateWindowEx(0, "static", "", 0x50000000, 0, 0, 100, 100, hwndParent.Handle, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero);
		return new HandleRef(this, Child);
	}

	protected override void DestroyWindowCore(HandleRef hwnd)
	{
		try
		{
			DestroyWindow(hwnd.Handle);
		}
		catch
		{
		}
	}
}

internal static class LanCast
{
	public static int Port { get; private set; }
	public static string LastError { get; private set; }
	private static System.Net.Sockets.TcpListener srv;
	private static Thread worker;
	private static volatile bool running;
	private static readonly List<string> roots = new List<string>();
	private static readonly List<Item> items = new List<Item>();
	private static readonly object gate = new object();

	internal sealed class Item
	{
		public string Name = "";
		public string Url = "";
		public string Meta = "";
		public bool IsHls;
	}

	public static bool IsRunning { get { return running; } }

		public static bool FirstSegExists(string playlistPath, string text)
	{
		try
		{
			string baseDir = Path.GetDirectoryName(playlistPath);
			string[] lines = text.Replace("\r", "").Split('\n');
			foreach (string raw in lines)
			{
				string ln = raw.Trim();
				if (ln.Length == 0 || ln.StartsWith("#"))
				{
					continue;
				}
				string seg = ln;
				int q = seg.IndexOf('?');
				if (q > 0)
				{
					seg = seg.Substring(0, q);
				}
				string full = Path.Combine(baseDir, seg.Replace('/', Path.DirectorySeparatorChar));
				return File.Exists(full);
			}
		}
		catch
		{
		}
		return true;
	}

	public static bool GenericName(string n)
		{
			if (string.IsNullOrEmpty(n))
			{
				return true;
			}
			string t = n.Trim().ToLowerInvariant();
			return t == "index" || t == "playlist" || t == "master" || t == "video" || t == "videos" || t == "hls" || t == "media" || t == "stream" || t == "output" || t == "m3u8";
		}

	public static string LocalIp()
	{
		try
		{
			System.Net.NetworkInformation.NetworkInterface[] all = System.Net.NetworkInformation.NetworkInterface.GetAllNetworkInterfaces();
			string fallback = "";
			foreach (System.Net.NetworkInformation.NetworkInterface ni in all)
			{
				if (ni.OperationalStatus != System.Net.NetworkInformation.OperationalStatus.Up)
				{
					continue;
				}
				if (ni.NetworkInterfaceType == System.Net.NetworkInformation.NetworkInterfaceType.Loopback)
				{
					continue;
				}
				System.Net.NetworkInformation.UnicastIPAddressInformationCollection ua = ni.GetIPProperties().UnicastAddresses;
				foreach (System.Net.NetworkInformation.UnicastIPAddressInformation a in ua)
				{
					if (a.Address.AddressFamily != System.Net.Sockets.AddressFamily.InterNetwork)
					{
						continue;
					}
					string ip = a.Address.ToString();
					if (ip.StartsWith("127.") || ip.StartsWith("169.254."))
					{
						continue;
					}
					bool wifi = ni.NetworkInterfaceType == System.Net.NetworkInformation.NetworkInterfaceType.Wireless80211;
					if (wifi)
					{
						return ip;
					}
					if (fallback.Length == 0)
					{
						fallback = ip;
					}
				}
			}
			return fallback;
		}
		catch
		{
			return "";
		}
	}

	public static string Url()
	{
		string ip = LocalIp();
		if (ip.Length == 0)
		{
			return "";
		}
		return "http://" + ip + ":" + Port.ToString() + "/";
	}

	public static bool Start(IList<string> files, out string err)
	{
		err = "";
		if (running)
		{
			return true;
		}
		items.Clear();
		roots.Clear();
		HashSet<string> seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		foreach (string f in files)
		{
			try
			{
				if (string.IsNullOrEmpty(f) || !File.Exists(f))
				{
					continue;
				}
				string full = Path.GetFullPath(f);
				if (!seen.Add(full))
				{
					continue;
				}
				string dir = Path.GetDirectoryName(full);
				if (string.IsNullOrEmpty(dir))
				{
					continue;
				}
				int idx = -1;
				for (int k = 0; k < roots.Count; k++)
				{
					if (string.Equals(roots[k], dir, StringComparison.OrdinalIgnoreCase))
					{
						idx = k;
						break;
					}
				}
				if (idx < 0)
				{
					roots.Add(dir);
					idx = roots.Count - 1;
				}
				Item it = new Item();
				string stem = Path.GetFileNameWithoutExtension(full);
				string cur = full;
				for (int up = 0; up < 5; up++)
				{
					if (!LanCast.GenericName(stem))
					{
						break;
					}
					string par = Path.GetDirectoryName(cur);
					if (string.IsNullOrEmpty(par))
					{
						break;
					}
					cur = par;
					string pn = Path.GetFileName(cur);
					if (string.IsNullOrEmpty(pn))
					{
						break;
					}
					if (pn.EndsWith(".m3u8", StringComparison.OrdinalIgnoreCase))
					{
						pn = pn.Substring(0, pn.Length - 5);
					}
					stem = pn;
				}
				if (string.IsNullOrEmpty(stem) || LanCast.GenericName(stem))
				{
					stem = Path.GetFileNameWithoutExtension(full);
				}
				it.Name = stem;
				string ext = Path.GetExtension(full).ToLowerInvariant();
				it.IsHls = (ext == ".m3u8" || ext == ".hls");
				it.Url = "/f/" + idx.ToString() + "/" + Uri.EscapeDataString(Path.GetFileName(full));
				long len = 0L;
				try { len = new FileInfo(full).Length; } catch { }
				string size = (len >= 1073741824L) ? (Math.Round((double)len / 1073741824.0, 2).ToString() + " GB")
					: (len >= 1048576L ? (Math.Round((double)len / 1048576.0, 1).ToString() + " MB") : (Math.Round((double)len / 1024.0, 0).ToString() + " KB"));
				string kindTag = it.IsHls ? Loc.T("HLS 切片") : Loc.T("直连播放");
				if (it.IsHls)
				{
					try
					{
						string head8 = "";
						using (StreamReader sr8 = new StreamReader(full, Encoding.UTF8))
						{
							char[] cbuf = new char[8192];
							int rn = sr8.Read(cbuf, 0, cbuf.Length);
							head8 = new string(cbuf, 0, rn);
						}
						if (head8.IndexOf("http", StringComparison.OrdinalIgnoreCase) >= 0)
						{
							kindTag = Loc.T("在线源 · 需联网");
						}
						else if (!LanCast.FirstSegExists(full, head8))
						{
							kindTag = Loc.T("缺分片 · 可能播不了");
						}
					}
					catch
					{
					}
				}
				it.Meta = size + " · " + kindTag;
				items.Add(it);
			}
			catch
			{
			}
		}
		items.Sort(delegate(Item a, Item b) { return string.Compare(a.Name, b.Name, StringComparison.CurrentCulture); });
		if (items.Count == 0)
		{
			err = Loc.T("没找到可播的 m3u8 / mp4。");
			return false;
		}
		int chosen = 0;
		for (int p = 8790; p <= 8799; p++)
		{
			try
			{
				System.Net.Sockets.TcpListener t = new System.Net.Sockets.TcpListener(System.Net.IPAddress.Any, p);
				t.Start();
				srv = t;
				chosen = p;
				break;
			}
			catch
			{
				srv = null;
			}
		}
		if (srv == null)
		{
			err = Loc.T("8790-8799 端口都被占了。");
			return false;
		}
		Port = chosen;
		running = true;
		worker = new Thread(Loop);
		worker.IsBackground = true;
		worker.Name = "lan-cast";
		worker.Start();
		return true;
	}

	public static void Stop()
	{
		running = false;
		try
		{
			if (srv != null)
			{
				srv.Stop();
			}
		}
		catch
		{
		}
		srv = null;
	}

	private static void Loop()
	{
		while (running && srv != null)
		{
			System.Net.Sockets.TcpClient c = null;
			try
			{
				c = srv.AcceptTcpClient();
			}
			catch
			{
				break;
			}
			try
			{
				System.Net.Sockets.TcpClient cc = c;
				ThreadPool.QueueUserWorkItem(delegate(object o) { Handle(cc); });
			}
			catch
			{
				try { c.Close(); } catch { }
			}
		}
	}

	private static void Handle(System.Net.Sockets.TcpClient c)
	{
		System.IO.Stream ns = null;
		try
		{
			c.ReceiveTimeout = 15000;
			c.SendTimeout = 120000;
			ns = c.GetStream();
			byte[] buf = new byte[4096];
			System.IO.MemoryStream ms = new System.IO.MemoryStream();
			while (ms.Length < 32768)
			{
				int n = ns.Read(buf, 0, buf.Length);
				if (n <= 0)
				{
					break;
				}
				ms.Write(buf, 0, n);
				string sofar = Encoding.ASCII.GetString(ms.ToArray());
				if (sofar.IndexOf("\r\n\r\n") >= 0)
				{
					break;
				}
			}
			string head = Encoding.ASCII.GetString(ms.ToArray());
			if (head.Length == 0)
			{
				return;
			}
			string firstLine = head;
			int eol = head.IndexOf("\r\n");
			if (eol > 0)
			{
				firstLine = head.Substring(0, eol);
			}
			string[] parts = firstLine.Split(' ');
			if (parts.Length < 2)
			{
				WriteText(ns, 400, "text/plain; charset=utf-8", "bad request");
				return;
			}
			string method = parts[0];
			string target = parts[1];
			string range = "";
			int hAt = head.IndexOf("\r\nRange:", StringComparison.OrdinalIgnoreCase);
			if (hAt >= 0)
			{
				int end = head.IndexOf("\r\n", hAt + 3);
				range = head.Substring(hAt + 9, (end < 0 ? head.Length : end) - (hAt + 9)).Trim();
			}
			string path = target;
			int q = path.IndexOf('?');
			string query = "";
			if (q >= 0)
			{
				query = path.Substring(q + 1);
				path = path.Substring(0, q);
			}
			path = Uri.UnescapeDataString(path);
			if (path == "/" || path == "/index.html")
			{
				WriteText(ns, 200, "text/html; charset=utf-8", PageList());
				return;
			}
			if (path == "/v" || path == "/play")
			{
				int i = -1;
				string[] kv = query.Split('&');
				foreach (string pair in kv)
				{
					if (pair.StartsWith("i="))
					{
						int.TryParse(pair.Substring(2), out i);
					}
				}
				if (i < 0 || i >= items.Count)
				{
					WriteText(ns, 404, "text/plain; charset=utf-8", "no such item");
					return;
				}
				WriteText(ns, 200, "text/html; charset=utf-8", PagePlay(i));
				return;
			}
			if (path.StartsWith("/f/"))
			{
				ServeFile(ns, path.Substring(3), range, method == "HEAD");
				return;
			}
			WriteText(ns, 404, "text/plain; charset=utf-8", "not found");
		}
		catch
		{
		}
		finally
		{
			try
			{
				if (ns != null)
				{
					ns.Flush();
				}
			}
			catch
			{
			}
			try { c.Close(); } catch { }
		}
	}

	private static void ServeFile(System.IO.Stream ns, string rest, string range, bool headOnly)
	{
		int slash = rest.IndexOf('/');
		int idx;
		if (slash <= 0 || !int.TryParse(rest.Substring(0, slash), out idx) || idx < 0 || idx >= roots.Count)
		{
			WriteText(ns, 404, "text/plain; charset=utf-8", "bad id");
			return;
		}
		string rel = rest.Substring(slash + 1);
		string root = roots[idx];
		string full;
		try
		{
			full = Path.GetFullPath(Path.Combine(root, rel.Replace('/', Path.DirectorySeparatorChar)));
		}
		catch
		{
			WriteText(ns, 400, "text/plain; charset=utf-8", "bad path");
			return;
		}
		string rootFull = Path.GetFullPath(root);
		if (!full.StartsWith(rootFull + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
		{
			WriteText(ns, 403, "text/plain; charset=utf-8", "denied");
			return;
		}
		if (!File.Exists(full))
		{
			WriteText(ns, 404, "text/plain; charset=utf-8", "no file");
			return;
		}
		long total = new FileInfo(full).Length;
		long start = 0L;
		long end = total - 1L;
		bool partial = false;
		if (range.Length > 0 && range.StartsWith("bytes="))
		{
			string spec = range.Substring(6);
			int dash = spec.IndexOf('-');
			if (dash > 0)
			{
				long s0;
				long e0;
				if (long.TryParse(spec.Substring(0, dash), out s0))
				{
					start = s0;
					if (dash < spec.Length - 1 && long.TryParse(spec.Substring(dash + 1), out e0))
					{
						end = e0;
					}
					partial = true;
				}
			}
		}
		if (start < 0L)
		{
			start = 0L;
		}
		if (end > total - 1L)
		{
			end = total - 1L;
		}
		if (start > end)
		{
			WriteText(ns, 416, "text/plain; charset=utf-8", "bad range");
			return;
		}
		long len = end - start + 1L;
		StringBuilder h = new StringBuilder();
		h.Append(partial ? "HTTP/1.1 206 Partial Content\r\n" : "HTTP/1.1 200 OK\r\n");
		h.Append("Content-Type: ").Append(MimeOf(full)).Append("\r\n");
		h.Append("Content-Length: ").Append(len.ToString()).Append("\r\n");
		h.Append("Accept-Ranges: bytes\r\n");
		if (partial)
		{
			h.Append("Content-Range: bytes ").Append(start.ToString()).Append("-").Append(end.ToString()).Append("/").Append(total.ToString()).Append("\r\n");
		}
		h.Append("Cache-Control: max-age=0\r\n");
		h.Append("Connection: close\r\n\r\n");
		byte[] hb = Encoding.ASCII.GetBytes(h.ToString());
		ns.Write(hb, 0, hb.Length);
		if (headOnly)
		{
			return;
		}
		using (FileStream fs = new FileStream(full, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
		{
			fs.Seek(start, SeekOrigin.Begin);
			byte[] buf = new byte[131072];
			long left = len;
			while (left > 0L)
			{
				int want = (int)Math.Min((long)buf.Length, left);
				int r = fs.Read(buf, 0, want);
				if (r <= 0)
				{
					break;
				}
				ns.Write(buf, 0, r);
				left -= (long)r;
			}
		}
	}

	private static string MimeOf(string file)
	{
		string e = Path.GetExtension(file).ToLowerInvariant();
		if (e == ".m3u8" || e == ".hls")
		{
			return "application/vnd.apple.mpegurl";
		}
		if (e == ".ts")
		{
			return "video/mp2t";
		}
		if (e == ".m4s" || e == ".mp4" || e == ".m4v")
		{
			return "video/mp4";
		}
		if (e == ".aac")
		{
			return "audio/aac";
		}
		if (e == ".mp3")
		{
			return "audio/mpeg";
		}
		if (e == ".key")
		{
			return "application/octet-stream";
		}
		if (e == ".vtt")
		{
			return "text/vtt; charset=utf-8";
		}
		if (e == ".jpg" || e == ".jpeg")
		{
			return "image/jpeg";
		}
		if (e == ".png")
		{
			return "image/png";
		}
		return "application/octet-stream";
	}

	private static void WriteText(System.IO.Stream ns, int code, string ctype, string body)
	{
		byte[] b = Encoding.UTF8.GetBytes(body ?? "");
		StringBuilder h = new StringBuilder();
		h.Append("HTTP/1.1 ").Append(code.ToString()).Append(" ").Append(code == 200 ? "OK" : code == 206 ? "Partial Content" : code == 404 ? "Not Found" : code == 403 ? "Forbidden" : "Error").Append("\r\n");
		h.Append("Content-Type: ").Append(ctype).Append("\r\n");
		h.Append("Content-Length: ").Append(b.Length.ToString()).Append("\r\n");
		h.Append("Connection: close\r\n\r\n");
		byte[] hb = Encoding.ASCII.GetBytes(h.ToString());
		ns.Write(hb, 0, hb.Length);
		ns.Write(b, 0, b.Length);
	}

	private static string H(string s)
	{
		if (s == null)
		{
			return "";
		}
		return s.Replace("&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("\"", "&quot;");
	}

	private const string Css = "body{margin:0;background:#0f1219;color:#e9eefb;font:16px/1.55 -apple-system,'PingFang SC','Microsoft YaHei',sans-serif;-webkit-text-size-adjust:100%}"
		+ ".hd{position:sticky;top:0;background:#0f1219ee;backdrop-filter:blur(12px);padding:14px 18px 12px;border-bottom:1px solid #1e2431;display:flex;align-items:baseline;gap:10px}"
		+ ".hd b{font-size:19px;letter-spacing:.5px}.hd span{color:#7f8ca6;font-size:12.5px}"
		+ ".list{padding:10px 12px 40px}"
		+ "a.it{display:block;background:#161c27;border:1px solid #1f2837;border-radius:14px;padding:13px 15px;margin:9px 0;text-decoration:none;color:#e9eefb}"
		+ "a.it:active{background:#1d2532;transform:scale(.99)}"
		+ "a.it b{display:block;font-size:15px;font-weight:600;line-height:1.4;word-break:break-all}"
		+ "a.it small{display:block;color:#7f8ca6;font-size:12px;margin-top:5px}"
		+ ".tag{display:inline-block;font-size:10.5px;padding:1px 6px;border-radius:5px;background:#1f3a5c;color:#8fc2ff;margin-left:6px;vertical-align:2px}"
		+ ".pv{position:fixed;inset:0;background:#000;display:flex;align-items:center;justify-content:center}"
		+ ".pv video{width:100%;max-height:100%;background:#000}"
		+ ".bk{position:fixed;left:14px;top:calc(14px + env(safe-area-inset-top));z-index:9;background:#000a;color:#fff;text-decoration:none;padding:9px 15px;border-radius:20px;font-size:14px;backdrop-filter:blur(8px)}"
		+ ".tt{position:fixed;left:0;right:0;bottom:0;padding:12px 18px calc(12px + env(safe-area-inset-bottom));background:linear-gradient(#0000,#000c);color:#dfe7f5;font-size:13px;pointer-events:none}";

	private static string PageList()
	{
		StringBuilder sb = new StringBuilder();
		sb.Append("<!doctype html><html><head><meta charset=\"utf-8\">");
		sb.Append("<meta name=\"viewport\" content=\"width=device-width,initial-scale=1,viewport-fit=cover\">");
		sb.Append("<meta name=\"apple-mobile-web-app-capable\" content=\"yes\">");
		sb.Append("<meta name=\"theme-color\" content=\"#0f1219\">");
		sb.Append("<title>影匣 · 手机看</title><style>").Append(Css).Append("</style></head><body>");
		sb.Append("<div class=\"hd\"><b>影匣</b><span>共 ").Append(items.Count.ToString()).Append(" 个 · 同一 WiFi</span></div>");
		sb.Append("<div class=\"list\">");
		for (int i = 0; i < items.Count; i++)
		{
			Item it = items[i];
			sb.Append("<a class=\"it\" href=\"/v?i=").Append(i.ToString()).Append("\"><b>").Append(H(it.Name)).Append("</b>");
			sb.Append("<small>").Append(H(it.Meta)).Append("</small></a>");
		}
		sb.Append("</div></body></html>");
		return Loc.ApplyHtml(sb.ToString());
	}

	private static string PagePlay(int i)
	{
		Item it = items[i];
		StringBuilder sb = new StringBuilder();
		sb.Append("<!doctype html><html><head><meta charset=\"utf-8\">");
		sb.Append("<meta name=\"viewport\" content=\"width=device-width,initial-scale=1,viewport-fit=cover\">");
		sb.Append("<meta name=\"apple-mobile-web-app-capable\" content=\"yes\">");
		sb.Append("<meta name=\"theme-color\" content=\"#000000\">");
		sb.Append("<title>").Append(H(it.Name)).Append("</title><style>").Append(Css).Append("</style></head><body>");
		sb.Append("<div class=\"pv\"><video src=\"").Append(it.Url).Append("\" controls autoplay playsinline webkit-playsinline preload=\"metadata\"></video></div>");
		sb.Append("<a class=\"bk\" href=\"/\">返回</a>");
		sb.Append("<div class=\"tt\">").Append(H(it.Name)).Append("</div>");
		sb.Append("</body></html>");
		return Loc.ApplyHtml(sb.ToString());
	}
}

internal static class HomePage
{
	public const string Host = "yingxia.home";
	public static string Dir()
	{
		string d = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "home");
		try
		{
			if (!Directory.Exists(d))
			{
				Directory.CreateDirectory(d);
			}
		}
		catch
		{
		}
		return d;
	}

	public static string UrlPath()
	{
		return "https://" + Host + "/index.html?v=2";
	}

	public static void EnsureWall()
	{
		try
		{
			string d = Path.Combine(Dir(), "wall");
			if (!Directory.Exists(d))
			{
				Directory.CreateDirectory(d);
			}
			System.Reflection.Assembly asm = System.Reflection.Assembly.GetExecutingAssembly();
			string[] names = asm.GetManifestResourceNames();
			for (int i = 0; i < names.Length; i++)
			{
				string n = names[i];
				int idx = n.IndexOf("wall/", StringComparison.OrdinalIgnoreCase);
				if (idx < 0)
				{
					continue;
				}
				string fp = Path.Combine(d, n.Substring(idx + 5));
				if (File.Exists(fp))
				{
					continue;
				}
				using (Stream s = asm.GetManifestResourceStream(n))
				{
					if (s == null)
					{
						continue;
					}
					using (FileStream fs = new FileStream(fp, FileMode.Create, FileAccess.Write))
					{
						byte[] buf = new byte[65536];
						int r;
						while ((r = s.Read(buf, 0, buf.Length)) > 0)
						{
							fs.Write(buf, 0, r);
						}
					}
				}
			}
		}
		catch
		{
		}
	}

	public static void Ensure()
	{
		try
		{
			EnsureWall();
		}
		catch
		{
		}
		try
		{
			string p = Path.Combine(Dir(), "index.html");
			string body = Loc.ApplyHtml(Html);
			if (File.Exists(p))
			{
				try
				{
					if (string.CompareOrdinal(File.ReadAllText(p, Encoding.UTF8), body) == 0)
					{
						return;
					}
				}
				catch
				{
				}
			}
			File.WriteAllText(p, body, new UTF8Encoding(false));
		}
		catch
		{
		}
	}

	public const string Html = @"<!doctype html>
<html lang=""zh-CN"">
<head>
<meta charset=""utf-8"">
<meta name=""viewport"" content=""width=device-width,initial-scale=1"">
<title>影匣 · 主页</title>
<style>
*{box-sizing:border-box;margin:0;padding:0}
html,body{height:100%;overflow:hidden}
body{
  font-family:""Microsoft YaHei UI"",""微软雅黑"",""Segoe UI"",system-ui,sans-serif;
  color:#eef4ff;background:#0b1220;-webkit-font-smoothing:antialiased;
  user-select:none;
}
/* ---------- 背景 ---------- */
#bg{position:fixed;inset:-6%;z-index:0;background-size:cover;background-position:center;
   filter:saturate(1.05);transition:background .35s}
#veil{position:fixed;inset:0;z-index:1;pointer-events:none;
   background:radial-gradient(120% 90% at 50% 0%,rgba(9,16,30,.10),rgba(6,10,20,.55) 70%,rgba(4,7,14,.82))}
#grain{position:fixed;inset:0;z-index:2;pointer-events:none;opacity:.05;mix-blend-mode:overlay;
  background-image:url(""data:image/svg+xml,%3Csvg xmlns='http://www.w3.org/2000/svg' width='140' height='140'%3E%3Cfilter id='n'%3E%3CfeTurbulence type='fractalNoise' baseFrequency='.85' numOctaves='3'/%3E%3C/filter%3E%3Crect width='140' height='140' filter='url(%23n)' opacity='.6'/%3E%3C/svg%3E"")}
.wall-a{background:linear-gradient(140deg,#0e1b33 0%,#123049 42%,#0b3a3a 100%)}
.wall-b{background:linear-gradient(140deg,#1a1330 0%,#2a1b45 45%,#101a33 100%)}
.wall-c{background:linear-gradient(140deg,#101a17 0%,#123528 45%,#0a2130 100%)}
.wall-d{background:linear-gradient(140deg,#241726 0%,#3a2233 45%,#1b1425 100%)}
.wall-e{background:linear-gradient(140deg,#131313 0%,#20232a 50%,#0d0f13 100%)}

/* ---------- 时钟 + 搜索 ---------- */
#page{position:relative;z-index:3;height:100%;display:flex;flex-direction:column}
#top{padding:clamp(28px,7vh,86px) 24px 0;flex:none;display:flex;flex-direction:column;align-items:center;gap:22px}
body.notop #top{display:none}
#clock{text-align:center;line-height:1}
#clk{font-weight:200;font-size:clamp(44px,6.2vw,86px);letter-spacing:2px;
  text-shadow:0 10px 34px rgba(0,0,0,.42)}
#clk small{font-size:.34em;font-weight:400;letter-spacing:0;margin-left:6px;opacity:.7}
#day{margin-top:12px;font-size:13px;letter-spacing:3px;color:rgba(233,242,255,.62)}
body.noclock #clock{display:none}

#search{width:min(680px,86vw);height:52px;display:flex;align-items:center;gap:0;
  background:rgba(18,26,42,.62);
  border:1px solid rgba(255,255,255,.12);border-radius:999px;padding:0 6px 0 8px;
  box-shadow:0 18px 50px rgba(0,0,0,.34),inset 0 1px 0 rgba(255,255,255,.06);
  backdrop-filter:blur(16px) saturate(1.2);position:relative;transition:border-color .2s,box-shadow .2s}
#search:focus-within{border-color:rgba(96,165,250,.55);box-shadow:0 18px 50px rgba(0,0,0,.4),0 0 0 4px rgba(59,130,246,.14)}
#seBtn{display:flex;align-items:center;gap:8px;height:38px;padding:0 12px;border-radius:999px;
  cursor:pointer;font-size:13.5px;color:#dbe7fb;flex:none;transition:background .15s}
#seBtn:hover{background:rgba(255,255,255,.09)}
#seDot{width:19px;height:19px;border-radius:6px;display:grid;place-items:center;
  font-size:10.5px;font-weight:700;color:#fff}
#q{flex:1;min-width:0;height:100%;background:none;border:0;outline:0;color:#f2f7ff;
  font-size:15px;padding:0 10px;font-family:inherit}
#q::placeholder{color:rgba(210,224,244,.42)}
#goBtn{flex:none;height:40px;padding:0 22px;border:0;border-radius:999px;cursor:pointer;
  font-size:14px;color:#fff;font-family:inherit;
  background:linear-gradient(135deg,#3b82f6,#2563eb);box-shadow:0 8px 22px rgba(37,99,235,.45);
  transition:transform .12s,filter .15s}
#goBtn:hover{filter:brightness(1.08)}
#goBtn:active{transform:scale(.97)}

.menu{position:absolute;top:calc(100% + 10px);left:4px;min-width:168px;padding:6px;
  background:rgba(20,28,45,.97);border:1px solid rgba(255,255,255,.12);border-radius:14px;
  box-shadow:0 22px 60px rgba(0,0,0,.55);display:none;z-index:60}
.menu.on{display:block}
.menu div{display:flex;align-items:center;gap:9px;padding:9px 10px;border-radius:9px;
  cursor:pointer;font-size:13.5px;color:#dce8fb}
.menu div:hover{background:rgba(255,255,255,.1)}
.menu .dot{width:18px;height:18px;border-radius:5px;display:grid;place-items:center;
  font-size:10.5px;font-weight:700;color:#fff;flex:none}

/* ---------- 图标区 ---------- */
#stage{flex:1;min-height:0;overflow:hidden;position:relative;margin-top:clamp(20px,4vh,46px)}
#track{display:flex;height:100%;transition:transform .42s cubic-bezier(.22,.61,.36,1)}
.pwrap{flex:0 0 100%;height:100%;display:flex;justify-content:center;align-items:flex-start;
  padding:6px 20px 10px;overflow:hidden}
.pgrid{display:grid;gap:vari(--gap,26px);justify-items:center;align-content:start}
.pgrid{display:grid;gap:26px;justify-items:center;align-content:start}
.tile{width:calc(var(--is,58px) + 26px);display:flex;flex-direction:column;align-items:center;
  gap:9px;cursor:pointer;position:relative;padding:4px 0}
.tile .ic{width:var(--is,58px);height:var(--is,58px);border-radius:var(--rad,17px);
  display:grid;place-items:center;overflow:hidden;position:relative;
  background:var(--tbg,#fff);
  box-shadow:0 8px 22px rgba(0,0,0,.30),0 1px 0 rgba(255,255,255,.22) inset;
  transition:transform .16s ease,box-shadow .16s ease}
.tile:hover .ic{transform:translateY(-3px) scale(1.04);box-shadow:0 16px 32px rgba(0,0,0,.42)}
.tile .ic img{width:58%;height:58%;object-fit:contain;display:block;
  filter:drop-shadow(0 1px 1px rgba(0,0,0,.10))}
.tile .ic .lt{font-size:calc(var(--is,58px) * .40);font-weight:600;color:#fff;line-height:1}
.tile .nm{font-size:12.5px;color:rgba(238,246,255,.9);max-width:100%;white-space:nowrap;
  overflow:hidden;text-overflow:ellipsis;text-align:center;text-shadow:0 2px 8px rgba(0,0,0,.5)}
body.nonames .nm{display:none}
body.nonames .tile{padding-bottom:0;gap:0}
body.nobg .ic{background:rgba(255,255,255,.10)!important;backdrop-filter:blur(6px)}
.tile.add .ic{background:rgba(255,255,255,.10);border:1.5px dashed rgba(255,255,255,.34);
  box-shadow:none;color:#dbe7fb;font-size:24px;font-weight:300}
.tile.add .ic:hover{background:rgba(255,255,255,.18)}
body.noadd .tile.add{display:none}
.tile.drag{opacity:.35}
.tile.over .ic{outline:2px solid rgba(96,165,250,.9);outline-offset:3px}

#dots{position:absolute;left:0;right:0;bottom:6px;display:flex;justify-content:center;gap:7px;
  z-index:5;pointer-events:auto}
#dots i{width:6px;height:6px;border-radius:50%;background:rgba(255,255,255,.28);cursor:pointer;
  transition:background .2s,width .2s}
#dots i.on{background:rgba(255,255,255,.9);width:18px;border-radius:3px}

/* ---------- 悬浮 ---------- */
#gear{position:fixed;right:18px;bottom:16px;z-index:20;width:38px;height:38px;border-radius:12px;
  display:grid;place-items:center;font-size:17px;cursor:pointer;color:#dae6f8;
  background:rgba(18,26,42,.55);border:1px solid rgba(255,255,255,.12);
  backdrop-filter:blur(12px);transition:transform .18s,background .18s}
#gear:hover{transform:rotate(35deg);background:rgba(30,42,64,.8)}
#tip{position:fixed;left:0;right:0;bottom:14px;text-align:center;font-size:11.5px;
  color:rgba(220,232,250,.28);z-index:4;pointer-events:none}

/* ---------- 弹层 ---------- */
.mask{position:fixed;inset:0;z-index:80;display:none;align-items:center;justify-content:center;
  background:rgba(4,8,16,.55);backdrop-filter:blur(4px)}
.mask.on{display:flex;animation:fade .16s ease}
@keyframes fade{from{opacity:0}to{opacity:1}}
.dlg{width:min(460px,92vw);background:rgba(22,30,46,.98);border:1px solid rgba(255,255,255,.13);
  border-radius:18px;box-shadow:0 30px 80px rgba(0,0,0,.6);padding:20px 20px 16px;
  animation:pop .18s cubic-bezier(.2,.9,.3,1.2)}
.dlg.wide{width:min(520px,94vw);max-height:86vh;overflow:auto}
.dlg.wide::-webkit-scrollbar{width:8px}
.dlg.wide::-webkit-scrollbar-track{background:transparent}
.dlg.wide::-webkit-scrollbar-thumb{background:rgba(255,255,255,.16);border-radius:4px}
.dlg.wide::-webkit-scrollbar-thumb:hover{background:rgba(255,255,255,.28)}
@keyframes pop{from{opacity:0;transform:translateY(10px) scale(.98)}to{opacity:1;transform:none}}
.dlg h3{font-size:16px;font-weight:600;margin-bottom:14px}
.dlg label{display:block;font-size:12px;color:rgba(216,230,248,.55);margin:12px 0 6px;letter-spacing:.5px}
.dlg input[type=text],.dlg input[type=url],.dlg textarea{width:100%;height:38px;background:rgba(255,255,255,.07);
  border:1px solid rgba(255,255,255,.13);border-radius:10px;color:#eef4ff;font-size:13.5px;
  padding:0 11px;outline:0;font-family:inherit;user-select:text}
.dlg textarea{height:120px;padding:9px 11px;line-height:1.5;resize:vertical}
.dlg input:focus,.dlg textarea:focus{border-color:rgba(96,165,250,.6);background:rgba(255,255,255,.1)}
.dlg .row{display:flex;gap:9px;margin-top:16px}
.btn{flex:1;height:38px;border:0;border-radius:10px;cursor:pointer;font-size:13.5px;font-family:inherit;
  background:rgba(255,255,255,.09);color:#e6eefc;transition:filter .15s,background .15s}
.btn:hover{filter:brightness(1.12)}
.btn.p{background:linear-gradient(135deg,#3b82f6,#2563eb);color:#fff}
.btn.d{background:rgba(239,68,68,.18);color:#ffb4b4;flex:none;padding:0 14px}
.btn.s{background:rgba(255,255,255,.06);flex:none;padding:0 14px}

/* 图标选择 */
.tabs{display:flex;background:rgba(255,255,255,.06);border-radius:10px;padding:3px;gap:3px;margin:14px 0 12px}
.tabs button{flex:1;border:0;background:none;color:rgba(222,234,252,.7);font-size:13px;
  font-family:inherit;padding:8px 0;border-radius:8px;cursor:pointer;transition:.15s}
.tabs button.on{background:rgba(255,255,255,.14);color:#fff;font-weight:600}
.pane{display:none}
.pane.on{display:block}
#pickGrid{display:grid;grid-template-columns:repeat(4,1fr);gap:12px;justify-items:center;
  min-height:76px;padding:6px 0 2px}
#pickGrid .pk{width:64px;height:64px;border-radius:16px;display:grid;place-items:center;overflow:hidden;
  background:#fff;cursor:pointer;position:relative;box-shadow:0 6px 16px rgba(0,0,0,.32);
  transition:transform .14s}
#pickGrid .pk:hover{transform:translateY(-2px) scale(1.04)}
#pickGrid .pk img{width:60%;height:60%;object-fit:contain}
#pickGrid .pk .lt{font-size:26px;font-weight:600;color:#fff}
#pickGrid .pk.sel{outline:2.5px solid #3b82f6;outline-offset:2px}
#pickGrid .pk.sel::after{content:""✓"";position:absolute;right:-5px;bottom:-5px;width:19px;height:19px;
  border-radius:50%;background:#3b82f6;color:#fff;font-size:11px;display:grid;place-items:center;
  box-shadow:0 2px 6px rgba(0,0,0,.4)}
#pickEmpty{font-size:12px;color:rgba(200,216,240,.42);text-align:center;padding:18px 0}
.colors{display:grid;grid-template-columns:repeat(6,1fr);gap:9px;justify-items:center;padding:4px 0}
.colors b{width:36px;height:36px;border-radius:11px;display:grid;place-items:center;
  font-size:17px;font-weight:600;color:#fff;cursor:pointer;box-shadow:0 4px 12px rgba(0,0,0,.3);
  transition:transform .14s}
.colors b:hover{transform:scale(1.08)}
.colors b.sel{outline:2.5px solid #fff;outline-offset:2px}
.upBox{display:flex;flex-direction:column;align-items:center;gap:10px;padding:14px 0}
.upBox img{width:72px;height:72px;border-radius:16px;object-fit:contain;background:#fff;padding:6px}

/* 设置面板 */
.sec{margin-top:6px}
.sec>h4{font-size:12px;font-weight:600;color:rgba(160,186,220,.72);letter-spacing:1.6px;
  margin:16px 0 4px;padding-bottom:7px;border-bottom:1px solid rgba(255,255,255,.07)}
.opt{display:flex;align-items:center;justify-content:space-between;gap:12px;padding:9px 0;font-size:13.5px}
.opt .lab{color:#dbe6f7}
.opt .sub{font-size:11.5px;color:rgba(200,216,240,.42);margin-top:2px}
.seg{display:flex;background:rgba(255,255,255,.06);border-radius:9px;padding:2px;gap:2px}
.seg button{border:0;background:none;color:rgba(224,236,252,.72);font-size:12.5px;font-family:inherit;
  padding:6px 11px;border-radius:7px;cursor:pointer;transition:background .15s,color .15s}
.seg button.on{background:linear-gradient(135deg,#3b82f6,#2563eb);color:#fff}
.sw{width:42px;height:23px;border-radius:999px;background:rgba(255,255,255,.16);position:relative;
  cursor:pointer;flex:none;transition:background .18s}
.sw::after{content:"""";position:absolute;top:2px;left:2px;width:19px;height:19px;border-radius:50%;
  background:#fff;transition:transform .18s}
.sw.on{background:linear-gradient(135deg,#34d399,#10b981)}
.sw.on::after{transform:translateX(19px)}
input[type=range]{width:140px;-webkit-appearance:none;height:4px;border-radius:2px;
  background:rgba(255,255,255,.18);outline:0}
input[type=range]::-webkit-slider-thumb{-webkit-appearance:none;width:14px;height:14px;border-radius:50%;
  background:#60a5fa;box-shadow:0 0 0 4px rgba(96,165,250,.2);cursor:pointer}
#dyn{position:fixed;inset:0;z-index:0;pointer-events:none;opacity:0;transition:opacity .8s}
body.w-img #bg{animation:kb 52s ease-in-out infinite alternate}
body.w-img #veil,body.w-pic #veil{background:linear-gradient(180deg,rgba(6,10,20,.46) 0%,rgba(6,10,20,.12) 26%,rgba(6,10,20,.18) 58%,rgba(4,7,14,.72) 100%),radial-gradient(130% 80% at 50% 8%,rgba(0,0,0,0) 30%,rgba(4,7,14,.34) 100%)}
body.w-dyn1 #veil,body.w-dyn2 #veil,body.w-dyn3 #veil{background:radial-gradient(120% 90% at 50% 0%,rgba(9,16,30,.06),rgba(6,10,20,.34) 70%,rgba(4,7,14,.62))}
#clk{text-shadow:0 4px 16px rgba(0,0,0,.5),0 2px 40px rgba(0,0,0,.35)}
#day{color:rgba(236,244,255,.82);text-shadow:0 2px 10px rgba(0,0,0,.6)}
.tile .nm{text-shadow:0 1px 5px rgba(0,0,0,.75),0 0 2px rgba(0,0,0,.6)}
#hint{text-shadow:0 1px 6px rgba(0,0,0,.8)}
@keyframes kb{
  0%{transform:scale(1.04) translate(0,0)}
  50%{transform:scale(1.12) translate(-1.6%,.8%)}
  100%{transform:scale(1.06) translate(1.6%,-1%)}}
body.w-dyn1 #dyn{opacity:1;
  background:
    radial-gradient(58% 60% at 22% 24%,rgba(37,99,235,.58),transparent 62%),
    radial-gradient(52% 56% at 78% 30%,rgba(147,51,234,.52),transparent 62%),
    radial-gradient(58% 62% at 58% 82%,rgba(13,148,136,.5),transparent 64%),
    #070c16;
  background-size:170% 170%,160% 160%,170% 170%,100% 100%;
  animation:flow 30s ease-in-out infinite alternate}
@keyframes flow{
  0%{background-position:0% 0%,100% 0%,50% 100%,0 0}
  50%{background-position:55% 45%,25% 65%,22% 18%,0 0}
  100%{background-position:100% 100%,0% 100%,85% 0%,0 0}}
body.w-dyn2 #dyn{opacity:1;
  background:radial-gradient(130% 100% at 50% 118%,#0d1a33 0%,#050810 72%)}
body.w-dyn2 #dyn::after{content:"""";position:absolute;inset:-12%;
  background-image:
    radial-gradient(1.7px 1.7px at 12% 18%,#fff,transparent),
    radial-gradient(1.2px 1.2px at 28% 42%,#dbeafe,transparent),
    radial-gradient(1.9px 1.9px at 44% 12%,#fff,transparent),
    radial-gradient(1.1px 1.1px at 62% 34%,#e0e7ff,transparent),
    radial-gradient(1.6px 1.6px at 76% 16%,#fff,transparent),
    radial-gradient(1px 1px at 88% 46%,#dbeafe,transparent),
    radial-gradient(1.4px 1.4px at 18% 66%,#fff,transparent),
    radial-gradient(1.8px 1.8px at 36% 82%,#fff,transparent),
    radial-gradient(1px 1px at 56% 74%,#e0e7ff,transparent),
    radial-gradient(1.5px 1.5px at 72% 88%,#fff,transparent),
    radial-gradient(1.2px 1.2px at 92% 72%,#dbeafe,transparent),
    radial-gradient(1px 1px at 8% 88%,#fff,transparent);
  animation:twinkle 6.5s ease-in-out infinite alternate}
@keyframes twinkle{from{opacity:.5;transform:scale(1)}to{opacity:1;transform:scale(1.05)}}
body.w-dyn3 #dyn{opacity:1;background:#050a12}
body.w-dyn3 #dyn::before{content:"""";position:absolute;inset:-25%;
  background:
    conic-gradient(from 200deg at 40% 120%,transparent 0deg,rgba(34,197,94,.44) 40deg,transparent 92deg),
    conic-gradient(from 240deg at 70% 132%,transparent 0deg,rgba(56,189,248,.42) 45deg,transparent 102deg);
  filter:blur(46px);animation:aur 22s ease-in-out infinite alternate}
@keyframes aur{
  0%{transform:translate3d(-6%,2%,0) rotate(-4deg) scale(1.1);opacity:.72}
  100%{transform:translate3d(6%,-2%,0) rotate(4deg) scale(1.24);opacity:1}}
#wallList{display:flex;flex-wrap:wrap;gap:8px;margin-top:9px}
#wallList .wt{width:64px;height:37px;border-radius:8px;cursor:pointer;position:relative;
  overflow:hidden;background-size:cover;background-position:center;
  box-shadow:0 0 0 1px rgba(255,255,255,.14);transition:transform .14s,box-shadow .14s}
#wallList .wt:hover{transform:translateY(-2px)}
#wallList .wt.on{box-shadow:0 0 0 2.5px #60a5fa}
#wallList .wt.on::after{content:""✓"";position:absolute;right:3px;top:1px;color:#fff;font-size:11px;
  text-shadow:0 1px 3px rgba(0,0,0,.8)}
#wallList .wt span{position:absolute;left:0;right:0;bottom:0;font-size:9px;text-align:center;
  color:#fff;background:rgba(0,0,0,.45);padding:1px 0;letter-spacing:.4px}
.ver{margin-top:16px;font-size:11px;color:rgba(190,208,232,.32);letter-spacing:.6px;text-align:center}

/* 右键菜单 */
#ctx{position:fixed;z-index:90;min-width:172px;padding:6px;display:none;
  background:rgba(24,33,50,.98);border:1px solid rgba(255,255,255,.13);border-radius:13px;
  box-shadow:0 24px 64px rgba(0,0,0,.62)}
#ctx.on{display:block;animation:pop .13s ease}
#ctx div{padding:9px 11px;border-radius:8px;font-size:13px;color:#dbe7fa;cursor:pointer;
  display:flex;justify-content:space-between;gap:18px}
#ctx div:hover{background:rgba(96,165,250,.18)}
#ctx .del{color:#ffaeae}
#ctx .del:hover{background:rgba(239,68,68,.2)}
#ctx kbd{font-family:inherit;font-size:11px;color:rgba(190,208,232,.4)}
#ctx hr{border:0;border-top:1px solid rgba(255,255,255,.08);margin:5px 4px}
</style>
</head>
<body class=""sz-m"">

<div id=""bg"" class=""wall-a""></div>
<div id=""dyn""></div>
<div id=""veil""></div>
<div id=""grain""></div>

<div id=""page"">
  <div id=""top"">
    <div id=""clock"">
      <div id=""clk"">--:--</div>
      <div id=""day"">&nbsp;</div>
    </div>
    <div id=""search"">
      <div id=""seBtn""><span id=""seDot"">b</span><span id=""seName"">必应</span></div>
      <input id=""q"" placeholder=""搜索，或输入网址直接打开（按 / 聚焦）"" autocomplete=""off"" spellcheck=""false"">
      <button id=""goBtn"">搜索</button>
      <div class=""menu"" id=""seMenu""></div>
    </div>
  </div>
  <div id=""stage"">
    <div id=""track""></div>
    <div id=""dots""></div>
  </div>
</div>

<div id=""tip"">右键图标：当前页打开 / 新标签页打开 / 编辑主页 / 编辑图标 / 删除 · 拖动可排序 · 滚轮翻页</div>
<div id=""gear"" title=""主页设置"">⚙</div>

<!-- 添加 / 编辑（主页 + 图标 一体） -->
<div class=""mask"" id=""mask"">
  <div class=""dlg wide"" style=""max-width:520px"">
    <h3 id=""dlgTitle"">添加图标</h3>
    <label>网址</label>
    <input type=""text"" id=""fUrl"" placeholder=""https://www.bilibili.com"">
    <label>名称</label>
    <input type=""text"" id=""fName"" maxlength=""16"" placeholder=""填了网址会自动填"">

    <div class=""tabs"" id=""icTabs"">
      <button data-t=""online"" class=""on"">在线图标</button>
      <button data-t=""solid"">纯色图标</button>
      <button data-t=""upload"">本地上传</button>
    </div>

    <div class=""pane on"" id=""paneOnline"">
      <div id=""pickGrid""></div>
      <div id=""pickEmpty"">填个网址，我从网站里把图标抓出来，能用的都列这儿</div>
      <div style=""display:flex;gap:8px;margin-top:8px"">
        <input type=""text"" id=""icUrl"" placeholder=""或直接粘贴图标图片链接"" style=""flex:1"">
        <button class=""btn s"" id=""icRetry"" style=""flex:none"">重新抓</button>
      </div>
    </div>

    <div class=""pane"" id=""paneSolid"">
      <div class=""colors"" id=""colorGrid""></div>
    </div>

    <div class=""pane"" id=""paneUp"">
      <div class=""upBox"">
        <img id=""upPrev"" alt="""" style=""display:none"">
        <button class=""btn"" id=""icUp"" style=""flex:none;padding:0 18px"">选一张本地图片</button>
        <div style=""font-size:11.5px;color:rgba(200,216,240,.42)"">会压缩成 96px 存本机</div>
      </div>
      <input type=""file"" id=""icFile"" accept=""image/*"" style=""display:none"">
    </div>

    <div class=""row"">
      <button class=""btn d"" id=""fDel"" style=""display:none"">删除</button>
      <button class=""btn"" id=""fCancel"">取消</button>
      <button class=""btn p"" id=""fSave"">完成</button>
    </div>
  </div>
</div>

<!-- 设置 -->
<div class=""mask"" id=""maskSet"">
  <div class=""dlg wide"">
    <h3>主页设置</h3>

    <div class=""sec"">
      <h4>图标</h4>
      <div class=""opt""><div><div class=""lab"">图标大小</div></div>
        <div class=""seg"" id=""segSize""><button data-s=""s"">小</button><button data-s=""m"">中</button><button data-s=""l"">大</button></div></div>
      <div class=""opt""><div><div class=""lab"">每行数量</div><div class=""sub"">自动 = 按区域宽度排</div></div>
        <div class=""seg"" id=""segCols""><button data-c=""auto"">自动</button><button data-c=""4"">4</button><button data-c=""5"">5</button><button data-c=""6"">6</button><button data-c=""8"">8</button></div></div>
      <div class=""opt""><div><div class=""lab"">图标区域宽度</div><div class=""sub"" id=""cwVal"">68%</div></div>
        <input type=""range"" id=""rgCw"" min=""40"" max=""100"" step=""2""></div>
      <div class=""opt""><div><div class=""lab"">图标形状</div></div>
        <div class=""seg"" id=""segShape""><button data-v=""round"">圆角</button><button data-v=""circle"">圆形</button><button data-v=""flat"">方形</button></div></div>
      <div class=""opt""><div><div class=""lab"">图标底色</div></div>
        <div class=""seg"" id=""segTbg""><button data-v=""white"">白色</button><button data-v=""auto"">彩色</button><button data-v=""none"">透明</button></div></div>
      <div class=""opt""><div><div class=""lab"">显示图标名称</div></div><div class=""sw"" id=""swNames""></div></div>
      <div class=""opt""><div><div class=""lab"">显示「添加」图标</div></div><div class=""sw"" id=""swAdd""></div></div>
      <div class=""opt""><div><div class=""lab"">图标自动抓取网站图标</div><div class=""sub"">联网抓 favicon，失败则用首字</div></div><div class=""sw"" id=""swFav""></div></div>
    </div>

    <div class=""sec"">
      <h4>顶栏</h4>
      <div class=""opt""><div><div class=""lab"">显示时钟</div></div><div class=""sw"" id=""swClock""></div></div>
      <div class=""opt""><div><div class=""lab"">12 小时制</div><div class=""sub"">关闭为 24 小时制</div></div><div class=""sw"" id=""swH12""></div></div>
      <div class=""opt""><div><div class=""lab"">显示日期</div></div><div class=""sw"" id=""swDay""></div></div>
      <div class=""opt""><div><div class=""lab"">显示搜索框</div></div><div class=""sw"" id=""swSearch""></div></div>
    </div>

    <div class=""sec"">
      <h4>行为</h4>
      <div class=""opt""><div><div class=""lab"">点击打开方式</div></div>
        <div class=""seg"" id=""segOpen""><button data-v=""self"">当前页</button><button data-v=""blank"">新标签页</button></div></div>
      <div class=""opt""><div><div class=""lab"">滚轮切换页面</div><div class=""sub"">一页放不下时用滚轮翻</div></div><div class=""sw"" id=""swWheel""></div></div>
    </div>

    <div class=""sec"">
      <h4>壁纸</h4>
      <div id=""wallList""></div>
      <div class=""opt"" style=""display:block;margin-top:10px"">
        <div class=""lab"" style=""margin-bottom:6px"">自定义图片地址（填了就优先用它，留空用上面选的）</div>
        <input type=""text"" id=""wallUrl"" placeholder=""https://…/bg.jpg"">
      </div>
    </div>

    <div class=""sec"">
      <h4>数据</h4>
      <div class=""opt""><div><div class=""lab"">备份 / 恢复</div><div class=""sub"">导出成文本，换机粘贴回来</div></div>
        <div style=""display:flex;gap:8px""><button class=""btn s"" id=""btnExp"">导出</button><button class=""btn s"" id=""btnImp"">导入</button></div></div>
      <div style=""display:none"" id=""bkBox""><textarea id=""bkArea"" spellcheck=""false"" placeholder=""把导出的内容粘到这里，点应用""></textarea>
        <div class=""row""><button class=""btn p"" id=""btnApply"">应用</button></div></div>
      <div class=""opt""><div><div class=""lab"" style=""color:#ffb4b4"">恢复默认图标</div><div class=""sub"">你加的和排序都会没</div></div>
        <button class=""btn d"" id=""btnReset"">恢复</button></div>
    </div>

    <div class=""row""><button class=""btn p"" id=""setClose"">关闭</button></div>
    <div class=""ver"" id=""verLine"">影匣 · 主页</div>
  </div>
</div>

<!-- 右键菜单 -->
<div id=""ctx"">
  <div id=""ctxSelf"">当前页面打开</div>
  <div id=""ctxBlank"">新标签页打开</div>
  <hr>
  <div id=""ctxEdit"">编辑主页</div>
  <div id=""ctxIcon"">编辑图标</div>
  <div id=""ctxDel"" class=""del"">删除</div>
  <hr>
  <div id=""ctxFind"">搜索图标<kbd>Ctrl+F</kbd></div>
</div>

<script>
(function(){
""use strict"";
var K_T=""yx.tiles"", K_C=""yx.cfg"", K_S=""yx.se"";
var ENG={
  bing:{n:""必应"",i:""b"",c:""#008373"",u:""https://www.bing.com/search?q=""},
  db:{n:""豆包 AI"",i:""豆"",c:""#5b5bd6"",u:""https://www.doubao.com/chat/?q=""},
  bd:{n:""百度"",i:""百"",c:""#2932e1"",u:""https://www.baidu.com/s?wd=""}
};
var DEF=[
  {n:""必应"",u:""https://www.bing.com""},
  {n:""豆包 AI"",u:""https://www.doubao.com/chat/""},
  {n:""哔哩哔哩"",u:""https://www.bilibili.com""},
  {n:""抖音"",u:""https://www.douyin.com""},
  {n:""淘宝"",u:""https://www.taobao.com""}
];
var WALLS=[
 {k:""a"",n:""深空"",bg:""linear-gradient(140deg,#0e1b33,#123049,#0b3a3a)""},
 {k:""b"",n:""夜紫"",bg:""linear-gradient(140deg,#1a1330,#2a1b45,#101a33)""},
 {k:""c"",n:""墨绿"",bg:""linear-gradient(140deg,#101a17,#123528,#0a2130)""},
 {k:""d"",n:""暗红"",bg:""linear-gradient(140deg,#241726,#3a2233,#1b1425)""},
 {k:""e"",n:""极黑"",bg:""linear-gradient(140deg,#131313,#20232a,#0d0f13)""},
 {k:""dyn1"",n:""流光·动"",bg:""linear-gradient(120deg,#1b3a8a,#7a2c8f,#0b6b6b)""},
 {k:""dyn2"",n:""星海·动"",bg:""radial-gradient(120% 90% at 50% 100%,#0d1a33,#050810)""},
 {k:""dyn3"",n:""极光·动"",bg:""linear-gradient(160deg,#050a12,#0b6b52,#0a4a7a)""},
 {k:""img:01-snow-night.jpg"",n:""星河"",bg:""url('/wall/01-snow-night.jpg')""},
 {k:""img:05-alpine.jpg"",n:""雪峰湖"",bg:""url('/wall/05-alpine.jpg')""},
 {k:""img:08-cloudsea.jpg"",n:""云海"",bg:""url('/wall/08-cloudsea.jpg')""},
 {k:""img:02-sakura-sea.jpg"",n:""樱花海"",bg:""url('/wall/02-sakura-sea.jpg')""},
 {k:""img:03-sakura-path.jpg"",n:""樱花道"",bg:""url('/wall/03-sakura-path.jpg')""},
 {k:""img:04-sakura-lane.jpg"",n:""樱花径"",bg:""url('/wall/04-sakura-lane.jpg')""},
 {k:""img:10-moon.jpg"",n:""樱花月"",bg:""url('/wall/10-moon.jpg')""},
 {k:""img:09-neon.jpg"",n:""雨夜"",bg:""url('/wall/09-neon.jpg')""},
 {k:""img:06-window.jpg"",n:""窗光"",bg:""url('/wall/06-window.jpg')""},
 {k:""img:07-autumn.jpg"",n:""秋径"",bg:""url('/wall/07-autumn.jpg')""},
 {k:""img:11-cafe.jpg"",n:""咖啡窗"",bg:""url('/wall/11-cafe.jpg')""}
];
function buildWalls(){
  var box=document.getElementById(""wallList"");
  if(box.childNodes.length) return;
  WALLS.forEach(function(w){
    var d=document.createElement(""div"");
    d.className=""wt""; d.dataset.k=w.k;
    d.style.backgroundImage=w.bg;
    var sp=document.createElement(""span""); sp.textContent=w.n;
    d.appendChild(sp);
    box.appendChild(d);
  });
}
function applyWall(){
  var bg=document.getElementById(""bg""), b=document.body;
  b.className=b.className.replace(/\s*w-(img|dyn1|dyn2|dyn3)/g,"""");
  bg.style.backgroundImage=""""; bg.className="""";
  var w=cfg.wall||""a"";
  if(cfg.wallUrl){
    bg.style.backgroundImage=""url('""+cfg.wallUrl.replace(/'/g,""%27"")+""')"";
    b.className+="" w-img"";
  } else if(w.indexOf(""img:"")===0){
    bg.style.backgroundImage=""url('/wall/""+w.slice(4)+""')"";
    b.className+="" w-img"";
  } else if(w.indexOf(""dyn"")===0){
    b.className+="" w-""+w;
  } else {
    bg.className=""wall-""+w;
  }
  var els=document.querySelectorAll(""#wallList .wt"");
  for(var i=0;i<els.length;i++) els[i].className=""wt""+(els[i].dataset.k===w?"" on"":"""");
}
var DEFCFG={size:""m"",cols:""auto"",cw:68,shape:""round"",tbg:""white"",names:true,add:true,
  fav:true,clock:true,h12:false,day:true,search:true,open:""self"",wheel:true,wall:""a"",wallUrl:""""};

function lsGet(k,d){ try{ var v=localStorage.getItem(k); return v?JSON.parse(v):d; }catch(e){ return d; } }
function lsSet(k,v){ try{ localStorage.setItem(k,JSON.stringify(v)); }catch(e){} }

var tiles=lsGet(K_T,null); if(!tiles||!tiles.length) tiles=DEF.slice();
var cfg=Object.assign({},DEFCFG,lsGet(K_C,{}));
var se=localStorage.getItem(K_S)||""bing""; if(!ENG[se]) se=""bing"";
var editing=-1, pages=[], curPage=0;

/* ---------- 工具 ---------- */
function hue(s){ var h=0; s=String(s||""?""); for(var i=0;i<s.length;i++){ h=(h*31+s.charCodeAt(i))%360; } return h; }
function tint(t){ if(!t.c){ var h=hue(t.n||t.u||""?""); t.c=""linear-gradient(135deg,hsl(""+h+"",70%,54%),hsl(""+((h+40)%360)+"",70%,60%))""; } return t.c; }
function first(t){ if(t.i) return t.i; var n=(t.n||"""").trim(); return n?n.charAt(0):""•""; }
function hostOf(u){
  u=(u||"""").trim(); if(!u) return """";
  if(!/^https?:\/\//i.test(u)) u=""https://""+u;
  try{ return new URL(u).hostname.replace(/^www\./,""""); }catch(e){ return """"; }
}
function normUrl(u){
  u=(u||"""").trim(); if(!u) return """";
  return /^https?:\/\//i.test(u)?u:(""https://""+u);
}

/* ---------- 图标图像链 ---------- */
function iconSources(t){
  var arr=[];
  if(t.f) arr.push(t.f);
  if(cfg.fav!==false){
    var h=hostOf(t.u);
    if(h){
      arr.push(""https://""+h+""/favicon.ico"");
      arr.push(""https://favicon.im/""+h+""?larger=true"");
      arr.push(""https://""+h+""/favicon.png"");
    }
  }
  return arr;
}
function paintIcon(box,t){
  box.innerHTML="""";
  if(t.solid && t.bg){
    box.style.background=t.bg;
    box.style.boxShadow=""0 8px 22px rgba(0,0,0,.30)"";
    box.appendChild(letter(t,true));
    return;
  }
  var srcs=iconSources(t);
  var base=tint(t), plain=(cfg.tbg===""auto"");
  box.style.background = (cfg.tbg===""none"") ? ""rgba(255,255,255,.10)"" : (plain ? base : ""#fff"");
  if(!srcs.length){ box.appendChild(letter(t,plain)); return; }
  var k=0;
  var img=document.createElement(""img"");
  img.alt=""""; img.referrerPolicy=""no-referrer""; img.decoding=""async"";
  img.onerror=function(){
    k++;
    if(k<srcs.length){ img.src=srcs[k]; }
    else { box.style.background = plain?base:""#fff""; box.removeChild(img); box.appendChild(letter(t,plain)); }
  };
  img.src=srcs[0];
  box.appendChild(img);
  // 白底时给个淡描边，避免白色 logo 看不见
  if(cfg.tbg!==""auto"" && cfg.tbg!==""none""){ box.style.boxShadow=""0 8px 22px rgba(0,0,0,.30),inset 0 0 0 1px rgba(0,0,0,.06)""; }
  else { box.style.boxShadow=""0 8px 22px rgba(0,0,0,.30)""; }
}
function letter(t,plain){
  var s=document.createElement(""span"");
  s.className=""lt""; s.textContent=first(t);
  if(!plain){ /* 白底用彩色字 */ s.style.color=""transparent"";
    s.style.background=tint(t); s.style.webkitBackgroundClip=""text""; s.style.backgroundClip=""text"";
  }
  return s;
}

/* ---------- 配置应用 ---------- */
var PX={s:46,m:58,l:74};
function applyCfg(){
  var b=document.body;
  b.className=""sz-""+cfg.size;
  if(cfg.names===false) b.className+="" nonames"";
  if(cfg.add===false) b.className+="" noadd"";
  if(cfg.tbg===""none"") b.className+="" nobg"";
  if(cfg.clock===false) b.className+="" noclock"";
  if(cfg.search===false) b.className+="" nosearch"";
  if(cfg.day===false) b.className+="" noday"";
  var is=PX[cfg.size]||58;
  var rad = cfg.shape===""circle"" ? ""50%"" : (cfg.shape===""flat"" ? ""4px"" : ""17px"");
  var st=document.documentElement.style;
  st.setProperty(""--is"",is+""px"");
  st.setProperty(""--rad"",rad);
  st.setProperty(""--gap"", (is>64?30:(is>50?26:22))+""px"");
  // 底色
  st.setProperty(""--tbg"", cfg.tbg===""none"" ? ""rgba(255,255,255,.10)"" : ""#fff"");
  // 壁纸
  applyWall();
  st.setProperty(""--cw"", (cfg.cw||68)+""%"");
  // 开关状态回填
  on(""swNames"", cfg.names!==false); on(""swAdd"", cfg.add!==false); on(""swFav"", cfg.fav!==false);
  on(""swClock"", cfg.clock!==false); on(""swH12"", !!cfg.h12); on(""swDay"", cfg.day!==false);
  on(""swSearch"", cfg.search!==false); on(""swWheel"", cfg.wheel!==false);
  segSel(""segSize"",""s"",cfg.size); segSel(""segCols"",""c"",cfg.cols); segSel(""segShape"",""v"",cfg.shape);
  segSel(""segTbg"",""v"",cfg.tbg); segSel(""segOpen"",""v"",cfg.open);
  var rg=document.getElementById(""rgCw""); if(rg.value!=(cfg.cw||68)) rg.value=cfg.cw||68;
  document.getElementById(""cwVal"").textContent=(cfg.cw||68)+""%"";
  var wl=document.getElementById(""wallUrl""); if(wl.value!==(cfg.wallUrl||"""")) wl.value=cfg.wallUrl||"""";
}
function on(id,v){ var e=document.getElementById(id); if(e) e.className=""sw""+(v?"" on"":""""); }
function segSel(id,attr,val){ var bs=document.querySelectorAll(""#""+id+"" button"");
  for(var i=0;i<bs.length;i++){ bs[i].className=(bs[i].dataset[attr]===val)?""on"":""""; } }
function saveCfg(){ lsSet(K_C,cfg); applyCfg(); render(); }

/* ---------- 时钟 ---------- */
var DAYS=[""周日"",""周一"",""周二"",""周三"",""周四"",""周五"",""周六""];
function clock(){
  var d=new Date(), h=d.getHours(), ap="""";
  if(cfg.h12){ ap = h<12?""AM"":""PM""; h=h%12; if(h===0) h=12; }
  var el=document.getElementById(""clk"");
  el.textContent=(cfg.h12?String(h):(""0""+h).slice(-2))+"":""+(""0""+d.getMinutes()).slice(-2);
  if(cfg.h12){ var sm=document.createElement(""small""); sm.textContent=ap; el.appendChild(sm); }
  document.getElementById(""day"").textContent=cfg.day!==false ? (d.getFullYear()+"" 年 ""+(d.getMonth()+1)+"" 月 ""+d.getDate()+"" 日 · ""+DAYS[d.getDay()]) : """";
}

/* ---------- 引擎 ---------- */
function renderEng(){
  var e=ENG[se];
  document.getElementById(""seDot"").textContent=e.i;
  document.getElementById(""seDot"").style.background=e.c;
  document.getElementById(""seName"").textContent=e.n;
  var m=document.getElementById(""seMenu""); m.innerHTML="""";
  Object.keys(ENG).forEach(function(k){
    var d=document.createElement(""div"");
    var dot=document.createElement(""span""); dot.className=""dot""; dot.textContent=ENG[k].i; dot.style.background=ENG[k].c;
    d.appendChild(dot); d.appendChild(document.createTextNode(ENG[k].n));
    d.onclick=function(){ se=k; localStorage.setItem(K_S,k); renderEng(); m.classList.remove(""on""); document.getElementById(""q"").focus(); };
    m.appendChild(d);
  });
}
function doSearch(){
  var q=document.getElementById(""q"").value.trim();
  if(!q){ document.getElementById(""q"").focus(); return; }
  if(/^(https?:\/\/|www\.)/i.test(q) && !/\s/.test(q)){ go(normUrl(q)); return; }
  go(ENG[se].u+encodeURIComponent(q));
}
function go(u){ if(cfg.open===""blank""){ window.open(u,""_blank""); } else { location.href=u; } }

/* ---------- 渲染 ---------- */
function colsNow(){
  if(cfg.cols!==""auto"") return parseInt(cfg.cols,10)||6;
  var is=PX[cfg.size]||58, gap=(is>64?30:(is>50?26:22));
  var w=document.getElementById(""stage"").clientWidth*(cfg.cw||68)/100;
  var n=Math.floor((w+gap)/(is+26+gap));
  return Math.max(3,Math.min(12,n||6));
}
function render(){
  var cols=colsNow();
  var per=cols*3;
  var list=tiles.slice();
  pages=[];
  for(var i=0;i<list.length;i+=per) pages.push(list.slice(i,i+per));
  if(!pages.length) pages=[[]];
  curPage=Math.max(0,Math.min(curPage,pages.length-1));

  var track=document.getElementById(""track"");
  track.innerHTML="""";
  pages.forEach(function(arr,pi){
    var wrap=document.createElement(""div""); wrap.className=""pwrap"";
    var g=document.createElement(""div""); g.className=""pgrid"";
    g.style.gridTemplateColumns=""repeat(""+cols+"",minmax(0,""+(PX[cfg.size]||58)+""px))"";
    g.style.columnGap=""26px""; g.style.rowGap=""26px"";
    arr.forEach(function(t,idx){
      var gi=pi*per+idx;
      g.appendChild(mkTile(t,gi));
    });
    if(pi===pages.length-1 && cfg.add!==false){
      var add=document.createElement(""div""); add.className=""tile add"";
      var ic=document.createElement(""div""); ic.className=""ic""; ic.textContent=""+"";
      var nm=document.createElement(""div""); nm.className=""nm""; nm.textContent=""添加"";
      add.appendChild(ic); add.appendChild(nm);
      add.onclick=function(){ openDlg(-1); };
      g.appendChild(add);
    }
    wrap.appendChild(g); track.appendChild(wrap);
  });
  track.style.transform=""translateX(-""+(curPage*100)+""%)"";

  var dots=document.getElementById(""dots""); dots.innerHTML="""";
  if(pages.length>1){
    pages.forEach(function(_,i){
      var d=document.createElement(""i""); if(i===curPage) d.className=""on"";
      d.onclick=function(){ curPage=i; render(); };
      dots.appendChild(d);
    });
  }
  document.getElementById(""tip"").style.display = pages.length>1 || tiles.length>0 ? """" : ""none"";
}
var dragFrom=-1;
function mkTile(t,gi){
  var el=document.createElement(""div""); el.className=""tile""; el.draggable=true; el.dataset.gi=gi;
  var ic=document.createElement(""div""); ic.className=""ic"";
  paintIcon(ic,t);
  var nm=document.createElement(""div""); nm.className=""nm""; nm.textContent=t.n||hostOf(t.u);
  el.appendChild(ic); el.appendChild(nm);
  el.onclick=function(){ if(el.classList.contains(""drag"")) return; var u=normUrl(t.u); if(u) go(u); };
  el.addEventListener(""contextmenu"",function(ev){
    ev.preventDefault(); ev.stopPropagation();
    var c=document.getElementById(""ctx"");
    c.style.left=Math.min(ev.clientX,innerWidth-190)+""px"";
    c.style.top=Math.min(ev.clientY,innerHeight-260)+""px"";
    c.classList.add(""on""); c.dataset.gi=gi;
  });
  el.addEventListener(""dragstart"",function(ev){ dragFrom=gi; el.classList.add(""drag"");
    try{ ev.dataTransfer.setData(""text/plain"",String(gi)); ev.dataTransfer.effectAllowed=""move""; }catch(e){} });
  el.addEventListener(""dragend"",function(){ el.classList.remove(""drag""); clearOver(); });
  el.addEventListener(""dragover"",function(ev){ ev.preventDefault(); el.classList.add(""over""); });
  el.addEventListener(""dragleave"",function(){ el.classList.remove(""over""); });
  el.addEventListener(""drop"",function(ev){
    ev.preventDefault(); el.classList.remove(""over"");
    var from=dragFrom;
    if(from<0){ try{ from=parseInt(ev.dataTransfer.getData(""text/plain""),10); }catch(e){ from=-1; } }
    if(from>=0 && from!==gi){
      var item=tiles.splice(from,1)[0];
      tiles.splice(gi,0,item); save(); render();
    }
    dragFrom=-1;
  });
  return el;
}
function clearOver(){ var os=document.querySelectorAll("".tile.over""); for(var i=0;i<os.length;i++) os[i].classList.remove(""over""); }
function save(){ lsSet(K_T,tiles); }

/* ---------- 添加 / 编辑（主页 + 图标 一体） ---------- */
var SITE={
 ""bilibili.com"":""哔哩哔哩"",""taobao.com"":""淘宝"",""tmall.com"":""天猫"",""jd.com"":""京东"",""zhihu.com"":""知乎"",
 ""douyin.com"":""抖音"",""weibo.com"":""微博"",""baidu.com"":""百度"",""qq.com"":""腾讯"",""163.com"":""网易"",
 ""iqiyi.com"":""爱奇艺"",""youku.com"":""优酷"",""douban.com"":""豆瓣"",""xiaohongshu.com"":""小红书"",
 ""pinduoduo.com"":""拼多多"",""meituan.com"":""美团"",""ele.me"":""饿了么"",""aliyun.com"":""阿里云"",
 ""aliyundrive.com"":""阿里云盘"",""pan.baidu.com"":""百度网盘"",""github.com"":""GitHub"",""gitee.com"":""Gitee"",
 ""youtube.com"":""YouTube"",""google.com"":""Google"",""bing.com"":""必应"",""doubao.com"":""豆包 AI"",
 ""chatgpt.com"":""ChatGPT"",""x.com"":""X"",""twitter.com"":""X"",""steampowered.com"":""Steam"",
 ""epicgames.com"":""Epic"",""netflix.com"":""Netflix"",""spotify.com"":""Spotify"",""csdn.net"":""CSDN"",""juejin.cn"":""掘金""
};
var COLORS=[""#ff5c8a"",""#ec4899"",""#a855f7"",""#6366f1"",""#3b82f6"",""#0ea5e9"",
            ""#14b8a6"",""#10b981"",""#84cc16"",""#eab308"",""#f97316"",""#ef4444""];

var mask=document.getElementById(""mask"");
var editing=-1, curTab=""online"", icTimer=null;
var pick={kind:""auto"", f:null, bg:null};

function siteName(u){
  var h=hostOf(u); if(!h) return """";
  var parts=h.split(""."");
  for(var i=0;i<parts.length-1;i++){ var k=parts.slice(i).join("".""); if(SITE[k]) return SITE[k]; }
  var main=parts.length>=2?parts[parts.length-2]:h;
  return main.charAt(0).toUpperCase()+main.slice(1);
}
function candList(u){
  var h=hostOf(u); if(!h) return [];
  var arr=[
    ""https://""+h+""/favicon.ico"",
    ""https://favicon.im/""+h+""?larger=true"",
    ""https://""+h+""/favicon.png""
  ], out=[];
  for(var i=0;i<arr.length;i++) if(out.indexOf(arr[i])<0) out.push(arr[i]);
  return out;
}
function blankPic(im){
  try{
    var c=document.createElement(""canvas""); c.width=16; c.height=16;
    var ct=c.getContext(""2d""); ct.drawImage(im,0,0,16,16);
    var d=ct.getImageData(0,0,16,16).data, sum=0, n=0;
    for(var i=0;i<d.length;i+=4){
      if(d[i+3]<24) continue;
      n++; sum += d[i]*0.299 + d[i+1]*0.587 + d[i+2]*0.114;
    }
    if(!n) return true;
    return (sum/n)>247;
  }catch(e){ return false; }
}
function buildPicks(){
  var grid=document.getElementById(""pickGrid""), empty=document.getElementById(""pickEmpty"");
  grid.innerHTML="""";
  var srcs=candList(document.getElementById(""fUrl"").value.trim());
  if(!srcs.length){ empty.style.display=""""; empty.textContent=""填个网址，我从网站里把图标抓出来，能用的都列这儿""; return; }
  empty.style.display=""""; empty.textContent=""正在抓取…"";
  var alive=0;
  srcs.forEach(function(src){
    var d=document.createElement(""div""); d.className=""pk""; d.dataset.src=src;
    var im=document.createElement(""img""); im.referrerPolicy=""no-referrer""; im.decoding=""async"";
    im.onload=function(){
      if(!im.naturalWidth||!im.naturalHeight){ im.onerror(); return; }
      alive++;
      if(pick.f===src) d.className=""pk sel"";
      empty.style.display=""none"";
    };
    im.onerror=function(){
      if(d.parentNode) d.parentNode.removeChild(d);
      if(!document.querySelector(""#pickGrid .pk"")){
        empty.style.display="""";
        empty.textContent=""这网站没给现成图标，切「纯色图标」或「本地上传」自己配一个"";
      }
    };
    im.src=src; d.appendChild(im);
    // 额外探测：能读像素就把纯白/全透明的空图标剔掉（读不了就保留）
    var probe=new Image(); probe.crossOrigin=""anonymous"";
    probe.onload=function(){ if(blankPic(probe) && d.parentNode) d.parentNode.removeChild(d); };
    probe.onerror=function(){};
    probe.src=src;
    d.onclick=function(){
      var all=document.querySelectorAll(""#pickGrid .pk"");
      for(var i=0;i<all.length;i++) all[i].className=""pk"";
      d.className=""pk sel"";
      pick={kind:""url"", f:src, bg:null};
    };
    grid.appendChild(d);
  });
}
function buildColors(){
  var g=document.getElementById(""colorGrid""); g.innerHTML="""";
  var nm=document.getElementById(""fName"").value.trim()||siteName(document.getElementById(""fUrl"").value)||""?"";
  COLORS.forEach(function(c){
    var b=document.createElement(""b"");
    b.style.background=c; b.textContent=nm.charAt(0);
    if(pick.bg===c && pick.kind===""solid"") b.className=""sel"";
    b.onclick=function(){
      var all=g.querySelectorAll(""b""); for(var i=0;i<all.length;i++) all[i].className="""";
      b.className=""sel""; pick={kind:""solid"", f:null, bg:c};
    };
    g.appendChild(b);
  });
}
function setTab(t){
  curTab=t;
  var bs=document.querySelectorAll(""#icTabs button"");
  for(var i=0;i<bs.length;i++) bs[i].className=(bs[i].dataset.t===t?""on"":"""");
  document.getElementById(""paneOnline"").className=""pane""+(t===""online""?"" on"":"""");
  document.getElementById(""paneSolid"").className=""pane""+(t===""solid""?"" on"":"""");
  document.getElementById(""paneUp"").className=""pane""+(t===""upload""?"" on"":"""");
  if(t===""solid"") buildColors();
  if(t===""online"") buildPicks();
}
function openDlg(idx, tab){
  editing=idx;
  var t = idx>=0 ? (tiles[idx]||{}) : {};
  document.getElementById(""fUrl"").value=t.u||"""";
  document.getElementById(""fName"").value=t.n||"""";
  document.getElementById(""fDel"").style.display = idx>=0?"""":""none"";
  document.getElementById(""dlgTitle"").textContent = idx>=0 ? (""编辑：""+(t.n||""图标"")) : ""添加图标"";
  document.getElementById(""icUrl"").value = (t.f&&t.f.indexOf(""data:"")!==0)?t.f:"""";
  var up=document.getElementById(""upPrev"");
  if(t.f && t.f.indexOf(""data:"")===0){ up.src=t.f; up.style.display=""""; } else { up.style.display=""none""; }
  pick = t.solid ? {kind:""solid"",f:null,bg:t.bg} : (t.f?{kind:""url"",f:t.f,bg:null}:{kind:""auto"",f:null,bg:null});
  mask.classList.add(""on"");
  setTab(tab||""online"");
  setTimeout(function(){ document.getElementById(""fUrl"").focus(); },40);
}
function closeDlg(){ mask.classList.remove(""on""); editing=-1; }

document.getElementById(""icTabs"").onclick=function(e){
  var b=e.target.closest?e.target.closest(""button""):null; if(!b) return; setTab(b.dataset.t);
};
document.getElementById(""fUrl"").addEventListener(""input"",function(){
  var u=this.value.trim();
  var nmEl=document.getElementById(""fName"");
  if(!nmEl.value.trim() || nmEl.dataset.auto===""1""){
    var s=siteName(u);
    if(s){ nmEl.value=s; nmEl.dataset.auto=""1""; } else if(nmEl.dataset.auto===""1""){ nmEl.value=""""; }
  }
  if(pick.kind===""solid"") buildColors();
  if(curTab!==""online"") return;
  clearTimeout(icTimer);
  icTimer=setTimeout(buildPicks,260);
});
document.getElementById(""fName"").addEventListener(""input"",function(){ this.dataset.auto=""0""; });
document.getElementById(""icRetry"").onclick=function(){ buildPicks(); };
document.getElementById(""icUrl"").addEventListener(""change"",function(){
  var v=this.value.trim();
  if(v){ pick={kind:""url"",f:v,bg:null};
    var g=document.getElementById(""pickGrid"");
    var all=g.querySelectorAll("".pk""); for(var i=0;i<all.length;i++) all[i].className=""pk"";
    document.getElementById(""pickEmpty"").style.display=""none"";
  }
});
document.getElementById(""icUp"").onclick=function(){ document.getElementById(""icFile"").click(); };
document.getElementById(""icFile"").onchange=function(ev){
  var f=ev.target.files[0]; if(!f) return;
  var r=new FileReader();
  r.onload=function(){
    var im=new Image();
    im.onload=function(){
      var s=96, c=document.createElement(""canvas"");
      c.width=s; c.height=s;
      var ct=c.getContext(""2d"");
      var k=Math.min(s/im.width,s/im.height);
      var w=Math.round(im.width*k), h=Math.round(im.height*k);
      ct.drawImage(im,(s-w)/2,(s-h)/2,w,h);
      var d=c.toDataURL(""image/png"");
      pick={kind:""data"",f:d,bg:null};
      var up=document.getElementById(""upPrev""); up.src=d; up.style.display="""";
    };
    im.src=r.result;
  };
  r.readAsDataURL(f);
  ev.target.value="""";
};
document.getElementById(""fCancel"").onclick=closeDlg;
document.getElementById(""fSave"").onclick=function(){
  var u=document.getElementById(""fUrl"").value.trim();
  var n=document.getElementById(""fName"").value.trim();
  if(!u && !n){ closeDlg(); return; }
  if(!n) n=siteName(u)||u;
  var obj;
  if(editing>=0 && tiles[editing]) obj=tiles[editing];
  else { obj={}; tiles.push(obj); }
  obj.n=n; obj.u=u;
  delete obj.f; delete obj.bg; delete obj.solid;
  if(pick.kind===""solid"" && pick.bg){ obj.solid=true; obj.bg=pick.bg; }
  else if(pick.f){ obj.f=pick.f; }
  save(); render(); closeDlg();
};
document.getElementById(""fDel"").onclick=function(){
  if(editing>=0){ tiles.splice(editing,1); save(); render(); }
  closeDlg();
};
mask.onclick=function(e){ if(e.target===mask) closeDlg(); };

/* ---------- 右键菜单 ---------- */
document.addEventListener(""click"",function(e){
  var c=document.getElementById(""ctx"");
  if(c && !c.contains(e.target)) c.classList.remove(""on"");
  var m=document.getElementById(""seMenu"");
  if(m && !m.contains(e.target) && !document.getElementById(""seBtn"").contains(e.target)) m.classList.remove(""on"");
});
document.addEventListener(""contextmenu"",function(e){
  if(!e.target.closest || !e.target.closest("".tile"")) document.getElementById(""ctx"").classList.remove(""on"");
});
function curGi(){ return parseInt(document.getElementById(""ctx"").dataset.gi,10); }
document.getElementById(""ctxSelf"").onclick=function(){ var i=curGi(), t=tiles[i];
  document.getElementById(""ctx"").classList.remove(""on"");
  if(t&&t.u){ var old=cfg.open; cfg.open=""self""; var u=normUrl(t.u); location.href=u; cfg.open=old; } };
document.getElementById(""ctxBlank"").onclick=function(){ var i=curGi(), t=tiles[i];
  document.getElementById(""ctx"").classList.remove(""on"");
  if(t&&t.u) window.open(normUrl(t.u),""_blank""); };
document.getElementById(""ctxEdit"").onclick=function(){ var i=curGi();
  document.getElementById(""ctx"").classList.remove(""on""); openDlg(i); };
document.getElementById(""ctxIcon"").onclick=function(){ var i=curGi();
  document.getElementById(""ctx"").classList.remove(""on""); openDlg(i,""online""); };
document.getElementById(""ctxDel"").onclick=function(){ var i=curGi();
  document.getElementById(""ctx"").classList.remove(""on"");
  if(i>=0){ tiles.splice(i,1); save(); render(); } };
document.getElementById(""ctxFind"").onclick=function(){
  document.getElementById(""ctx"").classList.remove(""on"");
  openDlg(parseInt(document.getElementById(""ctx"").dataset.gi,10),""online"");
};

/* ---------- 设置面板 ---------- */
var maskSet=document.getElementById(""maskSet"");
document.getElementById(""gear"").onclick=function(){ buildWalls(); applyCfg(); maskSet.classList.add(""on""); };
document.getElementById(""setClose"").onclick=function(){ maskSet.classList.remove(""on""); };
maskSet.onclick=function(e){ if(e.target===maskSet) maskSet.classList.remove(""on""); };
document.getElementById(""segSize"").onclick=function(e){ var b=e.target.closest(""button""); if(!b) return;
  cfg.size=b.dataset.s; saveCfg(); };
document.getElementById(""segCols"").onclick=function(e){ var b=e.target.closest(""button""); if(!b) return;
  cfg.cols=b.dataset.c; saveCfg(); };
document.getElementById(""segShape"").onclick=function(e){ var b=e.target.closest(""button""); if(!b) return;
  cfg.shape=b.dataset.v; saveCfg(); };
document.getElementById(""segTbg"").onclick=function(e){ var b=e.target.closest(""button""); if(!b) return;
  cfg.tbg=b.dataset.v; saveCfg(); };
document.getElementById(""segOpen"").onclick=function(e){ var b=e.target.closest(""button""); if(!b) return;
  cfg.open=b.dataset.v; saveCfg(); };
document.getElementById(""rgCw"").oninput=function(){ cfg.cw=parseInt(this.value,10);
  document.getElementById(""cwVal"").textContent=cfg.cw+""%""; applyCfg(); render(); };
document.getElementById(""rgCw"").onchange=function(){ lsSet(K_C,cfg); };
document.getElementById(""swNames"").onclick=function(){ cfg.names=!cfg.names; saveCfg(); };
document.getElementById(""swAdd"").onclick=function(){ cfg.add=!cfg.add; saveCfg(); };
document.getElementById(""swFav"").onclick=function(){ cfg.fav=!cfg.fav; saveCfg(); };
document.getElementById(""swClock"").onclick=function(){ cfg.clock=!cfg.clock; saveCfg(); clock(); };
document.getElementById(""swH12"").onclick=function(){ cfg.h12=!cfg.h12; saveCfg(); clock(); };
document.getElementById(""swDay"").onclick=function(){ cfg.day=!cfg.day; saveCfg(); clock(); };
document.getElementById(""swSearch"").onclick=function(){ cfg.search=!cfg.search; saveCfg(); };
document.getElementById(""swWheel"").onclick=function(){ cfg.wheel=!cfg.wheel; saveCfg(); };
document.getElementById(""wallList"").onclick=function(e){ var t=e.target.closest("".wt""); if(!t) return;
  cfg.wall=t.dataset.k; cfg.wallUrl="""";
  document.getElementById(""wallUrl"").value="""";
  saveCfg(); };
document.getElementById(""wallUrl"").onchange=function(){ cfg.wallUrl=this.value.trim(); saveCfg(); };
document.getElementById(""btnExp"").onclick=function(){
  var box=document.getElementById(""bkBox""); box.style.display=""block"";
  document.getElementById(""bkArea"").value=JSON.stringify({v:2,tiles:tiles,cfg:cfg,se:se});
  document.getElementById(""bkArea"").select();
};
document.getElementById(""btnImp"").onclick=function(){
  var box=document.getElementById(""bkBox""); box.style.display=""block"";
  document.getElementById(""bkArea"").value=""""; document.getElementById(""bkArea"").focus();
};
document.getElementById(""btnApply"").onclick=function(){
  try{
    var o=JSON.parse(document.getElementById(""bkArea"").value);
    if(o.tiles && o.tiles.length){ tiles=o.tiles; save(); }
    if(o.cfg) cfg=Object.assign({},DEFCFG,o.cfg), lsSet(K_C,cfg);
    if(o.se && ENG[o.se]){ se=o.se; localStorage.setItem(K_S,se); renderEng(); }
    applyCfg(); render();
    document.getElementById(""bkBox"").style.display=""none"";
  }catch(e){ alert(""格式不对，检查一下粘贴的内容""); }
};
document.getElementById(""btnReset"").onclick=function(){
  if(confirm(""恢复成默认图标？你加的、排的顺序都会没。"")){
    tiles=DEF.slice(); save(); render(); maskSet.classList.remove(""on"");
  }
};

/* ---------- 键盘 ---------- */
document.addEventListener(""keydown"",function(e){
  if(e.key===""Escape""){
    closeDlg(); maskSet.classList.remove(""on"");
    document.getElementById(""ctx"").classList.remove(""on"");
    document.getElementById(""seMenu"").classList.remove(""on"");
  }
  if(e.ctrlKey && (e.key===""f""||e.key===""F"")){
    e.preventDefault();
    var i=parseInt(document.getElementById(""ctx"").dataset.gi,10);
    if(i>=0) openDlg(i,""online"");
  }
  if(e.key===""/"" && document.activeElement!==document.getElementById(""q"") && cfg.search!==false){
    e.preventDefault(); document.getElementById(""q"").focus();
  }
});

/* ---------- 滚轮翻页 ---------- */
var wheelAcc=0, wheelLock=0;
document.getElementById(""stage"").addEventListener(""wheel"",function(e){
  if(cfg.wheel===false || pages.length<2) return;
  e.preventDefault();
  var now=Date.now(); if(now<wheelLock) return;
  wheelAcc += (Math.abs(e.deltaY)>Math.abs(e.deltaX) ? e.deltaY : e.deltaX);
  if(Math.abs(wheelAcc)>60){
    var dir = wheelAcc>0?1:-1;
    var np = Math.max(0,Math.min(pages.length-1,curPage+dir));
    if(np!==curPage){ curPage=np; render(); wheelLock=now+420; }
    wheelAcc=0;
  }
},{passive:false});

/* ---------- 启动 ---------- */
document.getElementById(""seBtn"").onclick=function(e){ e.stopPropagation();
  document.getElementById(""seMenu"").classList.toggle(""on""); };
document.getElementById(""goBtn"").onclick=doSearch;
document.getElementById(""q"").addEventListener(""keydown"",function(e){ if(e.key===""Enter"") doSearch(); });
window.addEventListener(""resize"",function(){ render(); });

document.getElementById(""verLine"").textContent = ""影匣 · 主页 v1.05"";
buildWalls(); applyCfg(); clock(); setInterval(clock,10000); renderEng(); render();
setTimeout(function(){ if(cfg.search!==false) document.getElementById(""q"").focus(); },140);
})();
</script>
</body>
</html>
";
}
}
