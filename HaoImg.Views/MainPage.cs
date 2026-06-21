using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using HaoImg.Models;
using HaoImg.Services;
using Microsoft.UI.Input;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Markup;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Imaging;
using WinRT;
using WinRT.Interop;
using WinRT.HaoImgVtableClasses;
using Windows.Foundation;
using Windows.Storage;
using Windows.Storage.Pickers;

namespace HaoImg.Views;

[WinRTRuntimeClassName("Microsoft.UI.Xaml.IUIElementOverrides")]
[WinRTExposedType(typeof(HaoImg_Views_MainPageWinRTTypeDetails))]
public class MainPage : Page, IComponentConnector
{
	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2605")]
	private interface IMainPage_Bindings
	{
		void Initialize();

		void Update();

		void StopTracking();

		void DisconnectUnloadedObject(int connectionId);
	}

	private interface IMainPage_BindingsScopeConnector
	{
		WeakReference Parent { get; set; }

		bool ContainsElement(int connectionId);

		void RegisterForElementConnection(int connectionId, IComponentConnector connector);
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2605")]
	[DebuggerNonUserCode]
	private static class XamlBindingSetters
	{
		public static void Set_Microsoft_UI_Xaml_Controls_Primitives_ButtonBase_CommandParameter(ButtonBase obj, object value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = XamlBindingHelper.ConvertValue(typeof(object), targetNullValue);
			}
			obj.CommandParameter = value;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(TextBlock obj, string value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = targetNullValue;
			}
			obj.Text = value ?? string.Empty;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_Image_Source(Image obj, ImageSource value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = (ImageSource)XamlBindingHelper.ConvertValue(typeof(ImageSource), targetNullValue);
			}
			obj.Source = value;
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2605")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.IDataTemplateExtension")]
	[WinRTExposedType(typeof(HaoImg_Views_MainPage_MainPage_obj22_BindingsWinRTTypeDetails))]
	private class MainPage_obj22_Bindings : IDataTemplateExtension, IDataTemplateComponent, IComponentConnector, IMainPage_Bindings
	{
		private ImageHistoryItem dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private ResourceDictionary localResources;

		private WeakReference<FrameworkElement> converterLookupRoot;

		private bool removedDataContextHandler;

		private WeakReference obj22;

		private Button obj23;

		private Button obj24;

		private TextBlock obj25;

		private TextBlock obj26;

		private TextBlock obj27;

		private Image obj28;

		public void Connect(int connectionId, object target)
		{
			switch (connectionId)
			{
			case 22:
				obj22 = new WeakReference(target.As<Grid>());
				break;
			case 23:
				obj23 = target.As<Button>();
				break;
			case 24:
				obj24 = target.As<Button>();
				break;
			case 25:
				obj25 = target.As<TextBlock>();
				break;
			case 26:
				obj26 = target.As<TextBlock>();
				break;
			case 27:
				obj27 = target.As<TextBlock>();
				break;
			case 28:
				obj28 = target.As<Image>();
				break;
			}
		}

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2605")]
		[DebuggerNonUserCode]
		public IComponentConnector GetBindingConnector(int connectionId, object target)
		{
			return null;
		}

		public void DataContextChangedHandler(FrameworkElement sender, DataContextChangedEventArgs args)
		{
			if (SetDataRoot(args.NewValue))
			{
				Update();
			}
		}

		public bool ProcessBinding(uint phase)
		{
			throw new NotImplementedException();
		}

		public int ProcessBindings(ContainerContentChangingEventArgs args)
		{
			int nextPhase = -1;
			ProcessBindings(args.Item, args.ItemIndex, (int)args.Phase, out nextPhase);
			return nextPhase;
		}

		public void ResetTemplate()
		{
			Recycle();
		}

		public void ProcessBindings(object item, int itemIndex, int phase, out int nextPhase)
		{
			nextPhase = -1;
			if (phase == 0)
			{
				nextPhase = -1;
				SetDataRoot(item);
				if (!removedDataContextHandler)
				{
					removedDataContextHandler = true;
					Grid grid = obj22.Target as Grid;
					if (grid != null)
					{
						grid.DataContextChanged -= DataContextChangedHandler;
					}
				}
				initialized = true;
			}
			Update_(item.As<ImageHistoryItem>(), 1 << phase);
		}

		public void Recycle()
		{
		}

		public void Initialize()
		{
			if (!initialized)
			{
				Update();
			}
		}

