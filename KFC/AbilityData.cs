using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.ScriptedValue;
using Il2CppMonomiPark.SlimeRancher.Input;
using UnityEngine;

namespace Il2CppMonomiPark.KFC
{
	// Token: 0x02000327 RID: 807
	public class AbilityData : ScriptableObject
	{
		// Token: 0x060046BA RID: 18106 RVA: 0x001C3088 File Offset: 0x001C1288
		// Note: this type is marked as 'beforefieldinit'.
		static AbilityData()
		{
			Il2CppClassPointerStore<AbilityData>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.KFC", "AbilityData");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AbilityData>.NativeClassPtr);
			AbilityData.NativeFieldInfoPtr__startInputEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AbilityData>.NativeClassPtr, "_startInputEvent");
			AbilityData.NativeFieldInfoPtr__stopInputEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AbilityData>.NativeClassPtr, "_stopInputEvent");
			AbilityData.NativeFieldInfoPtr__useAlternativeInput = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AbilityData>.NativeClassPtr, "_useAlternativeInput");
			AbilityData.NativeFieldInfoPtr__alternativeStartInputEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AbilityData>.NativeClassPtr, "_alternativeStartInputEvent");
			AbilityData.NativeFieldInfoPtr__alternativeStopInputEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AbilityData>.NativeClassPtr, "_alternativeStopInputEvent");
			AbilityData.NativeFieldInfoPtr__movementAndLookTypeOverride = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AbilityData>.NativeClassPtr, "_movementAndLookTypeOverride");
			AbilityData.NativeFieldInfoPtr__isConcurrent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AbilityData>.NativeClassPtr, "_isConcurrent");
			AbilityData.NativeMethodInfoPtr_get_StartInputEvent_Public_get_InputEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AbilityData>.NativeClassPtr, 100673344);
			AbilityData.NativeMethodInfoPtr_get_StopInputEvent_Public_get_InputEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AbilityData>.NativeClassPtr, 100673345);
			AbilityData.NativeMethodInfoPtr_get_UseAlternativeInput_Public_get_ScriptedBool_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AbilityData>.NativeClassPtr, 100673346);
			AbilityData.NativeMethodInfoPtr_get_AlternativeStartInputEvent_Public_get_InputEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AbilityData>.NativeClassPtr, 100673347);
			AbilityData.NativeMethodInfoPtr_get_AlternativeStopInputEvent_Public_get_InputEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AbilityData>.NativeClassPtr, 100673348);
			AbilityData.NativeMethodInfoPtr_get_MovementAndLookTypeOverride_Public_get_CharacterMovementAndLookType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AbilityData>.NativeClassPtr, 100673349);
			AbilityData.NativeMethodInfoPtr_get_IsConcurrent_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AbilityData>.NativeClassPtr, 100673350);
			AbilityData.NativeMethodInfoPtr_CreateBehavior_Public_Abstract_Virtual_New_IAbilityBehavior_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AbilityData>.NativeClassPtr, 100673351);
			AbilityData.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AbilityData>.NativeClassPtr, 100673352);
		}

		// Token: 0x17001649 RID: 5705
		// (get) Token: 0x060046BB RID: 18107 RVA: 0x001C31F8 File Offset: 0x001C13F8
		public unsafe InputEvent StartInputEvent
		{
			[CallerCount(20)]
			[CachedScanResults(RefRangeStart = 60, RefRangeEnd = 80, XrefRangeStart = 60, XrefRangeEnd = 80, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AbilityData.NativeMethodInfoPtr_get_StartInputEvent_Public_get_InputEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<InputEvent>(intPtr3) : null;
			}
		}

		// Token: 0x1700164A RID: 5706
		// (get) Token: 0x060046BC RID: 18108 RVA: 0x001C3238 File Offset: 0x001C1438
		public unsafe InputEvent StopInputEvent
		{
			[CallerCount(731)]
			[CachedScanResults(RefRangeStart = 276, RefRangeEnd = 1007, XrefRangeStart = 276, XrefRangeEnd = 1007, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AbilityData.NativeMethodInfoPtr_get_StopInputEvent_Public_get_InputEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<InputEvent>(intPtr3) : null;
			}
		}

		// Token: 0x1700164B RID: 5707
		// (get) Token: 0x060046BD RID: 18109 RVA: 0x001C3278 File Offset: 0x001C1478
		public unsafe ScriptedBool UseAlternativeInput
		{
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 35450, RefRangeEnd = 35457, XrefRangeStart = 35450, XrefRangeEnd = 35457, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AbilityData.NativeMethodInfoPtr_get_UseAlternativeInput_Public_get_ScriptedBool_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ScriptedBool>(intPtr3) : null;
			}
		}

		// Token: 0x1700164C RID: 5708
		// (get) Token: 0x060046BE RID: 18110 RVA: 0x001C32B8 File Offset: 0x001C14B8
		public unsafe InputEvent AlternativeStartInputEvent
		{
			[CallerCount(27)]
			[CachedScanResults(RefRangeStart = 46111, RefRangeEnd = 46138, XrefRangeStart = 46111, XrefRangeEnd = 46138, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AbilityData.NativeMethodInfoPtr_get_AlternativeStartInputEvent_Public_get_InputEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<InputEvent>(intPtr3) : null;
			}
		}

		// Token: 0x1700164D RID: 5709
		// (get) Token: 0x060046BF RID: 18111 RVA: 0x001C32F8 File Offset: 0x001C14F8
		public unsafe InputEvent AlternativeStopInputEvent
		{
			[CallerCount(23)]
			[CachedScanResults(RefRangeStart = 46139, RefRangeEnd = 46162, XrefRangeStart = 46139, XrefRangeEnd = 46162, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AbilityData.NativeMethodInfoPtr_get_AlternativeStopInputEvent_Public_get_InputEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<InputEvent>(intPtr3) : null;
			}
		}

		// Token: 0x1700164E RID: 5710
		// (get) Token: 0x060046C0 RID: 18112 RVA: 0x001C3338 File Offset: 0x001C1538
		public unsafe CharacterMovementAndLookType MovementAndLookTypeOverride
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 30008, RefRangeEnd = 30009, XrefRangeStart = 30008, XrefRangeEnd = 30009, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AbilityData.NativeMethodInfoPtr_get_MovementAndLookTypeOverride_Public_get_CharacterMovementAndLookType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<CharacterMovementAndLookType>(intPtr3) : null;
			}
		}

		// Token: 0x1700164F RID: 5711
		// (get) Token: 0x060046C1 RID: 18113 RVA: 0x001C3378 File Offset: 0x001C1578
		public unsafe bool IsConcurrent
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AbilityData.NativeMethodInfoPtr_get_IsConcurrent_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060046C2 RID: 18114 RVA: 0x001C33B4 File Offset: 0x001C15B4
		[CallerCount(0)]
		public unsafe virtual IAbilityBehavior CreateBehavior()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), AbilityData.NativeMethodInfoPtr_CreateBehavior_Public_Abstract_Virtual_New_IAbilityBehavior_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAbilityBehavior>(intPtr3) : null;
		}

		// Token: 0x060046C3 RID: 18115 RVA: 0x001C3400 File Offset: 0x001C1600
		[CallerCount(96)]
		[CachedScanResults(RefRangeStart = 6817, RefRangeEnd = 6913, XrefRangeStart = 6817, XrefRangeEnd = 6913, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AbilityData() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AbilityData>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AbilityData.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060046C4 RID: 18116 RVA: 0x00025F48 File Offset: 0x00024148
		public AbilityData(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17001642 RID: 5698
		// (get) Token: 0x060046C5 RID: 18117 RVA: 0x001C343C File Offset: 0x001C163C
		// (set) Token: 0x060046C6 RID: 18118 RVA: 0x00025F51 File Offset: 0x00024151
		public unsafe InputEvent _startInputEvent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AbilityData.NativeFieldInfoPtr__startInputEvent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<InputEvent>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AbilityData.NativeFieldInfoPtr__startInputEvent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001643 RID: 5699
		// (get) Token: 0x060046C7 RID: 18119 RVA: 0x001C346C File Offset: 0x001C166C
		// (set) Token: 0x060046C8 RID: 18120 RVA: 0x00025F70 File Offset: 0x00024170
		public unsafe InputEvent _stopInputEvent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AbilityData.NativeFieldInfoPtr__stopInputEvent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<InputEvent>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AbilityData.NativeFieldInfoPtr__stopInputEvent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001644 RID: 5700
		// (get) Token: 0x060046C9 RID: 18121 RVA: 0x001C349C File Offset: 0x001C169C
		// (set) Token: 0x060046CA RID: 18122 RVA: 0x00025F8F File Offset: 0x0002418F
		public unsafe ScriptedBool _useAlternativeInput
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AbilityData.NativeFieldInfoPtr__useAlternativeInput);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ScriptedBool>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AbilityData.NativeFieldInfoPtr__useAlternativeInput), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001645 RID: 5701
		// (get) Token: 0x060046CB RID: 18123 RVA: 0x001C34CC File Offset: 0x001C16CC
		// (set) Token: 0x060046CC RID: 18124 RVA: 0x00025FAE File Offset: 0x000241AE
		public unsafe InputEvent _alternativeStartInputEvent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AbilityData.NativeFieldInfoPtr__alternativeStartInputEvent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<InputEvent>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AbilityData.NativeFieldInfoPtr__alternativeStartInputEvent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001646 RID: 5702
		// (get) Token: 0x060046CD RID: 18125 RVA: 0x001C34FC File Offset: 0x001C16FC
		// (set) Token: 0x060046CE RID: 18126 RVA: 0x00025FCD File Offset: 0x000241CD
		public unsafe InputEvent _alternativeStopInputEvent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AbilityData.NativeFieldInfoPtr__alternativeStopInputEvent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<InputEvent>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AbilityData.NativeFieldInfoPtr__alternativeStopInputEvent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001647 RID: 5703
		// (get) Token: 0x060046CF RID: 18127 RVA: 0x001C352C File Offset: 0x001C172C
		// (set) Token: 0x060046D0 RID: 18128 RVA: 0x00025FEC File Offset: 0x000241EC
		public unsafe CharacterMovementAndLookType _movementAndLookTypeOverride
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AbilityData.NativeFieldInfoPtr__movementAndLookTypeOverride);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CharacterMovementAndLookType>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AbilityData.NativeFieldInfoPtr__movementAndLookTypeOverride), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001648 RID: 5704
		// (get) Token: 0x060046D1 RID: 18129 RVA: 0x001C355C File Offset: 0x001C175C
		// (set) Token: 0x060046D2 RID: 18130 RVA: 0x0002600B File Offset: 0x0002420B
		public unsafe bool _isConcurrent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AbilityData.NativeFieldInfoPtr__isConcurrent);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AbilityData.NativeFieldInfoPtr__isConcurrent)) = value;
			}
		}

		// Token: 0x04002F4B RID: 12107
		private static readonly IntPtr NativeFieldInfoPtr__startInputEvent;

		// Token: 0x04002F4C RID: 12108
		private static readonly IntPtr NativeFieldInfoPtr__stopInputEvent;

		// Token: 0x04002F4D RID: 12109
		private static readonly IntPtr NativeFieldInfoPtr__useAlternativeInput;

		// Token: 0x04002F4E RID: 12110
		private static readonly IntPtr NativeFieldInfoPtr__alternativeStartInputEvent;

		// Token: 0x04002F4F RID: 12111
		private static readonly IntPtr NativeFieldInfoPtr__alternativeStopInputEvent;

		// Token: 0x04002F50 RID: 12112
		private static readonly IntPtr NativeFieldInfoPtr__movementAndLookTypeOverride;

		// Token: 0x04002F51 RID: 12113
		private static readonly IntPtr NativeFieldInfoPtr__isConcurrent;

		// Token: 0x04002F52 RID: 12114
		private static readonly IntPtr NativeMethodInfoPtr_get_StartInputEvent_Public_get_InputEvent_0;

		// Token: 0x04002F53 RID: 12115
		private static readonly IntPtr NativeMethodInfoPtr_get_StopInputEvent_Public_get_InputEvent_0;

		// Token: 0x04002F54 RID: 12116
		private static readonly IntPtr NativeMethodInfoPtr_get_UseAlternativeInput_Public_get_ScriptedBool_0;

		// Token: 0x04002F55 RID: 12117
		private static readonly IntPtr NativeMethodInfoPtr_get_AlternativeStartInputEvent_Public_get_InputEvent_0;

		// Token: 0x04002F56 RID: 12118
		private static readonly IntPtr NativeMethodInfoPtr_get_AlternativeStopInputEvent_Public_get_InputEvent_0;

		// Token: 0x04002F57 RID: 12119
		private static readonly IntPtr NativeMethodInfoPtr_get_MovementAndLookTypeOverride_Public_get_CharacterMovementAndLookType_0;

		// Token: 0x04002F58 RID: 12120
		private static readonly IntPtr NativeMethodInfoPtr_get_IsConcurrent_Public_get_Boolean_0;

		// Token: 0x04002F59 RID: 12121
		private static readonly IntPtr NativeMethodInfoPtr_CreateBehavior_Public_Abstract_Virtual_New_IAbilityBehavior_0;

		// Token: 0x04002F5A RID: 12122
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;
	}
}
