using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace Il2CppMonomiPark.SlimeRancher.Analytics.Event
{
	// Token: 0x02000DCF RID: 3535
	public class DroneFuelSpentAnalyticsEvent : Object
	{
		// Token: 0x0601225B RID: 74331 RVA: 0x00490120 File Offset: 0x0048E320
		// Note: this type is marked as 'beforefieldinit'.
		static DroneFuelSpentAnalyticsEvent()
		{
			Il2CppClassPointerStore<DroneFuelSpentAnalyticsEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Analytics.Event", "DroneFuelSpentAnalyticsEvent");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DroneFuelSpentAnalyticsEvent>.NativeClassPtr);
			DroneFuelSpentAnalyticsEvent.NativeFieldInfoPtr__droneType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneFuelSpentAnalyticsEvent>.NativeClassPtr, "_droneType");
			DroneFuelSpentAnalyticsEvent.NativeFieldInfoPtr__name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneFuelSpentAnalyticsEvent>.NativeClassPtr, "_name");
			DroneFuelSpentAnalyticsEvent.NativeFieldInfoPtr__count = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneFuelSpentAnalyticsEvent>.NativeClassPtr, "_count");
			DroneFuelSpentAnalyticsEvent.NativeFieldInfoPtr__sceneAnalyticsEventData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneFuelSpentAnalyticsEvent>.NativeClassPtr, "_sceneAnalyticsEventData");
			DroneFuelSpentAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_String_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneFuelSpentAnalyticsEvent>.NativeClassPtr, 100699184);
			DroneFuelSpentAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_String_String_Int32_SceneAnalyticsEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneFuelSpentAnalyticsEvent>.NativeClassPtr, 100699185);
			DroneFuelSpentAnalyticsEvent.NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneFuelSpentAnalyticsEvent>.NativeClassPtr, 100699186);
			DroneFuelSpentAnalyticsEvent.NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneFuelSpentAnalyticsEvent>.NativeClassPtr, 100699187);
		}

		// Token: 0x0601225C RID: 74332 RVA: 0x004901F0 File Offset: 0x0048E3F0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 364507, RefRangeEnd = 364509, XrefRangeStart = 364474, XrefRangeEnd = 364507, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DroneFuelSpentAnalyticsEvent(string droneType, string name, int count) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneFuelSpentAnalyticsEvent>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(droneType);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneFuelSpentAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_String_String_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601225D RID: 74333 RVA: 0x0049025C File Offset: 0x0048E45C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 364509, XrefRangeEnd = 364541, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DroneFuelSpentAnalyticsEvent(string droneType, string name, int count, SceneAnalyticsEventData sceneAnalyticsEventData) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneFuelSpentAnalyticsEvent>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(droneType);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sceneAnalyticsEventData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneFuelSpentAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_String_String_Int32_SceneAnalyticsEventData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601225E RID: 74334 RVA: 0x004902DC File Offset: 0x0048E4DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 364541, XrefRangeEnd = 364543, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual string GetName()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneFuelSpentAnalyticsEvent.NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0601225F RID: 74335 RVA: 0x00490314 File Offset: 0x0048E514
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 364543, XrefRangeEnd = 364597, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Dictionary<string, Object> GetBody()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneFuelSpentAnalyticsEvent.NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Dictionary<string, Object>>(intPtr3) : null;
		}

		// Token: 0x06012260 RID: 74336 RVA: 0x0009A9D0 File Offset: 0x00098BD0
		public DroneFuelSpentAnalyticsEvent(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17005D7E RID: 23934
		// (get) Token: 0x06012261 RID: 74337 RVA: 0x00490354 File Offset: 0x0048E554
		// (set) Token: 0x06012262 RID: 74338 RVA: 0x0009A9D9 File Offset: 0x00098BD9
		public unsafe AnalyticsEventField<string> _droneType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneFuelSpentAnalyticsEvent.NativeFieldInfoPtr__droneType);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneFuelSpentAnalyticsEvent.NativeFieldInfoPtr__droneType), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005D7F RID: 23935
		// (get) Token: 0x06012263 RID: 74339 RVA: 0x00490384 File Offset: 0x0048E584
		// (set) Token: 0x06012264 RID: 74340 RVA: 0x0009A9F8 File Offset: 0x00098BF8
		public unsafe AnalyticsEventField<string> _name
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneFuelSpentAnalyticsEvent.NativeFieldInfoPtr__name);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneFuelSpentAnalyticsEvent.NativeFieldInfoPtr__name), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005D80 RID: 23936
		// (get) Token: 0x06012265 RID: 74341 RVA: 0x004903B4 File Offset: 0x0048E5B4
		// (set) Token: 0x06012266 RID: 74342 RVA: 0x0009AA17 File Offset: 0x00098C17
		public unsafe AnalyticsEventField<int> _count
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneFuelSpentAnalyticsEvent.NativeFieldInfoPtr__count);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneFuelSpentAnalyticsEvent.NativeFieldInfoPtr__count), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005D81 RID: 23937
		// (get) Token: 0x06012267 RID: 74343 RVA: 0x004903E4 File Offset: 0x0048E5E4
		// (set) Token: 0x06012268 RID: 74344 RVA: 0x0009AA36 File Offset: 0x00098C36
		public unsafe SceneAnalyticsEventData _sceneAnalyticsEventData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneFuelSpentAnalyticsEvent.NativeFieldInfoPtr__sceneAnalyticsEventData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SceneAnalyticsEventData>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneFuelSpentAnalyticsEvent.NativeFieldInfoPtr__sceneAnalyticsEventData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400BCD8 RID: 48344
		private static readonly IntPtr NativeFieldInfoPtr__droneType;

		// Token: 0x0400BCD9 RID: 48345
		private static readonly IntPtr NativeFieldInfoPtr__name;

		// Token: 0x0400BCDA RID: 48346
		private static readonly IntPtr NativeFieldInfoPtr__count;

		// Token: 0x0400BCDB RID: 48347
		private static readonly IntPtr NativeFieldInfoPtr__sceneAnalyticsEventData;

		// Token: 0x0400BCDC RID: 48348
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_String_Int32_0;

		// Token: 0x0400BCDD RID: 48349
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_String_Int32_SceneAnalyticsEventData_0;

		// Token: 0x0400BCDE RID: 48350
		private static readonly IntPtr NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0;

		// Token: 0x0400BCDF RID: 48351
		private static readonly IntPtr NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0;

		// Token: 0x0200190F RID: 6415
		[ObfuscatedName("MonomiPark.SlimeRancher.Analytics.Event.DroneFuelSpentAnalyticsEvent+<>c")]
		[Serializable]
		public sealed class __c : Object
		{
			// Token: 0x0601A02B RID: 106539 RVA: 0x00609174 File Offset: 0x00607374
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<DroneFuelSpentAnalyticsEvent.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DroneFuelSpentAnalyticsEvent>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DroneFuelSpentAnalyticsEvent.__c>.NativeClassPtr);
				DroneFuelSpentAnalyticsEvent.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneFuelSpentAnalyticsEvent.__c>.NativeClassPtr, "<>9");
				DroneFuelSpentAnalyticsEvent.__c.NativeFieldInfoPtr___9__7_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneFuelSpentAnalyticsEvent.__c>.NativeClassPtr, "<>9__7_0");
				DroneFuelSpentAnalyticsEvent.__c.NativeFieldInfoPtr___9__7_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneFuelSpentAnalyticsEvent.__c>.NativeClassPtr, "<>9__7_1");
				DroneFuelSpentAnalyticsEvent.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneFuelSpentAnalyticsEvent.__c>.NativeClassPtr, 100699189);
				DroneFuelSpentAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__7_0_Internal_String_KeyValuePair_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneFuelSpentAnalyticsEvent.__c>.NativeClassPtr, 100699190);
				DroneFuelSpentAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__7_1_Internal_Object_KeyValuePair_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneFuelSpentAnalyticsEvent.__c>.NativeClassPtr, 100699191);
			}

			// Token: 0x0601A02C RID: 106540 RVA: 0x00609218 File Offset: 0x00607418
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneFuelSpentAnalyticsEvent.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneFuelSpentAnalyticsEvent.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601A02D RID: 106541 RVA: 0x00609254 File Offset: 0x00607454
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 364472, XrefRangeEnd = 364473, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _GetBody_b__7_0(KeyValuePair<string, Object> k)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(k));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneFuelSpentAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__7_0_Internal_String_KeyValuePair_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x0601A02E RID: 106542 RVA: 0x006092A4 File Offset: 0x006074A4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 364473, XrefRangeEnd = 364474, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Object _GetBody_b__7_1(KeyValuePair<string, Object> v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(v));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneFuelSpentAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__7_1_Internal_Object_KeyValuePair_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}

			// Token: 0x0601A02F RID: 106543 RVA: 0x000D93AD File Offset: 0x000D75AD
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x1700842C RID: 33836
			// (get) Token: 0x0601A030 RID: 106544 RVA: 0x006092FC File Offset: 0x006074FC
			// (set) Token: 0x0601A031 RID: 106545 RVA: 0x000D93B6 File Offset: 0x000D75B6
			public unsafe static DroneFuelSpentAnalyticsEvent.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(DroneFuelSpentAnalyticsEvent.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<DroneFuelSpentAnalyticsEvent.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DroneFuelSpentAnalyticsEvent.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700842D RID: 33837
			// (get) Token: 0x0601A032 RID: 106546 RVA: 0x00609324 File Offset: 0x00607524
			// (set) Token: 0x0601A033 RID: 106547 RVA: 0x000D93C8 File Offset: 0x000D75C8
			public unsafe static Func<KeyValuePair<string, Object>, string> __9__7_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(DroneFuelSpentAnalyticsEvent.__c.NativeFieldInfoPtr___9__7_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<string, Object>, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DroneFuelSpentAnalyticsEvent.__c.NativeFieldInfoPtr___9__7_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700842E RID: 33838
			// (get) Token: 0x0601A034 RID: 106548 RVA: 0x0060934C File Offset: 0x0060754C
			// (set) Token: 0x0601A035 RID: 106549 RVA: 0x000D93DA File Offset: 0x000D75DA
			public unsafe static Func<KeyValuePair<string, Object>, Object> __9__7_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(DroneFuelSpentAnalyticsEvent.__c.NativeFieldInfoPtr___9__7_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<string, Object>, Object>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DroneFuelSpentAnalyticsEvent.__c.NativeFieldInfoPtr___9__7_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04010C73 RID: 68723
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04010C74 RID: 68724
			private static readonly IntPtr NativeFieldInfoPtr___9__7_0;

			// Token: 0x04010C75 RID: 68725
			private static readonly IntPtr NativeFieldInfoPtr___9__7_1;

			// Token: 0x04010C76 RID: 68726
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04010C77 RID: 68727
			private static readonly IntPtr NativeMethodInfoPtr__GetBody_b__7_0_Internal_String_KeyValuePair_2_String_Object_0;

			// Token: 0x04010C78 RID: 68728
			private static readonly IntPtr NativeMethodInfoPtr__GetBody_b__7_1_Internal_Object_KeyValuePair_2_String_Object_0;
		}
	}
}
