using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.Analytics.Event
{
	// Token: 0x02000DDD RID: 3549
	public class GadgetOwnedAnalyticsEvent : Il2CppSystem.Object
	{
		// Token: 0x0601231C RID: 74524 RVA: 0x00492988 File Offset: 0x00490B88
		// Note: this type is marked as 'beforefieldinit'.
		static GadgetOwnedAnalyticsEvent()
		{
			Il2CppClassPointerStore<GadgetOwnedAnalyticsEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Analytics.Event", "GadgetOwnedAnalyticsEvent");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GadgetOwnedAnalyticsEvent>.NativeClassPtr);
			GadgetOwnedAnalyticsEvent.NativeFieldInfoPtr__name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetOwnedAnalyticsEvent>.NativeClassPtr, "_name");
			GadgetOwnedAnalyticsEvent.NativeFieldInfoPtr__sceneGroup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetOwnedAnalyticsEvent>.NativeClassPtr, "_sceneGroup");
			GadgetOwnedAnalyticsEvent.NativeFieldInfoPtr__gadgetPosition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetOwnedAnalyticsEvent>.NativeClassPtr, "_gadgetPosition");
			GadgetOwnedAnalyticsEvent.NativeFieldInfoPtr__gadgetRotation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetOwnedAnalyticsEvent>.NativeClassPtr, "_gadgetRotation");
			GadgetOwnedAnalyticsEvent.NativeFieldInfoPtr__variant = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetOwnedAnalyticsEvent>.NativeClassPtr, "_variant");
			GadgetOwnedAnalyticsEvent.NativeFieldInfoPtr__sceneAnalyticsEventData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetOwnedAnalyticsEvent>.NativeClassPtr, "_sceneAnalyticsEventData");
			GadgetOwnedAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_String_String_Vector3_Vector3_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetOwnedAnalyticsEvent>.NativeClassPtr, 100699289);
			GadgetOwnedAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_String_String_Vector3_Vector3_String_SceneAnalyticsEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetOwnedAnalyticsEvent>.NativeClassPtr, 100699290);
			GadgetOwnedAnalyticsEvent.NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetOwnedAnalyticsEvent>.NativeClassPtr, 100699291);
			GadgetOwnedAnalyticsEvent.NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetOwnedAnalyticsEvent>.NativeClassPtr, 100699292);
		}

		// Token: 0x0601231D RID: 74525 RVA: 0x00492A80 File Offset: 0x00490C80
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 365994, XrefRangeEnd = 365996, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GadgetOwnedAnalyticsEvent(string name, string sceneGroup, Vector3 gadgetPosition, Vector3 gadgetRotation, string variant) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GadgetOwnedAnalyticsEvent>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(sceneGroup);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref gadgetPosition;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref gadgetRotation;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(variant);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetOwnedAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_String_String_Vector3_Vector3_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601231E RID: 74526 RVA: 0x00492B0C File Offset: 0x00490D0C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 366044, RefRangeEnd = 366046, XrefRangeStart = 365996, XrefRangeEnd = 366044, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GadgetOwnedAnalyticsEvent(string name, string sceneGroup, Vector3 gadgetPosition, Vector3 gadgetRotation, string variant, SceneAnalyticsEventData sceneAnalyticsEventData) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GadgetOwnedAnalyticsEvent>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(sceneGroup);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref gadgetPosition;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref gadgetRotation;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(variant);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sceneAnalyticsEventData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetOwnedAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_String_String_Vector3_Vector3_String_SceneAnalyticsEventData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601231F RID: 74527 RVA: 0x00492BAC File Offset: 0x00490DAC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 366046, XrefRangeEnd = 366048, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual string GetName()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetOwnedAnalyticsEvent.NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06012320 RID: 74528 RVA: 0x00492BE4 File Offset: 0x00490DE4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 366048, XrefRangeEnd = 366110, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Dictionary<string, Il2CppSystem.Object> GetBody()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetOwnedAnalyticsEvent.NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Dictionary<string, Il2CppSystem.Object>>(intPtr3) : null;
		}

		// Token: 0x06012321 RID: 74529 RVA: 0x0009B12C File Offset: 0x0009932C
		public GadgetOwnedAnalyticsEvent(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17005DB7 RID: 23991
		// (get) Token: 0x06012322 RID: 74530 RVA: 0x00492C24 File Offset: 0x00490E24
		// (set) Token: 0x06012323 RID: 74531 RVA: 0x0009B135 File Offset: 0x00099335
		public unsafe AnalyticsEventField<string> _name
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetOwnedAnalyticsEvent.NativeFieldInfoPtr__name);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetOwnedAnalyticsEvent.NativeFieldInfoPtr__name), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005DB8 RID: 23992
		// (get) Token: 0x06012324 RID: 74532 RVA: 0x00492C54 File Offset: 0x00490E54
		// (set) Token: 0x06012325 RID: 74533 RVA: 0x0009B154 File Offset: 0x00099354
		public unsafe AnalyticsEventField<string> _sceneGroup
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetOwnedAnalyticsEvent.NativeFieldInfoPtr__sceneGroup);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetOwnedAnalyticsEvent.NativeFieldInfoPtr__sceneGroup), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005DB9 RID: 23993
		// (get) Token: 0x06012326 RID: 74534 RVA: 0x00492C84 File Offset: 0x00490E84
		// (set) Token: 0x06012327 RID: 74535 RVA: 0x0009B173 File Offset: 0x00099373
		public unsafe AnalyticsEventField<string> _gadgetPosition
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetOwnedAnalyticsEvent.NativeFieldInfoPtr__gadgetPosition);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetOwnedAnalyticsEvent.NativeFieldInfoPtr__gadgetPosition), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005DBA RID: 23994
		// (get) Token: 0x06012328 RID: 74536 RVA: 0x00492CB4 File Offset: 0x00490EB4
		// (set) Token: 0x06012329 RID: 74537 RVA: 0x0009B192 File Offset: 0x00099392
		public unsafe AnalyticsEventField<string> _gadgetRotation
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetOwnedAnalyticsEvent.NativeFieldInfoPtr__gadgetRotation);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetOwnedAnalyticsEvent.NativeFieldInfoPtr__gadgetRotation), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005DBB RID: 23995
		// (get) Token: 0x0601232A RID: 74538 RVA: 0x00492CE4 File Offset: 0x00490EE4
		// (set) Token: 0x0601232B RID: 74539 RVA: 0x0009B1B1 File Offset: 0x000993B1
		public unsafe AnalyticsEventField<string> _variant
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetOwnedAnalyticsEvent.NativeFieldInfoPtr__variant);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetOwnedAnalyticsEvent.NativeFieldInfoPtr__variant), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005DBC RID: 23996
		// (get) Token: 0x0601232C RID: 74540 RVA: 0x00492D14 File Offset: 0x00490F14
		// (set) Token: 0x0601232D RID: 74541 RVA: 0x0009B1D0 File Offset: 0x000993D0
		public unsafe SceneAnalyticsEventData _sceneAnalyticsEventData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetOwnedAnalyticsEvent.NativeFieldInfoPtr__sceneAnalyticsEventData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SceneAnalyticsEventData>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetOwnedAnalyticsEvent.NativeFieldInfoPtr__sceneAnalyticsEventData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400BD4A RID: 48458
		private static readonly IntPtr NativeFieldInfoPtr__name;

		// Token: 0x0400BD4B RID: 48459
		private static readonly IntPtr NativeFieldInfoPtr__sceneGroup;

		// Token: 0x0400BD4C RID: 48460
		private static readonly IntPtr NativeFieldInfoPtr__gadgetPosition;

		// Token: 0x0400BD4D RID: 48461
		private static readonly IntPtr NativeFieldInfoPtr__gadgetRotation;

		// Token: 0x0400BD4E RID: 48462
		private static readonly IntPtr NativeFieldInfoPtr__variant;

		// Token: 0x0400BD4F RID: 48463
		private static readonly IntPtr NativeFieldInfoPtr__sceneAnalyticsEventData;

		// Token: 0x0400BD50 RID: 48464
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_String_Vector3_Vector3_String_0;

		// Token: 0x0400BD51 RID: 48465
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_String_Vector3_Vector3_String_SceneAnalyticsEventData_0;

		// Token: 0x0400BD52 RID: 48466
		private static readonly IntPtr NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0;

		// Token: 0x0400BD53 RID: 48467
		private static readonly IntPtr NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0;

		// Token: 0x0200191C RID: 6428
		[ObfuscatedName("MonomiPark.SlimeRancher.Analytics.Event.GadgetOwnedAnalyticsEvent+<>c")]
		[Serializable]
		public sealed class __c : Il2CppSystem.Object
		{
			// Token: 0x0601A0BA RID: 106682 RVA: 0x0060AB74 File Offset: 0x00608D74
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<GadgetOwnedAnalyticsEvent.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<GadgetOwnedAnalyticsEvent>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GadgetOwnedAnalyticsEvent.__c>.NativeClassPtr);
				GadgetOwnedAnalyticsEvent.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetOwnedAnalyticsEvent.__c>.NativeClassPtr, "<>9");
				GadgetOwnedAnalyticsEvent.__c.NativeFieldInfoPtr___9__9_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetOwnedAnalyticsEvent.__c>.NativeClassPtr, "<>9__9_0");
				GadgetOwnedAnalyticsEvent.__c.NativeFieldInfoPtr___9__9_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetOwnedAnalyticsEvent.__c>.NativeClassPtr, "<>9__9_1");
				GadgetOwnedAnalyticsEvent.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetOwnedAnalyticsEvent.__c>.NativeClassPtr, 100699294);
				GadgetOwnedAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__9_0_Internal_String_KeyValuePair_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetOwnedAnalyticsEvent.__c>.NativeClassPtr, 100699295);
				GadgetOwnedAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__9_1_Internal_Object_KeyValuePair_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetOwnedAnalyticsEvent.__c>.NativeClassPtr, 100699296);
			}

			// Token: 0x0601A0BB RID: 106683 RVA: 0x0060AC18 File Offset: 0x00608E18
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GadgetOwnedAnalyticsEvent.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetOwnedAnalyticsEvent.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601A0BC RID: 106684 RVA: 0x0060AC54 File Offset: 0x00608E54
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 365992, XrefRangeEnd = 365993, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _GetBody_b__9_0(KeyValuePair<string, Il2CppSystem.Object> k)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(k));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetOwnedAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__9_0_Internal_String_KeyValuePair_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x0601A0BD RID: 106685 RVA: 0x0060ACA4 File Offset: 0x00608EA4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 365993, XrefRangeEnd = 365994, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Il2CppSystem.Object _GetBody_b__9_1(KeyValuePair<string, Il2CppSystem.Object> v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(v));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetOwnedAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__9_1_Internal_Object_KeyValuePair_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppSystem.Object>(intPtr3) : null;
			}

			// Token: 0x0601A0BE RID: 106686 RVA: 0x000D96E0 File Offset: 0x000D78E0
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17008453 RID: 33875
			// (get) Token: 0x0601A0BF RID: 106687 RVA: 0x0060ACFC File Offset: 0x00608EFC
			// (set) Token: 0x0601A0C0 RID: 106688 RVA: 0x000D96E9 File Offset: 0x000D78E9
			public unsafe static GadgetOwnedAnalyticsEvent.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(GadgetOwnedAnalyticsEvent.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<GadgetOwnedAnalyticsEvent.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(GadgetOwnedAnalyticsEvent.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17008454 RID: 33876
			// (get) Token: 0x0601A0C1 RID: 106689 RVA: 0x0060AD24 File Offset: 0x00608F24
			// (set) Token: 0x0601A0C2 RID: 106690 RVA: 0x000D96FB File Offset: 0x000D78FB
			public unsafe static Func<KeyValuePair<string, Il2CppSystem.Object>, string> __9__9_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(GadgetOwnedAnalyticsEvent.__c.NativeFieldInfoPtr___9__9_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<string, Il2CppSystem.Object>, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(GadgetOwnedAnalyticsEvent.__c.NativeFieldInfoPtr___9__9_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17008455 RID: 33877
			// (get) Token: 0x0601A0C3 RID: 106691 RVA: 0x0060AD4C File Offset: 0x00608F4C
			// (set) Token: 0x0601A0C4 RID: 106692 RVA: 0x000D970D File Offset: 0x000D790D
			public unsafe static Func<KeyValuePair<string, Il2CppSystem.Object>, Il2CppSystem.Object> __9__9_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(GadgetOwnedAnalyticsEvent.__c.NativeFieldInfoPtr___9__9_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<string, Il2CppSystem.Object>, Il2CppSystem.Object>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(GadgetOwnedAnalyticsEvent.__c.NativeFieldInfoPtr___9__9_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04010CC1 RID: 68801
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04010CC2 RID: 68802
			private static readonly IntPtr NativeFieldInfoPtr___9__9_0;

			// Token: 0x04010CC3 RID: 68803
			private static readonly IntPtr NativeFieldInfoPtr___9__9_1;

			// Token: 0x04010CC4 RID: 68804
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04010CC5 RID: 68805
			private static readonly IntPtr NativeMethodInfoPtr__GetBody_b__9_0_Internal_String_KeyValuePair_2_String_Object_0;

			// Token: 0x04010CC6 RID: 68806
			private static readonly IntPtr NativeMethodInfoPtr__GetBody_b__9_1_Internal_Object_KeyValuePair_2_String_Object_0;
		}
	}
}
