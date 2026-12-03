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
	// Token: 0x02000DE7 RID: 3559
	public class PediaOpenedAnalyticsEvent : Il2CppSystem.Object
	{
		// Token: 0x0601238D RID: 74637 RVA: 0x00494154 File Offset: 0x00492354
		// Note: this type is marked as 'beforefieldinit'.
		static PediaOpenedAnalyticsEvent()
		{
			Il2CppClassPointerStore<PediaOpenedAnalyticsEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Analytics.Event", "PediaOpenedAnalyticsEvent");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PediaOpenedAnalyticsEvent>.NativeClassPtr);
			PediaOpenedAnalyticsEvent.NativeFieldInfoPtr_OPENER_STRINGS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PediaOpenedAnalyticsEvent>.NativeClassPtr, "OPENER_STRINGS");
			PediaOpenedAnalyticsEvent.NativeFieldInfoPtr__uiSessionId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PediaOpenedAnalyticsEvent>.NativeClassPtr, "_uiSessionId");
			PediaOpenedAnalyticsEvent.NativeFieldInfoPtr__entry = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PediaOpenedAnalyticsEvent>.NativeClassPtr, "_entry");
			PediaOpenedAnalyticsEvent.NativeFieldInfoPtr__opener = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PediaOpenedAnalyticsEvent>.NativeClassPtr, "_opener");
			PediaOpenedAnalyticsEvent.NativeFieldInfoPtr__playerPosition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PediaOpenedAnalyticsEvent>.NativeClassPtr, "_playerPosition");
			PediaOpenedAnalyticsEvent.NativeFieldInfoPtr__sceneAnalyticsEventData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PediaOpenedAnalyticsEvent>.NativeClassPtr, "_sceneAnalyticsEventData");
			PediaOpenedAnalyticsEvent.NativeFieldInfoPtr__playerLocationAnalyticsEventData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PediaOpenedAnalyticsEvent>.NativeClassPtr, "_playerLocationAnalyticsEventData");
			PediaOpenedAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_String_PediaEntry_Opener_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PediaOpenedAnalyticsEvent>.NativeClassPtr, 100699352);
			PediaOpenedAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_String_PediaEntry_Opener_SceneAnalyticsEventData_PlayerLocationAnalyticsEventData_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PediaOpenedAnalyticsEvent>.NativeClassPtr, 100699353);
			PediaOpenedAnalyticsEvent.NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PediaOpenedAnalyticsEvent>.NativeClassPtr, 100699354);
			PediaOpenedAnalyticsEvent.NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PediaOpenedAnalyticsEvent>.NativeClassPtr, 100699355);
		}

		// Token: 0x0601238E RID: 74638 RVA: 0x00494260 File Offset: 0x00492460
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 366764, RefRangeEnd = 366765, XrefRangeStart = 366753, XrefRangeEnd = 366764, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PediaOpenedAnalyticsEvent(string uiSessionId, PediaEntry entry, PediaOpenedAnalyticsEvent.Opener opener) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PediaOpenedAnalyticsEvent>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(uiSessionId);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(entry);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref opener;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PediaOpenedAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_String_PediaEntry_Opener_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601238F RID: 74639 RVA: 0x004942CC File Offset: 0x004924CC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 366820, RefRangeEnd = 366821, XrefRangeStart = 366765, XrefRangeEnd = 366820, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PediaOpenedAnalyticsEvent(string uiSessionId, PediaEntry entry, PediaOpenedAnalyticsEvent.Opener opener, SceneAnalyticsEventData sceneAnalyticsEventData, PlayerLocationAnalyticsEventData playerLocationAnalyticsEventData, Vector3 playerPosition) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PediaOpenedAnalyticsEvent>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(uiSessionId);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(entry);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref opener;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sceneAnalyticsEventData);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(playerLocationAnalyticsEventData);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref playerPosition;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PediaOpenedAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_String_PediaEntry_Opener_SceneAnalyticsEventData_PlayerLocationAnalyticsEventData_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06012390 RID: 74640 RVA: 0x0049436C File Offset: 0x0049256C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 366821, XrefRangeEnd = 366823, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual string GetName()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PediaOpenedAnalyticsEvent.NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06012391 RID: 74641 RVA: 0x004943A4 File Offset: 0x004925A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 366823, XrefRangeEnd = 366884, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Dictionary<string, Il2CppSystem.Object> GetBody()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PediaOpenedAnalyticsEvent.NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Dictionary<string, Il2CppSystem.Object>>(intPtr3) : null;
		}

		// Token: 0x06012392 RID: 74642 RVA: 0x0009B509 File Offset: 0x00099709
		public PediaOpenedAnalyticsEvent(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17005DD4 RID: 24020
		// (get) Token: 0x06012393 RID: 74643 RVA: 0x004943E4 File Offset: 0x004925E4
		// (set) Token: 0x06012394 RID: 74644 RVA: 0x0009B512 File Offset: 0x00099712
		public unsafe static Dictionary<PediaOpenedAnalyticsEvent.Opener, string> OPENER_STRINGS
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(PediaOpenedAnalyticsEvent.NativeFieldInfoPtr_OPENER_STRINGS, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<PediaOpenedAnalyticsEvent.Opener, string>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(PediaOpenedAnalyticsEvent.NativeFieldInfoPtr_OPENER_STRINGS, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005DD5 RID: 24021
		// (get) Token: 0x06012395 RID: 74645 RVA: 0x0049440C File Offset: 0x0049260C
		// (set) Token: 0x06012396 RID: 74646 RVA: 0x0009B524 File Offset: 0x00099724
		public unsafe AnalyticsEventField<string> _uiSessionId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PediaOpenedAnalyticsEvent.NativeFieldInfoPtr__uiSessionId);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PediaOpenedAnalyticsEvent.NativeFieldInfoPtr__uiSessionId), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005DD6 RID: 24022
		// (get) Token: 0x06012397 RID: 74647 RVA: 0x0049443C File Offset: 0x0049263C
		// (set) Token: 0x06012398 RID: 74648 RVA: 0x0009B543 File Offset: 0x00099743
		public unsafe AnalyticsEventField<string> _entry
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PediaOpenedAnalyticsEvent.NativeFieldInfoPtr__entry);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PediaOpenedAnalyticsEvent.NativeFieldInfoPtr__entry), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005DD7 RID: 24023
		// (get) Token: 0x06012399 RID: 74649 RVA: 0x0049446C File Offset: 0x0049266C
		// (set) Token: 0x0601239A RID: 74650 RVA: 0x0009B562 File Offset: 0x00099762
		public unsafe AnalyticsEventField<string> _opener
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PediaOpenedAnalyticsEvent.NativeFieldInfoPtr__opener);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PediaOpenedAnalyticsEvent.NativeFieldInfoPtr__opener), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005DD8 RID: 24024
		// (get) Token: 0x0601239B RID: 74651 RVA: 0x0049449C File Offset: 0x0049269C
		// (set) Token: 0x0601239C RID: 74652 RVA: 0x0009B581 File Offset: 0x00099781
		public unsafe AnalyticsEventField<string> _playerPosition
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PediaOpenedAnalyticsEvent.NativeFieldInfoPtr__playerPosition);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PediaOpenedAnalyticsEvent.NativeFieldInfoPtr__playerPosition), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005DD9 RID: 24025
		// (get) Token: 0x0601239D RID: 74653 RVA: 0x004944CC File Offset: 0x004926CC
		// (set) Token: 0x0601239E RID: 74654 RVA: 0x0009B5A0 File Offset: 0x000997A0
		public unsafe SceneAnalyticsEventData _sceneAnalyticsEventData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PediaOpenedAnalyticsEvent.NativeFieldInfoPtr__sceneAnalyticsEventData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SceneAnalyticsEventData>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PediaOpenedAnalyticsEvent.NativeFieldInfoPtr__sceneAnalyticsEventData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005DDA RID: 24026
		// (get) Token: 0x0601239F RID: 74655 RVA: 0x004944FC File Offset: 0x004926FC
		// (set) Token: 0x060123A0 RID: 74656 RVA: 0x0009B5BF File Offset: 0x000997BF
		public unsafe PlayerLocationAnalyticsEventData _playerLocationAnalyticsEventData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PediaOpenedAnalyticsEvent.NativeFieldInfoPtr__playerLocationAnalyticsEventData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PlayerLocationAnalyticsEventData>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PediaOpenedAnalyticsEvent.NativeFieldInfoPtr__playerLocationAnalyticsEventData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400BD8A RID: 48522
		private static readonly IntPtr NativeFieldInfoPtr_OPENER_STRINGS;

		// Token: 0x0400BD8B RID: 48523
		private static readonly IntPtr NativeFieldInfoPtr__uiSessionId;

		// Token: 0x0400BD8C RID: 48524
		private static readonly IntPtr NativeFieldInfoPtr__entry;

		// Token: 0x0400BD8D RID: 48525
		private static readonly IntPtr NativeFieldInfoPtr__opener;

		// Token: 0x0400BD8E RID: 48526
		private static readonly IntPtr NativeFieldInfoPtr__playerPosition;

		// Token: 0x0400BD8F RID: 48527
		private static readonly IntPtr NativeFieldInfoPtr__sceneAnalyticsEventData;

		// Token: 0x0400BD90 RID: 48528
		private static readonly IntPtr NativeFieldInfoPtr__playerLocationAnalyticsEventData;

		// Token: 0x0400BD91 RID: 48529
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_PediaEntry_Opener_0;

		// Token: 0x0400BD92 RID: 48530
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_PediaEntry_Opener_SceneAnalyticsEventData_PlayerLocationAnalyticsEventData_Vector3_0;

		// Token: 0x0400BD93 RID: 48531
		private static readonly IntPtr NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0;

		// Token: 0x0400BD94 RID: 48532
		private static readonly IntPtr NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0;

		// Token: 0x02001923 RID: 6435
		[OriginalName("Assembly-CSharp.dll", "", "Opener")]
		public enum Opener
		{
			// Token: 0x04010CEC RID: 68844
			HOTKEY,
			// Token: 0x04010CED RID: 68845
			HOTKEY_WITH_POPUP,
			// Token: 0x04010CEE RID: 68846
			UI_BUTTON,
			// Token: 0x04010CEF RID: 68847
			REFINERY,
			// Token: 0x04010CF0 RID: 68848
			PAUSE_MENU,
			// Token: 0x04010CF1 RID: 68849
			PEDIA_UI_INTERACTABLE,
			// Token: 0x04010CF2 RID: 68850
			ACCESS_DOOR,
			// Token: 0x04010CF3 RID: 68851
			DEBUG_MENU
		}

		// Token: 0x02001924 RID: 6436
		[ObfuscatedName("MonomiPark.SlimeRancher.Analytics.Event.PediaOpenedAnalyticsEvent+<>c")]
		[Serializable]
		public sealed class __c : Il2CppSystem.Object
		{
			// Token: 0x0601A107 RID: 106759 RVA: 0x0060B974 File Offset: 0x00609B74
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<PediaOpenedAnalyticsEvent.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<PediaOpenedAnalyticsEvent>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PediaOpenedAnalyticsEvent.__c>.NativeClassPtr);
				PediaOpenedAnalyticsEvent.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PediaOpenedAnalyticsEvent.__c>.NativeClassPtr, "<>9");
				PediaOpenedAnalyticsEvent.__c.NativeFieldInfoPtr___9__11_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PediaOpenedAnalyticsEvent.__c>.NativeClassPtr, "<>9__11_0");
				PediaOpenedAnalyticsEvent.__c.NativeFieldInfoPtr___9__11_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PediaOpenedAnalyticsEvent.__c>.NativeClassPtr, "<>9__11_1");
				PediaOpenedAnalyticsEvent.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PediaOpenedAnalyticsEvent.__c>.NativeClassPtr, 100699358);
				PediaOpenedAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__11_0_Internal_String_KeyValuePair_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PediaOpenedAnalyticsEvent.__c>.NativeClassPtr, 100699359);
				PediaOpenedAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__11_1_Internal_Object_KeyValuePair_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PediaOpenedAnalyticsEvent.__c>.NativeClassPtr, 100699360);
			}

			// Token: 0x0601A108 RID: 106760 RVA: 0x0060BA18 File Offset: 0x00609C18
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PediaOpenedAnalyticsEvent.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PediaOpenedAnalyticsEvent.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601A109 RID: 106761 RVA: 0x0060BA54 File Offset: 0x00609C54
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 366751, XrefRangeEnd = 366752, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _GetBody_b__11_0(KeyValuePair<string, Il2CppSystem.Object> k)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(k));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PediaOpenedAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__11_0_Internal_String_KeyValuePair_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x0601A10A RID: 106762 RVA: 0x0060BAA4 File Offset: 0x00609CA4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 366752, XrefRangeEnd = 366753, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Il2CppSystem.Object _GetBody_b__11_1(KeyValuePair<string, Il2CppSystem.Object> v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(v));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PediaOpenedAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__11_1_Internal_Object_KeyValuePair_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppSystem.Object>(intPtr3) : null;
			}

			// Token: 0x0601A10B RID: 106763 RVA: 0x000D9899 File Offset: 0x000D7A99
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17008468 RID: 33896
			// (get) Token: 0x0601A10C RID: 106764 RVA: 0x0060BAFC File Offset: 0x00609CFC
			// (set) Token: 0x0601A10D RID: 106765 RVA: 0x000D98A2 File Offset: 0x000D7AA2
			public unsafe static PediaOpenedAnalyticsEvent.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PediaOpenedAnalyticsEvent.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<PediaOpenedAnalyticsEvent.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PediaOpenedAnalyticsEvent.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17008469 RID: 33897
			// (get) Token: 0x0601A10E RID: 106766 RVA: 0x0060BB24 File Offset: 0x00609D24
			// (set) Token: 0x0601A10F RID: 106767 RVA: 0x000D98B4 File Offset: 0x000D7AB4
			public unsafe static Func<KeyValuePair<string, Il2CppSystem.Object>, string> __9__11_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PediaOpenedAnalyticsEvent.__c.NativeFieldInfoPtr___9__11_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<string, Il2CppSystem.Object>, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PediaOpenedAnalyticsEvent.__c.NativeFieldInfoPtr___9__11_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700846A RID: 33898
			// (get) Token: 0x0601A110 RID: 106768 RVA: 0x0060BB4C File Offset: 0x00609D4C
			// (set) Token: 0x0601A111 RID: 106769 RVA: 0x000D98C6 File Offset: 0x000D7AC6
			public unsafe static Func<KeyValuePair<string, Il2CppSystem.Object>, Il2CppSystem.Object> __9__11_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PediaOpenedAnalyticsEvent.__c.NativeFieldInfoPtr___9__11_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<string, Il2CppSystem.Object>, Il2CppSystem.Object>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PediaOpenedAnalyticsEvent.__c.NativeFieldInfoPtr___9__11_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04010CF4 RID: 68852
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04010CF5 RID: 68853
			private static readonly IntPtr NativeFieldInfoPtr___9__11_0;

			// Token: 0x04010CF6 RID: 68854
			private static readonly IntPtr NativeFieldInfoPtr___9__11_1;

			// Token: 0x04010CF7 RID: 68855
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04010CF8 RID: 68856
			private static readonly IntPtr NativeMethodInfoPtr__GetBody_b__11_0_Internal_String_KeyValuePair_2_String_Object_0;

			// Token: 0x04010CF9 RID: 68857
			private static readonly IntPtr NativeMethodInfoPtr__GetBody_b__11_1_Internal_Object_KeyValuePair_2_String_Object_0;
		}
	}
}
