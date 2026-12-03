using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace Il2CppMonomiPark.SlimeRancher.Analytics.Event
{
	// Token: 0x02000DFE RID: 3582
	public class RadiantSlimeCollectedAnalyticsEvent : Object
	{
		// Token: 0x06012495 RID: 74901 RVA: 0x0049785C File Offset: 0x00495A5C
		// Note: this type is marked as 'beforefieldinit'.
		static RadiantSlimeCollectedAnalyticsEvent()
		{
			Il2CppClassPointerStore<RadiantSlimeCollectedAnalyticsEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Analytics.Event", "RadiantSlimeCollectedAnalyticsEvent");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RadiantSlimeCollectedAnalyticsEvent>.NativeClassPtr);
			RadiantSlimeCollectedAnalyticsEvent.NativeFieldInfoPtr__radiantType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RadiantSlimeCollectedAnalyticsEvent>.NativeClassPtr, "_radiantType");
			RadiantSlimeCollectedAnalyticsEvent.NativeFieldInfoPtr__isLargo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RadiantSlimeCollectedAnalyticsEvent>.NativeClassPtr, "_isLargo");
			RadiantSlimeCollectedAnalyticsEvent.NativeFieldInfoPtr__sceneAnalyticsEventData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RadiantSlimeCollectedAnalyticsEvent>.NativeClassPtr, "_sceneAnalyticsEventData");
			RadiantSlimeCollectedAnalyticsEvent.NativeFieldInfoPtr__playerLocationAnalyticsEventData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RadiantSlimeCollectedAnalyticsEvent>.NativeClassPtr, "_playerLocationAnalyticsEventData");
			RadiantSlimeCollectedAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RadiantSlimeCollectedAnalyticsEvent>.NativeClassPtr, 100699495);
			RadiantSlimeCollectedAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_String_Boolean_SceneAnalyticsEventData_PlayerLocationAnalyticsEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RadiantSlimeCollectedAnalyticsEvent>.NativeClassPtr, 100699496);
			RadiantSlimeCollectedAnalyticsEvent.NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RadiantSlimeCollectedAnalyticsEvent>.NativeClassPtr, 100699497);
			RadiantSlimeCollectedAnalyticsEvent.NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RadiantSlimeCollectedAnalyticsEvent>.NativeClassPtr, 100699498);
		}

		// Token: 0x06012496 RID: 74902 RVA: 0x0049792C File Offset: 0x00495B2C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 368679, RefRangeEnd = 368680, XrefRangeStart = 368649, XrefRangeEnd = 368679, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RadiantSlimeCollectedAnalyticsEvent(string radiantType, bool isLargo) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RadiantSlimeCollectedAnalyticsEvent>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(radiantType);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isLargo;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RadiantSlimeCollectedAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_String_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06012497 RID: 74903 RVA: 0x00497988 File Offset: 0x00495B88
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 368680, XrefRangeEnd = 368705, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RadiantSlimeCollectedAnalyticsEvent(string radiantType, bool isLargo, SceneAnalyticsEventData sceneAnalyticsEventData, PlayerLocationAnalyticsEventData playerLocationAnalyticsEventData) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RadiantSlimeCollectedAnalyticsEvent>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(radiantType);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isLargo;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sceneAnalyticsEventData);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(playerLocationAnalyticsEventData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RadiantSlimeCollectedAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_String_Boolean_SceneAnalyticsEventData_PlayerLocationAnalyticsEventData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06012498 RID: 74904 RVA: 0x00497A08 File Offset: 0x00495C08
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 368705, XrefRangeEnd = 368707, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual string GetName()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RadiantSlimeCollectedAnalyticsEvent.NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06012499 RID: 74905 RVA: 0x00497A40 File Offset: 0x00495C40
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 368707, XrefRangeEnd = 368751, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Dictionary<string, Object> GetBody()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RadiantSlimeCollectedAnalyticsEvent.NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Dictionary<string, Object>>(intPtr3) : null;
		}

		// Token: 0x0601249A RID: 74906 RVA: 0x0009BE07 File Offset: 0x0009A007
		public RadiantSlimeCollectedAnalyticsEvent(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17005E18 RID: 24088
		// (get) Token: 0x0601249B RID: 74907 RVA: 0x00497A80 File Offset: 0x00495C80
		// (set) Token: 0x0601249C RID: 74908 RVA: 0x0009BE10 File Offset: 0x0009A010
		public unsafe AnalyticsEventField<string> _radiantType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RadiantSlimeCollectedAnalyticsEvent.NativeFieldInfoPtr__radiantType);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RadiantSlimeCollectedAnalyticsEvent.NativeFieldInfoPtr__radiantType), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005E19 RID: 24089
		// (get) Token: 0x0601249D RID: 74909 RVA: 0x00497AB0 File Offset: 0x00495CB0
		// (set) Token: 0x0601249E RID: 74910 RVA: 0x0009BE2F File Offset: 0x0009A02F
		public unsafe AnalyticsEventField<bool> _isLargo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RadiantSlimeCollectedAnalyticsEvent.NativeFieldInfoPtr__isLargo);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<bool>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RadiantSlimeCollectedAnalyticsEvent.NativeFieldInfoPtr__isLargo), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005E1A RID: 24090
		// (get) Token: 0x0601249F RID: 74911 RVA: 0x00497AE0 File Offset: 0x00495CE0
		// (set) Token: 0x060124A0 RID: 74912 RVA: 0x0009BE4E File Offset: 0x0009A04E
		public unsafe SceneAnalyticsEventData _sceneAnalyticsEventData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RadiantSlimeCollectedAnalyticsEvent.NativeFieldInfoPtr__sceneAnalyticsEventData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SceneAnalyticsEventData>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RadiantSlimeCollectedAnalyticsEvent.NativeFieldInfoPtr__sceneAnalyticsEventData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005E1B RID: 24091
		// (get) Token: 0x060124A1 RID: 74913 RVA: 0x00497B10 File Offset: 0x00495D10
		// (set) Token: 0x060124A2 RID: 74914 RVA: 0x0009BE6D File Offset: 0x0009A06D
		public unsafe PlayerLocationAnalyticsEventData _playerLocationAnalyticsEventData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RadiantSlimeCollectedAnalyticsEvent.NativeFieldInfoPtr__playerLocationAnalyticsEventData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PlayerLocationAnalyticsEventData>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RadiantSlimeCollectedAnalyticsEvent.NativeFieldInfoPtr__playerLocationAnalyticsEventData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400BE20 RID: 48672
		private static readonly IntPtr NativeFieldInfoPtr__radiantType;

		// Token: 0x0400BE21 RID: 48673
		private static readonly IntPtr NativeFieldInfoPtr__isLargo;

		// Token: 0x0400BE22 RID: 48674
		private static readonly IntPtr NativeFieldInfoPtr__sceneAnalyticsEventData;

		// Token: 0x0400BE23 RID: 48675
		private static readonly IntPtr NativeFieldInfoPtr__playerLocationAnalyticsEventData;

		// Token: 0x0400BE24 RID: 48676
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_Boolean_0;

		// Token: 0x0400BE25 RID: 48677
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_Boolean_SceneAnalyticsEventData_PlayerLocationAnalyticsEventData_0;

		// Token: 0x0400BE26 RID: 48678
		private static readonly IntPtr NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0;

		// Token: 0x0400BE27 RID: 48679
		private static readonly IntPtr NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0;
	}
}
