using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.Pedia;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.Analytics.Event
{
	// Token: 0x02000DE8 RID: 3560
	public class PediaUnlockedAnalyticsEvent : Il2CppSystem.Object
	{
		// Token: 0x060123A1 RID: 74657 RVA: 0x0049452C File Offset: 0x0049272C
		// Note: this type is marked as 'beforefieldinit'.
		static PediaUnlockedAnalyticsEvent()
		{
			Il2CppClassPointerStore<PediaUnlockedAnalyticsEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Analytics.Event", "PediaUnlockedAnalyticsEvent");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PediaUnlockedAnalyticsEvent>.NativeClassPtr);
			PediaUnlockedAnalyticsEvent.NativeFieldInfoPtr__pediaEntry = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PediaUnlockedAnalyticsEvent>.NativeClassPtr, "_pediaEntry");
			PediaUnlockedAnalyticsEvent.NativeFieldInfoPtr__playerPosition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PediaUnlockedAnalyticsEvent>.NativeClassPtr, "_playerPosition");
			PediaUnlockedAnalyticsEvent.NativeFieldInfoPtr__sceneAnalyticsEventData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PediaUnlockedAnalyticsEvent>.NativeClassPtr, "_sceneAnalyticsEventData");
			PediaUnlockedAnalyticsEvent.NativeFieldInfoPtr__playerLocationAnalyticsEventData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PediaUnlockedAnalyticsEvent>.NativeClassPtr, "_playerLocationAnalyticsEventData");
			PediaUnlockedAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_PediaEntry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PediaUnlockedAnalyticsEvent>.NativeClassPtr, 100699361);
			PediaUnlockedAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_PediaEntry_Vector3_SceneAnalyticsEventData_PlayerLocationAnalyticsEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PediaUnlockedAnalyticsEvent>.NativeClassPtr, 100699362);
			PediaUnlockedAnalyticsEvent.NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PediaUnlockedAnalyticsEvent>.NativeClassPtr, 100699363);
			PediaUnlockedAnalyticsEvent.NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PediaUnlockedAnalyticsEvent>.NativeClassPtr, 100699364);
		}

		// Token: 0x060123A2 RID: 74658 RVA: 0x004945FC File Offset: 0x004927FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 366886, XrefRangeEnd = 366921, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PediaUnlockedAnalyticsEvent(PediaEntry pediaEntry) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PediaUnlockedAnalyticsEvent>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(pediaEntry);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PediaUnlockedAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_PediaEntry_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060123A3 RID: 74659 RVA: 0x00494648 File Offset: 0x00492848
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 366921, XrefRangeEnd = 366946, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PediaUnlockedAnalyticsEvent(PediaEntry pediaEntry, Vector3 playerPosition, SceneAnalyticsEventData sceneAnalyticsEventData, PlayerLocationAnalyticsEventData playerLocationAnalyticsEventData) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PediaUnlockedAnalyticsEvent>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(pediaEntry);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref playerPosition;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sceneAnalyticsEventData);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(playerLocationAnalyticsEventData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PediaUnlockedAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_PediaEntry_Vector3_SceneAnalyticsEventData_PlayerLocationAnalyticsEventData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060123A4 RID: 74660 RVA: 0x004946C8 File Offset: 0x004928C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 366946, XrefRangeEnd = 366948, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual string GetName()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PediaUnlockedAnalyticsEvent.NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060123A5 RID: 74661 RVA: 0x00494700 File Offset: 0x00492900
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 366948, XrefRangeEnd = 367001, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Dictionary<string, Il2CppSystem.Object> GetBody()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PediaUnlockedAnalyticsEvent.NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Dictionary<string, Il2CppSystem.Object>>(intPtr3) : null;
		}

		// Token: 0x060123A6 RID: 74662 RVA: 0x0009B5DE File Offset: 0x000997DE
		public PediaUnlockedAnalyticsEvent(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17005DDB RID: 24027
		// (get) Token: 0x060123A7 RID: 74663 RVA: 0x00494740 File Offset: 0x00492940
		// (set) Token: 0x060123A8 RID: 74664 RVA: 0x0009B5E7 File Offset: 0x000997E7
		public unsafe AnalyticsEventField<string> _pediaEntry
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PediaUnlockedAnalyticsEvent.NativeFieldInfoPtr__pediaEntry);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PediaUnlockedAnalyticsEvent.NativeFieldInfoPtr__pediaEntry), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005DDC RID: 24028
		// (get) Token: 0x060123A9 RID: 74665 RVA: 0x00494770 File Offset: 0x00492970
		// (set) Token: 0x060123AA RID: 74666 RVA: 0x0009B606 File Offset: 0x00099806
		public unsafe AnalyticsEventField<string> _playerPosition
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PediaUnlockedAnalyticsEvent.NativeFieldInfoPtr__playerPosition);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PediaUnlockedAnalyticsEvent.NativeFieldInfoPtr__playerPosition), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005DDD RID: 24029
		// (get) Token: 0x060123AB RID: 74667 RVA: 0x004947A0 File Offset: 0x004929A0
		// (set) Token: 0x060123AC RID: 74668 RVA: 0x0009B625 File Offset: 0x00099825
		public unsafe SceneAnalyticsEventData _sceneAnalyticsEventData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PediaUnlockedAnalyticsEvent.NativeFieldInfoPtr__sceneAnalyticsEventData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SceneAnalyticsEventData>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PediaUnlockedAnalyticsEvent.NativeFieldInfoPtr__sceneAnalyticsEventData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005DDE RID: 24030
		// (get) Token: 0x060123AD RID: 74669 RVA: 0x004947D0 File Offset: 0x004929D0
		// (set) Token: 0x060123AE RID: 74670 RVA: 0x0009B644 File Offset: 0x00099844
		public unsafe PlayerLocationAnalyticsEventData _playerLocationAnalyticsEventData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PediaUnlockedAnalyticsEvent.NativeFieldInfoPtr__playerLocationAnalyticsEventData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PlayerLocationAnalyticsEventData>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PediaUnlockedAnalyticsEvent.NativeFieldInfoPtr__playerLocationAnalyticsEventData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400BD95 RID: 48533
		private static readonly IntPtr NativeFieldInfoPtr__pediaEntry;

		// Token: 0x0400BD96 RID: 48534
		private static readonly IntPtr NativeFieldInfoPtr__playerPosition;

		// Token: 0x0400BD97 RID: 48535
		private static readonly IntPtr NativeFieldInfoPtr__sceneAnalyticsEventData;

		// Token: 0x0400BD98 RID: 48536
		private static readonly IntPtr NativeFieldInfoPtr__playerLocationAnalyticsEventData;

		// Token: 0x0400BD99 RID: 48537
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_PediaEntry_0;

		// Token: 0x0400BD9A RID: 48538
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_PediaEntry_Vector3_SceneAnalyticsEventData_PlayerLocationAnalyticsEventData_0;

		// Token: 0x0400BD9B RID: 48539
		private static readonly IntPtr NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0;

		// Token: 0x0400BD9C RID: 48540
		private static readonly IntPtr NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0;

		// Token: 0x02001925 RID: 6437
		[ObfuscatedName("MonomiPark.SlimeRancher.Analytics.Event.PediaUnlockedAnalyticsEvent+<>c")]
		[Serializable]
		public sealed class __c : Il2CppSystem.Object
		{
			// Token: 0x0601A112 RID: 106770 RVA: 0x0060BB74 File Offset: 0x00609D74
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<PediaUnlockedAnalyticsEvent.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<PediaUnlockedAnalyticsEvent>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PediaUnlockedAnalyticsEvent.__c>.NativeClassPtr);
				PediaUnlockedAnalyticsEvent.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PediaUnlockedAnalyticsEvent.__c>.NativeClassPtr, "<>9");
				PediaUnlockedAnalyticsEvent.__c.NativeFieldInfoPtr___9__7_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PediaUnlockedAnalyticsEvent.__c>.NativeClassPtr, "<>9__7_0");
				PediaUnlockedAnalyticsEvent.__c.NativeFieldInfoPtr___9__7_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PediaUnlockedAnalyticsEvent.__c>.NativeClassPtr, "<>9__7_1");
				PediaUnlockedAnalyticsEvent.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PediaUnlockedAnalyticsEvent.__c>.NativeClassPtr, 100699366);
				PediaUnlockedAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__7_0_Internal_String_KeyValuePair_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PediaUnlockedAnalyticsEvent.__c>.NativeClassPtr, 100699367);
				PediaUnlockedAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__7_1_Internal_Object_KeyValuePair_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PediaUnlockedAnalyticsEvent.__c>.NativeClassPtr, 100699368);
			}

			// Token: 0x0601A113 RID: 106771 RVA: 0x0060BC18 File Offset: 0x00609E18
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PediaUnlockedAnalyticsEvent.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PediaUnlockedAnalyticsEvent.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601A114 RID: 106772 RVA: 0x0060BC54 File Offset: 0x00609E54
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 366884, XrefRangeEnd = 366885, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _GetBody_b__7_0(KeyValuePair<string, Il2CppSystem.Object> k)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(k));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PediaUnlockedAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__7_0_Internal_String_KeyValuePair_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x0601A115 RID: 106773 RVA: 0x0060BCA4 File Offset: 0x00609EA4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 366885, XrefRangeEnd = 366886, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Il2CppSystem.Object _GetBody_b__7_1(KeyValuePair<string, Il2CppSystem.Object> v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(v));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PediaUnlockedAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__7_1_Internal_Object_KeyValuePair_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppSystem.Object>(intPtr3) : null;
			}

			// Token: 0x0601A116 RID: 106774 RVA: 0x000D98D8 File Offset: 0x000D7AD8
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x1700846B RID: 33899
			// (get) Token: 0x0601A117 RID: 106775 RVA: 0x0060BCFC File Offset: 0x00609EFC
			// (set) Token: 0x0601A118 RID: 106776 RVA: 0x000D98E1 File Offset: 0x000D7AE1
			public unsafe static PediaUnlockedAnalyticsEvent.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PediaUnlockedAnalyticsEvent.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<PediaUnlockedAnalyticsEvent.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PediaUnlockedAnalyticsEvent.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700846C RID: 33900
			// (get) Token: 0x0601A119 RID: 106777 RVA: 0x0060BD24 File Offset: 0x00609F24
			// (set) Token: 0x0601A11A RID: 106778 RVA: 0x000D98F3 File Offset: 0x000D7AF3
			public unsafe static Func<KeyValuePair<string, Il2CppSystem.Object>, string> __9__7_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PediaUnlockedAnalyticsEvent.__c.NativeFieldInfoPtr___9__7_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<string, Il2CppSystem.Object>, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PediaUnlockedAnalyticsEvent.__c.NativeFieldInfoPtr___9__7_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700846D RID: 33901
			// (get) Token: 0x0601A11B RID: 106779 RVA: 0x0060BD4C File Offset: 0x00609F4C
			// (set) Token: 0x0601A11C RID: 106780 RVA: 0x000D9905 File Offset: 0x000D7B05
			public unsafe static Func<KeyValuePair<string, Il2CppSystem.Object>, Il2CppSystem.Object> __9__7_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PediaUnlockedAnalyticsEvent.__c.NativeFieldInfoPtr___9__7_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<string, Il2CppSystem.Object>, Il2CppSystem.Object>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PediaUnlockedAnalyticsEvent.__c.NativeFieldInfoPtr___9__7_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04010CFA RID: 68858
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04010CFB RID: 68859
			private static readonly IntPtr NativeFieldInfoPtr___9__7_0;

			// Token: 0x04010CFC RID: 68860
			private static readonly IntPtr NativeFieldInfoPtr___9__7_1;

			// Token: 0x04010CFD RID: 68861
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04010CFE RID: 68862
			private static readonly IntPtr NativeMethodInfoPtr__GetBody_b__7_0_Internal_String_KeyValuePair_2_String_Object_0;

			// Token: 0x04010CFF RID: 68863
			private static readonly IntPtr NativeMethodInfoPtr__GetBody_b__7_1_Internal_Object_KeyValuePair_2_String_Object_0;
		}
	}
}
