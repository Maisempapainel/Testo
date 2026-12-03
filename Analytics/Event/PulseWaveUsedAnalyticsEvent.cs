using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace Il2CppMonomiPark.SlimeRancher.Analytics.Event
{
	// Token: 0x02000DFC RID: 3580
	public class PulseWaveUsedAnalyticsEvent : Object
	{
		// Token: 0x0601247B RID: 74875 RVA: 0x004972F4 File Offset: 0x004954F4
		// Note: this type is marked as 'beforefieldinit'.
		static PulseWaveUsedAnalyticsEvent()
		{
			Il2CppClassPointerStore<PulseWaveUsedAnalyticsEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Analytics.Event", "PulseWaveUsedAnalyticsEvent");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PulseWaveUsedAnalyticsEvent>.NativeClassPtr);
			PulseWaveUsedAnalyticsEvent.NativeFieldInfoPtr__sceneAnalyticsEventData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PulseWaveUsedAnalyticsEvent>.NativeClassPtr, "_sceneAnalyticsEventData");
			PulseWaveUsedAnalyticsEvent.NativeFieldInfoPtr__playerLocationAnalyticsEventData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PulseWaveUsedAnalyticsEvent>.NativeClassPtr, "_playerLocationAnalyticsEventData");
			PulseWaveUsedAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PulseWaveUsedAnalyticsEvent>.NativeClassPtr, 100699479);
			PulseWaveUsedAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_SceneAnalyticsEventData_PlayerLocationAnalyticsEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PulseWaveUsedAnalyticsEvent>.NativeClassPtr, 100699480);
			PulseWaveUsedAnalyticsEvent.NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PulseWaveUsedAnalyticsEvent>.NativeClassPtr, 100699481);
			PulseWaveUsedAnalyticsEvent.NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PulseWaveUsedAnalyticsEvent>.NativeClassPtr, 100699482);
		}

		// Token: 0x0601247C RID: 74876 RVA: 0x0049739C File Offset: 0x0049559C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 368476, RefRangeEnd = 368478, XrefRangeStart = 368468, XrefRangeEnd = 368476, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PulseWaveUsedAnalyticsEvent() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PulseWaveUsedAnalyticsEvent>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PulseWaveUsedAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601247D RID: 74877 RVA: 0x004973D8 File Offset: 0x004955D8
		[CallerCount(121)]
		[CachedScanResults(RefRangeStart = 83, RefRangeEnd = 204, XrefRangeStart = 83, XrefRangeEnd = 204, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PulseWaveUsedAnalyticsEvent(SceneAnalyticsEventData sceneAnalyticsEventData, PlayerLocationAnalyticsEventData playerLocationAnalyticsEventData) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PulseWaveUsedAnalyticsEvent>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(sceneAnalyticsEventData);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(playerLocationAnalyticsEventData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PulseWaveUsedAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_SceneAnalyticsEventData_PlayerLocationAnalyticsEventData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601247E RID: 74878 RVA: 0x00497438 File Offset: 0x00495638
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 368478, XrefRangeEnd = 368480, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual string GetName()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PulseWaveUsedAnalyticsEvent.NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0601247F RID: 74879 RVA: 0x00497470 File Offset: 0x00495670
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 368480, XrefRangeEnd = 368518, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Dictionary<string, Object> GetBody()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PulseWaveUsedAnalyticsEvent.NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Dictionary<string, Object>>(intPtr3) : null;
		}

		// Token: 0x06012480 RID: 74880 RVA: 0x0009BD1C File Offset: 0x00099F1C
		public PulseWaveUsedAnalyticsEvent(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17005E11 RID: 24081
		// (get) Token: 0x06012481 RID: 74881 RVA: 0x004974B0 File Offset: 0x004956B0
		// (set) Token: 0x06012482 RID: 74882 RVA: 0x0009BD25 File Offset: 0x00099F25
		public unsafe SceneAnalyticsEventData _sceneAnalyticsEventData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PulseWaveUsedAnalyticsEvent.NativeFieldInfoPtr__sceneAnalyticsEventData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SceneAnalyticsEventData>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PulseWaveUsedAnalyticsEvent.NativeFieldInfoPtr__sceneAnalyticsEventData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005E12 RID: 24082
		// (get) Token: 0x06012483 RID: 74883 RVA: 0x004974E0 File Offset: 0x004956E0
		// (set) Token: 0x06012484 RID: 74884 RVA: 0x0009BD44 File Offset: 0x00099F44
		public unsafe PlayerLocationAnalyticsEventData _playerLocationAnalyticsEventData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PulseWaveUsedAnalyticsEvent.NativeFieldInfoPtr__playerLocationAnalyticsEventData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PlayerLocationAnalyticsEventData>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PulseWaveUsedAnalyticsEvent.NativeFieldInfoPtr__playerLocationAnalyticsEventData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400BE11 RID: 48657
		private static readonly IntPtr NativeFieldInfoPtr__sceneAnalyticsEventData;

		// Token: 0x0400BE12 RID: 48658
		private static readonly IntPtr NativeFieldInfoPtr__playerLocationAnalyticsEventData;

		// Token: 0x0400BE13 RID: 48659
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0400BE14 RID: 48660
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_SceneAnalyticsEventData_PlayerLocationAnalyticsEventData_0;

		// Token: 0x0400BE15 RID: 48661
		private static readonly IntPtr NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0;

		// Token: 0x0400BE16 RID: 48662
		private static readonly IntPtr NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0;

		// Token: 0x02001931 RID: 6449
		[ObfuscatedName("MonomiPark.SlimeRancher.Analytics.Event.PulseWaveUsedAnalyticsEvent+<>c")]
		[Serializable]
		public sealed class __c : Object
		{
			// Token: 0x0601A196 RID: 106902 RVA: 0x0060D374 File Offset: 0x0060B574
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<PulseWaveUsedAnalyticsEvent.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<PulseWaveUsedAnalyticsEvent>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PulseWaveUsedAnalyticsEvent.__c>.NativeClassPtr);
				PulseWaveUsedAnalyticsEvent.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PulseWaveUsedAnalyticsEvent.__c>.NativeClassPtr, "<>9");
				PulseWaveUsedAnalyticsEvent.__c.NativeFieldInfoPtr___9__5_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PulseWaveUsedAnalyticsEvent.__c>.NativeClassPtr, "<>9__5_0");
				PulseWaveUsedAnalyticsEvent.__c.NativeFieldInfoPtr___9__5_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PulseWaveUsedAnalyticsEvent.__c>.NativeClassPtr, "<>9__5_1");
				PulseWaveUsedAnalyticsEvent.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PulseWaveUsedAnalyticsEvent.__c>.NativeClassPtr, 100699484);
				PulseWaveUsedAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__5_0_Internal_String_KeyValuePair_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PulseWaveUsedAnalyticsEvent.__c>.NativeClassPtr, 100699485);
				PulseWaveUsedAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__5_1_Internal_Object_KeyValuePair_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PulseWaveUsedAnalyticsEvent.__c>.NativeClassPtr, 100699486);
			}

			// Token: 0x0601A197 RID: 106903 RVA: 0x0060D418 File Offset: 0x0060B618
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PulseWaveUsedAnalyticsEvent.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PulseWaveUsedAnalyticsEvent.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601A198 RID: 106904 RVA: 0x0060D454 File Offset: 0x0060B654
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 368466, XrefRangeEnd = 368467, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _GetBody_b__5_0(KeyValuePair<string, Object> k)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(k));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PulseWaveUsedAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__5_0_Internal_String_KeyValuePair_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x0601A199 RID: 106905 RVA: 0x0060D4A4 File Offset: 0x0060B6A4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 368467, XrefRangeEnd = 368468, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Object _GetBody_b__5_1(KeyValuePair<string, Object> v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(v));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PulseWaveUsedAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__5_1_Internal_Object_KeyValuePair_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}

			// Token: 0x0601A19A RID: 106906 RVA: 0x000D9BCC File Offset: 0x000D7DCC
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x1700848F RID: 33935
			// (get) Token: 0x0601A19B RID: 106907 RVA: 0x0060D4FC File Offset: 0x0060B6FC
			// (set) Token: 0x0601A19C RID: 106908 RVA: 0x000D9BD5 File Offset: 0x000D7DD5
			public unsafe static PulseWaveUsedAnalyticsEvent.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PulseWaveUsedAnalyticsEvent.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<PulseWaveUsedAnalyticsEvent.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PulseWaveUsedAnalyticsEvent.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17008490 RID: 33936
			// (get) Token: 0x0601A19D RID: 106909 RVA: 0x0060D524 File Offset: 0x0060B724
			// (set) Token: 0x0601A19E RID: 106910 RVA: 0x000D9BE7 File Offset: 0x000D7DE7
			public unsafe static Func<KeyValuePair<string, Object>, string> __9__5_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PulseWaveUsedAnalyticsEvent.__c.NativeFieldInfoPtr___9__5_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<string, Object>, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PulseWaveUsedAnalyticsEvent.__c.NativeFieldInfoPtr___9__5_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17008491 RID: 33937
			// (get) Token: 0x0601A19F RID: 106911 RVA: 0x0060D54C File Offset: 0x0060B74C
			// (set) Token: 0x0601A1A0 RID: 106912 RVA: 0x000D9BF9 File Offset: 0x000D7DF9
			public unsafe static Func<KeyValuePair<string, Object>, Object> __9__5_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PulseWaveUsedAnalyticsEvent.__c.NativeFieldInfoPtr___9__5_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<string, Object>, Object>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PulseWaveUsedAnalyticsEvent.__c.NativeFieldInfoPtr___9__5_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04010D42 RID: 68930
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04010D43 RID: 68931
			private static readonly IntPtr NativeFieldInfoPtr___9__5_0;

			// Token: 0x04010D44 RID: 68932
			private static readonly IntPtr NativeFieldInfoPtr___9__5_1;

			// Token: 0x04010D45 RID: 68933
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04010D46 RID: 68934
			private static readonly IntPtr NativeMethodInfoPtr__GetBody_b__5_0_Internal_String_KeyValuePair_2_String_Object_0;

			// Token: 0x04010D47 RID: 68935
			private static readonly IntPtr NativeMethodInfoPtr__GetBody_b__5_1_Internal_Object_KeyValuePair_2_String_Object_0;
		}
	}
}
