using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace Il2CppMonomiPark.SlimeRancher.Analytics.Event
{
	// Token: 0x02000DF9 RID: 3577
	public class PlotsOwnedAnalyticsEvent : Object
	{
		// Token: 0x0601244D RID: 74829 RVA: 0x00496978 File Offset: 0x00494B78
		// Note: this type is marked as 'beforefieldinit'.
		static PlotsOwnedAnalyticsEvent()
		{
			Il2CppClassPointerStore<PlotsOwnedAnalyticsEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Analytics.Event", "PlotsOwnedAnalyticsEvent");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PlotsOwnedAnalyticsEvent>.NativeClassPtr);
			PlotsOwnedAnalyticsEvent.NativeFieldInfoPtr__corralCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlotsOwnedAnalyticsEvent>.NativeClassPtr, "_corralCount");
			PlotsOwnedAnalyticsEvent.NativeFieldInfoPtr__gardenCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlotsOwnedAnalyticsEvent>.NativeClassPtr, "_gardenCount");
			PlotsOwnedAnalyticsEvent.NativeFieldInfoPtr__coopCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlotsOwnedAnalyticsEvent>.NativeClassPtr, "_coopCount");
			PlotsOwnedAnalyticsEvent.NativeFieldInfoPtr__siloCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlotsOwnedAnalyticsEvent>.NativeClassPtr, "_siloCount");
			PlotsOwnedAnalyticsEvent.NativeFieldInfoPtr__pondCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlotsOwnedAnalyticsEvent>.NativeClassPtr, "_pondCount");
			PlotsOwnedAnalyticsEvent.NativeFieldInfoPtr__incineratorCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlotsOwnedAnalyticsEvent>.NativeClassPtr, "_incineratorCount");
			PlotsOwnedAnalyticsEvent.NativeFieldInfoPtr__sceneAnalyticsEventData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlotsOwnedAnalyticsEvent>.NativeClassPtr, "_sceneAnalyticsEventData");
			PlotsOwnedAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_Int32_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlotsOwnedAnalyticsEvent>.NativeClassPtr, 100699455);
			PlotsOwnedAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_Int32_Int32_Int32_Int32_SceneAnalyticsEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlotsOwnedAnalyticsEvent>.NativeClassPtr, 100699456);
			PlotsOwnedAnalyticsEvent.NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlotsOwnedAnalyticsEvent>.NativeClassPtr, 100699457);
			PlotsOwnedAnalyticsEvent.NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlotsOwnedAnalyticsEvent>.NativeClassPtr, 100699458);
		}

		// Token: 0x0601244E RID: 74830 RVA: 0x00496A84 File Offset: 0x00494C84
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 368135, XrefRangeEnd = 368137, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PlotsOwnedAnalyticsEvent(int corralCount, int gardenCount, int coopCount, int siloCount, int pondCount, int incineratorCount) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PlotsOwnedAnalyticsEvent>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref corralCount;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref gardenCount;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref coopCount;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref siloCount;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pondCount;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref incineratorCount;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlotsOwnedAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_Int32_Int32_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601244F RID: 74831 RVA: 0x00496B14 File Offset: 0x00494D14
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 368185, RefRangeEnd = 368187, XrefRangeStart = 368137, XrefRangeEnd = 368185, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PlotsOwnedAnalyticsEvent(int corralCount, int gardenCount, int coopCount, int siloCount, int pondCount, int incineratorCount, SceneAnalyticsEventData sceneAnalyticsEventData) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PlotsOwnedAnalyticsEvent>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref corralCount;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref gardenCount;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref coopCount;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref siloCount;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pondCount;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref incineratorCount;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sceneAnalyticsEventData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlotsOwnedAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_Int32_Int32_Int32_Int32_SceneAnalyticsEventData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06012450 RID: 74832 RVA: 0x00496BB4 File Offset: 0x00494DB4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 368187, XrefRangeEnd = 368189, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual string GetName()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlotsOwnedAnalyticsEvent.NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06012451 RID: 74833 RVA: 0x00496BEC File Offset: 0x00494DEC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 368189, XrefRangeEnd = 368255, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Dictionary<string, Object> GetBody()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlotsOwnedAnalyticsEvent.NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Dictionary<string, Object>>(intPtr3) : null;
		}

		// Token: 0x06012452 RID: 74834 RVA: 0x0009BB4F File Offset: 0x00099D4F
		public PlotsOwnedAnalyticsEvent(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17005E03 RID: 24067
		// (get) Token: 0x06012453 RID: 74835 RVA: 0x00496C2C File Offset: 0x00494E2C
		// (set) Token: 0x06012454 RID: 74836 RVA: 0x0009BB58 File Offset: 0x00099D58
		public unsafe AnalyticsEventField<int> _corralCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlotsOwnedAnalyticsEvent.NativeFieldInfoPtr__corralCount);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlotsOwnedAnalyticsEvent.NativeFieldInfoPtr__corralCount), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005E04 RID: 24068
		// (get) Token: 0x06012455 RID: 74837 RVA: 0x00496C5C File Offset: 0x00494E5C
		// (set) Token: 0x06012456 RID: 74838 RVA: 0x0009BB77 File Offset: 0x00099D77
		public unsafe AnalyticsEventField<int> _gardenCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlotsOwnedAnalyticsEvent.NativeFieldInfoPtr__gardenCount);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlotsOwnedAnalyticsEvent.NativeFieldInfoPtr__gardenCount), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005E05 RID: 24069
		// (get) Token: 0x06012457 RID: 74839 RVA: 0x00496C8C File Offset: 0x00494E8C
		// (set) Token: 0x06012458 RID: 74840 RVA: 0x0009BB96 File Offset: 0x00099D96
		public unsafe AnalyticsEventField<int> _coopCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlotsOwnedAnalyticsEvent.NativeFieldInfoPtr__coopCount);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlotsOwnedAnalyticsEvent.NativeFieldInfoPtr__coopCount), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005E06 RID: 24070
		// (get) Token: 0x06012459 RID: 74841 RVA: 0x00496CBC File Offset: 0x00494EBC
		// (set) Token: 0x0601245A RID: 74842 RVA: 0x0009BBB5 File Offset: 0x00099DB5
		public unsafe AnalyticsEventField<int> _siloCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlotsOwnedAnalyticsEvent.NativeFieldInfoPtr__siloCount);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlotsOwnedAnalyticsEvent.NativeFieldInfoPtr__siloCount), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005E07 RID: 24071
		// (get) Token: 0x0601245B RID: 74843 RVA: 0x00496CEC File Offset: 0x00494EEC
		// (set) Token: 0x0601245C RID: 74844 RVA: 0x0009BBD4 File Offset: 0x00099DD4
		public unsafe AnalyticsEventField<int> _pondCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlotsOwnedAnalyticsEvent.NativeFieldInfoPtr__pondCount);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlotsOwnedAnalyticsEvent.NativeFieldInfoPtr__pondCount), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005E08 RID: 24072
		// (get) Token: 0x0601245D RID: 74845 RVA: 0x00496D1C File Offset: 0x00494F1C
		// (set) Token: 0x0601245E RID: 74846 RVA: 0x0009BBF3 File Offset: 0x00099DF3
		public unsafe AnalyticsEventField<int> _incineratorCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlotsOwnedAnalyticsEvent.NativeFieldInfoPtr__incineratorCount);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlotsOwnedAnalyticsEvent.NativeFieldInfoPtr__incineratorCount), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005E09 RID: 24073
		// (get) Token: 0x0601245F RID: 74847 RVA: 0x00496D4C File Offset: 0x00494F4C
		// (set) Token: 0x06012460 RID: 74848 RVA: 0x0009BC12 File Offset: 0x00099E12
		public unsafe SceneAnalyticsEventData _sceneAnalyticsEventData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlotsOwnedAnalyticsEvent.NativeFieldInfoPtr__sceneAnalyticsEventData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SceneAnalyticsEventData>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlotsOwnedAnalyticsEvent.NativeFieldInfoPtr__sceneAnalyticsEventData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400BDF7 RID: 48631
		private static readonly IntPtr NativeFieldInfoPtr__corralCount;

		// Token: 0x0400BDF8 RID: 48632
		private static readonly IntPtr NativeFieldInfoPtr__gardenCount;

		// Token: 0x0400BDF9 RID: 48633
		private static readonly IntPtr NativeFieldInfoPtr__coopCount;

		// Token: 0x0400BDFA RID: 48634
		private static readonly IntPtr NativeFieldInfoPtr__siloCount;

		// Token: 0x0400BDFB RID: 48635
		private static readonly IntPtr NativeFieldInfoPtr__pondCount;

		// Token: 0x0400BDFC RID: 48636
		private static readonly IntPtr NativeFieldInfoPtr__incineratorCount;

		// Token: 0x0400BDFD RID: 48637
		private static readonly IntPtr NativeFieldInfoPtr__sceneAnalyticsEventData;

		// Token: 0x0400BDFE RID: 48638
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_Int32_Int32_Int32_Int32_0;

		// Token: 0x0400BDFF RID: 48639
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_Int32_Int32_Int32_Int32_SceneAnalyticsEventData_0;

		// Token: 0x0400BE00 RID: 48640
		private static readonly IntPtr NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0;

		// Token: 0x0400BE01 RID: 48641
		private static readonly IntPtr NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0;

		// Token: 0x0200192E RID: 6446
		[ObfuscatedName("MonomiPark.SlimeRancher.Analytics.Event.PlotsOwnedAnalyticsEvent+<>c")]
		[Serializable]
		public sealed class __c : Object
		{
			// Token: 0x0601A175 RID: 106869 RVA: 0x0060CD74 File Offset: 0x0060AF74
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<PlotsOwnedAnalyticsEvent.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<PlotsOwnedAnalyticsEvent>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PlotsOwnedAnalyticsEvent.__c>.NativeClassPtr);
				PlotsOwnedAnalyticsEvent.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlotsOwnedAnalyticsEvent.__c>.NativeClassPtr, "<>9");
				PlotsOwnedAnalyticsEvent.__c.NativeFieldInfoPtr___9__10_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlotsOwnedAnalyticsEvent.__c>.NativeClassPtr, "<>9__10_0");
				PlotsOwnedAnalyticsEvent.__c.NativeFieldInfoPtr___9__10_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlotsOwnedAnalyticsEvent.__c>.NativeClassPtr, "<>9__10_1");
				PlotsOwnedAnalyticsEvent.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlotsOwnedAnalyticsEvent.__c>.NativeClassPtr, 100699460);
				PlotsOwnedAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__10_0_Internal_String_KeyValuePair_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlotsOwnedAnalyticsEvent.__c>.NativeClassPtr, 100699461);
				PlotsOwnedAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__10_1_Internal_Object_KeyValuePair_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlotsOwnedAnalyticsEvent.__c>.NativeClassPtr, 100699462);
			}

			// Token: 0x0601A176 RID: 106870 RVA: 0x0060CE18 File Offset: 0x0060B018
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PlotsOwnedAnalyticsEvent.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlotsOwnedAnalyticsEvent.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601A177 RID: 106871 RVA: 0x0060CE54 File Offset: 0x0060B054
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 368133, XrefRangeEnd = 368134, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _GetBody_b__10_0(KeyValuePair<string, Object> k)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(k));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlotsOwnedAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__10_0_Internal_String_KeyValuePair_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x0601A178 RID: 106872 RVA: 0x0060CEA4 File Offset: 0x0060B0A4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 368134, XrefRangeEnd = 368135, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Object _GetBody_b__10_1(KeyValuePair<string, Object> v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(v));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlotsOwnedAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__10_1_Internal_Object_KeyValuePair_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}

			// Token: 0x0601A179 RID: 106873 RVA: 0x000D9B0F File Offset: 0x000D7D0F
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17008486 RID: 33926
			// (get) Token: 0x0601A17A RID: 106874 RVA: 0x0060CEFC File Offset: 0x0060B0FC
			// (set) Token: 0x0601A17B RID: 106875 RVA: 0x000D9B18 File Offset: 0x000D7D18
			public unsafe static PlotsOwnedAnalyticsEvent.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlotsOwnedAnalyticsEvent.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<PlotsOwnedAnalyticsEvent.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlotsOwnedAnalyticsEvent.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17008487 RID: 33927
			// (get) Token: 0x0601A17C RID: 106876 RVA: 0x0060CF24 File Offset: 0x0060B124
			// (set) Token: 0x0601A17D RID: 106877 RVA: 0x000D9B2A File Offset: 0x000D7D2A
			public unsafe static Func<KeyValuePair<string, Object>, string> __9__10_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlotsOwnedAnalyticsEvent.__c.NativeFieldInfoPtr___9__10_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<string, Object>, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlotsOwnedAnalyticsEvent.__c.NativeFieldInfoPtr___9__10_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17008488 RID: 33928
			// (get) Token: 0x0601A17E RID: 106878 RVA: 0x0060CF4C File Offset: 0x0060B14C
			// (set) Token: 0x0601A17F RID: 106879 RVA: 0x000D9B3C File Offset: 0x000D7D3C
			public unsafe static Func<KeyValuePair<string, Object>, Object> __9__10_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlotsOwnedAnalyticsEvent.__c.NativeFieldInfoPtr___9__10_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<string, Object>, Object>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlotsOwnedAnalyticsEvent.__c.NativeFieldInfoPtr___9__10_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04010D30 RID: 68912
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04010D31 RID: 68913
			private static readonly IntPtr NativeFieldInfoPtr___9__10_0;

			// Token: 0x04010D32 RID: 68914
			private static readonly IntPtr NativeFieldInfoPtr___9__10_1;

			// Token: 0x04010D33 RID: 68915
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04010D34 RID: 68916
			private static readonly IntPtr NativeMethodInfoPtr__GetBody_b__10_0_Internal_String_KeyValuePair_2_String_Object_0;

			// Token: 0x04010D35 RID: 68917
			private static readonly IntPtr NativeMethodInfoPtr__GetBody_b__10_1_Internal_Object_KeyValuePair_2_String_Object_0;
		}
	}
}
