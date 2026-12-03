using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.Analytics.Event
{
	// Token: 0x02000DFA RID: 3578
	public class PodOpenedAnalyticsEvent : Il2CppSystem.Object
	{
		// Token: 0x06012461 RID: 74849 RVA: 0x00496D7C File Offset: 0x00494F7C
		// Note: this type is marked as 'beforefieldinit'.
		static PodOpenedAnalyticsEvent()
		{
			Il2CppClassPointerStore<PodOpenedAnalyticsEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Analytics.Event", "PodOpenedAnalyticsEvent");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PodOpenedAnalyticsEvent>.NativeClassPtr);
			PodOpenedAnalyticsEvent.NativeFieldInfoPtr__id = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PodOpenedAnalyticsEvent>.NativeClassPtr, "_id");
			PodOpenedAnalyticsEvent.NativeFieldInfoPtr__podPosition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PodOpenedAnalyticsEvent>.NativeClassPtr, "_podPosition");
			PodOpenedAnalyticsEvent.NativeFieldInfoPtr__sceneAnalyticsEventData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PodOpenedAnalyticsEvent>.NativeClassPtr, "_sceneAnalyticsEventData");
			PodOpenedAnalyticsEvent.NativeFieldInfoPtr__playerLocationAnalyticsEventData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PodOpenedAnalyticsEvent>.NativeClassPtr, "_playerLocationAnalyticsEventData");
			PodOpenedAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_String_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PodOpenedAnalyticsEvent>.NativeClassPtr, 100699463);
			PodOpenedAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_String_Vector3_SceneAnalyticsEventData_PlayerLocationAnalyticsEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PodOpenedAnalyticsEvent>.NativeClassPtr, 100699464);
			PodOpenedAnalyticsEvent.NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PodOpenedAnalyticsEvent>.NativeClassPtr, 100699465);
			PodOpenedAnalyticsEvent.NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PodOpenedAnalyticsEvent>.NativeClassPtr, 100699466);
		}

		// Token: 0x06012462 RID: 74850 RVA: 0x00496E4C File Offset: 0x0049504C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 368286, RefRangeEnd = 368287, XrefRangeStart = 368257, XrefRangeEnd = 368286, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PodOpenedAnalyticsEvent(string podId, Vector3 podPosition) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PodOpenedAnalyticsEvent>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(podId);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref podPosition;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PodOpenedAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_String_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06012463 RID: 74851 RVA: 0x00496EA8 File Offset: 0x004950A8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 368287, XrefRangeEnd = 368311, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PodOpenedAnalyticsEvent(string podId, Vector3 podPosition, SceneAnalyticsEventData sceneAnalyticsEventData, PlayerLocationAnalyticsEventData playerLocationAnalyticsEventData) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PodOpenedAnalyticsEvent>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(podId);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref podPosition;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sceneAnalyticsEventData);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(playerLocationAnalyticsEventData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PodOpenedAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_String_Vector3_SceneAnalyticsEventData_PlayerLocationAnalyticsEventData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06012464 RID: 74852 RVA: 0x00496F28 File Offset: 0x00495128
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 368311, XrefRangeEnd = 368313, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual string GetName()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PodOpenedAnalyticsEvent.NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06012465 RID: 74853 RVA: 0x00496F60 File Offset: 0x00495160
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 368313, XrefRangeEnd = 368366, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Dictionary<string, Il2CppSystem.Object> GetBody()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PodOpenedAnalyticsEvent.NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Dictionary<string, Il2CppSystem.Object>>(intPtr3) : null;
		}

		// Token: 0x06012466 RID: 74854 RVA: 0x0009BC31 File Offset: 0x00099E31
		public PodOpenedAnalyticsEvent(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17005E0A RID: 24074
		// (get) Token: 0x06012467 RID: 74855 RVA: 0x00496FA0 File Offset: 0x004951A0
		// (set) Token: 0x06012468 RID: 74856 RVA: 0x0009BC3A File Offset: 0x00099E3A
		public unsafe AnalyticsEventField<string> _id
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PodOpenedAnalyticsEvent.NativeFieldInfoPtr__id);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PodOpenedAnalyticsEvent.NativeFieldInfoPtr__id), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005E0B RID: 24075
		// (get) Token: 0x06012469 RID: 74857 RVA: 0x00496FD0 File Offset: 0x004951D0
		// (set) Token: 0x0601246A RID: 74858 RVA: 0x0009BC59 File Offset: 0x00099E59
		public unsafe AnalyticsEventField<string> _podPosition
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PodOpenedAnalyticsEvent.NativeFieldInfoPtr__podPosition);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PodOpenedAnalyticsEvent.NativeFieldInfoPtr__podPosition), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005E0C RID: 24076
		// (get) Token: 0x0601246B RID: 74859 RVA: 0x00497000 File Offset: 0x00495200
		// (set) Token: 0x0601246C RID: 74860 RVA: 0x0009BC78 File Offset: 0x00099E78
		public unsafe SceneAnalyticsEventData _sceneAnalyticsEventData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PodOpenedAnalyticsEvent.NativeFieldInfoPtr__sceneAnalyticsEventData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SceneAnalyticsEventData>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PodOpenedAnalyticsEvent.NativeFieldInfoPtr__sceneAnalyticsEventData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005E0D RID: 24077
		// (get) Token: 0x0601246D RID: 74861 RVA: 0x00497030 File Offset: 0x00495230
		// (set) Token: 0x0601246E RID: 74862 RVA: 0x0009BC97 File Offset: 0x00099E97
		public unsafe PlayerLocationAnalyticsEventData _playerLocationAnalyticsEventData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PodOpenedAnalyticsEvent.NativeFieldInfoPtr__playerLocationAnalyticsEventData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PlayerLocationAnalyticsEventData>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PodOpenedAnalyticsEvent.NativeFieldInfoPtr__playerLocationAnalyticsEventData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400BE02 RID: 48642
		private static readonly IntPtr NativeFieldInfoPtr__id;

		// Token: 0x0400BE03 RID: 48643
		private static readonly IntPtr NativeFieldInfoPtr__podPosition;

		// Token: 0x0400BE04 RID: 48644
		private static readonly IntPtr NativeFieldInfoPtr__sceneAnalyticsEventData;

		// Token: 0x0400BE05 RID: 48645
		private static readonly IntPtr NativeFieldInfoPtr__playerLocationAnalyticsEventData;

		// Token: 0x0400BE06 RID: 48646
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_Vector3_0;

		// Token: 0x0400BE07 RID: 48647
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_Vector3_SceneAnalyticsEventData_PlayerLocationAnalyticsEventData_0;

		// Token: 0x0400BE08 RID: 48648
		private static readonly IntPtr NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0;

		// Token: 0x0400BE09 RID: 48649
		private static readonly IntPtr NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0;

		// Token: 0x0200192F RID: 6447
		[ObfuscatedName("MonomiPark.SlimeRancher.Analytics.Event.PodOpenedAnalyticsEvent+<>c")]
		[Serializable]
		public sealed class __c : Il2CppSystem.Object
		{
			// Token: 0x0601A180 RID: 106880 RVA: 0x0060CF74 File Offset: 0x0060B174
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<PodOpenedAnalyticsEvent.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<PodOpenedAnalyticsEvent>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PodOpenedAnalyticsEvent.__c>.NativeClassPtr);
				PodOpenedAnalyticsEvent.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PodOpenedAnalyticsEvent.__c>.NativeClassPtr, "<>9");
				PodOpenedAnalyticsEvent.__c.NativeFieldInfoPtr___9__7_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PodOpenedAnalyticsEvent.__c>.NativeClassPtr, "<>9__7_0");
				PodOpenedAnalyticsEvent.__c.NativeFieldInfoPtr___9__7_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PodOpenedAnalyticsEvent.__c>.NativeClassPtr, "<>9__7_1");
				PodOpenedAnalyticsEvent.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PodOpenedAnalyticsEvent.__c>.NativeClassPtr, 100699468);
				PodOpenedAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__7_0_Internal_String_KeyValuePair_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PodOpenedAnalyticsEvent.__c>.NativeClassPtr, 100699469);
				PodOpenedAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__7_1_Internal_Object_KeyValuePair_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PodOpenedAnalyticsEvent.__c>.NativeClassPtr, 100699470);
			}

			// Token: 0x0601A181 RID: 106881 RVA: 0x0060D018 File Offset: 0x0060B218
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PodOpenedAnalyticsEvent.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PodOpenedAnalyticsEvent.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601A182 RID: 106882 RVA: 0x0060D054 File Offset: 0x0060B254
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 368255, XrefRangeEnd = 368256, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _GetBody_b__7_0(KeyValuePair<string, Il2CppSystem.Object> k)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(k));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PodOpenedAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__7_0_Internal_String_KeyValuePair_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x0601A183 RID: 106883 RVA: 0x0060D0A4 File Offset: 0x0060B2A4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 368256, XrefRangeEnd = 368257, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Il2CppSystem.Object _GetBody_b__7_1(KeyValuePair<string, Il2CppSystem.Object> v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(v));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PodOpenedAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__7_1_Internal_Object_KeyValuePair_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppSystem.Object>(intPtr3) : null;
			}

			// Token: 0x0601A184 RID: 106884 RVA: 0x000D9B4E File Offset: 0x000D7D4E
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17008489 RID: 33929
			// (get) Token: 0x0601A185 RID: 106885 RVA: 0x0060D0FC File Offset: 0x0060B2FC
			// (set) Token: 0x0601A186 RID: 106886 RVA: 0x000D9B57 File Offset: 0x000D7D57
			public unsafe static PodOpenedAnalyticsEvent.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PodOpenedAnalyticsEvent.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<PodOpenedAnalyticsEvent.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PodOpenedAnalyticsEvent.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700848A RID: 33930
			// (get) Token: 0x0601A187 RID: 106887 RVA: 0x0060D124 File Offset: 0x0060B324
			// (set) Token: 0x0601A188 RID: 106888 RVA: 0x000D9B69 File Offset: 0x000D7D69
			public unsafe static Func<KeyValuePair<string, Il2CppSystem.Object>, string> __9__7_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PodOpenedAnalyticsEvent.__c.NativeFieldInfoPtr___9__7_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<string, Il2CppSystem.Object>, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PodOpenedAnalyticsEvent.__c.NativeFieldInfoPtr___9__7_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700848B RID: 33931
			// (get) Token: 0x0601A189 RID: 106889 RVA: 0x0060D14C File Offset: 0x0060B34C
			// (set) Token: 0x0601A18A RID: 106890 RVA: 0x000D9B7B File Offset: 0x000D7D7B
			public unsafe static Func<KeyValuePair<string, Il2CppSystem.Object>, Il2CppSystem.Object> __9__7_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PodOpenedAnalyticsEvent.__c.NativeFieldInfoPtr___9__7_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<string, Il2CppSystem.Object>, Il2CppSystem.Object>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PodOpenedAnalyticsEvent.__c.NativeFieldInfoPtr___9__7_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04010D36 RID: 68918
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04010D37 RID: 68919
			private static readonly IntPtr NativeFieldInfoPtr___9__7_0;

			// Token: 0x04010D38 RID: 68920
			private static readonly IntPtr NativeFieldInfoPtr___9__7_1;

			// Token: 0x04010D39 RID: 68921
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04010D3A RID: 68922
			private static readonly IntPtr NativeMethodInfoPtr__GetBody_b__7_0_Internal_String_KeyValuePair_2_String_Object_0;

			// Token: 0x04010D3B RID: 68923
			private static readonly IntPtr NativeMethodInfoPtr__GetBody_b__7_1_Internal_Object_KeyValuePair_2_String_Object_0;
		}
	}
}
