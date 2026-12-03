using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.Analytics.Event
{
	// Token: 0x02000DDE RID: 3550
	public class GadgetPlacedAnalyticsEvent : Il2CppSystem.Object
	{
		// Token: 0x0601232E RID: 74542 RVA: 0x00492D44 File Offset: 0x00490F44
		// Note: this type is marked as 'beforefieldinit'.
		static GadgetPlacedAnalyticsEvent()
		{
			Il2CppClassPointerStore<GadgetPlacedAnalyticsEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Analytics.Event", "GadgetPlacedAnalyticsEvent");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GadgetPlacedAnalyticsEvent>.NativeClassPtr);
			GadgetPlacedAnalyticsEvent.NativeFieldInfoPtr__name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetPlacedAnalyticsEvent>.NativeClassPtr, "_name");
			GadgetPlacedAnalyticsEvent.NativeFieldInfoPtr__siteId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetPlacedAnalyticsEvent>.NativeClassPtr, "_siteId");
			GadgetPlacedAnalyticsEvent.NativeFieldInfoPtr__gadgetPosition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetPlacedAnalyticsEvent>.NativeClassPtr, "_gadgetPosition");
			GadgetPlacedAnalyticsEvent.NativeFieldInfoPtr__gadgetRotation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetPlacedAnalyticsEvent>.NativeClassPtr, "_gadgetRotation");
			GadgetPlacedAnalyticsEvent.NativeFieldInfoPtr__variant = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetPlacedAnalyticsEvent>.NativeClassPtr, "_variant");
			GadgetPlacedAnalyticsEvent.NativeFieldInfoPtr__sceneAnalyticsEventData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetPlacedAnalyticsEvent>.NativeClassPtr, "_sceneAnalyticsEventData");
			GadgetPlacedAnalyticsEvent.NativeFieldInfoPtr__playerLocationAnalyticsEventData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetPlacedAnalyticsEvent>.NativeClassPtr, "_playerLocationAnalyticsEventData");
			GadgetPlacedAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_String_String_Vector3_Vector3_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetPlacedAnalyticsEvent>.NativeClassPtr, 100699297);
			GadgetPlacedAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_String_String_Vector3_Vector3_String_SceneAnalyticsEventData_PlayerLocationAnalyticsEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetPlacedAnalyticsEvent>.NativeClassPtr, 100699298);
			GadgetPlacedAnalyticsEvent.NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetPlacedAnalyticsEvent>.NativeClassPtr, 100699299);
			GadgetPlacedAnalyticsEvent.NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetPlacedAnalyticsEvent>.NativeClassPtr, 100699300);
		}

		// Token: 0x0601232F RID: 74543 RVA: 0x00492E50 File Offset: 0x00491050
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 366118, RefRangeEnd = 366120, XrefRangeStart = 366112, XrefRangeEnd = 366118, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GadgetPlacedAnalyticsEvent(string name, string siteId, Vector3 gadgetPosition, Vector3 gadgetRotation, string variant) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GadgetPlacedAnalyticsEvent>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(siteId);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref gadgetPosition;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref gadgetRotation;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(variant);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetPlacedAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_String_String_Vector3_Vector3_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06012330 RID: 74544 RVA: 0x00492EDC File Offset: 0x004910DC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 366169, RefRangeEnd = 366170, XrefRangeStart = 366120, XrefRangeEnd = 366169, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GadgetPlacedAnalyticsEvent(string name, string siteId, Vector3 gadgetPosition, Vector3 gadgetRotation, string variant, SceneAnalyticsEventData sceneAnalyticsEventData, PlayerLocationAnalyticsEventData playerLocationAnalyticsEventData) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GadgetPlacedAnalyticsEvent>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(siteId);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref gadgetPosition;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref gadgetRotation;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(variant);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sceneAnalyticsEventData);
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(playerLocationAnalyticsEventData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetPlacedAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_String_String_Vector3_Vector3_String_SceneAnalyticsEventData_PlayerLocationAnalyticsEventData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06012331 RID: 74545 RVA: 0x00492F90 File Offset: 0x00491190
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 366170, XrefRangeEnd = 366172, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual string GetName()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetPlacedAnalyticsEvent.NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06012332 RID: 74546 RVA: 0x00492FC8 File Offset: 0x004911C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 366172, XrefRangeEnd = 366237, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Dictionary<string, Il2CppSystem.Object> GetBody()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetPlacedAnalyticsEvent.NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Dictionary<string, Il2CppSystem.Object>>(intPtr3) : null;
		}

		// Token: 0x06012333 RID: 74547 RVA: 0x0009B1EF File Offset: 0x000993EF
		public GadgetPlacedAnalyticsEvent(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17005DBD RID: 23997
		// (get) Token: 0x06012334 RID: 74548 RVA: 0x00493008 File Offset: 0x00491208
		// (set) Token: 0x06012335 RID: 74549 RVA: 0x0009B1F8 File Offset: 0x000993F8
		public unsafe AnalyticsEventField<string> _name
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetPlacedAnalyticsEvent.NativeFieldInfoPtr__name);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetPlacedAnalyticsEvent.NativeFieldInfoPtr__name), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005DBE RID: 23998
		// (get) Token: 0x06012336 RID: 74550 RVA: 0x00493038 File Offset: 0x00491238
		// (set) Token: 0x06012337 RID: 74551 RVA: 0x0009B217 File Offset: 0x00099417
		public unsafe AnalyticsEventField<string> _siteId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetPlacedAnalyticsEvent.NativeFieldInfoPtr__siteId);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetPlacedAnalyticsEvent.NativeFieldInfoPtr__siteId), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005DBF RID: 23999
		// (get) Token: 0x06012338 RID: 74552 RVA: 0x00493068 File Offset: 0x00491268
		// (set) Token: 0x06012339 RID: 74553 RVA: 0x0009B236 File Offset: 0x00099436
		public unsafe AnalyticsEventField<string> _gadgetPosition
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetPlacedAnalyticsEvent.NativeFieldInfoPtr__gadgetPosition);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetPlacedAnalyticsEvent.NativeFieldInfoPtr__gadgetPosition), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005DC0 RID: 24000
		// (get) Token: 0x0601233A RID: 74554 RVA: 0x00493098 File Offset: 0x00491298
		// (set) Token: 0x0601233B RID: 74555 RVA: 0x0009B255 File Offset: 0x00099455
		public unsafe AnalyticsEventField<string> _gadgetRotation
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetPlacedAnalyticsEvent.NativeFieldInfoPtr__gadgetRotation);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetPlacedAnalyticsEvent.NativeFieldInfoPtr__gadgetRotation), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005DC1 RID: 24001
		// (get) Token: 0x0601233C RID: 74556 RVA: 0x004930C8 File Offset: 0x004912C8
		// (set) Token: 0x0601233D RID: 74557 RVA: 0x0009B274 File Offset: 0x00099474
		public unsafe AnalyticsEventField<string> _variant
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetPlacedAnalyticsEvent.NativeFieldInfoPtr__variant);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetPlacedAnalyticsEvent.NativeFieldInfoPtr__variant), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005DC2 RID: 24002
		// (get) Token: 0x0601233E RID: 74558 RVA: 0x004930F8 File Offset: 0x004912F8
		// (set) Token: 0x0601233F RID: 74559 RVA: 0x0009B293 File Offset: 0x00099493
		public unsafe SceneAnalyticsEventData _sceneAnalyticsEventData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetPlacedAnalyticsEvent.NativeFieldInfoPtr__sceneAnalyticsEventData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SceneAnalyticsEventData>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetPlacedAnalyticsEvent.NativeFieldInfoPtr__sceneAnalyticsEventData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005DC3 RID: 24003
		// (get) Token: 0x06012340 RID: 74560 RVA: 0x00493128 File Offset: 0x00491328
		// (set) Token: 0x06012341 RID: 74561 RVA: 0x0009B2B2 File Offset: 0x000994B2
		public unsafe PlayerLocationAnalyticsEventData _playerLocationAnalyticsEventData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetPlacedAnalyticsEvent.NativeFieldInfoPtr__playerLocationAnalyticsEventData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PlayerLocationAnalyticsEventData>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetPlacedAnalyticsEvent.NativeFieldInfoPtr__playerLocationAnalyticsEventData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400BD54 RID: 48468
		private static readonly IntPtr NativeFieldInfoPtr__name;

		// Token: 0x0400BD55 RID: 48469
		private static readonly IntPtr NativeFieldInfoPtr__siteId;

		// Token: 0x0400BD56 RID: 48470
		private static readonly IntPtr NativeFieldInfoPtr__gadgetPosition;

		// Token: 0x0400BD57 RID: 48471
		private static readonly IntPtr NativeFieldInfoPtr__gadgetRotation;

		// Token: 0x0400BD58 RID: 48472
		private static readonly IntPtr NativeFieldInfoPtr__variant;

		// Token: 0x0400BD59 RID: 48473
		private static readonly IntPtr NativeFieldInfoPtr__sceneAnalyticsEventData;

		// Token: 0x0400BD5A RID: 48474
		private static readonly IntPtr NativeFieldInfoPtr__playerLocationAnalyticsEventData;

		// Token: 0x0400BD5B RID: 48475
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_String_Vector3_Vector3_String_0;

		// Token: 0x0400BD5C RID: 48476
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_String_Vector3_Vector3_String_SceneAnalyticsEventData_PlayerLocationAnalyticsEventData_0;

		// Token: 0x0400BD5D RID: 48477
		private static readonly IntPtr NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0;

		// Token: 0x0400BD5E RID: 48478
		private static readonly IntPtr NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0;

		// Token: 0x0200191D RID: 6429
		[ObfuscatedName("MonomiPark.SlimeRancher.Analytics.Event.GadgetPlacedAnalyticsEvent+<>c")]
		[Serializable]
		public sealed class __c : Il2CppSystem.Object
		{
			// Token: 0x0601A0C5 RID: 106693 RVA: 0x0060AD74 File Offset: 0x00608F74
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<GadgetPlacedAnalyticsEvent.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<GadgetPlacedAnalyticsEvent>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GadgetPlacedAnalyticsEvent.__c>.NativeClassPtr);
				GadgetPlacedAnalyticsEvent.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetPlacedAnalyticsEvent.__c>.NativeClassPtr, "<>9");
				GadgetPlacedAnalyticsEvent.__c.NativeFieldInfoPtr___9__10_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetPlacedAnalyticsEvent.__c>.NativeClassPtr, "<>9__10_0");
				GadgetPlacedAnalyticsEvent.__c.NativeFieldInfoPtr___9__10_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetPlacedAnalyticsEvent.__c>.NativeClassPtr, "<>9__10_1");
				GadgetPlacedAnalyticsEvent.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetPlacedAnalyticsEvent.__c>.NativeClassPtr, 100699302);
				GadgetPlacedAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__10_0_Internal_String_KeyValuePair_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetPlacedAnalyticsEvent.__c>.NativeClassPtr, 100699303);
				GadgetPlacedAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__10_1_Internal_Object_KeyValuePair_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetPlacedAnalyticsEvent.__c>.NativeClassPtr, 100699304);
			}

			// Token: 0x0601A0C6 RID: 106694 RVA: 0x0060AE18 File Offset: 0x00609018
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GadgetPlacedAnalyticsEvent.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetPlacedAnalyticsEvent.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601A0C7 RID: 106695 RVA: 0x0060AE54 File Offset: 0x00609054
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 366110, XrefRangeEnd = 366111, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _GetBody_b__10_0(KeyValuePair<string, Il2CppSystem.Object> k)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(k));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetPlacedAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__10_0_Internal_String_KeyValuePair_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x0601A0C8 RID: 106696 RVA: 0x0060AEA4 File Offset: 0x006090A4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 366111, XrefRangeEnd = 366112, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Il2CppSystem.Object _GetBody_b__10_1(KeyValuePair<string, Il2CppSystem.Object> v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(v));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetPlacedAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__10_1_Internal_Object_KeyValuePair_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppSystem.Object>(intPtr3) : null;
			}

			// Token: 0x0601A0C9 RID: 106697 RVA: 0x000D971F File Offset: 0x000D791F
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17008456 RID: 33878
			// (get) Token: 0x0601A0CA RID: 106698 RVA: 0x0060AEFC File Offset: 0x006090FC
			// (set) Token: 0x0601A0CB RID: 106699 RVA: 0x000D9728 File Offset: 0x000D7928
			public unsafe static GadgetPlacedAnalyticsEvent.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(GadgetPlacedAnalyticsEvent.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<GadgetPlacedAnalyticsEvent.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(GadgetPlacedAnalyticsEvent.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17008457 RID: 33879
			// (get) Token: 0x0601A0CC RID: 106700 RVA: 0x0060AF24 File Offset: 0x00609124
			// (set) Token: 0x0601A0CD RID: 106701 RVA: 0x000D973A File Offset: 0x000D793A
			public unsafe static Func<KeyValuePair<string, Il2CppSystem.Object>, string> __9__10_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(GadgetPlacedAnalyticsEvent.__c.NativeFieldInfoPtr___9__10_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<string, Il2CppSystem.Object>, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(GadgetPlacedAnalyticsEvent.__c.NativeFieldInfoPtr___9__10_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17008458 RID: 33880
			// (get) Token: 0x0601A0CE RID: 106702 RVA: 0x0060AF4C File Offset: 0x0060914C
			// (set) Token: 0x0601A0CF RID: 106703 RVA: 0x000D974C File Offset: 0x000D794C
			public unsafe static Func<KeyValuePair<string, Il2CppSystem.Object>, Il2CppSystem.Object> __9__10_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(GadgetPlacedAnalyticsEvent.__c.NativeFieldInfoPtr___9__10_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<string, Il2CppSystem.Object>, Il2CppSystem.Object>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(GadgetPlacedAnalyticsEvent.__c.NativeFieldInfoPtr___9__10_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04010CC7 RID: 68807
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04010CC8 RID: 68808
			private static readonly IntPtr NativeFieldInfoPtr___9__10_0;

			// Token: 0x04010CC9 RID: 68809
			private static readonly IntPtr NativeFieldInfoPtr___9__10_1;

			// Token: 0x04010CCA RID: 68810
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04010CCB RID: 68811
			private static readonly IntPtr NativeMethodInfoPtr__GetBody_b__10_0_Internal_String_KeyValuePair_2_String_Object_0;

			// Token: 0x04010CCC RID: 68812
			private static readonly IntPtr NativeMethodInfoPtr__GetBody_b__10_1_Internal_Object_KeyValuePair_2_String_Object_0;
		}
	}
}
