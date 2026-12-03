using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppMonomiPark.SlimeRancher.Analytics.Event
{
	// Token: 0x02000DED RID: 3565
	public class PersistenceLoadSaveAnalyticsEvent : PersistenceAnalyticsEvent
	{
		// Token: 0x060123CA RID: 74698 RVA: 0x00494DC8 File Offset: 0x00492FC8
		// Note: this type is marked as 'beforefieldinit'.
		static PersistenceLoadSaveAnalyticsEvent()
		{
			Il2CppClassPointerStore<PersistenceLoadSaveAnalyticsEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Analytics.Event", "PersistenceLoadSaveAnalyticsEvent");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PersistenceLoadSaveAnalyticsEvent>.NativeClassPtr);
			PersistenceLoadSaveAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PersistenceLoadSaveAnalyticsEvent>.NativeClassPtr, 100699384);
			PersistenceLoadSaveAnalyticsEvent.NativeMethodInfoPtr_GetName_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PersistenceLoadSaveAnalyticsEvent>.NativeClassPtr, 100699385);
		}

		// Token: 0x060123CB RID: 74699 RVA: 0x00494E20 File Offset: 0x00493020
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 367131, RefRangeEnd = 367136, XrefRangeStart = 367131, XrefRangeEnd = 367136, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PersistenceLoadSaveAnalyticsEvent(bool success) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PersistenceLoadSaveAnalyticsEvent>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref success;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PersistenceLoadSaveAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060123CC RID: 74700 RVA: 0x00494E68 File Offset: 0x00493068
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 367140, XrefRangeEnd = 367142, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string GetName()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PersistenceLoadSaveAnalyticsEvent.NativeMethodInfoPtr_GetName_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060123CD RID: 74701 RVA: 0x0009B703 File Offset: 0x00099903
		public PersistenceLoadSaveAnalyticsEvent(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x0400BDAC RID: 48556
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Boolean_0;

		// Token: 0x0400BDAD RID: 48557
		private static readonly IntPtr NativeMethodInfoPtr_GetName_Public_Virtual_String_0;
	}
}
