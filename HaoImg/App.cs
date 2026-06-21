using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.IO;
using HaoImg.HaoImg_XamlTypeInfo;
using HaoImg.Views;
using Microsoft.UI;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Markup;
using Microsoft.UI.Xaml.Navigation;
using WinRT;
using WinRT.Interop;
using WinRT.HaoImgVtableClasses;

namespace HaoImg;

[WinRTRuntimeClassName("Microsoft.UI.Xaml.IApplicationOverrides")]
[WinRTExposedType(typeof(HaoImg_AppWinRTTypeDetails))]
public class App : Application, IXamlMetadataProvider
{
	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2605")]
	private bool _contentLoaded;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2605")]
	private XamlMetaDataProvider __appProvider;

	public static Window? MainWindow { get; private set; }

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2605")]
	[DebuggerNonUserCode]
	private XamlMetaDataProvider _AppProvider
	{
		get
		{
			if (__appProvider == null)
			{
				__appProvider = new XamlMetaDataProvider();
			}
			return __appProvider;
		}
	}

	public App()
	{
		InitializeComponent();
	}

	protected override void OnLaunched(LaunchActivatedEventArgs e)
	{
		if ((object)MainWindow == null)
		{
			MainWindow = new Window
			{
				Title = "HaoImg"
			};
		}
		Frame frame = MainWindow.Content as Frame;
		if ((object)frame == null)
		{
			frame = new Frame();
			frame.NavigationFailed += OnNavigationFailed;
			MainWindow.Content = frame;
		}
		frame.Navigate(typeof(MainPage), e.Arguments);
		MainWindow.Activate();
		SetWindowIcon(MainWindow);
	}

	private static void SetWindowIcon(Window window)
	{
		string text = Path.Combine(AppContext.BaseDirectory, "Assets", "HaoImg.ico");
		if (!File.Exists(text))
		{
			return;
		}
		try
		{
			AppWindow.GetFromWindowId(Win32Interop.GetWindowIdFromWindow(WindowNative.GetWindowHandle(window))).SetIcon(text);
		}
		catch
		{
		}
	}

	private void OnNavigationFailed(object sender, NavigationFailedEventArgs e)
	{
		throw new Exception("Failed to load Page " + e.SourcePageType.FullName);
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2605")]
	[DebuggerNonUserCode]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("ms-appx:///App.xaml");
			Application.LoadComponent(this, resourceLocator);
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2605")]
	[DebuggerNonUserCode]
	public IXamlType GetXamlType(Type type)
	{
		return _AppProvider.GetXamlType(type);
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2605")]
	[DebuggerNonUserCode]
	public IXamlType GetXamlType(string fullName)
	{
		return _AppProvider.GetXamlType(fullName);
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2605")]
	[DebuggerNonUserCode]
	public XmlnsDefinition[] GetXmlnsDefinitions()
	{
		return _AppProvider.GetXmlnsDefinitions();
	}
}
