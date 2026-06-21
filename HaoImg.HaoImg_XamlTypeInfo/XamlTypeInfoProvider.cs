using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using HaoImg.Converters;
using HaoImg.Views;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Markup;
using Microsoft.UI.Xaml.XamlTypeInfo;

namespace HaoImg.HaoImg_XamlTypeInfo;

[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2605")]
[DebuggerNonUserCode]
internal class XamlTypeInfoProvider
{
	private Dictionary<string, IXamlType> _xamlTypeCacheByName = new Dictionary<string, IXamlType>();

	private Dictionary<Type, IXamlType> _xamlTypeCacheByType = new Dictionary<Type, IXamlType>();

	private Dictionary<string, IXamlMember> _xamlMembers = new Dictionary<string, IXamlMember>();

	private string[] _typeNameTable;

	private Type[] _typeTable;

	private List<IXamlMetadataProvider> _otherProviders;

	private List<IXamlMetadataProvider> OtherProviders
	{
		get
		{
			if (_otherProviders == null)
			{
				List<IXamlMetadataProvider> list = new List<IXamlMetadataProvider>();
				IXamlMetadataProvider item = new XamlControlsXamlMetaDataProvider();
				list.Add(item);
				_otherProviders = list;
			}
			return _otherProviders;
		}
	}

	public IXamlType GetXamlTypeByType(Type type)
	{
		IXamlType value;
		lock (_xamlTypeCacheByType)
		{
			if (_xamlTypeCacheByType.TryGetValue(type, out value))
			{
				return value;
			}
			int num = LookupTypeIndexByType(type);
			if (num != -1)
			{
				value = CreateXamlType(num);
			}
			XamlUserType xamlUserType = value as XamlUserType;
			if (value == null || (xamlUserType != null && xamlUserType.IsReturnTypeStub && !xamlUserType.IsLocalType))
			{
				IXamlType xamlType = CheckOtherMetadataProvidersForType(type);
				if (xamlType != null && (xamlType.IsConstructible || value == null))
				{
					value = xamlType;
				}
			}
			if (value != null)
			{
				_xamlTypeCacheByName.Add(value.FullName, value);
				_xamlTypeCacheByType.Add(value.UnderlyingType, value);
			}
		}
		return value;
	}

	public IXamlType GetXamlTypeByName(string typeName)
	{
		if (string.IsNullOrEmpty(typeName))
		{
			return null;
		}
		IXamlType value;
		lock (_xamlTypeCacheByType)
		{
			if (_xamlTypeCacheByName.TryGetValue(typeName, out value))
			{
				return value;
			}
			int num = LookupTypeIndexByName(typeName);
			if (num != -1)
			{
				value = CreateXamlType(num);
			}
			XamlUserType xamlUserType = value as XamlUserType;
			if (value == null || (xamlUserType != null && xamlUserType.IsReturnTypeStub && !xamlUserType.IsLocalType))
			{
				IXamlType xamlType = CheckOtherMetadataProvidersForName(typeName);
				if (xamlType != null && (xamlType.IsConstructible || value == null))
				{
					value = xamlType;
				}
			}
			if (value != null)
			{
				_xamlTypeCacheByName.Add(value.FullName, value);
				_xamlTypeCacheByType.Add(value.UnderlyingType, value);
			}
		}
		return value;
	}

	public IXamlMember GetMemberByLongName(string longMemberName)
	{
		if (string.IsNullOrEmpty(longMemberName))
		{
			return null;
		}
		IXamlMember value;
		lock (_xamlMembers)
		{
			if (_xamlMembers.TryGetValue(longMemberName, out value))
			{
				return value;
			}
			value = CreateXamlMember(longMemberName);
			if (value != null)
			{
				_xamlMembers.Add(longMemberName, value);
			}
		}
		return value;
	}

	private void InitTypeTables()
	{
		_typeNameTable = new string[27];
		_typeNameTable[0] = "Microsoft.UI.Xaml.Controls.XamlControlsResources";
		_typeNameTable[1] = "Microsoft.UI.Xaml.ResourceDictionary";
		_typeNameTable[2] = "Object";
		_typeNameTable[3] = "Boolean";
		_typeNameTable[4] = "Microsoft.UI.Xaml.Thickness";
		_typeNameTable[5] = "System.ValueType";
		_typeNameTable[6] = "Double";
		_typeNameTable[7] = "Microsoft.UI.Xaml.CornerRadius";
		_typeNameTable[8] = "HaoImg.Converters.ImagePathToBitmapImageConverter";
		_typeNameTable[9] = "Microsoft.UI.Xaml.Controls.InfoBar";
		_typeNameTable[10] = "Microsoft.UI.Xaml.Controls.Control";
		_typeNameTable[11] = "String";
		_typeNameTable[12] = "Microsoft.UI.Xaml.Controls.InfoBarSeverity";
		_typeNameTable[13] = "System.Enum";
		_typeNameTable[14] = "Microsoft.UI.Xaml.Controls.Primitives.ButtonBase";
		_typeNameTable[15] = "System.Windows.Input.ICommand";
		_typeNameTable[16] = "Microsoft.UI.Xaml.Style";
		_typeNameTable[17] = "Microsoft.UI.Xaml.DataTemplate";
		_typeNameTable[18] = "Microsoft.UI.Xaml.Controls.IconSource";
		_typeNameTable[19] = "Microsoft.UI.Xaml.Controls.InfoBarTemplateSettings";
		_typeNameTable[20] = "Microsoft.UI.Xaml.DependencyObject";
		_typeNameTable[21] = "HaoImg.Views.MainPage";
		_typeNameTable[22] = "Microsoft.UI.Xaml.Controls.Page";
		_typeNameTable[23] = "Microsoft.UI.Xaml.Controls.UserControl";
		_typeNameTable[24] = "Microsoft.UI.Xaml.Controls.TreeViewNode";
		_typeNameTable[25] = "System.Collections.Generic.IList`1<Microsoft.UI.Xaml.Controls.TreeViewNode>";
		_typeNameTable[26] = "Int32";
		_typeTable = new Type[27];
		_typeTable[0] = typeof(XamlControlsResources);
		_typeTable[1] = typeof(ResourceDictionary);
		_typeTable[2] = typeof(object);
		_typeTable[3] = typeof(bool);
		_typeTable[4] = typeof(Thickness);
		_typeTable[5] = typeof(ValueType);
		_typeTable[6] = typeof(double);
		_typeTable[7] = typeof(CornerRadius);
		_typeTable[8] = typeof(ImagePathToBitmapImageConverter);
		_typeTable[9] = typeof(InfoBar);
		_typeTable[10] = typeof(Control);
		_typeTable[11] = typeof(string);
		_typeTable[12] = typeof(InfoBarSeverity);
		_typeTable[13] = typeof(Enum);
		_typeTable[14] = typeof(ButtonBase);
		_typeTable[15] = typeof(ICommand);
		_typeTable[16] = typeof(Style);
		_typeTable[17] = typeof(DataTemplate);
		_typeTable[18] = typeof(IconSource);
		_typeTable[19] = typeof(InfoBarTemplateSettings);
		_typeTable[20] = typeof(DependencyObject);
		_typeTable[21] = typeof(MainPage);
		_typeTable[22] = typeof(Page);
		_typeTable[23] = typeof(UserControl);
		_typeTable[24] = typeof(TreeViewNode);
		_typeTable[25] = typeof(IList<TreeViewNode>);
		_typeTable[26] = typeof(int);
	}

	private int LookupTypeIndexByName(string typeName)
	{
		if (_typeNameTable == null)
		{
			InitTypeTables();
		}
		for (int i = 0; i < _typeNameTable.Length; i++)
		{
			if (string.CompareOrdinal(_typeNameTable[i], typeName) == 0)
			{
				return i;
			}
		}
		return -1;
	}

	private int LookupTypeIndexByType(Type type)
	{
		if (_typeTable == null)
		{
			InitTypeTables();
		}
		for (int i = 0; i < _typeTable.Length; i++)
		{
			if (type == _typeTable[i])
			{
				return i;
			}
		}
		return -1;
	}

	private object Activate_0_XamlControlsResources()
	{
		return new XamlControlsResources();
	}

	private object Activate_8_ImagePathToBitmapImageConverter()
	{
		return new ImagePathToBitmapImageConverter();
	}

	private object Activate_9_InfoBar()
	{
		return new InfoBar();
	}

	private object Activate_19_InfoBarTemplateSettings()
	{
		return new InfoBarTemplateSettings();
	}

	private object Activate_21_MainPage()
	{
		return new MainPage();
	}

	private object Activate_24_TreeViewNode()
	{
		return new TreeViewNode();
	}

	private void StaticInitializer_0_XamlControlsResources()
	{
		RuntimeHelpers.RunClassConstructor(typeof(XamlControlsResources).TypeHandle);
	}

	private void StaticInitializer_4_Thickness()
	{
		RuntimeHelpers.RunClassConstructor(typeof(Thickness).TypeHandle);
	}

	private void StaticInitializer_5_ValueType()
	{
		RuntimeHelpers.RunClassConstructor(typeof(ValueType).TypeHandle);
	}

	private void StaticInitializer_7_CornerRadius()
	{
		RuntimeHelpers.RunClassConstructor(typeof(CornerRadius).TypeHandle);
	}

	private void StaticInitializer_8_ImagePathToBitmapImageConverter()
	{
		RuntimeHelpers.RunClassConstructor(typeof(ImagePathToBitmapImageConverter).TypeHandle);
	}

	private void StaticInitializer_9_InfoBar()
	{
		RuntimeHelpers.RunClassConstructor(typeof(InfoBar).TypeHandle);
	}

	private void StaticInitializer_12_InfoBarSeverity()
	{
		RuntimeHelpers.RunClassConstructor(typeof(InfoBarSeverity).TypeHandle);
	}

	private void StaticInitializer_13_Enum()
	{
		RuntimeHelpers.RunClassConstructor(typeof(Enum).TypeHandle);
	}

	private void StaticInitializer_15_ICommand()
	{
		RuntimeHelpers.RunClassConstructor(typeof(ICommand).TypeHandle);
	}

	private void StaticInitializer_19_InfoBarTemplateSettings()
	{
		RuntimeHelpers.RunClassConstructor(typeof(InfoBarTemplateSettings).TypeHandle);
	}

	private void StaticInitializer_21_MainPage()
	{
		RuntimeHelpers.RunClassConstructor(typeof(MainPage).TypeHandle);
	}

	private void StaticInitializer_24_TreeViewNode()
	{
		RuntimeHelpers.RunClassConstructor(typeof(TreeViewNode).TypeHandle);
	}

	private void StaticInitializer_25_IList()
	{
		RuntimeHelpers.RunClassConstructor(typeof(IList<TreeViewNode>).TypeHandle);
	}

	private void MapAdd_0_XamlControlsResources(object instance, object key, object item)
	{
		((IDictionary<object, object>)instance).Add(key, item);
	}

	private void VectorAdd_25_IList(object instance, object item)
	{
		ICollection<TreeViewNode> obj = (ICollection<TreeViewNode>)instance;
		TreeViewNode item2 = (TreeViewNode)item;
		obj.Add(item2);
	}

	private IXamlType CreateXamlType(int typeIndex)
	{
		XamlSystemBaseType result = null;
		string fullName = _typeNameTable[typeIndex];
		Type type = _typeTable[typeIndex];
		switch (typeIndex)
		{
		case 0:
		{
			XamlUserType xamlUserType11 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.ResourceDictionary"));
			xamlUserType11.Activator = Activate_0_XamlControlsResources;
			xamlUserType11.StaticInitializer = StaticInitializer_0_XamlControlsResources;
			xamlUserType11.DictionaryAdd = MapAdd_0_XamlControlsResources;
			xamlUserType11.AddMemberName("UseCompactResources");
			result = xamlUserType11;
			break;
		}
		case 1:
			result = new XamlSystemBaseType(fullName, type);
			break;
		case 2:
			result = new XamlSystemBaseType(fullName, type);
			break;
		case 3:
			result = new XamlSystemBaseType(fullName, type);
			break;
		case 4:
		{
			XamlUserType xamlUserType10 = new XamlUserType(this, fullName, type, GetXamlTypeByName("System.ValueType"));
			xamlUserType10.StaticInitializer = StaticInitializer_4_Thickness;
			xamlUserType10.AddMemberName("Left");
			xamlUserType10.AddMemberName("Top");
			xamlUserType10.AddMemberName("Right");
			xamlUserType10.AddMemberName("Bottom");
			result = xamlUserType10;
			break;
		}
		case 5:
			result = new XamlUserType(this, fullName, type, GetXamlTypeByName("Object"))
			{
				StaticInitializer = StaticInitializer_5_ValueType
			};
			break;
		case 6:
			result = new XamlSystemBaseType(fullName, type);
			break;
		case 7:
		{
			XamlUserType xamlUserType9 = new XamlUserType(this, fullName, type, GetXamlTypeByName("System.ValueType"));
			xamlUserType9.StaticInitializer = StaticInitializer_7_CornerRadius;
			xamlUserType9.AddMemberName("TopLeft");
			xamlUserType9.AddMemberName("TopRight");
			xamlUserType9.AddMemberName("BottomRight");
			xamlUserType9.AddMemberName("BottomLeft");
			result = xamlUserType9;
			break;
		}
		case 8:
		{
			XamlUserType xamlUserType8 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Object"));
			xamlUserType8.Activator = Activate_8_ImagePathToBitmapImageConverter;
			xamlUserType8.StaticInitializer = StaticInitializer_8_ImagePathToBitmapImageConverter;
			xamlUserType8.SetIsLocalType();
			result = xamlUserType8;
			break;
		}
		case 9:
		{
			XamlUserType xamlUserType7 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Controls.Control"));
			xamlUserType7.Activator = Activate_9_InfoBar;
			xamlUserType7.StaticInitializer = StaticInitializer_9_InfoBar;
			xamlUserType7.SetContentPropertyName("Microsoft.UI.Xaml.Controls.InfoBar.Content");
			xamlUserType7.AddMemberName("Content");
			xamlUserType7.AddMemberName("IsClosable");
			xamlUserType7.AddMemberName("IsOpen");
			xamlUserType7.AddMemberName("Message");
			xamlUserType7.AddMemberName("Severity");
			xamlUserType7.AddMemberName("Title");
			xamlUserType7.AddMemberName("ActionButton");
			xamlUserType7.AddMemberName("CloseButtonCommand");
			xamlUserType7.AddMemberName("CloseButtonCommandParameter");
			xamlUserType7.AddMemberName("CloseButtonStyle");
			xamlUserType7.AddMemberName("ContentTemplate");
			xamlUserType7.AddMemberName("IconSource");
			xamlUserType7.AddMemberName("IsIconVisible");
			xamlUserType7.AddMemberName("TemplateSettings");
			result = xamlUserType7;
			break;
		}
		case 10:
			result = new XamlSystemBaseType(fullName, type);
			break;
		case 11:
			result = new XamlSystemBaseType(fullName, type);
			break;
		case 12:
		{
			XamlUserType xamlUserType6 = new XamlUserType(this, fullName, type, GetXamlTypeByName("System.Enum"));
			xamlUserType6.StaticInitializer = StaticInitializer_12_InfoBarSeverity;
			xamlUserType6.AddEnumValue("Informational", InfoBarSeverity.Informational);
			xamlUserType6.AddEnumValue("Success", InfoBarSeverity.Success);
			xamlUserType6.AddEnumValue("Warning", InfoBarSeverity.Warning);
			xamlUserType6.AddEnumValue("Error", InfoBarSeverity.Error);
			result = xamlUserType6;
			break;
		}
		case 13:
			result = new XamlUserType(this, fullName, type, GetXamlTypeByName("System.ValueType"))
			{
				StaticInitializer = StaticInitializer_13_Enum
			};
			break;
		case 14:
			result = new XamlSystemBaseType(fullName, type);
			break;
		case 15:
		{
			XamlUserType xamlUserType5 = new XamlUserType(this, fullName, type, null);
			xamlUserType5.StaticInitializer = StaticInitializer_15_ICommand;
			xamlUserType5.SetIsReturnTypeStub();
			result = xamlUserType5;
			break;
		}
		case 16:
			result = new XamlSystemBaseType(fullName, type);
			break;
		case 17:
			result = new XamlSystemBaseType(fullName, type);
			break;
		case 18:
			result = new XamlSystemBaseType(fullName, type);
			break;
		case 19:
		{
			XamlUserType xamlUserType4 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.DependencyObject"));
			xamlUserType4.StaticInitializer = StaticInitializer_19_InfoBarTemplateSettings;
			xamlUserType4.SetIsReturnTypeStub();
			result = xamlUserType4;
			break;
		}
		case 20:
			result = new XamlSystemBaseType(fullName, type);
			break;
		case 21:
		{
			XamlUserType xamlUserType3 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Controls.Page"));
			xamlUserType3.Activator = Activate_21_MainPage;
			xamlUserType3.StaticInitializer = StaticInitializer_21_MainPage;
			xamlUserType3.SetIsLocalType();
			result = xamlUserType3;
			break;
		}
		case 22:
			result = new XamlSystemBaseType(fullName, type);
			break;
		case 23:
			result = new XamlSystemBaseType(fullName, type);
			break;
		case 24:
		{
			XamlUserType xamlUserType2 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.DependencyObject"));
			xamlUserType2.Activator = Activate_24_TreeViewNode;
			xamlUserType2.StaticInitializer = StaticInitializer_24_TreeViewNode;
			xamlUserType2.AddMemberName("Children");
			xamlUserType2.AddMemberName("Content");
			xamlUserType2.AddMemberName("Depth");
			xamlUserType2.AddMemberName("HasChildren");
			xamlUserType2.AddMemberName("HasUnrealizedChildren");
			xamlUserType2.AddMemberName("IsExpanded");
			xamlUserType2.AddMemberName("Parent");
			xamlUserType2.SetIsBindable();
			result = xamlUserType2;
			break;
		}
		case 25:
		{
			XamlUserType xamlUserType = new XamlUserType(this, fullName, type, null);
			xamlUserType.StaticInitializer = StaticInitializer_25_IList;
			xamlUserType.CollectionAdd = VectorAdd_25_IList;
			xamlUserType.SetIsReturnTypeStub();
			result = xamlUserType;
			break;
		}
		case 26:
			result = new XamlSystemBaseType(fullName, type);
			break;
		}
		return result;
	}

	private IXamlType CheckOtherMetadataProvidersForName(string typeName)
	{
		IXamlType xamlType = null;
		IXamlType result = null;
		foreach (IXamlMetadataProvider otherProvider in OtherProviders)
		{
			xamlType = otherProvider.GetXamlType(typeName);
			if (xamlType != null)
			{
				if (xamlType.IsConstructible)
				{
					return xamlType;
				}
				result = xamlType;
			}
		}
		return result;
	}

	private IXamlType CheckOtherMetadataProvidersForType(Type type)
	{
		IXamlType xamlType = null;
		IXamlType result = null;
		foreach (IXamlMetadataProvider otherProvider in OtherProviders)
		{
			xamlType = otherProvider.GetXamlType(type);
			if (xamlType != null)
			{
				if (xamlType.IsConstructible)
				{
					return xamlType;
				}
				result = xamlType;
			}
		}
		return result;
	}

	private object get_0_XamlControlsResources_UseCompactResources(object instance)
	{
		return ((XamlControlsResources)instance).UseCompactResources;
	}

	private void set_0_XamlControlsResources_UseCompactResources(object instance, object Value)
	{
		((XamlControlsResources)instance).UseCompactResources = (bool)Value;
	}

	private object get_1_Thickness_Left(object instance)
	{
		return ((Thickness)instance).Left;
	}

	private void set_1_Thickness_Left(object instance, object Value)
	{
		Thickness thickness = (Thickness)instance;
		thickness.Left = (double)Value;
	}

	private object get_2_Thickness_Top(object instance)
	{
		return ((Thickness)instance).Top;
	}

	private void set_2_Thickness_Top(object instance, object Value)
	{
		Thickness thickness = (Thickness)instance;
		thickness.Top = (double)Value;
	}

	private object get_3_Thickness_Right(object instance)
	{
		return ((Thickness)instance).Right;
	}

	private void set_3_Thickness_Right(object instance, object Value)
	{
		Thickness thickness = (Thickness)instance;
		thickness.Right = (double)Value;
	}

	private object get_4_Thickness_Bottom(object instance)
	{
		return ((Thickness)instance).Bottom;
	}

	private void set_4_Thickness_Bottom(object instance, object Value)
	{
		Thickness thickness = (Thickness)instance;
		thickness.Bottom = (double)Value;
	}

	private object get_5_CornerRadius_TopLeft(object instance)
	{
		return ((CornerRadius)instance).TopLeft;
	}

	private void set_5_CornerRadius_TopLeft(object instance, object Value)
	{
		CornerRadius cornerRadius = (CornerRadius)instance;
		cornerRadius.TopLeft = (double)Value;
	}

	private object get_6_CornerRadius_TopRight(object instance)
	{
		return ((CornerRadius)instance).TopRight;
	}

	private void set_6_CornerRadius_TopRight(object instance, object Value)
	{
		CornerRadius cornerRadius = (CornerRadius)instance;
		cornerRadius.TopRight = (double)Value;
	}

	private object get_7_CornerRadius_BottomRight(object instance)
	{
		return ((CornerRadius)instance).BottomRight;
	}

	private void set_7_CornerRadius_BottomRight(object instance, object Value)
	{
		CornerRadius cornerRadius = (CornerRadius)instance;
		cornerRadius.BottomRight = (double)Value;
	}

	private object get_8_CornerRadius_BottomLeft(object instance)
	{
		return ((CornerRadius)instance).BottomLeft;
	}

	private void set_8_CornerRadius_BottomLeft(object instance, object Value)
	{
		CornerRadius cornerRadius = (CornerRadius)instance;
		cornerRadius.BottomLeft = (double)Value;
	}

	private object get_9_InfoBar_Content(object instance)
	{
		return ((InfoBar)instance).Content;
	}

	private void set_9_InfoBar_Content(object instance, object Value)
	{
		((InfoBar)instance).Content = Value;
	}

	private object get_10_InfoBar_IsClosable(object instance)
	{
		return ((InfoBar)instance).IsClosable;
	}

	private void set_10_InfoBar_IsClosable(object instance, object Value)
	{
		((InfoBar)instance).IsClosable = (bool)Value;
	}

	private object get_11_InfoBar_IsOpen(object instance)
	{
		return ((InfoBar)instance).IsOpen;
	}

	private void set_11_InfoBar_IsOpen(object instance, object Value)
	{
		((InfoBar)instance).IsOpen = (bool)Value;
	}

	private object get_12_InfoBar_Message(object instance)
	{
		return ((InfoBar)instance).Message;
	}

	private void set_12_InfoBar_Message(object instance, object Value)
	{
		((InfoBar)instance).Message = (string)Value;
	}

	private object get_13_InfoBar_Severity(object instance)
	{
		return ((InfoBar)instance).Severity;
	}

	private void set_13_InfoBar_Severity(object instance, object Value)
	{
		((InfoBar)instance).Severity = (InfoBarSeverity)Value;
	}

	private object get_14_InfoBar_Title(object instance)
	{
		return ((InfoBar)instance).Title;
	}

	private void set_14_InfoBar_Title(object instance, object Value)
	{
		((InfoBar)instance).Title = (string)Value;
	}

	private object get_15_InfoBar_ActionButton(object instance)
	{
		return ((InfoBar)instance).ActionButton;
	}

	private void set_15_InfoBar_ActionButton(object instance, object Value)
	{
		((InfoBar)instance).ActionButton = (ButtonBase)Value;
	}

	private object get_16_InfoBar_CloseButtonCommand(object instance)
	{
		return ((InfoBar)instance).CloseButtonCommand;
	}

	private void set_16_InfoBar_CloseButtonCommand(object instance, object Value)
	{
		((InfoBar)instance).CloseButtonCommand = (ICommand)Value;
	}

	private object get_17_InfoBar_CloseButtonCommandParameter(object instance)
	{
		return ((InfoBar)instance).CloseButtonCommandParameter;
	}

	private void set_17_InfoBar_CloseButtonCommandParameter(object instance, object Value)
	{
		((InfoBar)instance).CloseButtonCommandParameter = Value;
	}

	private object get_18_InfoBar_CloseButtonStyle(object instance)
	{
		return ((InfoBar)instance).CloseButtonStyle;
	}

	private void set_18_InfoBar_CloseButtonStyle(object instance, object Value)
	{
		((InfoBar)instance).CloseButtonStyle = (Style)Value;
	}

	private object get_19_InfoBar_ContentTemplate(object instance)
	{
		return ((InfoBar)instance).ContentTemplate;
	}

	private void set_19_InfoBar_ContentTemplate(object instance, object Value)
	{
		((InfoBar)instance).ContentTemplate = (DataTemplate)Value;
	}

	private object get_20_InfoBar_IconSource(object instance)
	{
		return ((InfoBar)instance).IconSource;
	}

	private void set_20_InfoBar_IconSource(object instance, object Value)
	{
		((InfoBar)instance).IconSource = (IconSource)Value;
	}

	private object get_21_InfoBar_IsIconVisible(object instance)
	{
		return ((InfoBar)instance).IsIconVisible;
	}

	private void set_21_InfoBar_IsIconVisible(object instance, object Value)
	{
		((InfoBar)instance).IsIconVisible = (bool)Value;
	}

	private object get_22_InfoBar_TemplateSettings(object instance)
	{
		return ((InfoBar)instance).TemplateSettings;
	}

	private object get_23_TreeViewNode_Children(object instance)
	{
		return ((TreeViewNode)instance).Children;
	}

	private object get_24_TreeViewNode_Content(object instance)
	{
		return ((TreeViewNode)instance).Content;
	}

	private void set_24_TreeViewNode_Content(object instance, object Value)
	{
		((TreeViewNode)instance).Content = Value;
	}

	private object get_25_TreeViewNode_Depth(object instance)
	{
		return ((TreeViewNode)instance).Depth;
	}

	private object get_26_TreeViewNode_HasChildren(object instance)
	{
		return ((TreeViewNode)instance).HasChildren;
	}

	private object get_27_TreeViewNode_HasUnrealizedChildren(object instance)
	{
		return ((TreeViewNode)instance).HasUnrealizedChildren;
	}

	private void set_27_TreeViewNode_HasUnrealizedChildren(object instance, object Value)
	{
		((TreeViewNode)instance).HasUnrealizedChildren = (bool)Value;
	}

	private object get_28_TreeViewNode_IsExpanded(object instance)
	{
		return ((TreeViewNode)instance).IsExpanded;
	}

	private void set_28_TreeViewNode_IsExpanded(object instance, object Value)
	{
		((TreeViewNode)instance).IsExpanded = (bool)Value;
	}

	private object get_29_TreeViewNode_Parent(object instance)
	{
		return ((TreeViewNode)instance).Parent;
	}

	private IXamlMember CreateXamlMember(string longMemberName)
	{
		XamlMember xamlMember = null;
		switch (longMemberName)
		{
		case "Microsoft.UI.Xaml.Controls.XamlControlsResources.UseCompactResources":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.XamlControlsResources");
			xamlMember = new XamlMember(this, "UseCompactResources", "Boolean");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_0_XamlControlsResources_UseCompactResources;
			xamlMember.Setter = set_0_XamlControlsResources_UseCompactResources;
			break;
		case "Microsoft.UI.Xaml.Thickness.Left":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Thickness");
			xamlMember = new XamlMember(this, "Left", "Double");
			xamlMember.Getter = get_1_Thickness_Left;
			xamlMember.Setter = set_1_Thickness_Left;
			break;
		case "Microsoft.UI.Xaml.Thickness.Top":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Thickness");
			xamlMember = new XamlMember(this, "Top", "Double");
			xamlMember.Getter = get_2_Thickness_Top;
			xamlMember.Setter = set_2_Thickness_Top;
			break;
		case "Microsoft.UI.Xaml.Thickness.Right":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Thickness");
			xamlMember = new XamlMember(this, "Right", "Double");
			xamlMember.Getter = get_3_Thickness_Right;
			xamlMember.Setter = set_3_Thickness_Right;
			break;
		case "Microsoft.UI.Xaml.Thickness.Bottom":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Thickness");
			xamlMember = new XamlMember(this, "Bottom", "Double");
			xamlMember.Getter = get_4_Thickness_Bottom;
			xamlMember.Setter = set_4_Thickness_Bottom;
			break;
		case "Microsoft.UI.Xaml.CornerRadius.TopLeft":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.CornerRadius");
			xamlMember = new XamlMember(this, "TopLeft", "Double");
			xamlMember.Getter = get_5_CornerRadius_TopLeft;
			xamlMember.Setter = set_5_CornerRadius_TopLeft;
			break;
		case "Microsoft.UI.Xaml.CornerRadius.TopRight":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.CornerRadius");
			xamlMember = new XamlMember(this, "TopRight", "Double");
			xamlMember.Getter = get_6_CornerRadius_TopRight;
			xamlMember.Setter = set_6_CornerRadius_TopRight;
			break;
		case "Microsoft.UI.Xaml.CornerRadius.BottomRight":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.CornerRadius");
			xamlMember = new XamlMember(this, "BottomRight", "Double");
			xamlMember.Getter = get_7_CornerRadius_BottomRight;
			xamlMember.Setter = set_7_CornerRadius_BottomRight;
			break;
		case "Microsoft.UI.Xaml.CornerRadius.BottomLeft":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.CornerRadius");
			xamlMember = new XamlMember(this, "BottomLeft", "Double");
			xamlMember.Getter = get_8_CornerRadius_BottomLeft;
			xamlMember.Setter = set_8_CornerRadius_BottomLeft;
			break;
		case "Microsoft.UI.Xaml.Controls.InfoBar.Content":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.InfoBar");
			xamlMember = new XamlMember(this, "Content", "Object");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_9_InfoBar_Content;
			xamlMember.Setter = set_9_InfoBar_Content;
			break;
		case "Microsoft.UI.Xaml.Controls.InfoBar.IsClosable":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.InfoBar");
			xamlMember = new XamlMember(this, "IsClosable", "Boolean");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_10_InfoBar_IsClosable;
			xamlMember.Setter = set_10_InfoBar_IsClosable;
			break;
		case "Microsoft.UI.Xaml.Controls.InfoBar.IsOpen":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.InfoBar");
			xamlMember = new XamlMember(this, "IsOpen", "Boolean");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_11_InfoBar_IsOpen;
			xamlMember.Setter = set_11_InfoBar_IsOpen;
			break;
		case "Microsoft.UI.Xaml.Controls.InfoBar.Message":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.InfoBar");
			xamlMember = new XamlMember(this, "Message", "String");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_12_InfoBar_Message;
			xamlMember.Setter = set_12_InfoBar_Message;
			break;
		case "Microsoft.UI.Xaml.Controls.InfoBar.Severity":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.InfoBar");
			xamlMember = new XamlMember(this, "Severity", "Microsoft.UI.Xaml.Controls.InfoBarSeverity");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_13_InfoBar_Severity;
			xamlMember.Setter = set_13_InfoBar_Severity;
			break;
		case "Microsoft.UI.Xaml.Controls.InfoBar.Title":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.InfoBar");
			xamlMember = new XamlMember(this, "Title", "String");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_14_InfoBar_Title;
			xamlMember.Setter = set_14_InfoBar_Title;
			break;
		case "Microsoft.UI.Xaml.Controls.InfoBar.ActionButton":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.InfoBar");
			xamlMember = new XamlMember(this, "ActionButton", "Microsoft.UI.Xaml.Controls.Primitives.ButtonBase");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_15_InfoBar_ActionButton;
			xamlMember.Setter = set_15_InfoBar_ActionButton;
			break;
		case "Microsoft.UI.Xaml.Controls.InfoBar.CloseButtonCommand":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.InfoBar");
			xamlMember = new XamlMember(this, "CloseButtonCommand", "System.Windows.Input.ICommand");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_16_InfoBar_CloseButtonCommand;
			xamlMember.Setter = set_16_InfoBar_CloseButtonCommand;
			break;
		case "Microsoft.UI.Xaml.Controls.InfoBar.CloseButtonCommandParameter":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.InfoBar");
			xamlMember = new XamlMember(this, "CloseButtonCommandParameter", "Object");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_17_InfoBar_CloseButtonCommandParameter;
			xamlMember.Setter = set_17_InfoBar_CloseButtonCommandParameter;
			break;
		case "Microsoft.UI.Xaml.Controls.InfoBar.CloseButtonStyle":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.InfoBar");
			xamlMember = new XamlMember(this, "CloseButtonStyle", "Microsoft.UI.Xaml.Style");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_18_InfoBar_CloseButtonStyle;
			xamlMember.Setter = set_18_InfoBar_CloseButtonStyle;
			break;
		case "Microsoft.UI.Xaml.Controls.InfoBar.ContentTemplate":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.InfoBar");
			xamlMember = new XamlMember(this, "ContentTemplate", "Microsoft.UI.Xaml.DataTemplate");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_19_InfoBar_ContentTemplate;
			xamlMember.Setter = set_19_InfoBar_ContentTemplate;
			break;
		case "Microsoft.UI.Xaml.Controls.InfoBar.IconSource":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.InfoBar");
			xamlMember = new XamlMember(this, "IconSource", "Microsoft.UI.Xaml.Controls.IconSource");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_20_InfoBar_IconSource;
			xamlMember.Setter = set_20_InfoBar_IconSource;
			break;
		case "Microsoft.UI.Xaml.Controls.InfoBar.IsIconVisible":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.InfoBar");
			xamlMember = new XamlMember(this, "IsIconVisible", "Boolean");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_21_InfoBar_IsIconVisible;
			xamlMember.Setter = set_21_InfoBar_IsIconVisible;
			break;
		case "Microsoft.UI.Xaml.Controls.InfoBar.TemplateSettings":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.InfoBar");
			xamlMember = new XamlMember(this, "TemplateSettings", "Microsoft.UI.Xaml.Controls.InfoBarTemplateSettings");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_22_InfoBar_TemplateSettings;
			xamlMember.SetIsReadOnly();
			break;
		case "Microsoft.UI.Xaml.Controls.TreeViewNode.Children":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.TreeViewNode");
			xamlMember = new XamlMember(this, "Children", "System.Collections.Generic.IList`1<Microsoft.UI.Xaml.Controls.TreeViewNode>");
			xamlMember.Getter = get_23_TreeViewNode_Children;
			xamlMember.SetIsReadOnly();
			break;
		case "Microsoft.UI.Xaml.Controls.TreeViewNode.Content":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.TreeViewNode");
			xamlMember = new XamlMember(this, "Content", "Object");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_24_TreeViewNode_Content;
			xamlMember.Setter = set_24_TreeViewNode_Content;
			break;
		case "Microsoft.UI.Xaml.Controls.TreeViewNode.Depth":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.TreeViewNode");
			xamlMember = new XamlMember(this, "Depth", "Int32");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_25_TreeViewNode_Depth;
			xamlMember.SetIsReadOnly();
			break;
		case "Microsoft.UI.Xaml.Controls.TreeViewNode.HasChildren":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.TreeViewNode");
			xamlMember = new XamlMember(this, "HasChildren", "Boolean");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_26_TreeViewNode_HasChildren;
			xamlMember.SetIsReadOnly();
			break;
		case "Microsoft.UI.Xaml.Controls.TreeViewNode.HasUnrealizedChildren":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.TreeViewNode");
			xamlMember = new XamlMember(this, "HasUnrealizedChildren", "Boolean");
			xamlMember.Getter = get_27_TreeViewNode_HasUnrealizedChildren;
			xamlMember.Setter = set_27_TreeViewNode_HasUnrealizedChildren;
			break;
		case "Microsoft.UI.Xaml.Controls.TreeViewNode.IsExpanded":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.TreeViewNode");
			xamlMember = new XamlMember(this, "IsExpanded", "Boolean");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_28_TreeViewNode_IsExpanded;
			xamlMember.Setter = set_28_TreeViewNode_IsExpanded;
			break;
		case "Microsoft.UI.Xaml.Controls.TreeViewNode.Parent":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.TreeViewNode");
			xamlMember = new XamlMember(this, "Parent", "Microsoft.UI.Xaml.Controls.TreeViewNode");
			xamlMember.Getter = get_29_TreeViewNode_Parent;
			xamlMember.SetIsReadOnly();
			break;
		}
		return xamlMember;
	}
}
