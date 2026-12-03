using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppMonomiPark.SlimeRancher.Analytics.Event
{
	// Token: 0x02000DEF RID: 3567
	public class PersistenceWriteSaveAnalyticsEvent : PersistenceAnalyticsEvent
	{
		// Token: 0x060123D2 RID: 74706 RVA: 0x00494F90 File Offset: 0x00493190
		// Note: this type is marked as 'beforefieldinit'.
		static PersistenceWriteSaveAnalyticsEvent()
		{
			Il2CppClassPointerStore<PersistenceWriteSaveAnalyticsEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Analytics.Event", "PersistenceWriteSaveAnalyticsEvent");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PersistenceWriteSaveAnalyticsEvent>.NativeClassPtr);
			PersistenceWriteSaveAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PersistenceWriteSaveAnalyticsEvent>.NativeClassPtr, 100699388);
			PersistenceWriteSaveAnalyticsEvent.NativeMethodInfoPtr_GetName_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PersistenceWriteSaveAnalyticsEvent>.NativeClassPtr, 100699389);
		}

		// Token: 0x060123D3 RID: 74707 RVA: 0x00494FE8 File Offset: 0x004931E8
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 367131, RefRangeEnd = 367136, XrefRangeStart = 367131, XrefRangeEnd = 367136, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PersistenceWriteSaveAnalyticsEvent(bool success) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PersistenceWriteSaveAnalyticsEvent>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref success;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PersistenceWriteSaveAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060123D4 RID: 74708 RVA: 0x00495030 File Offset: 0x00493230
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 367144, XrefRangeEnd = 367146, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string GetName()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PersistenceWriteSaveAnalyticsEvent.NativeMethodInfoPtr_GetName_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060123D5 RID: 74709 RVA: 0x0009B715 File Offset: 0x00099915
		public PersistenceWriteSaveAnalyticsEvent(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x0400BDB0 RID: 48560
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Boolean_0;

		// Token: 0x0400BDB1 RID: 48561
		private static readonly IntPtr NativeMethodInfoPtr_GetName_Public_Virtual_String_0;
	}
}
