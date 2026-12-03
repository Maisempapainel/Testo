using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppMonomiPark.SlimeRancher.Platform.AdditionalContent;

namespace Il2CppMonomiPark.SlimeRancher.AdditionalContent.Steam
{
	// Token: 0x02000E16 RID: 3606
	public class SteamExclusiveContentManager : AdditionalContentManager<SteamExclusiveContentManager>
	{
		// Token: 0x060125DC RID: 75228 RVA: 0x0049B9E8 File Offset: 0x00499BE8
		// Note: this type is marked as 'beforefieldinit'.
		static SteamExclusiveContentManager()
		{
			Il2CppClassPointerStore<SteamExclusiveContentManager>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.AdditionalContent.Steam", "SteamExclusiveContentManager");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SteamExclusiveContentManager>.NativeClassPtr);
			SteamExclusiveContentManager.NativeFieldInfoPtr_CONTENT_CATALOG_ADDRESS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SteamExclusiveContentManager>.NativeClassPtr, "CONTENT_CATALOG_ADDRESS");
			SteamExclusiveContentManager.NativeMethodInfoPtr_get_ContentCatalogAddress_Protected_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SteamExclusiveContentManager>.NativeClassPtr, 100699634);
			SteamExclusiveContentManager.NativeMethodInfoPtr_InitializeOnLoadRuntime_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SteamExclusiveContentManager>.NativeClassPtr, 100699635);
			SteamExclusiveContentManager.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SteamExclusiveContentManager>.NativeClassPtr, 100699636);
		}

		// Token: 0x17005E77 RID: 24183
		// (get) Token: 0x060125DD RID: 75229 RVA: 0x0049BA68 File Offset: 0x00499C68
		public unsafe override string ContentCatalogAddress
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 370988, XrefRangeEnd = 370990, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SteamExclusiveContentManager.NativeMethodInfoPtr_get_ContentCatalogAddress_Protected_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060125DE RID: 75230 RVA: 0x0049BAAC File Offset: 0x00499CAC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 370990, XrefRangeEnd = 370993, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void InitializeOnLoadRuntime()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SteamExclusiveContentManager.NativeMethodInfoPtr_InitializeOnLoadRuntime_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060125DF RID: 75231 RVA: 0x0049BAD4 File Offset: 0x00499CD4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 370993, XrefRangeEnd = 370996, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SteamExclusiveContentManager() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SteamExclusiveContentManager>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SteamExclusiveContentManager.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060125E0 RID: 75232 RVA: 0x0009C9FB File Offset: 0x0009ABFB
		public SteamExclusiveContentManager(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17005E76 RID: 24182
		// (get) Token: 0x060125E1 RID: 75233 RVA: 0x0049BB10 File Offset: 0x00499D10
		// (set) Token: 0x060125E2 RID: 75234 RVA: 0x0009CA04 File Offset: 0x0009AC04
		public unsafe static string CONTENT_CATALOG_ADDRESS
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(SteamExclusiveContentManager.NativeFieldInfoPtr_CONTENT_CATALOG_ADDRESS, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SteamExclusiveContentManager.NativeFieldInfoPtr_CONTENT_CATALOG_ADDRESS, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x0400BEDA RID: 48858
		private static readonly IntPtr NativeFieldInfoPtr_CONTENT_CATALOG_ADDRESS;

		// Token: 0x0400BEDB RID: 48859
		private static readonly IntPtr NativeMethodInfoPtr_get_ContentCatalogAddress_Protected_Virtual_get_String_0;

		// Token: 0x0400BEDC RID: 48860
		private static readonly IntPtr NativeMethodInfoPtr_InitializeOnLoadRuntime_Private_Static_Void_0;

		// Token: 0x0400BEDD RID: 48861
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