		public void Update()
		{
			Update_(dataRoot, int.MinValue);
			initialized = true;
		}

		public void StopTracking()
		{
		}

		public void DisconnectUnloadedObject(int connectionId)
		{
			throw new ArgumentException("No unloadable elements to disconnect.");
		}

		public bool SetDataRoot(object newDataRoot)
		{
			if (newDataRoot != null)
			{
				dataRoot = newDataRoot.As<ImageHistoryItem>();
				return true;
			}
			return false;
		}

		public void SetConverterLookupRoot(FrameworkElement rootElement)
		{
			converterLookupRoot = new WeakReference<FrameworkElement>(rootElement);
		}

		public IValueConverter LookupConverter(string key)
		{
			if (localResources == null)
			{
				converterLookupRoot.TryGetTarget(out var target);
				localResources = target.Resources;
				converterLookupRoot = null;
			}
			return (IValueConverter)(localResources.ContainsKey(key) ? localResources[key] : Application.Current.Resources[key]);
		}

		private void Update_(ImageHistoryItem obj, int phase)
		{
			if (obj != null && (phase & -2147483647) != 0)
			{
				Update_Title(obj.Title, phase);
				Update_Subtitle(obj.Subtitle, phase);
				Update_CreatedAtText(obj.CreatedAtText, phase);
				Update_ImagePath(obj.ImagePath, phase);
			}
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ButtonBase_CommandParameter(obj23, obj, null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ButtonBase_CommandParameter(obj24, obj, null);
			}
		}

