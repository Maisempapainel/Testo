using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppMonomiPark.SlimeRancher.Platform.AdditionalContent;

namespace Il2CppMonomiPark.SlimeRancher.AdditionalContent.Epic
{
	// Token: 0x02000E18 RID: 3608
	public class EpicExclusiveContentManager : AdditionalContentManager<EpicExclusiveContentManager>
	{
		// Token: 0x060125EA RID: 75242 RVA: 0x0049BC78 File Offset: 0x00499E78
		// Note: this type is marked as 'beforefieldinit'.
		static EpicExclusiveContentManager()
		{
			Il2CppClassPointerStore<EpicExclusiveContentManager>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.AdditionalContent.Epic", "EpicExclusiveContentManager");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EpicExclusiveContentManager>.NativeClassPtr);
			EpicExclusiveContentManager.NativeFieldInfoPtr_CONTENT_CATALOG_ADDRESS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EpicExclusiveContentManager>.NativeClassPtr, "CONTENT_CATALOG_ADDRESS");
			EpicExclusiveContentManager.NativeMethodInfoPtr_get_ContentCatalogAddress_Protected_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EpicExclusiveContentManager>.NativeClassPtr, 100699640);
			EpicExclusiveContentManager.NativeMethodInfoPtr_InitializeOnLoadRuntime_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EpicExclusiveContentManager>.NativeClassPtr, 100699641);
			EpicExclusiveContentManager.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EpicExclusiveContentManager>.NativeClassPtr, 100699642);
		}

		// Token: 0x17005E7B RID: 24187
		// (get) Token: 0x060125EB RID: 75243 RVA: 0x0049BCF8 File Offset: 0x00499EF8
		public unsafe override string ContentCatalogAddress
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 371004, XrefRangeEnd = 371006, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), EpicExclusiveContentManager.NativeMethodInfoPtr_get_ContentCatalogAddress_Protected_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060125EC RID: 75244 RVA: 0x0049BD3C File Offset: 0x00499F3C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 371006, XrefRangeEnd = 371009, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void InitializeOnLoadRuntime()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EpicExclusiveContentManager.NativeMethodInfoPtr_InitializeOnLoadRuntime_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060125ED RID: 75245 RVA: 0x0049BD64 File Offset: 0x00499F64
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 371009, XrefRangeEnd = 371012, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe EpicExclusiveContentManager() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EpicExclusiveContentManager>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EpicExclusiveContentManager.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060125EE RID: 75246 RVA: 0x0009CA31 File Offset: 0x0009AC31
		public EpicExclusiveContentManager(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17005E7A RID: 24186
		// (get) Token: 0x060125EF RID: 75247 RVA: 0x0049BDA0 File Offset: 0x00499FA0
		// (set) Token: 0x060125F0 RID: 75248 RVA: 0x0009CA3A File Offset: 0x0009AC3A
		public unsafe static string CONTENT_CATALOG_ADDRESS
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(EpicExclusiveContentManager.NativeFieldInfoPtr_CONTENT_CATALOG_ADDRESS, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(EpicExclusiveContentManager.NativeFieldInfoPtr_CONTENT_CATALOG_ADDRESS, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x0400BEE2 RID: 48866
		private static readonly IntPtr NativeFieldInfoPtr_CONTENT_CATALOG_ADDRESS;

		// Token: 0x0400BEE3 RID: 48867
		private static readonly IntPtr NativeMethodInfoPtr_get_ContentCatalogAddress_Protected_Virtual_get_String_0;

		// Token: 0x0400BEE4 RID: 48868
		private static readonly IntPtr NativeMethodInfoPtr_InitializeOnLoadRuntime_Private_Static_Void_0;

		// Token: 0x0400BEE5 RID: 48869
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
