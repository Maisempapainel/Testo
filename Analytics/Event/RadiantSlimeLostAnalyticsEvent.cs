using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace Il2CppMonomiPark.SlimeRancher.Analytics.Event
{
	// Token: 0x02000DFF RID: 3583
	public class RadiantSlimeLostAnalyticsEvent : Object
	{
		// Token: 0x060124A3 RID: 74915 RVA: 0x00497B40 File Offset: 0x00495D40
		// Note: this type is marked as 'beforefieldinit'.
		static RadiantSlimeLostAnalyticsEvent()
		{
			Il2CppClassPointerStore<RadiantSlimeLostAnalyticsEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Analytics.Event", "RadiantSlimeLostAnalyticsEvent");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RadiantSlimeLostAnalyticsEvent>.NativeClassPtr);
			RadiantSlimeLostAnalyticsEvent.NativeFieldInfoPtr__radiantType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RadiantSlimeLostAnalyticsEvent>.NativeClassPtr, "_radiantType");
			RadiantSlimeLostAnalyticsEvent.NativeFieldInfoPtr__isLargo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RadiantSlimeLostAnalyticsEvent>.NativeClassPtr, "_isLargo");
			RadiantSlimeLostAnalyticsEvent.NativeFieldInfoPtr__sceneAnalyticsEventData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RadiantSlimeLostAnalyticsEvent>.NativeClassPtr, "_sceneAnalyticsEventData");
			RadiantSlimeLostAnalyticsEvent.NativeFieldInfoPtr__playerLocationAnalyticsEventData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RadiantSlimeLostAnalyticsEvent>.NativeClassPtr, "_playerLocationAnalyticsEventData");
			RadiantSlimeLostAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RadiantSlimeLostAnalyticsEvent>.NativeClassPtr, 100699499);
			RadiantSlimeLostAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_String_Boolean_SceneAnalyticsEventData_PlayerLocationAnalyticsEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RadiantSlimeLostAnalyticsEvent>.NativeClassPtr, 100699500);
			RadiantSlimeLostAnalyticsEvent.NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RadiantSlimeLostAnalyticsEvent>.NativeClassPtr, 100699501);
			RadiantSlimeLostAnalyticsEvent.NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RadiantSlimeLostAnalyticsEvent>.NativeClassPtr, 100699502);
		}

		// Token: 0x060124A4 RID: 74916 RVA: 0x00497C10 File Offset: 0x00495E10
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 368781, RefRangeEnd = 368782, XrefRangeStart = 368751, XrefRangeEnd = 368781, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RadiantSlimeLostAnalyticsEvent(string radiantType, bool isLargo) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RadiantSlimeLostAnalyticsEvent>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(radiantType);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isLargo;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RadiantSlimeLostAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_String_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060124A5 RID: 74917 RVA: 0x00497C6C File Offset: 0x00495E6C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 368782, XrefRangeEnd = 368807, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RadiantSlimeLostAnalyticsEvent(string radiantType, bool isLargo, SceneAnalyticsEventData sceneAnalyticsEventData, PlayerLocationAnalyticsEventData playerLocationAnalyticsEventData) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RadiantSlimeLostAnalyticsEvent>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(radiantType);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isLargo;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sceneAnalyticsEventData);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(playerLocationAnalyticsEventData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RadiantSlimeLostAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_String_Boolean_SceneAnalyticsEventData_PlayerLocationAnalyticsEventData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060124A6 RID: 74918 RVA: 0x00497CEC File Offset: 0x00495EEC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 368807, XrefRangeEnd = 368809, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual string GetName()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RadiantSlimeLostAnalyticsEvent.NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060124A7 RID: 74919 RVA: 0x00497D24 File Offset: 0x00495F24
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 368809, XrefRangeEnd = 368853, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Dictionary<string, Object> GetBody()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RadiantSlimeLostAnalyticsEvent.NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Dictionary<string, Object>>(intPtr3) : null;
		}

		// Token: 0x060124A8 RID: 74920 RVA: 0x0009BE8C File Offset: 0x0009A08C
		public RadiantSlimeLostAnalyticsEvent(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17005E1C RID: 24092
		// (get) Token: 0x060124A9 RID: 74921 RVA: 0x00497D64 File Offset: 0x00495F64
		// (set) Token: 0x060124AA RID: 74922 RVA: 0x0009BE95 File Offset: 0x0009A095
		public unsafe AnalyticsEventField<string> _radiantType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RadiantSlimeLostAnalyticsEvent.NativeFieldInfoPtr__radiantType);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RadiantSlimeLostAnalyticsEvent.NativeFieldInfoPtr__radiantType), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005E1D RID: 24093
		// (get) Token: 0x060124AB RID: 74923 RVA: 0x00497D94 File Offset: 0x00495F94
		// (set) Token: 0x060124AC RID: 74924 RVA: 0x0009BEB4 File Offset: 0x0009A0B4
		public unsafe AnalyticsEventField<bool> _isLargo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RadiantSlimeLostAnalyticsEvent.NativeFieldInfoPtr__isLargo);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<bool>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RadiantSlimeLostAnalyticsEvent.NativeFieldInfoPtr__isLargo), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005E1E RID: 24094
		// (get) Token: 0x060124AD RID: 74925 RVA: 0x00497DC4 File Offset: 0x00495FC4
		// (set) Token: 0x060124AE RID: 74926 RVA: 0x0009BED3 File Offset: 0x0009A0D3
		public unsafe SceneAnalyticsEventData _sceneAnalyticsEventData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RadiantSlimeLostAnalyticsEvent.NativeFieldInfoPtr__sceneAnalyticsEventData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SceneAnalyticsEventData>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RadiantSlimeLostAnalyticsEvent.NativeFieldInfoPtr__sceneAnalyticsEventData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005E1F RID: 24095
		// (get) Token: 0x060124AF RID: 74927 RVA: 0x00497DF4 File Offset: 0x00495FF4
		// (set) Token: 0x060124B0 RID: 74928 RVA: 0x0009BEF2 File Offset: 0x0009A0F2
		public unsafe PlayerLocationAnalyticsEventData _playerLocationAnalyticsEventData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RadiantSlimeLostAnalyticsEvent.NativeFieldInfoPtr__playerLocationAnalyticsEventData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PlayerLocationAnalyticsEventData>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RadiantSlimeLostAnalyticsEvent.NativeFieldInfoPtr__playerLocationAnalyticsEventData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400BE28 RID: 48680
		private static readonly IntPtr NativeFieldInfoPtr__radiantType;

		// Token: 0x0400BE29 RID: 48681
		private static readonly IntPtr NativeFieldInfoPtr__isLargo;

		// Token: 0x0400BE2A RID: 48682
		private static readonly IntPtr NativeFieldInfoPtr__sceneAnalyticsEventData;

		// Token: 0x0400BE2B RID: 48683
		private static readonly IntPtr NativeFieldInfoPtr__playerLocationAnalyticsEventData;

		// Token: 0x0400BE2C RID: 48684
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_Boolean_0;

		// Token: 0x0400BE2D RID: 48685
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_Boolean_SceneAnalyticsEventData_PlayerLocationAnalyticsEventData_0;

		// Token: 0x0400BE2E RID: 48686
		private static readonly IntPtr NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0;

		// Token: 0x0400BE2F RID: 48687
		private static readonly IntPtr NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0;
	}
}
