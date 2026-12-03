using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppMonomiPark.SlimeRancher.Analytics.Event
{
	// Token: 0x02000DEE RID: 3566
	public class PersistencePopulateGameFromSaveAnalyticsEvent : PersistenceAnalyticsEvent
	{
		// Token: 0x060123CE RID: 74702 RVA: 0x00494EAC File Offset: 0x004930AC
		// Note: this type is marked as 'beforefieldinit'.
		static PersistencePopulateGameFromSaveAnalyticsEvent()
		{
			Il2CppClassPointerStore<PersistencePopulateGameFromSaveAnalyticsEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Analytics.Event", "PersistencePopulateGameFromSaveAnalyticsEvent");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PersistencePopulateGameFromSaveAnalyticsEvent>.NativeClassPtr);
			PersistencePopulateGameFromSaveAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PersistencePopulateGameFromSaveAnalyticsEvent>.NativeClassPtr, 100699386);
			PersistencePopulateGameFromSaveAnalyticsEvent.NativeMethodInfoPtr_GetName_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PersistencePopulateGameFromSaveAnalyticsEvent>.NativeClassPtr, 100699387);
		}

		// Token: 0x060123CF RID: 74703 RVA: 0x00494F04 File Offset: 0x00493104
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 367131, RefRangeEnd = 367136, XrefRangeStart = 367131, XrefRangeEnd = 367136, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PersistencePopulateGameFromSaveAnalyticsEvent(bool success) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PersistencePopulateGameFromSaveAnalyticsEvent>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref success;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PersistencePopulateGameFromSaveAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060123D0 RID: 74704 RVA: 0x00494F4C File Offset: 0x0049314C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 367142, XrefRangeEnd = 367144, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string GetName()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PersistencePopulateGameFromSaveAnalyticsEvent.NativeMethodInfoPtr_GetName_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060123D1 RID: 74705 RVA: 0x0009B70C File Offset: 0x0009990C
		public PersistencePopulateGameFromSaveAnalyticsEvent(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x0400BDAE RID: 48558
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Boolean_0;

		// Token: 0x0400BDAF RID: 48559
		private static readonly IntPtr NativeMethodInfoPtr_GetName_Public_Virtual_String_0;
	}
}
