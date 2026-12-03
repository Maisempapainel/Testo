using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace Il2CppMonomiPark.SlimeRancher.Analytics.Event
{
	// Token: 0x02000DCA RID: 3530
	public class CropClearedAnalyticsEvent : Object
	{
		// Token: 0x06012211 RID: 74257 RVA: 0x0048F138 File Offset: 0x0048D338
		// Note: this type is marked as 'beforefieldinit'.
		static CropClearedAnalyticsEvent()
		{
			Il2CppClassPointerStore<CropClearedAnalyticsEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Analytics.Event", "CropClearedAnalyticsEvent");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CropClearedAnalyticsEvent>.NativeClassPtr);
			CropClearedAnalyticsEvent.NativeFieldInfoPtr__spendId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CropClearedAnalyticsEvent>.NativeClassPtr, "_spendId");
			CropClearedAnalyticsEvent.NativeFieldInfoPtr__sceneAnalyticsEventData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CropClearedAnalyticsEvent>.NativeClassPtr, "_sceneAnalyticsEventData");
			CropClearedAnalyticsEvent.NativeFieldInfoPtr__playerLocationAnalyticsEventData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CropClearedAnalyticsEvent>.NativeClassPtr, "_playerLocationAnalyticsEventData");
			CropClearedAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CropClearedAnalyticsEvent>.NativeClassPtr, 100699142);
			CropClearedAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_String_SceneAnalyticsEventData_PlayerLocationAnalyticsEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CropClearedAnalyticsEvent>.NativeClassPtr, 100699143);
			CropClearedAnalyticsEvent.NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CropClearedAnalyticsEvent>.NativeClassPtr, 100699144);
			CropClearedAnalyticsEvent.NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CropClearedAnalyticsEvent>.NativeClassPtr, 100699145);
		}

		// Token: 0x06012212 RID: 74258 RVA: 0x0048F1F4 File Offset: 0x0048D3F4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 363968, RefRangeEnd = 363970, XrefRangeStart = 363948, XrefRangeEnd = 363968, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CropClearedAnalyticsEvent(string spendId) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CropClearedAnalyticsEvent>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(spendId);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CropClearedAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06012213 RID: 74259 RVA: 0x0048F240 File Offset: 0x0048D440
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 363970, XrefRangeEnd = 363985, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CropClearedAnalyticsEvent(string name, SceneAnalyticsEventData sceneAnalyticsEventData, PlayerLocationAnalyticsEventData playerLocationAnalyticsEventData) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CropClearedAnalyticsEvent>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sceneAnalyticsEventData);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(playerLocationAnalyticsEventData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CropClearedAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_String_SceneAnalyticsEventData_PlayerLocationAnalyticsEventData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06012214 RID: 74260 RVA: 0x0048F2B0 File Offset: 0x0048D4B0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 363985, XrefRangeEnd = 363987, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual string GetName()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CropClearedAnalyticsEvent.NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06012215 RID: 74261 RVA: 0x0048F2E8 File Offset: 0x0048D4E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 363987, XrefRangeEnd = 364036, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Dictionary<string, Object> GetBody()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CropClearedAnalyticsEvent.NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Dictionary<string, Object>>(intPtr3) : null;
		}

		// Token: 0x06012216 RID: 74262 RVA: 0x0009A718 File Offset: 0x00098918
		public CropClearedAnalyticsEvent(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17005D69 RID: 23913
		// (get) Token: 0x06012217 RID: 74263 RVA: 0x0048F328 File Offset: 0x0048D528
		// (set) Token: 0x06012218 RID: 74264 RVA: 0x0009A721 File Offset: 0x00098921
		public unsafe AnalyticsEventField<string> _spendId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CropClearedAnalyticsEvent.NativeFieldInfoPtr__spendId);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CropClearedAnalyticsEvent.NativeFieldInfoPtr__spendId), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005D6A RID: 23914
		// (get) Token: 0x06012219 RID: 74265 RVA: 0x0048F358 File Offset: 0x0048D558
		// (set) Token: 0x0601221A RID: 74266 RVA: 0x0009A740 File Offset: 0x00098940
		public unsafe SceneAnalyticsEventData _sceneAnalyticsEventData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CropClearedAnalyticsEvent.NativeFieldInfoPtr__sceneAnalyticsEventData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SceneAnalyticsEventData>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CropClearedAnalyticsEvent.NativeFieldInfoPtr__sceneAnalyticsEventData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005D6B RID: 23915
		// (get) Token: 0x0601221B RID: 74267 RVA: 0x0048F388 File Offset: 0x0048D588
		// (set) Token: 0x0601221C RID: 74268 RVA: 0x0009A75F File Offset: 0x0009895F
		public unsafe PlayerLocationAnalyticsEventData _playerLocationAnalyticsEventData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CropClearedAnalyticsEvent.NativeFieldInfoPtr__playerLocationAnalyticsEventData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PlayerLocationAnalyticsEventData>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CropClearedAnalyticsEvent.NativeFieldInfoPtr__playerLocationAnalyticsEventData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400BCAD RID: 48301
		private static readonly IntPtr NativeFieldInfoPtr__spendId;

		// Token: 0x0400BCAE RID: 48302
		private static readonly IntPtr NativeFieldInfoPtr__sceneAnalyticsEventData;

		// Token: 0x0400BCAF RID: 48303
		private static readonly IntPtr NativeFieldInfoPtr__playerLocationAnalyticsEventData;

		// Token: 0x0400BCB0 RID: 48304
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

		// Token: 0x0400BCB1 RID: 48305
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_SceneAnalyticsEventData_PlayerLocationAnalyticsEventData_0;

		// Token: 0x0400BCB2 RID: 48306
		private static readonly IntPtr NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0;

		// Token: 0x0400BCB3 RID: 48307
		private static readonly IntPtr NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0;

		// Token: 0x0200190A RID: 6410
		[ObfuscatedName("MonomiPark.SlimeRancher.Analytics.Event.CropClearedAnalyticsEvent+<>c")]
		[Serializable]
		public sealed class __c : Object
		{
			// Token: 0x06019FF4 RID: 106484 RVA: 0x00608774 File Offset: 0x00606974
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<CropClearedAnalyticsEvent.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<CropClearedAnalyticsEvent>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CropClearedAnalyticsEvent.__c>.NativeClassPtr);
				CropClearedAnalyticsEvent.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CropClearedAnalyticsEvent.__c>.NativeClassPtr, "<>9");
				CropClearedAnalyticsEvent.__c.NativeFieldInfoPtr___9__6_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CropClearedAnalyticsEvent.__c>.NativeClassPtr, "<>9__6_0");
				CropClearedAnalyticsEvent.__c.NativeFieldInfoPtr___9__6_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CropClearedAnalyticsEvent.__c>.NativeClassPtr, "<>9__6_1");
				CropClearedAnalyticsEvent.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CropClearedAnalyticsEvent.__c>.NativeClassPtr, 100699147);
				CropClearedAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__6_0_Internal_String_KeyValuePair_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CropClearedAnalyticsEvent.__c>.NativeClassPtr, 100699148);
				CropClearedAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__6_1_Internal_Object_KeyValuePair_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CropClearedAnalyticsEvent.__c>.NativeClassPtr, 100699149);
			}

			// Token: 0x06019FF5 RID: 106485 RVA: 0x00608818 File Offset: 0x00606A18
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CropClearedAnalyticsEvent.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CropClearedAnalyticsEvent.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019FF6 RID: 106486 RVA: 0x00608854 File Offset: 0x00606A54
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 363946, XrefRangeEnd = 363947, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _GetBody_b__6_0(KeyValuePair<string, Object> k)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(k));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CropClearedAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__6_0_Internal_String_KeyValuePair_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x06019FF7 RID: 106487 RVA: 0x006088A4 File Offset: 0x00606AA4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 363947, XrefRangeEnd = 363948, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Object _GetBody_b__6_1(KeyValuePair<string, Object> v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(v));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CropClearedAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__6_1_Internal_Object_KeyValuePair_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}

			// Token: 0x06019FF8 RID: 106488 RVA: 0x000D9272 File Offset: 0x000D7472
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x1700841D RID: 33821
			// (get) Token: 0x06019FF9 RID: 106489 RVA: 0x006088FC File Offset: 0x00606AFC
			// (set) Token: 0x06019FFA RID: 106490 RVA: 0x000D927B File Offset: 0x000D747B
			public unsafe static CropClearedAnalyticsEvent.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(CropClearedAnalyticsEvent.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CropClearedAnalyticsEvent.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(CropClearedAnalyticsEvent.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700841E RID: 33822
			// (get) Token: 0x06019FFB RID: 106491 RVA: 0x00608924 File Offset: 0x00606B24
			// (set) Token: 0x06019FFC RID: 106492 RVA: 0x000D928D File Offset: 0x000D748D
			public unsafe static Func<KeyValuePair<string, Object>, string> __9__6_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(CropClearedAnalyticsEvent.__c.NativeFieldInfoPtr___9__6_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<string, Object>, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(CropClearedAnalyticsEvent.__c.NativeFieldInfoPtr___9__6_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700841F RID: 33823
			// (get) Token: 0x06019FFD RID: 106493 RVA: 0x0060894C File Offset: 0x00606B4C
			// (set) Token: 0x06019FFE RID: 106494 RVA: 0x000D929F File Offset: 0x000D749F
			public unsafe static Func<KeyValuePair<string, Object>, Object> __9__6_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(CropClearedAnalyticsEvent.__c.NativeFieldInfoPtr___9__6_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<string, Object>, Object>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(CropClearedAnalyticsEvent.__c.NativeFieldInfoPtr___9__6_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04010C55 RID: 68693
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04010C56 RID: 68694
			private static readonly IntPtr NativeFieldInfoPtr___9__6_0;

			// Token: 0x04010C57 RID: 68695
			private static readonly IntPtr NativeFieldInfoPtr___9__6_1;

			// Token: 0x04010C58 RID: 68696
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04010C59 RID: 68697
			private static readonly IntPtr NativeMethodInfoPtr__GetBody_b__6_0_Internal_String_KeyValuePair_2_String_Object_0;

			// Token: 0x04010C5A RID: 68698
			private static readonly IntPtr NativeMethodInfoPtr__GetBody_b__6_1_Internal_Object_KeyValuePair_2_String_Object_0;
		}
	}
}
