using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace Il2CppMonomiPark.SlimeRancher.Analytics.Event
{
	// Token: 0x02000DD6 RID: 3542
	public class DroneStatusAnalyticsEvent : Object
	{
		// Token: 0x060122B4 RID: 74420 RVA: 0x004913D4 File Offset: 0x0048F5D4
		// Note: this type is marked as 'beforefieldinit'.
		static DroneStatusAnalyticsEvent()
		{
			Il2CppClassPointerStore<DroneStatusAnalyticsEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Analytics.Event", "DroneStatusAnalyticsEvent");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DroneStatusAnalyticsEvent>.NativeClassPtr);
			DroneStatusAnalyticsEvent.NativeFieldInfoPtr__sceneGroup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneStatusAnalyticsEvent>.NativeClassPtr, "_sceneGroup");
			DroneStatusAnalyticsEvent.NativeFieldInfoPtr__droneType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneStatusAnalyticsEvent>.NativeClassPtr, "_droneType");
			DroneStatusAnalyticsEvent.NativeFieldInfoPtr__count = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneStatusAnalyticsEvent>.NativeClassPtr, "_count");
			DroneStatusAnalyticsEvent.NativeFieldInfoPtr__fuelAvg = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneStatusAnalyticsEvent>.NativeClassPtr, "_fuelAvg");
			DroneStatusAnalyticsEvent.NativeFieldInfoPtr__fuelMed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneStatusAnalyticsEvent>.NativeClassPtr, "_fuelMed");
			DroneStatusAnalyticsEvent.NativeFieldInfoPtr__fuelMin = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneStatusAnalyticsEvent>.NativeClassPtr, "_fuelMin");
			DroneStatusAnalyticsEvent.NativeFieldInfoPtr__fuelMax = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneStatusAnalyticsEvent>.NativeClassPtr, "_fuelMax");
			DroneStatusAnalyticsEvent.NativeFieldInfoPtr__sceneAnalyticsEventData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneStatusAnalyticsEvent>.NativeClassPtr, "_sceneAnalyticsEventData");
			DroneStatusAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_String_String_Int32_Single_Single_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneStatusAnalyticsEvent>.NativeClassPtr, 100699233);
			DroneStatusAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_String_String_Int32_Single_Single_Single_Single_SceneAnalyticsEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneStatusAnalyticsEvent>.NativeClassPtr, 100699234);
			DroneStatusAnalyticsEvent.NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneStatusAnalyticsEvent>.NativeClassPtr, 100699235);
			DroneStatusAnalyticsEvent.NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneStatusAnalyticsEvent>.NativeClassPtr, 100699236);
		}

		// Token: 0x060122B5 RID: 74421 RVA: 0x004914F4 File Offset: 0x0048F6F4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 365187, RefRangeEnd = 365188, XrefRangeStart = 365185, XrefRangeEnd = 365187, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DroneStatusAnalyticsEvent(string sceneGroup, string droneType, int count, float fuelAvg, float fuelMed, float fuelMin, float fuelMax) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneStatusAnalyticsEvent>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(sceneGroup);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(droneType);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref fuelAvg;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref fuelMed;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref fuelMin;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref fuelMax;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneStatusAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_String_String_Int32_Single_Single_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060122B6 RID: 74422 RVA: 0x00491598 File Offset: 0x0048F798
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 365251, RefRangeEnd = 365252, XrefRangeStart = 365188, XrefRangeEnd = 365251, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DroneStatusAnalyticsEvent(string sceneGroup, string droneType, int count, float fuelAvg, float fuelMed, float fuelMin, float fuelMax, SceneAnalyticsEventData sceneAnalyticsEventData) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneStatusAnalyticsEvent>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(sceneGroup);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(droneType);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref fuelAvg;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref fuelMed;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref fuelMin;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref fuelMax;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sceneAnalyticsEventData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneStatusAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_String_String_Int32_Single_Single_Single_Single_SceneAnalyticsEventData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060122B7 RID: 74423 RVA: 0x00491650 File Offset: 0x0048F850
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 365252, XrefRangeEnd = 365254, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual string GetName()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneStatusAnalyticsEvent.NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060122B8 RID: 74424 RVA: 0x00491688 File Offset: 0x0048F888
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 365254, XrefRangeEnd = 365324, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Dictionary<string, Object> GetBody()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneStatusAnalyticsEvent.NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Dictionary<string, Object>>(intPtr3) : null;
		}

		// Token: 0x060122B9 RID: 74425 RVA: 0x0009AD2C File Offset: 0x00098F2C
		public DroneStatusAnalyticsEvent(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17005D98 RID: 23960
		// (get) Token: 0x060122BA RID: 74426 RVA: 0x004916C8 File Offset: 0x0048F8C8
		// (set) Token: 0x060122BB RID: 74427 RVA: 0x0009AD35 File Offset: 0x00098F35
		public unsafe AnalyticsEventField<string> _sceneGroup
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStatusAnalyticsEvent.NativeFieldInfoPtr__sceneGroup);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStatusAnalyticsEvent.NativeFieldInfoPtr__sceneGroup), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005D99 RID: 23961
		// (get) Token: 0x060122BC RID: 74428 RVA: 0x004916F8 File Offset: 0x0048F8F8
		// (set) Token: 0x060122BD RID: 74429 RVA: 0x0009AD54 File Offset: 0x00098F54
		public unsafe AnalyticsEventField<string> _droneType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStatusAnalyticsEvent.NativeFieldInfoPtr__droneType);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStatusAnalyticsEvent.NativeFieldInfoPtr__droneType), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005D9A RID: 23962
		// (get) Token: 0x060122BE RID: 74430 RVA: 0x00491728 File Offset: 0x0048F928
		// (set) Token: 0x060122BF RID: 74431 RVA: 0x0009AD73 File Offset: 0x00098F73
		public unsafe AnalyticsEventField<int> _count
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStatusAnalyticsEvent.NativeFieldInfoPtr__count);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStatusAnalyticsEvent.NativeFieldInfoPtr__count), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005D9B RID: 23963
		// (get) Token: 0x060122C0 RID: 74432 RVA: 0x00491758 File Offset: 0x0048F958
		// (set) Token: 0x060122C1 RID: 74433 RVA: 0x0009AD92 File Offset: 0x00098F92
		public unsafe AnalyticsEventField<float> _fuelAvg
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStatusAnalyticsEvent.NativeFieldInfoPtr__fuelAvg);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<float>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStatusAnalyticsEvent.NativeFieldInfoPtr__fuelAvg), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005D9C RID: 23964
		// (get) Token: 0x060122C2 RID: 74434 RVA: 0x00491788 File Offset: 0x0048F988
		// (set) Token: 0x060122C3 RID: 74435 RVA: 0x0009ADB1 File Offset: 0x00098FB1
		public unsafe AnalyticsEventField<float> _fuelMed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStatusAnalyticsEvent.NativeFieldInfoPtr__fuelMed);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<float>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStatusAnalyticsEvent.NativeFieldInfoPtr__fuelMed), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005D9D RID: 23965
		// (get) Token: 0x060122C4 RID: 74436 RVA: 0x004917B8 File Offset: 0x0048F9B8
		// (set) Token: 0x060122C5 RID: 74437 RVA: 0x0009ADD0 File Offset: 0x00098FD0
		public unsafe AnalyticsEventField<float> _fuelMin
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStatusAnalyticsEvent.NativeFieldInfoPtr__fuelMin);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<float>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStatusAnalyticsEvent.NativeFieldInfoPtr__fuelMin), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005D9E RID: 23966
		// (get) Token: 0x060122C6 RID: 74438 RVA: 0x004917E8 File Offset: 0x0048F9E8
		// (set) Token: 0x060122C7 RID: 74439 RVA: 0x0009ADEF File Offset: 0x00098FEF
		public unsafe AnalyticsEventField<float> _fuelMax
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStatusAnalyticsEvent.NativeFieldInfoPtr__fuelMax);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<float>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStatusAnalyticsEvent.NativeFieldInfoPtr__fuelMax), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005D9F RID: 23967
		// (get) Token: 0x060122C8 RID: 74440 RVA: 0x00491818 File Offset: 0x0048FA18
		// (set) Token: 0x060122C9 RID: 74441 RVA: 0x0009AE0E File Offset: 0x0009900E
		public unsafe SceneAnalyticsEventData _sceneAnalyticsEventData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStatusAnalyticsEvent.NativeFieldInfoPtr__sceneAnalyticsEventData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SceneAnalyticsEventData>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStatusAnalyticsEvent.NativeFieldInfoPtr__sceneAnalyticsEventData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400BD0F RID: 48399
		private static readonly IntPtr NativeFieldInfoPtr__sceneGroup;

		// Token: 0x0400BD10 RID: 48400
		private static readonly IntPtr NativeFieldInfoPtr__droneType;

		// Token: 0x0400BD11 RID: 48401
		private static readonly IntPtr NativeFieldInfoPtr__count;

		// Token: 0x0400BD12 RID: 48402
		private static readonly IntPtr NativeFieldInfoPtr__fuelAvg;

		// Token: 0x0400BD13 RID: 48403
		private static readonly IntPtr NativeFieldInfoPtr__fuelMed;

		// Token: 0x0400BD14 RID: 48404
		private static readonly IntPtr NativeFieldInfoPtr__fuelMin;

		// Token: 0x0400BD15 RID: 48405
		private static readonly IntPtr NativeFieldInfoPtr__fuelMax;

		// Token: 0x0400BD16 RID: 48406
		private static readonly IntPtr NativeFieldInfoPtr__sceneAnalyticsEventData;

		// Token: 0x0400BD17 RID: 48407
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_String_Int32_Single_Single_Single_Single_0;

		// Token: 0x0400BD18 RID: 48408
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_String_Int32_Single_Single_Single_Single_SceneAnalyticsEventData_0;

		// Token: 0x0400BD19 RID: 48409
		private static readonly IntPtr NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0;

		// Token: 0x0400BD1A RID: 48410
		private static readonly IntPtr NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0;

		// Token: 0x02001915 RID: 6421
		[ObfuscatedName("MonomiPark.SlimeRancher.Analytics.Event.DroneStatusAnalyticsEvent+<>c")]
		[Serializable]
		public sealed class __c : Object
		{
			// Token: 0x0601A06D RID: 106605 RVA: 0x00609D74 File Offset: 0x00607F74
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<DroneStatusAnalyticsEvent.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DroneStatusAnalyticsEvent>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DroneStatusAnalyticsEvent.__c>.NativeClassPtr);
				DroneStatusAnalyticsEvent.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneStatusAnalyticsEvent.__c>.NativeClassPtr, "<>9");
				DroneStatusAnalyticsEvent.__c.NativeFieldInfoPtr___9__11_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneStatusAnalyticsEvent.__c>.NativeClassPtr, "<>9__11_0");
				DroneStatusAnalyticsEvent.__c.NativeFieldInfoPtr___9__11_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneStatusAnalyticsEvent.__c>.NativeClassPtr, "<>9__11_1");
				DroneStatusAnalyticsEvent.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneStatusAnalyticsEvent.__c>.NativeClassPtr, 100699238);
				DroneStatusAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__11_0_Internal_String_KeyValuePair_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneStatusAnalyticsEvent.__c>.NativeClassPtr, 100699239);
				DroneStatusAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__11_1_Internal_Object_KeyValuePair_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneStatusAnalyticsEvent.__c>.NativeClassPtr, 100699240);
			}

			// Token: 0x0601A06E RID: 106606 RVA: 0x00609E18 File Offset: 0x00608018
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneStatusAnalyticsEvent.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneStatusAnalyticsEvent.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601A06F RID: 106607 RVA: 0x00609E54 File Offset: 0x00608054
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 365183, XrefRangeEnd = 365184, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _GetBody_b__11_0(KeyValuePair<string, Object> k)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(k));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneStatusAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__11_0_Internal_String_KeyValuePair_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x0601A070 RID: 106608 RVA: 0x00609EA4 File Offset: 0x006080A4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 365184, XrefRangeEnd = 365185, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Object _GetBody_b__11_1(KeyValuePair<string, Object> v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(v));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneStatusAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__11_1_Internal_Object_KeyValuePair_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}

			// Token: 0x0601A071 RID: 106609 RVA: 0x000D9527 File Offset: 0x000D7727
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x1700843E RID: 33854
			// (get) Token: 0x0601A072 RID: 106610 RVA: 0x00609EFC File Offset: 0x006080FC
			// (set) Token: 0x0601A073 RID: 106611 RVA: 0x000D9530 File Offset: 0x000D7730
			public unsafe static DroneStatusAnalyticsEvent.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(DroneStatusAnalyticsEvent.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<DroneStatusAnalyticsEvent.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DroneStatusAnalyticsEvent.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700843F RID: 33855
			// (get) Token: 0x0601A074 RID: 106612 RVA: 0x00609F24 File Offset: 0x00608124
			// (set) Token: 0x0601A075 RID: 106613 RVA: 0x000D9542 File Offset: 0x000D7742
			public unsafe static Func<KeyValuePair<string, Object>, string> __9__11_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(DroneStatusAnalyticsEvent.__c.NativeFieldInfoPtr___9__11_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<string, Object>, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DroneStatusAnalyticsEvent.__c.NativeFieldInfoPtr___9__11_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17008440 RID: 33856
			// (get) Token: 0x0601A076 RID: 106614 RVA: 0x00609F4C File Offset: 0x0060814C
			// (set) Token: 0x0601A077 RID: 106615 RVA: 0x000D9554 File Offset: 0x000D7754
			public unsafe static Func<KeyValuePair<string, Object>, Object> __9__11_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(DroneStatusAnalyticsEvent.__c.NativeFieldInfoPtr___9__11_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<string, Object>, Object>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DroneStatusAnalyticsEvent.__c.NativeFieldInfoPtr___9__11_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04010C97 RID: 68759
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04010C98 RID: 68760
			private static readonly IntPtr NativeFieldInfoPtr___9__11_0;

			// Token: 0x04010C99 RID: 68761
			private static readonly IntPtr NativeFieldInfoPtr___9__11_1;

			// Token: 0x04010C9A RID: 68762
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04010C9B RID: 68763
			private static readonly IntPtr NativeMethodInfoPtr__GetBody_b__11_0_Internal_String_KeyValuePair_2_String_Object_0;

			// Token: 0x04010C9C RID: 68764
			private static readonly IntPtr NativeMethodInfoPtr__GetBody_b__11_1_Internal_Object_KeyValuePair_2_String_Object_0;
		}
	}
}
