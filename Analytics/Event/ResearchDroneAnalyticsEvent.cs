using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.Analytics.Event
{
	// Token: 0x02000E01 RID: 3585
	public class ResearchDroneAnalyticsEvent : Il2CppSystem.Object
	{
		// Token: 0x060124C1 RID: 74945 RVA: 0x00498170 File Offset: 0x00496370
		// Note: this type is marked as 'beforefieldinit'.
		static ResearchDroneAnalyticsEvent()
		{
			Il2CppClassPointerStore<ResearchDroneAnalyticsEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Analytics.Event", "ResearchDroneAnalyticsEvent");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ResearchDroneAnalyticsEvent>.NativeClassPtr);
			ResearchDroneAnalyticsEvent.NativeFieldInfoPtr__entryId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResearchDroneAnalyticsEvent>.NativeClassPtr, "_entryId");
			ResearchDroneAnalyticsEvent.NativeFieldInfoPtr__dronePosition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResearchDroneAnalyticsEvent>.NativeClassPtr, "_dronePosition");
			ResearchDroneAnalyticsEvent.NativeFieldInfoPtr__entryType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResearchDroneAnalyticsEvent>.NativeClassPtr, "_entryType");
			ResearchDroneAnalyticsEvent.NativeFieldInfoPtr__sceneAnalyticsEventData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResearchDroneAnalyticsEvent>.NativeClassPtr, "_sceneAnalyticsEventData");
			ResearchDroneAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_String_String_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResearchDroneAnalyticsEvent>.NativeClassPtr, 100699507);
			ResearchDroneAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_String_String_Vector3_SceneAnalyticsEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResearchDroneAnalyticsEvent>.NativeClassPtr, 100699508);
			ResearchDroneAnalyticsEvent.NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResearchDroneAnalyticsEvent>.NativeClassPtr, 100699509);
			ResearchDroneAnalyticsEvent.NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResearchDroneAnalyticsEvent>.NativeClassPtr, 100699510);
		}

		// Token: 0x060124C2 RID: 74946 RVA: 0x00498240 File Offset: 0x00496440
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 369007, RefRangeEnd = 369008, XrefRangeStart = 368975, XrefRangeEnd = 369007, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ResearchDroneAnalyticsEvent(string entryId, string entryType, Vector3 dronePosition) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ResearchDroneAnalyticsEvent>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(entryId);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(entryType);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dronePosition;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResearchDroneAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_String_String_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060124C3 RID: 74947 RVA: 0x004982AC File Offset: 0x004964AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 369008, XrefRangeEnd = 369039, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ResearchDroneAnalyticsEvent(string entryId, string entryType, Vector3 dronePosition, SceneAnalyticsEventData sceneAnalyticsEventData) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ResearchDroneAnalyticsEvent>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(entryId);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(entryType);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dronePosition;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sceneAnalyticsEventData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResearchDroneAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_String_String_Vector3_SceneAnalyticsEventData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060124C4 RID: 74948 RVA: 0x0049832C File Offset: 0x0049652C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 369039, XrefRangeEnd = 369041, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual string GetName()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResearchDroneAnalyticsEvent.NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060124C5 RID: 74949 RVA: 0x00498364 File Offset: 0x00496564
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 369041, XrefRangeEnd = 369095, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Dictionary<string, Il2CppSystem.Object> GetBody()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResearchDroneAnalyticsEvent.NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Dictionary<string, Il2CppSystem.Object>>(intPtr3) : null;
		}

		// Token: 0x060124C6 RID: 74950 RVA: 0x0009BFB5 File Offset: 0x0009A1B5
		public ResearchDroneAnalyticsEvent(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17005E25 RID: 24101
		// (get) Token: 0x060124C7 RID: 74951 RVA: 0x004983A4 File Offset: 0x004965A4
		// (set) Token: 0x060124C8 RID: 74952 RVA: 0x0009BFBE File Offset: 0x0009A1BE
		public unsafe AnalyticsEventField<string> _entryId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResearchDroneAnalyticsEvent.NativeFieldInfoPtr__entryId);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResearchDroneAnalyticsEvent.NativeFieldInfoPtr__entryId), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005E26 RID: 24102
		// (get) Token: 0x060124C9 RID: 74953 RVA: 0x004983D4 File Offset: 0x004965D4
		// (set) Token: 0x060124CA RID: 74954 RVA: 0x0009BFDD File Offset: 0x0009A1DD
		public unsafe AnalyticsEventField<string> _dronePosition
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResearchDroneAnalyticsEvent.NativeFieldInfoPtr__dronePosition);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResearchDroneAnalyticsEvent.NativeFieldInfoPtr__dronePosition), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005E27 RID: 24103
		// (get) Token: 0x060124CB RID: 74955 RVA: 0x00498404 File Offset: 0x00496604
		// (set) Token: 0x060124CC RID: 74956 RVA: 0x0009BFFC File Offset: 0x0009A1FC
		public unsafe AnalyticsEventField<string> _entryType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResearchDroneAnalyticsEvent.NativeFieldInfoPtr__entryType);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResearchDroneAnalyticsEvent.NativeFieldInfoPtr__entryType), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005E28 RID: 24104
		// (get) Token: 0x060124CD RID: 74957 RVA: 0x00498434 File Offset: 0x00496634
		// (set) Token: 0x060124CE RID: 74958 RVA: 0x0009C01B File Offset: 0x0009A21B
		public unsafe SceneAnalyticsEventData _sceneAnalyticsEventData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResearchDroneAnalyticsEvent.NativeFieldInfoPtr__sceneAnalyticsEventData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SceneAnalyticsEventData>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResearchDroneAnalyticsEvent.NativeFieldInfoPtr__sceneAnalyticsEventData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400BE39 RID: 48697
		private static readonly IntPtr NativeFieldInfoPtr__entryId;

		// Token: 0x0400BE3A RID: 48698
		private static readonly IntPtr NativeFieldInfoPtr__dronePosition;

		// Token: 0x0400BE3B RID: 48699
		private static readonly IntPtr NativeFieldInfoPtr__entryType;

		// Token: 0x0400BE3C RID: 48700
		private static readonly IntPtr NativeFieldInfoPtr__sceneAnalyticsEventData;

		// Token: 0x0400BE3D RID: 48701
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_String_Vector3_0;

		// Token: 0x0400BE3E RID: 48702
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_String_Vector3_SceneAnalyticsEventData_0;

		// Token: 0x0400BE3F RID: 48703
		private static readonly IntPtr NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0;

		// Token: 0x0400BE40 RID: 48704
		private static readonly IntPtr NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0;

		// Token: 0x02001933 RID: 6451
		[ObfuscatedName("MonomiPark.SlimeRancher.Analytics.Event.ResearchDroneAnalyticsEvent+<>c")]
		[Serializable]
		public sealed class __c : Il2CppSystem.Object
		{
			// Token: 0x0601A1AC RID: 106924 RVA: 0x0060D774 File Offset: 0x0060B974
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<ResearchDroneAnalyticsEvent.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ResearchDroneAnalyticsEvent>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ResearchDroneAnalyticsEvent.__c>.NativeClassPtr);
				ResearchDroneAnalyticsEvent.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResearchDroneAnalyticsEvent.__c>.NativeClassPtr, "<>9");
				ResearchDroneAnalyticsEvent.__c.NativeFieldInfoPtr___9__7_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResearchDroneAnalyticsEvent.__c>.NativeClassPtr, "<>9__7_0");
				ResearchDroneAnalyticsEvent.__c.NativeFieldInfoPtr___9__7_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResearchDroneAnalyticsEvent.__c>.NativeClassPtr, "<>9__7_1");
				ResearchDroneAnalyticsEvent.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResearchDroneAnalyticsEvent.__c>.NativeClassPtr, 100699512);
				ResearchDroneAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__7_0_Internal_String_KeyValuePair_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResearchDroneAnalyticsEvent.__c>.NativeClassPtr, 100699513);
				ResearchDroneAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__7_1_Internal_Object_KeyValuePair_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResearchDroneAnalyticsEvent.__c>.NativeClassPtr, 100699514);
			}

			// Token: 0x0601A1AD RID: 106925 RVA: 0x0060D818 File Offset: 0x0060BA18
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ResearchDroneAnalyticsEvent.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResearchDroneAnalyticsEvent.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601A1AE RID: 106926 RVA: 0x0060D854 File Offset: 0x0060BA54
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 368973, XrefRangeEnd = 368974, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _GetBody_b__7_0(KeyValuePair<string, Il2CppSystem.Object> k)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(k));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResearchDroneAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__7_0_Internal_String_KeyValuePair_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x0601A1AF RID: 106927 RVA: 0x0060D8A4 File Offset: 0x0060BAA4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 368974, XrefRangeEnd = 368975, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Il2CppSystem.Object _GetBody_b__7_1(KeyValuePair<string, Il2CppSystem.Object> v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(v));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResearchDroneAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__7_1_Internal_Object_KeyValuePair_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppSystem.Object>(intPtr3) : null;
			}

			// Token: 0x0601A1B0 RID: 106928 RVA: 0x000D9C4A File Offset: 0x000D7E4A
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17008495 RID: 33941
			// (get) Token: 0x0601A1B1 RID: 106929 RVA: 0x0060D8FC File Offset: 0x0060BAFC
			// (set) Token: 0x0601A1B2 RID: 106930 RVA: 0x000D9C53 File Offset: 0x000D7E53
			public unsafe static ResearchDroneAnalyticsEvent.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ResearchDroneAnalyticsEvent.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ResearchDroneAnalyticsEvent.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ResearchDroneAnalyticsEvent.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17008496 RID: 33942
			// (get) Token: 0x0601A1B3 RID: 106931 RVA: 0x0060D924 File Offset: 0x0060BB24
			// (set) Token: 0x0601A1B4 RID: 106932 RVA: 0x000D9C65 File Offset: 0x000D7E65
			public unsafe static Func<KeyValuePair<string, Il2CppSystem.Object>, string> __9__7_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ResearchDroneAnalyticsEvent.__c.NativeFieldInfoPtr___9__7_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<string, Il2CppSystem.Object>, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ResearchDroneAnalyticsEvent.__c.NativeFieldInfoPtr___9__7_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17008497 RID: 33943
			// (get) Token: 0x0601A1B5 RID: 106933 RVA: 0x0060D94C File Offset: 0x0060BB4C
			// (set) Token: 0x0601A1B6 RID: 106934 RVA: 0x000D9C77 File Offset: 0x000D7E77
			public unsafe static Func<KeyValuePair<string, Il2CppSystem.Object>, Il2CppSystem.Object> __9__7_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ResearchDroneAnalyticsEvent.__c.NativeFieldInfoPtr___9__7_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<string, Il2CppSystem.Object>, Il2CppSystem.Object>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ResearchDroneAnalyticsEvent.__c.NativeFieldInfoPtr___9__7_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04010D4E RID: 68942
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04010D4F RID: 68943
			private static readonly IntPtr NativeFieldInfoPtr___9__7_0;

			// Token: 0x04010D50 RID: 68944
			private static readonly IntPtr NativeFieldInfoPtr___9__7_1;

			// Token: 0x04010D51 RID: 68945
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04010D52 RID: 68946
			private static readonly IntPtr NativeMethodInfoPtr__GetBody_b__7_0_Internal_String_KeyValuePair_2_String_Object_0;

			// Token: 0x04010D53 RID: 68947
			private static readonly IntPtr NativeMethodInfoPtr__GetBody_b__7_1_Internal_Object_KeyValuePair_2_String_Object_0;
		}
	}
}
