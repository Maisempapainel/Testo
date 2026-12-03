using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace Il2CppMonomiPark.SlimeRancher.Analytics.Event
{
	// Token: 0x02000E10 RID: 3600
	public class UIClosedAnalyticsEvent : Object
	{
		// Token: 0x06012599 RID: 75161 RVA: 0x0049ABA4 File Offset: 0x00498DA4
		// Note: this type is marked as 'beforefieldinit'.
		static UIClosedAnalyticsEvent()
		{
			Il2CppClassPointerStore<UIClosedAnalyticsEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Analytics.Event", "UIClosedAnalyticsEvent");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UIClosedAnalyticsEvent>.NativeClassPtr);
			UIClosedAnalyticsEvent.NativeFieldInfoPtr__uiSessionId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIClosedAnalyticsEvent>.NativeClassPtr, "_uiSessionId");
			UIClosedAnalyticsEvent.NativeFieldInfoPtr__uiName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIClosedAnalyticsEvent>.NativeClassPtr, "_uiName");
			UIClosedAnalyticsEvent.NativeFieldInfoPtr__sceneAnalyticsEventData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIClosedAnalyticsEvent>.NativeClassPtr, "_sceneAnalyticsEventData");
			UIClosedAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_Guid_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIClosedAnalyticsEvent>.NativeClassPtr, 100699593);
			UIClosedAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_Guid_String_SceneAnalyticsEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIClosedAnalyticsEvent>.NativeClassPtr, 100699594);
			UIClosedAnalyticsEvent.NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIClosedAnalyticsEvent>.NativeClassPtr, 100699595);
			UIClosedAnalyticsEvent.NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIClosedAnalyticsEvent>.NativeClassPtr, 100699596);
		}

		// Token: 0x0601259A RID: 75162 RVA: 0x0049AC60 File Offset: 0x00498E60
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 370496, RefRangeEnd = 370497, XrefRangeStart = 370473, XrefRangeEnd = 370496, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UIClosedAnalyticsEvent(Guid uiSessionId, string uiName) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UIClosedAnalyticsEvent>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref uiSessionId;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(uiName);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIClosedAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_Guid_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601259B RID: 75163 RVA: 0x0049ACBC File Offset: 0x00498EBC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 370497, XrefRangeEnd = 370519, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UIClosedAnalyticsEvent(Guid uiSessionId, string uiName, SceneAnalyticsEventData sceneAnalyticsEventData) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UIClosedAnalyticsEvent>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref uiSessionId;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(uiName);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sceneAnalyticsEventData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIClosedAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_Guid_String_SceneAnalyticsEventData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601259C RID: 75164 RVA: 0x0049AD28 File Offset: 0x00498F28
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 370519, XrefRangeEnd = 370521, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual string GetName()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIClosedAnalyticsEvent.NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0601259D RID: 75165 RVA: 0x0049AD60 File Offset: 0x00498F60
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 370521, XrefRangeEnd = 370571, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Dictionary<string, Object> GetBody()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIClosedAnalyticsEvent.NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Dictionary<string, Object>>(intPtr3) : null;
		}

		// Token: 0x0601259E RID: 75166 RVA: 0x0009C801 File Offset: 0x0009AA01
		public UIClosedAnalyticsEvent(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17005E66 RID: 24166
		// (get) Token: 0x0601259F RID: 75167 RVA: 0x0049ADA0 File Offset: 0x00498FA0
		// (set) Token: 0x060125A0 RID: 75168 RVA: 0x0009C80A File Offset: 0x0009AA0A
		public unsafe AnalyticsEventField<string> _uiSessionId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIClosedAnalyticsEvent.NativeFieldInfoPtr__uiSessionId);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIClosedAnalyticsEvent.NativeFieldInfoPtr__uiSessionId), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005E67 RID: 24167
		// (get) Token: 0x060125A1 RID: 75169 RVA: 0x0049ADD0 File Offset: 0x00498FD0
		// (set) Token: 0x060125A2 RID: 75170 RVA: 0x0009C829 File Offset: 0x0009AA29
		public unsafe AnalyticsEventField<string> _uiName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIClosedAnalyticsEvent.NativeFieldInfoPtr__uiName);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIClosedAnalyticsEvent.NativeFieldInfoPtr__uiName), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005E68 RID: 24168
		// (get) Token: 0x060125A3 RID: 75171 RVA: 0x0049AE00 File Offset: 0x00499000
		// (set) Token: 0x060125A4 RID: 75172 RVA: 0x0009C848 File Offset: 0x0009AA48
		public unsafe SceneAnalyticsEventData _sceneAnalyticsEventData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIClosedAnalyticsEvent.NativeFieldInfoPtr__sceneAnalyticsEventData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SceneAnalyticsEventData>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIClosedAnalyticsEvent.NativeFieldInfoPtr__sceneAnalyticsEventData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400BEB2 RID: 48818
		private static readonly IntPtr NativeFieldInfoPtr__uiSessionId;

		// Token: 0x0400BEB3 RID: 48819
		private static readonly IntPtr NativeFieldInfoPtr__uiName;

		// Token: 0x0400BEB4 RID: 48820
		private static readonly IntPtr NativeFieldInfoPtr__sceneAnalyticsEventData;

		// Token: 0x0400BEB5 RID: 48821
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Guid_String_0;

		// Token: 0x0400BEB6 RID: 48822
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Guid_String_SceneAnalyticsEventData_0;

		// Token: 0x0400BEB7 RID: 48823
		private static readonly IntPtr NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0;

		// Token: 0x0400BEB8 RID: 48824
		private static readonly IntPtr NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0;

		// Token: 0x0200193A RID: 6458
		[ObfuscatedName("MonomiPark.SlimeRancher.Analytics.Event.UIClosedAnalyticsEvent+<>c")]
		[Serializable]
		public sealed class __c : Object
		{
			// Token: 0x0601A1F9 RID: 107001 RVA: 0x0060E574 File Offset: 0x0060C774
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<UIClosedAnalyticsEvent.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<UIClosedAnalyticsEvent>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UIClosedAnalyticsEvent.__c>.NativeClassPtr);
				UIClosedAnalyticsEvent.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIClosedAnalyticsEvent.__c>.NativeClassPtr, "<>9");
				UIClosedAnalyticsEvent.__c.NativeFieldInfoPtr___9__6_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIClosedAnalyticsEvent.__c>.NativeClassPtr, "<>9__6_0");
				UIClosedAnalyticsEvent.__c.NativeFieldInfoPtr___9__6_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIClosedAnalyticsEvent.__c>.NativeClassPtr, "<>9__6_1");
				UIClosedAnalyticsEvent.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIClosedAnalyticsEvent.__c>.NativeClassPtr, 100699598);
				UIClosedAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__6_0_Internal_String_KeyValuePair_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIClosedAnalyticsEvent.__c>.NativeClassPtr, 100699599);
				UIClosedAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__6_1_Internal_Object_KeyValuePair_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIClosedAnalyticsEvent.__c>.NativeClassPtr, 100699600);
			}

			// Token: 0x0601A1FA RID: 107002 RVA: 0x0060E618 File Offset: 0x0060C818
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UIClosedAnalyticsEvent.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIClosedAnalyticsEvent.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601A1FB RID: 107003 RVA: 0x0060E654 File Offset: 0x0060C854
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 370471, XrefRangeEnd = 370472, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _GetBody_b__6_0(KeyValuePair<string, Object> k)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(k));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIClosedAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__6_0_Internal_String_KeyValuePair_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x0601A1FC RID: 107004 RVA: 0x0060E6A4 File Offset: 0x0060C8A4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 370472, XrefRangeEnd = 370473, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Object _GetBody_b__6_1(KeyValuePair<string, Object> v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(v));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIClosedAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__6_1_Internal_Object_KeyValuePair_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}

			// Token: 0x0601A1FD RID: 107005 RVA: 0x000D9E03 File Offset: 0x000D8003
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x170084AA RID: 33962
			// (get) Token: 0x0601A1FE RID: 107006 RVA: 0x0060E6FC File Offset: 0x0060C8FC
			// (set) Token: 0x0601A1FF RID: 107007 RVA: 0x000D9E0C File Offset: 0x000D800C
			public unsafe static UIClosedAnalyticsEvent.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(UIClosedAnalyticsEvent.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UIClosedAnalyticsEvent.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(UIClosedAnalyticsEvent.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170084AB RID: 33963
			// (get) Token: 0x0601A200 RID: 107008 RVA: 0x0060E724 File Offset: 0x0060C924
			// (set) Token: 0x0601A201 RID: 107009 RVA: 0x000D9E1E File Offset: 0x000D801E
			public unsafe static Func<KeyValuePair<string, Object>, string> __9__6_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(UIClosedAnalyticsEvent.__c.NativeFieldInfoPtr___9__6_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<string, Object>, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(UIClosedAnalyticsEvent.__c.NativeFieldInfoPtr___9__6_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170084AC RID: 33964
			// (get) Token: 0x0601A202 RID: 107010 RVA: 0x0060E74C File Offset: 0x0060C94C
			// (set) Token: 0x0601A203 RID: 107011 RVA: 0x000D9E30 File Offset: 0x000D8030
			public unsafe static Func<KeyValuePair<string, Object>, Object> __9__6_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(UIClosedAnalyticsEvent.__c.NativeFieldInfoPtr___9__6_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<string, Object>, Object>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(UIClosedAnalyticsEvent.__c.NativeFieldInfoPtr___9__6_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04010D78 RID: 68984
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04010D79 RID: 68985
			private static readonly IntPtr NativeFieldInfoPtr___9__6_0;

			// Token: 0x04010D7A RID: 68986
			private static readonly IntPtr NativeFieldInfoPtr___9__6_1;

			// Token: 0x04010D7B RID: 68987
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04010D7C RID: 68988
			private static readonly IntPtr NativeMethodInfoPtr__GetBody_b__6_0_Internal_String_KeyValuePair_2_String_Object_0;

			// Token: 0x04010D7D RID: 68989
			private static readonly IntPtr NativeMethodInfoPtr__GetBody_b__6_1_Internal_Object_KeyValuePair_2_String_Object_0;
		}
	}
}
