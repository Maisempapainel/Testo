using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace Il2CppMonomiPark.SlimeRancher.Analytics.Event
{
	// Token: 0x02000DCC RID: 3532
	public class DifficultySettingsAnalyticsEvent : Object
	{
		// Token: 0x0601222F RID: 74287 RVA: 0x0048F808 File Offset: 0x0048DA08
		// Note: this type is marked as 'beforefieldinit'.
		static DifficultySettingsAnalyticsEvent()
		{
			Il2CppClassPointerStore<DifficultySettingsAnalyticsEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Analytics.Event", "DifficultySettingsAnalyticsEvent");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DifficultySettingsAnalyticsEvent>.NativeClassPtr);
			DifficultySettingsAnalyticsEvent.NativeFieldInfoPtr__tarrEnabled = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DifficultySettingsAnalyticsEvent>.NativeClassPtr, "_tarrEnabled");
			DifficultySettingsAnalyticsEvent.NativeFieldInfoPtr__feralEnabled = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DifficultySettingsAnalyticsEvent>.NativeClassPtr, "_feralEnabled");
			DifficultySettingsAnalyticsEvent.NativeFieldInfoPtr__damageMultiplier = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DifficultySettingsAnalyticsEvent>.NativeClassPtr, "_damageMultiplier");
			DifficultySettingsAnalyticsEvent.NativeFieldInfoPtr__sceneAnalyticsEventData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DifficultySettingsAnalyticsEvent>.NativeClassPtr, "_sceneAnalyticsEventData");
			DifficultySettingsAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_Boolean_Boolean_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DifficultySettingsAnalyticsEvent>.NativeClassPtr, 100699160);
			DifficultySettingsAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_Boolean_Boolean_Single_SceneAnalyticsEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DifficultySettingsAnalyticsEvent>.NativeClassPtr, 100699161);
			DifficultySettingsAnalyticsEvent.NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DifficultySettingsAnalyticsEvent>.NativeClassPtr, 100699162);
			DifficultySettingsAnalyticsEvent.NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DifficultySettingsAnalyticsEvent>.NativeClassPtr, 100699163);
		}

		// Token: 0x06012230 RID: 74288 RVA: 0x0048F8D8 File Offset: 0x0048DAD8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 364153, XrefRangeEnd = 364184, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DifficultySettingsAnalyticsEvent(bool tarrEnabled, bool feralEnabled, float damageMultiplier) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DifficultySettingsAnalyticsEvent>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref tarrEnabled;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref feralEnabled;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref damageMultiplier;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DifficultySettingsAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_Boolean_Boolean_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06012231 RID: 74289 RVA: 0x0048F93C File Offset: 0x0048DB3C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 364184, XrefRangeEnd = 364214, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DifficultySettingsAnalyticsEvent(bool tarrEnabled, bool feralEnabled, float damageMultiplier, SceneAnalyticsEventData sceneAnalyticsEventData) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DifficultySettingsAnalyticsEvent>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref tarrEnabled;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref feralEnabled;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref damageMultiplier;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sceneAnalyticsEventData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DifficultySettingsAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_Boolean_Boolean_Single_SceneAnalyticsEventData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06012232 RID: 74290 RVA: 0x0048F9B4 File Offset: 0x0048DBB4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 364214, XrefRangeEnd = 364216, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual string GetName()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DifficultySettingsAnalyticsEvent.NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06012233 RID: 74291 RVA: 0x0048F9EC File Offset: 0x0048DBEC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 364216, XrefRangeEnd = 364270, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Dictionary<string, Object> GetBody()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DifficultySettingsAnalyticsEvent.NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Dictionary<string, Object>>(intPtr3) : null;
		}

		// Token: 0x06012234 RID: 74292 RVA: 0x0009A822 File Offset: 0x00098A22
		public DifficultySettingsAnalyticsEvent(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17005D71 RID: 23921
		// (get) Token: 0x06012235 RID: 74293 RVA: 0x0048FA2C File Offset: 0x0048DC2C
		// (set) Token: 0x06012236 RID: 74294 RVA: 0x0009A82B File Offset: 0x00098A2B
		public unsafe AnalyticsEventField<bool> _tarrEnabled
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DifficultySettingsAnalyticsEvent.NativeFieldInfoPtr__tarrEnabled);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<bool>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DifficultySettingsAnalyticsEvent.NativeFieldInfoPtr__tarrEnabled), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005D72 RID: 23922
		// (get) Token: 0x06012237 RID: 74295 RVA: 0x0048FA5C File Offset: 0x0048DC5C
		// (set) Token: 0x06012238 RID: 74296 RVA: 0x0009A84A File Offset: 0x00098A4A
		public unsafe AnalyticsEventField<bool> _feralEnabled
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DifficultySettingsAnalyticsEvent.NativeFieldInfoPtr__feralEnabled);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<bool>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DifficultySettingsAnalyticsEvent.NativeFieldInfoPtr__feralEnabled), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005D73 RID: 23923
		// (get) Token: 0x06012239 RID: 74297 RVA: 0x0048FA8C File Offset: 0x0048DC8C
		// (set) Token: 0x0601223A RID: 74298 RVA: 0x0009A869 File Offset: 0x00098A69
		public unsafe AnalyticsEventField<float> _damageMultiplier
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DifficultySettingsAnalyticsEvent.NativeFieldInfoPtr__damageMultiplier);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<float>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DifficultySettingsAnalyticsEvent.NativeFieldInfoPtr__damageMultiplier), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005D74 RID: 23924
		// (get) Token: 0x0601223B RID: 74299 RVA: 0x0048FABC File Offset: 0x0048DCBC
		// (set) Token: 0x0601223C RID: 74300 RVA: 0x0009A888 File Offset: 0x00098A88
		public unsafe SceneAnalyticsEventData _sceneAnalyticsEventData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DifficultySettingsAnalyticsEvent.NativeFieldInfoPtr__sceneAnalyticsEventData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SceneAnalyticsEventData>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DifficultySettingsAnalyticsEvent.NativeFieldInfoPtr__sceneAnalyticsEventData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400BCBF RID: 48319
		private static readonly IntPtr NativeFieldInfoPtr__tarrEnabled;

		// Token: 0x0400BCC0 RID: 48320
		private static readonly IntPtr NativeFieldInfoPtr__feralEnabled;

		// Token: 0x0400BCC1 RID: 48321
		private static readonly IntPtr NativeFieldInfoPtr__damageMultiplier;

		// Token: 0x0400BCC2 RID: 48322
		private static readonly IntPtr NativeFieldInfoPtr__sceneAnalyticsEventData;

		// Token: 0x0400BCC3 RID: 48323
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Boolean_Boolean_Single_0;

		// Token: 0x0400BCC4 RID: 48324
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Boolean_Boolean_Single_SceneAnalyticsEventData_0;

		// Token: 0x0400BCC5 RID: 48325
		private static readonly IntPtr NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0;

		// Token: 0x0400BCC6 RID: 48326
		private static readonly IntPtr NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0;

		// Token: 0x0200190C RID: 6412
		[ObfuscatedName("MonomiPark.SlimeRancher.Analytics.Event.DifficultySettingsAnalyticsEvent+<>c")]
		[Serializable]
		public sealed class __c : Object
		{
			// Token: 0x0601A00A RID: 106506 RVA: 0x00608B74 File Offset: 0x00606D74
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<DifficultySettingsAnalyticsEvent.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DifficultySettingsAnalyticsEvent>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DifficultySettingsAnalyticsEvent.__c>.NativeClassPtr);
				DifficultySettingsAnalyticsEvent.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DifficultySettingsAnalyticsEvent.__c>.NativeClassPtr, "<>9");
				DifficultySettingsAnalyticsEvent.__c.NativeFieldInfoPtr___9__7_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DifficultySettingsAnalyticsEvent.__c>.NativeClassPtr, "<>9__7_0");
				DifficultySettingsAnalyticsEvent.__c.NativeFieldInfoPtr___9__7_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DifficultySettingsAnalyticsEvent.__c>.NativeClassPtr, "<>9__7_1");
				DifficultySettingsAnalyticsEvent.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DifficultySettingsAnalyticsEvent.__c>.NativeClassPtr, 100699165);
				DifficultySettingsAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__7_0_Internal_String_KeyValuePair_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DifficultySettingsAnalyticsEvent.__c>.NativeClassPtr, 100699166);
				DifficultySettingsAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__7_1_Internal_Object_KeyValuePair_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DifficultySettingsAnalyticsEvent.__c>.NativeClassPtr, 100699167);
			}

			// Token: 0x0601A00B RID: 106507 RVA: 0x00608C18 File Offset: 0x00606E18
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DifficultySettingsAnalyticsEvent.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DifficultySettingsAnalyticsEvent.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601A00C RID: 106508 RVA: 0x00608C54 File Offset: 0x00606E54
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 364151, XrefRangeEnd = 364152, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _GetBody_b__7_0(KeyValuePair<string, Object> k)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(k));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DifficultySettingsAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__7_0_Internal_String_KeyValuePair_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x0601A00D RID: 106509 RVA: 0x00608CA4 File Offset: 0x00606EA4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 364152, XrefRangeEnd = 364153, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Object _GetBody_b__7_1(KeyValuePair<string, Object> v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(v));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DifficultySettingsAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__7_1_Internal_Object_KeyValuePair_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}

			// Token: 0x0601A00E RID: 106510 RVA: 0x000D92F0 File Offset: 0x000D74F0
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17008423 RID: 33827
			// (get) Token: 0x0601A00F RID: 106511 RVA: 0x00608CFC File Offset: 0x00606EFC
			// (set) Token: 0x0601A010 RID: 106512 RVA: 0x000D92F9 File Offset: 0x000D74F9
			public unsafe static DifficultySettingsAnalyticsEvent.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(DifficultySettingsAnalyticsEvent.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<DifficultySettingsAnalyticsEvent.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DifficultySettingsAnalyticsEvent.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17008424 RID: 33828
			// (get) Token: 0x0601A011 RID: 106513 RVA: 0x00608D24 File Offset: 0x00606F24
			// (set) Token: 0x0601A012 RID: 106514 RVA: 0x000D930B File Offset: 0x000D750B
			public unsafe static Func<KeyValuePair<string, Object>, string> __9__7_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(DifficultySettingsAnalyticsEvent.__c.NativeFieldInfoPtr___9__7_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<string, Object>, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DifficultySettingsAnalyticsEvent.__c.NativeFieldInfoPtr___9__7_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17008425 RID: 33829
			// (get) Token: 0x0601A013 RID: 106515 RVA: 0x00608D4C File Offset: 0x00606F4C
			// (set) Token: 0x0601A014 RID: 106516 RVA: 0x000D931D File Offset: 0x000D751D
			public unsafe static Func<KeyValuePair<string, Object>, Object> __9__7_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(DifficultySettingsAnalyticsEvent.__c.NativeFieldInfoPtr___9__7_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<string, Object>, Object>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DifficultySettingsAnalyticsEvent.__c.NativeFieldInfoPtr___9__7_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04010C61 RID: 68705
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04010C62 RID: 68706
			private static readonly IntPtr NativeFieldInfoPtr___9__7_0;

			// Token: 0x04010C63 RID: 68707
			private static readonly IntPtr NativeFieldInfoPtr___9__7_1;

			// Token: 0x04010C64 RID: 68708
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04010C65 RID: 68709
			private static readonly IntPtr NativeMethodInfoPtr__GetBody_b__7_0_Internal_String_KeyValuePair_2_String_Object_0;

			// Token: 0x04010C66 RID: 68710
			private static readonly IntPtr NativeMethodInfoPtr__GetBody_b__7_1_Internal_Object_KeyValuePair_2_String_Object_0;
		}
	}
}
