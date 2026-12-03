using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.Animation
{
	// Token: 0x02000DBC RID: 3516
	public class AnimatorSetBoolParameter : StateMachineBehaviour
	{
		// Token: 0x0601213B RID: 74043 RVA: 0x0048C288 File Offset: 0x0048A488
		// Note: this type is marked as 'beforefieldinit'.
		static AnimatorSetBoolParameter()
		{
			Il2CppClassPointerStore<AnimatorSetBoolParameter>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Animation", "AnimatorSetBoolParameter");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AnimatorSetBoolParameter>.NativeClassPtr);
			AnimatorSetBoolParameter.NativeFieldInfoPtr__parameterName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnimatorSetBoolParameter>.NativeClassPtr, "_parameterName");
			AnimatorSetBoolParameter.NativeFieldInfoPtr__setBoolMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnimatorSetBoolParameter>.NativeClassPtr, "_setBoolMode");
			AnimatorSetBoolParameter.NativeFieldInfoPtr__phase = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnimatorSetBoolParameter>.NativeClassPtr, "_phase");
			AnimatorSetBoolParameter.NativeFieldInfoPtr__value = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnimatorSetBoolParameter>.NativeClassPtr, "_value");
			AnimatorSetBoolParameter.NativeFieldInfoPtr__paramHash = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnimatorSetBoolParameter>.NativeClassPtr, "_paramHash");
			AnimatorSetBoolParameter.NativeMethodInfoPtr_Awake_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimatorSetBoolParameter>.NativeClassPtr, 100699011);
			AnimatorSetBoolParameter.NativeMethodInfoPtr_SetBoolImpl_Private_Void_AnimatorStatePhase_Animator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimatorSetBoolParameter>.NativeClassPtr, 100699012);
			AnimatorSetBoolParameter.NativeMethodInfoPtr_OnStateEnter_Public_Virtual_Void_Animator_AnimatorStateInfo_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimatorSetBoolParameter>.NativeClassPtr, 100699013);
			AnimatorSetBoolParameter.NativeMethodInfoPtr_OnStateExit_Public_Virtual_Void_Animator_AnimatorStateInfo_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimatorSetBoolParameter>.NativeClassPtr, 100699014);
			AnimatorSetBoolParameter.NativeMethodInfoPtr_OnStateUpdate_Public_Virtual_Void_Animator_AnimatorStateInfo_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimatorSetBoolParameter>.NativeClassPtr, 100699015);
			AnimatorSetBoolParameter.NativeMethodInfoPtr_OnStateMove_Public_Virtual_Void_Animator_AnimatorStateInfo_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimatorSetBoolParameter>.NativeClassPtr, 100699016);
			AnimatorSetBoolParameter.NativeMethodInfoPtr_OnStateMachineEnter_Public_Virtual_Void_Animator_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimatorSetBoolParameter>.NativeClassPtr, 100699017);
			AnimatorSetBoolParameter.NativeMethodInfoPtr_OnStateMachineExit_Public_Virtual_Void_Animator_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimatorSetBoolParameter>.NativeClassPtr, 100699018);
			AnimatorSetBoolParameter.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimatorSetBoolParameter>.NativeClassPtr, 100699019);
		}

		// Token: 0x0601213C RID: 74044 RVA: 0x0048C3D0 File Offset: 0x0048A5D0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 361896, XrefRangeEnd = 361897, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Awake()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimatorSetBoolParameter.NativeMethodInfoPtr_Awake_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601213D RID: 74045 RVA: 0x0048C404 File Offset: 0x0048A604
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 361897, XrefRangeEnd = 361899, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetBoolImpl(AnimatorStatePhase forPhase, Animator animator)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref forPhase;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(animator);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimatorSetBoolParameter.NativeMethodInfoPtr_SetBoolImpl_Private_Void_AnimatorStatePhase_Animator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601213E RID: 74046 RVA: 0x0048C454 File Offset: 0x0048A654
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 361899, XrefRangeEnd = 361901, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(animator);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref stateInfo;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref layerIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), AnimatorSetBoolParameter.NativeMethodInfoPtr_OnStateEnter_Public_Virtual_Void_Animator_AnimatorStateInfo_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601213F RID: 74047 RVA: 0x0048C4C0 File Offset: 0x0048A6C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 361901, XrefRangeEnd = 361903, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(animator);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref stateInfo;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref layerIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), AnimatorSetBoolParameter.NativeMethodInfoPtr_OnStateExit_Public_Virtual_Void_Animator_AnimatorStateInfo_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06012140 RID: 74048 RVA: 0x0048C52C File Offset: 0x0048A72C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 361903, XrefRangeEnd = 361905, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(animator);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref stateInfo;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref layerIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), AnimatorSetBoolParameter.NativeMethodInfoPtr_OnStateUpdate_Public_Virtual_Void_Animator_AnimatorStateInfo_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06012141 RID: 74049 RVA: 0x0048C598 File Offset: 0x0048A798
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 361905, XrefRangeEnd = 361907, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnStateMove(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(animator);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref stateInfo;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref layerIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), AnimatorSetBoolParameter.NativeMethodInfoPtr_OnStateMove_Public_Virtual_Void_Animator_AnimatorStateInfo_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06012142 RID: 74050 RVA: 0x0048C604 File Offset: 0x0048A804
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 361907, XrefRangeEnd = 361909, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnStateMachineEnter(Animator animator, int stateMachinePathHash)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(animator);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref stateMachinePathHash;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), AnimatorSetBoolParameter.NativeMethodInfoPtr_OnStateMachineEnter_Public_Virtual_Void_Animator_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06012143 RID: 74051 RVA: 0x0048C660 File Offset: 0x0048A860
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 361909, XrefRangeEnd = 361911, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnStateMachineExit(Animator animator, int stateMachinePathHash)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(animator);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref stateMachinePathHash;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), AnimatorSetBoolParameter.NativeMethodInfoPtr_OnStateMachineExit_Public_Virtual_Void_Animator_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06012144 RID: 74052 RVA: 0x0048C6BC File Offset: 0x0048A8BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AnimatorSetBoolParameter() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AnimatorSetBoolParameter>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimatorSetBoolParameter.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06012145 RID: 74053 RVA: 0x0009A14E File Offset: 0x0009834E
		public AnimatorSetBoolParameter(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17005D33 RID: 23859
		// (get) Token: 0x06012146 RID: 74054 RVA: 0x0048C6F8 File Offset: 0x0048A8F8
		// (set) Token: 0x06012147 RID: 74055 RVA: 0x0009A157 File Offset: 0x00098357
		public unsafe string _parameterName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnimatorSetBoolParameter.NativeFieldInfoPtr__parameterName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnimatorSetBoolParameter.NativeFieldInfoPtr__parameterName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17005D34 RID: 23860
		// (get) Token: 0x06012148 RID: 74056 RVA: 0x0048C720 File Offset: 0x0048A920
		// (set) Token: 0x06012149 RID: 74057 RVA: 0x0009A176 File Offset: 0x00098376
		public unsafe AnimatorSetBoolMode _setBoolMode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnimatorSetBoolParameter.NativeFieldInfoPtr__setBoolMode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnimatorSetBoolParameter.NativeFieldInfoPtr__setBoolMode)) = value;
			}
		}

		// Token: 0x17005D35 RID: 23861
		// (get) Token: 0x0601214A RID: 74058 RVA: 0x0048C748 File Offset: 0x0048A948
		// (set) Token: 0x0601214B RID: 74059 RVA: 0x0009A191 File Offset: 0x00098391
		public unsafe AnimatorStatePhase _phase
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnimatorSetBoolParameter.NativeFieldInfoPtr__phase);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnimatorSetBoolParameter.NativeFieldInfoPtr__phase)) = value;
			}
		}

		// Token: 0x17005D36 RID: 23862
		// (get) Token: 0x0601214C RID: 74060 RVA: 0x0048C770 File Offset: 0x0048A970
		// (set) Token: 0x0601214D RID: 74061 RVA: 0x0009A1AC File Offset: 0x000983AC
		public unsafe bool _value
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnimatorSetBoolParameter.NativeFieldInfoPtr__value);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnimatorSetBoolParameter.NativeFieldInfoPtr__value)) = value;
			}
		}

		// Token: 0x17005D37 RID: 23863
		// (get) Token: 0x0601214E RID: 74062 RVA: 0x0048C798 File Offset: 0x0048A998
		// (set) Token: 0x0601214F RID: 74063 RVA: 0x0009A1C7 File Offset: 0x000983C7
		public unsafe int _paramHash
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnimatorSetBoolParameter.NativeFieldInfoPtr__paramHash);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnimatorSetBoolParameter.NativeFieldInfoPtr__paramHash)) = value;
			}
		}

		// Token: 0x0400BC1C RID: 48156
		private static readonly IntPtr NativeFieldInfoPtr__parameterName;

		// Token: 0x0400BC1D RID: 48157
		private static readonly IntPtr NativeFieldInfoPtr__setBoolMode;

		// Token: 0x0400BC1E RID: 48158
		private static readonly IntPtr NativeFieldInfoPtr__phase;

		// Token: 0x0400BC1F RID: 48159
		private static readonly IntPtr NativeFieldInfoPtr__value;

		// Token: 0x0400BC20 RID: 48160
		private static readonly IntPtr NativeFieldInfoPtr__paramHash;

		// Token: 0x0400BC21 RID: 48161
		private static readonly IntPtr NativeMethodInfoPtr_Awake_Private_Void_0;

		// Token: 0x0400BC22 RID: 48162
		private static readonly IntPtr NativeMethodInfoPtr_SetBoolImpl_Private_Void_AnimatorStatePhase_Animator_0;

		// Token: 0x0400BC23 RID: 48163
		private static readonly IntPtr NativeMethodInfoPtr_OnStateEnter_Public_Virtual_Void_Animator_AnimatorStateInfo_Int32_0;

		// Token: 0x0400BC24 RID: 48164
		private static readonly IntPtr NativeMethodInfoPtr_OnStateExit_Public_Virtual_Void_Animator_AnimatorStateInfo_Int32_0;

		// Token: 0x0400BC25 RID: 48165
		private static readonly IntPtr NativeMethodInfoPtr_OnStateUpdate_Public_Virtual_Void_Animator_AnimatorStateInfo_Int32_0;

		// Token: 0x0400BC26 RID: 48166
		private static readonly IntPtr NativeMethodInfoPtr_OnStateMove_Public_Virtual_Void_Animator_AnimatorStateInfo_Int32_0;

		// Token: 0x0400BC27 RID: 48167
		private static readonly IntPtr NativeMethodInfoPtr_OnStateMachineEnter_Public_Virtual_Void_Animator_Int32_0;

		// Token: 0x0400BC28 RID: 48168
		private static readonly IntPtr NativeMethodInfoPtr_OnStateMachineExit_Public_Virtual_Void_Animator_Int32_0;

		// Token: 0x0400BC29 RID: 48169
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
