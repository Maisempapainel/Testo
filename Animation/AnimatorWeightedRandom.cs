using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.Animation
{
	// Token: 0x02000DBF RID: 3519
	public class AnimatorWeightedRandom : StateMachineBehaviour
	{
		// Token: 0x0601215B RID: 74075 RVA: 0x0048C9BC File Offset: 0x0048ABBC
		// Note: this type is marked as 'beforefieldinit'.
		static AnimatorWeightedRandom()
		{
			Il2CppClassPointerStore<AnimatorWeightedRandom>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Animation", "AnimatorWeightedRandom");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AnimatorWeightedRandom>.NativeClassPtr);
			AnimatorWeightedRandom.NativeFieldInfoPtr__parameterName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnimatorWeightedRandom>.NativeClassPtr, "_parameterName");
			AnimatorWeightedRandom.NativeFieldInfoPtr__onPhase = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnimatorWeightedRandom>.NativeClassPtr, "_onPhase");
			AnimatorWeightedRandom.NativeFieldInfoPtr__skipCurrentValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnimatorWeightedRandom>.NativeClassPtr, "_skipCurrentValue");
			AnimatorWeightedRandom.NativeFieldInfoPtr__defaultIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnimatorWeightedRandom>.NativeClassPtr, "_defaultIndex");
			AnimatorWeightedRandom.NativeFieldInfoPtr__weightedAnimIndices = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnimatorWeightedRandom>.NativeClassPtr, "_weightedAnimIndices");
			AnimatorWeightedRandom.NativeFieldInfoPtr__subList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnimatorWeightedRandom>.NativeClassPtr, "_subList");
			AnimatorWeightedRandom.NativeFieldInfoPtr__paramHash = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnimatorWeightedRandom>.NativeClassPtr, "_paramHash");
			AnimatorWeightedRandom.NativeMethodInfoPtr_Awake_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimatorWeightedRandom>.NativeClassPtr, 100699023);
			AnimatorWeightedRandom.NativeMethodInfoPtr_OnStateEnter_Public_Virtual_Void_Animator_AnimatorStateInfo_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimatorWeightedRandom>.NativeClassPtr, 100699024);
			AnimatorWeightedRandom.NativeMethodInfoPtr_OnStateExit_Public_Virtual_Void_Animator_AnimatorStateInfo_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimatorWeightedRandom>.NativeClassPtr, 100699025);
			AnimatorWeightedRandom.NativeMethodInfoPtr_OnStateUpdate_Public_Virtual_Void_Animator_AnimatorStateInfo_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimatorWeightedRandom>.NativeClassPtr, 100699026);
			AnimatorWeightedRandom.NativeMethodInfoPtr_OnStateMove_Public_Virtual_Void_Animator_AnimatorStateInfo_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimatorWeightedRandom>.NativeClassPtr, 100699027);
			AnimatorWeightedRandom.NativeMethodInfoPtr_OnStateMachineEnter_Public_Virtual_Void_Animator_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimatorWeightedRandom>.NativeClassPtr, 100699028);
			AnimatorWeightedRandom.NativeMethodInfoPtr_OnStateMachineExit_Public_Virtual_Void_Animator_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimatorWeightedRandom>.NativeClassPtr, 100699029);
			AnimatorWeightedRandom.NativeMethodInfoPtr_MakePickIfPhase_Private_Void_AnimatorStatePhase_Animator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimatorWeightedRandom>.NativeClassPtr, 100699030);
			AnimatorWeightedRandom.NativeMethodInfoPtr_MakePick_Private_Void_Animator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimatorWeightedRandom>.NativeClassPtr, 100699031);
			AnimatorWeightedRandom.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimatorWeightedRandom>.NativeClassPtr, 100699032);
		}

		// Token: 0x0601215C RID: 74076 RVA: 0x0048CB40 File Offset: 0x0048AD40
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 361913, XrefRangeEnd = 361914, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Awake()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimatorWeightedRandom.NativeMethodInfoPtr_Awake_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601215D RID: 74077 RVA: 0x0048CB74 File Offset: 0x0048AD74
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 361914, XrefRangeEnd = 361916, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(animator);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref stateInfo;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref layerIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), AnimatorWeightedRandom.NativeMethodInfoPtr_OnStateEnter_Public_Virtual_Void_Animator_AnimatorStateInfo_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601215E RID: 74078 RVA: 0x0048CBE0 File Offset: 0x0048ADE0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 361916, XrefRangeEnd = 361918, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(animator);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref stateInfo;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref layerIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), AnimatorWeightedRandom.NativeMethodInfoPtr_OnStateExit_Public_Virtual_Void_Animator_AnimatorStateInfo_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601215F RID: 74079 RVA: 0x0048CC4C File Offset: 0x0048AE4C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 361918, XrefRangeEnd = 361920, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(animator);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref stateInfo;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref layerIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), AnimatorWeightedRandom.NativeMethodInfoPtr_OnStateUpdate_Public_Virtual_Void_Animator_AnimatorStateInfo_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06012160 RID: 74080 RVA: 0x0048CCB8 File Offset: 0x0048AEB8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 361920, XrefRangeEnd = 361922, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnStateMove(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(animator);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref stateInfo;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref layerIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), AnimatorWeightedRandom.NativeMethodInfoPtr_OnStateMove_Public_Virtual_Void_Animator_AnimatorStateInfo_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06012161 RID: 74081 RVA: 0x0048CD24 File Offset: 0x0048AF24
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 361922, XrefRangeEnd = 361924, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnStateMachineEnter(Animator animator, int stateMachinePathHash)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(animator);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref stateMachinePathHash;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), AnimatorWeightedRandom.NativeMethodInfoPtr_OnStateMachineEnter_Public_Virtual_Void_Animator_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06012162 RID: 74082 RVA: 0x0048CD80 File Offset: 0x0048AF80
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 361924, XrefRangeEnd = 361926, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnStateMachineExit(Animator animator, int stateMachinePathHash)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(animator);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref stateMachinePathHash;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), AnimatorWeightedRandom.NativeMethodInfoPtr_OnStateMachineExit_Public_Virtual_Void_Animator_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06012163 RID: 74083 RVA: 0x0048CDDC File Offset: 0x0048AFDC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 361926, XrefRangeEnd = 361927, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MakePickIfPhase(AnimatorStatePhase phase, Animator animator)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref phase;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(animator);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimatorWeightedRandom.NativeMethodInfoPtr_MakePickIfPhase_Private_Void_AnimatorStatePhase_Animator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06012164 RID: 74084 RVA: 0x0048CE2C File Offset: 0x0048B02C
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 361966, RefRangeEnd = 361973, XrefRangeStart = 361927, XrefRangeEnd = 361966, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MakePick(Animator animator)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(animator);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimatorWeightedRandom.NativeMethodInfoPtr_MakePick_Private_Void_Animator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06012165 RID: 74085 RVA: 0x0048CE70 File Offset: 0x0048B070
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 361973, XrefRangeEnd = 361983, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AnimatorWeightedRandom() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AnimatorWeightedRandom>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimatorWeightedRandom.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06012166 RID: 74086 RVA: 0x0009A240 File Offset: 0x00098440
		public AnimatorWeightedRandom(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17005D3B RID: 23867
		// (get) Token: 0x06012167 RID: 74087 RVA: 0x0048CEAC File Offset: 0x0048B0AC
		// (set) Token: 0x06012168 RID: 74088 RVA: 0x0009A249 File Offset: 0x00098449
		public unsafe string _parameterName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnimatorWeightedRandom.NativeFieldInfoPtr__parameterName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnimatorWeightedRandom.NativeFieldInfoPtr__parameterName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17005D3C RID: 23868
		// (get) Token: 0x06012169 RID: 74089 RVA: 0x0048CED4 File Offset: 0x0048B0D4
		// (set) Token: 0x0601216A RID: 74090 RVA: 0x0009A268 File Offset: 0x00098468
		public unsafe AnimatorStatePhase _onPhase
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnimatorWeightedRandom.NativeFieldInfoPtr__onPhase);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnimatorWeightedRandom.NativeFieldInfoPtr__onPhase)) = value;
			}
		}

		// Token: 0x17005D3D RID: 23869
		// (get) Token: 0x0601216B RID: 74091 RVA: 0x0048CEFC File Offset: 0x0048B0FC
		// (set) Token: 0x0601216C RID: 74092 RVA: 0x0009A283 File Offset: 0x00098483
		public unsafe bool _skipCurrentValue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnimatorWeightedRandom.NativeFieldInfoPtr__skipCurrentValue);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnimatorWeightedRandom.NativeFieldInfoPtr__skipCurrentValue)) = value;
			}
		}

		// Token: 0x17005D3E RID: 23870
		// (get) Token: 0x0601216D RID: 74093 RVA: 0x0048CF24 File Offset: 0x0048B124
		// (set) Token: 0x0601216E RID: 74094 RVA: 0x0009A29E File Offset: 0x0009849E
		public unsafe int _defaultIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnimatorWeightedRandom.NativeFieldInfoPtr__defaultIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnimatorWeightedRandom.NativeFieldInfoPtr__defaultIndex)) = value;
			}
		}

		// Token: 0x17005D3F RID: 23871
		// (get) Token: 0x0601216F RID: 74095 RVA: 0x0048CF4C File Offset: 0x0048B14C
		// (set) Token: 0x06012170 RID: 74096 RVA: 0x0009A2B9 File Offset: 0x000984B9
		public unsafe Il2CppStructArray<AnimatorWeightedRandom.WeightedEntry> _weightedAnimIndices
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnimatorWeightedRandom.NativeFieldInfoPtr__weightedAnimIndices);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<AnimatorWeightedRandom.WeightedEntry>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnimatorWeightedRandom.NativeFieldInfoPtr__weightedAnimIndices), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005D40 RID: 23872
		// (get) Token: 0x06012171 RID: 74097 RVA: 0x0048CF7C File Offset: 0x0048B17C
		// (set) Token: 0x06012172 RID: 74098 RVA: 0x0009A2D8 File Offset: 0x000984D8
		public unsafe List<AnimatorWeightedRandom.WeightedEntry> _subList
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnimatorWeightedRandom.NativeFieldInfoPtr__subList);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<AnimatorWeightedRandom.WeightedEntry>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnimatorWeightedRandom.NativeFieldInfoPtr__subList), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005D41 RID: 23873
		// (get) Token: 0x06012173 RID: 74099 RVA: 0x0048CFAC File Offset: 0x0048B1AC
		// (set) Token: 0x06012174 RID: 74100 RVA: 0x0009A2F7 File Offset: 0x000984F7
		public unsafe int _paramHash
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnimatorWeightedRandom.NativeFieldInfoPtr__paramHash);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnimatorWeightedRandom.NativeFieldInfoPtr__paramHash)) = value;
			}
		}

		// Token: 0x0400BC37 RID: 48183
		private static readonly IntPtr NativeFieldInfoPtr__parameterName;

		// Token: 0x0400BC38 RID: 48184
		private static readonly IntPtr NativeFieldInfoPtr__onPhase;

		// Token: 0x0400BC39 RID: 48185
		private static readonly IntPtr NativeFieldInfoPtr__skipCurrentValue;

		// Token: 0x0400BC3A RID: 48186
		private static readonly IntPtr NativeFieldInfoPtr__defaultIndex;

		// Token: 0x0400BC3B RID: 48187
		private static readonly IntPtr NativeFieldInfoPtr__weightedAnimIndices;

		// Token: 0x0400BC3C RID: 48188
		private static readonly IntPtr NativeFieldInfoPtr__subList;

		// Token: 0x0400BC3D RID: 48189
		private static readonly IntPtr NativeFieldInfoPtr__paramHash;

		// Token: 0x0400BC3E RID: 48190
		private static readonly IntPtr NativeMethodInfoPtr_Awake_Private_Void_0;

		// Token: 0x0400BC3F RID: 48191
		private static readonly IntPtr NativeMethodInfoPtr_OnStateEnter_Public_Virtual_Void_Animator_AnimatorStateInfo_Int32_0;

		// Token: 0x0400BC40 RID: 48192
		private static readonly IntPtr NativeMethodInfoPtr_OnStateExit_Public_Virtual_Void_Animator_AnimatorStateInfo_Int32_0;

		// Token: 0x0400BC41 RID: 48193
		private static readonly IntPtr NativeMethodInfoPtr_OnStateUpdate_Public_Virtual_Void_Animator_AnimatorStateInfo_Int32_0;

		// Token: 0x0400BC42 RID: 48194
		private static readonly IntPtr NativeMethodInfoPtr_OnStateMove_Public_Virtual_Void_Animator_AnimatorStateInfo_Int32_0;

		// Token: 0x0400BC43 RID: 48195
		private static readonly IntPtr NativeMethodInfoPtr_OnStateMachineEnter_Public_Virtual_Void_Animator_Int32_0;

		// Token: 0x0400BC44 RID: 48196
		private static readonly IntPtr NativeMethodInfoPtr_OnStateMachineExit_Public_Virtual_Void_Animator_Int32_0;

		// Token: 0x0400BC45 RID: 48197
		private static readonly IntPtr NativeMethodInfoPtr_MakePickIfPhase_Private_Void_AnimatorStatePhase_Animator_0;

		// Token: 0x0400BC46 RID: 48198
		private static readonly IntPtr NativeMethodInfoPtr_MakePick_Private_Void_Animator_0;

		// Token: 0x0400BC47 RID: 48199
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x020018FF RID: 6399
		[Serializable]
		[StructLayout(LayoutKind.Explicit)]
		public struct WeightedEntry
		{
			// Token: 0x06019F6E RID: 106350 RVA: 0x000D8E31 File Offset: 0x000D7031
			// Note: this type is marked as 'beforefieldinit'.
			static WeightedEntry()
			{
				Il2CppClassPointerStore<AnimatorWeightedRandom.WeightedEntry>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<AnimatorWeightedRandom>.NativeClassPtr, "WeightedEntry");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AnimatorWeightedRandom.WeightedEntry>.NativeClassPtr);
				AnimatorWeightedRandom.WeightedEntry.NativeFieldInfoPtr_Weight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnimatorWeightedRandom.WeightedEntry>.NativeClassPtr, "Weight");
			}

			// Token: 0x06019F6F RID: 106351 RVA: 0x000D8E65 File Offset: 0x000D7065
			public Il2CppSystem.Object BoxIl2CppObject()
			{
				return new Il2CppSystem.Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<AnimatorWeightedRandom.WeightedEntry>.NativeClassPtr, ref this));
			}

			// Token: 0x04010C04 RID: 68612
			private static readonly IntPtr NativeFieldInfoPtr_Weight;

			// Token: 0x04010C05 RID: 68613
			[FieldOffset(0)]
			public float Weight;
		}

		// Token: 0x02001900 RID: 6400
		[ObfuscatedName("MonomiPark.SlimeRancher.Animation.AnimatorWeightedRandom+<>c")]
		[Serializable]
		public sealed class __c : Il2CppSystem.Object
		{
			// Token: 0x06019F70 RID: 106352 RVA: 0x00607034 File Offset: 0x00605234
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<AnimatorWeightedRandom.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<AnimatorWeightedRandom>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AnimatorWeightedRandom.__c>.NativeClassPtr);
				AnimatorWeightedRandom.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnimatorWeightedRandom.__c>.NativeClassPtr, "<>9");
				AnimatorWeightedRandom.__c.NativeFieldInfoPtr___9__16_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnimatorWeightedRandom.__c>.NativeClassPtr, "<>9__16_0");
				AnimatorWeightedRandom.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimatorWeightedRandom.__c>.NativeClassPtr, 100699034);
				AnimatorWeightedRandom.__c.NativeMethodInfoPtr__MakePick_b__16_0_Internal_Double_WeightedEntry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimatorWeightedRandom.__c>.NativeClassPtr, 100699035);
			}

			// Token: 0x06019F71 RID: 106353 RVA: 0x006070B0 File Offset: 0x006052B0
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AnimatorWeightedRandom.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimatorWeightedRandom.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019F72 RID: 106354 RVA: 0x006070EC File Offset: 0x006052EC
			[CallerCount(0)]
			public unsafe double _MakePick_b__16_0(AnimatorWeightedRandom.WeightedEntry anim)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref anim;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimatorWeightedRandom.__c.NativeMethodInfoPtr__MakePick_b__16_0_Internal_Double_WeightedEntry_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06019F73 RID: 106355 RVA: 0x000D8E77 File Offset: 0x000D7077
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x170083F4 RID: 33780
			// (get) Token: 0x06019F74 RID: 106356 RVA: 0x00607138 File Offset: 0x00605338
			// (set) Token: 0x06019F75 RID: 106357 RVA: 0x000D8E80 File Offset: 0x000D7080
			public unsafe static AnimatorWeightedRandom.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(AnimatorWeightedRandom.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnimatorWeightedRandom.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(AnimatorWeightedRandom.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170083F5 RID: 33781
			// (get) Token: 0x06019F76 RID: 106358 RVA: 0x00607160 File Offset: 0x00605360
			// (set) Token: 0x06019F77 RID: 106359 RVA: 0x000D8E92 File Offset: 0x000D7092
			public unsafe static Func<AnimatorWeightedRandom.WeightedEntry, double> __9__16_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(AnimatorWeightedRandom.__c.NativeFieldInfoPtr___9__16_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<AnimatorWeightedRandom.WeightedEntry, double>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(AnimatorWeightedRandom.__c.NativeFieldInfoPtr___9__16_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04010C06 RID: 68614
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04010C07 RID: 68615
			private static readonly IntPtr NativeFieldInfoPtr___9__16_0;

			// Token: 0x04010C08 RID: 68616
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04010C09 RID: 68617
			private static readonly IntPtr NativeMethodInfoPtr__MakePick_b__16_0_Internal_Double_WeightedEntry_0;
		}
	}
}
