using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace Il2CppMonomiPark.SlimeRancher.Analytics.Event
{
	// Token: 0x02000DD1 RID: 3537
	public class DroneQuantumCloudAddedEvent : Object
	{
		// Token: 0x06012277 RID: 74359 RVA: 0x00490708 File Offset: 0x0048E908
		// Note: this type is marked as 'beforefieldinit'.
		static DroneQuantumCloudAddedEvent()
		{
			Il2CppClassPointerStore<DroneQuantumCloudAddedEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Analytics.Event", "DroneQuantumCloudAddedEvent");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DroneQuantumCloudAddedEvent>.NativeClassPtr);
			DroneQuantumCloudAddedEvent.NativeFieldInfoPtr__name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneQuantumCloudAddedEvent>.NativeClassPtr, "_name");
			DroneQuantumCloudAddedEvent.NativeFieldInfoPtr__count = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneQuantumCloudAddedEvent>.NativeClassPtr, "_count");
			DroneQuantumCloudAddedEvent.NativeFieldInfoPtr__sceneAnalyticsEventData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneQuantumCloudAddedEvent>.NativeClassPtr, "_sceneAnalyticsEventData");
			DroneQuantumCloudAddedEvent.NativeMethodInfoPtr__ctor_Public_Void_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneQuantumCloudAddedEvent>.NativeClassPtr, 100699200);
			DroneQuantumCloudAddedEvent.NativeMethodInfoPtr__ctor_Public_Void_String_Int32_SceneAnalyticsEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneQuantumCloudAddedEvent>.NativeClassPtr, 100699201);
			DroneQuantumCloudAddedEvent.NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneQuantumCloudAddedEvent>.NativeClassPtr, 100699202);
			DroneQuantumCloudAddedEvent.NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneQuantumCloudAddedEvent>.NativeClassPtr, 100699203);
		}

		// Token: 0x06012278 RID: 74360 RVA: 0x004907C4 File Offset: 0x0048E9C4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 364749, RefRangeEnd = 364750, XrefRangeStart = 364724, XrefRangeEnd = 364749, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DroneQuantumCloudAddedEvent(string name, int count) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneQuantumCloudAddedEvent>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneQuantumCloudAddedEvent.NativeMethodInfoPtr__ctor_Public_Void_String_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06012279 RID: 74361 RVA: 0x00490820 File Offset: 0x0048EA20
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 364750, XrefRangeEnd = 364774, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DroneQuantumCloudAddedEvent(string name, int count, SceneAnalyticsEventData sceneAnalyticsEventData) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneQuantumCloudAddedEvent>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sceneAnalyticsEventData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneQuantumCloudAddedEvent.NativeMethodInfoPtr__ctor_Public_Void_String_Int32_SceneAnalyticsEventData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601227A RID: 74362 RVA: 0x0049088C File Offset: 0x0048EA8C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 364774, XrefRangeEnd = 364776, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual string GetName()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneQuantumCloudAddedEvent.NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0601227B RID: 74363 RVA: 0x004908C4 File Offset: 0x0048EAC4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 364776, XrefRangeEnd = 364826, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Dictionary<string, Object> GetBody()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneQuantumCloudAddedEvent.NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Dictionary<string, Object>>(intPtr3) : null;
		}

		// Token: 0x0601227C RID: 74364 RVA: 0x0009AADA File Offset: 0x00098CDA
		public DroneQuantumCloudAddedEvent(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17005D86 RID: 23942
		// (get) Token: 0x0601227D RID: 74365 RVA: 0x00490904 File Offset: 0x0048EB04
		// (set) Token: 0x0601227E RID: 74366 RVA: 0x0009AAE3 File Offset: 0x00098CE3
		public unsafe AnalyticsEventField<string> _name
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneQuantumCloudAddedEvent.NativeFieldInfoPtr__name);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneQuantumCloudAddedEvent.NativeFieldInfoPtr__name), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005D87 RID: 23943
		// (get) Token: 0x0601227F RID: 74367 RVA: 0x00490934 File Offset: 0x0048EB34
		// (set) Token: 0x06012280 RID: 74368 RVA: 0x0009AB02 File Offset: 0x00098D02
		public unsafe AnalyticsEventField<int> _count
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneQuantumCloudAddedEvent.NativeFieldInfoPtr__count);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneQuantumCloudAddedEvent.NativeFieldInfoPtr__count), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005D88 RID: 23944
		// (get) Token: 0x06012281 RID: 74369 RVA: 0x00490964 File Offset: 0x0048EB64
		// (set) Token: 0x06012282 RID: 74370 RVA: 0x0009AB21 File Offset: 0x00098D21
		public unsafe SceneAnalyticsEventData _sceneAnalyticsEventData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneQuantumCloudAddedEvent.NativeFieldInfoPtr__sceneAnalyticsEventData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SceneAnalyticsEventData>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneQuantumCloudAddedEvent.NativeFieldInfoPtr__sceneAnalyticsEventData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400BCE8 RID: 48360
		private static readonly IntPtr NativeFieldInfoPtr__name;

		// Token: 0x0400BCE9 RID: 48361
		private static readonly IntPtr NativeFieldInfoPtr__count;

		// Token: 0x0400BCEA RID: 48362
		private static readonly IntPtr NativeFieldInfoPtr__sceneAnalyticsEventData;

		// Token: 0x0400BCEB RID: 48363
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_Int32_0;

		// Token: 0x0400BCEC RID: 48364
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_Int32_SceneAnalyticsEventData_0;

		// Token: 0x0400BCED RID: 48365
		private static readonly IntPtr NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0;

		// Token: 0x0400BCEE RID: 48366
		private static readonly IntPtr NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0;

		// Token: 0x02001911 RID: 6417
		[ObfuscatedName("MonomiPark.SlimeRancher.Analytics.Event.DroneQuantumCloudAddedEvent+<>c")]
		[Serializable]
		public sealed class __c : Object
		{
			// Token: 0x0601A041 RID: 106561 RVA: 0x00609574 File Offset: 0x00607774
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<DroneQuantumCloudAddedEvent.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DroneQuantumCloudAddedEvent>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DroneQuantumCloudAddedEvent.__c>.NativeClassPtr);
				DroneQuantumCloudAddedEvent.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneQuantumCloudAddedEvent.__c>.NativeClassPtr, "<>9");
				DroneQuantumCloudAddedEvent.__c.NativeFieldInfoPtr___9__6_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneQuantumCloudAddedEvent.__c>.NativeClassPtr, "<>9__6_0");
				DroneQuantumCloudAddedEvent.__c.NativeFieldInfoPtr___9__6_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneQuantumCloudAddedEvent.__c>.NativeClassPtr, "<>9__6_1");
				DroneQuantumCloudAddedEvent.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneQuantumCloudAddedEvent.__c>.NativeClassPtr, 100699205);
				DroneQuantumCloudAddedEvent.__c.NativeMethodInfoPtr__GetBody_b__6_0_Internal_String_KeyValuePair_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneQuantumCloudAddedEvent.__c>.NativeClassPtr, 100699206);
				DroneQuantumCloudAddedEvent.__c.NativeMethodInfoPtr__GetBody_b__6_1_Internal_Object_KeyValuePair_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneQuantumCloudAddedEvent.__c>.NativeClassPtr, 100699207);
			}

			// Token: 0x0601A042 RID: 106562 RVA: 0x00609618 File Offset: 0x00607818
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneQuantumCloudAddedEvent.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneQuantumCloudAddedEvent.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601A043 RID: 106563 RVA: 0x00609654 File Offset: 0x00607854
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 364722, XrefRangeEnd = 364723, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _GetBody_b__6_0(KeyValuePair<string, Object> k)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(k));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneQuantumCloudAddedEvent.__c.NativeMethodInfoPtr__GetBody_b__6_0_Internal_String_KeyValuePair_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x0601A044 RID: 106564 RVA: 0x006096A4 File Offset: 0x006078A4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 364723, XrefRangeEnd = 364724, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Object _GetBody_b__6_1(KeyValuePair<string, Object> v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(v));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneQuantumCloudAddedEvent.__c.NativeMethodInfoPtr__GetBody_b__6_1_Internal_Object_KeyValuePair_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}

			// Token: 0x0601A045 RID: 106565 RVA: 0x000D942B File Offset: 0x000D762B
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17008432 RID: 33842
			// (get) Token: 0x0601A046 RID: 106566 RVA: 0x006096FC File Offset: 0x006078FC
			// (set) Token: 0x0601A047 RID: 106567 RVA: 0x000D9434 File Offset: 0x000D7634
			public unsafe static DroneQuantumCloudAddedEvent.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(DroneQuantumCloudAddedEvent.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<DroneQuantumCloudAddedEvent.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DroneQuantumCloudAddedEvent.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17008433 RID: 33843
			// (get) Token: 0x0601A048 RID: 106568 RVA: 0x00609724 File Offset: 0x00607924
			// (set) Token: 0x0601A049 RID: 106569 RVA: 0x000D9446 File Offset: 0x000D7646
			public unsafe static Func<KeyValuePair<string, Object>, string> __9__6_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(DroneQuantumCloudAddedEvent.__c.NativeFieldInfoPtr___9__6_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<string, Object>, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DroneQuantumCloudAddedEvent.__c.NativeFieldInfoPtr___9__6_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17008434 RID: 33844
			// (get) Token: 0x0601A04A RID: 106570 RVA: 0x0060974C File Offset: 0x0060794C
			// (set) Token: 0x0601A04B RID: 106571 RVA: 0x000D9458 File Offset: 0x000D7658
			public unsafe static Func<KeyValuePair<string, Object>, Object> __9__6_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(DroneQuantumCloudAddedEvent.__c.NativeFieldInfoPtr___9__6_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<string, Object>, Object>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DroneQuantumCloudAddedEvent.__c.NativeFieldInfoPtr___9__6_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04010C7F RID: 68735
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04010C80 RID: 68736
			private static readonly IntPtr NativeFieldInfoPtr___9__6_0;

			// Token: 0x04010C81 RID: 68737
			private static readonly IntPtr NativeFieldInfoPtr___9__6_1;

			// Token: 0x04010C82 RID: 68738
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04010C83 RID: 68739
			private static readonly IntPtr NativeMethodInfoPtr__GetBody_b__6_0_Internal_String_KeyValuePair_2_String_Object_0;

			// Token: 0x04010C84 RID: 68740
			private static readonly IntPtr NativeMethodInfoPtr__GetBody_b__6_1_Internal_Object_KeyValuePair_2_String_Object_0;
		}
	}
}
