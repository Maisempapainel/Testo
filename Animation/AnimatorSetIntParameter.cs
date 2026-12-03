using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.Animation
{
	// Token: 0x02000DBD RID: 3517
	public class AnimatorSetIntParameter : StateMachineBehaviour
	{
		// Token: 0x06012150 RID: 74064 RVA: 0x0048C7C0 File Offset: 0x0048A9C0
		// Note: this type is marked as 'beforefieldinit'.
		static AnimatorSetIntParameter()
		{
			Il2CppClassPointerStore<AnimatorSetIntParameter>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Animation", "AnimatorSetIntParameter");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AnimatorSetIntParameter>.NativeClassPtr);
			AnimatorSetIntParameter.NativeFieldInfoPtr__parameterName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnimatorSetIntParameter>.NativeClassPtr, "_parameterName");
			AnimatorSetIntParameter.NativeFieldInfoPtr__value = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnimatorSetIntParameter>.NativeClassPtr, "_value");
			AnimatorSetIntParameter.NativeFieldInfoPtr__paramHash = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnimatorSetIntParameter>.NativeClassPtr, "_paramHash");
			AnimatorSetIntParameter.NativeMethodInfoPtr_Awake_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimatorSetIntParameter>.NativeClassPtr, 100699020);
			AnimatorSetIntParameter.NativeMethodInfoPtr_OnStateEnter_Public_Virtual_Void_Animator_AnimatorStateInfo_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimatorSetIntParameter>.NativeClassPtr, 100699021);
			AnimatorSetIntParameter.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimatorSetIntParameter>.NativeClassPtr, 100699022);
		}

		// Token: 0x06012151 RID: 74065 RVA: 0x0048C868 File Offset: 0x0048AA68
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Awake()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimatorSetIntParameter.NativeMethodInfoPtr_Awake_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06012152 RID: 74066 RVA: 0x0048C89C File Offset: 0x0048AA9C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 361911, XrefRangeEnd = 361913, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(animator);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref stateInfo;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref layerIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), AnimatorSetIntParameter.NativeMethodInfoPtr_OnStateEnter_Public_Virtual_Void_Animator_AnimatorStateInfo_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06012153 RID: 74067 RVA: 0x0048C908 File Offset: 0x0048AB08
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AnimatorSetIntParameter() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AnimatorSetIntParameter>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimatorSetIntParameter.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06012154 RID: 74068 RVA: 0x0009A1E2 File Offset: 0x000983E2
		public AnimatorSetIntParameter(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17005D38 RID: 23864
		// (get) Token: 0x06012155 RID: 74069 RVA: 0x0048C944 File Offset: 0x0048AB44
		// (set) Token: 0x06012156 RID: 74070 RVA: 0x0009A1EB File Offset: 0x000983EB
		public unsafe string _parameterName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnimatorSetIntParameter.NativeFieldInfoPtr__parameterName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnimatorSetIntParameter.NativeFieldInfoPtr__parameterName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17005D39 RID: 23865
		// (get) Token: 0x06012157 RID: 74071 RVA: 0x0048C96C File Offset: 0x0048AB6C
		// (set) Token: 0x06012158 RID: 74072 RVA: 0x0009A20A File Offset: 0x0009840A
		public unsafe int _value
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnimatorSetIntParameter.NativeFieldInfoPtr__value);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnimatorSetIntParameter.NativeFieldInfoPtr__value)) = value;
			}
		}

		// Token: 0x17005D3A RID: 23866
		// (get) Token: 0x06012159 RID: 74073 RVA: 0x0048C994 File Offset: 0x0048AB94
		// (set) Token: 0x0601215A RID: 74074 RVA: 0x0009A225 File Offset: 0x00098425
		public unsafe int _paramHash
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnimatorSetIntParameter.NativeFieldInfoPtr__paramHash);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnimatorSetIntParameter.NativeFieldInfoPtr__paramHash)) = value;
			}
		}

		// Token: 0x0400BC2A RID: 48170
		private static readonly IntPtr NativeFieldInfoPtr__parameterName;

		// Token: 0x0400BC2B RID: 48171
		private static readonly IntPtr NativeFieldInfoPtr__value;

		// Token: 0x0400BC2C RID: 48172
		private static readonly IntPtr NativeFieldInfoPtr__paramHash;

		// Token: 0x0400BC2D RID: 48173
		private static readonly IntPtr NativeMethodInfoPtr_Awake_Private_Void_0;

		// Token: 0x0400BC2E RID: 48174
		private static readonly IntPtr NativeMethodInfoPtr_OnStateEnter_Public_Virtual_Void_Animator_AnimatorStateInfo_Int32_0;

		// Token: 0x0400BC2F RID: 48175
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
