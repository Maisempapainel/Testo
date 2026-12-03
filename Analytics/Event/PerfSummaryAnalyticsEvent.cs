using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace Il2CppMonomiPark.SlimeRancher.Analytics.Event
{
	// Token: 0x02000DE9 RID: 3561
	public class PerfSummaryAnalyticsEvent : Object
	{
		// Token: 0x060123AF RID: 74671 RVA: 0x00494800 File Offset: 0x00492A00
		// Note: this type is marked as 'beforefieldinit'.
		static PerfSummaryAnalyticsEvent()
		{
			Il2CppClassPointerStore<PerfSummaryAnalyticsEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Analytics.Event", "PerfSummaryAnalyticsEvent");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PerfSummaryAnalyticsEvent>.NativeClassPtr);
			PerfSummaryAnalyticsEvent.NativeFieldInfoPtr__meanFps = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PerfSummaryAnalyticsEvent>.NativeClassPtr, "_meanFps");
			PerfSummaryAnalyticsEvent.NativeFieldInfoPtr__maxMem = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PerfSummaryAnalyticsEvent>.NativeClassPtr, "_maxMem");
			PerfSummaryAnalyticsEvent.NativeFieldInfoPtr__sceneAnalyticsEventData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PerfSummaryAnalyticsEvent>.NativeClassPtr, "_sceneAnalyticsEventData");
			PerfSummaryAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_Int32_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PerfSummaryAnalyticsEvent>.NativeClassPtr, 100699369);
			PerfSummaryAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_Int32_Int64_SceneAnalyticsEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PerfSummaryAnalyticsEvent>.NativeClassPtr, 100699370);
			PerfSummaryAnalyticsEvent.NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PerfSummaryAnalyticsEvent>.NativeClassPtr, 100699371);
			PerfSummaryAnalyticsEvent.NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PerfSummaryAnalyticsEvent>.NativeClassPtr, 100699372);
		}

		// Token: 0x060123B0 RID: 74672 RVA: 0x004948BC File Offset: 0x00492ABC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 367027, RefRangeEnd = 367029, XrefRangeStart = 367003, XrefRangeEnd = 367027, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PerfSummaryAnalyticsEvent(int meanFps, long maxMem) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PerfSummaryAnalyticsEvent>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref meanFps;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref maxMem;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PerfSummaryAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_Int32_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060123B1 RID: 74673 RVA: 0x00494914 File Offset: 0x00492B14
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 367029, XrefRangeEnd = 367052, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PerfSummaryAnalyticsEvent(int meanFps, long maxMem, SceneAnalyticsEventData sceneAnalyticsEventData) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PerfSummaryAnalyticsEvent>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref meanFps;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref maxMem;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sceneAnalyticsEventData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PerfSummaryAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_Int32_Int64_SceneAnalyticsEventData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060123B2 RID: 74674 RVA: 0x0049497C File Offset: 0x00492B7C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 367052, XrefRangeEnd = 367054, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual string GetName()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PerfSummaryAnalyticsEvent.NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060123B3 RID: 74675 RVA: 0x004949B4 File Offset: 0x00492BB4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 367054, XrefRangeEnd = 367104, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Dictionary<string, Object> GetBody()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PerfSummaryAnalyticsEvent.NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Dictionary<string, Object>>(intPtr3) : null;
		}

		// Token: 0x060123B4 RID: 74676 RVA: 0x0009B663 File Offset: 0x00099863
		public PerfSummaryAnalyticsEvent(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17005DDF RID: 24031
		// (get) Token: 0x060123B5 RID: 74677 RVA: 0x004949F4 File Offset: 0x00492BF4
		// (set) Token: 0x060123B6 RID: 74678 RVA: 0x0009B66C File Offset: 0x0009986C
		public unsafe AnalyticsEventField<int> _meanFps
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PerfSummaryAnalyticsEvent.NativeFieldInfoPtr__meanFps);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PerfSummaryAnalyticsEvent.NativeFieldInfoPtr__meanFps), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005DE0 RID: 24032
		// (get) Token: 0x060123B7 RID: 74679 RVA: 0x00494A24 File Offset: 0x00492C24
		// (set) Token: 0x060123B8 RID: 74680 RVA: 0x0009B68B File Offset: 0x0009988B
		public unsafe AnalyticsEventField<long> _maxMem
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PerfSummaryAnalyticsEvent.NativeFieldInfoPtr__maxMem);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<long>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PerfSummaryAnalyticsEvent.NativeFieldInfoPtr__maxMem), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005DE1 RID: 24033
		// (get) Token: 0x060123B9 RID: 74681 RVA: 0x00494A54 File Offset: 0x00492C54
		// (set) Token: 0x060123BA RID: 74682 RVA: 0x0009B6AA File Offset: 0x000998AA
		public unsafe SceneAnalyticsEventData _sceneAnalyticsEventData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PerfSummaryAnalyticsEvent.NativeFieldInfoPtr__sceneAnalyticsEventData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SceneAnalyticsEventData>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PerfSummaryAnalyticsEvent.NativeFieldInfoPtr__sceneAnalyticsEventData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400BD9D RID: 48541
		private static readonly IntPtr NativeFieldInfoPtr__meanFps;

		// Token: 0x0400BD9E RID: 48542
		private static readonly IntPtr NativeFieldInfoPtr__maxMem;

		// Token: 0x0400BD9F RID: 48543
		private static readonly IntPtr NativeFieldInfoPtr__sceneAnalyticsEventData;

		// Token: 0x0400BDA0 RID: 48544
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_Int64_0;

		// Token: 0x0400BDA1 RID: 48545
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_Int64_SceneAnalyticsEventData_0;

		// Token: 0x0400BDA2 RID: 48546
		private static readonly IntPtr NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0;

		// Token: 0x0400BDA3 RID: 48547
		private static readonly IntPtr NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0;

		// Token: 0x02001926 RID: 6438
		[ObfuscatedName("MonomiPark.SlimeRancher.Analytics.Event.PerfSummaryAnalyticsEvent+<>c")]
		[Serializable]
		public sealed class __c : Object
		{
			// Token: 0x0601A11D RID: 106781 RVA: 0x0060BD74 File Offset: 0x00609F74
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<PerfSummaryAnalyticsEvent.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<PerfSummaryAnalyticsEvent>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PerfSummaryAnalyticsEvent.__c>.NativeClassPtr);
				PerfSummaryAnalyticsEvent.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PerfSummaryAnalyticsEvent.__c>.NativeClassPtr, "<>9");
				PerfSummaryAnalyticsEvent.__c.NativeFieldInfoPtr___9__6_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PerfSummaryAnalyticsEvent.__c>.NativeClassPtr, "<>9__6_0");
				PerfSummaryAnalyticsEvent.__c.NativeFieldInfoPtr___9__6_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PerfSummaryAnalyticsEvent.__c>.NativeClassPtr, "<>9__6_1");
				PerfSummaryAnalyticsEvent.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PerfSummaryAnalyticsEvent.__c>.NativeClassPtr, 100699374);
				PerfSummaryAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__6_0_Internal_String_KeyValuePair_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PerfSummaryAnalyticsEvent.__c>.NativeClassPtr, 100699375);
				PerfSummaryAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__6_1_Internal_Object_KeyValuePair_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PerfSummaryAnalyticsEvent.__c>.NativeClassPtr, 100699376);
			}

			// Token: 0x0601A11E RID: 106782 RVA: 0x0060BE18 File Offset: 0x0060A018
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PerfSummaryAnalyticsEvent.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PerfSummaryAnalyticsEvent.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601A11F RID: 106783 RVA: 0x0060BE54 File Offset: 0x0060A054
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 367001, XrefRangeEnd = 367002, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _GetBody_b__6_0(KeyValuePair<string, Object> k)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(k));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PerfSummaryAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__6_0_Internal_String_KeyValuePair_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x0601A120 RID: 106784 RVA: 0x0060BEA4 File Offset: 0x0060A0A4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 367002, XrefRangeEnd = 367003, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Object _GetBody_b__6_1(KeyValuePair<string, Object> v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(v));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PerfSummaryAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__6_1_Internal_Object_KeyValuePair_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}

			// Token: 0x0601A121 RID: 106785 RVA: 0x000D9917 File Offset: 0x000D7B17
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x1700846E RID: 33902
			// (get) Token: 0x0601A122 RID: 106786 RVA: 0x0060BEFC File Offset: 0x0060A0FC
			// (set) Token: 0x0601A123 RID: 106787 RVA: 0x000D9920 File Offset: 0x000D7B20
			public unsafe static PerfSummaryAnalyticsEvent.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PerfSummaryAnalyticsEvent.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<PerfSummaryAnalyticsEvent.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PerfSummaryAnalyticsEvent.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700846F RID: 33903
			// (get) Token: 0x0601A124 RID: 106788 RVA: 0x0060BF24 File Offset: 0x0060A124
			// (set) Token: 0x0601A125 RID: 106789 RVA: 0x000D9932 File Offset: 0x000D7B32
			public unsafe static Func<KeyValuePair<string, Object>, string> __9__6_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PerfSummaryAnalyticsEvent.__c.NativeFieldInfoPtr___9__6_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<string, Object>, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PerfSummaryAnalyticsEvent.__c.NativeFieldInfoPtr___9__6_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17008470 RID: 33904
			// (get) Token: 0x0601A126 RID: 106790 RVA: 0x0060BF4C File Offset: 0x0060A14C
			// (set) Token: 0x0601A127 RID: 106791 RVA: 0x000D9944 File Offset: 0x000D7B44
			public unsafe static Func<KeyValuePair<string, Object>, Object> __9__6_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PerfSummaryAnalyticsEvent.__c.NativeFieldInfoPtr___9__6_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<string, Object>, Object>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PerfSummaryAnalyticsEvent.__c.NativeFieldInfoPtr___9__6_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04010D00 RID: 68864
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04010D01 RID: 68865
			private static readonly IntPtr NativeFieldInfoPtr___9__6_0;

			// Token: 0x04010D02 RID: 68866
			private static readonly IntPtr NativeFieldInfoPtr___9__6_1;

			// Token: 0x04010D03 RID: 68867
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04010D04 RID: 68868
			private static readonly IntPtr NativeMethodInfoPtr__GetBody_b__6_0_Internal_String_KeyValuePair_2_String_Object_0;

			// Token: 0x04010D05 RID: 68869
			private static readonly IntPtr NativeMethodInfoPtr__GetBody_b__6_1_Internal_Object_KeyValuePair_2_String_Object_0;
		}
	}
}
