using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppMonomiPark.SlimeRancher.Platform.AdditionalContent;

namespace Il2CppMonomiPark.SlimeRancher.AdditionalContent.PlayStation
{
	// Token: 0x02000E17 RID: 3607
	public class PlayStationExclusiveContentManager : AdditionalContentManager<PlayStationExclusiveContentManager>
	{
		// Token: 0x060125E3 RID: 75235 RVA: 0x0049BB30 File Offset: 0x00499D30
		// Note: this type is marked as 'beforefieldinit'.
		static PlayStationExclusiveContentManager()
		{
			Il2CppClassPointerStore<PlayStationExclusiveContentManager>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.AdditionalContent.PlayStation", "PlayStationExclusiveContentManager");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PlayStationExclusiveContentManager>.NativeClassPtr);
			PlayStationExclusiveContentManager.NativeFieldInfoPtr_CONTENT_CATALOG_ADDRESS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayStationExclusiveContentManager>.NativeClassPtr, "CONTENT_CATALOG_ADDRESS");
			PlayStationExclusiveContentManager.NativeMethodInfoPtr_get_ContentCatalogAddress_Protected_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayStationExclusiveContentManager>.NativeClassPtr, 100699637);
			PlayStationExclusiveContentManager.NativeMethodInfoPtr_InitializeOnLoadRuntime_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayStationExclusiveContentManager>.NativeClassPtr, 100699638);
			PlayStationExclusiveContentManager.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayStationExclusiveContentManager>.NativeClassPtr, 100699639);
		}

		// Token: 0x17005E79 RID: 24185
		// (get) Token: 0x060125E4 RID: 75236 RVA: 0x0049BBB0 File Offset: 0x00499DB0
		public unsafe override string ContentCatalogAddress
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 370996, XrefRangeEnd = 370998, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PlayStationExclusiveContentManager.NativeMethodInfoPtr_get_ContentCatalogAddress_Protected_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060125E5 RID: 75237 RVA: 0x0049BBF4 File Offset: 0x00499DF4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 370998, XrefRangeEnd = 371001, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void InitializeOnLoadRuntime()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayStationExclusiveContentManager.NativeMethodInfoPtr_InitializeOnLoadRuntime_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060125E6 RID: 75238 RVA: 0x0049BC1C File Offset: 0x00499E1C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 371001, XrefRangeEnd = 371004, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PlayStationExclusiveContentManager() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PlayStationExclusiveContentManager>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayStationExclusiveContentManager.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060125E7 RID: 75239 RVA: 0x0009CA16 File Offset: 0x0009AC16
		public PlayStationExclusiveContentManager(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17005E78 RID: 24184
		// (get) Token: 0x060125E8 RID: 75240 RVA: 0x0049BC58 File Offset: 0x00499E58
		// (set) Token: 0x060125E9 RID: 75241 RVA: 0x0009CA1F File Offset: 0x0009AC1F
		public unsafe static string CONTENT_CATALOG_ADDRESS
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(PlayStationExclusiveContentManager.NativeFieldInfoPtr_CONTENT_CATALOG_ADDRESS, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(PlayStationExclusiveContentManager.NativeFieldInfoPtr_CONTENT_CATALOG_ADDRESS, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x0400BEDE RID: 48862
		private static readonly IntPtr NativeFieldInfoPtr_CONTENT_CATALOG_ADDRESS;

		// Token: 0x0400BEDF RID: 48863
		private static readonly IntPtr NativeMethodInfoPtr_get_ContentCatalogAddress_Protected_Virtual_get_String_0;

		// Token: 0x0400BEE0 RID: 48864
		private static readonly IntPtr NativeMethodInfoPtr_InitializeOnLoadRuntime_Private_Static_Void_0;

		// Token: 0x0400BEE1 RID: 48865
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
