using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.Analytics;
using Il2CppMonomiPark.SlimeRancher.Analytics.Event;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeExplorer.Analytics.Event
{
	// Token: 0x02000347 RID: 839
	public class DroneExplorerProgramAnalyticsEvent : Il2CppSystem.Object
	{
		// Token: 0x06004993 RID: 18835 RVA: 0x001CCE64 File Offset: 0x001CB064
		// Note: this type is marked as 'beforefieldinit'.
		static DroneExplorerProgramAnalyticsEvent()
		{
			Il2CppClassPointerStore<DroneExplorerProgramAnalyticsEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeExplorer.Analytics.Event", "DroneExplorerProgramAnalyticsEvent");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DroneExplorerProgramAnalyticsEvent>.NativeClassPtr);
			DroneExplorerProgramAnalyticsEvent.NativeFieldInfoPtr__stationPosition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneExplorerProgramAnalyticsEvent>.NativeClassPtr, "_stationPosition");
			DroneExplorerProgramAnalyticsEvent.NativeFieldInfoPtr__target = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneExplorerProgramAnalyticsEvent>.NativeClassPtr, "_target");
			DroneExplorerProgramAnalyticsEvent.NativeFieldInfoPtr__sceneAnalyticsEventData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneExplorerProgramAnalyticsEvent>.NativeClassPtr, "_sceneAnalyticsEventData");
			DroneExplorerProgramAnalyticsEvent.NativeFieldInfoPtr__playerLocationAnalyticsEventData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneExplorerProgramAnalyticsEvent>.NativeClassPtr, "_playerLocationAnalyticsEventData");
			DroneExplorerProgramAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_String_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneExplorerProgramAnalyticsEvent>.NativeClassPtr, 100673679);
			DroneExplorerProgramAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_String_Vector3_SceneAnalyticsEventData_PlayerLocationAnalyticsEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneExplorerProgramAnalyticsEvent>.NativeClassPtr, 100673680);
			DroneExplorerProgramAnalyticsEvent.NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneExplorerProgramAnalyticsEvent>.NativeClassPtr, 100673681);
			DroneExplorerProgramAnalyticsEvent.NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneExplorerProgramAnalyticsEvent>.NativeClassPtr, 100673682);
		}

		// Token: 0x06004994 RID: 18836 RVA: 0x001CCF34 File Offset: 0x001CB134
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 120857, RefRangeEnd = 120858, XrefRangeStart = 120828, XrefRangeEnd = 120857, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DroneExplorerProgramAnalyticsEvent(string target, Vector3 stationPosition) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneExplorerProgramAnalyticsEvent>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(target);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref stationPosition;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneExplorerProgramAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_String_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004995 RID: 18837 RVA: 0x001CCF90 File Offset: 0x001CB190
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 120858, XrefRangeEnd = 120882, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DroneExplorerProgramAnalyticsEvent(string target, Vector3 stationPosition, SceneAnalyticsEventData sceneAnalyticsEventData, PlayerLocationAnalyticsEventData playerLocationAnalyticsEventData) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneExplorerProgramAnalyticsEvent>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(target);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref stationPosition;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sceneAnalyticsEventData);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(playerLocationAnalyticsEventData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneExplorerProgramAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_String_Vector3_SceneAnalyticsEventData_PlayerLocationAnalyticsEventData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004996 RID: 18838 RVA: 0x001CD010 File Offset: 0x001CB210
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 120882, XrefRangeEnd = 120884, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual string GetName()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneExplorerProgramAnalyticsEvent.NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06004997 RID: 18839 RVA: 0x001CD048 File Offset: 0x001CB248
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 120884, XrefRangeEnd = 120937, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Dictionary<string, Il2CppSystem.Object> GetBody()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneExplorerProgramAnalyticsEvent.NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Dictionary<string, Il2CppSystem.Object>>(intPtr3) : null;
		}

		// Token: 0x06004998 RID: 18840 RVA: 0x000273B1 File Offset: 0x000255B1
		public DroneExplorerProgramAnalyticsEvent(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x1700176E RID: 5998
		// (get) Token: 0x06004999 RID: 18841 RVA: 0x001CD088 File Offset: 0x001CB288
		// (set) Token: 0x0600499A RID: 18842 RVA: 0x000273BA File Offset: 0x000255BA
		public unsafe AnalyticsEventField<string> _stationPosition
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneExplorerProgramAnalyticsEvent.NativeFieldInfoPtr__stationPosition);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneExplorerProgramAnalyticsEvent.NativeFieldInfoPtr__stationPosition), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700176F RID: 5999
		// (get) Token: 0x0600499B RID: 18843 RVA: 0x001CD0B8 File Offset: 0x001CB2B8
		// (set) Token: 0x0600499C RID: 18844 RVA: 0x000273D9 File Offset: 0x000255D9
		public unsafe AnalyticsEventField<string> _target
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneExplorerProgramAnalyticsEvent.NativeFieldInfoPtr__target);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneExplorerProgramAnalyticsEvent.NativeFieldInfoPtr__target), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001770 RID: 6000
		// (get) Token: 0x0600499D RID: 18845 RVA: 0x001CD0E8 File Offset: 0x001CB2E8
		// (set) Token: 0x0600499E RID: 18846 RVA: 0x000273F8 File Offset: 0x000255F8
		public unsafe SceneAnalyticsEventData _sceneAnalyticsEventData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneExplorerProgramAnalyticsEvent.NativeFieldInfoPtr__sceneAnalyticsEventData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SceneAnalyticsEventData>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneExplorerProgramAnalyticsEvent.NativeFieldInfoPtr__sceneAnalyticsEventData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001771 RID: 6001
		// (get) Token: 0x0600499F RID: 18847 RVA: 0x001CD118 File Offset: 0x001CB318
		// (set) Token: 0x060049A0 RID: 18848 RVA: 0x00027417 File Offset: 0x00025617
		public unsafe PlayerLocationAnalyticsEventData _playerLocationAnalyticsEventData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneExplorerProgramAnalyticsEvent.NativeFieldInfoPtr__playerLocationAnalyticsEventData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PlayerLocationAnalyticsEventData>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneExplorerProgramAnalyticsEvent.NativeFieldInfoPtr__playerLocationAnalyticsEventData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400313B RID: 12603
		private static readonly IntPtr NativeFieldInfoPtr__stationPosition;

		// Token: 0x0400313C RID: 12604
		private static readonly IntPtr NativeFieldInfoPtr__target;

		// Token: 0x0400313D RID: 12605
		private static readonly IntPtr NativeFieldInfoPtr__sceneAnalyticsEventData;

		// Token: 0x0400313E RID: 12606
		private static readonly IntPtr NativeFieldInfoPtr__playerLocationAnalyticsEventData;

		// Token: 0x0400313F RID: 12607
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_Vector3_0;

		// Token: 0x04003140 RID: 12608
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_Vector3_SceneAnalyticsEventData_PlayerLocationAnalyticsEventData_0;

		// Token: 0x04003141 RID: 12609
		private static readonly IntPtr NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0;

		// Token: 0x04003142 RID: 12610
		private static readonly IntPtr NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0;

		// Token: 0x020012FA RID: 4858
		[ObfuscatedName("MonomiPark.SlimeExplorer.Analytics.Event.DroneExplorerProgramAnalyticsEvent+<>c")]
		[Serializable]
		public sealed class __c : Il2CppSystem.Object
		{
			// Token: 0x06016160 RID: 90464 RVA: 0x0054C2F0 File Offset: 0x0054A4F0
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<DroneExplorerProgramAnalyticsEvent.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DroneExplorerProgramAnalyticsEvent>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DroneExplorerProgramAnalyticsEvent.__c>.NativeClassPtr);
				DroneExplorerProgramAnalyticsEvent.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneExplorerProgramAnalyticsEvent.__c>.NativeClassPtr, "<>9");
				DroneExplorerProgramAnalyticsEvent.__c.NativeFieldInfoPtr___9__7_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneExplorerProgramAnalyticsEvent.__c>.NativeClassPtr, "<>9__7_0");
				DroneExplorerProgramAnalyticsEvent.__c.NativeFieldInfoPtr___9__7_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneExplorerProgramAnalyticsEvent.__c>.NativeClassPtr, "<>9__7_1");
				DroneExplorerProgramAnalyticsEvent.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneExplorerProgramAnalyticsEvent.__c>.NativeClassPtr, 100673684);
				DroneExplorerProgramAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__7_0_Internal_String_KeyValuePair_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneExplorerProgramAnalyticsEvent.__c>.NativeClassPtr, 100673685);
				DroneExplorerProgramAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__7_1_Internal_Object_KeyValuePair_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneExplorerProgramAnalyticsEvent.__c>.NativeClassPtr, 100673686);
			}

			// Token: 0x06016161 RID: 90465 RVA: 0x0054C394 File Offset: 0x0054A594
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneExplorerProgramAnalyticsEvent.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneExplorerProgramAnalyticsEvent.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06016162 RID: 90466 RVA: 0x0054C3D0 File Offset: 0x0054A5D0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 120826, XrefRangeEnd = 120827, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _GetBody_b__7_0(KeyValuePair<string, Il2CppSystem.Object> k)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(k));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneExplorerProgramAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__7_0_Internal_String_KeyValuePair_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x06016163 RID: 90467 RVA: 0x0054C420 File Offset: 0x0054A620
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 120827, XrefRangeEnd = 120828, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Il2CppSystem.Object _GetBody_b__7_1(KeyValuePair<string, Il2CppSystem.Object> v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(v));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneExplorerProgramAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__7_1_Internal_Object_KeyValuePair_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppSystem.Object>(intPtr3) : null;
			}

			// Token: 0x06016164 RID: 90468 RVA: 0x000BBCB6 File Offset: 0x000B9EB6
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x170072B9 RID: 29369
			// (get) Token: 0x06016165 RID: 90469 RVA: 0x0054C478 File Offset: 0x0054A678
			// (set) Token: 0x06016166 RID: 90470 RVA: 0x000BBCBF File Offset: 0x000B9EBF
			public unsafe static DroneExplorerProgramAnalyticsEvent.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(DroneExplorerProgramAnalyticsEvent.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<DroneExplorerProgramAnalyticsEvent.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DroneExplorerProgramAnalyticsEvent.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170072BA RID: 29370
			// (get) Token: 0x06016167 RID: 90471 RVA: 0x0054C4A0 File Offset: 0x0054A6A0
			// (set) Token: 0x06016168 RID: 90472 RVA: 0x000BBCD1 File Offset: 0x000B9ED1
			public unsafe static Func<KeyValuePair<string, Il2CppSystem.Object>, string> __9__7_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(DroneExplorerProgramAnalyticsEvent.__c.NativeFieldInfoPtr___9__7_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<string, Il2CppSystem.Object>, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DroneExplorerProgramAnalyticsEvent.__c.NativeFieldInfoPtr___9__7_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170072BB RID: 29371
			// (get) Token: 0x06016169 RID: 90473 RVA: 0x0054C4C8 File Offset: 0x0054A6C8
			// (set) Token: 0x0601616A RID: 90474 RVA: 0x000BBCE3 File Offset: 0x000B9EE3
			public unsafe static Func<KeyValuePair<string, Il2CppSystem.Object>, Il2CppSystem.Object> __9__7_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(DroneExplorerProgramAnalyticsEvent.__c.NativeFieldInfoPtr___9__7_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<string, Il2CppSystem.Object>, Il2CppSystem.Object>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DroneExplorerProgramAnalyticsEvent.__c.NativeFieldInfoPtr___9__7_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400E615 RID: 58901
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x0400E616 RID: 58902
			private static readonly IntPtr NativeFieldInfoPtr___9__7_0;

			// Token: 0x0400E617 RID: 58903
			private static readonly IntPtr NativeFieldInfoPtr___9__7_1;

			// Token: 0x0400E618 RID: 58904
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400E619 RID: 58905
			private static readonly IntPtr NativeMethodInfoPtr__GetBody_b__7_0_Internal_String_KeyValuePair_2_String_Object_0;

			// Token: 0x0400E61A RID: 58906
			private static readonly IntPtr NativeMethodInfoPtr__GetBody_b__7_1_Internal_Object_KeyValuePair_2_String_Object_0;
		}
	}
}
