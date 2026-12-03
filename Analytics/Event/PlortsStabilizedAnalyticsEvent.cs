using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace Il2CppMonomiPark.SlimeRancher.Analytics.Event
{
	// Token: 0x02000DF5 RID: 3573
	public class PlortsStabilizedAnalyticsEvent : Object
	{
		// Token: 0x06012417 RID: 74775 RVA: 0x00495E34 File Offset: 0x00494034
		// Note: this type is marked as 'beforefieldinit'.
		static PlortsStabilizedAnalyticsEvent()
		{
			Il2CppClassPointerStore<PlortsStabilizedAnalyticsEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Analytics.Event", "PlortsStabilizedAnalyticsEvent");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PlortsStabilizedAnalyticsEvent>.NativeClassPtr);
			PlortsStabilizedAnalyticsEvent.NativeFieldInfoPtr__stabilizerId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlortsStabilizedAnalyticsEvent>.NativeClassPtr, "_stabilizerId");
			PlortsStabilizedAnalyticsEvent.NativeFieldInfoPtr__count = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlortsStabilizedAnalyticsEvent>.NativeClassPtr, "_count");
			PlortsStabilizedAnalyticsEvent.NativeFieldInfoPtr__viaGatePass = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlortsStabilizedAnalyticsEvent>.NativeClassPtr, "_viaGatePass");
			PlortsStabilizedAnalyticsEvent.NativeFieldInfoPtr__sceneAnalyticsEventData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlortsStabilizedAnalyticsEvent>.NativeClassPtr, "_sceneAnalyticsEventData");
			PlortsStabilizedAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_String_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlortsStabilizedAnalyticsEvent>.NativeClassPtr, 100699423);
			PlortsStabilizedAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_String_Int32_Boolean_SceneAnalyticsEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlortsStabilizedAnalyticsEvent>.NativeClassPtr, 100699424);
			PlortsStabilizedAnalyticsEvent.NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlortsStabilizedAnalyticsEvent>.NativeClassPtr, 100699425);
			PlortsStabilizedAnalyticsEvent.NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlortsStabilizedAnalyticsEvent>.NativeClassPtr, 100699426);
		}

		// Token: 0x06012418 RID: 74776 RVA: 0x00495F04 File Offset: 0x00494104
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 367731, RefRangeEnd = 367733, XrefRangeStart = 367696, XrefRangeEnd = 367731, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PlortsStabilizedAnalyticsEvent(string stabilizerId, int count, bool viaGatePass) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PlortsStabilizedAnalyticsEvent>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(stabilizerId);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref viaGatePass;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlortsStabilizedAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_String_Int32_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06012419 RID: 74777 RVA: 0x00495F6C File Offset: 0x0049416C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 367733, XrefRangeEnd = 367767, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PlortsStabilizedAnalyticsEvent(string stabilizerId, int count, bool viaGatePass, SceneAnalyticsEventData sceneAnalyticsEventData) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PlortsStabilizedAnalyticsEvent>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(stabilizerId);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref viaGatePass;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sceneAnalyticsEventData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlortsStabilizedAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_String_Int32_Boolean_SceneAnalyticsEventData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601241A RID: 74778 RVA: 0x00495FE8 File Offset: 0x004941E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 367767, XrefRangeEnd = 367769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual string GetName()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlortsStabilizedAnalyticsEvent.NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0601241B RID: 74779 RVA: 0x00496020 File Offset: 0x00494220
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 367769, XrefRangeEnd = 367823, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Dictionary<string, Object> GetBody()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlortsStabilizedAnalyticsEvent.NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Dictionary<string, Object>>(intPtr3) : null;
		}

		// Token: 0x0601241C RID: 74780 RVA: 0x0009B95A File Offset: 0x00099B5A
		public PlortsStabilizedAnalyticsEvent(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17005DF4 RID: 24052
		// (get) Token: 0x0601241D RID: 74781 RVA: 0x00496060 File Offset: 0x00494260
		// (set) Token: 0x0601241E RID: 74782 RVA: 0x0009B963 File Offset: 0x00099B63
		public unsafe AnalyticsEventField<string> _stabilizerId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlortsStabilizedAnalyticsEvent.NativeFieldInfoPtr__stabilizerId);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlortsStabilizedAnalyticsEvent.NativeFieldInfoPtr__stabilizerId), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005DF5 RID: 24053
		// (get) Token: 0x0601241F RID: 74783 RVA: 0x00496090 File Offset: 0x00494290
		// (set) Token: 0x06012420 RID: 74784 RVA: 0x0009B982 File Offset: 0x00099B82
		public unsafe AnalyticsEventField<int> _count
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlortsStabilizedAnalyticsEvent.NativeFieldInfoPtr__count);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlortsStabilizedAnalyticsEvent.NativeFieldInfoPtr__count), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005DF6 RID: 24054
		// (get) Token: 0x06012421 RID: 74785 RVA: 0x004960C0 File Offset: 0x004942C0
		// (set) Token: 0x06012422 RID: 74786 RVA: 0x0009B9A1 File Offset: 0x00099BA1
		public unsafe AnalyticsEventField<bool> _viaGatePass
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlortsStabilizedAnalyticsEvent.NativeFieldInfoPtr__viaGatePass);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<bool>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlortsStabilizedAnalyticsEvent.NativeFieldInfoPtr__viaGatePass), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005DF7 RID: 24055
		// (get) Token: 0x06012423 RID: 74787 RVA: 0x004960F0 File Offset: 0x004942F0
		// (set) Token: 0x06012424 RID: 74788 RVA: 0x0009B9C0 File Offset: 0x00099BC0
		public unsafe SceneAnalyticsEventData _sceneAnalyticsEventData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlortsStabilizedAnalyticsEvent.NativeFieldInfoPtr__sceneAnalyticsEventData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SceneAnalyticsEventData>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlortsStabilizedAnalyticsEvent.NativeFieldInfoPtr__sceneAnalyticsEventData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400BDD8 RID: 48600
		private static readonly IntPtr NativeFieldInfoPtr__stabilizerId;

		// Token: 0x0400BDD9 RID: 48601
		private static readonly IntPtr NativeFieldInfoPtr__count;

		// Token: 0x0400BDDA RID: 48602
		private static readonly IntPtr NativeFieldInfoPtr__viaGatePass;

		// Token: 0x0400BDDB RID: 48603
		private static readonly IntPtr NativeFieldInfoPtr__sceneAnalyticsEventData;

		// Token: 0x0400BDDC RID: 48604
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_Int32_Boolean_0;

		// Token: 0x0400BDDD RID: 48605
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_Int32_Boolean_SceneAnalyticsEventData_0;

		// Token: 0x0400BDDE RID: 48606
		private static readonly IntPtr NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0;

		// Token: 0x0400BDDF RID: 48607
		private static readonly IntPtr NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0;

		// Token: 0x0200192A RID: 6442
		[ObfuscatedName("MonomiPark.SlimeRancher.Analytics.Event.PlortsStabilizedAnalyticsEvent+<>c")]
		[Serializable]
		public sealed class __c : Object
		{
			// Token: 0x0601A149 RID: 106825 RVA: 0x0060C574 File Offset: 0x0060A774
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<PlortsStabilizedAnalyticsEvent.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<PlortsStabilizedAnalyticsEvent>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PlortsStabilizedAnalyticsEvent.__c>.NativeClassPtr);
				PlortsStabilizedAnalyticsEvent.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlortsStabilizedAnalyticsEvent.__c>.NativeClassPtr, "<>9");
				PlortsStabilizedAnalyticsEvent.__c.NativeFieldInfoPtr___9__7_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlortsStabilizedAnalyticsEvent.__c>.NativeClassPtr, "<>9__7_0");
				PlortsStabilizedAnalyticsEvent.__c.NativeFieldInfoPtr___9__7_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlortsStabilizedAnalyticsEvent.__c>.NativeClassPtr, "<>9__7_1");
				PlortsStabilizedAnalyticsEvent.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlortsStabilizedAnalyticsEvent.__c>.NativeClassPtr, 100699428);
				PlortsStabilizedAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__7_0_Internal_String_KeyValuePair_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlortsStabilizedAnalyticsEvent.__c>.NativeClassPtr, 100699429);
				PlortsStabilizedAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__7_1_Internal_Object_KeyValuePair_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlortsStabilizedAnalyticsEvent.__c>.NativeClassPtr, 100699430);
			}

			// Token: 0x0601A14A RID: 106826 RVA: 0x0060C618 File Offset: 0x0060A818
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PlortsStabilizedAnalyticsEvent.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlortsStabilizedAnalyticsEvent.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601A14B RID: 106827 RVA: 0x0060C654 File Offset: 0x0060A854
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 367694, XrefRangeEnd = 367695, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _GetBody_b__7_0(KeyValuePair<string, Object> k)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(k));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlortsStabilizedAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__7_0_Internal_String_KeyValuePair_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x0601A14C RID: 106828 RVA: 0x0060C6A4 File Offset: 0x0060A8A4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 367695, XrefRangeEnd = 367696, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Object _GetBody_b__7_1(KeyValuePair<string, Object> v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(v));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlortsStabilizedAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__7_1_Internal_Object_KeyValuePair_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}

			// Token: 0x0601A14D RID: 106829 RVA: 0x000D9A13 File Offset: 0x000D7C13
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x1700847A RID: 33914
			// (get) Token: 0x0601A14E RID: 106830 RVA: 0x0060C6FC File Offset: 0x0060A8FC
			// (set) Token: 0x0601A14F RID: 106831 RVA: 0x000D9A1C File Offset: 0x000D7C1C
			public unsafe static PlortsStabilizedAnalyticsEvent.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlortsStabilizedAnalyticsEvent.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<PlortsStabilizedAnalyticsEvent.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlortsStabilizedAnalyticsEvent.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700847B RID: 33915
			// (get) Token: 0x0601A150 RID: 106832 RVA: 0x0060C724 File Offset: 0x0060A924
			// (set) Token: 0x0601A151 RID: 106833 RVA: 0x000D9A2E File Offset: 0x000D7C2E
			public unsafe static Func<KeyValuePair<string, Object>, string> __9__7_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlortsStabilizedAnalyticsEvent.__c.NativeFieldInfoPtr___9__7_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<string, Object>, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlortsStabilizedAnalyticsEvent.__c.NativeFieldInfoPtr___9__7_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700847C RID: 33916
			// (get) Token: 0x0601A152 RID: 106834 RVA: 0x0060C74C File Offset: 0x0060A94C
			// (set) Token: 0x0601A153 RID: 106835 RVA: 0x000D9A40 File Offset: 0x000D7C40
			public unsafe static Func<KeyValuePair<string, Object>, Object> __9__7_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlortsStabilizedAnalyticsEvent.__c.NativeFieldInfoPtr___9__7_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<string, Object>, Object>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlortsStabilizedAnalyticsEvent.__c.NativeFieldInfoPtr___9__7_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04010D18 RID: 68888
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04010D19 RID: 68889
			private static readonly IntPtr NativeFieldInfoPtr___9__7_0;

			// Token: 0x04010D1A RID: 68890
			private static readonly IntPtr NativeFieldInfoPtr___9__7_1;

			// Token: 0x04010D1B RID: 68891
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04010D1C RID: 68892
			private static readonly IntPtr NativeMethodInfoPtr__GetBody_b__7_0_Internal_String_KeyValuePair_2_String_Object_0;

			// Token: 0x04010D1D RID: 68893
			private static readonly IntPtr NativeMethodInfoPtr__GetBody_b__7_1_Internal_Object_KeyValuePair_2_String_Object_0;
		}
	}
}
