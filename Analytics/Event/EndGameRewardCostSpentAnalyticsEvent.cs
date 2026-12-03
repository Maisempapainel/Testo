using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace Il2CppMonomiPark.SlimeRancher.Analytics.Event
{
	// Token: 0x02000DD7 RID: 3543
	public class EndGameRewardCostSpentAnalyticsEvent : Object
	{
		// Token: 0x060122CA RID: 74442 RVA: 0x00491848 File Offset: 0x0048FA48
		// Note: this type is marked as 'beforefieldinit'.
		static EndGameRewardCostSpentAnalyticsEvent()
		{
			Il2CppClassPointerStore<EndGameRewardCostSpentAnalyticsEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Analytics.Event", "EndGameRewardCostSpentAnalyticsEvent");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EndGameRewardCostSpentAnalyticsEvent>.NativeClassPtr);
			EndGameRewardCostSpentAnalyticsEvent.NativeFieldInfoPtr__itemName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EndGameRewardCostSpentAnalyticsEvent>.NativeClassPtr, "_itemName");
			EndGameRewardCostSpentAnalyticsEvent.NativeFieldInfoPtr__count = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EndGameRewardCostSpentAnalyticsEvent>.NativeClassPtr, "_count");
			EndGameRewardCostSpentAnalyticsEvent.NativeFieldInfoPtr__sceneAnalyticsEventData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EndGameRewardCostSpentAnalyticsEvent>.NativeClassPtr, "_sceneAnalyticsEventData");
			EndGameRewardCostSpentAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EndGameRewardCostSpentAnalyticsEvent>.NativeClassPtr, 100699241);
			EndGameRewardCostSpentAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_String_Int32_SceneAnalyticsEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EndGameRewardCostSpentAnalyticsEvent>.NativeClassPtr, 100699242);
			EndGameRewardCostSpentAnalyticsEvent.NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EndGameRewardCostSpentAnalyticsEvent>.NativeClassPtr, 100699243);
			EndGameRewardCostSpentAnalyticsEvent.NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EndGameRewardCostSpentAnalyticsEvent>.NativeClassPtr, 100699244);
		}

		// Token: 0x060122CB RID: 74443 RVA: 0x00491904 File Offset: 0x0048FB04
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 365351, RefRangeEnd = 365352, XrefRangeStart = 365326, XrefRangeEnd = 365351, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe EndGameRewardCostSpentAnalyticsEvent(string referenceId, int count) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EndGameRewardCostSpentAnalyticsEvent>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(referenceId);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EndGameRewardCostSpentAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_String_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060122CC RID: 74444 RVA: 0x00491960 File Offset: 0x0048FB60
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 365352, XrefRangeEnd = 365376, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe EndGameRewardCostSpentAnalyticsEvent(string itemReferenceId, int count, SceneAnalyticsEventData sceneEventData) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EndGameRewardCostSpentAnalyticsEvent>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(itemReferenceId);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sceneEventData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EndGameRewardCostSpentAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_String_Int32_SceneAnalyticsEventData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060122CD RID: 74445 RVA: 0x004919CC File Offset: 0x0048FBCC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 365376, XrefRangeEnd = 365378, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual string GetName()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EndGameRewardCostSpentAnalyticsEvent.NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060122CE RID: 74446 RVA: 0x00491A04 File Offset: 0x0048FC04
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 365378, XrefRangeEnd = 365428, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Dictionary<string, Object> GetBody()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EndGameRewardCostSpentAnalyticsEvent.NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Dictionary<string, Object>>(intPtr3) : null;
		}

		// Token: 0x060122CF RID: 74447 RVA: 0x0009AE2D File Offset: 0x0009902D
		public EndGameRewardCostSpentAnalyticsEvent(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17005DA0 RID: 23968
		// (get) Token: 0x060122D0 RID: 74448 RVA: 0x00491A44 File Offset: 0x0048FC44
		// (set) Token: 0x060122D1 RID: 74449 RVA: 0x0009AE36 File Offset: 0x00099036
		public unsafe AnalyticsEventField<string> _itemName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EndGameRewardCostSpentAnalyticsEvent.NativeFieldInfoPtr__itemName);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EndGameRewardCostSpentAnalyticsEvent.NativeFieldInfoPtr__itemName), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005DA1 RID: 23969
		// (get) Token: 0x060122D2 RID: 74450 RVA: 0x00491A74 File Offset: 0x0048FC74
		// (set) Token: 0x060122D3 RID: 74451 RVA: 0x0009AE55 File Offset: 0x00099055
		public unsafe AnalyticsEventField<int> _count
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EndGameRewardCostSpentAnalyticsEvent.NativeFieldInfoPtr__count);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EndGameRewardCostSpentAnalyticsEvent.NativeFieldInfoPtr__count), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005DA2 RID: 23970
		// (get) Token: 0x060122D4 RID: 74452 RVA: 0x00491AA4 File Offset: 0x0048FCA4
		// (set) Token: 0x060122D5 RID: 74453 RVA: 0x0009AE74 File Offset: 0x00099074
		public unsafe SceneAnalyticsEventData _sceneAnalyticsEventData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EndGameRewardCostSpentAnalyticsEvent.NativeFieldInfoPtr__sceneAnalyticsEventData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SceneAnalyticsEventData>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EndGameRewardCostSpentAnalyticsEvent.NativeFieldInfoPtr__sceneAnalyticsEventData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400BD1B RID: 48411
		private static readonly IntPtr NativeFieldInfoPtr__itemName;

		// Token: 0x0400BD1C RID: 48412
		private static readonly IntPtr NativeFieldInfoPtr__count;

		// Token: 0x0400BD1D RID: 48413
		private static readonly IntPtr NativeFieldInfoPtr__sceneAnalyticsEventData;

		// Token: 0x0400BD1E RID: 48414
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_Int32_0;

		// Token: 0x0400BD1F RID: 48415
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_Int32_SceneAnalyticsEventData_0;

		// Token: 0x0400BD20 RID: 48416
		private static readonly IntPtr NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0;

		// Token: 0x0400BD21 RID: 48417
		private static readonly IntPtr NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0;

		// Token: 0x02001916 RID: 6422
		[ObfuscatedName("MonomiPark.SlimeRancher.Analytics.Event.EndGameRewardCostSpentAnalyticsEvent+<>c")]
		[Serializable]
		public sealed class __c : Object
		{
			// Token: 0x0601A078 RID: 106616 RVA: 0x00609F74 File Offset: 0x00608174
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<EndGameRewardCostSpentAnalyticsEvent.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<EndGameRewardCostSpentAnalyticsEvent>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EndGameRewardCostSpentAnalyticsEvent.__c>.NativeClassPtr);
				EndGameRewardCostSpentAnalyticsEvent.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EndGameRewardCostSpentAnalyticsEvent.__c>.NativeClassPtr, "<>9");
				EndGameRewardCostSpentAnalyticsEvent.__c.NativeFieldInfoPtr___9__6_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EndGameRewardCostSpentAnalyticsEvent.__c>.NativeClassPtr, "<>9__6_0");
				EndGameRewardCostSpentAnalyticsEvent.__c.NativeFieldInfoPtr___9__6_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EndGameRewardCostSpentAnalyticsEvent.__c>.NativeClassPtr, "<>9__6_1");
				EndGameRewardCostSpentAnalyticsEvent.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EndGameRewardCostSpentAnalyticsEvent.__c>.NativeClassPtr, 100699246);
				EndGameRewardCostSpentAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__6_0_Internal_String_KeyValuePair_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EndGameRewardCostSpentAnalyticsEvent.__c>.NativeClassPtr, 100699247);
				EndGameRewardCostSpentAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__6_1_Internal_Object_KeyValuePair_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EndGameRewardCostSpentAnalyticsEvent.__c>.NativeClassPtr, 100699248);
			}

			// Token: 0x0601A079 RID: 106617 RVA: 0x0060A018 File Offset: 0x00608218
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EndGameRewardCostSpentAnalyticsEvent.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EndGameRewardCostSpentAnalyticsEvent.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601A07A RID: 106618 RVA: 0x0060A054 File Offset: 0x00608254
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 365324, XrefRangeEnd = 365325, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _GetBody_b__6_0(KeyValuePair<string, Object> k)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(k));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EndGameRewardCostSpentAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__6_0_Internal_String_KeyValuePair_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x0601A07B RID: 106619 RVA: 0x0060A0A4 File Offset: 0x006082A4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 365325, XrefRangeEnd = 365326, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Object _GetBody_b__6_1(KeyValuePair<string, Object> v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(v));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EndGameRewardCostSpentAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__6_1_Internal_Object_KeyValuePair_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}

			// Token: 0x0601A07C RID: 106620 RVA: 0x000D9566 File Offset: 0x000D7766
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17008441 RID: 33857
			// (get) Token: 0x0601A07D RID: 106621 RVA: 0x0060A0FC File Offset: 0x006082FC
			// (set) Token: 0x0601A07E RID: 106622 RVA: 0x000D956F File Offset: 0x000D776F
			public unsafe static EndGameRewardCostSpentAnalyticsEvent.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(EndGameRewardCostSpentAnalyticsEvent.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<EndGameRewardCostSpentAnalyticsEvent.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(EndGameRewardCostSpentAnalyticsEvent.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17008442 RID: 33858
			// (get) Token: 0x0601A07F RID: 106623 RVA: 0x0060A124 File Offset: 0x00608324
			// (set) Token: 0x0601A080 RID: 106624 RVA: 0x000D9581 File Offset: 0x000D7781
			public unsafe static Func<KeyValuePair<string, Object>, string> __9__6_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(EndGameRewardCostSpentAnalyticsEvent.__c.NativeFieldInfoPtr___9__6_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<string, Object>, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(EndGameRewardCostSpentAnalyticsEvent.__c.NativeFieldInfoPtr___9__6_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17008443 RID: 33859
			// (get) Token: 0x0601A081 RID: 106625 RVA: 0x0060A14C File Offset: 0x0060834C
			// (set) Token: 0x0601A082 RID: 106626 RVA: 0x000D9593 File Offset: 0x000D7793
			public unsafe static Func<KeyValuePair<string, Object>, Object> __9__6_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(EndGameRewardCostSpentAnalyticsEvent.__c.NativeFieldInfoPtr___9__6_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<string, Object>, Object>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(EndGameRewardCostSpentAnalyticsEvent.__c.NativeFieldInfoPtr___9__6_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04010C9D RID: 68765
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04010C9E RID: 68766
			private static readonly IntPtr NativeFieldInfoPtr___9__6_0;

			// Token: 0x04010C9F RID: 68767
			private static readonly IntPtr NativeFieldInfoPtr___9__6_1;

			// Token: 0x04010CA0 RID: 68768
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04010CA1 RID: 68769
			private static readonly IntPtr NativeMethodInfoPtr__GetBody_b__6_0_Internal_String_KeyValuePair_2_String_Object_0;

			// Token: 0x04010CA2 RID: 68770
			private static readonly IntPtr NativeMethodInfoPtr__GetBody_b__6_1_Internal_Object_KeyValuePair_2_String_Object_0;
		}
	}
}
