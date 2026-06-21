using System;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;

namespace HaoImg.Services;

public sealed class DesktopShortcutService
{
	[ComImport]
	[Guid("00021401-0000-0000-C000-000000000046")]
	private sealed class ShellLink
	{
	}

	[ComImport]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[Guid("0000010B-0000-0000-C000-000000000046")]
	private interface IPersistFile
	{
		void GetClassID(out Guid pClassID);

		void IsDirty();

		void Load([MarshalAs(UnmanagedType.LPWStr)] string pszFileName, uint dwMode);

		void Save([MarshalAs(UnmanagedType.LPWStr)] string pszFileName, bool fRemember);

		void SaveCompleted([MarshalAs(UnmanagedType.LPWStr)] string pszFileName);

		void GetCurFile([MarshalAs(UnmanagedType.LPWStr)] out string ppszFileName);
	}

	[ComImport]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[Guid("000214F9-0000-0000-C000-000000000046")]
	private interface IShellLinkW
	{
		void GetPath(nint pszFile, int cchMaxPath, nint pfd, uint fFlags);

		void GetIDList(out nint ppidl);

		void SetIDList(nint pidl);

		void GetDescription(nint pszName, int cchMaxName);

		void SetDescription([MarshalAs(UnmanagedType.LPWStr)] string pszName);

		void GetWorkingDirectory(nint pszDir, int cchMaxPath);

		void SetWorkingDirectory([MarshalAs(UnmanagedType.LPWStr)] string pszDir);

		void GetArguments(nint pszArgs, int cchMaxPath);

		void SetArguments([MarshalAs(UnmanagedType.LPWStr)] string pszArgs);

		void GetHotkey(out short pwHotkey);

		void SetHotkey(short wHotkey);

		void GetShowCmd(out int piShowCmd);

		void SetShowCmd(int iShowCmd);

		void GetIconLocation(nint pszIconPath, int cchIconPath, out int piIcon);

		void SetIconLocation([MarshalAs(UnmanagedType.LPWStr)] string pszIconPath, int iIcon);

		void SetRelativePath([MarshalAs(UnmanagedType.LPWStr)] string pszPathRel, uint dwReserved);

		void Resolve(nint hwnd, uint fFlags);

		void SetPath([MarshalAs(UnmanagedType.LPWStr)] string pszFile);
	}

	private const string ShortcutName = "HaoImg.lnk";

	public bool DesktopShortcutExists => File.Exists(ShortcutPath);

	private static string ShortcutPath => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), ShortcutName);

	public bool ShouldAskToCreateShortcut()
	{
		return !DesktopShortcutExists;
	}

	public void CreateDesktopShortcut()
	{
		Directory.CreateDirectory(Path.GetDirectoryName(ShortcutPath));
		ShellLink shellLink = new ShellLink();
		IShellLinkW obj = (IShellLinkW)(object)shellLink;
		string currentExePath = GetCurrentExePath();
		string workingDirectory = Path.GetDirectoryName(currentExePath) ?? AppContext.BaseDirectory;
		string text = Path.Combine(AppContext.BaseDirectory, "Assets", "HaoImg.ico");
		obj.SetPath(currentExePath);
		obj.SetWorkingDirectory(workingDirectory);
		obj.SetDescription("HaoImg AI 绘图");
		obj.SetIconLocation(File.Exists(text) ? text : currentExePath, 0);
		((IPersistFile)(object)shellLink).Save(ShortcutPath, fRemember: true);
	}

	private static string GetCurrentExePath()
	{
		return Environment.ProcessPath ?? Process.GetCurrentProcess().MainModule?.FileName ?? string.Empty;
	}
}
