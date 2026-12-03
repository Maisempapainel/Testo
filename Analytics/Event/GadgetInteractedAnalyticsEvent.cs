using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.Analytics.Event
{
	// Token: 0x02000DDC RID: 3548
	public class GadgetInteractedAnalyticsEvent : Il2CppSystem.Object
	{
		// Token: 0x0601230A RID: 74506 RVA: 0x004925E4 File Offset: 0x004907E4
		// Note: this type is marked as 'beforefieldinit'.
		static GadgetInteractedAnalyticsEvent()
		{
			Il2CppClassPointerStore<GadgetInteractedAnalyticsEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Analytics.Event", "GadgetInteractedAnalyticsEvent");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GadgetInteractedAnalyticsEvent>.NativeClassPtr);
			GadgetInteractedAnalyticsEvent.NativeFieldInfoPtr__name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetInteractedAnalyticsEvent>.NativeClassPtr, "_name");
			GadgetInteractedAnalyticsEvent.NativeFieldInfoPtr__gadgetPosition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetInteractedAnalyticsEvent>.NativeClassPtr, "_gadgetPosition");
			GadgetInteractedAnalyticsEvent.NativeFieldInfoPtr__gadgetRotation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetInteractedAnalyticsEvent>.NativeClassPtr, "_gadgetRotation");
			GadgetInteractedAnalyticsEvent.NativeFieldInfoPtr__activated = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetInteractedAnalyticsEvent>.NativeClassPtr, "_activated");
			GadgetInteractedAnalyticsEvent.NativeFieldInfoPtr__sceneAnalyticsEventData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetInteractedAnalyticsEvent>.NativeClassPtr, "_sceneAnalyticsEventData");
			GadgetInteractedAnalyticsEvent.NativeFieldInfoPtr__playerLocationAnalyticsEventData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetInteractedAnalyticsEvent>.NativeClassPtr, "_playerLocationAnalyticsEventData");
			GadgetInteractedAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_String_Vector3_Vector3_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetInteractedAnalyticsEvent>.NativeClassPtr, 100699281);
			GadgetInteractedAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_String_Vector3_Vector3_Boolean_SceneAnalyticsEventData_PlayerLocationAnalyticsEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetInteractedAnalyticsEvent>.NativeClassPtr, 100699282);
			GadgetInteractedAnalyticsEvent.NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetInteractedAnalyticsEvent>.NativeClassPtr, 100699283);
			GadgetInteractedAnalyticsEvent.NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetInteractedAnalyticsEvent>.NativeClassPtr, 100699284);
		}

		// Token: 0x0601230B RID: 74507 RVA: 0x004926DC File Offset: 0x004908DC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 365884, RefRangeEnd = 365885, XrefRangeStart = 365878, XrefRangeEnd = 365884, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GadgetInteractedAnalyticsEvent(string name, Vector3 gadgetPosition, Vector3 gadgetRotation, bool activated) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GadgetInteractedAnalyticsEvent>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref gadgetPosition;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref gadgetRotation;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref activated;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetInteractedAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_String_Vector3_Vector3_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601230C RID: 74508 RVA: 0x00492754 File Offset: 0x00490954
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 365928, RefRangeEnd = 365929, XrefRangeStart = 365885, XrefRangeEnd = 365928, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GadgetInteractedAnalyticsEvent(string name, Vector3 gadgetPosition, Vector3 gadgetRotation, bool activated, SceneAnalyticsEventData sceneAnalyticsEventData, PlayerLocationAnalyticsEventData playerLocationAnalyticsEventData) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GadgetInteractedAnalyticsEvent>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref gadgetPosition;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref gadgetRotation;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref activated;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sceneAnalyticsEventData);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(playerLocationAnalyticsEventData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetInteractedAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_String_Vector3_Vector3_Boolean_SceneAnalyticsEventData_PlayerLocationAnalyticsEventData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601230D RID: 74509 RVA: 0x004927F0 File Offset: 0x004909F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 365929, XrefRangeEnd = 365931, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual string GetName()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetInteractedAnalyticsEvent.NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0601230E RID: 74510 RVA: 0x00492828 File Offset: 0x00490A28
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 365931, XrefRangeEnd = 365992, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Dictionary<string, Il2CppSystem.Object> GetBody()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetInteractedAnalyticsEvent.NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Dictionary<string, Il2CppSystem.Object>>(intPtr3) : null;
		}

		// Token: 0x0601230F RID: 74511 RVA: 0x0009B069 File Offset: 0x00099269
		public GadgetInteractedAnalyticsEvent(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17005DB1 RID: 23985
		// (get) Token: 0x06012310 RID: 74512 RVA: 0x00492868 File Offset: 0x00490A68
		// (set) Token: 0x06012311 RID: 74513 RVA: 0x0009B072 File Offset: 0x00099272
		public unsafe AnalyticsEventField<string> _name
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetInteractedAnalyticsEvent.NativeFieldInfoPtr__name);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetInteractedAnalyticsEvent.NativeFieldInfoPtr__name), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005DB2 RID: 23986
		// (get) Token: 0x06012312 RID: 74514 RVA: 0x00492898 File Offset: 0x00490A98
		// (set) Token: 0x06012313 RID: 74515 RVA: 0x0009B091 File Offset: 0x00099291
		public unsafe AnalyticsEventField<string> _gadgetPosition
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetInteractedAnalyticsEvent.NativeFieldInfoPtr__gadgetPosition);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetInteractedAnalyticsEvent.NativeFieldInfoPtr__gadgetPosition), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005DB3 RID: 23987
		// (get) Token: 0x06012314 RID: 74516 RVA: 0x004928C8 File Offset: 0x00490AC8
		// (set) Token: 0x06012315 RID: 74517 RVA: 0x0009B0B0 File Offset: 0x000992B0
		public unsafe AnalyticsEventField<string> _gadgetRotation
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetInteractedAnalyticsEvent.NativeFieldInfoPtr__gadgetRotation);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetInteractedAnalyticsEvent.NativeFieldInfoPtr__gadgetRotation), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005DB4 RID: 23988
		// (get) Token: 0x06012316 RID: 74518 RVA: 0x004928F8 File Offset: 0x00490AF8
		// (set) Token: 0x06012317 RID: 74519 RVA: 0x0009B0CF File Offset: 0x000992CF
		public unsafe AnalyticsEventField<bool> _activated
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetInteractedAnalyticsEvent.NativeFieldInfoPtr__activated);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<bool>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetInteractedAnalyticsEvent.NativeFieldInfoPtr__activated), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005DB5 RID: 23989
		// (get) Token: 0x06012318 RID: 74520 RVA: 0x00492928 File Offset: 0x00490B28
		// (set) Token: 0x06012319 RID: 74521 RVA: 0x0009B0EE File Offset: 0x000992EE
		public unsafe SceneAnalyticsEventData _sceneAnalyticsEventData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetInteractedAnalyticsEvent.NativeFieldInfoPtr__sceneAnalyticsEventData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SceneAnalyticsEventData>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetInteractedAnalyticsEvent.NativeFieldInfoPtr__sceneAnalyticsEventData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005DB6 RID: 23990
		// (get) Token: 0x0601231A RID: 74522 RVA: 0x00492958 File Offset: 0x00490B58
		// (set) Token: 0x0601231B RID: 74523 RVA: 0x0009B10D File Offset: 0x0009930D
		public unsafe PlayerLocationAnalyticsEventData _playerLocationAnalyticsEventData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetInteractedAnalyticsEvent.NativeFieldInfoPtr__playerLocationAnalyticsEventData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PlayerLocationAnalyticsEventData>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetInteractedAnalyticsEvent.NativeFieldInfoPtr__playerLocationAnalyticsEventData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400BD40 RID: 48448
		private static readonly IntPtr NativeFieldInfoPtr__name;

		// Token: 0x0400BD41 RID: 48449
		private static readonly IntPtr NativeFieldInfoPtr__gadgetPosition;

		// Token: 0x0400BD42 RID: 48450
		private static readonly IntPtr NativeFieldInfoPtr__gadgetRotation;

		// Token: 0x0400BD43 RID: 48451
		private static readonly IntPtr NativeFieldInfoPtr__activated;

		// Token: 0x0400BD44 RID: 48452
		private static readonly IntPtr NativeFieldInfoPtr__sceneAnalyticsEventData;

		// Token: 0x0400BD45 RID: 48453
		private static readonly IntPtr NativeFieldInfoPtr__playerLocationAnalyticsEventData;

		// Token: 0x0400BD46 RID: 48454
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_Vector3_Vector3_Boolean_0;

		// Token: 0x0400BD47 RID: 48455
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_Vector3_Vector3_Boolean_SceneAnalyticsEventData_PlayerLocationAnalyticsEventData_0;

		// Token: 0x0400BD48 RID: 48456
		private static readonly IntPtr NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0;

		// Token: 0x0400BD49 RID: 48457
		private static readonly IntPtr NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0;

		// Token: 0x0200191B RID: 6427
		[ObfuscatedName("MonomiPark.SlimeRancher.Analytics.Event.GadgetInteractedAnalyticsEvent+<>c")]
		[Serializable]
		public sealed class __c : Il2CppSystem.Object
		{
			// Token: 0x0601A0AF RID: 106671 RVA: 0x0060A974 File Offset: 0x00608B74
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<GadgetInteractedAnalyticsEvent.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<GadgetInteractedAnalyticsEvent>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GadgetInteractedAnalyticsEvent.__c>.NativeClassPtr);
				GadgetInteractedAnalyticsEvent.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetInteractedAnalyticsEvent.__c>.NativeClassPtr, "<>9");
				GadgetInteractedAnalyticsEvent.__c.NativeFieldInfoPtr___9__9_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetInteractedAnalyticsEvent.__c>.NativeClassPtr, "<>9__9_0");
				GadgetInteractedAnalyticsEvent.__c.NativeFieldInfoPtr___9__9_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetInteractedAnalyticsEvent.__c>.NativeClassPtr, "<>9__9_1");
				GadgetInteractedAnalyticsEvent.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetInteractedAnalyticsEvent.__c>.NativeClassPtr, 100699286);
				GadgetInteractedAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__9_0_Internal_String_KeyValuePair_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetInteractedAnalyticsEvent.__c>.NativeClassPtr, 100699287);
				GadgetInteractedAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__9_1_Internal_Object_KeyValuePair_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetInteractedAnalyticsEvent.__c>.NativeClassPtr, 100699288);
			}

			// Token: 0x0601A0B0 RID: 106672 RVA: 0x0060AA18 File Offset: 0x00608C18
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GadgetInteractedAnalyticsEvent.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetInteractedAnalyticsEvent.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601A0B1 RID: 106673 RVA: 0x0060AA54 File Offset: 0x00608C54
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 365876, XrefRangeEnd = 365877, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _GetBody_b__9_0(KeyValuePair<string, Il2CppSystem.Object> k)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(k));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetInteractedAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__9_0_Internal_String_KeyValuePair_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x0601A0B2 RID: 106674 RVA: 0x0060AAA4 File Offset: 0x00608CA4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 365877, XrefRangeEnd = 365878, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Il2CppSystem.Object _GetBody_b__9_1(KeyValuePair<string, Il2CppSystem.Object> v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(v));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetInteractedAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__9_1_Internal_Object_KeyValuePair_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppSystem.Object>(intPtr3) : null;
			}

			// Token: 0x0601A0B3 RID: 106675 RVA: 0x000D96A1 File Offset: 0x000D78A1
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17008450 RID: 33872
			// (get) Token: 0x0601A0B4 RID: 106676 RVA: 0x0060AAFC File Offset: 0x00608CFC
			// (set) Token: 0x0601A0B5 RID: 106677 RVA: 0x000D96AA File Offset: 0x000D78AA
			public unsafe static GadgetInteractedAnalyticsEvent.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(GadgetInteractedAnalyticsEvent.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<GadgetInteractedAnalyticsEvent.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(GadgetInteractedAnalyticsEvent.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17008451 RID: 33873
			// (get) Token: 0x0601A0B6 RID: 106678 RVA: 0x0060AB24 File Offset: 0x00608D24
			// (set) Token: 0x0601A0B7 RID: 106679 RVA: 0x000D96BC File Offset: 0x000D78BC
			public unsafe static Func<KeyValuePair<string, Il2CppSystem.Object>, string> __9__9_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(GadgetInteractedAnalyticsEvent.__c.NativeFieldInfoPtr___9__9_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<string, Il2CppSystem.Object>, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(GadgetInteractedAnalyticsEvent.__c.NativeFieldInfoPtr___9__9_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17008452 RID: 33874
			// (get) Token: 0x0601A0B8 RID: 106680 RVA: 0x0060AB4C File Offset: 0x00608D4C
			// (set) Token: 0x0601A0B9 RID: 106681 RVA: 0x000D96CE File Offset: 0x000D78CE
			public unsafe static Func<KeyValuePair<string, Il2CppSystem.Object>, Il2CppSystem.Object> __9__9_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(GadgetInteractedAnalyticsEvent.__c.NativeFieldInfoPtr___9__9_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<string, Il2CppSystem.Object>, Il2CppSystem.Object>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(GadgetInteractedAnalyticsEvent.__c.NativeFieldInfoPtr___9__9_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04010CBB RID: 68795
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04010CBC RID: 68796
			private static readonly IntPtr NativeFieldInfoPtr___9__9_0;

			// Token: 0x04010CBD RID: 68797
			private static readonly IntPtr NativeFieldInfoPtr___9__9_1;

			// Token: 0x04010CBE RID: 68798
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04010CBF RID: 68799
			private static readonly IntPtr NativeMethodInfoPtr__GetBody_b__9_0_Internal_String_KeyValuePair_2_String_Object_0;

			// Token: 0x04010CC0 RID: 68800
			private static readonly IntPtr NativeMethodInfoPtr__GetBody_b__9_1_Internal_Object_KeyValuePair_2_String_Object_0;
		}
	}
}
