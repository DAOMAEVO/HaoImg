using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using ABI.System.Collections;

namespace WinRT.HaoImgGenericHelpers;

internal static class GlobalVtableLookup
{
	[ModuleInitializer]
	internal static void InitializeGlobalVtableLookup()
	{
		ComWrappersSupport.RegisterTypeComInterfaceEntriesLookup(LookupVtableEntries);
		ComWrappersSupport.RegisterTypeRuntimeClassNameLookup(LookupRuntimeClassName);
	}

	private static ComWrappers.ComInterfaceEntry[] LookupVtableEntries(Type type)
	{
		string text = type.ToString();
		if (text == "System.Collections.Specialized.ReadOnlyList" || text == "System.Collections.Specialized.SingleItemReadOnlyList")
		{
			return new ComWrappers.ComInterfaceEntry[2]
			{
				new ComWrappers.ComInterfaceEntry
				{
					IID = IListMethods.IID,
					Vtable = IListMethods.AbiToProjectionVftablePtr
				},
				new ComWrappers.ComInterfaceEntry
				{
					IID = IEnumerableMethods.IID,
					Vtable = IEnumerableMethods.AbiToProjectionVftablePtr
				}
			};
		}
		return null;
	}

	private static string LookupRuntimeClassName(Type type)
	{
		string text = type.ToString();
		if (text == "System.Collections.Specialized.ReadOnlyList" || text == "System.Collections.Specialized.SingleItemReadOnlyList")
		{
			return "Microsoft.UI.Xaml.Interop.IBindableVector";
		}
		return null;
	}
}