		private void Update_Title(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj25, obj, null);
			}
		}

		private void Update_Subtitle(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj26, obj, null);
			}
		}

		private void Update_CreatedAtText(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj27, obj, null);
			}
		}

		private void Update_ImagePath(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Image_Source(obj28, (ImageSource)LookupConverter("ImagePathToBitmapImageConverter").Convert(obj, typeof(ImageSource), null, null), null);
			}
		}
	}

	private readonly ObservableCollection<ImageHistoryItem> historyItems = new ObservableCollection<ImageHistoryItem>();

	private readonly SettingsStore settingsStore = new SettingsStore();

	private readonly HistoryStore historyStore = new HistoryStore();

	private readonly ImageGenerationService imageService = new ImageGenerationService();

	private readonly DesktopShortcutService shortcutService = new DesktopShortcutService();

	private AppSettings currentSettings = AppSettings.CreateDefault();

	private ImageHistoryItem? selectedItem;

	private CancellationTokenSource? activeRequest;

	private CancellationTokenSource? activeConnectionTest;

	private bool isPanning;

	private Point panStartPoint;

	private double panStartHorizontalOffset;

	private double panStartVerticalOffset;

	private bool loaded;

	private bool shortcutPromptStarted;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2605")]
	private Grid ImageViewer;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2605")]
	private ScrollViewer ImageScrollViewer;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2605")]
	private Border ImageToolbar;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2605")]
	private AppBarButton FitImageButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2605")]
	private AppBarButton ActualSizeButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2605")]
	private AppBarButton ZoomOutButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2605")]
	private AppBarButton ZoomInButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2605")]
	private AppBarButton OpenFolderButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2605")]
	private AppBarButton ExportButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2605")]
	private Image PreviewImage;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2605")]
	private InfoBar StatusInfoBar;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2605")]
	private InfoBar ShortcutInfoBar;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2605")]
	private ListView HistoryListView;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2605")]
	private ContentDialog SettingsDialog;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2605")]
	private TextBox BaseUrlTextBox;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2605")]
	private PasswordBox ApiKeyPasswordBox;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2605")]
	private InfoBar ConnectivityInfoBar;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2605")]
	private Button TestConnectionButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2605")]
	private Button SaveSettingsButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2605")]
	private TextBox PromptTextBox;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2605")]
	private Button SendButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2605")]
	private Button CancelButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2605")]
	private ComboBox SizeComboBox;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2605")]
	private ComboBox QualityComboBox;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2605")]
	private ComboBox OutputFormatComboBox;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2605")]
	private Button BuyApiButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2605")]
	private Button RedeemApiButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2605")]
	private Button SettingsButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2605")]
	private bool _contentLoaded;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2605")]
	private IMainPage_Bindings Bindings;

	public MainPage()
	{
		InitializeComponent();
		HistoryListView.ItemsSource = historyItems;
		base.Loaded += OnLoaded;
	}

	private async void OnLoaded(object sender, RoutedEventArgs e)
	{
		if (!loaded)
		{
			loaded = true;
			await LoadStateAsync();
			QueueDesktopShortcutPrompt();
		}
	}

	private async Task LoadStateAsync()
	{
		currentSettings = await settingsStore.LoadAsync();
		ApplySettings(currentSettings);
		await LoadHistoryAsync();
		UpdateSelection(null);
	}

	private void QueueDesktopShortcutPrompt()
	{
		if (shortcutPromptStarted)
		{
			return;
		}
		shortcutPromptStarted = true;
		Task.Run(async delegate
		{
			await Task.Delay(1500);
			base.DispatcherQueue.TryEnqueue(async delegate
			{
				await AskToCreateDesktopShortcutAsync();
			});
		});
	}

	private async Task AskToCreateDesktopShortcutAsync()
	{
		if (!shortcutService.ShouldAskToCreateShortcut() || await new ContentDialog
		{
			XamlRoot = base.XamlRoot,
			Title = "创建桌面图标",
			Content = "是否在桌面创建 HaoImg 快捷方式？",
			PrimaryButtonText = "创建",
			CloseButtonText = "以后再说",
			DefaultButton = ContentDialogButton.Primary
		}.ShowAsync() != ContentDialogResult.Primary)
		{
			return;
		}
		try
		{
			shortcutService.CreateDesktopShortcut();
			ShowSuccess("桌面图标已创建。");
		}
		catch (Exception ex)
		{
			ShowError("创建桌面图标失败：" + ex.Message);
		}
	}

	private void OnCreateDesktopShortcutClicked(object sender, RoutedEventArgs e)
	{
		try
		{
			shortcutService.CreateDesktopShortcut();
			ShortcutInfoBar.IsOpen = false;
			ShowSuccess("桌面图标已创建。");
		}
		catch (Exception ex)
		{
			ShowError("创建桌面图标失败：" + ex.Message);
		}
	}

	private async Task LoadHistoryAsync()
	{
		historyItems.Clear();
		foreach (ImageHistoryItem item in await historyStore.LoadAsync())
		{
			if (File.Exists(item.ImagePath))
			{
				historyItems.Add(item);
			}
		}
	}

	private void ApplySettings(AppSettings settings)
	{
		BaseUrlTextBox.Text = settings.BaseUrl;
		ApiKeyPasswordBox.Password = settings.ApiKey;
		SelectComboValue(SizeComboBox, settings.Size);
		SelectComboValue(QualityComboBox, settings.Quality);
		SelectComboValue(OutputFormatComboBox, settings.OutputFormat);
	}

	private AppSettings ReadSettingsFromUi()
	{
		return new AppSettings
		{
			BaseUrl = BaseUrlTextBox.Text,
			ApiKey = ApiKeyPasswordBox.Password,
			Model = AppSettings.DefaultModel,
			Size = GetComboValue(SizeComboBox, AppSettings.DefaultSize),
			Quality = GetComboValue(QualityComboBox, AppSettings.DefaultQuality),
			OutputFormat = GetComboValue(OutputFormatComboBox, AppSettings.DefaultOutputFormat)
		};
	}

	private async void OnSaveSettingsClicked(object sender, RoutedEventArgs e)
	{
		AppSettings settings = ReadSettingsFromUi();
		string text = ValidateSettings(settings);
		if (text != null)
		{
			ShowSettingsError(text);
			return;
		}
		currentSettings = settings;
		await settingsStore.SaveAsync(currentSettings);
		ShowSettingsSuccess("设置已保存。");
		ShowSuccess("设置已保存。");
	}

	private async void OnSettingsClicked(object sender, RoutedEventArgs e)
	{
		SettingsDialog.XamlRoot = base.XamlRoot;
		ConnectivityInfoBar.IsOpen = false;
		await SettingsDialog.ShowAsync();
	}

	private void OnBuyApiClicked(object sender, RoutedEventArgs e)
	{
		Process.Start(new ProcessStartInfo
		{
			FileName = AppDefaults.Current.BuyApiUrl,
			UseShellExecute = true
		});
	}

	private void OnRedeemApiClicked(object sender, RoutedEventArgs e)
	{
		Process.Start(new ProcessStartInfo
		{
			FileName = AppDefaults.Current.RedeemApiUrl,
			UseShellExecute = true
		});
	}

	private async void OnTestConnectionClicked(object sender, RoutedEventArgs e)
	{
		AppSettings settings = ReadSettingsFromUi();
		string text = ValidateSettings(settings);
		if (text != null)
		{
			ShowSettingsError(text);
			return;
		}
		activeConnectionTest?.Cancel();
		activeConnectionTest?.Dispose();
		activeConnectionTest = new CancellationTokenSource();
		SetConnectionTestBusy(isBusy: true);
		ShowSettingsInfo("正在检测连接...");
		try
		{
			await imageService.TestConnectionAsync(settings, activeConnectionTest.Token);
			ShowSettingsSuccess("连接成功。");
		}
		catch (OperationCanceledException)
		{
			ShowSettingsWarning("连接检测已取消。");
		}
		catch (ImageGenerationException ex2)
		{
			ShowSettingsError(ex2.Message);
		}
		catch (Exception ex3)
		{
			ShowSettingsError("连接检测失败：" + ex3.Message);
		}
		finally
		{
			activeConnectionTest?.Dispose();
			activeConnectionTest = null;
			SetConnectionTestBusy(isBusy: false);
		}
	}

	private async void OnSendClicked(object sender, RoutedEventArgs e)
	{
		await GenerateFromPromptAsync();
	}

	private async void OnEditHistoryClicked(object sender, RoutedEventArgs e)
	{
		if (activeRequest == null && sender is Button { CommandParameter: ImageHistoryItem commandParameter })
		{
			await EditHistoryImageAsync(commandParameter);
		}
	}

	private async void OnDeleteHistoryClicked(object sender, RoutedEventArgs e)
	{
		if (activeRequest != null)
		{
			ShowWarning("请求进行中，完成后再删除历史记录。");
		}
		else if (sender is Button { CommandParameter: var commandParameter } && commandParameter is ImageHistoryItem item && await new ContentDialog
		{
			XamlRoot = base.XamlRoot,
			Title = "删除历史记录",
			Content = "删除后会从历史记录中移除这张图，并删除本机保存的图片文件。",
			PrimaryButtonText = "删除",
			CloseButtonText = "取消",
			DefaultButton = ContentDialogButton.Close
		}.ShowAsync() == ContentDialogResult.Primary)
		{
			try
			{
				await DeleteHistoryItemAsync(item);
			}
			catch (Exception ex)
			{
				ShowError("删除历史记录失败：" + ex.Message);
			}
		}
	}

	private async Task GenerateFromPromptAsync()
	{
		string prompt = PromptTextBox.Text.Trim();
		if (string.IsNullOrWhiteSpace(prompt))
		{
			ShowError("请输入提示词。");
			return;
		}
		await RunImageRequestAsync("正在生成图片...", async (AppSettings settings, CancellationToken token) => await imageService.GenerateAsync(settings, prompt, token), (GeneratedImageResult result) => ImageHistoryItem.CreateGenerated(prompt, currentSettings, result));
	}

	private async Task EditHistoryImageAsync(ImageHistoryItem item)
	{
		if (!File.Exists(item.ImagePath))
		{
			ShowError("历史图片文件不存在。");
			return;
		}
		string prompt = PromptTextBox.Text.Trim();
		if (string.IsNullOrWhiteSpace(prompt))
		{
			ShowError("请输入编辑提示词。");
			return;
		}
		string sourcePath = item.ImagePath;
		await RunImageRequestAsync("正在编辑图片...", async (AppSettings settings, CancellationToken token) => await imageService.EditAsync(settings, sourcePath, prompt, token), (GeneratedImageResult result) => ImageHistoryItem.CreateEdited(item, prompt, currentSettings, result));
	}

	private async Task RunImageRequestAsync(string busyMessage, Func<AppSettings, CancellationToken, Task<GeneratedImageResult>> request, Func<GeneratedImageResult, ImageHistoryItem> createHistoryItem)
	{
		AppSettings settings = ReadSettingsFromUi();
		string text = ValidateSettings(settings);
		if (text != null)
		{
			ShowError(text);
			return;
		}
		currentSettings = settings;
		await settingsStore.SaveAsync(currentSettings);
		activeRequest = new CancellationTokenSource();
		SetBusy(isBusy: true, busyMessage);
		try
		{
			GeneratedImageResult generatedImageResult = await request(currentSettings, activeRequest.Token);
			ImageHistoryItem item = createHistoryItem(generatedImageResult);
			await SaveGeneratedImageAsync(item, generatedImageResult.ImageBytes);
			historyItems.Insert(0, item);
			await historyStore.SaveAsync(historyItems);
			HistoryListView.SelectedItem = item;
			UpdateSelection(item);
			ShowSuccess("图片已保存到历史。");
		}
		catch (OperationCanceledException)
		{
			ShowWarning("请求已取消。");
		}
		catch (ImageGenerationException ex2)
		{
			ShowError(ex2.Message);
		}
		catch (Exception ex3)
		{
			ShowError("操作失败：" + ex3.Message);
		}
		finally
		{
			activeRequest?.Dispose();
			activeRequest = null;
			SetBusy(isBusy: false, string.Empty);
		}
	}

	private static async Task SaveGeneratedImageAsync(ImageHistoryItem item, byte[] imageBytes)
	{
		Directory.CreateDirectory(AppPaths.ImageDirectory);
		await File.WriteAllBytesAsync(item.ImagePath, imageBytes);
	}

	private async Task DeleteHistoryItemAsync(ImageHistoryItem item)
	{
		int removedIndex = historyItems.IndexOf(item);
		if (removedIndex >= 0)
		{
			bool num = selectedItem == item;
			string imagePath = item.ImagePath;
			historyItems.RemoveAt(removedIndex);
			if (num)
			{
				UpdateSelection(null);
			}
			await historyStore.SaveAsync(historyItems);
			bool flag = TryDeleteOwnedImageFile(imagePath);
			if (historyItems.Count > 0)
			{
				int index = Math.Min(removedIndex, historyItems.Count - 1);
				HistoryListView.SelectedItem = historyItems[index];
			}
			ShowSuccess(flag ? "历史记录已删除。" : "历史记录已删除，图片文件已不存在或无法删除。");
		}
	}

	private static bool TryDeleteOwnedImageFile(string imagePath)
	{
		if (string.IsNullOrWhiteSpace(imagePath) || !IsOwnedImagePath(imagePath) || !File.Exists(imagePath))
		{
			return false;
		}
		try
		{
			File.Delete(imagePath);
			return true;
		}
		catch
		{
			return false;
		}
	}

	private static bool IsOwnedImagePath(string imagePath)
	{
		string value = Path.GetFullPath(AppPaths.ImageDirectory).TrimEnd(new char[2]
		{
			Path.DirectorySeparatorChar,
			Path.AltDirectorySeparatorChar
		}) + Path.DirectorySeparatorChar;
		return Path.GetFullPath(imagePath).StartsWith(value, StringComparison.OrdinalIgnoreCase);
	}

	private void OnCancelClicked(object sender, RoutedEventArgs e)
	{
		activeRequest?.Cancel();
	}

	private async void OnExportClicked(object sender, RoutedEventArgs e)
	{
		if (selectedItem == null || !File.Exists(selectedItem.ImagePath))
		{
			ShowError("没有可导出的图片。");
			return;
		}
		FileSavePicker obj = new FileSavePicker
		{
			SuggestedStartLocation = PickerLocationId.PicturesLibrary,
			SuggestedFileName = Path.GetFileNameWithoutExtension(selectedItem.ImagePath),
			FileTypeChoices = { 
			{
				"Image",
				(IList<string>)new List<string>(1) { Path.GetExtension(selectedItem.ImagePath) }
			} }
		};
		InitializePicker(obj);
		StorageFile storageFile = await obj.PickSaveFileAsync();
		if ((object)storageFile == null)
		{
			return;
		}
		try
		{
			File.Copy(selectedItem.ImagePath, storageFile.Path, overwrite: true);
			ShowSuccess("图片已导出。");
		}
		catch (Exception ex)
		{
			ShowError("导出失败：" + ex.Message);
		}
	}

	private void OnOpenFolderClicked(object sender, RoutedEventArgs e)
	{
		Directory.CreateDirectory(AppPaths.ImageDirectory);
		Process.Start(new ProcessStartInfo
		{
			FileName = AppPaths.ImageDirectory,
			UseShellExecute = true
		});
	}

	private void OnFitImageClicked(object sender, RoutedEventArgs e)
	{
		ImageScrollViewer.ChangeView(null, null, 1f);
	}

	private void OnActualSizeClicked(object sender, RoutedEventArgs e)
	{
		ImageScrollViewer.ChangeView(null, null, 1f);
	}

	private void OnImageViewerPointerEntered(object sender, PointerRoutedEventArgs e)
	{
		ImageToolbar.Visibility = Visibility.Visible;
	}

	private void OnImageViewerPointerExited(object sender, PointerRoutedEventArgs e)
	{
		ImageToolbar.Visibility = Visibility.Collapsed;
		EndImagePan(e);
	}

	private void OnImageViewerPointerWheelChanged(object sender, PointerRoutedEventArgs e)
	{
		if ((object)PreviewImage.Source != null)
		{
			PointerPoint currentPoint = e.GetCurrentPoint(ImageViewer);
			float multiplier = ((currentPoint.Properties.MouseWheelDelta > 0) ? 1.15f : 0.87f);
			ChangeZoom(multiplier, currentPoint.Position);
			e.Handled = true;
		}
	}

	private void OnImageViewerPointerPressed(object sender, PointerRoutedEventArgs e)
	{
		if ((object)PreviewImage.Source != null)
		{
			PointerPoint currentPoint = e.GetCurrentPoint(ImageViewer);
			if (currentPoint.Properties.IsLeftButtonPressed)
			{
				isPanning = true;
				panStartPoint = currentPoint.Position;
				panStartHorizontalOffset = ImageScrollViewer.HorizontalOffset;
				panStartVerticalOffset = ImageScrollViewer.VerticalOffset;
				ImageViewer.CapturePointer(e.Pointer);
				base.ProtectedCursor = InputSystemCursor.Create(InputSystemCursorShape.Hand);
				e.Handled = true;
			}
		}
	}

	private void OnImageViewerPointerMoved(object sender, PointerRoutedEventArgs e)
	{
		if (isPanning)
		{
			Point position = e.GetCurrentPoint(ImageViewer).Position;
			double value = panStartHorizontalOffset - (position.X - panStartPoint.X);
			double value2 = panStartVerticalOffset - (position.Y - panStartPoint.Y);
			ImageScrollViewer.ChangeView(value, value2, null, disableAnimation: true);
			e.Handled = true;
		}
	}

	private void OnImageViewerPointerReleased(object sender, PointerRoutedEventArgs e)
	{
		EndImagePan(e);
	}

	private void EndImagePan(PointerRoutedEventArgs e)
	{
		if (isPanning)
		{
			isPanning = false;
			ImageViewer.ReleasePointerCapture(e.Pointer);
			base.ProtectedCursor = null;
		}
	}

	private void OnZoomOutClicked(object sender, RoutedEventArgs e)
	{
		ChangeZoom(0.8f);
	}

	private void OnZoomInClicked(object sender, RoutedEventArgs e)
	{
		ChangeZoom(1.25f);
	}

	private void ChangeZoom(float multiplier)
	{
		ChangeZoom(multiplier, null);
	}

	private void ChangeZoom(float multiplier, Point? zoomCenter)
	{
		float zoomFactor = ImageScrollViewer.ZoomFactor;
		float num = Math.Clamp(zoomFactor * multiplier, ImageScrollViewer.MinZoomFactor, ImageScrollViewer.MaxZoomFactor);
		if (!((double)Math.Abs(num - zoomFactor) < 0.001))
		{
			if (zoomCenter.HasValue)
			{
				Point valueOrDefault = zoomCenter.GetValueOrDefault();
				double num2 = num / zoomFactor;
				double value = (ImageScrollViewer.HorizontalOffset + valueOrDefault.X) * num2 - valueOrDefault.X;
				double value2 = (ImageScrollViewer.VerticalOffset + valueOrDefault.Y) * num2 - valueOrDefault.Y;
				ImageScrollViewer.ChangeView(value, value2, num, disableAnimation: true);
			}
			else
			{
				ImageScrollViewer.ChangeView(null, null, num, disableAnimation: true);
			}
		}
	}

	private void OnHistorySelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		UpdateSelection(HistoryListView.SelectedItem as ImageHistoryItem);
	}

	private void UpdateSelection(ImageHistoryItem? item)
	{
		selectedItem = item;
		ExportButton.IsEnabled = item != null;
		SendButton.IsEnabled = activeRequest == null;
		if (item == null || !File.Exists(item.ImagePath))
		{
			PreviewImage.Source = null;
			return;
		}
		BitmapImage source = new BitmapImage(new Uri(item.ImagePath));
		PreviewImage.Source = source;
		ImageScrollViewer.ChangeView(null, null, 1f);
	}

	private void SetBusy(bool isBusy, string message)
	{
		SendButton.IsEnabled = !isBusy;
		SaveSettingsButton.IsEnabled = !isBusy;
		CancelButton.IsEnabled = isBusy;
		PromptTextBox.IsEnabled = !isBusy;
		OpenFolderButton.IsEnabled = !isBusy;
		SettingsButton.IsEnabled = !isBusy;
		if (isBusy)
		{
			StatusInfoBar.Severity = InfoBarSeverity.Informational;
			StatusInfoBar.Title = message;
			StatusInfoBar.Message = string.Empty;
			StatusInfoBar.IsOpen = true;
		}
	}

	private static string? ValidateSettings(AppSettings settings)
	{
		if (string.IsNullOrWhiteSpace(settings.BaseUrl))
		{
			return "请输入 Base URL。";
		}
		if (!Uri.TryCreate(settings.BaseUrl, UriKind.Absolute, out Uri result) || (result.Scheme != Uri.UriSchemeHttps && result.Scheme != Uri.UriSchemeHttp))
		{
			return "Base URL 必须是有效的 HTTP 或 HTTPS 地址。";
		}
		if (string.IsNullOrWhiteSpace(settings.ApiKey))
		{
			return "请输入 API Key。";
		}
		return null;
	}

	private void ShowSuccess(string message)
	{
		ShowInfoBar(InfoBarSeverity.Success, message);
	}

	private void ShowWarning(string message)
	{
		ShowInfoBar(InfoBarSeverity.Warning, message);
	}

	private void ShowError(string message)
	{
		ShowInfoBar(InfoBarSeverity.Error, message);
	}

	private void ShowInfoBar(InfoBarSeverity severity, string message)
	{
		StatusInfoBar.Severity = severity;
		StatusInfoBar.Title = message;
		StatusInfoBar.Message = string.Empty;
		StatusInfoBar.IsOpen = true;
	}

	private void ShowSettingsInfo(string message)
	{
		ShowSettingsInfoBar(InfoBarSeverity.Informational, message);
	}

	private void ShowSettingsSuccess(string message)
	{
		ShowSettingsInfoBar(InfoBarSeverity.Success, message);
	}

	private void ShowSettingsWarning(string message)
	{
		ShowSettingsInfoBar(InfoBarSeverity.Warning, message);
	}

	private void ShowSettingsError(string message)
	{
		ShowSettingsInfoBar(InfoBarSeverity.Error, message);
	}

	private void ShowSettingsInfoBar(InfoBarSeverity severity, string message)
	{
		ConnectivityInfoBar.Severity = severity;
		ConnectivityInfoBar.Title = message;
		ConnectivityInfoBar.Message = string.Empty;
		ConnectivityInfoBar.IsOpen = true;
	}

	private void SetConnectionTestBusy(bool isBusy)
	{
		TestConnectionButton.IsEnabled = !isBusy;
		SaveSettingsButton.IsEnabled = !isBusy;
		SettingsButton.IsEnabled = !isBusy;
	}

	private static string GetComboValue(ComboBox comboBox, string fallback)
	{
		return comboBox.SelectedItem?.ToString() ?? fallback;
	}

	private static void SelectComboValue(ComboBox comboBox, string value)
	{
		for (int i = 0; i < comboBox.Items.Count; i++)
		{
			if (string.Equals(comboBox.Items[i]?.ToString(), value, StringComparison.OrdinalIgnoreCase))
			{
				comboBox.SelectedIndex = i;
				return;
			}
		}
		comboBox.SelectedIndex = 0;
	}

	private static void InitializePicker(object picker)
	{
		nint windowHandle = WindowNative.GetWindowHandle(App.MainWindow);
		InitializeWithWindow.Initialize(picker, windowHandle);
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2605")]
	[DebuggerNonUserCode]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("ms-appx:///Views/MainPage.xaml");
			Application.LoadComponent(this, resourceLocator, ComponentResourceLocation.Application);
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2605")]
	[DebuggerNonUserCode]
	public void Connect(int connectionId, object target)
	{
		switch (connectionId)
		{
		case 2:
			ImageViewer = target.As<Grid>();
			ImageViewer.PointerCanceled += OnImageViewerPointerReleased;
			ImageViewer.PointerEntered += OnImageViewerPointerEntered;
			ImageViewer.PointerExited += OnImageViewerPointerExited;
			ImageViewer.PointerMoved += OnImageViewerPointerMoved;
			ImageViewer.PointerPressed += OnImageViewerPointerPressed;
			ImageViewer.PointerReleased += OnImageViewerPointerReleased;
			ImageViewer.PointerWheelChanged += OnImageViewerPointerWheelChanged;
			break;
		case 3:
			ImageScrollViewer = target.As<ScrollViewer>();
			break;
		case 4:
			ImageToolbar = target.As<Border>();
			break;
		case 5:
			FitImageButton = target.As<AppBarButton>();
			FitImageButton.Click += OnFitImageClicked;
			break;
		case 6:
			ActualSizeButton = target.As<AppBarButton>();
			ActualSizeButton.Click += OnActualSizeClicked;
			break;
		case 7:
			ZoomOutButton = target.As<AppBarButton>();
			ZoomOutButton.Click += OnZoomOutClicked;
			break;
		case 8:
			ZoomInButton = target.As<AppBarButton>();
			ZoomInButton.Click += OnZoomInClicked;
			break;
		case 9:
			OpenFolderButton = target.As<AppBarButton>();
			OpenFolderButton.Click += OnOpenFolderClicked;
			break;
		case 10:
			ExportButton = target.As<AppBarButton>();
			ExportButton.Click += OnExportClicked;
			break;
		case 11:
			PreviewImage = target.As<Image>();
			break;
		case 12:
			StatusInfoBar = target.As<InfoBar>();
			break;
		case 13:
			ShortcutInfoBar = target.As<InfoBar>();
			break;
		case 14:
			HistoryListView = target.As<ListView>();
			HistoryListView.SelectionChanged += OnHistorySelectionChanged;
			break;
		case 15:
			SettingsDialog = target.As<ContentDialog>();
			break;
		case 16:
			BaseUrlTextBox = target.As<TextBox>();
			break;
		case 17:
			ApiKeyPasswordBox = target.As<PasswordBox>();
			break;
		case 18:
			ConnectivityInfoBar = target.As<InfoBar>();
			break;
		case 19:
			TestConnectionButton = target.As<Button>();
			TestConnectionButton.Click += OnTestConnectionClicked;
			break;
		case 20:
			SaveSettingsButton = target.As<Button>();
			SaveSettingsButton.Click += OnSaveSettingsClicked;
			break;
		case 23:
			target.As<Button>().Click += OnEditHistoryClicked;
			break;
		case 24:
			target.As<Button>().Click += OnDeleteHistoryClicked;
			break;
		case 29:
			target.As<Button>().Click += OnCreateDesktopShortcutClicked;
			break;
		case 30:
			PromptTextBox = target.As<TextBox>();
			break;
		case 31:
			SendButton = target.As<Button>();
			SendButton.Click += OnSendClicked;
			break;
		case 32:
			CancelButton = target.As<Button>();
			CancelButton.Click += OnCancelClicked;
			break;
		case 33:
			SizeComboBox = target.As<ComboBox>();
			break;
		case 34:
			QualityComboBox = target.As<ComboBox>();
			break;
		case 35:
			OutputFormatComboBox = target.As<ComboBox>();
			break;
		case 36:
			BuyApiButton = target.As<Button>();
			BuyApiButton.Click += OnBuyApiClicked;
			break;
		case 37:
			RedeemApiButton = target.As<Button>();
			RedeemApiButton.Click += OnRedeemApiClicked;
			break;
		case 38:
			SettingsButton = target.As<Button>();
			SettingsButton.Click += OnSettingsClicked;
			break;
		}
		_contentLoaded = true;
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2605")]
	[DebuggerNonUserCode]
	public IComponentConnector GetBindingConnector(int connectionId, object target)
	{
		IComponentConnector result = null;
		if (connectionId == 22)
		{
			Grid grid = (Grid)target;
			MainPage_obj22_Bindings mainPage_obj22_Bindings = new MainPage_obj22_Bindings();
			result = mainPage_obj22_Bindings;
			mainPage_obj22_Bindings.SetDataRoot(grid.DataContext);
			mainPage_obj22_Bindings.SetConverterLookupRoot(this);
			grid.DataContextChanged += mainPage_obj22_Bindings.DataContextChangedHandler;
			DataTemplate.SetExtensionInstance(grid, mainPage_obj22_Bindings);
			XamlBindingHelper.SetDataTemplateComponent(grid, mainPage_obj22_Bindings);
		}
		return result;
	}
}
