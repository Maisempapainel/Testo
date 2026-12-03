using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace Il2CppMonomiPark.SlimeRancher.Analytics.Event
{
	// Token: 0x02000DD0 RID: 3536
	public class DroneMarketSoldAnalyticsEvent : Object
	{
		// Token: 0x06012269 RID: 74345 RVA: 0x00490414 File Offset: 0x0048E614
		// Note: this type is marked as 'beforefieldinit'.
		static DroneMarketSoldAnalyticsEvent()
		{
			Il2CppClassPointerStore<DroneMarketSoldAnalyticsEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Analytics.Event", "DroneMarketSoldAnalyticsEvent");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DroneMarketSoldAnalyticsEvent>.NativeClassPtr);
			DroneMarketSoldAnalyticsEvent.NativeFieldInfoPtr__soldSource = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneMarketSoldAnalyticsEvent>.NativeClassPtr, "_soldSource");
			DroneMarketSoldAnalyticsEvent.NativeFieldInfoPtr__name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneMarketSoldAnalyticsEvent>.NativeClassPtr, "_name");
			DroneMarketSoldAnalyticsEvent.NativeFieldInfoPtr__count = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneMarketSoldAnalyticsEvent>.NativeClassPtr, "_count");
			DroneMarketSoldAnalyticsEvent.NativeFieldInfoPtr__sceneAnalyticsEventData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneMarketSoldAnalyticsEvent>.NativeClassPtr, "_sceneAnalyticsEventData");
			DroneMarketSoldAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_String_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneMarketSoldAnalyticsEvent>.NativeClassPtr, 100699192);
			DroneMarketSoldAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_String_String_Int32_SceneAnalyticsEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneMarketSoldAnalyticsEvent>.NativeClassPtr, 100699193);
			DroneMarketSoldAnalyticsEvent.NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneMarketSoldAnalyticsEvent>.NativeClassPtr, 100699194);
			DroneMarketSoldAnalyticsEvent.NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneMarketSoldAnalyticsEvent>.NativeClassPtr, 100699195);
		}

		// Token: 0x0601226A RID: 74346 RVA: 0x004904E4 File Offset: 0x0048E6E4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 364632, RefRangeEnd = 364634, XrefRangeStart = 364599, XrefRangeEnd = 364632, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DroneMarketSoldAnalyticsEvent(string soldSource, string name, int count) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneMarketSoldAnalyticsEvent>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(soldSource);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneMarketSoldAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_String_String_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601226B RID: 74347 RVA: 0x00490550 File Offset: 0x0048E750
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 364634, XrefRangeEnd = 364666, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DroneMarketSoldAnalyticsEvent(string soldSource, string name, int count, SceneAnalyticsEventData sceneAnalyticsEventData) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneMarketSoldAnalyticsEvent>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(soldSource);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sceneAnalyticsEventData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneMarketSoldAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_String_String_Int32_SceneAnalyticsEventData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601226C RID: 74348 RVA: 0x004905D0 File Offset: 0x0048E7D0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 364666, XrefRangeEnd = 364668, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual string GetName()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneMarketSoldAnalyticsEvent.NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0601226D RID: 74349 RVA: 0x00490608 File Offset: 0x0048E808
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 364668, XrefRangeEnd = 364722, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Dictionary<string, Object> GetBody()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneMarketSoldAnalyticsEvent.NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Dictionary<string, Object>>(intPtr3) : null;
		}

		// Token: 0x0601226E RID: 74350 RVA: 0x0009AA55 File Offset: 0x00098C55
		public DroneMarketSoldAnalyticsEvent(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17005D82 RID: 23938
		// (get) Token: 0x0601226F RID: 74351 RVA: 0x00490648 File Offset: 0x0048E848
		// (set) Token: 0x06012270 RID: 74352 RVA: 0x0009AA5E File Offset: 0x00098C5E
		public unsafe AnalyticsEventField<string> _soldSource
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneMarketSoldAnalyticsEvent.NativeFieldInfoPtr__soldSource);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneMarketSoldAnalyticsEvent.NativeFieldInfoPtr__soldSource), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005D83 RID: 23939
		// (get) Token: 0x06012271 RID: 74353 RVA: 0x00490678 File Offset: 0x0048E878
		// (set) Token: 0x06012272 RID: 74354 RVA: 0x0009AA7D File Offset: 0x00098C7D
		public unsafe AnalyticsEventField<string> _name
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneMarketSoldAnalyticsEvent.NativeFieldInfoPtr__name);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneMarketSoldAnalyticsEvent.NativeFieldInfoPtr__name), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005D84 RID: 23940
		// (get) Token: 0x06012273 RID: 74355 RVA: 0x004906A8 File Offset: 0x0048E8A8
		// (set) Token: 0x06012274 RID: 74356 RVA: 0x0009AA9C File Offset: 0x00098C9C
		public unsafe AnalyticsEventField<int> _count
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneMarketSoldAnalyticsEvent.NativeFieldInfoPtr__count);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneMarketSoldAnalyticsEvent.NativeFieldInfoPtr__count), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005D85 RID: 23941
		// (get) Token: 0x06012275 RID: 74357 RVA: 0x004906D8 File Offset: 0x0048E8D8
		// (set) Token: 0x06012276 RID: 74358 RVA: 0x0009AABB File Offset: 0x00098CBB
		public unsafe SceneAnalyticsEventData _sceneAnalyticsEventData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneMarketSoldAnalyticsEvent.NativeFieldInfoPtr__sceneAnalyticsEventData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SceneAnalyticsEventData>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneMarketSoldAnalyticsEvent.NativeFieldInfoPtr__sceneAnalyticsEventData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400BCE0 RID: 48352
		private static readonly IntPtr NativeFieldInfoPtr__soldSource;

		// Token: 0x0400BCE1 RID: 48353
		private static readonly IntPtr NativeFieldInfoPtr__name;

		// Token: 0x0400BCE2 RID: 48354
		private static readonly IntPtr NativeFieldInfoPtr__count;

		// Token: 0x0400BCE3 RID: 48355
		private static readonly IntPtr NativeFieldInfoPtr__sceneAnalyticsEventData;

		// Token: 0x0400BCE4 RID: 48356
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_String_Int32_0;

		// Token: 0x0400BCE5 RID: 48357
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_String_Int32_SceneAnalyticsEventData_0;

		// Token: 0x0400BCE6 RID: 48358
		private static readonly IntPtr NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0;

		// Token: 0x0400BCE7 RID: 48359
		private static readonly IntPtr NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0;

		// Token: 0x02001910 RID: 6416
		[ObfuscatedName("MonomiPark.SlimeRancher.Analytics.Event.DroneMarketSoldAnalyticsEvent+<>c")]
		[Serializable]
		public sealed class __c : Object
		{
			// Token: 0x0601A036 RID: 106550 RVA: 0x00609374 File Offset: 0x00607574
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<DroneMarketSoldAnalyticsEvent.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DroneMarketSoldAnalyticsEvent>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DroneMarketSoldAnalyticsEvent.__c>.NativeClassPtr);
				DroneMarketSoldAnalyticsEvent.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneMarketSoldAnalyticsEvent.__c>.NativeClassPtr, "<>9");
				DroneMarketSoldAnalyticsEvent.__c.NativeFieldInfoPtr___9__7_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneMarketSoldAnalyticsEvent.__c>.NativeClassPtr, "<>9__7_0");
				DroneMarketSoldAnalyticsEvent.__c.NativeFieldInfoPtr___9__7_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneMarketSoldAnalyticsEvent.__c>.NativeClassPtr, "<>9__7_1");
				DroneMarketSoldAnalyticsEvent.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneMarketSoldAnalyticsEvent.__c>.NativeClassPtr, 100699197);
				DroneMarketSoldAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__7_0_Internal_String_KeyValuePair_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneMarketSoldAnalyticsEvent.__c>.NativeClassPtr, 100699198);
				DroneMarketSoldAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__7_1_Internal_Object_KeyValuePair_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneMarketSoldAnalyticsEvent.__c>.NativeClassPtr, 100699199);
			}

			// Token: 0x0601A037 RID: 106551 RVA: 0x00609418 File Offset: 0x00607618
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneMarketSoldAnalyticsEvent.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneMarketSoldAnalyticsEvent.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601A038 RID: 106552 RVA: 0x00609454 File Offset: 0x00607654
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 364597, XrefRangeEnd = 364598, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _GetBody_b__7_0(KeyValuePair<string, Object> k)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(k));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneMarketSoldAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__7_0_Internal_String_KeyValuePair_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x0601A039 RID: 106553 RVA: 0x006094A4 File Offset: 0x006076A4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 364598, XrefRangeEnd = 364599, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Object _GetBody_b__7_1(KeyValuePair<string, Object> v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(v));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneMarketSoldAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__7_1_Internal_Object_KeyValuePair_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}

			// Token: 0x0601A03A RID: 106554 RVA: 0x000D93EC File Offset: 0x000D75EC
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x1700842F RID: 33839
			// (get) Token: 0x0601A03B RID: 106555 RVA: 0x006094FC File Offset: 0x006076FC
			// (set) Token: 0x0601A03C RID: 106556 RVA: 0x000D93F5 File Offset: 0x000D75F5
			public unsafe static DroneMarketSoldAnalyticsEvent.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(DroneMarketSoldAnalyticsEvent.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<DroneMarketSoldAnalyticsEvent.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DroneMarketSoldAnalyticsEvent.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17008430 RID: 33840
			// (get) Token: 0x0601A03D RID: 106557 RVA: 0x00609524 File Offset: 0x00607724
			// (set) Token: 0x0601A03E RID: 106558 RVA: 0x000D9407 File Offset: 0x000D7607
			public unsafe static Func<KeyValuePair<string, Object>, string> __9__7_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(DroneMarketSoldAnalyticsEvent.__c.NativeFieldInfoPtr___9__7_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<string, Object>, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DroneMarketSoldAnalyticsEvent.__c.NativeFieldInfoPtr___9__7_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17008431 RID: 33841
			// (get) Token: 0x0601A03F RID: 106559 RVA: 0x0060954C File Offset: 0x0060774C
			// (set) Token: 0x0601A040 RID: 106560 RVA: 0x000D9419 File Offset: 0x000D7619
			public unsafe static Func<KeyValuePair<string, Object>, Object> __9__7_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(DroneMarketSoldAnalyticsEvent.__c.NativeFieldInfoPtr___9__7_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<string, Object>, Object>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DroneMarketSoldAnalyticsEvent.__c.NativeFieldInfoPtr___9__7_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04010C79 RID: 68729
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04010C7A RID: 68730
			private static readonly IntPtr NativeFieldInfoPtr___9__7_0;

			// Token: 0x04010C7B RID: 68731
			private static readonly IntPtr NativeFieldInfoPtr___9__7_1;

			// Token: 0x04010C7C RID: 68732
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04010C7D RID: 68733
			private static readonly IntPtr NativeMethodInfoPtr__GetBody_b__7_0_Internal_String_KeyValuePair_2_String_Object_0;

			// Token: 0x04010C7E RID: 68734
			private static readonly IntPtr NativeMethodInfoPtr__GetBody_b__7_1_Internal_Object_KeyValuePair_2_String_Object_0;
		}
	}
}
