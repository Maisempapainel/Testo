using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.Analytics.Event
{
	// Token: 0x02000DCE RID: 3534
	public class DroneFailsafeTeleAnalyticsEvent : Il2CppSystem.Object
	{
		// Token: 0x06012249 RID: 74313 RVA: 0x0048FD6C File Offset: 0x0048DF6C
		// Note: this type is marked as 'beforefieldinit'.
		static DroneFailsafeTeleAnalyticsEvent()
		{
			Il2CppClassPointerStore<DroneFailsafeTeleAnalyticsEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Analytics.Event", "DroneFailsafeTeleAnalyticsEvent");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DroneFailsafeTeleAnalyticsEvent>.NativeClassPtr);
			DroneFailsafeTeleAnalyticsEvent.NativeFieldInfoPtr__dronePosition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneFailsafeTeleAnalyticsEvent>.NativeClassPtr, "_dronePosition");
			DroneFailsafeTeleAnalyticsEvent.NativeFieldInfoPtr__target = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneFailsafeTeleAnalyticsEvent>.NativeClassPtr, "_target");
			DroneFailsafeTeleAnalyticsEvent.NativeFieldInfoPtr__source = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneFailsafeTeleAnalyticsEvent>.NativeClassPtr, "_source");
			DroneFailsafeTeleAnalyticsEvent.NativeFieldInfoPtr__sink = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneFailsafeTeleAnalyticsEvent>.NativeClassPtr, "_sink");
			DroneFailsafeTeleAnalyticsEvent.NativeFieldInfoPtr__sceneAnalyticsEventData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneFailsafeTeleAnalyticsEvent>.NativeClassPtr, "_sceneAnalyticsEventData");
			DroneFailsafeTeleAnalyticsEvent.NativeFieldInfoPtr__playerLocationAnalyticsEventData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneFailsafeTeleAnalyticsEvent>.NativeClassPtr, "_playerLocationAnalyticsEventData");
			DroneFailsafeTeleAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_Vector3_String_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneFailsafeTeleAnalyticsEvent>.NativeClassPtr, 100699176);
			DroneFailsafeTeleAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_String_String_String_Vector3_SceneAnalyticsEventData_PlayerLocationAnalyticsEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneFailsafeTeleAnalyticsEvent>.NativeClassPtr, 100699177);
			DroneFailsafeTeleAnalyticsEvent.NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneFailsafeTeleAnalyticsEvent>.NativeClassPtr, 100699178);
			DroneFailsafeTeleAnalyticsEvent.NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneFailsafeTeleAnalyticsEvent>.NativeClassPtr, 100699179);
		}

		// Token: 0x0601224A RID: 74314 RVA: 0x0048FE64 File Offset: 0x0048E064
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 364367, RefRangeEnd = 364368, XrefRangeStart = 364361, XrefRangeEnd = 364367, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DroneFailsafeTeleAnalyticsEvent(Vector3 dronePosition, string target, string source, string sink) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneFailsafeTeleAnalyticsEvent>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref dronePosition;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(target);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(source);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(sink);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneFailsafeTeleAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_Vector3_String_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601224B RID: 74315 RVA: 0x0048FEE4 File Offset: 0x0048E0E4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 364408, RefRangeEnd = 364409, XrefRangeStart = 364368, XrefRangeEnd = 364408, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DroneFailsafeTeleAnalyticsEvent(string target, string source, string sink, Vector3 dronePosition, SceneAnalyticsEventData sceneAnalyticsEventData, PlayerLocationAnalyticsEventData playerLocationAnalyticsEventData) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneFailsafeTeleAnalyticsEvent>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(target);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(source);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(sink);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dronePosition;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sceneAnalyticsEventData);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(playerLocationAnalyticsEventData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneFailsafeTeleAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_String_String_String_Vector3_SceneAnalyticsEventData_PlayerLocationAnalyticsEventData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601224C RID: 74316 RVA: 0x0048FF88 File Offset: 0x0048E188
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 364409, XrefRangeEnd = 364411, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual string GetName()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneFailsafeTeleAnalyticsEvent.NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0601224D RID: 74317 RVA: 0x0048FFC0 File Offset: 0x0048E1C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 364411, XrefRangeEnd = 364472, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Dictionary<string, Il2CppSystem.Object> GetBody()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneFailsafeTeleAnalyticsEvent.NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Dictionary<string, Il2CppSystem.Object>>(intPtr3) : null;
		}

		// Token: 0x0601224E RID: 74318 RVA: 0x0009A90D File Offset: 0x00098B0D
		public DroneFailsafeTeleAnalyticsEvent(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17005D78 RID: 23928
		// (get) Token: 0x0601224F RID: 74319 RVA: 0x00490000 File Offset: 0x0048E200
		// (set) Token: 0x06012250 RID: 74320 RVA: 0x0009A916 File Offset: 0x00098B16
		public unsafe AnalyticsEventField<string> _dronePosition
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneFailsafeTeleAnalyticsEvent.NativeFieldInfoPtr__dronePosition);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneFailsafeTeleAnalyticsEvent.NativeFieldInfoPtr__dronePosition), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005D79 RID: 23929
		// (get) Token: 0x06012251 RID: 74321 RVA: 0x00490030 File Offset: 0x0048E230
		// (set) Token: 0x06012252 RID: 74322 RVA: 0x0009A935 File Offset: 0x00098B35
		public unsafe AnalyticsEventField<string> _target
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneFailsafeTeleAnalyticsEvent.NativeFieldInfoPtr__target);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneFailsafeTeleAnalyticsEvent.NativeFieldInfoPtr__target), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005D7A RID: 23930
		// (get) Token: 0x06012253 RID: 74323 RVA: 0x00490060 File Offset: 0x0048E260
		// (set) Token: 0x06012254 RID: 74324 RVA: 0x0009A954 File Offset: 0x00098B54
		public unsafe AnalyticsEventField<string> _source
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneFailsafeTeleAnalyticsEvent.NativeFieldInfoPtr__source);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneFailsafeTeleAnalyticsEvent.NativeFieldInfoPtr__source), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005D7B RID: 23931
		// (get) Token: 0x06012255 RID: 74325 RVA: 0x00490090 File Offset: 0x0048E290
		// (set) Token: 0x06012256 RID: 74326 RVA: 0x0009A973 File Offset: 0x00098B73
		public unsafe AnalyticsEventField<string> _sink
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneFailsafeTeleAnalyticsEvent.NativeFieldInfoPtr__sink);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneFailsafeTeleAnalyticsEvent.NativeFieldInfoPtr__sink), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005D7C RID: 23932
		// (get) Token: 0x06012257 RID: 74327 RVA: 0x004900C0 File Offset: 0x0048E2C0
		// (set) Token: 0x06012258 RID: 74328 RVA: 0x0009A992 File Offset: 0x00098B92
		public unsafe SceneAnalyticsEventData _sceneAnalyticsEventData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneFailsafeTeleAnalyticsEvent.NativeFieldInfoPtr__sceneAnalyticsEventData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SceneAnalyticsEventData>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneFailsafeTeleAnalyticsEvent.NativeFieldInfoPtr__sceneAnalyticsEventData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005D7D RID: 23933
		// (get) Token: 0x06012259 RID: 74329 RVA: 0x004900F0 File Offset: 0x0048E2F0
		// (set) Token: 0x0601225A RID: 74330 RVA: 0x0009A9B1 File Offset: 0x00098BB1
		public unsafe PlayerLocationAnalyticsEventData _playerLocationAnalyticsEventData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneFailsafeTeleAnalyticsEvent.NativeFieldInfoPtr__playerLocationAnalyticsEventData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PlayerLocationAnalyticsEventData>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneFailsafeTeleAnalyticsEvent.NativeFieldInfoPtr__playerLocationAnalyticsEventData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400BCCE RID: 48334
		private static readonly IntPtr NativeFieldInfoPtr__dronePosition;

		// Token: 0x0400BCCF RID: 48335
		private static readonly IntPtr NativeFieldInfoPtr__target;

		// Token: 0x0400BCD0 RID: 48336
		private static readonly IntPtr NativeFieldInfoPtr__source;

		// Token: 0x0400BCD1 RID: 48337
		private static readonly IntPtr NativeFieldInfoPtr__sink;

		// Token: 0x0400BCD2 RID: 48338
		private static readonly IntPtr NativeFieldInfoPtr__sceneAnalyticsEventData;

		// Token: 0x0400BCD3 RID: 48339
		private static readonly IntPtr NativeFieldInfoPtr__playerLocationAnalyticsEventData;

		// Token: 0x0400BCD4 RID: 48340
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Vector3_String_String_String_0;

		// Token: 0x0400BCD5 RID: 48341
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_String_String_Vector3_SceneAnalyticsEventData_PlayerLocationAnalyticsEventData_0;

		// Token: 0x0400BCD6 RID: 48342
		private static readonly IntPtr NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0;

		// Token: 0x0400BCD7 RID: 48343
		private static readonly IntPtr NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0;

		// Token: 0x0200190E RID: 6414
		[ObfuscatedName("MonomiPark.SlimeRancher.Analytics.Event.DroneFailsafeTeleAnalyticsEvent+<>c")]
		[Serializable]
		public sealed class __c : Il2CppSystem.Object
		{
			// Token: 0x0601A020 RID: 106528 RVA: 0x00608F74 File Offset: 0x00607174
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<DroneFailsafeTeleAnalyticsEvent.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DroneFailsafeTeleAnalyticsEvent>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DroneFailsafeTeleAnalyticsEvent.__c>.NativeClassPtr);
				DroneFailsafeTeleAnalyticsEvent.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneFailsafeTeleAnalyticsEvent.__c>.NativeClassPtr, "<>9");
				DroneFailsafeTeleAnalyticsEvent.__c.NativeFieldInfoPtr___9__9_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneFailsafeTeleAnalyticsEvent.__c>.NativeClassPtr, "<>9__9_0");
				DroneFailsafeTeleAnalyticsEvent.__c.NativeFieldInfoPtr___9__9_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneFailsafeTeleAnalyticsEvent.__c>.NativeClassPtr, "<>9__9_1");
				DroneFailsafeTeleAnalyticsEvent.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneFailsafeTeleAnalyticsEvent.__c>.NativeClassPtr, 100699181);
				DroneFailsafeTeleAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__9_0_Internal_String_KeyValuePair_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneFailsafeTeleAnalyticsEvent.__c>.NativeClassPtr, 100699182);
				DroneFailsafeTeleAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__9_1_Internal_Object_KeyValuePair_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneFailsafeTeleAnalyticsEvent.__c>.NativeClassPtr, 100699183);
			}

			// Token: 0x0601A021 RID: 106529 RVA: 0x00609018 File Offset: 0x00607218
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneFailsafeTeleAnalyticsEvent.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneFailsafeTeleAnalyticsEvent.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601A022 RID: 106530 RVA: 0x00609054 File Offset: 0x00607254
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 364359, XrefRangeEnd = 364360, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _GetBody_b__9_0(KeyValuePair<string, Il2CppSystem.Object> k)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(k));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneFailsafeTeleAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__9_0_Internal_String_KeyValuePair_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x0601A023 RID: 106531 RVA: 0x006090A4 File Offset: 0x006072A4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 364360, XrefRangeEnd = 364361, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Il2CppSystem.Object _GetBody_b__9_1(KeyValuePair<string, Il2CppSystem.Object> v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(v));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneFailsafeTeleAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__9_1_Internal_Object_KeyValuePair_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppSystem.Object>(intPtr3) : null;
			}

			// Token: 0x0601A024 RID: 106532 RVA: 0x000D936E File Offset: 0x000D756E
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17008429 RID: 33833
			// (get) Token: 0x0601A025 RID: 106533 RVA: 0x006090FC File Offset: 0x006072FC
			// (set) Token: 0x0601A026 RID: 106534 RVA: 0x000D9377 File Offset: 0x000D7577
			public unsafe static DroneFailsafeTeleAnalyticsEvent.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(DroneFailsafeTeleAnalyticsEvent.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<DroneFailsafeTeleAnalyticsEvent.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DroneFailsafeTeleAnalyticsEvent.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700842A RID: 33834
			// (get) Token: 0x0601A027 RID: 106535 RVA: 0x00609124 File Offset: 0x00607324
			// (set) Token: 0x0601A028 RID: 106536 RVA: 0x000D9389 File Offset: 0x000D7589
			public unsafe static Func<KeyValuePair<string, Il2CppSystem.Object>, string> __9__9_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(DroneFailsafeTeleAnalyticsEvent.__c.NativeFieldInfoPtr___9__9_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<string, Il2CppSystem.Object>, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DroneFailsafeTeleAnalyticsEvent.__c.NativeFieldInfoPtr___9__9_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700842B RID: 33835
			// (get) Token: 0x0601A029 RID: 106537 RVA: 0x0060914C File Offset: 0x0060734C
			// (set) Token: 0x0601A02A RID: 106538 RVA: 0x000D939B File Offset: 0x000D759B
			public unsafe static Func<KeyValuePair<string, Il2CppSystem.Object>, Il2CppSystem.Object> __9__9_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(DroneFailsafeTeleAnalyticsEvent.__c.NativeFieldInfoPtr___9__9_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<string, Il2CppSystem.Object>, Il2CppSystem.Object>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DroneFailsafeTeleAnalyticsEvent.__c.NativeFieldInfoPtr___9__9_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04010C6D RID: 68717
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04010C6E RID: 68718
			private static readonly IntPtr NativeFieldInfoPtr___9__9_0;

			// Token: 0x04010C6F RID: 68719
			private static readonly IntPtr NativeFieldInfoPtr___9__9_1;

			// Token: 0x04010C70 RID: 68720
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04010C71 RID: 68721
			private static readonly IntPtr NativeMethodInfoPtr__GetBody_b__9_0_Internal_String_KeyValuePair_2_String_Object_0;

			// Token: 0x04010C72 RID: 68722
			private static readonly IntPtr NativeMethodInfoPtr__GetBody_b__9_1_Internal_Object_KeyValuePair_2_String_Object_0;
		}
	}
}
