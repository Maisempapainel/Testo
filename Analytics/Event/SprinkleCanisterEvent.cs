using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace Il2CppMonomiPark.SlimeRancher.Analytics.Event
{
	// Token: 0x02000E0C RID: 3596
	public class SprinkleCanisterEvent : Object
	{
		// Token: 0x06012560 RID: 75104 RVA: 0x00499FD0 File Offset: 0x004981D0
		// Note: this type is marked as 'beforefieldinit'.
		static SprinkleCanisterEvent()
		{
			Il2CppClassPointerStore<SprinkleCanisterEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Analytics.Event", "SprinkleCanisterEvent");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SprinkleCanisterEvent>.NativeClassPtr);
			SprinkleCanisterEvent.NativeFieldInfoPtr__sprinkleCanisterId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SprinkleCanisterEvent>.NativeClassPtr, "_sprinkleCanisterId");
			SprinkleCanisterEvent.NativeFieldInfoPtr__maxComboCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SprinkleCanisterEvent>.NativeClassPtr, "_maxComboCount");
			SprinkleCanisterEvent.NativeFieldInfoPtr__boostCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SprinkleCanisterEvent>.NativeClassPtr, "_boostCount");
			SprinkleCanisterEvent.NativeFieldInfoPtr__sceneAnalyticsEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SprinkleCanisterEvent>.NativeClassPtr, "_sceneAnalyticsEvent");
			SprinkleCanisterEvent.NativeMethodInfoPtr__ctor_Public_Void_String_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SprinkleCanisterEvent>.NativeClassPtr, 100699563);
			SprinkleCanisterEvent.NativeMethodInfoPtr__ctor_Public_Void_String_Int32_Int32_SceneAnalyticsEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SprinkleCanisterEvent>.NativeClassPtr, 100699564);
			SprinkleCanisterEvent.NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SprinkleCanisterEvent>.NativeClassPtr, 100699565);
			SprinkleCanisterEvent.NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SprinkleCanisterEvent>.NativeClassPtr, 100699566);
		}

		// Token: 0x06012561 RID: 75105 RVA: 0x0049A0A0 File Offset: 0x004982A0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 370062, RefRangeEnd = 370063, XrefRangeStart = 370029, XrefRangeEnd = 370062, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SprinkleCanisterEvent(string sprinkleCanisterId, int maxComboCount, int boostCount) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SprinkleCanisterEvent>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(sprinkleCanisterId);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref maxComboCount;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref boostCount;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SprinkleCanisterEvent.NativeMethodInfoPtr__ctor_Public_Void_String_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06012562 RID: 75106 RVA: 0x0049A108 File Offset: 0x00498308
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 370063, XrefRangeEnd = 370095, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SprinkleCanisterEvent(string sprinkleCanisterId, int maxComboCount, int boostCount, SceneAnalyticsEventData sceneAnalyticsEvent) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SprinkleCanisterEvent>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(sprinkleCanisterId);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref maxComboCount;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref boostCount;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sceneAnalyticsEvent);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SprinkleCanisterEvent.NativeMethodInfoPtr__ctor_Public_Void_String_Int32_Int32_SceneAnalyticsEventData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06012563 RID: 75107 RVA: 0x0049A184 File Offset: 0x00498384
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 370095, XrefRangeEnd = 370097, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual string GetName()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SprinkleCanisterEvent.NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06012564 RID: 75108 RVA: 0x0049A1BC File Offset: 0x004983BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 370097, XrefRangeEnd = 370128, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Dictionary<string, Object> GetBody()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SprinkleCanisterEvent.NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Dictionary<string, Object>>(intPtr3) : null;
		}

		// Token: 0x06012565 RID: 75109 RVA: 0x0009C5FA File Offset: 0x0009A7FA
		public SprinkleCanisterEvent(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17005E56 RID: 24150
		// (get) Token: 0x06012566 RID: 75110 RVA: 0x0049A1FC File Offset: 0x004983FC
		// (set) Token: 0x06012567 RID: 75111 RVA: 0x0009C603 File Offset: 0x0009A803
		public unsafe AnalyticsEventField<string> _sprinkleCanisterId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SprinkleCanisterEvent.NativeFieldInfoPtr__sprinkleCanisterId);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SprinkleCanisterEvent.NativeFieldInfoPtr__sprinkleCanisterId), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005E57 RID: 24151
		// (get) Token: 0x06012568 RID: 75112 RVA: 0x0049A22C File Offset: 0x0049842C
		// (set) Token: 0x06012569 RID: 75113 RVA: 0x0009C622 File Offset: 0x0009A822
		public unsafe AnalyticsEventField<int> _maxComboCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SprinkleCanisterEvent.NativeFieldInfoPtr__maxComboCount);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SprinkleCanisterEvent.NativeFieldInfoPtr__maxComboCount), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005E58 RID: 24152
		// (get) Token: 0x0601256A RID: 75114 RVA: 0x0049A25C File Offset: 0x0049845C
		// (set) Token: 0x0601256B RID: 75115 RVA: 0x0009C641 File Offset: 0x0009A841
		public unsafe AnalyticsEventField<int> _boostCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SprinkleCanisterEvent.NativeFieldInfoPtr__boostCount);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SprinkleCanisterEvent.NativeFieldInfoPtr__boostCount), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005E59 RID: 24153
		// (get) Token: 0x0601256C RID: 75116 RVA: 0x0049A28C File Offset: 0x0049848C
		// (set) Token: 0x0601256D RID: 75117 RVA: 0x0009C660 File Offset: 0x0009A860
		public unsafe SceneAnalyticsEventData _sceneAnalyticsEvent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SprinkleCanisterEvent.NativeFieldInfoPtr__sceneAnalyticsEvent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SceneAnalyticsEventData>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SprinkleCanisterEvent.NativeFieldInfoPtr__sceneAnalyticsEvent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400BE91 RID: 48785
		private static readonly IntPtr NativeFieldInfoPtr__sprinkleCanisterId;

		// Token: 0x0400BE92 RID: 48786
		private static readonly IntPtr NativeFieldInfoPtr__maxComboCount;

		// Token: 0x0400BE93 RID: 48787
		private static readonly IntPtr NativeFieldInfoPtr__boostCount;

		// Token: 0x0400BE94 RID: 48788
		private static readonly IntPtr NativeFieldInfoPtr__sceneAnalyticsEvent;

		// Token: 0x0400BE95 RID: 48789
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_Int32_Int32_0;

		// Token: 0x0400BE96 RID: 48790
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_Int32_Int32_SceneAnalyticsEventData_0;

		// Token: 0x0400BE97 RID: 48791
		private static readonly IntPtr NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0;

		// Token: 0x0400BE98 RID: 48792
		private static readonly IntPtr NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0;
	}
}
