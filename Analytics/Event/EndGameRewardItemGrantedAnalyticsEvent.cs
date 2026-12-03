using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace Il2CppMonomiPark.SlimeRancher.Analytics.Event
{
	// Token: 0x02000DD8 RID: 3544
	public class EndGameRewardItemGrantedAnalyticsEvent : Object
	{
		// Token: 0x060122D6 RID: 74454 RVA: 0x00491AD4 File Offset: 0x0048FCD4
		// Note: this type is marked as 'beforefieldinit'.
		static EndGameRewardItemGrantedAnalyticsEvent()
		{
			Il2CppClassPointerStore<EndGameRewardItemGrantedAnalyticsEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Analytics.Event", "EndGameRewardItemGrantedAnalyticsEvent");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EndGameRewardItemGrantedAnalyticsEvent>.NativeClassPtr);
			EndGameRewardItemGrantedAnalyticsEvent.NativeFieldInfoPtr__rewardId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EndGameRewardItemGrantedAnalyticsEvent>.NativeClassPtr, "_rewardId");
			EndGameRewardItemGrantedAnalyticsEvent.NativeFieldInfoPtr__itemName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EndGameRewardItemGrantedAnalyticsEvent>.NativeClassPtr, "_itemName");
			EndGameRewardItemGrantedAnalyticsEvent.NativeFieldInfoPtr__count = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EndGameRewardItemGrantedAnalyticsEvent>.NativeClassPtr, "_count");
			EndGameRewardItemGrantedAnalyticsEvent.NativeFieldInfoPtr__sceneAnalyticsEventData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EndGameRewardItemGrantedAnalyticsEvent>.NativeClassPtr, "_sceneAnalyticsEventData");
			EndGameRewardItemGrantedAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_String_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EndGameRewardItemGrantedAnalyticsEvent>.NativeClassPtr, 100699249);
			EndGameRewardItemGrantedAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_String_String_Int32_SceneAnalyticsEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EndGameRewardItemGrantedAnalyticsEvent>.NativeClassPtr, 100699250);
			EndGameRewardItemGrantedAnalyticsEvent.NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EndGameRewardItemGrantedAnalyticsEvent>.NativeClassPtr, 100699251);
			EndGameRewardItemGrantedAnalyticsEvent.NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EndGameRewardItemGrantedAnalyticsEvent>.NativeClassPtr, 100699252);
		}

		// Token: 0x060122D7 RID: 74455 RVA: 0x00491BA4 File Offset: 0x0048FDA4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 365463, RefRangeEnd = 365464, XrefRangeStart = 365430, XrefRangeEnd = 365463, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe EndGameRewardItemGrantedAnalyticsEvent(string rewardId, string itemName, int count) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EndGameRewardItemGrantedAnalyticsEvent>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(rewardId);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(itemName);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EndGameRewardItemGrantedAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_String_String_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060122D8 RID: 74456 RVA: 0x00491C10 File Offset: 0x0048FE10
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 365464, XrefRangeEnd = 365496, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe EndGameRewardItemGrantedAnalyticsEvent(string rewardId, string itemReferenceId, int count, SceneAnalyticsEventData sceneEventData) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EndGameRewardItemGrantedAnalyticsEvent>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(rewardId);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(itemReferenceId);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sceneEventData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EndGameRewardItemGrantedAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_String_String_Int32_SceneAnalyticsEventData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060122D9 RID: 74457 RVA: 0x00491C90 File Offset: 0x0048FE90
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 365496, XrefRangeEnd = 365498, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual string GetName()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EndGameRewardItemGrantedAnalyticsEvent.NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060122DA RID: 74458 RVA: 0x00491CC8 File Offset: 0x0048FEC8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 365498, XrefRangeEnd = 365552, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Dictionary<string, Object> GetBody()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EndGameRewardItemGrantedAnalyticsEvent.NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Dictionary<string, Object>>(intPtr3) : null;
		}

		// Token: 0x060122DB RID: 74459 RVA: 0x0009AE93 File Offset: 0x00099093
		public EndGameRewardItemGrantedAnalyticsEvent(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17005DA3 RID: 23971
		// (get) Token: 0x060122DC RID: 74460 RVA: 0x00491D08 File Offset: 0x0048FF08
		// (set) Token: 0x060122DD RID: 74461 RVA: 0x0009AE9C File Offset: 0x0009909C
		public unsafe AnalyticsEventField<string> _rewardId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EndGameRewardItemGrantedAnalyticsEvent.NativeFieldInfoPtr__rewardId);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EndGameRewardItemGrantedAnalyticsEvent.NativeFieldInfoPtr__rewardId), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005DA4 RID: 23972
		// (get) Token: 0x060122DE RID: 74462 RVA: 0x00491D38 File Offset: 0x0048FF38
		// (set) Token: 0x060122DF RID: 74463 RVA: 0x0009AEBB File Offset: 0x000990BB
		public unsafe AnalyticsEventField<string> _itemName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EndGameRewardItemGrantedAnalyticsEvent.NativeFieldInfoPtr__itemName);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EndGameRewardItemGrantedAnalyticsEvent.NativeFieldInfoPtr__itemName), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005DA5 RID: 23973
		// (get) Token: 0x060122E0 RID: 74464 RVA: 0x00491D68 File Offset: 0x0048FF68
		// (set) Token: 0x060122E1 RID: 74465 RVA: 0x0009AEDA File Offset: 0x000990DA
		public unsafe AnalyticsEventField<int> _count
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EndGameRewardItemGrantedAnalyticsEvent.NativeFieldInfoPtr__count);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EndGameRewardItemGrantedAnalyticsEvent.NativeFieldInfoPtr__count), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005DA6 RID: 23974
		// (get) Token: 0x060122E2 RID: 74466 RVA: 0x00491D98 File Offset: 0x0048FF98
		// (set) Token: 0x060122E3 RID: 74467 RVA: 0x0009AEF9 File Offset: 0x000990F9
		public unsafe SceneAnalyticsEventData _sceneAnalyticsEventData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EndGameRewardItemGrantedAnalyticsEvent.NativeFieldInfoPtr__sceneAnalyticsEventData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SceneAnalyticsEventData>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EndGameRewardItemGrantedAnalyticsEvent.NativeFieldInfoPtr__sceneAnalyticsEventData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400BD22 RID: 48418
		private static readonly IntPtr NativeFieldInfoPtr__rewardId;

		// Token: 0x0400BD23 RID: 48419
		private static readonly IntPtr NativeFieldInfoPtr__itemName;

		// Token: 0x0400BD24 RID: 48420
		private static readonly IntPtr NativeFieldInfoPtr__count;

		// Token: 0x0400BD25 RID: 48421
		private static readonly IntPtr NativeFieldInfoPtr__sceneAnalyticsEventData;

		// Token: 0x0400BD26 RID: 48422
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_String_Int32_0;

		// Token: 0x0400BD27 RID: 48423
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_String_Int32_SceneAnalyticsEventData_0;

		// Token: 0x0400BD28 RID: 48424
		private static readonly IntPtr NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0;

		// Token: 0x0400BD29 RID: 48425
		private static readonly IntPtr NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0;

		// Token: 0x02001917 RID: 6423
		[ObfuscatedName("MonomiPark.SlimeRancher.Analytics.Event.EndGameRewardItemGrantedAnalyticsEvent+<>c")]
		[Serializable]
		public sealed class __c : Object
		{
			// Token: 0x0601A083 RID: 106627 RVA: 0x0060A174 File Offset: 0x00608374
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<EndGameRewardItemGrantedAnalyticsEvent.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<EndGameRewardItemGrantedAnalyticsEvent>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EndGameRewardItemGrantedAnalyticsEvent.__c>.NativeClassPtr);
				EndGameRewardItemGrantedAnalyticsEvent.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EndGameRewardItemGrantedAnalyticsEvent.__c>.NativeClassPtr, "<>9");
				EndGameRewardItemGrantedAnalyticsEvent.__c.NativeFieldInfoPtr___9__7_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EndGameRewardItemGrantedAnalyticsEvent.__c>.NativeClassPtr, "<>9__7_0");
				EndGameRewardItemGrantedAnalyticsEvent.__c.NativeFieldInfoPtr___9__7_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EndGameRewardItemGrantedAnalyticsEvent.__c>.NativeClassPtr, "<>9__7_1");
				EndGameRewardItemGrantedAnalyticsEvent.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EndGameRewardItemGrantedAnalyticsEvent.__c>.NativeClassPtr, 100699254);
				EndGameRewardItemGrantedAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__7_0_Internal_String_KeyValuePair_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EndGameRewardItemGrantedAnalyticsEvent.__c>.NativeClassPtr, 100699255);
				EndGameRewardItemGrantedAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__7_1_Internal_Object_KeyValuePair_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EndGameRewardItemGrantedAnalyticsEvent.__c>.NativeClassPtr, 100699256);
			}

			// Token: 0x0601A084 RID: 106628 RVA: 0x0060A218 File Offset: 0x00608418
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EndGameRewardItemGrantedAnalyticsEvent.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EndGameRewardItemGrantedAnalyticsEvent.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601A085 RID: 106629 RVA: 0x0060A254 File Offset: 0x00608454
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 365428, XrefRangeEnd = 365429, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _GetBody_b__7_0(KeyValuePair<string, Object> k)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(k));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EndGameRewardItemGrantedAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__7_0_Internal_String_KeyValuePair_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x0601A086 RID: 106630 RVA: 0x0060A2A4 File Offset: 0x006084A4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 365429, XrefRangeEnd = 365430, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Object _GetBody_b__7_1(KeyValuePair<string, Object> v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(v));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EndGameRewardItemGrantedAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__7_1_Internal_Object_KeyValuePair_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}

			// Token: 0x0601A087 RID: 106631 RVA: 0x000D95A5 File Offset: 0x000D77A5
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17008444 RID: 33860
			// (get) Token: 0x0601A088 RID: 106632 RVA: 0x0060A2FC File Offset: 0x006084FC
			// (set) Token: 0x0601A089 RID: 106633 RVA: 0x000D95AE File Offset: 0x000D77AE
			public unsafe static EndGameRewardItemGrantedAnalyticsEvent.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(EndGameRewardItemGrantedAnalyticsEvent.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<EndGameRewardItemGrantedAnalyticsEvent.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(EndGameRewardItemGrantedAnalyticsEvent.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17008445 RID: 33861
			// (get) Token: 0x0601A08A RID: 106634 RVA: 0x0060A324 File Offset: 0x00608524
			// (set) Token: 0x0601A08B RID: 106635 RVA: 0x000D95C0 File Offset: 0x000D77C0
			public unsafe static Func<KeyValuePair<string, Object>, string> __9__7_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(EndGameRewardItemGrantedAnalyticsEvent.__c.NativeFieldInfoPtr___9__7_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<string, Object>, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(EndGameRewardItemGrantedAnalyticsEvent.__c.NativeFieldInfoPtr___9__7_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17008446 RID: 33862
			// (get) Token: 0x0601A08C RID: 106636 RVA: 0x0060A34C File Offset: 0x0060854C
			// (set) Token: 0x0601A08D RID: 106637 RVA: 0x000D95D2 File Offset: 0x000D77D2
			public unsafe static Func<KeyValuePair<string, Object>, Object> __9__7_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(EndGameRewardItemGrantedAnalyticsEvent.__c.NativeFieldInfoPtr___9__7_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<string, Object>, Object>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(EndGameRewardItemGrantedAnalyticsEvent.__c.NativeFieldInfoPtr___9__7_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04010CA3 RID: 68771
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04010CA4 RID: 68772
			private static readonly IntPtr NativeFieldInfoPtr___9__7_0;

			// Token: 0x04010CA5 RID: 68773
			private static readonly IntPtr NativeFieldInfoPtr___9__7_1;

			// Token: 0x04010CA6 RID: 68774
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04010CA7 RID: 68775
			private static readonly IntPtr NativeMethodInfoPtr__GetBody_b__7_0_Internal_String_KeyValuePair_2_String_Object_0;

			// Token: 0x04010CA8 RID: 68776
			private static readonly IntPtr NativeMethodInfoPtr__GetBody_b__7_1_Internal_Object_KeyValuePair_2_String_Object_0;
		}
	}
}
