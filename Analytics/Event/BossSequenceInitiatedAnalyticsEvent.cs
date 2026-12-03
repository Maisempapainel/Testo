using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace Il2CppMonomiPark.SlimeRancher.Analytics.Event
{
	// Token: 0x02000DC8 RID: 3528
	public class BossSequenceInitiatedAnalyticsEvent : Object
	{
		// Token: 0x060121FB RID: 74235 RVA: 0x0048EC80 File Offset: 0x0048CE80
		// Note: this type is marked as 'beforefieldinit'.
		static BossSequenceInitiatedAnalyticsEvent()
		{
			Il2CppClassPointerStore<BossSequenceInitiatedAnalyticsEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Analytics.Event", "BossSequenceInitiatedAnalyticsEvent");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BossSequenceInitiatedAnalyticsEvent>.NativeClassPtr);
			BossSequenceInitiatedAnalyticsEvent.NativeFieldInfoPtr__tarrEnabled = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BossSequenceInitiatedAnalyticsEvent>.NativeClassPtr, "_tarrEnabled");
			BossSequenceInitiatedAnalyticsEvent.NativeFieldInfoPtr__sceneAnalyticsEventData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BossSequenceInitiatedAnalyticsEvent>.NativeClassPtr, "_sceneAnalyticsEventData");
			BossSequenceInitiatedAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BossSequenceInitiatedAnalyticsEvent>.NativeClassPtr, 100699126);
			BossSequenceInitiatedAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_Boolean_SceneAnalyticsEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BossSequenceInitiatedAnalyticsEvent>.NativeClassPtr, 100699127);
			BossSequenceInitiatedAnalyticsEvent.NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BossSequenceInitiatedAnalyticsEvent>.NativeClassPtr, 100699128);
			BossSequenceInitiatedAnalyticsEvent.NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BossSequenceInitiatedAnalyticsEvent>.NativeClassPtr, 100699129);
		}

		// Token: 0x060121FC RID: 74236 RVA: 0x0048ED28 File Offset: 0x0048CF28
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 363784, RefRangeEnd = 363785, XrefRangeStart = 363770, XrefRangeEnd = 363784, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe BossSequenceInitiatedAnalyticsEvent(bool tarrEnabled) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BossSequenceInitiatedAnalyticsEvent>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref tarrEnabled;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BossSequenceInitiatedAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060121FD RID: 74237 RVA: 0x0048ED70 File Offset: 0x0048CF70
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 363785, XrefRangeEnd = 363798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe BossSequenceInitiatedAnalyticsEvent(bool tarrEnabled, SceneAnalyticsEventData sceneAnalyticsEventData) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BossSequenceInitiatedAnalyticsEvent>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref tarrEnabled;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sceneAnalyticsEventData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BossSequenceInitiatedAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_Boolean_SceneAnalyticsEventData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060121FE RID: 74238 RVA: 0x0048EDCC File Offset: 0x0048CFCC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 363798, XrefRangeEnd = 363800, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual string GetName()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BossSequenceInitiatedAnalyticsEvent.NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060121FF RID: 74239 RVA: 0x0048EE04 File Offset: 0x0048D004
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 363800, XrefRangeEnd = 363846, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Dictionary<string, Object> GetBody()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BossSequenceInitiatedAnalyticsEvent.NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Dictionary<string, Object>>(intPtr3) : null;
		}

		// Token: 0x06012200 RID: 74240 RVA: 0x0009A66B File Offset: 0x0009886B
		public BossSequenceInitiatedAnalyticsEvent(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17005D64 RID: 23908
		// (get) Token: 0x06012201 RID: 74241 RVA: 0x0048EE44 File Offset: 0x0048D044
		// (set) Token: 0x06012202 RID: 74242 RVA: 0x0009A674 File Offset: 0x00098874
		public unsafe AnalyticsEventField<bool> _tarrEnabled
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossSequenceInitiatedAnalyticsEvent.NativeFieldInfoPtr__tarrEnabled);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<bool>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossSequenceInitiatedAnalyticsEvent.NativeFieldInfoPtr__tarrEnabled), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005D65 RID: 23909
		// (get) Token: 0x06012203 RID: 74243 RVA: 0x0048EE74 File Offset: 0x0048D074
		// (set) Token: 0x06012204 RID: 74244 RVA: 0x0009A693 File Offset: 0x00098893
		public unsafe SceneAnalyticsEventData _sceneAnalyticsEventData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossSequenceInitiatedAnalyticsEvent.NativeFieldInfoPtr__sceneAnalyticsEventData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SceneAnalyticsEventData>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossSequenceInitiatedAnalyticsEvent.NativeFieldInfoPtr__sceneAnalyticsEventData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400BCA0 RID: 48288
		private static readonly IntPtr NativeFieldInfoPtr__tarrEnabled;

		// Token: 0x0400BCA1 RID: 48289
		private static readonly IntPtr NativeFieldInfoPtr__sceneAnalyticsEventData;

		// Token: 0x0400BCA2 RID: 48290
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Boolean_0;

		// Token: 0x0400BCA3 RID: 48291
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Boolean_SceneAnalyticsEventData_0;

		// Token: 0x0400BCA4 RID: 48292
		private static readonly IntPtr NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0;

		// Token: 0x0400BCA5 RID: 48293
		private static readonly IntPtr NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0;

		// Token: 0x02001908 RID: 6408
		[ObfuscatedName("MonomiPark.SlimeRancher.Analytics.Event.BossSequenceInitiatedAnalyticsEvent+<>c")]
		[Serializable]
		public sealed class __c : Object
		{
			// Token: 0x06019FDE RID: 106462 RVA: 0x00608374 File Offset: 0x00606574
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<BossSequenceInitiatedAnalyticsEvent.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<BossSequenceInitiatedAnalyticsEvent>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BossSequenceInitiatedAnalyticsEvent.__c>.NativeClassPtr);
				BossSequenceInitiatedAnalyticsEvent.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BossSequenceInitiatedAnalyticsEvent.__c>.NativeClassPtr, "<>9");
				BossSequenceInitiatedAnalyticsEvent.__c.NativeFieldInfoPtr___9__5_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BossSequenceInitiatedAnalyticsEvent.__c>.NativeClassPtr, "<>9__5_0");
				BossSequenceInitiatedAnalyticsEvent.__c.NativeFieldInfoPtr___9__5_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BossSequenceInitiatedAnalyticsEvent.__c>.NativeClassPtr, "<>9__5_1");
				BossSequenceInitiatedAnalyticsEvent.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BossSequenceInitiatedAnalyticsEvent.__c>.NativeClassPtr, 100699131);
				BossSequenceInitiatedAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__5_0_Internal_String_KeyValuePair_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BossSequenceInitiatedAnalyticsEvent.__c>.NativeClassPtr, 100699132);
				BossSequenceInitiatedAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__5_1_Internal_Object_KeyValuePair_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BossSequenceInitiatedAnalyticsEvent.__c>.NativeClassPtr, 100699133);
			}

			// Token: 0x06019FDF RID: 106463 RVA: 0x00608418 File Offset: 0x00606618
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BossSequenceInitiatedAnalyticsEvent.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BossSequenceInitiatedAnalyticsEvent.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019FE0 RID: 106464 RVA: 0x00608454 File Offset: 0x00606654
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 363768, XrefRangeEnd = 363769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _GetBody_b__5_0(KeyValuePair<string, Object> k)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(k));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BossSequenceInitiatedAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__5_0_Internal_String_KeyValuePair_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x06019FE1 RID: 106465 RVA: 0x006084A4 File Offset: 0x006066A4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 363769, XrefRangeEnd = 363770, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Object _GetBody_b__5_1(KeyValuePair<string, Object> v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(v));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BossSequenceInitiatedAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__5_1_Internal_Object_KeyValuePair_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}

			// Token: 0x06019FE2 RID: 106466 RVA: 0x000D91F4 File Offset: 0x000D73F4
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17008417 RID: 33815
			// (get) Token: 0x06019FE3 RID: 106467 RVA: 0x006084FC File Offset: 0x006066FC
			// (set) Token: 0x06019FE4 RID: 106468 RVA: 0x000D91FD File Offset: 0x000D73FD
			public unsafe static BossSequenceInitiatedAnalyticsEvent.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(BossSequenceInitiatedAnalyticsEvent.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<BossSequenceInitiatedAnalyticsEvent.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(BossSequenceInitiatedAnalyticsEvent.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17008418 RID: 33816
			// (get) Token: 0x06019FE5 RID: 106469 RVA: 0x00608524 File Offset: 0x00606724
			// (set) Token: 0x06019FE6 RID: 106470 RVA: 0x000D920F File Offset: 0x000D740F
			public unsafe static Func<KeyValuePair<string, Object>, string> __9__5_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(BossSequenceInitiatedAnalyticsEvent.__c.NativeFieldInfoPtr___9__5_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<string, Object>, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(BossSequenceInitiatedAnalyticsEvent.__c.NativeFieldInfoPtr___9__5_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17008419 RID: 33817
			// (get) Token: 0x06019FE7 RID: 106471 RVA: 0x0060854C File Offset: 0x0060674C
			// (set) Token: 0x06019FE8 RID: 106472 RVA: 0x000D9221 File Offset: 0x000D7421
			public unsafe static Func<KeyValuePair<string, Object>, Object> __9__5_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(BossSequenceInitiatedAnalyticsEvent.__c.NativeFieldInfoPtr___9__5_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<string, Object>, Object>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(BossSequenceInitiatedAnalyticsEvent.__c.NativeFieldInfoPtr___9__5_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04010C49 RID: 68681
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04010C4A RID: 68682
			private static readonly IntPtr NativeFieldInfoPtr___9__5_0;

			// Token: 0x04010C4B RID: 68683
			private static readonly IntPtr NativeFieldInfoPtr___9__5_1;

			// Token: 0x04010C4C RID: 68684
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04010C4D RID: 68685
			private static readonly IntPtr NativeMethodInfoPtr__GetBody_b__5_0_Internal_String_KeyValuePair_2_String_Object_0;

			// Token: 0x04010C4E RID: 68686
			private static readonly IntPtr NativeMethodInfoPtr__GetBody_b__5_1_Internal_Object_KeyValuePair_2_String_Object_0;
		}
	}
}
