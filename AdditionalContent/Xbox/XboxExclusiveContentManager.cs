using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppMonomiPark.SlimeRancher.Platform.AdditionalContent;

namespace Il2CppMonomiPark.SlimeRancher.AdditionalContent.Xbox
{
	// Token: 0x02000E15 RID: 3605
	public class XboxExclusiveContentManager : AdditionalContentManager<XboxExclusiveContentManager>
	{
		// Token: 0x060125D5 RID: 75221 RVA: 0x0049B8A0 File Offset: 0x00499AA0
		// Note: this type is marked as 'beforefieldinit'.
		static XboxExclusiveContentManager()
		{
			Il2CppClassPointerStore<XboxExclusiveContentManager>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.AdditionalContent.Xbox", "XboxExclusiveContentManager");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XboxExclusiveContentManager>.NativeClassPtr);
			XboxExclusiveContentManager.NativeFieldInfoPtr_CONTENT_CATALOG_ADDRESS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XboxExclusiveContentManager>.NativeClassPtr, "CONTENT_CATALOG_ADDRESS");
			XboxExclusiveContentManager.NativeMethodInfoPtr_get_ContentCatalogAddress_Protected_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XboxExclusiveContentManager>.NativeClassPtr, 100699631);
			XboxExclusiveContentManager.NativeMethodInfoPtr_InitializeOnLoadRuntime_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XboxExclusiveContentManager>.NativeClassPtr, 100699632);
			XboxExclusiveContentManager.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XboxExclusiveContentManager>.NativeClassPtr, 100699633);
		}

		// Token: 0x17005E75 RID: 24181
		// (get) Token: 0x060125D6 RID: 75222 RVA: 0x0049B920 File Offset: 0x00499B20
		public unsafe override string ContentCatalogAddress
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 370980, XrefRangeEnd = 370982, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XboxExclusiveContentManager.NativeMethodInfoPtr_get_ContentCatalogAddress_Protected_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060125D7 RID: 75223 RVA: 0x0049B964 File Offset: 0x00499B64
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 370982, XrefRangeEnd = 370985, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void InitializeOnLoadRuntime()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XboxExclusiveContentManager.NativeMethodInfoPtr_InitializeOnLoadRuntime_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060125D8 RID: 75224 RVA: 0x0049B98C File Offset: 0x00499B8C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 370985, XrefRangeEnd = 370988, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XboxExclusiveContentManager() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XboxExclusiveContentManager>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XboxExclusiveContentManager.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060125D9 RID: 75225 RVA: 0x0009C9E0 File Offset: 0x0009ABE0
		public XboxExclusiveContentManager(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17005E74 RID: 24180
		// (get) Token: 0x060125DA RID: 75226 RVA: 0x0049B9C8 File Offset: 0x00499BC8
		// (set) Token: 0x060125DB RID: 75227 RVA: 0x0009C9E9 File Offset: 0x0009ABE9
		public unsafe static string CONTENT_CATALOG_ADDRESS
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XboxExclusiveContentManager.NativeFieldInfoPtr_CONTENT_CATALOG_ADDRESS, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XboxExclusiveContentManager.NativeFieldInfoPtr_CONTENT_CATALOG_ADDRESS, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x0400BED6 RID: 48854
		private static readonly IntPtr NativeFieldInfoPtr_CONTENT_CATALOG_ADDRESS;

		// Token: 0x0400BED7 RID: 48855
		private static readonly IntPtr NativeMethodInfoPtr_get_ContentCatalogAddress_Protected_Virtual_get_String_0;

		// Token: 0x0400BED8 RID: 48856
		private static readonly IntPtr NativeMethodInfoPtr_InitializeOnLoadRuntime_Private_Static_Void_0;

		// Token: 0x0400BED9 RID: 48857
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
