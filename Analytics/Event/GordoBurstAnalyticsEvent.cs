using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace Il2CppMonomiPark.SlimeRancher.Analytics.Event
{
	// Token: 0x02000DE0 RID: 3552
	public class GordoBurstAnalyticsEvent : Object
	{
		// Token: 0x0601234E RID: 74574 RVA: 0x004933D8 File Offset: 0x004915D8
		// Note: this type is marked as 'beforefieldinit'.
		static GordoBurstAnalyticsEvent()
		{
			Il2CppClassPointerStore<GordoBurstAnalyticsEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Analytics.Event", "GordoBurstAnalyticsEvent");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GordoBurstAnalyticsEvent>.NativeClassPtr);
			GordoBurstAnalyticsEvent.NativeFieldInfoPtr__name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GordoBurstAnalyticsEvent>.NativeClassPtr, "_name");
			GordoBurstAnalyticsEvent.NativeFieldInfoPtr__sceneAnalyticsEventData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GordoBurstAnalyticsEvent>.NativeClassPtr, "_sceneAnalyticsEventData");
			GordoBurstAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GordoBurstAnalyticsEvent>.NativeClassPtr, 100699313);
			GordoBurstAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_String_SceneAnalyticsEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GordoBurstAnalyticsEvent>.NativeClassPtr, 100699314);
			GordoBurstAnalyticsEvent.NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GordoBurstAnalyticsEvent>.NativeClassPtr, 100699315);
			GordoBurstAnalyticsEvent.NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GordoBurstAnalyticsEvent>.NativeClassPtr, 100699316);
		}

		// Token: 0x0601234F RID: 74575 RVA: 0x00493480 File Offset: 0x00491680
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 366344, RefRangeEnd = 366346, XrefRangeStart = 366329, XrefRangeEnd = 366344, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GordoBurstAnalyticsEvent(string gordoName) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GordoBurstAnalyticsEvent>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(gordoName);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GordoBurstAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06012350 RID: 74576 RVA: 0x004934CC File Offset: 0x004916CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 366346, XrefRangeEnd = 366360, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GordoBurstAnalyticsEvent(string name, SceneAnalyticsEventData sceneAnalyticsEventData) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GordoBurstAnalyticsEvent>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sceneAnalyticsEventData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GordoBurstAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_String_SceneAnalyticsEventData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06012351 RID: 74577 RVA: 0x0049352C File Offset: 0x0049172C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 366360, XrefRangeEnd = 366362, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual string GetName()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GordoBurstAnalyticsEvent.NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06012352 RID: 74578 RVA: 0x00493564 File Offset: 0x00491764
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 366362, XrefRangeEnd = 366408, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Dictionary<string, Object> GetBody()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GordoBurstAnalyticsEvent.NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Dictionary<string, Object>>(intPtr3) : null;
		}

		// Token: 0x06012353 RID: 74579 RVA: 0x0009B337 File Offset: 0x00099537
		public GordoBurstAnalyticsEvent(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17005DC7 RID: 24007
		// (get) Token: 0x06012354 RID: 74580 RVA: 0x004935A4 File Offset: 0x004917A4
		// (set) Token: 0x06012355 RID: 74581 RVA: 0x0009B340 File Offset: 0x00099540
		public unsafe AnalyticsEventField<string> _name
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GordoBurstAnalyticsEvent.NativeFieldInfoPtr__name);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GordoBurstAnalyticsEvent.NativeFieldInfoPtr__name), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005DC8 RID: 24008
		// (get) Token: 0x06012356 RID: 74582 RVA: 0x004935D4 File Offset: 0x004917D4
		// (set) Token: 0x06012357 RID: 74583 RVA: 0x0009B35F File Offset: 0x0009955F
		public unsafe SceneAnalyticsEventData _sceneAnalyticsEventData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GordoBurstAnalyticsEvent.NativeFieldInfoPtr__sceneAnalyticsEventData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SceneAnalyticsEventData>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GordoBurstAnalyticsEvent.NativeFieldInfoPtr__sceneAnalyticsEventData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400BD66 RID: 48486
		private static readonly IntPtr NativeFieldInfoPtr__name;

		// Token: 0x0400BD67 RID: 48487
		private static readonly IntPtr NativeFieldInfoPtr__sceneAnalyticsEventData;

		// Token: 0x0400BD68 RID: 48488
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

		// Token: 0x0400BD69 RID: 48489
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_SceneAnalyticsEventData_0;

		// Token: 0x0400BD6A RID: 48490
		private static readonly IntPtr NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0;

		// Token: 0x0400BD6B RID: 48491
		private static readonly IntPtr NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0;

		// Token: 0x0200191F RID: 6431
		[ObfuscatedName("MonomiPark.SlimeRancher.Analytics.Event.GordoBurstAnalyticsEvent+<>c")]
		[Serializable]
		public sealed class __c : Object
		{
			// Token: 0x0601A0DB RID: 106715 RVA: 0x0060B174 File Offset: 0x00609374
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<GordoBurstAnalyticsEvent.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<GordoBurstAnalyticsEvent>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GordoBurstAnalyticsEvent.__c>.NativeClassPtr);
				GordoBurstAnalyticsEvent.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GordoBurstAnalyticsEvent.__c>.NativeClassPtr, "<>9");
				GordoBurstAnalyticsEvent.__c.NativeFieldInfoPtr___9__5_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GordoBurstAnalyticsEvent.__c>.NativeClassPtr, "<>9__5_0");
				GordoBurstAnalyticsEvent.__c.NativeFieldInfoPtr___9__5_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GordoBurstAnalyticsEvent.__c>.NativeClassPtr, "<>9__5_1");
				GordoBurstAnalyticsEvent.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GordoBurstAnalyticsEvent.__c>.NativeClassPtr, 100699318);
				GordoBurstAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__5_0_Internal_String_KeyValuePair_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GordoBurstAnalyticsEvent.__c>.NativeClassPtr, 100699319);
				GordoBurstAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__5_1_Internal_Object_KeyValuePair_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GordoBurstAnalyticsEvent.__c>.NativeClassPtr, 100699320);
			}

			// Token: 0x0601A0DC RID: 106716 RVA: 0x0060B218 File Offset: 0x00609418
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GordoBurstAnalyticsEvent.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GordoBurstAnalyticsEvent.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601A0DD RID: 106717 RVA: 0x0060B254 File Offset: 0x00609454
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 366327, XrefRangeEnd = 366328, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _GetBody_b__5_0(KeyValuePair<string, Object> k)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(k));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GordoBurstAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__5_0_Internal_String_KeyValuePair_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x0601A0DE RID: 106718 RVA: 0x0060B2A4 File Offset: 0x006094A4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 366328, XrefRangeEnd = 366329, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Object _GetBody_b__5_1(KeyValuePair<string, Object> v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(v));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GordoBurstAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__5_1_Internal_Object_KeyValuePair_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}

			// Token: 0x0601A0DF RID: 106719 RVA: 0x000D979D File Offset: 0x000D799D
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x1700845C RID: 33884
			// (get) Token: 0x0601A0E0 RID: 106720 RVA: 0x0060B2FC File Offset: 0x006094FC
			// (set) Token: 0x0601A0E1 RID: 106721 RVA: 0x000D97A6 File Offset: 0x000D79A6
			public unsafe static GordoBurstAnalyticsEvent.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(GordoBurstAnalyticsEvent.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<GordoBurstAnalyticsEvent.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(GordoBurstAnalyticsEvent.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700845D RID: 33885
			// (get) Token: 0x0601A0E2 RID: 106722 RVA: 0x0060B324 File Offset: 0x00609524
			// (set) Token: 0x0601A0E3 RID: 106723 RVA: 0x000D97B8 File Offset: 0x000D79B8
			public unsafe static Func<KeyValuePair<string, Object>, string> __9__5_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(GordoBurstAnalyticsEvent.__c.NativeFieldInfoPtr___9__5_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<string, Object>, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(GordoBurstAnalyticsEvent.__c.NativeFieldInfoPtr___9__5_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700845E RID: 33886
			// (get) Token: 0x0601A0E4 RID: 106724 RVA: 0x0060B34C File Offset: 0x0060954C
			// (set) Token: 0x0601A0E5 RID: 106725 RVA: 0x000D97CA File Offset: 0x000D79CA
			public unsafe static Func<KeyValuePair<string, Object>, Object> __9__5_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(GordoBurstAnalyticsEvent.__c.NativeFieldInfoPtr___9__5_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<string, Object>, Object>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(GordoBurstAnalyticsEvent.__c.NativeFieldInfoPtr___9__5_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04010CD3 RID: 68819
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04010CD4 RID: 68820
			private static readonly IntPtr NativeFieldInfoPtr___9__5_0;

			// Token: 0x04010CD5 RID: 68821
			private static readonly IntPtr NativeFieldInfoPtr___9__5_1;

			// Token: 0x04010CD6 RID: 68822
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04010CD7 RID: 68823
			private static readonly IntPtr NativeMethodInfoPtr__GetBody_b__5_0_Internal_String_KeyValuePair_2_String_Object_0;

			// Token: 0x04010CD8 RID: 68824
			private static readonly IntPtr NativeMethodInfoPtr__GetBody_b__5_1_Internal_Object_KeyValuePair_2_String_Object_0;
		}
	}
}
