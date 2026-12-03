using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppMonomiPark.SlimeRancher.Analytics.Event
{
	// Token: 0x02000DEB RID: 3563
	public class PersistenceCreateNewSaveGameAnalyticsEvent : PersistenceAnalyticsEvent
	{
		// Token: 0x060123C2 RID: 74690 RVA: 0x00494C00 File Offset: 0x00492E00
		// Note: this type is marked as 'beforefieldinit'.
		static PersistenceCreateNewSaveGameAnalyticsEvent()
		{
			Il2CppClassPointerStore<PersistenceCreateNewSaveGameAnalyticsEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Analytics.Event", "PersistenceCreateNewSaveGameAnalyticsEvent");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PersistenceCreateNewSaveGameAnalyticsEvent>.NativeClassPtr);
			PersistenceCreateNewSaveGameAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PersistenceCreateNewSaveGameAnalyticsEvent>.NativeClassPtr, 100699380);
			PersistenceCreateNewSaveGameAnalyticsEvent.NativeMethodInfoPtr_GetName_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PersistenceCreateNewSaveGameAnalyticsEvent>.NativeClassPtr, 100699381);
		}

		// Token: 0x060123C3 RID: 74691 RVA: 0x00494C58 File Offset: 0x00492E58
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 367131, RefRangeEnd = 367136, XrefRangeStart = 367130, XrefRangeEnd = 367131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PersistenceCreateNewSaveGameAnalyticsEvent(bool success) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PersistenceCreateNewSaveGameAnalyticsEvent>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref success;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PersistenceCreateNewSaveGameAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060123C4 RID: 74692 RVA: 0x00494CA0 File Offset: 0x00492EA0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 367136, XrefRangeEnd = 367138, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string GetName()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PersistenceCreateNewSaveGameAnalyticsEvent.NativeMethodInfoPtr_GetName_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060123C5 RID: 74693 RVA: 0x0009B6F1 File Offset: 0x000998F1
		public PersistenceCreateNewSaveGameAnalyticsEvent(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x0400BDA8 RID: 48552
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Boolean_0;

		// Token: 0x0400BDA9 RID: 48553
		private static readonly IntPtr NativeMethodInfoPtr_GetName_Public_Virtual_String_0;
	}
}
