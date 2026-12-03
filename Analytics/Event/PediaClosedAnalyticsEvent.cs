using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace Il2CppMonomiPark.SlimeRancher.Analytics.Event
{
	// Token: 0x02000DE6 RID: 3558
	public class PediaClosedAnalyticsEvent : Object
	{
		// Token: 0x06012386 RID: 74630 RVA: 0x00493FE0 File Offset: 0x004921E0
		// Note: this type is marked as 'beforefieldinit'.
		static PediaClosedAnalyticsEvent()
		{
			Il2CppClassPointerStore<PediaClosedAnalyticsEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Analytics.Event", "PediaClosedAnalyticsEvent");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PediaClosedAnalyticsEvent>.NativeClassPtr);
			PediaClosedAnalyticsEvent.NativeFieldInfoPtr__uiSessionId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PediaClosedAnalyticsEvent>.NativeClassPtr, "_uiSessionId");
			PediaClosedAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PediaClosedAnalyticsEvent>.NativeClassPtr, 100699349);
			PediaClosedAnalyticsEvent.NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PediaClosedAnalyticsEvent>.NativeClassPtr, 100699350);
			PediaClosedAnalyticsEvent.NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PediaClosedAnalyticsEvent>.NativeClassPtr, 100699351);
		}

		// Token: 0x06012387 RID: 74631 RVA: 0x00494060 File Offset: 0x00492260
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 366738, RefRangeEnd = 366739, XrefRangeStart = 366725, XrefRangeEnd = 366738, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PediaClosedAnalyticsEvent(string uiSessionId) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PediaClosedAnalyticsEvent>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(uiSessionId);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PediaClosedAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06012388 RID: 74632 RVA: 0x004940AC File Offset: 0x004922AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 366739, XrefRangeEnd = 366741, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual string GetName()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PediaClosedAnalyticsEvent.NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06012389 RID: 74633 RVA: 0x004940E4 File Offset: 0x004922E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 366741, XrefRangeEnd = 366751, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Dictionary<string, Object> GetBody()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PediaClosedAnalyticsEvent.NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Dictionary<string, Object>>(intPtr3) : null;
		}

		// Token: 0x0601238A RID: 74634 RVA: 0x0009B4E1 File Offset: 0x000996E1
		public PediaClosedAnalyticsEvent(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17005DD3 RID: 24019
		// (get) Token: 0x0601238B RID: 74635 RVA: 0x00494124 File Offset: 0x00492324
		// (set) Token: 0x0601238C RID: 74636 RVA: 0x0009B4EA File Offset: 0x000996EA
		public unsafe AnalyticsEventField<string> _uiSessionId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PediaClosedAnalyticsEvent.NativeFieldInfoPtr__uiSessionId);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PediaClosedAnalyticsEvent.NativeFieldInfoPtr__uiSessionId), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400BD86 RID: 48518
		private static readonly IntPtr NativeFieldInfoPtr__uiSessionId;

		// Token: 0x0400BD87 RID: 48519
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

		// Token: 0x0400BD88 RID: 48520
		private static readonly IntPtr NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0;

		// Token: 0x0400BD89 RID: 48521
		private static readonly IntPtr NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0;
	}
}
