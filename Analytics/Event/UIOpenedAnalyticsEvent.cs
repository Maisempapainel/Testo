using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace Il2CppMonomiPark.SlimeRancher.Analytics.Event
{
	// Token: 0x02000E11 RID: 3601
	public class UIOpenedAnalyticsEvent : Object
	{
		// Token: 0x060125A5 RID: 75173 RVA: 0x0049AE30 File Offset: 0x00499030
		// Note: this type is marked as 'beforefieldinit'.
		static UIOpenedAnalyticsEvent()
		{
			Il2CppClassPointerStore<UIOpenedAnalyticsEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Analytics.Event", "UIOpenedAnalyticsEvent");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UIOpenedAnalyticsEvent>.NativeClassPtr);
			UIOpenedAnalyticsEvent.NativeFieldInfoPtr__uiSessionId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIOpenedAnalyticsEvent>.NativeClassPtr, "_uiSessionId");
			UIOpenedAnalyticsEvent.NativeFieldInfoPtr__uiName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIOpenedAnalyticsEvent>.NativeClassPtr, "_uiName");
			UIOpenedAnalyticsEvent.NativeFieldInfoPtr__sceneAnalyticsEventData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIOpenedAnalyticsEvent>.NativeClassPtr, "_sceneAnalyticsEventData");
			UIOpenedAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_Guid_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIOpenedAnalyticsEvent>.NativeClassPtr, 100699601);
			UIOpenedAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_Guid_String_SceneAnalyticsEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIOpenedAnalyticsEvent>.NativeClassPtr, 100699602);
			UIOpenedAnalyticsEvent.NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIOpenedAnalyticsEvent>.NativeClassPtr, 100699603);
			UIOpenedAnalyticsEvent.NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIOpenedAnalyticsEvent>.NativeClassPtr, 100699604);
		}

		// Token: 0x060125A6 RID: 75174 RVA: 0x0049AEEC File Offset: 0x004990EC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 370596, RefRangeEnd = 370597, XrefRangeStart = 370573, XrefRangeEnd = 370596, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UIOpenedAnalyticsEvent(Guid uiSessionId, string uiName) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UIOpenedAnalyticsEvent>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref uiSessionId;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(uiName);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIOpenedAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_Guid_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060125A7 RID: 75175 RVA: 0x0049AF48 File Offset: 0x00499148
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 370597, XrefRangeEnd = 370619, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UIOpenedAnalyticsEvent(Guid uiSessionId, string uiName, SceneAnalyticsEventData sceneAnalyticsEventData) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UIOpenedAnalyticsEvent>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref uiSessionId;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(uiName);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sceneAnalyticsEventData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIOpenedAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_Guid_String_SceneAnalyticsEventData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060125A8 RID: 75176 RVA: 0x0049AFB4 File Offset: 0x004991B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 370619, XrefRangeEnd = 370621, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual string GetName()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIOpenedAnalyticsEvent.NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060125A9 RID: 75177 RVA: 0x0049AFEC File Offset: 0x004991EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 370621, XrefRangeEnd = 370671, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Dictionary<string, Object> GetBody()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIOpenedAnalyticsEvent.NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Dictionary<string, Object>>(intPtr3) : null;
		}

		// Token: 0x060125AA RID: 75178 RVA: 0x0009C867 File Offset: 0x0009AA67
		public UIOpenedAnalyticsEvent(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17005E69 RID: 24169
		// (get) Token: 0x060125AB RID: 75179 RVA: 0x0049B02C File Offset: 0x0049922C
		// (set) Token: 0x060125AC RID: 75180 RVA: 0x0009C870 File Offset: 0x0009AA70
		public unsafe AnalyticsEventField<string> _uiSessionId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIOpenedAnalyticsEvent.NativeFieldInfoPtr__uiSessionId);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIOpenedAnalyticsEvent.NativeFieldInfoPtr__uiSessionId), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005E6A RID: 24170
		// (get) Token: 0x060125AD RID: 75181 RVA: 0x0049B05C File Offset: 0x0049925C
		// (set) Token: 0x060125AE RID: 75182 RVA: 0x0009C88F File Offset: 0x0009AA8F
		public unsafe AnalyticsEventField<string> _uiName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIOpenedAnalyticsEvent.NativeFieldInfoPtr__uiName);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIOpenedAnalyticsEvent.NativeFieldInfoPtr__uiName), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005E6B RID: 24171
		// (get) Token: 0x060125AF RID: 75183 RVA: 0x0049B08C File Offset: 0x0049928C
		// (set) Token: 0x060125B0 RID: 75184 RVA: 0x0009C8AE File Offset: 0x0009AAAE
		public unsafe SceneAnalyticsEventData _sceneAnalyticsEventData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIOpenedAnalyticsEvent.NativeFieldInfoPtr__sceneAnalyticsEventData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SceneAnalyticsEventData>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIOpenedAnalyticsEvent.NativeFieldInfoPtr__sceneAnalyticsEventData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400BEB9 RID: 48825
		private static readonly IntPtr NativeFieldInfoPtr__uiSessionId;

		// Token: 0x0400BEBA RID: 48826
		private static readonly IntPtr NativeFieldInfoPtr__uiName;

		// Token: 0x0400BEBB RID: 48827
		private static readonly IntPtr NativeFieldInfoPtr__sceneAnalyticsEventData;

		// Token: 0x0400BEBC RID: 48828
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Guid_String_0;

		// Token: 0x0400BEBD RID: 48829
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Guid_String_SceneAnalyticsEventData_0;

		// Token: 0x0400BEBE RID: 48830
		private static readonly IntPtr NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0;

		// Token: 0x0400BEBF RID: 48831
		private static readonly IntPtr NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0;

		// Token: 0x0200193B RID: 6459
		[ObfuscatedName("MonomiPark.SlimeRancher.Analytics.Event.UIOpenedAnalyticsEvent+<>c")]
		[Serializable]
		public sealed class __c : Object
		{
			// Token: 0x0601A204 RID: 107012 RVA: 0x0060E774 File Offset: 0x0060C974
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<UIOpenedAnalyticsEvent.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<UIOpenedAnalyticsEvent>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UIOpenedAnalyticsEvent.__c>.NativeClassPtr);
				UIOpenedAnalyticsEvent.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIOpenedAnalyticsEvent.__c>.NativeClassPtr, "<>9");
				UIOpenedAnalyticsEvent.__c.NativeFieldInfoPtr___9__6_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIOpenedAnalyticsEvent.__c>.NativeClassPtr, "<>9__6_0");
				UIOpenedAnalyticsEvent.__c.NativeFieldInfoPtr___9__6_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIOpenedAnalyticsEvent.__c>.NativeClassPtr, "<>9__6_1");
				UIOpenedAnalyticsEvent.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIOpenedAnalyticsEvent.__c>.NativeClassPtr, 100699606);
				UIOpenedAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__6_0_Internal_String_KeyValuePair_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIOpenedAnalyticsEvent.__c>.NativeClassPtr, 100699607);
				UIOpenedAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__6_1_Internal_Object_KeyValuePair_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIOpenedAnalyticsEvent.__c>.NativeClassPtr, 100699608);
			}

			// Token: 0x0601A205 RID: 107013 RVA: 0x0060E818 File Offset: 0x0060CA18
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UIOpenedAnalyticsEvent.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIOpenedAnalyticsEvent.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601A206 RID: 107014 RVA: 0x0060E854 File Offset: 0x0060CA54
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 370571, XrefRangeEnd = 370572, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _GetBody_b__6_0(KeyValuePair<string, Object> k)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(k));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIOpenedAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__6_0_Internal_String_KeyValuePair_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x0601A207 RID: 107015 RVA: 0x0060E8A4 File Offset: 0x0060CAA4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 370572, XrefRangeEnd = 370573, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Object _GetBody_b__6_1(KeyValuePair<string, Object> v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(v));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIOpenedAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__6_1_Internal_Object_KeyValuePair_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}

			// Token: 0x0601A208 RID: 107016 RVA: 0x000D9E42 File Offset: 0x000D8042
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x170084AD RID: 33965
			// (get) Token: 0x0601A209 RID: 107017 RVA: 0x0060E8FC File Offset: 0x0060CAFC
			// (set) Token: 0x0601A20A RID: 107018 RVA: 0x000D9E4B File Offset: 0x000D804B
			public unsafe static UIOpenedAnalyticsEvent.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(UIOpenedAnalyticsEvent.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UIOpenedAnalyticsEvent.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(UIOpenedAnalyticsEvent.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170084AE RID: 33966
			// (get) Token: 0x0601A20B RID: 107019 RVA: 0x0060E924 File Offset: 0x0060CB24
			// (set) Token: 0x0601A20C RID: 107020 RVA: 0x000D9E5D File Offset: 0x000D805D
			public unsafe static Func<KeyValuePair<string, Object>, string> __9__6_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(UIOpenedAnalyticsEvent.__c.NativeFieldInfoPtr___9__6_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<string, Object>, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(UIOpenedAnalyticsEvent.__c.NativeFieldInfoPtr___9__6_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170084AF RID: 33967
			// (get) Token: 0x0601A20D RID: 107021 RVA: 0x0060E94C File Offset: 0x0060CB4C
			// (set) Token: 0x0601A20E RID: 107022 RVA: 0x000D9E6F File Offset: 0x000D806F
			public unsafe static Func<KeyValuePair<string, Object>, Object> __9__6_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(UIOpenedAnalyticsEvent.__c.NativeFieldInfoPtr___9__6_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<string, Object>, Object>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(UIOpenedAnalyticsEvent.__c.NativeFieldInfoPtr___9__6_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04010D7E RID: 68990
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04010D7F RID: 68991
			private static readonly IntPtr NativeFieldInfoPtr___9__6_0;

			// Token: 0x04010D80 RID: 68992
			private static readonly IntPtr NativeFieldInfoPtr___9__6_1;

			// Token: 0x04010D81 RID: 68993
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04010D82 RID: 68994
			private static readonly IntPtr NativeMethodInfoPtr__GetBody_b__6_0_Internal_String_KeyValuePair_2_String_Object_0;

			// Token: 0x04010D83 RID: 68995
			private static readonly IntPtr NativeMethodInfoPtr__GetBody_b__6_1_Internal_Object_KeyValuePair_2_String_Object_0;
		}
	}
}
