using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.Analytics.Event
{
	// Token: 0x02000DD4 RID: 3540
	public class DroneRancherProgramAnalyticsEvent : Il2CppSystem.Object
	{
		// Token: 0x06012294 RID: 74388 RVA: 0x00490D2C File Offset: 0x0048EF2C
		// Note: this type is marked as 'beforefieldinit'.
		static DroneRancherProgramAnalyticsEvent()
		{
			Il2CppClassPointerStore<DroneRancherProgramAnalyticsEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Analytics.Event", "DroneRancherProgramAnalyticsEvent");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DroneRancherProgramAnalyticsEvent>.NativeClassPtr);
			DroneRancherProgramAnalyticsEvent.NativeFieldInfoPtr__stationPosition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneRancherProgramAnalyticsEvent>.NativeClassPtr, "_stationPosition");
			DroneRancherProgramAnalyticsEvent.NativeFieldInfoPtr__target = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneRancherProgramAnalyticsEvent>.NativeClassPtr, "_target");
			DroneRancherProgramAnalyticsEvent.NativeFieldInfoPtr__source = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneRancherProgramAnalyticsEvent>.NativeClassPtr, "_source");
			DroneRancherProgramAnalyticsEvent.NativeFieldInfoPtr__sink = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneRancherProgramAnalyticsEvent>.NativeClassPtr, "_sink");
			DroneRancherProgramAnalyticsEvent.NativeFieldInfoPtr__sceneAnalyticsEventData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneRancherProgramAnalyticsEvent>.NativeClassPtr, "_sceneAnalyticsEventData");
			DroneRancherProgramAnalyticsEvent.NativeFieldInfoPtr__playerLocationAnalyticsEventData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneRancherProgramAnalyticsEvent>.NativeClassPtr, "_playerLocationAnalyticsEventData");
			DroneRancherProgramAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_String_String_String_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneRancherProgramAnalyticsEvent>.NativeClassPtr, 100699217);
			DroneRancherProgramAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_String_String_String_Vector3_SceneAnalyticsEventData_PlayerLocationAnalyticsEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneRancherProgramAnalyticsEvent>.NativeClassPtr, 100699218);
			DroneRancherProgramAnalyticsEvent.NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneRancherProgramAnalyticsEvent>.NativeClassPtr, 100699219);
			DroneRancherProgramAnalyticsEvent.NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneRancherProgramAnalyticsEvent>.NativeClassPtr, 100699220);
		}

		// Token: 0x06012295 RID: 74389 RVA: 0x00490E24 File Offset: 0x0048F024
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 364953, RefRangeEnd = 364954, XrefRangeStart = 364947, XrefRangeEnd = 364953, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DroneRancherProgramAnalyticsEvent(string target, string source, string sink, Vector3 stationPosition) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneRancherProgramAnalyticsEvent>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(target);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(source);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(sink);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref stationPosition;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneRancherProgramAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_String_String_String_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06012296 RID: 74390 RVA: 0x00490EA4 File Offset: 0x0048F0A4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 364994, RefRangeEnd = 364995, XrefRangeStart = 364954, XrefRangeEnd = 364994, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DroneRancherProgramAnalyticsEvent(string target, string source, string sink, Vector3 stationPosition, SceneAnalyticsEventData sceneAnalyticsEventData, PlayerLocationAnalyticsEventData playerLocationAnalyticsEventData) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneRancherProgramAnalyticsEvent>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(target);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(source);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(sink);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref stationPosition;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sceneAnalyticsEventData);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(playerLocationAnalyticsEventData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneRancherProgramAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_String_String_String_Vector3_SceneAnalyticsEventData_PlayerLocationAnalyticsEventData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06012297 RID: 74391 RVA: 0x00490F48 File Offset: 0x0048F148
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 364995, XrefRangeEnd = 364997, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual string GetName()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneRancherProgramAnalyticsEvent.NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06012298 RID: 74392 RVA: 0x00490F80 File Offset: 0x0048F180
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 364997, XrefRangeEnd = 365058, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Dictionary<string, Il2CppSystem.Object> GetBody()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneRancherProgramAnalyticsEvent.NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Dictionary<string, Il2CppSystem.Object>>(intPtr3) : null;
		}

		// Token: 0x06012299 RID: 74393 RVA: 0x0009ABE4 File Offset: 0x00098DE4
		public DroneRancherProgramAnalyticsEvent(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17005D8E RID: 23950
		// (get) Token: 0x0601229A RID: 74394 RVA: 0x00490FC0 File Offset: 0x0048F1C0
		// (set) Token: 0x0601229B RID: 74395 RVA: 0x0009ABED File Offset: 0x00098DED
		public unsafe AnalyticsEventField<string> _stationPosition
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneRancherProgramAnalyticsEvent.NativeFieldInfoPtr__stationPosition);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneRancherProgramAnalyticsEvent.NativeFieldInfoPtr__stationPosition), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005D8F RID: 23951
		// (get) Token: 0x0601229C RID: 74396 RVA: 0x00490FF0 File Offset: 0x0048F1F0
		// (set) Token: 0x0601229D RID: 74397 RVA: 0x0009AC0C File Offset: 0x00098E0C
		public unsafe AnalyticsEventField<string> _target
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneRancherProgramAnalyticsEvent.NativeFieldInfoPtr__target);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneRancherProgramAnalyticsEvent.NativeFieldInfoPtr__target), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005D90 RID: 23952
		// (get) Token: 0x0601229E RID: 74398 RVA: 0x00491020 File Offset: 0x0048F220
		// (set) Token: 0x0601229F RID: 74399 RVA: 0x0009AC2B File Offset: 0x00098E2B
		public unsafe AnalyticsEventField<string> _source
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneRancherProgramAnalyticsEvent.NativeFieldInfoPtr__source);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneRancherProgramAnalyticsEvent.NativeFieldInfoPtr__source), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005D91 RID: 23953
		// (get) Token: 0x060122A0 RID: 74400 RVA: 0x00491050 File Offset: 0x0048F250
		// (set) Token: 0x060122A1 RID: 74401 RVA: 0x0009AC4A File Offset: 0x00098E4A
		public unsafe AnalyticsEventField<string> _sink
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneRancherProgramAnalyticsEvent.NativeFieldInfoPtr__sink);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneRancherProgramAnalyticsEvent.NativeFieldInfoPtr__sink), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005D92 RID: 23954
		// (get) Token: 0x060122A2 RID: 74402 RVA: 0x00491080 File Offset: 0x0048F280
		// (set) Token: 0x060122A3 RID: 74403 RVA: 0x0009AC69 File Offset: 0x00098E69
		public unsafe SceneAnalyticsEventData _sceneAnalyticsEventData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneRancherProgramAnalyticsEvent.NativeFieldInfoPtr__sceneAnalyticsEventData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SceneAnalyticsEventData>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneRancherProgramAnalyticsEvent.NativeFieldInfoPtr__sceneAnalyticsEventData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005D93 RID: 23955
		// (get) Token: 0x060122A4 RID: 74404 RVA: 0x004910B0 File Offset: 0x0048F2B0
		// (set) Token: 0x060122A5 RID: 74405 RVA: 0x0009AC88 File Offset: 0x00098E88
		public unsafe PlayerLocationAnalyticsEventData _playerLocationAnalyticsEventData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneRancherProgramAnalyticsEvent.NativeFieldInfoPtr__playerLocationAnalyticsEventData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PlayerLocationAnalyticsEventData>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneRancherProgramAnalyticsEvent.NativeFieldInfoPtr__playerLocationAnalyticsEventData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400BCFD RID: 48381
		private static readonly IntPtr NativeFieldInfoPtr__stationPosition;

		// Token: 0x0400BCFE RID: 48382
		private static readonly IntPtr NativeFieldInfoPtr__target;

		// Token: 0x0400BCFF RID: 48383
		private static readonly IntPtr NativeFieldInfoPtr__source;

		// Token: 0x0400BD00 RID: 48384
		private static readonly IntPtr NativeFieldInfoPtr__sink;

		// Token: 0x0400BD01 RID: 48385
		private static readonly IntPtr NativeFieldInfoPtr__sceneAnalyticsEventData;

		// Token: 0x0400BD02 RID: 48386
		private static readonly IntPtr NativeFieldInfoPtr__playerLocationAnalyticsEventData;

		// Token: 0x0400BD03 RID: 48387
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_String_String_Vector3_0;

		// Token: 0x0400BD04 RID: 48388
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_String_String_Vector3_SceneAnalyticsEventData_PlayerLocationAnalyticsEventData_0;

		// Token: 0x0400BD05 RID: 48389
		private static readonly IntPtr NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0;

		// Token: 0x0400BD06 RID: 48390
		private static readonly IntPtr NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0;

		// Token: 0x02001913 RID: 6419
		[ObfuscatedName("MonomiPark.SlimeRancher.Analytics.Event.DroneRancherProgramAnalyticsEvent+<>c")]
		[Serializable]
		public sealed class __c : Il2CppSystem.Object
		{
			// Token: 0x0601A057 RID: 106583 RVA: 0x00609974 File Offset: 0x00607B74
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<DroneRancherProgramAnalyticsEvent.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DroneRancherProgramAnalyticsEvent>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DroneRancherProgramAnalyticsEvent.__c>.NativeClassPtr);
				DroneRancherProgramAnalyticsEvent.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneRancherProgramAnalyticsEvent.__c>.NativeClassPtr, "<>9");
				DroneRancherProgramAnalyticsEvent.__c.NativeFieldInfoPtr___9__9_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneRancherProgramAnalyticsEvent.__c>.NativeClassPtr, "<>9__9_0");
				DroneRancherProgramAnalyticsEvent.__c.NativeFieldInfoPtr___9__9_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneRancherProgramAnalyticsEvent.__c>.NativeClassPtr, "<>9__9_1");
				DroneRancherProgramAnalyticsEvent.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneRancherProgramAnalyticsEvent.__c>.NativeClassPtr, 100699222);
				DroneRancherProgramAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__9_0_Internal_String_KeyValuePair_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneRancherProgramAnalyticsEvent.__c>.NativeClassPtr, 100699223);
				DroneRancherProgramAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__9_1_Internal_Object_KeyValuePair_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneRancherProgramAnalyticsEvent.__c>.NativeClassPtr, 100699224);
			}

			// Token: 0x0601A058 RID: 106584 RVA: 0x00609A18 File Offset: 0x00607C18
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneRancherProgramAnalyticsEvent.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneRancherProgramAnalyticsEvent.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601A059 RID: 106585 RVA: 0x00609A54 File Offset: 0x00607C54
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 364945, XrefRangeEnd = 364946, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _GetBody_b__9_0(KeyValuePair<string, Il2CppSystem.Object> k)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(k));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneRancherProgramAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__9_0_Internal_String_KeyValuePair_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x0601A05A RID: 106586 RVA: 0x00609AA4 File Offset: 0x00607CA4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 364946, XrefRangeEnd = 364947, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Il2CppSystem.Object _GetBody_b__9_1(KeyValuePair<string, Il2CppSystem.Object> v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(v));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneRancherProgramAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__9_1_Internal_Object_KeyValuePair_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppSystem.Object>(intPtr3) : null;
			}

			// Token: 0x0601A05B RID: 106587 RVA: 0x000D94A9 File Offset: 0x000D76A9
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17008438 RID: 33848
			// (get) Token: 0x0601A05C RID: 106588 RVA: 0x00609AFC File Offset: 0x00607CFC
			// (set) Token: 0x0601A05D RID: 106589 RVA: 0x000D94B2 File Offset: 0x000D76B2
			public unsafe static DroneRancherProgramAnalyticsEvent.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(DroneRancherProgramAnalyticsEvent.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<DroneRancherProgramAnalyticsEvent.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DroneRancherProgramAnalyticsEvent.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17008439 RID: 33849
			// (get) Token: 0x0601A05E RID: 106590 RVA: 0x00609B24 File Offset: 0x00607D24
			// (set) Token: 0x0601A05F RID: 106591 RVA: 0x000D94C4 File Offset: 0x000D76C4
			public unsafe static Func<KeyValuePair<string, Il2CppSystem.Object>, string> __9__9_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(DroneRancherProgramAnalyticsEvent.__c.NativeFieldInfoPtr___9__9_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<string, Il2CppSystem.Object>, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DroneRancherProgramAnalyticsEvent.__c.NativeFieldInfoPtr___9__9_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700843A RID: 33850
			// (get) Token: 0x0601A060 RID: 106592 RVA: 0x00609B4C File Offset: 0x00607D4C
			// (set) Token: 0x0601A061 RID: 106593 RVA: 0x000D94D6 File Offset: 0x000D76D6
			public unsafe static Func<KeyValuePair<string, Il2CppSystem.Object>, Il2CppSystem.Object> __9__9_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(DroneRancherProgramAnalyticsEvent.__c.NativeFieldInfoPtr___9__9_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<string, Il2CppSystem.Object>, Il2CppSystem.Object>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DroneRancherProgramAnalyticsEvent.__c.NativeFieldInfoPtr___9__9_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04010C8B RID: 68747
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04010C8C RID: 68748
			private static readonly IntPtr NativeFieldInfoPtr___9__9_0;

			// Token: 0x04010C8D RID: 68749
			private static readonly IntPtr NativeFieldInfoPtr___9__9_1;

			// Token: 0x04010C8E RID: 68750
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04010C8F RID: 68751
			private static readonly IntPtr NativeMethodInfoPtr__GetBody_b__9_0_Internal_String_KeyValuePair_2_String_Object_0;

			// Token: 0x04010C90 RID: 68752
			private static readonly IntPtr NativeMethodInfoPtr__GetBody_b__9_1_Internal_Object_KeyValuePair_2_String_Object_0;
		}
	}
}
