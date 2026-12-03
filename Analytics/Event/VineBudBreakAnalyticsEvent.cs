using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.Analytics.Event
{
	// Token: 0x02000E12 RID: 3602
	public class VineBudBreakAnalyticsEvent : Il2CppSystem.Object
	{
		// Token: 0x060125B1 RID: 75185 RVA: 0x0049B0BC File Offset: 0x004992BC
		// Note: this type is marked as 'beforefieldinit'.
		static VineBudBreakAnalyticsEvent()
		{
			Il2CppClassPointerStore<VineBudBreakAnalyticsEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Analytics.Event", "VineBudBreakAnalyticsEvent");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VineBudBreakAnalyticsEvent>.NativeClassPtr);
			VineBudBreakAnalyticsEvent.NativeFieldInfoPtr__playerPosition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VineBudBreakAnalyticsEvent>.NativeClassPtr, "_playerPosition");
			VineBudBreakAnalyticsEvent.NativeFieldInfoPtr__sceneAnalyticsEventData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VineBudBreakAnalyticsEvent>.NativeClassPtr, "_sceneAnalyticsEventData");
			VineBudBreakAnalyticsEvent.NativeFieldInfoPtr__playerLocationAnalyticsEventData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VineBudBreakAnalyticsEvent>.NativeClassPtr, "_playerLocationAnalyticsEventData");
			VineBudBreakAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VineBudBreakAnalyticsEvent>.NativeClassPtr, 100699609);
			VineBudBreakAnalyticsEvent.NativeMethodInfoPtr__ctor_Protected_Void_Vector3_SceneAnalyticsEventData_PlayerLocationAnalyticsEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VineBudBreakAnalyticsEvent>.NativeClassPtr, 100699610);
			VineBudBreakAnalyticsEvent.NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VineBudBreakAnalyticsEvent>.NativeClassPtr, 100699611);
			VineBudBreakAnalyticsEvent.NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VineBudBreakAnalyticsEvent>.NativeClassPtr, 100699612);
			VineBudBreakAnalyticsEvent.NativeMethodInfoPtr_CreateTestData_Public_Static_VineBudBreakAnalyticsEvent_Vector3_SceneAnalyticsEventData_PlayerLocationAnalyticsEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VineBudBreakAnalyticsEvent>.NativeClassPtr, 100699613);
		}

		// Token: 0x060125B2 RID: 75186 RVA: 0x0049B18C File Offset: 0x0049938C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 370705, RefRangeEnd = 370706, XrefRangeStart = 370673, XrefRangeEnd = 370705, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe VineBudBreakAnalyticsEvent() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VineBudBreakAnalyticsEvent>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VineBudBreakAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060125B3 RID: 75187 RVA: 0x0049B1C8 File Offset: 0x004993C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 370706, XrefRangeEnd = 370722, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe VineBudBreakAnalyticsEvent(Vector3 playerPosition, SceneAnalyticsEventData sceneAnalyticsEventData, PlayerLocationAnalyticsEventData playerLocationAnalyticsEventData) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VineBudBreakAnalyticsEvent>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref playerPosition;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sceneAnalyticsEventData);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(playerLocationAnalyticsEventData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VineBudBreakAnalyticsEvent.NativeMethodInfoPtr__ctor_Protected_Void_Vector3_SceneAnalyticsEventData_PlayerLocationAnalyticsEventData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060125B4 RID: 75188 RVA: 0x0049B234 File Offset: 0x00499434
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 370722, XrefRangeEnd = 370724, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual string GetName()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VineBudBreakAnalyticsEvent.NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060125B5 RID: 75189 RVA: 0x0049B26C File Offset: 0x0049946C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 370724, XrefRangeEnd = 370773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Dictionary<string, Il2CppSystem.Object> GetBody()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VineBudBreakAnalyticsEvent.NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Dictionary<string, Il2CppSystem.Object>>(intPtr3) : null;
		}

		// Token: 0x060125B6 RID: 75190 RVA: 0x0049B2AC File Offset: 0x004994AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 370773, XrefRangeEnd = 370791, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static VineBudBreakAnalyticsEvent CreateTestData(Vector3 playerPosition, SceneAnalyticsEventData sceneAnalyticsEventData, PlayerLocationAnalyticsEventData playerLocationAnalyticsEventData)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref playerPosition;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sceneAnalyticsEventData);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(playerLocationAnalyticsEventData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VineBudBreakAnalyticsEvent.NativeMethodInfoPtr_CreateTestData_Public_Static_VineBudBreakAnalyticsEvent_Vector3_SceneAnalyticsEventData_PlayerLocationAnalyticsEventData_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<VineBudBreakAnalyticsEvent>(intPtr3) : null;
		}

		// Token: 0x060125B7 RID: 75191 RVA: 0x0009C8CD File Offset: 0x0009AACD
		public VineBudBreakAnalyticsEvent(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17005E6C RID: 24172
		// (get) Token: 0x060125B8 RID: 75192 RVA: 0x0049B310 File Offset: 0x00499510
		// (set) Token: 0x060125B9 RID: 75193 RVA: 0x0009C8D6 File Offset: 0x0009AAD6
		public unsafe AnalyticsEventField<string> _playerPosition
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VineBudBreakAnalyticsEvent.NativeFieldInfoPtr__playerPosition);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VineBudBreakAnalyticsEvent.NativeFieldInfoPtr__playerPosition), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005E6D RID: 24173
		// (get) Token: 0x060125BA RID: 75194 RVA: 0x0049B340 File Offset: 0x00499540
		// (set) Token: 0x060125BB RID: 75195 RVA: 0x0009C8F5 File Offset: 0x0009AAF5
		public unsafe SceneAnalyticsEventData _sceneAnalyticsEventData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VineBudBreakAnalyticsEvent.NativeFieldInfoPtr__sceneAnalyticsEventData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SceneAnalyticsEventData>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VineBudBreakAnalyticsEvent.NativeFieldInfoPtr__sceneAnalyticsEventData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005E6E RID: 24174
		// (get) Token: 0x060125BC RID: 75196 RVA: 0x0049B370 File Offset: 0x00499570
		// (set) Token: 0x060125BD RID: 75197 RVA: 0x0009C914 File Offset: 0x0009AB14
		public unsafe PlayerLocationAnalyticsEventData _playerLocationAnalyticsEventData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VineBudBreakAnalyticsEvent.NativeFieldInfoPtr__playerLocationAnalyticsEventData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PlayerLocationAnalyticsEventData>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VineBudBreakAnalyticsEvent.NativeFieldInfoPtr__playerLocationAnalyticsEventData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400BEC0 RID: 48832
		private static readonly IntPtr NativeFieldInfoPtr__playerPosition;

		// Token: 0x0400BEC1 RID: 48833
		private static readonly IntPtr NativeFieldInfoPtr__sceneAnalyticsEventData;

		// Token: 0x0400BEC2 RID: 48834
		private static readonly IntPtr NativeFieldInfoPtr__playerLocationAnalyticsEventData;

		// Token: 0x0400BEC3 RID: 48835
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0400BEC4 RID: 48836
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_Vector3_SceneAnalyticsEventData_PlayerLocationAnalyticsEventData_0;

		// Token: 0x0400BEC5 RID: 48837
		private static readonly IntPtr NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0;

		// Token: 0x0400BEC6 RID: 48838
		private static readonly IntPtr NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0;

		// Token: 0x0400BEC7 RID: 48839
		private static readonly IntPtr NativeMethodInfoPtr_CreateTestData_Public_Static_VineBudBreakAnalyticsEvent_Vector3_SceneAnalyticsEventData_PlayerLocationAnalyticsEventData_0;

		// Token: 0x0200193C RID: 6460
		[ObfuscatedName("MonomiPark.SlimeRancher.Analytics.Event.VineBudBreakAnalyticsEvent+<>c")]
		[Serializable]
		public sealed class __c : Il2CppSystem.Object
		{
			// Token: 0x0601A20F RID: 107023 RVA: 0x0060E974 File Offset: 0x0060CB74
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<VineBudBreakAnalyticsEvent.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<VineBudBreakAnalyticsEvent>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VineBudBreakAnalyticsEvent.__c>.NativeClassPtr);
				VineBudBreakAnalyticsEvent.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VineBudBreakAnalyticsEvent.__c>.NativeClassPtr, "<>9");
				VineBudBreakAnalyticsEvent.__c.NativeFieldInfoPtr___9__6_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VineBudBreakAnalyticsEvent.__c>.NativeClassPtr, "<>9__6_0");
				VineBudBreakAnalyticsEvent.__c.NativeFieldInfoPtr___9__6_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VineBudBreakAnalyticsEvent.__c>.NativeClassPtr, "<>9__6_1");
				VineBudBreakAnalyticsEvent.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VineBudBreakAnalyticsEvent.__c>.NativeClassPtr, 100699615);
				VineBudBreakAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__6_0_Internal_String_KeyValuePair_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VineBudBreakAnalyticsEvent.__c>.NativeClassPtr, 100699616);
				VineBudBreakAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__6_1_Internal_Object_KeyValuePair_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VineBudBreakAnalyticsEvent.__c>.NativeClassPtr, 100699617);
			}

			// Token: 0x0601A210 RID: 107024 RVA: 0x0060EA18 File Offset: 0x0060CC18
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VineBudBreakAnalyticsEvent.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VineBudBreakAnalyticsEvent.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601A211 RID: 107025 RVA: 0x0060EA54 File Offset: 0x0060CC54
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 370671, XrefRangeEnd = 370672, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _GetBody_b__6_0(KeyValuePair<string, Il2CppSystem.Object> k)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(k));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VineBudBreakAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__6_0_Internal_String_KeyValuePair_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x0601A212 RID: 107026 RVA: 0x0060EAA4 File Offset: 0x0060CCA4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 370672, XrefRangeEnd = 370673, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Il2CppSystem.Object _GetBody_b__6_1(KeyValuePair<string, Il2CppSystem.Object> v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(v));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VineBudBreakAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__6_1_Internal_Object_KeyValuePair_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppSystem.Object>(intPtr3) : null;
			}

			// Token: 0x0601A213 RID: 107027 RVA: 0x000D9E81 File Offset: 0x000D8081
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x170084B0 RID: 33968
			// (get) Token: 0x0601A214 RID: 107028 RVA: 0x0060EAFC File Offset: 0x0060CCFC
			// (set) Token: 0x0601A215 RID: 107029 RVA: 0x000D9E8A File Offset: 0x000D808A
			public unsafe static VineBudBreakAnalyticsEvent.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(VineBudBreakAnalyticsEvent.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<VineBudBreakAnalyticsEvent.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(VineBudBreakAnalyticsEvent.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170084B1 RID: 33969
			// (get) Token: 0x0601A216 RID: 107030 RVA: 0x0060EB24 File Offset: 0x0060CD24
			// (set) Token: 0x0601A217 RID: 107031 RVA: 0x000D9E9C File Offset: 0x000D809C
			public unsafe static Func<KeyValuePair<string, Il2CppSystem.Object>, string> __9__6_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(VineBudBreakAnalyticsEvent.__c.NativeFieldInfoPtr___9__6_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<string, Il2CppSystem.Object>, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(VineBudBreakAnalyticsEvent.__c.NativeFieldInfoPtr___9__6_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170084B2 RID: 33970
			// (get) Token: 0x0601A218 RID: 107032 RVA: 0x0060EB4C File Offset: 0x0060CD4C
			// (set) Token: 0x0601A219 RID: 107033 RVA: 0x000D9EAE File Offset: 0x000D80AE
			public unsafe static Func<KeyValuePair<string, Il2CppSystem.Object>, Il2CppSystem.Object> __9__6_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(VineBudBreakAnalyticsEvent.__c.NativeFieldInfoPtr___9__6_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<string, Il2CppSystem.Object>, Il2CppSystem.Object>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(VineBudBreakAnalyticsEvent.__c.NativeFieldInfoPtr___9__6_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04010D84 RID: 68996
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04010D85 RID: 68997
			private static readonly IntPtr NativeFieldInfoPtr___9__6_0;

			// Token: 0x04010D86 RID: 68998
			private static readonly IntPtr NativeFieldInfoPtr___9__6_1;

			// Token: 0x04010D87 RID: 68999
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04010D88 RID: 69000
			private static readonly IntPtr NativeMethodInfoPtr__GetBody_b__6_0_Internal_String_KeyValuePair_2_String_Object_0;

			// Token: 0x04010D89 RID: 69001
			private static readonly IntPtr NativeMethodInfoPtr__GetBody_b__6_1_Internal_Object_KeyValuePair_2_String_Object_0;
		}
	}
}
