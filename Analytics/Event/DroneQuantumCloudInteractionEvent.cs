using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace Il2CppMonomiPark.SlimeRancher.Analytics.Event
{
	// Token: 0x02000DD3 RID: 3539
	public class DroneQuantumCloudInteractionEvent : Object
	{
		// Token: 0x06012283 RID: 74371 RVA: 0x00490994 File Offset: 0x0048EB94
		// Note: this type is marked as 'beforefieldinit'.
		static DroneQuantumCloudInteractionEvent()
		{
			Il2CppClassPointerStore<DroneQuantumCloudInteractionEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Analytics.Event", "DroneQuantumCloudInteractionEvent");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DroneQuantumCloudInteractionEvent>.NativeClassPtr);
			DroneQuantumCloudInteractionEvent.NativeFieldInfoPtr__uiSessionId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneQuantumCloudInteractionEvent>.NativeClassPtr, "_uiSessionId");
			DroneQuantumCloudInteractionEvent.NativeFieldInfoPtr__interactionType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneQuantumCloudInteractionEvent>.NativeClassPtr, "_interactionType");
			DroneQuantumCloudInteractionEvent.NativeFieldInfoPtr__itemName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneQuantumCloudInteractionEvent>.NativeClassPtr, "_itemName");
			DroneQuantumCloudInteractionEvent.NativeFieldInfoPtr__count = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneQuantumCloudInteractionEvent>.NativeClassPtr, "_count");
			DroneQuantumCloudInteractionEvent.NativeFieldInfoPtr__sceneAnalyticsEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneQuantumCloudInteractionEvent>.NativeClassPtr, "_sceneAnalyticsEvent");
			DroneQuantumCloudInteractionEvent.NativeMethodInfoPtr__ctor_Public_Void_Guid_CloudInteractionType_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneQuantumCloudInteractionEvent>.NativeClassPtr, 100699208);
			DroneQuantumCloudInteractionEvent.NativeMethodInfoPtr__ctor_Public_Void_Guid_CloudInteractionType_String_Int32_SceneAnalyticsEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneQuantumCloudInteractionEvent>.NativeClassPtr, 100699209);
			DroneQuantumCloudInteractionEvent.NativeMethodInfoPtr_AsString_Private_Static_String_CloudInteractionType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneQuantumCloudInteractionEvent>.NativeClassPtr, 100699210);
			DroneQuantumCloudInteractionEvent.NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneQuantumCloudInteractionEvent>.NativeClassPtr, 100699211);
			DroneQuantumCloudInteractionEvent.NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneQuantumCloudInteractionEvent>.NativeClassPtr, 100699212);
		}

		// Token: 0x06012284 RID: 74372 RVA: 0x00490A8C File Offset: 0x0048EC8C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 364830, RefRangeEnd = 364831, XrefRangeStart = 364828, XrefRangeEnd = 364830, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DroneQuantumCloudInteractionEvent(Guid uiSessionId, CloudInteractionType interactionType, string referenceId, int count) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneQuantumCloudInteractionEvent>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref uiSessionId;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref interactionType;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(referenceId);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneQuantumCloudInteractionEvent.NativeMethodInfoPtr__ctor_Public_Void_Guid_CloudInteractionType_String_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06012285 RID: 74373 RVA: 0x00490B04 File Offset: 0x0048ED04
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 364880, RefRangeEnd = 364881, XrefRangeStart = 364831, XrefRangeEnd = 364880, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DroneQuantumCloudInteractionEvent(Guid uiSessionId, CloudInteractionType interactionType, string referenceId, int count, SceneAnalyticsEventData sceneAnalyticsEvent) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneQuantumCloudInteractionEvent>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref uiSessionId;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref interactionType;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(referenceId);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sceneAnalyticsEvent);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneQuantumCloudInteractionEvent.NativeMethodInfoPtr__ctor_Public_Void_Guid_CloudInteractionType_String_Int32_SceneAnalyticsEventData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06012286 RID: 74374 RVA: 0x00490B8C File Offset: 0x0048ED8C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 364881, XrefRangeEnd = 364885, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string AsString(CloudInteractionType type)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref type;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneQuantumCloudInteractionEvent.NativeMethodInfoPtr_AsString_Private_Static_String_CloudInteractionType_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06012287 RID: 74375 RVA: 0x00490BC4 File Offset: 0x0048EDC4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 364885, XrefRangeEnd = 364887, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual string GetName()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneQuantumCloudInteractionEvent.NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06012288 RID: 74376 RVA: 0x00490BFC File Offset: 0x0048EDFC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 364887, XrefRangeEnd = 364945, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Dictionary<string, Object> GetBody()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneQuantumCloudInteractionEvent.NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Dictionary<string, Object>>(intPtr3) : null;
		}

		// Token: 0x06012289 RID: 74377 RVA: 0x0009AB40 File Offset: 0x00098D40
		public DroneQuantumCloudInteractionEvent(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17005D89 RID: 23945
		// (get) Token: 0x0601228A RID: 74378 RVA: 0x00490C3C File Offset: 0x0048EE3C
		// (set) Token: 0x0601228B RID: 74379 RVA: 0x0009AB49 File Offset: 0x00098D49
		public unsafe AnalyticsEventField<string> _uiSessionId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneQuantumCloudInteractionEvent.NativeFieldInfoPtr__uiSessionId);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneQuantumCloudInteractionEvent.NativeFieldInfoPtr__uiSessionId), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005D8A RID: 23946
		// (get) Token: 0x0601228C RID: 74380 RVA: 0x00490C6C File Offset: 0x0048EE6C
		// (set) Token: 0x0601228D RID: 74381 RVA: 0x0009AB68 File Offset: 0x00098D68
		public unsafe AnalyticsEventField<string> _interactionType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneQuantumCloudInteractionEvent.NativeFieldInfoPtr__interactionType);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneQuantumCloudInteractionEvent.NativeFieldInfoPtr__interactionType), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005D8B RID: 23947
		// (get) Token: 0x0601228E RID: 74382 RVA: 0x00490C9C File Offset: 0x0048EE9C
		// (set) Token: 0x0601228F RID: 74383 RVA: 0x0009AB87 File Offset: 0x00098D87
		public unsafe AnalyticsEventField<string> _itemName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneQuantumCloudInteractionEvent.NativeFieldInfoPtr__itemName);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneQuantumCloudInteractionEvent.NativeFieldInfoPtr__itemName), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005D8C RID: 23948
		// (get) Token: 0x06012290 RID: 74384 RVA: 0x00490CCC File Offset: 0x0048EECC
		// (set) Token: 0x06012291 RID: 74385 RVA: 0x0009ABA6 File Offset: 0x00098DA6
		public unsafe AnalyticsEventField<int> _count
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneQuantumCloudInteractionEvent.NativeFieldInfoPtr__count);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneQuantumCloudInteractionEvent.NativeFieldInfoPtr__count), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005D8D RID: 23949
		// (get) Token: 0x06012292 RID: 74386 RVA: 0x00490CFC File Offset: 0x0048EEFC
		// (set) Token: 0x06012293 RID: 74387 RVA: 0x0009ABC5 File Offset: 0x00098DC5
		public unsafe SceneAnalyticsEventData _sceneAnalyticsEvent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneQuantumCloudInteractionEvent.NativeFieldInfoPtr__sceneAnalyticsEvent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SceneAnalyticsEventData>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneQuantumCloudInteractionEvent.NativeFieldInfoPtr__sceneAnalyticsEvent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400BCF3 RID: 48371
		private static readonly IntPtr NativeFieldInfoPtr__uiSessionId;

		// Token: 0x0400BCF4 RID: 48372
		private static readonly IntPtr NativeFieldInfoPtr__interactionType;

		// Token: 0x0400BCF5 RID: 48373
		private static readonly IntPtr NativeFieldInfoPtr__itemName;

		// Token: 0x0400BCF6 RID: 48374
		private static readonly IntPtr NativeFieldInfoPtr__count;

		// Token: 0x0400BCF7 RID: 48375
		private static readonly IntPtr NativeFieldInfoPtr__sceneAnalyticsEvent;

		// Token: 0x0400BCF8 RID: 48376
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Guid_CloudInteractionType_String_Int32_0;

		// Token: 0x0400BCF9 RID: 48377
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Guid_CloudInteractionType_String_Int32_SceneAnalyticsEventData_0;

		// Token: 0x0400BCFA RID: 48378
		private static readonly IntPtr NativeMethodInfoPtr_AsString_Private_Static_String_CloudInteractionType_0;

		// Token: 0x0400BCFB RID: 48379
		private static readonly IntPtr NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0;

		// Token: 0x0400BCFC RID: 48380
		private static readonly IntPtr NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0;

		// Token: 0x02001912 RID: 6418
		[ObfuscatedName("MonomiPark.SlimeRancher.Analytics.Event.DroneQuantumCloudInteractionEvent+<>c")]
		[Serializable]
		public sealed class __c : Object
		{
			// Token: 0x0601A04C RID: 106572 RVA: 0x00609774 File Offset: 0x00607974
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<DroneQuantumCloudInteractionEvent.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DroneQuantumCloudInteractionEvent>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DroneQuantumCloudInteractionEvent.__c>.NativeClassPtr);
				DroneQuantumCloudInteractionEvent.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneQuantumCloudInteractionEvent.__c>.NativeClassPtr, "<>9");
				DroneQuantumCloudInteractionEvent.__c.NativeFieldInfoPtr___9__9_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneQuantumCloudInteractionEvent.__c>.NativeClassPtr, "<>9__9_0");
				DroneQuantumCloudInteractionEvent.__c.NativeFieldInfoPtr___9__9_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneQuantumCloudInteractionEvent.__c>.NativeClassPtr, "<>9__9_1");
				DroneQuantumCloudInteractionEvent.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneQuantumCloudInteractionEvent.__c>.NativeClassPtr, 100699214);
				DroneQuantumCloudInteractionEvent.__c.NativeMethodInfoPtr__GetBody_b__9_0_Internal_String_KeyValuePair_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneQuantumCloudInteractionEvent.__c>.NativeClassPtr, 100699215);
				DroneQuantumCloudInteractionEvent.__c.NativeMethodInfoPtr__GetBody_b__9_1_Internal_Object_KeyValuePair_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneQuantumCloudInteractionEvent.__c>.NativeClassPtr, 100699216);
			}

			// Token: 0x0601A04D RID: 106573 RVA: 0x00609818 File Offset: 0x00607A18
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneQuantumCloudInteractionEvent.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneQuantumCloudInteractionEvent.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601A04E RID: 106574 RVA: 0x00609854 File Offset: 0x00607A54
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 364826, XrefRangeEnd = 364827, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _GetBody_b__9_0(KeyValuePair<string, Object> key)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(key));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneQuantumCloudInteractionEvent.__c.NativeMethodInfoPtr__GetBody_b__9_0_Internal_String_KeyValuePair_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x0601A04F RID: 106575 RVA: 0x006098A4 File Offset: 0x00607AA4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 364827, XrefRangeEnd = 364828, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Object _GetBody_b__9_1(KeyValuePair<string, Object> value)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneQuantumCloudInteractionEvent.__c.NativeMethodInfoPtr__GetBody_b__9_1_Internal_Object_KeyValuePair_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}

			// Token: 0x0601A050 RID: 106576 RVA: 0x000D946A File Offset: 0x000D766A
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17008435 RID: 33845
			// (get) Token: 0x0601A051 RID: 106577 RVA: 0x006098FC File Offset: 0x00607AFC
			// (set) Token: 0x0601A052 RID: 106578 RVA: 0x000D9473 File Offset: 0x000D7673
			public unsafe static DroneQuantumCloudInteractionEvent.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(DroneQuantumCloudInteractionEvent.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<DroneQuantumCloudInteractionEvent.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DroneQuantumCloudInteractionEvent.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17008436 RID: 33846
			// (get) Token: 0x0601A053 RID: 106579 RVA: 0x00609924 File Offset: 0x00607B24
			// (set) Token: 0x0601A054 RID: 106580 RVA: 0x000D9485 File Offset: 0x000D7685
			public unsafe static Func<KeyValuePair<string, Object>, string> __9__9_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(DroneQuantumCloudInteractionEvent.__c.NativeFieldInfoPtr___9__9_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<string, Object>, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DroneQuantumCloudInteractionEvent.__c.NativeFieldInfoPtr___9__9_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17008437 RID: 33847
			// (get) Token: 0x0601A055 RID: 106581 RVA: 0x0060994C File Offset: 0x00607B4C
			// (set) Token: 0x0601A056 RID: 106582 RVA: 0x000D9497 File Offset: 0x000D7697
			public unsafe static Func<KeyValuePair<string, Object>, Object> __9__9_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(DroneQuantumCloudInteractionEvent.__c.NativeFieldInfoPtr___9__9_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<string, Object>, Object>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DroneQuantumCloudInteractionEvent.__c.NativeFieldInfoPtr___9__9_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04010C85 RID: 68741
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04010C86 RID: 68742
			private static readonly IntPtr NativeFieldInfoPtr___9__9_0;

			// Token: 0x04010C87 RID: 68743
			private static readonly IntPtr NativeFieldInfoPtr___9__9_1;

			// Token: 0x04010C88 RID: 68744
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04010C89 RID: 68745
			private static readonly IntPtr NativeMethodInfoPtr__GetBody_b__9_0_Internal_String_KeyValuePair_2_String_Object_0;

			// Token: 0x04010C8A RID: 68746
			private static readonly IntPtr NativeMethodInfoPtr__GetBody_b__9_1_Internal_Object_KeyValuePair_2_String_Object_0;
		}
	}
}
