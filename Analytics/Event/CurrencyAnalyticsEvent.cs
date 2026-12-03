using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace Il2CppMonomiPark.SlimeRancher.Analytics.Event
{
	// Token: 0x02000DCB RID: 3531
	public class CurrencyAnalyticsEvent : Object
	{
		// Token: 0x0601221D RID: 74269 RVA: 0x0048F3B8 File Offset: 0x0048D5B8
		// Note: this type is marked as 'beforefieldinit'.
		static CurrencyAnalyticsEvent()
		{
			Il2CppClassPointerStore<CurrencyAnalyticsEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Analytics.Event", "CurrencyAnalyticsEvent");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CurrencyAnalyticsEvent>.NativeClassPtr);
			CurrencyAnalyticsEvent.NativeFieldInfoPtr__type = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CurrencyAnalyticsEvent>.NativeClassPtr, "_type");
			CurrencyAnalyticsEvent.NativeFieldInfoPtr__current = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CurrencyAnalyticsEvent>.NativeClassPtr, "_current");
			CurrencyAnalyticsEvent.NativeFieldInfoPtr__sessionGained = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CurrencyAnalyticsEvent>.NativeClassPtr, "_sessionGained");
			CurrencyAnalyticsEvent.NativeFieldInfoPtr__sessionSpent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CurrencyAnalyticsEvent>.NativeClassPtr, "_sessionSpent");
			CurrencyAnalyticsEvent.NativeFieldInfoPtr__sceneAnalyticsEventData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CurrencyAnalyticsEvent>.NativeClassPtr, "_sceneAnalyticsEventData");
			CurrencyAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CurrencyAnalyticsEvent>.NativeClassPtr, 100699150);
			CurrencyAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_Int32_SceneAnalyticsEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CurrencyAnalyticsEvent>.NativeClassPtr, 100699151);
			CurrencyAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_String_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CurrencyAnalyticsEvent>.NativeClassPtr, 100699152);
			CurrencyAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_String_Int32_Int32_Int32_SceneAnalyticsEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CurrencyAnalyticsEvent>.NativeClassPtr, 100699153);
			CurrencyAnalyticsEvent.NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CurrencyAnalyticsEvent>.NativeClassPtr, 100699154);
			CurrencyAnalyticsEvent.NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CurrencyAnalyticsEvent>.NativeClassPtr, 100699155);
		}

		// Token: 0x0601221E RID: 74270 RVA: 0x0048F4C4 File Offset: 0x0048D6C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 364038, XrefRangeEnd = 364042, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CurrencyAnalyticsEvent(int current, int sessionGained, int sessionSpent) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CurrencyAnalyticsEvent>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref current;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sessionGained;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sessionSpent;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CurrencyAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601221F RID: 74271 RVA: 0x0048F528 File Offset: 0x0048D728
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 364042, XrefRangeEnd = 364045, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CurrencyAnalyticsEvent(int current, int sessionGained, int sessionSpent, SceneAnalyticsEventData sceneAnalyticsEventData) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CurrencyAnalyticsEvent>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref current;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sessionGained;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sessionSpent;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sceneAnalyticsEventData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CurrencyAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_Int32_SceneAnalyticsEventData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06012220 RID: 74272 RVA: 0x0048F5A0 File Offset: 0x0048D7A0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 364047, RefRangeEnd = 364048, XrefRangeStart = 364045, XrefRangeEnd = 364047, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CurrencyAnalyticsEvent(string currencyType, int current, int sessionGained, int sessionSpent) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CurrencyAnalyticsEvent>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(currencyType);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref current;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sessionGained;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sessionSpent;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CurrencyAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_String_Int32_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06012221 RID: 74273 RVA: 0x0048F618 File Offset: 0x0048D818
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 364088, RefRangeEnd = 364091, XrefRangeStart = 364048, XrefRangeEnd = 364088, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CurrencyAnalyticsEvent(string currencyType, int current, int sessionGained, int sessionSpent, SceneAnalyticsEventData sceneAnalyticsEventData) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CurrencyAnalyticsEvent>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(currencyType);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref current;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sessionGained;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sessionSpent;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sceneAnalyticsEventData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CurrencyAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_String_Int32_Int32_Int32_SceneAnalyticsEventData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06012222 RID: 74274 RVA: 0x0048F6A0 File Offset: 0x0048D8A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 364091, XrefRangeEnd = 364093, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual string GetName()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CurrencyAnalyticsEvent.NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06012223 RID: 74275 RVA: 0x0048F6D8 File Offset: 0x0048D8D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 364093, XrefRangeEnd = 364151, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Dictionary<string, Object> GetBody()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CurrencyAnalyticsEvent.NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Dictionary<string, Object>>(intPtr3) : null;
		}

		// Token: 0x06012224 RID: 74276 RVA: 0x0009A77E File Offset: 0x0009897E
		public CurrencyAnalyticsEvent(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17005D6C RID: 23916
		// (get) Token: 0x06012225 RID: 74277 RVA: 0x0048F718 File Offset: 0x0048D918
		// (set) Token: 0x06012226 RID: 74278 RVA: 0x0009A787 File Offset: 0x00098987
		public unsafe AnalyticsEventField<string> _type
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CurrencyAnalyticsEvent.NativeFieldInfoPtr__type);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CurrencyAnalyticsEvent.NativeFieldInfoPtr__type), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005D6D RID: 23917
		// (get) Token: 0x06012227 RID: 74279 RVA: 0x0048F748 File Offset: 0x0048D948
		// (set) Token: 0x06012228 RID: 74280 RVA: 0x0009A7A6 File Offset: 0x000989A6
		public unsafe AnalyticsEventField<int> _current
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CurrencyAnalyticsEvent.NativeFieldInfoPtr__current);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CurrencyAnalyticsEvent.NativeFieldInfoPtr__current), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005D6E RID: 23918
		// (get) Token: 0x06012229 RID: 74281 RVA: 0x0048F778 File Offset: 0x0048D978
		// (set) Token: 0x0601222A RID: 74282 RVA: 0x0009A7C5 File Offset: 0x000989C5
		public unsafe AnalyticsEventField<int> _sessionGained
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CurrencyAnalyticsEvent.NativeFieldInfoPtr__sessionGained);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CurrencyAnalyticsEvent.NativeFieldInfoPtr__sessionGained), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005D6F RID: 23919
		// (get) Token: 0x0601222B RID: 74283 RVA: 0x0048F7A8 File Offset: 0x0048D9A8
		// (set) Token: 0x0601222C RID: 74284 RVA: 0x0009A7E4 File Offset: 0x000989E4
		public unsafe AnalyticsEventField<int> _sessionSpent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CurrencyAnalyticsEvent.NativeFieldInfoPtr__sessionSpent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CurrencyAnalyticsEvent.NativeFieldInfoPtr__sessionSpent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005D70 RID: 23920
		// (get) Token: 0x0601222D RID: 74285 RVA: 0x0048F7D8 File Offset: 0x0048D9D8
		// (set) Token: 0x0601222E RID: 74286 RVA: 0x0009A803 File Offset: 0x00098A03
		public unsafe SceneAnalyticsEventData _sceneAnalyticsEventData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CurrencyAnalyticsEvent.NativeFieldInfoPtr__sceneAnalyticsEventData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SceneAnalyticsEventData>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CurrencyAnalyticsEvent.NativeFieldInfoPtr__sceneAnalyticsEventData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400BCB4 RID: 48308
		private static readonly IntPtr NativeFieldInfoPtr__type;

		// Token: 0x0400BCB5 RID: 48309
		private static readonly IntPtr NativeFieldInfoPtr__current;

		// Token: 0x0400BCB6 RID: 48310
		private static readonly IntPtr NativeFieldInfoPtr__sessionGained;

		// Token: 0x0400BCB7 RID: 48311
		private static readonly IntPtr NativeFieldInfoPtr__sessionSpent;

		// Token: 0x0400BCB8 RID: 48312
		private static readonly IntPtr NativeFieldInfoPtr__sceneAnalyticsEventData;

		// Token: 0x0400BCB9 RID: 48313
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_Int32_0;

		// Token: 0x0400BCBA RID: 48314
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_Int32_SceneAnalyticsEventData_0;

		// Token: 0x0400BCBB RID: 48315
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_Int32_Int32_Int32_0;

		// Token: 0x0400BCBC RID: 48316
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_Int32_Int32_Int32_SceneAnalyticsEventData_0;

		// Token: 0x0400BCBD RID: 48317
		private static readonly IntPtr NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0;

		// Token: 0x0400BCBE RID: 48318
		private static readonly IntPtr NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0;

		// Token: 0x0200190B RID: 6411
		[ObfuscatedName("MonomiPark.SlimeRancher.Analytics.Event.CurrencyAnalyticsEvent+<>c")]
		[Serializable]
		public sealed class __c : Object
		{
			// Token: 0x06019FFF RID: 106495 RVA: 0x00608974 File Offset: 0x00606B74
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<CurrencyAnalyticsEvent.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<CurrencyAnalyticsEvent>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CurrencyAnalyticsEvent.__c>.NativeClassPtr);
				CurrencyAnalyticsEvent.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CurrencyAnalyticsEvent.__c>.NativeClassPtr, "<>9");
				CurrencyAnalyticsEvent.__c.NativeFieldInfoPtr___9__10_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CurrencyAnalyticsEvent.__c>.NativeClassPtr, "<>9__10_0");
				CurrencyAnalyticsEvent.__c.NativeFieldInfoPtr___9__10_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CurrencyAnalyticsEvent.__c>.NativeClassPtr, "<>9__10_1");
				CurrencyAnalyticsEvent.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CurrencyAnalyticsEvent.__c>.NativeClassPtr, 100699157);
				CurrencyAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__10_0_Internal_String_KeyValuePair_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CurrencyAnalyticsEvent.__c>.NativeClassPtr, 100699158);
				CurrencyAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__10_1_Internal_Object_KeyValuePair_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CurrencyAnalyticsEvent.__c>.NativeClassPtr, 100699159);
			}

			// Token: 0x0601A000 RID: 106496 RVA: 0x00608A18 File Offset: 0x00606C18
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CurrencyAnalyticsEvent.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CurrencyAnalyticsEvent.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601A001 RID: 106497 RVA: 0x00608A54 File Offset: 0x00606C54
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 364036, XrefRangeEnd = 364037, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _GetBody_b__10_0(KeyValuePair<string, Object> k)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(k));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CurrencyAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__10_0_Internal_String_KeyValuePair_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x0601A002 RID: 106498 RVA: 0x00608AA4 File Offset: 0x00606CA4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 364037, XrefRangeEnd = 364038, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Object _GetBody_b__10_1(KeyValuePair<string, Object> v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(v));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CurrencyAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__10_1_Internal_Object_KeyValuePair_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}

			// Token: 0x0601A003 RID: 106499 RVA: 0x000D92B1 File Offset: 0x000D74B1
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17008420 RID: 33824
			// (get) Token: 0x0601A004 RID: 106500 RVA: 0x00608AFC File Offset: 0x00606CFC
			// (set) Token: 0x0601A005 RID: 106501 RVA: 0x000D92BA File Offset: 0x000D74BA
			public unsafe static CurrencyAnalyticsEvent.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(CurrencyAnalyticsEvent.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CurrencyAnalyticsEvent.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(CurrencyAnalyticsEvent.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17008421 RID: 33825
			// (get) Token: 0x0601A006 RID: 106502 RVA: 0x00608B24 File Offset: 0x00606D24
			// (set) Token: 0x0601A007 RID: 106503 RVA: 0x000D92CC File Offset: 0x000D74CC
			public unsafe static Func<KeyValuePair<string, Object>, string> __9__10_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(CurrencyAnalyticsEvent.__c.NativeFieldInfoPtr___9__10_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<string, Object>, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(CurrencyAnalyticsEvent.__c.NativeFieldInfoPtr___9__10_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17008422 RID: 33826
			// (get) Token: 0x0601A008 RID: 106504 RVA: 0x00608B4C File Offset: 0x00606D4C
			// (set) Token: 0x0601A009 RID: 106505 RVA: 0x000D92DE File Offset: 0x000D74DE
			public unsafe static Func<KeyValuePair<string, Object>, Object> __9__10_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(CurrencyAnalyticsEvent.__c.NativeFieldInfoPtr___9__10_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<string, Object>, Object>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(CurrencyAnalyticsEvent.__c.NativeFieldInfoPtr___9__10_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04010C5B RID: 68699
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04010C5C RID: 68700
			private static readonly IntPtr NativeFieldInfoPtr___9__10_0;

			// Token: 0x04010C5D RID: 68701
			private static readonly IntPtr NativeFieldInfoPtr___9__10_1;

			// Token: 0x04010C5E RID: 68702
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04010C5F RID: 68703
			private static readonly IntPtr NativeMethodInfoPtr__GetBody_b__10_0_Internal_String_KeyValuePair_2_String_Object_0;

			// Token: 0x04010C60 RID: 68704
			private static readonly IntPtr NativeMethodInfoPtr__GetBody_b__10_1_Internal_Object_KeyValuePair_2_String_Object_0;
		}
	}
}
