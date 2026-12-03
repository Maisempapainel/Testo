using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace Il2CppMonomiPark.SlimeRancher.Analytics.Event
{
	// Token: 0x02000E00 RID: 3584
	public class RadiantSlimeSpawnedAnalyticsEvent : Object
	{
		// Token: 0x060124B1 RID: 74929 RVA: 0x00497E24 File Offset: 0x00496024
		// Note: this type is marked as 'beforefieldinit'.
		static RadiantSlimeSpawnedAnalyticsEvent()
		{
			Il2CppClassPointerStore<RadiantSlimeSpawnedAnalyticsEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Analytics.Event", "RadiantSlimeSpawnedAnalyticsEvent");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RadiantSlimeSpawnedAnalyticsEvent>.NativeClassPtr);
			RadiantSlimeSpawnedAnalyticsEvent.NativeFieldInfoPtr__radiantType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RadiantSlimeSpawnedAnalyticsEvent>.NativeClassPtr, "_radiantType");
			RadiantSlimeSpawnedAnalyticsEvent.NativeFieldInfoPtr__source = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RadiantSlimeSpawnedAnalyticsEvent>.NativeClassPtr, "_source");
			RadiantSlimeSpawnedAnalyticsEvent.NativeFieldInfoPtr__isLargo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RadiantSlimeSpawnedAnalyticsEvent>.NativeClassPtr, "_isLargo");
			RadiantSlimeSpawnedAnalyticsEvent.NativeFieldInfoPtr__sceneAnalyticsEventData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RadiantSlimeSpawnedAnalyticsEvent>.NativeClassPtr, "_sceneAnalyticsEventData");
			RadiantSlimeSpawnedAnalyticsEvent.NativeFieldInfoPtr__playerLocationAnalyticsEventData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RadiantSlimeSpawnedAnalyticsEvent>.NativeClassPtr, "_playerLocationAnalyticsEventData");
			RadiantSlimeSpawnedAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_String_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RadiantSlimeSpawnedAnalyticsEvent>.NativeClassPtr, 100699503);
			RadiantSlimeSpawnedAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_String_String_Boolean_SceneAnalyticsEventData_PlayerLocationAnalyticsEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RadiantSlimeSpawnedAnalyticsEvent>.NativeClassPtr, 100699504);
			RadiantSlimeSpawnedAnalyticsEvent.NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RadiantSlimeSpawnedAnalyticsEvent>.NativeClassPtr, 100699505);
			RadiantSlimeSpawnedAnalyticsEvent.NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RadiantSlimeSpawnedAnalyticsEvent>.NativeClassPtr, 100699506);
		}

		// Token: 0x060124B2 RID: 74930 RVA: 0x00497F08 File Offset: 0x00496108
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 368891, RefRangeEnd = 368892, XrefRangeStart = 368853, XrefRangeEnd = 368891, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RadiantSlimeSpawnedAnalyticsEvent(string radiantType, string source, bool isLargo) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RadiantSlimeSpawnedAnalyticsEvent>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(radiantType);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(source);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isLargo;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RadiantSlimeSpawnedAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_String_String_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060124B3 RID: 74931 RVA: 0x00497F74 File Offset: 0x00496174
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 368892, XrefRangeEnd = 368925, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RadiantSlimeSpawnedAnalyticsEvent(string radiantType, string source, bool isLargo, SceneAnalyticsEventData sceneAnalyticsEventData, PlayerLocationAnalyticsEventData playerLocationAnalyticsEventData) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RadiantSlimeSpawnedAnalyticsEvent>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(radiantType);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(source);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isLargo;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sceneAnalyticsEventData);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(playerLocationAnalyticsEventData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RadiantSlimeSpawnedAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_String_String_Boolean_SceneAnalyticsEventData_PlayerLocationAnalyticsEventData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060124B4 RID: 74932 RVA: 0x00498008 File Offset: 0x00496208
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 368925, XrefRangeEnd = 368927, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual string GetName()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RadiantSlimeSpawnedAnalyticsEvent.NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060124B5 RID: 74933 RVA: 0x00498040 File Offset: 0x00496240
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 368927, XrefRangeEnd = 368973, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Dictionary<string, Object> GetBody()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RadiantSlimeSpawnedAnalyticsEvent.NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Dictionary<string, Object>>(intPtr3) : null;
		}

		// Token: 0x060124B6 RID: 74934 RVA: 0x0009BF11 File Offset: 0x0009A111
		public RadiantSlimeSpawnedAnalyticsEvent(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17005E20 RID: 24096
		// (get) Token: 0x060124B7 RID: 74935 RVA: 0x00498080 File Offset: 0x00496280
		// (set) Token: 0x060124B8 RID: 74936 RVA: 0x0009BF1A File Offset: 0x0009A11A
		public unsafe AnalyticsEventField<string> _radiantType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RadiantSlimeSpawnedAnalyticsEvent.NativeFieldInfoPtr__radiantType);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RadiantSlimeSpawnedAnalyticsEvent.NativeFieldInfoPtr__radiantType), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005E21 RID: 24097
		// (get) Token: 0x060124B9 RID: 74937 RVA: 0x004980B0 File Offset: 0x004962B0
		// (set) Token: 0x060124BA RID: 74938 RVA: 0x0009BF39 File Offset: 0x0009A139
		public unsafe AnalyticsEventField<string> _source
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RadiantSlimeSpawnedAnalyticsEvent.NativeFieldInfoPtr__source);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RadiantSlimeSpawnedAnalyticsEvent.NativeFieldInfoPtr__source), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005E22 RID: 24098
		// (get) Token: 0x060124BB RID: 74939 RVA: 0x004980E0 File Offset: 0x004962E0
		// (set) Token: 0x060124BC RID: 74940 RVA: 0x0009BF58 File Offset: 0x0009A158
		public unsafe AnalyticsEventField<bool> _isLargo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RadiantSlimeSpawnedAnalyticsEvent.NativeFieldInfoPtr__isLargo);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<bool>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RadiantSlimeSpawnedAnalyticsEvent.NativeFieldInfoPtr__isLargo), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005E23 RID: 24099
		// (get) Token: 0x060124BD RID: 74941 RVA: 0x00498110 File Offset: 0x00496310
		// (set) Token: 0x060124BE RID: 74942 RVA: 0x0009BF77 File Offset: 0x0009A177
		public unsafe SceneAnalyticsEventData _sceneAnalyticsEventData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RadiantSlimeSpawnedAnalyticsEvent.NativeFieldInfoPtr__sceneAnalyticsEventData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SceneAnalyticsEventData>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RadiantSlimeSpawnedAnalyticsEvent.NativeFieldInfoPtr__sceneAnalyticsEventData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005E24 RID: 24100
		// (get) Token: 0x060124BF RID: 74943 RVA: 0x00498140 File Offset: 0x00496340
		// (set) Token: 0x060124C0 RID: 74944 RVA: 0x0009BF96 File Offset: 0x0009A196
		public unsafe PlayerLocationAnalyticsEventData _playerLocationAnalyticsEventData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RadiantSlimeSpawnedAnalyticsEvent.NativeFieldInfoPtr__playerLocationAnalyticsEventData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PlayerLocationAnalyticsEventData>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RadiantSlimeSpawnedAnalyticsEvent.NativeFieldInfoPtr__playerLocationAnalyticsEventData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400BE30 RID: 48688
		private static readonly IntPtr NativeFieldInfoPtr__radiantType;

		// Token: 0x0400BE31 RID: 48689
		private static readonly IntPtr NativeFieldInfoPtr__source;

		// Token: 0x0400BE32 RID: 48690
		private static readonly IntPtr NativeFieldInfoPtr__isLargo;

		// Token: 0x0400BE33 RID: 48691
		private static readonly IntPtr NativeFieldInfoPtr__sceneAnalyticsEventData;

		// Token: 0x0400BE34 RID: 48692
		private static readonly IntPtr NativeFieldInfoPtr__playerLocationAnalyticsEventData;

		// Token: 0x0400BE35 RID: 48693
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_String_Boolean_0;

		// Token: 0x0400BE36 RID: 48694
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_String_Boolean_SceneAnalyticsEventData_PlayerLocationAnalyticsEventData_0;

		// Token: 0x0400BE37 RID: 48695
		private static readonly IntPtr NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0;

		// Token: 0x0400BE38 RID: 48696
		private static readonly IntPtr NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0;
	}
}
