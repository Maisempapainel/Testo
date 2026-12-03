using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace Il2CppMonomiPark.SlimeRancher.Analytics.Event
{
	// Token: 0x02000DEA RID: 3562
	public class PersistenceAnalyticsEvent : Object
	{
		// Token: 0x060123BB RID: 74683 RVA: 0x00494A84 File Offset: 0x00492C84
		// Note: this type is marked as 'beforefieldinit'.
		static PersistenceAnalyticsEvent()
		{
			Il2CppClassPointerStore<PersistenceAnalyticsEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Analytics.Event", "PersistenceAnalyticsEvent");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PersistenceAnalyticsEvent>.NativeClassPtr);
			PersistenceAnalyticsEvent.NativeFieldInfoPtr__success = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PersistenceAnalyticsEvent>.NativeClassPtr, "_success");
			PersistenceAnalyticsEvent.NativeMethodInfoPtr__ctor_Protected_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PersistenceAnalyticsEvent>.NativeClassPtr, 100699377);
			PersistenceAnalyticsEvent.NativeMethodInfoPtr_GetName_Public_Abstract_Virtual_New_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PersistenceAnalyticsEvent>.NativeClassPtr, 100699378);
			PersistenceAnalyticsEvent.NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PersistenceAnalyticsEvent>.NativeClassPtr, 100699379);
		}

		// Token: 0x060123BC RID: 74684 RVA: 0x00494B04 File Offset: 0x00492D04
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 367115, RefRangeEnd = 367120, XrefRangeStart = 367104, XrefRangeEnd = 367115, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PersistenceAnalyticsEvent(bool success) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PersistenceAnalyticsEvent>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref success;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PersistenceAnalyticsEvent.NativeMethodInfoPtr__ctor_Protected_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060123BD RID: 74685 RVA: 0x00494B4C File Offset: 0x00492D4C
		[CallerCount(0)]
		public unsafe virtual string GetName()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PersistenceAnalyticsEvent.NativeMethodInfoPtr_GetName_Public_Abstract_Virtual_New_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060123BE RID: 74686 RVA: 0x00494B90 File Offset: 0x00492D90
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 367120, XrefRangeEnd = 367130, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Dictionary<string, Object> GetBody()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PersistenceAnalyticsEvent.NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Dictionary<string, Object>>(intPtr3) : null;
		}

		// Token: 0x060123BF RID: 74687 RVA: 0x0009B6C9 File Offset: 0x000998C9
		public PersistenceAnalyticsEvent(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17005DE2 RID: 24034
		// (get) Token: 0x060123C0 RID: 74688 RVA: 0x00494BD0 File Offset: 0x00492DD0
		// (set) Token: 0x060123C1 RID: 74689 RVA: 0x0009B6D2 File Offset: 0x000998D2
		public unsafe AnalyticsEventField<bool> _success
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PersistenceAnalyticsEvent.NativeFieldInfoPtr__success);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<bool>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PersistenceAnalyticsEvent.NativeFieldInfoPtr__success), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400BDA4 RID: 48548
		private static readonly IntPtr NativeFieldInfoPtr__success;

		// Token: 0x0400BDA5 RID: 48549
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_Boolean_0;

		// Token: 0x0400BDA6 RID: 48550
		private static readonly IntPtr NativeMethodInfoPtr_GetName_Public_Abstract_Virtual_New_String_0;

		// Token: 0x0400BDA7 RID: 48551
		private static readonly IntPtr NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0;
	}
}
