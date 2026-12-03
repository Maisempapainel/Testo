using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace Il2CppMonomiPark.SlimeRancher.Analytics.Event
{
	// Token: 0x02000DD9 RID: 3545
	public class ExpansionPurchasedAnalyticsEvent : Object
	{
		// Token: 0x060122E4 RID: 74468 RVA: 0x00491DC8 File Offset: 0x0048FFC8
		// Note: this type is marked as 'beforefieldinit'.
		static ExpansionPurchasedAnalyticsEvent()
		{
			Il2CppClassPointerStore<ExpansionPurchasedAnalyticsEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Analytics.Event", "ExpansionPurchasedAnalyticsEvent");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ExpansionPurchasedAnalyticsEvent>.NativeClassPtr);
			ExpansionPurchasedAnalyticsEvent.NativeFieldInfoPtr__name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpansionPurchasedAnalyticsEvent>.NativeClassPtr, "_name");
			ExpansionPurchasedAnalyticsEvent.NativeFieldInfoPtr__spendId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpansionPurchasedAnalyticsEvent>.NativeClassPtr, "_spendId");
			ExpansionPurchasedAnalyticsEvent.NativeFieldInfoPtr__sceneAnalyticsEventData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpansionPurchasedAnalyticsEvent>.NativeClassPtr, "_sceneAnalyticsEventData");
			ExpansionPurchasedAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpansionPurchasedAnalyticsEvent>.NativeClassPtr, 100699257);
			ExpansionPurchasedAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_String_String_SceneAnalyticsEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpansionPurchasedAnalyticsEvent>.NativeClassPtr, 100699258);
			ExpansionPurchasedAnalyticsEvent.NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpansionPurchasedAnalyticsEvent>.NativeClassPtr, 100699259);
			ExpansionPurchasedAnalyticsEvent.NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpansionPurchasedAnalyticsEvent>.NativeClassPtr, 100699260);
		}

		// Token: 0x060122E5 RID: 74469 RVA: 0x00491E84 File Offset: 0x00490084
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 365577, RefRangeEnd = 365578, XrefRangeStart = 365554, XrefRangeEnd = 365577, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ExpansionPurchasedAnalyticsEvent(string name, string spendId) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExpansionPurchasedAnalyticsEvent>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(spendId);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpansionPurchasedAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060122E6 RID: 74470 RVA: 0x00491EE4 File Offset: 0x004900E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 365578, XrefRangeEnd = 365600, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ExpansionPurchasedAnalyticsEvent(string name, string spendId, SceneAnalyticsEventData sceneAnalyticsEventData) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExpansionPurchasedAnalyticsEvent>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(spendId);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sceneAnalyticsEventData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpansionPurchasedAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_String_String_SceneAnalyticsEventData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060122E7 RID: 74471 RVA: 0x00491F54 File Offset: 0x00490154
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 365600, XrefRangeEnd = 365602, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual string GetName()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpansionPurchasedAnalyticsEvent.NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060122E8 RID: 74472 RVA: 0x00491F8C File Offset: 0x0049018C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 365602, XrefRangeEnd = 365652, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Dictionary<string, Object> GetBody()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpansionPurchasedAnalyticsEvent.NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Dictionary<string, Object>>(intPtr3) : null;
		}

		// Token: 0x060122E9 RID: 74473 RVA: 0x0009AF18 File Offset: 0x00099118
		public ExpansionPurchasedAnalyticsEvent(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17005DA7 RID: 23975
		// (get) Token: 0x060122EA RID: 74474 RVA: 0x00491FCC File Offset: 0x004901CC
		// (set) Token: 0x060122EB RID: 74475 RVA: 0x0009AF21 File Offset: 0x00099121
		public unsafe AnalyticsEventField<string> _name
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpansionPurchasedAnalyticsEvent.NativeFieldInfoPtr__name);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpansionPurchasedAnalyticsEvent.NativeFieldInfoPtr__name), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005DA8 RID: 23976
		// (get) Token: 0x060122EC RID: 74476 RVA: 0x00491FFC File Offset: 0x004901FC
		// (set) Token: 0x060122ED RID: 74477 RVA: 0x0009AF40 File Offset: 0x00099140
		public unsafe AnalyticsEventField<string> _spendId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpansionPurchasedAnalyticsEvent.NativeFieldInfoPtr__spendId);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpansionPurchasedAnalyticsEvent.NativeFieldInfoPtr__spendId), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005DA9 RID: 23977
		// (get) Token: 0x060122EE RID: 74478 RVA: 0x0049202C File Offset: 0x0049022C
		// (set) Token: 0x060122EF RID: 74479 RVA: 0x0009AF5F File Offset: 0x0009915F
		public unsafe SceneAnalyticsEventData _sceneAnalyticsEventData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpansionPurchasedAnalyticsEvent.NativeFieldInfoPtr__sceneAnalyticsEventData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SceneAnalyticsEventData>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpansionPurchasedAnalyticsEvent.NativeFieldInfoPtr__sceneAnalyticsEventData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400BD2A RID: 48426
		private static readonly IntPtr NativeFieldInfoPtr__name;

		// Token: 0x0400BD2B RID: 48427
		private static readonly IntPtr NativeFieldInfoPtr__spendId;

		// Token: 0x0400BD2C RID: 48428
		private static readonly IntPtr NativeFieldInfoPtr__sceneAnalyticsEventData;

		// Token: 0x0400BD2D RID: 48429
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_String_0;

		// Token: 0x0400BD2E RID: 48430
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_String_SceneAnalyticsEventData_0;

		// Token: 0x0400BD2F RID: 48431
		private static readonly IntPtr NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0;

		// Token: 0x0400BD30 RID: 48432
		private static readonly IntPtr NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0;

		// Token: 0x02001918 RID: 6424
		[ObfuscatedName("MonomiPark.SlimeRancher.Analytics.Event.ExpansionPurchasedAnalyticsEvent+<>c")]
		[Serializable]
		public sealed class __c : Object
		{
			// Token: 0x0601A08E RID: 106638 RVA: 0x0060A374 File Offset: 0x00608574
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<ExpansionPurchasedAnalyticsEvent.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ExpansionPurchasedAnalyticsEvent>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ExpansionPurchasedAnalyticsEvent.__c>.NativeClassPtr);
				ExpansionPurchasedAnalyticsEvent.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpansionPurchasedAnalyticsEvent.__c>.NativeClassPtr, "<>9");
				ExpansionPurchasedAnalyticsEvent.__c.NativeFieldInfoPtr___9__6_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpansionPurchasedAnalyticsEvent.__c>.NativeClassPtr, "<>9__6_0");
				ExpansionPurchasedAnalyticsEvent.__c.NativeFieldInfoPtr___9__6_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpansionPurchasedAnalyticsEvent.__c>.NativeClassPtr, "<>9__6_1");
				ExpansionPurchasedAnalyticsEvent.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpansionPurchasedAnalyticsEvent.__c>.NativeClassPtr, 100699262);
				ExpansionPurchasedAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__6_0_Internal_String_KeyValuePair_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpansionPurchasedAnalyticsEvent.__c>.NativeClassPtr, 100699263);
				ExpansionPurchasedAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__6_1_Internal_Object_KeyValuePair_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpansionPurchasedAnalyticsEvent.__c>.NativeClassPtr, 100699264);
			}

			// Token: 0x0601A08F RID: 106639 RVA: 0x0060A418 File Offset: 0x00608618
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExpansionPurchasedAnalyticsEvent.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpansionPurchasedAnalyticsEvent.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601A090 RID: 106640 RVA: 0x0060A454 File Offset: 0x00608654
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 365552, XrefRangeEnd = 365553, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _GetBody_b__6_0(KeyValuePair<string, Object> k)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(k));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpansionPurchasedAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__6_0_Internal_String_KeyValuePair_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x0601A091 RID: 106641 RVA: 0x0060A4A4 File Offset: 0x006086A4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 365553, XrefRangeEnd = 365554, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Object _GetBody_b__6_1(KeyValuePair<string, Object> v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(v));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpansionPurchasedAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__6_1_Internal_Object_KeyValuePair_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}

			// Token: 0x0601A092 RID: 106642 RVA: 0x000D95E4 File Offset: 0x000D77E4
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17008447 RID: 33863
			// (get) Token: 0x0601A093 RID: 106643 RVA: 0x0060A4FC File Offset: 0x006086FC
			// (set) Token: 0x0601A094 RID: 106644 RVA: 0x000D95ED File Offset: 0x000D77ED
			public unsafe static ExpansionPurchasedAnalyticsEvent.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ExpansionPurchasedAnalyticsEvent.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ExpansionPurchasedAnalyticsEvent.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ExpansionPurchasedAnalyticsEvent.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17008448 RID: 33864
			// (get) Token: 0x0601A095 RID: 106645 RVA: 0x0060A524 File Offset: 0x00608724
			// (set) Token: 0x0601A096 RID: 106646 RVA: 0x000D95FF File Offset: 0x000D77FF
			public unsafe static Func<KeyValuePair<string, Object>, string> __9__6_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ExpansionPurchasedAnalyticsEvent.__c.NativeFieldInfoPtr___9__6_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<string, Object>, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ExpansionPurchasedAnalyticsEvent.__c.NativeFieldInfoPtr___9__6_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17008449 RID: 33865
			// (get) Token: 0x0601A097 RID: 106647 RVA: 0x0060A54C File Offset: 0x0060874C
			// (set) Token: 0x0601A098 RID: 106648 RVA: 0x000D9611 File Offset: 0x000D7811
			public unsafe static Func<KeyValuePair<string, Object>, Object> __9__6_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ExpansionPurchasedAnalyticsEvent.__c.NativeFieldInfoPtr___9__6_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<string, Object>, Object>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ExpansionPurchasedAnalyticsEvent.__c.NativeFieldInfoPtr___9__6_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04010CA9 RID: 68777
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04010CAA RID: 68778
			private static readonly IntPtr NativeFieldInfoPtr___9__6_0;

			// Token: 0x04010CAB RID: 68779
			private static readonly IntPtr NativeFieldInfoPtr___9__6_1;

			// Token: 0x04010CAC RID: 68780
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04010CAD RID: 68781
			private static readonly IntPtr NativeMethodInfoPtr__GetBody_b__6_0_Internal_String_KeyValuePair_2_String_Object_0;

			// Token: 0x04010CAE RID: 68782
			private static readonly IntPtr NativeMethodInfoPtr__GetBody_b__6_1_Internal_Object_KeyValuePair_2_String_Object_0;
		}
	}
}
