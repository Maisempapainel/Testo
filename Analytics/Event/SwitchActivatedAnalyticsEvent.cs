using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace Il2CppMonomiPark.SlimeRancher.Analytics.Event
{
	// Token: 0x02000E0D RID: 3597
	public class SwitchActivatedAnalyticsEvent : Object
	{
		// Token: 0x0601256E RID: 75118 RVA: 0x0049A2BC File Offset: 0x004984BC
		// Note: this type is marked as 'beforefieldinit'.
		static SwitchActivatedAnalyticsEvent()
		{
			Il2CppClassPointerStore<SwitchActivatedAnalyticsEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Analytics.Event", "SwitchActivatedAnalyticsEvent");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SwitchActivatedAnalyticsEvent>.NativeClassPtr);
			SwitchActivatedAnalyticsEvent.NativeFieldInfoPtr__switchDefId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SwitchActivatedAnalyticsEvent>.NativeClassPtr, "_switchDefId");
			SwitchActivatedAnalyticsEvent.NativeFieldInfoPtr__switchDefName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SwitchActivatedAnalyticsEvent>.NativeClassPtr, "_switchDefName");
			SwitchActivatedAnalyticsEvent.NativeFieldInfoPtr__state = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SwitchActivatedAnalyticsEvent>.NativeClassPtr, "_state");
			SwitchActivatedAnalyticsEvent.NativeFieldInfoPtr__sceneAnalyticsEventData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SwitchActivatedAnalyticsEvent>.NativeClassPtr, "_sceneAnalyticsEventData");
			SwitchActivatedAnalyticsEvent.NativeFieldInfoPtr_SWITCH_STATE_STRINGS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SwitchActivatedAnalyticsEvent>.NativeClassPtr, "SWITCH_STATE_STRINGS");
			SwitchActivatedAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_String_String_State_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SwitchActivatedAnalyticsEvent>.NativeClassPtr, 100699567);
			SwitchActivatedAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_String_String_State_SceneAnalyticsEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SwitchActivatedAnalyticsEvent>.NativeClassPtr, 100699568);
			SwitchActivatedAnalyticsEvent.NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SwitchActivatedAnalyticsEvent>.NativeClassPtr, 100699569);
			SwitchActivatedAnalyticsEvent.NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SwitchActivatedAnalyticsEvent>.NativeClassPtr, 100699570);
		}

		// Token: 0x0601256F RID: 75119 RVA: 0x0049A3A0 File Offset: 0x004985A0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 370132, RefRangeEnd = 370134, XrefRangeStart = 370130, XrefRangeEnd = 370132, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SwitchActivatedAnalyticsEvent(string switchDefId, string switchDefName, SwitchHandler.State state) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SwitchActivatedAnalyticsEvent>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(switchDefId);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(switchDefName);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref state;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SwitchActivatedAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_String_String_State_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06012570 RID: 75120 RVA: 0x0049A40C File Offset: 0x0049860C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 370171, RefRangeEnd = 370172, XrefRangeStart = 370134, XrefRangeEnd = 370171, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SwitchActivatedAnalyticsEvent(string switchDefId, string switchDefName, SwitchHandler.State state, SceneAnalyticsEventData sceneAnalyticsEventData) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SwitchActivatedAnalyticsEvent>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(switchDefId);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(switchDefName);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref state;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sceneAnalyticsEventData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SwitchActivatedAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_String_String_State_SceneAnalyticsEventData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06012571 RID: 75121 RVA: 0x0049A48C File Offset: 0x0049868C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 370172, XrefRangeEnd = 370174, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual string GetName()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SwitchActivatedAnalyticsEvent.NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06012572 RID: 75122 RVA: 0x0049A4C4 File Offset: 0x004986C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 370174, XrefRangeEnd = 370228, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Dictionary<string, Object> GetBody()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SwitchActivatedAnalyticsEvent.NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Dictionary<string, Object>>(intPtr3) : null;
		}

		// Token: 0x06012573 RID: 75123 RVA: 0x0009C67F File Offset: 0x0009A87F
		public SwitchActivatedAnalyticsEvent(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17005E5A RID: 24154
		// (get) Token: 0x06012574 RID: 75124 RVA: 0x0049A504 File Offset: 0x00498704
		// (set) Token: 0x06012575 RID: 75125 RVA: 0x0009C688 File Offset: 0x0009A888
		public unsafe AnalyticsEventField<string> _switchDefId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SwitchActivatedAnalyticsEvent.NativeFieldInfoPtr__switchDefId);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SwitchActivatedAnalyticsEvent.NativeFieldInfoPtr__switchDefId), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005E5B RID: 24155
		// (get) Token: 0x06012576 RID: 75126 RVA: 0x0049A534 File Offset: 0x00498734
		// (set) Token: 0x06012577 RID: 75127 RVA: 0x0009C6A7 File Offset: 0x0009A8A7
		public unsafe AnalyticsEventField<string> _switchDefName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SwitchActivatedAnalyticsEvent.NativeFieldInfoPtr__switchDefName);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SwitchActivatedAnalyticsEvent.NativeFieldInfoPtr__switchDefName), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005E5C RID: 24156
		// (get) Token: 0x06012578 RID: 75128 RVA: 0x0049A564 File Offset: 0x00498764
		// (set) Token: 0x06012579 RID: 75129 RVA: 0x0009C6C6 File Offset: 0x0009A8C6
		public unsafe AnalyticsEventField<string> _state
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SwitchActivatedAnalyticsEvent.NativeFieldInfoPtr__state);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SwitchActivatedAnalyticsEvent.NativeFieldInfoPtr__state), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005E5D RID: 24157
		// (get) Token: 0x0601257A RID: 75130 RVA: 0x0049A594 File Offset: 0x00498794
		// (set) Token: 0x0601257B RID: 75131 RVA: 0x0009C6E5 File Offset: 0x0009A8E5
		public unsafe SceneAnalyticsEventData _sceneAnalyticsEventData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SwitchActivatedAnalyticsEvent.NativeFieldInfoPtr__sceneAnalyticsEventData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SceneAnalyticsEventData>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SwitchActivatedAnalyticsEvent.NativeFieldInfoPtr__sceneAnalyticsEventData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005E5E RID: 24158
		// (get) Token: 0x0601257C RID: 75132 RVA: 0x0049A5C4 File Offset: 0x004987C4
		// (set) Token: 0x0601257D RID: 75133 RVA: 0x0009C704 File Offset: 0x0009A904
		public unsafe static Dictionary<SwitchHandler.State, string> SWITCH_STATE_STRINGS
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(SwitchActivatedAnalyticsEvent.NativeFieldInfoPtr_SWITCH_STATE_STRINGS, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<SwitchHandler.State, string>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SwitchActivatedAnalyticsEvent.NativeFieldInfoPtr_SWITCH_STATE_STRINGS, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400BE99 RID: 48793
		private static readonly IntPtr NativeFieldInfoPtr__switchDefId;

		// Token: 0x0400BE9A RID: 48794
		private static readonly IntPtr NativeFieldInfoPtr__switchDefName;

		// Token: 0x0400BE9B RID: 48795
		private static readonly IntPtr NativeFieldInfoPtr__state;

		// Token: 0x0400BE9C RID: 48796
		private static readonly IntPtr NativeFieldInfoPtr__sceneAnalyticsEventData;

		// Token: 0x0400BE9D RID: 48797
		private static readonly IntPtr NativeFieldInfoPtr_SWITCH_STATE_STRINGS;

		// Token: 0x0400BE9E RID: 48798
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_String_State_0;

		// Token: 0x0400BE9F RID: 48799
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_String_State_SceneAnalyticsEventData_0;

		// Token: 0x0400BEA0 RID: 48800
		private static readonly IntPtr NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0;

		// Token: 0x0400BEA1 RID: 48801
		private static readonly IntPtr NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0;

		// Token: 0x02001937 RID: 6455
		[ObfuscatedName("MonomiPark.SlimeRancher.Analytics.Event.SwitchActivatedAnalyticsEvent+<>c")]
		[Serializable]
		public sealed class __c : Object
		{
			// Token: 0x0601A1D8 RID: 106968 RVA: 0x0060DF74 File Offset: 0x0060C174
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<SwitchActivatedAnalyticsEvent.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<SwitchActivatedAnalyticsEvent>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SwitchActivatedAnalyticsEvent.__c>.NativeClassPtr);
				SwitchActivatedAnalyticsEvent.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SwitchActivatedAnalyticsEvent.__c>.NativeClassPtr, "<>9");
				SwitchActivatedAnalyticsEvent.__c.NativeFieldInfoPtr___9__8_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SwitchActivatedAnalyticsEvent.__c>.NativeClassPtr, "<>9__8_0");
				SwitchActivatedAnalyticsEvent.__c.NativeFieldInfoPtr___9__8_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SwitchActivatedAnalyticsEvent.__c>.NativeClassPtr, "<>9__8_1");
				SwitchActivatedAnalyticsEvent.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SwitchActivatedAnalyticsEvent.__c>.NativeClassPtr, 100699573);
				SwitchActivatedAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__8_0_Internal_String_KeyValuePair_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SwitchActivatedAnalyticsEvent.__c>.NativeClassPtr, 100699574);
				SwitchActivatedAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__8_1_Internal_Object_KeyValuePair_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SwitchActivatedAnalyticsEvent.__c>.NativeClassPtr, 100699575);
			}

			// Token: 0x0601A1D9 RID: 106969 RVA: 0x0060E018 File Offset: 0x0060C218
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SwitchActivatedAnalyticsEvent.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SwitchActivatedAnalyticsEvent.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601A1DA RID: 106970 RVA: 0x0060E054 File Offset: 0x0060C254
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 370128, XrefRangeEnd = 370129, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _GetBody_b__8_0(KeyValuePair<string, Object> k)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(k));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SwitchActivatedAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__8_0_Internal_String_KeyValuePair_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x0601A1DB RID: 106971 RVA: 0x0060E0A4 File Offset: 0x0060C2A4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 370129, XrefRangeEnd = 370130, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Object _GetBody_b__8_1(KeyValuePair<string, Object> v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(v));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SwitchActivatedAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__8_1_Internal_Object_KeyValuePair_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}

			// Token: 0x0601A1DC RID: 106972 RVA: 0x000D9D46 File Offset: 0x000D7F46
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x170084A1 RID: 33953
			// (get) Token: 0x0601A1DD RID: 106973 RVA: 0x0060E0FC File Offset: 0x0060C2FC
			// (set) Token: 0x0601A1DE RID: 106974 RVA: 0x000D9D4F File Offset: 0x000D7F4F
			public unsafe static SwitchActivatedAnalyticsEvent.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(SwitchActivatedAnalyticsEvent.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<SwitchActivatedAnalyticsEvent.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(SwitchActivatedAnalyticsEvent.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170084A2 RID: 33954
			// (get) Token: 0x0601A1DF RID: 106975 RVA: 0x0060E124 File Offset: 0x0060C324
			// (set) Token: 0x0601A1E0 RID: 106976 RVA: 0x000D9D61 File Offset: 0x000D7F61
			public unsafe static Func<KeyValuePair<string, Object>, string> __9__8_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(SwitchActivatedAnalyticsEvent.__c.NativeFieldInfoPtr___9__8_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<string, Object>, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(SwitchActivatedAnalyticsEvent.__c.NativeFieldInfoPtr___9__8_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170084A3 RID: 33955
			// (get) Token: 0x0601A1E1 RID: 106977 RVA: 0x0060E14C File Offset: 0x0060C34C
			// (set) Token: 0x0601A1E2 RID: 106978 RVA: 0x000D9D73 File Offset: 0x000D7F73
			public unsafe static Func<KeyValuePair<string, Object>, Object> __9__8_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(SwitchActivatedAnalyticsEvent.__c.NativeFieldInfoPtr___9__8_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<string, Object>, Object>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(SwitchActivatedAnalyticsEvent.__c.NativeFieldInfoPtr___9__8_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04010D66 RID: 68966
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04010D67 RID: 68967
			private static readonly IntPtr NativeFieldInfoPtr___9__8_0;

			// Token: 0x04010D68 RID: 68968
			private static readonly IntPtr NativeFieldInfoPtr___9__8_1;

			// Token: 0x04010D69 RID: 68969
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04010D6A RID: 68970
			private static readonly IntPtr NativeMethodInfoPtr__GetBody_b__8_0_Internal_String_KeyValuePair_2_String_Object_0;

			// Token: 0x04010D6B RID: 68971
			private static readonly IntPtr NativeMethodInfoPtr__GetBody_b__8_1_Internal_Object_KeyValuePair_2_String_Object_0;
		}
	}
}
