using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace Il2CppMonomiPark.SlimeRancher.Analytics.Event
{
	// Token: 0x02000DC7 RID: 3527
	public class BossSequenceCompletedAnalyticsEvent : Object
	{
		// Token: 0x060121EF RID: 74223 RVA: 0x0048E9FC File Offset: 0x0048CBFC
		// Note: this type is marked as 'beforefieldinit'.
		static BossSequenceCompletedAnalyticsEvent()
		{
			Il2CppClassPointerStore<BossSequenceCompletedAnalyticsEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Analytics.Event", "BossSequenceCompletedAnalyticsEvent");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BossSequenceCompletedAnalyticsEvent>.NativeClassPtr);
			BossSequenceCompletedAnalyticsEvent.NativeFieldInfoPtr__succeeded = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BossSequenceCompletedAnalyticsEvent>.NativeClassPtr, "_succeeded");
			BossSequenceCompletedAnalyticsEvent.NativeFieldInfoPtr__progressPoints = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BossSequenceCompletedAnalyticsEvent>.NativeClassPtr, "_progressPoints");
			BossSequenceCompletedAnalyticsEvent.NativeFieldInfoPtr__sceneAnalyticsEventData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BossSequenceCompletedAnalyticsEvent>.NativeClassPtr, "_sceneAnalyticsEventData");
			BossSequenceCompletedAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BossSequenceCompletedAnalyticsEvent>.NativeClassPtr, 100699118);
			BossSequenceCompletedAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_Boolean_Int32_SceneAnalyticsEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BossSequenceCompletedAnalyticsEvent>.NativeClassPtr, 100699119);
			BossSequenceCompletedAnalyticsEvent.NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BossSequenceCompletedAnalyticsEvent>.NativeClassPtr, 100699120);
			BossSequenceCompletedAnalyticsEvent.NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BossSequenceCompletedAnalyticsEvent>.NativeClassPtr, 100699121);
		}

		// Token: 0x060121F0 RID: 74224 RVA: 0x0048EAB8 File Offset: 0x0048CCB8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 363692, RefRangeEnd = 363693, XrefRangeStart = 363668, XrefRangeEnd = 363692, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe BossSequenceCompletedAnalyticsEvent(bool succeeded, int progressPoints) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BossSequenceCompletedAnalyticsEvent>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref succeeded;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref progressPoints;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BossSequenceCompletedAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_Boolean_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060121F1 RID: 74225 RVA: 0x0048EB10 File Offset: 0x0048CD10
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 363693, XrefRangeEnd = 363716, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe BossSequenceCompletedAnalyticsEvent(bool succeeded, int progressPoints, SceneAnalyticsEventData sceneAnalyticsEventData) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BossSequenceCompletedAnalyticsEvent>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref succeeded;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref progressPoints;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sceneAnalyticsEventData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BossSequenceCompletedAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_Boolean_Int32_SceneAnalyticsEventData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060121F2 RID: 74226 RVA: 0x0048EB78 File Offset: 0x0048CD78
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 363716, XrefRangeEnd = 363718, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual string GetName()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BossSequenceCompletedAnalyticsEvent.NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060121F3 RID: 74227 RVA: 0x0048EBB0 File Offset: 0x0048CDB0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 363718, XrefRangeEnd = 363768, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Dictionary<string, Object> GetBody()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BossSequenceCompletedAnalyticsEvent.NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Dictionary<string, Object>>(intPtr3) : null;
		}

		// Token: 0x060121F4 RID: 74228 RVA: 0x0009A605 File Offset: 0x00098805
		public BossSequenceCompletedAnalyticsEvent(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17005D61 RID: 23905
		// (get) Token: 0x060121F5 RID: 74229 RVA: 0x0048EBF0 File Offset: 0x0048CDF0
		// (set) Token: 0x060121F6 RID: 74230 RVA: 0x0009A60E File Offset: 0x0009880E
		public unsafe AnalyticsEventField<bool> _succeeded
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossSequenceCompletedAnalyticsEvent.NativeFieldInfoPtr__succeeded);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<bool>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossSequenceCompletedAnalyticsEvent.NativeFieldInfoPtr__succeeded), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005D62 RID: 23906
		// (get) Token: 0x060121F7 RID: 74231 RVA: 0x0048EC20 File Offset: 0x0048CE20
		// (set) Token: 0x060121F8 RID: 74232 RVA: 0x0009A62D File Offset: 0x0009882D
		public unsafe AnalyticsEventField<int> _progressPoints
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossSequenceCompletedAnalyticsEvent.NativeFieldInfoPtr__progressPoints);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossSequenceCompletedAnalyticsEvent.NativeFieldInfoPtr__progressPoints), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005D63 RID: 23907
		// (get) Token: 0x060121F9 RID: 74233 RVA: 0x0048EC50 File Offset: 0x0048CE50
		// (set) Token: 0x060121FA RID: 74234 RVA: 0x0009A64C File Offset: 0x0009884C
		public unsafe SceneAnalyticsEventData _sceneAnalyticsEventData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossSequenceCompletedAnalyticsEvent.NativeFieldInfoPtr__sceneAnalyticsEventData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SceneAnalyticsEventData>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossSequenceCompletedAnalyticsEvent.NativeFieldInfoPtr__sceneAnalyticsEventData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400BC99 RID: 48281
		private static readonly IntPtr NativeFieldInfoPtr__succeeded;

		// Token: 0x0400BC9A RID: 48282
		private static readonly IntPtr NativeFieldInfoPtr__progressPoints;

		// Token: 0x0400BC9B RID: 48283
		private static readonly IntPtr NativeFieldInfoPtr__sceneAnalyticsEventData;

		// Token: 0x0400BC9C RID: 48284
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Boolean_Int32_0;

		// Token: 0x0400BC9D RID: 48285
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Boolean_Int32_SceneAnalyticsEventData_0;

		// Token: 0x0400BC9E RID: 48286
		private static readonly IntPtr NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0;

		// Token: 0x0400BC9F RID: 48287
		private static readonly IntPtr NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0;

		// Token: 0x02001907 RID: 6407
		[ObfuscatedName("MonomiPark.SlimeRancher.Analytics.Event.BossSequenceCompletedAnalyticsEvent+<>c")]
		[Serializable]
		public sealed class __c : Object
		{
			// Token: 0x06019FD3 RID: 106451 RVA: 0x00608174 File Offset: 0x00606374
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<BossSequenceCompletedAnalyticsEvent.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<BossSequenceCompletedAnalyticsEvent>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BossSequenceCompletedAnalyticsEvent.__c>.NativeClassPtr);
				BossSequenceCompletedAnalyticsEvent.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BossSequenceCompletedAnalyticsEvent.__c>.NativeClassPtr, "<>9");
				BossSequenceCompletedAnalyticsEvent.__c.NativeFieldInfoPtr___9__6_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BossSequenceCompletedAnalyticsEvent.__c>.NativeClassPtr, "<>9__6_0");
				BossSequenceCompletedAnalyticsEvent.__c.NativeFieldInfoPtr___9__6_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BossSequenceCompletedAnalyticsEvent.__c>.NativeClassPtr, "<>9__6_1");
				BossSequenceCompletedAnalyticsEvent.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BossSequenceCompletedAnalyticsEvent.__c>.NativeClassPtr, 100699123);
				BossSequenceCompletedAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__6_0_Internal_String_KeyValuePair_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BossSequenceCompletedAnalyticsEvent.__c>.NativeClassPtr, 100699124);
				BossSequenceCompletedAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__6_1_Internal_Object_KeyValuePair_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BossSequenceCompletedAnalyticsEvent.__c>.NativeClassPtr, 100699125);
			}

			// Token: 0x06019FD4 RID: 106452 RVA: 0x00608218 File Offset: 0x00606418
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BossSequenceCompletedAnalyticsEvent.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BossSequenceCompletedAnalyticsEvent.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019FD5 RID: 106453 RVA: 0x00608254 File Offset: 0x00606454
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 363666, XrefRangeEnd = 363667, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _GetBody_b__6_0(KeyValuePair<string, Object> k)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(k));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BossSequenceCompletedAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__6_0_Internal_String_KeyValuePair_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x06019FD6 RID: 106454 RVA: 0x006082A4 File Offset: 0x006064A4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 363667, XrefRangeEnd = 363668, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Object _GetBody_b__6_1(KeyValuePair<string, Object> v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(v));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BossSequenceCompletedAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__6_1_Internal_Object_KeyValuePair_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}

			// Token: 0x06019FD7 RID: 106455 RVA: 0x000D91B5 File Offset: 0x000D73B5
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17008414 RID: 33812
			// (get) Token: 0x06019FD8 RID: 106456 RVA: 0x006082FC File Offset: 0x006064FC
			// (set) Token: 0x06019FD9 RID: 106457 RVA: 0x000D91BE File Offset: 0x000D73BE
			public unsafe static BossSequenceCompletedAnalyticsEvent.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(BossSequenceCompletedAnalyticsEvent.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<BossSequenceCompletedAnalyticsEvent.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(BossSequenceCompletedAnalyticsEvent.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17008415 RID: 33813
			// (get) Token: 0x06019FDA RID: 106458 RVA: 0x00608324 File Offset: 0x00606524
			// (set) Token: 0x06019FDB RID: 106459 RVA: 0x000D91D0 File Offset: 0x000D73D0
			public unsafe static Func<KeyValuePair<string, Object>, string> __9__6_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(BossSequenceCompletedAnalyticsEvent.__c.NativeFieldInfoPtr___9__6_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<string, Object>, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(BossSequenceCompletedAnalyticsEvent.__c.NativeFieldInfoPtr___9__6_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17008416 RID: 33814
			// (get) Token: 0x06019FDC RID: 106460 RVA: 0x0060834C File Offset: 0x0060654C
			// (set) Token: 0x06019FDD RID: 106461 RVA: 0x000D91E2 File Offset: 0x000D73E2
			public unsafe static Func<KeyValuePair<string, Object>, Object> __9__6_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(BossSequenceCompletedAnalyticsEvent.__c.NativeFieldInfoPtr___9__6_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<string, Object>, Object>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(BossSequenceCompletedAnalyticsEvent.__c.NativeFieldInfoPtr___9__6_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04010C43 RID: 68675
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04010C44 RID: 68676
			private static readonly IntPtr NativeFieldInfoPtr___9__6_0;

			// Token: 0x04010C45 RID: 68677
			private static readonly IntPtr NativeFieldInfoPtr___9__6_1;

			// Token: 0x04010C46 RID: 68678
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04010C47 RID: 68679
			private static readonly IntPtr NativeMethodInfoPtr__GetBody_b__6_0_Internal_String_KeyValuePair_2_String_Object_0;

			// Token: 0x04010C48 RID: 68680
			private static readonly IntPtr NativeMethodInfoPtr__GetBody_b__6_1_Internal_Object_KeyValuePair_2_String_Object_0;
		}
	}
}
