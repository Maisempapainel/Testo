using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.Animation
{
	// Token: 0x02000DBA RID: 3514
	public class AnimatorClearTrigger : StateMachineBehaviour
	{
		// Token: 0x0601212A RID: 74026 RVA: 0x0048BDC8 File Offset: 0x00489FC8
		// Note: this type is marked as 'beforefieldinit'.
		static AnimatorClearTrigger()
		{
			Il2CppClassPointerStore<AnimatorClearTrigger>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Animation", "AnimatorClearTrigger");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AnimatorClearTrigger>.NativeClassPtr);
			AnimatorClearTrigger.NativeFieldInfoPtr__parameterName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnimatorClearTrigger>.NativeClassPtr, "_parameterName");
			AnimatorClearTrigger.NativeFieldInfoPtr__phase = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnimatorClearTrigger>.NativeClassPtr, "_phase");
			AnimatorClearTrigger.NativeFieldInfoPtr__paramHash = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnimatorClearTrigger>.NativeClassPtr, "_paramHash");
			AnimatorClearTrigger.NativeMethodInfoPtr_Awake_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimatorClearTrigger>.NativeClassPtr, 100699002);
			AnimatorClearTrigger.NativeMethodInfoPtr_ClearTriggerImpl_Private_Void_AnimatorStatePhase_Animator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimatorClearTrigger>.NativeClassPtr, 100699003);
			AnimatorClearTrigger.NativeMethodInfoPtr_OnStateEnter_Public_Virtual_Void_Animator_AnimatorStateInfo_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimatorClearTrigger>.NativeClassPtr, 100699004);
			AnimatorClearTrigger.NativeMethodInfoPtr_OnStateExit_Public_Virtual_Void_Animator_AnimatorStateInfo_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimatorClearTrigger>.NativeClassPtr, 100699005);
			AnimatorClearTrigger.NativeMethodInfoPtr_OnStateUpdate_Public_Virtual_Void_Animator_AnimatorStateInfo_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimatorClearTrigger>.NativeClassPtr, 100699006);
			AnimatorClearTrigger.NativeMethodInfoPtr_OnStateMove_Public_Virtual_Void_Animator_AnimatorStateInfo_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimatorClearTrigger>.NativeClassPtr, 100699007);
			AnimatorClearTrigger.NativeMethodInfoPtr_OnStateMachineEnter_Public_Virtual_Void_Animator_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimatorClearTrigger>.NativeClassPtr, 100699008);
			AnimatorClearTrigger.NativeMethodInfoPtr_OnStateMachineExit_Public_Virtual_Void_Animator_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimatorClearTrigger>.NativeClassPtr, 100699009);
			AnimatorClearTrigger.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimatorClearTrigger>.NativeClassPtr, 100699010);
		}

		// Token: 0x0601212B RID: 74027 RVA: 0x0048BEE8 File Offset: 0x0048A0E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 361885, XrefRangeEnd = 361886, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Awake()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimatorClearTrigger.NativeMethodInfoPtr_Awake_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601212C RID: 74028 RVA: 0x0048BF1C File Offset: 0x0048A11C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 361886, XrefRangeEnd = 361887, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ClearTriggerImpl(AnimatorStatePhase forPhase, Animator animator)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref forPhase;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(animator);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimatorClearTrigger.NativeMethodInfoPtr_ClearTriggerImpl_Private_Void_AnimatorStatePhase_Animator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601212D RID: 74029 RVA: 0x0048BF6C File Offset: 0x0048A16C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 361887, XrefRangeEnd = 361888, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(animator);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref stateInfo;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref layerIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), AnimatorClearTrigger.NativeMethodInfoPtr_OnStateEnter_Public_Virtual_Void_Animator_AnimatorStateInfo_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601212E RID: 74030 RVA: 0x0048BFD8 File Offset: 0x0048A1D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 361888, XrefRangeEnd = 361889, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(animator);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref stateInfo;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref layerIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), AnimatorClearTrigger.NativeMethodInfoPtr_OnStateExit_Public_Virtual_Void_Animator_AnimatorStateInfo_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601212F RID: 74031 RVA: 0x0048C044 File Offset: 0x0048A244
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 361889, XrefRangeEnd = 361890, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(animator);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref stateInfo;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref layerIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), AnimatorClearTrigger.NativeMethodInfoPtr_OnStateUpdate_Public_Virtual_Void_Animator_AnimatorStateInfo_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06012130 RID: 74032 RVA: 0x0048C0B0 File Offset: 0x0048A2B0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 361890, XrefRangeEnd = 361891, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnStateMove(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(animator);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref stateInfo;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref layerIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), AnimatorClearTrigger.NativeMethodInfoPtr_OnStateMove_Public_Virtual_Void_Animator_AnimatorStateInfo_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06012131 RID: 74033 RVA: 0x0048C11C File Offset: 0x0048A31C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 361891, XrefRangeEnd = 361892, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnStateMachineEnter(Animator animator, int stateMachinePathHash)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(animator);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref stateMachinePathHash;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), AnimatorClearTrigger.NativeMethodInfoPtr_OnStateMachineEnter_Public_Virtual_Void_Animator_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06012132 RID: 74034 RVA: 0x0048C178 File Offset: 0x0048A378
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 361892, XrefRangeEnd = 361893, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnStateMachineExit(Animator animator, int stateMachinePathHash)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(animator);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref stateMachinePathHash;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), AnimatorClearTrigger.NativeMethodInfoPtr_OnStateMachineExit_Public_Virtual_Void_Animator_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06012133 RID: 74035 RVA: 0x0048C1D4 File Offset: 0x0048A3D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 361893, XrefRangeEnd = 361896, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AnimatorClearTrigger() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AnimatorClearTrigger>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimatorClearTrigger.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06012134 RID: 74036 RVA: 0x0009A0F0 File Offset: 0x000982F0
		public AnimatorClearTrigger(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17005D30 RID: 23856
		// (get) Token: 0x06012135 RID: 74037 RVA: 0x0048C210 File Offset: 0x0048A410
		// (set) Token: 0x06012136 RID: 74038 RVA: 0x0009A0F9 File Offset: 0x000982F9
		public unsafe string _parameterName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnimatorClearTrigger.NativeFieldInfoPtr__parameterName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnimatorClearTrigger.NativeFieldInfoPtr__parameterName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17005D31 RID: 23857
		// (get) Token: 0x06012137 RID: 74039 RVA: 0x0048C238 File Offset: 0x0048A438
		// (set) Token: 0x06012138 RID: 74040 RVA: 0x0009A118 File Offset: 0x00098318
		public unsafe AnimatorStatePhase _phase
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnimatorClearTrigger.NativeFieldInfoPtr__phase);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnimatorClearTrigger.NativeFieldInfoPtr__phase)) = value;
			}
		}

		// Token: 0x17005D32 RID: 23858
		// (get) Token: 0x06012139 RID: 74041 RVA: 0x0048C260 File Offset: 0x0048A460
		// (set) Token: 0x0601213A RID: 74042 RVA: 0x0009A133 File Offset: 0x00098333
		public unsafe int _paramHash
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnimatorClearTrigger.NativeFieldInfoPtr__paramHash);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnimatorClearTrigger.NativeFieldInfoPtr__paramHash)) = value;
			}
		}

		// Token: 0x0400BC0D RID: 48141
		private static readonly IntPtr NativeFieldInfoPtr__parameterName;

		// Token: 0x0400BC0E RID: 48142
		private static readonly IntPtr NativeFieldInfoPtr__phase;

		// Token: 0x0400BC0F RID: 48143
		private static readonly IntPtr NativeFieldInfoPtr__paramHash;

		// Token: 0x0400BC10 RID: 48144
		private static readonly IntPtr NativeMethodInfoPtr_Awake_Private_Void_0;

		// Token: 0x0400BC11 RID: 48145
		private static readonly IntPtr NativeMethodInfoPtr_ClearTriggerImpl_Private_Void_AnimatorStatePhase_Animator_0;

		// Token: 0x0400BC12 RID: 48146
		private static readonly IntPtr NativeMethodInfoPtr_OnStateEnter_Public_Virtual_Void_Animator_AnimatorStateInfo_Int32_0;

		// Token: 0x0400BC13 RID: 48147
		private static readonly IntPtr NativeMethodInfoPtr_OnStateExit_Public_Virtual_Void_Animator_AnimatorStateInfo_Int32_0;

		// Token: 0x0400BC14 RID: 48148
		private static readonly IntPtr NativeMethodInfoPtr_OnStateUpdate_Public_Virtual_Void_Animator_AnimatorStateInfo_Int32_0;

		// Token: 0x0400BC15 RID: 48149
		private static readonly IntPtr NativeMethodInfoPtr_OnStateMove_Public_Virtual_Void_Animator_AnimatorStateInfo_Int32_0;

		// Token: 0x0400BC16 RID: 48150
		private static readonly IntPtr NativeMethodInfoPtr_OnStateMachineEnter_Public_Virtual_Void_Animator_Int32_0;

		// Token: 0x0400BC17 RID: 48151
		private static readonly IntPtr NativeMethodInfoPtr_OnStateMachineExit_Public_Virtual_Void_Animator_Int32_0;

		// Token: 0x0400BC18 RID: 48152
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
