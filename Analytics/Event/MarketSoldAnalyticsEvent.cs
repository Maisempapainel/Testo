using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace Il2CppMonomiPark.SlimeRancher.Analytics.Event
{
	// Token: 0x02000DE5 RID: 3557
	public class MarketSoldAnalyticsEvent : Object
	{
		// Token: 0x0601237A RID: 74618 RVA: 0x00493D54 File Offset: 0x00491F54
		// Note: this type is marked as 'beforefieldinit'.
		static MarketSoldAnalyticsEvent()
		{
			Il2CppClassPointerStore<MarketSoldAnalyticsEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Analytics.Event", "MarketSoldAnalyticsEvent");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MarketSoldAnalyticsEvent>.NativeClassPtr);
			MarketSoldAnalyticsEvent.NativeFieldInfoPtr__name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MarketSoldAnalyticsEvent>.NativeClassPtr, "_name");
			MarketSoldAnalyticsEvent.NativeFieldInfoPtr__count = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MarketSoldAnalyticsEvent>.NativeClassPtr, "_count");
			MarketSoldAnalyticsEvent.NativeFieldInfoPtr__sceneAnalyticsEventData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MarketSoldAnalyticsEvent>.NativeClassPtr, "_sceneAnalyticsEventData");
			MarketSoldAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MarketSoldAnalyticsEvent>.NativeClassPtr, 100699341);
			MarketSoldAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_String_Int32_SceneAnalyticsEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MarketSoldAnalyticsEvent>.NativeClassPtr, 100699342);
			MarketSoldAnalyticsEvent.NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MarketSoldAnalyticsEvent>.NativeClassPtr, 100699343);
			MarketSoldAnalyticsEvent.NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MarketSoldAnalyticsEvent>.NativeClassPtr, 100699344);
		}

		// Token: 0x0601237B RID: 74619 RVA: 0x00493E10 File Offset: 0x00492010
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 366648, RefRangeEnd = 366649, XrefRangeStart = 366623, XrefRangeEnd = 366648, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MarketSoldAnalyticsEvent(string name, int count) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MarketSoldAnalyticsEvent>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MarketSoldAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_String_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601237C RID: 74620 RVA: 0x00493E6C File Offset: 0x0049206C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 366649, XrefRangeEnd = 366673, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MarketSoldAnalyticsEvent(string name, int count, SceneAnalyticsEventData sceneAnalyticsEventData) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MarketSoldAnalyticsEvent>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sceneAnalyticsEventData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MarketSoldAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_String_Int32_SceneAnalyticsEventData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601237D RID: 74621 RVA: 0x00493ED8 File Offset: 0x004920D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 366673, XrefRangeEnd = 366675, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual string GetName()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MarketSoldAnalyticsEvent.NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0601237E RID: 74622 RVA: 0x00493F10 File Offset: 0x00492110
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 366675, XrefRangeEnd = 366725, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Dictionary<string, Object> GetBody()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MarketSoldAnalyticsEvent.NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Dictionary<string, Object>>(intPtr3) : null;
		}

		// Token: 0x0601237F RID: 74623 RVA: 0x0009B47B File Offset: 0x0009967B
		public MarketSoldAnalyticsEvent(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17005DD0 RID: 24016
		// (get) Token: 0x06012380 RID: 74624 RVA: 0x00493F50 File Offset: 0x00492150
		// (set) Token: 0x06012381 RID: 74625 RVA: 0x0009B484 File Offset: 0x00099684
		public unsafe AnalyticsEventField<string> _name
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MarketSoldAnalyticsEvent.NativeFieldInfoPtr__name);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MarketSoldAnalyticsEvent.NativeFieldInfoPtr__name), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005DD1 RID: 24017
		// (get) Token: 0x06012382 RID: 74626 RVA: 0x00493F80 File Offset: 0x00492180
		// (set) Token: 0x06012383 RID: 74627 RVA: 0x0009B4A3 File Offset: 0x000996A3
		public unsafe AnalyticsEventField<int> _count
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MarketSoldAnalyticsEvent.NativeFieldInfoPtr__count);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MarketSoldAnalyticsEvent.NativeFieldInfoPtr__count), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005DD2 RID: 24018
		// (get) Token: 0x06012384 RID: 74628 RVA: 0x00493FB0 File Offset: 0x004921B0
		// (set) Token: 0x06012385 RID: 74629 RVA: 0x0009B4C2 File Offset: 0x000996C2
		public unsafe SceneAnalyticsEventData _sceneAnalyticsEventData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MarketSoldAnalyticsEvent.NativeFieldInfoPtr__sceneAnalyticsEventData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SceneAnalyticsEventData>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MarketSoldAnalyticsEvent.NativeFieldInfoPtr__sceneAnalyticsEventData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400BD7F RID: 48511
		private static readonly IntPtr NativeFieldInfoPtr__name;

		// Token: 0x0400BD80 RID: 48512
		private static readonly IntPtr NativeFieldInfoPtr__count;

		// Token: 0x0400BD81 RID: 48513
		private static readonly IntPtr NativeFieldInfoPtr__sceneAnalyticsEventData;

		// Token: 0x0400BD82 RID: 48514
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_Int32_0;

		// Token: 0x0400BD83 RID: 48515
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_Int32_SceneAnalyticsEventData_0;

		// Token: 0x0400BD84 RID: 48516
		private static readonly IntPtr NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0;

		// Token: 0x0400BD85 RID: 48517
		private static readonly IntPtr NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0;

		// Token: 0x02001922 RID: 6434
		[ObfuscatedName("MonomiPark.SlimeRancher.Analytics.Event.MarketSoldAnalyticsEvent+<>c")]
		[Serializable]
		public sealed class __c : Object
		{
			// Token: 0x0601A0FC RID: 106748 RVA: 0x0060B774 File Offset: 0x00609974
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<MarketSoldAnalyticsEvent.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MarketSoldAnalyticsEvent>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MarketSoldAnalyticsEvent.__c>.NativeClassPtr);
				MarketSoldAnalyticsEvent.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MarketSoldAnalyticsEvent.__c>.NativeClassPtr, "<>9");
				MarketSoldAnalyticsEvent.__c.NativeFieldInfoPtr___9__6_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MarketSoldAnalyticsEvent.__c>.NativeClassPtr, "<>9__6_0");
				MarketSoldAnalyticsEvent.__c.NativeFieldInfoPtr___9__6_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MarketSoldAnalyticsEvent.__c>.NativeClassPtr, "<>9__6_1");
				MarketSoldAnalyticsEvent.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MarketSoldAnalyticsEvent.__c>.NativeClassPtr, 100699346);
				MarketSoldAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__6_0_Internal_String_KeyValuePair_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MarketSoldAnalyticsEvent.__c>.NativeClassPtr, 100699347);
				MarketSoldAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__6_1_Internal_Object_KeyValuePair_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MarketSoldAnalyticsEvent.__c>.NativeClassPtr, 100699348);
			}

			// Token: 0x0601A0FD RID: 106749 RVA: 0x0060B818 File Offset: 0x00609A18
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MarketSoldAnalyticsEvent.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MarketSoldAnalyticsEvent.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601A0FE RID: 106750 RVA: 0x0060B854 File Offset: 0x00609A54
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 366621, XrefRangeEnd = 366622, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _GetBody_b__6_0(KeyValuePair<string, Object> k)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(k));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MarketSoldAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__6_0_Internal_String_KeyValuePair_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x0601A0FF RID: 106751 RVA: 0x0060B8A4 File Offset: 0x00609AA4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 366622, XrefRangeEnd = 366623, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Object _GetBody_b__6_1(KeyValuePair<string, Object> v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(v));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MarketSoldAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__6_1_Internal_Object_KeyValuePair_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}

			// Token: 0x0601A100 RID: 106752 RVA: 0x000D985A File Offset: 0x000D7A5A
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17008465 RID: 33893
			// (get) Token: 0x0601A101 RID: 106753 RVA: 0x0060B8FC File Offset: 0x00609AFC
			// (set) Token: 0x0601A102 RID: 106754 RVA: 0x000D9863 File Offset: 0x000D7A63
			public unsafe static MarketSoldAnalyticsEvent.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(MarketSoldAnalyticsEvent.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<MarketSoldAnalyticsEvent.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(MarketSoldAnalyticsEvent.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17008466 RID: 33894
			// (get) Token: 0x0601A103 RID: 106755 RVA: 0x0060B924 File Offset: 0x00609B24
			// (set) Token: 0x0601A104 RID: 106756 RVA: 0x000D9875 File Offset: 0x000D7A75
			public unsafe static Func<KeyValuePair<string, Object>, string> __9__6_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(MarketSoldAnalyticsEvent.__c.NativeFieldInfoPtr___9__6_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<string, Object>, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(MarketSoldAnalyticsEvent.__c.NativeFieldInfoPtr___9__6_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17008467 RID: 33895
			// (get) Token: 0x0601A105 RID: 106757 RVA: 0x0060B94C File Offset: 0x00609B4C
			// (set) Token: 0x0601A106 RID: 106758 RVA: 0x000D9887 File Offset: 0x000D7A87
			public unsafe static Func<KeyValuePair<string, Object>, Object> __9__6_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(MarketSoldAnalyticsEvent.__c.NativeFieldInfoPtr___9__6_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<string, Object>, Object>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(MarketSoldAnalyticsEvent.__c.NativeFieldInfoPtr___9__6_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04010CE5 RID: 68837
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04010CE6 RID: 68838
			private static readonly IntPtr NativeFieldInfoPtr___9__6_0;

			// Token: 0x04010CE7 RID: 68839
			private static readonly IntPtr NativeFieldInfoPtr___9__6_1;

			// Token: 0x04010CE8 RID: 68840
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04010CE9 RID: 68841
			private static readonly IntPtr NativeMethodInfoPtr__GetBody_b__6_0_Internal_String_KeyValuePair_2_String_Object_0;

			// Token: 0x04010CEA RID: 68842
			private static readonly IntPtr NativeMethodInfoPtr__GetBody_b__6_1_Internal_Object_KeyValuePair_2_String_Object_0;
		}
	}
}
