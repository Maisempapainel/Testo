using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppMonomiPark.SlimeRancher.Analytics.Event
{
	// Token: 0x02000DEC RID: 3564
	public class PersistenceLoadFallbackSaveAnalyticsEvent : PersistenceAnalyticsEvent
	{
		// Token: 0x060123C6 RID: 74694 RVA: 0x00494CE4 File Offset: 0x00492EE4
		// Note: this type is marked as 'beforefieldinit'.
		static PersistenceLoadFallbackSaveAnalyticsEvent()
		{
			Il2CppClassPointerStore<PersistenceLoadFallbackSaveAnalyticsEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Analytics.Event", "PersistenceLoadFallbackSaveAnalyticsEvent");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PersistenceLoadFallbackSaveAnalyticsEvent>.NativeClassPtr);
			PersistenceLoadFallbackSaveAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PersistenceLoadFallbackSaveAnalyticsEvent>.NativeClassPtr, 100699382);
			PersistenceLoadFallbackSaveAnalyticsEvent.NativeMethodInfoPtr_GetName_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PersistenceLoadFallbackSaveAnalyticsEvent>.NativeClassPtr, 100699383);
		}

		// Token: 0x060123C7 RID: 74695 RVA: 0x00494D3C File Offset: 0x00492F3C
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 367131, RefRangeEnd = 367136, XrefRangeStart = 367131, XrefRangeEnd = 367136, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PersistenceLoadFallbackSaveAnalyticsEvent(bool success) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PersistenceLoadFallbackSaveAnalyticsEvent>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref success;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PersistenceLoadFallbackSaveAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060123C8 RID: 74696 RVA: 0x00494D84 File Offset: 0x00492F84
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 367138, XrefRangeEnd = 367140, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string GetName()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PersistenceLoadFallbackSaveAnalyticsEvent.NativeMethodInfoPtr_GetName_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060123C9 RID: 74697 RVA: 0x0009B6FA File Offset: 0x000998FA
		public PersistenceLoadFallbackSaveAnalyticsEvent(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x0400BDAA RID: 48554
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Boolean_0;

		// Token: 0x0400BDAB RID: 48555
		private static readonly IntPtr NativeMethodInfoPtr_GetName_Public_Virtual_String_0;
	}
}
