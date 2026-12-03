using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace Il2CppMonomiPark.SlimeRancher.Analytics.Event
{
	// Token: 0x02000DD5 RID: 3541
	public class DroneRefineryAddedAnalyticsEvent : Object
	{
		// Token: 0x060122A6 RID: 74406 RVA: 0x004910E0 File Offset: 0x0048F2E0
		// Note: this type is marked as 'beforefieldinit'.
		static DroneRefineryAddedAnalyticsEvent()
		{
			Il2CppClassPointerStore<DroneRefineryAddedAnalyticsEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Analytics.Event", "DroneRefineryAddedAnalyticsEvent");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DroneRefineryAddedAnalyticsEvent>.NativeClassPtr);
			DroneRefineryAddedAnalyticsEvent.NativeFieldInfoPtr__refinedSource = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneRefineryAddedAnalyticsEvent>.NativeClassPtr, "_refinedSource");
			DroneRefineryAddedAnalyticsEvent.NativeFieldInfoPtr__name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneRefineryAddedAnalyticsEvent>.NativeClassPtr, "_name");
			DroneRefineryAddedAnalyticsEvent.NativeFieldInfoPtr__count = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneRefineryAddedAnalyticsEvent>.NativeClassPtr, "_count");
			DroneRefineryAddedAnalyticsEvent.NativeFieldInfoPtr__sceneAnalyticsEventData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneRefineryAddedAnalyticsEvent>.NativeClassPtr, "_sceneAnalyticsEventData");
			DroneRefineryAddedAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_String_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneRefineryAddedAnalyticsEvent>.NativeClassPtr, 100699225);
			DroneRefineryAddedAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_String_String_Int32_SceneAnalyticsEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneRefineryAddedAnalyticsEvent>.NativeClassPtr, 100699226);
			DroneRefineryAddedAnalyticsEvent.NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneRefineryAddedAnalyticsEvent>.NativeClassPtr, 100699227);
			DroneRefineryAddedAnalyticsEvent.NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneRefineryAddedAnalyticsEvent>.NativeClassPtr, 100699228);
		}

		// Token: 0x060122A7 RID: 74407 RVA: 0x004911B0 File Offset: 0x0048F3B0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 365093, RefRangeEnd = 365095, XrefRangeStart = 365060, XrefRangeEnd = 365093, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DroneRefineryAddedAnalyticsEvent(string soldSource, string name, int count) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneRefineryAddedAnalyticsEvent>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(soldSource);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneRefineryAddedAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_String_String_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060122A8 RID: 74408 RVA: 0x0049121C File Offset: 0x0048F41C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 365095, XrefRangeEnd = 365127, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DroneRefineryAddedAnalyticsEvent(string soldSource, string name, int count, SceneAnalyticsEventData sceneAnalyticsEventData) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneRefineryAddedAnalyticsEvent>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(soldSource);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sceneAnalyticsEventData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneRefineryAddedAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_String_String_Int32_SceneAnalyticsEventData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060122A9 RID: 74409 RVA: 0x0049129C File Offset: 0x0048F49C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 365127, XrefRangeEnd = 365129, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual string GetName()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneRefineryAddedAnalyticsEvent.NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060122AA RID: 74410 RVA: 0x004912D4 File Offset: 0x0048F4D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 365129, XrefRangeEnd = 365183, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Dictionary<string, Object> GetBody()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneRefineryAddedAnalyticsEvent.NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Dictionary<string, Object>>(intPtr3) : null;
		}

		// Token: 0x060122AB RID: 74411 RVA: 0x0009ACA7 File Offset: 0x00098EA7
		public DroneRefineryAddedAnalyticsEvent(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17005D94 RID: 23956
		// (get) Token: 0x060122AC RID: 74412 RVA: 0x00491314 File Offset: 0x0048F514
		// (set) Token: 0x060122AD RID: 74413 RVA: 0x0009ACB0 File Offset: 0x00098EB0
		public unsafe AnalyticsEventField<string> _refinedSource
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneRefineryAddedAnalyticsEvent.NativeFieldInfoPtr__refinedSource);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneRefineryAddedAnalyticsEvent.NativeFieldInfoPtr__refinedSource), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005D95 RID: 23957
		// (get) Token: 0x060122AE RID: 74414 RVA: 0x00491344 File Offset: 0x0048F544
		// (set) Token: 0x060122AF RID: 74415 RVA: 0x0009ACCF File Offset: 0x00098ECF
		public unsafe AnalyticsEventField<string> _name
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneRefineryAddedAnalyticsEvent.NativeFieldInfoPtr__name);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneRefineryAddedAnalyticsEvent.NativeFieldInfoPtr__name), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005D96 RID: 23958
		// (get) Token: 0x060122B0 RID: 74416 RVA: 0x00491374 File Offset: 0x0048F574
		// (set) Token: 0x060122B1 RID: 74417 RVA: 0x0009ACEE File Offset: 0x00098EEE
		public unsafe AnalyticsEventField<int> _count
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneRefineryAddedAnalyticsEvent.NativeFieldInfoPtr__count);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneRefineryAddedAnalyticsEvent.NativeFieldInfoPtr__count), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005D97 RID: 23959
		// (get) Token: 0x060122B2 RID: 74418 RVA: 0x004913A4 File Offset: 0x0048F5A4
		// (set) Token: 0x060122B3 RID: 74419 RVA: 0x0009AD0D File Offset: 0x00098F0D
		public unsafe SceneAnalyticsEventData _sceneAnalyticsEventData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneRefineryAddedAnalyticsEvent.NativeFieldInfoPtr__sceneAnalyticsEventData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SceneAnalyticsEventData>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneRefineryAddedAnalyticsEvent.NativeFieldInfoPtr__sceneAnalyticsEventData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400BD07 RID: 48391
		private static readonly IntPtr NativeFieldInfoPtr__refinedSource;

		// Token: 0x0400BD08 RID: 48392
		private static readonly IntPtr NativeFieldInfoPtr__name;

		// Token: 0x0400BD09 RID: 48393
		private static readonly IntPtr NativeFieldInfoPtr__count;

		// Token: 0x0400BD0A RID: 48394
		private static readonly IntPtr NativeFieldInfoPtr__sceneAnalyticsEventData;

		// Token: 0x0400BD0B RID: 48395
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_String_Int32_0;

		// Token: 0x0400BD0C RID: 48396
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_String_Int32_SceneAnalyticsEventData_0;

		// Token: 0x0400BD0D RID: 48397
		private static readonly IntPtr NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0;

		// Token: 0x0400BD0E RID: 48398
		private static readonly IntPtr NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0;

		// Token: 0x02001914 RID: 6420
		[ObfuscatedName("MonomiPark.SlimeRancher.Analytics.Event.DroneRefineryAddedAnalyticsEvent+<>c")]
		[Serializable]
		public sealed class __c : Object
		{
			// Token: 0x0601A062 RID: 106594 RVA: 0x00609B74 File Offset: 0x00607D74
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<DroneRefineryAddedAnalyticsEvent.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DroneRefineryAddedAnalyticsEvent>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DroneRefineryAddedAnalyticsEvent.__c>.NativeClassPtr);
				DroneRefineryAddedAnalyticsEvent.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneRefineryAddedAnalyticsEvent.__c>.NativeClassPtr, "<>9");
				DroneRefineryAddedAnalyticsEvent.__c.NativeFieldInfoPtr___9__7_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneRefineryAddedAnalyticsEvent.__c>.NativeClassPtr, "<>9__7_0");
				DroneRefineryAddedAnalyticsEvent.__c.NativeFieldInfoPtr___9__7_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneRefineryAddedAnalyticsEvent.__c>.NativeClassPtr, "<>9__7_1");
				DroneRefineryAddedAnalyticsEvent.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneRefineryAddedAnalyticsEvent.__c>.NativeClassPtr, 100699230);
				DroneRefineryAddedAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__7_0_Internal_String_KeyValuePair_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneRefineryAddedAnalyticsEvent.__c>.NativeClassPtr, 100699231);
				DroneRefineryAddedAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__7_1_Internal_Object_KeyValuePair_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneRefineryAddedAnalyticsEvent.__c>.NativeClassPtr, 100699232);
			}

			// Token: 0x0601A063 RID: 106595 RVA: 0x00609C18 File Offset: 0x00607E18
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneRefineryAddedAnalyticsEvent.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneRefineryAddedAnalyticsEvent.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601A064 RID: 106596 RVA: 0x00609C54 File Offset: 0x00607E54
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 365058, XrefRangeEnd = 365059, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _GetBody_b__7_0(KeyValuePair<string, Object> k)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(k));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneRefineryAddedAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__7_0_Internal_String_KeyValuePair_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x0601A065 RID: 106597 RVA: 0x00609CA4 File Offset: 0x00607EA4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 365059, XrefRangeEnd = 365060, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Object _GetBody_b__7_1(KeyValuePair<string, Object> v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(v));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneRefineryAddedAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__7_1_Internal_Object_KeyValuePair_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}

			// Token: 0x0601A066 RID: 106598 RVA: 0x000D94E8 File Offset: 0x000D76E8
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x1700843B RID: 33851
			// (get) Token: 0x0601A067 RID: 106599 RVA: 0x00609CFC File Offset: 0x00607EFC
			// (set) Token: 0x0601A068 RID: 106600 RVA: 0x000D94F1 File Offset: 0x000D76F1
			public unsafe static DroneRefineryAddedAnalyticsEvent.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(DroneRefineryAddedAnalyticsEvent.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<DroneRefineryAddedAnalyticsEvent.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DroneRefineryAddedAnalyticsEvent.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700843C RID: 33852
			// (get) Token: 0x0601A069 RID: 106601 RVA: 0x00609D24 File Offset: 0x00607F24
			// (set) Token: 0x0601A06A RID: 106602 RVA: 0x000D9503 File Offset: 0x000D7703
			public unsafe static Func<KeyValuePair<string, Object>, string> __9__7_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(DroneRefineryAddedAnalyticsEvent.__c.NativeFieldInfoPtr___9__7_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<string, Object>, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DroneRefineryAddedAnalyticsEvent.__c.NativeFieldInfoPtr___9__7_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700843D RID: 33853
			// (get) Token: 0x0601A06B RID: 106603 RVA: 0x00609D4C File Offset: 0x00607F4C
			// (set) Token: 0x0601A06C RID: 106604 RVA: 0x000D9515 File Offset: 0x000D7715
			public unsafe static Func<KeyValuePair<string, Object>, Object> __9__7_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(DroneRefineryAddedAnalyticsEvent.__c.NativeFieldInfoPtr___9__7_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<string, Object>, Object>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DroneRefineryAddedAnalyticsEvent.__c.NativeFieldInfoPtr___9__7_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04010C91 RID: 68753
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04010C92 RID: 68754
			private static readonly IntPtr NativeFieldInfoPtr___9__7_0;

			// Token: 0x04010C93 RID: 68755
			private static readonly IntPtr NativeFieldInfoPtr___9__7_1;

			// Token: 0x04010C94 RID: 68756
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04010C95 RID: 68757
			private static readonly IntPtr NativeMethodInfoPtr__GetBody_b__7_0_Internal_String_KeyValuePair_2_String_Object_0;

			// Token: 0x04010C96 RID: 68758
			private static readonly IntPtr NativeMethodInfoPtr__GetBody_b__7_1_Internal_Object_KeyValuePair_2_String_Object_0;
		}
	}
}
