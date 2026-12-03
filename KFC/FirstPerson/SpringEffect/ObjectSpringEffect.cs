using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine;

namespace Il2CppMonomiPark.KFC.FirstPerson.SpringEffect
{
	// Token: 0x0200033D RID: 829
	public class ObjectSpringEffect : FirstPersonSpringEffect
	{
		// Token: 0x0600488E RID: 18574 RVA: 0x001C9A98 File Offset: 0x001C7C98
		// Note: this type is marked as 'beforefieldinit'.
		static ObjectSpringEffect()
		{
			Il2CppClassPointerStore<ObjectSpringEffect>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.KFC.FirstPerson.SpringEffect", "ObjectSpringEffect");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ObjectSpringEffect>.NativeClassPtr);
			ObjectSpringEffect.NativeFieldInfoPtr__springEffectController = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectSpringEffect>.NativeClassPtr, "_springEffectController");
			ObjectSpringEffect.NativeFieldInfoPtr__springEffect = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectSpringEffect>.NativeClassPtr, "_springEffect");
			ObjectSpringEffect.NativeFieldInfoPtr__effectSwitch = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectSpringEffect>.NativeClassPtr, "_effectSwitch");
			ObjectSpringEffect.NativeFieldInfoPtr__timeProvider = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectSpringEffect>.NativeClassPtr, "_timeProvider");
			ObjectSpringEffect.NativeFieldInfoPtr__groundedStateProvider = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectSpringEffect>.NativeClassPtr, "_groundedStateProvider");
			ObjectSpringEffect.NativeFieldInfoPtr__velocityProvider = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectSpringEffect>.NativeClassPtr, "_velocityProvider");
			ObjectSpringEffect.NativeFieldInfoPtr__characterInput = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectSpringEffect>.NativeClassPtr, "_characterInput");
			ObjectSpringEffect.NativeFieldInfoPtr__previousBobSpeed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectSpringEffect>.NativeClassPtr, "_previousBobSpeed");
			ObjectSpringEffect.NativeFieldInfoPtr__currentBobVerticalOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectSpringEffect>.NativeClassPtr, "_currentBobVerticalOffset");
			ObjectSpringEffect.NativeFieldInfoPtr__previousBobVerticalOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectSpringEffect>.NativeClassPtr, "_previousBobVerticalOffset");
			ObjectSpringEffect.NativeFieldInfoPtr__bobWasElevating = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectSpringEffect>.NativeClassPtr, "_bobWasElevating");
			ObjectSpringEffect.NativeFieldInfoPtr__cachedTransform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectSpringEffect>.NativeClassPtr, "_cachedTransform");
			ObjectSpringEffect.NativeFieldInfoPtr__lastObjectPosition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectSpringEffect>.NativeClassPtr, "_lastObjectPosition");
			ObjectSpringEffect.NativeFieldInfoPtr__lastObjectRotation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectSpringEffect>.NativeClassPtr, "_lastObjectRotation");
			ObjectSpringEffect.NativeFieldInfoPtr__timeOfLastFixedUpdate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectSpringEffect>.NativeClassPtr, "_timeOfLastFixedUpdate");
			ObjectSpringEffect.NativeMethodInfoPtr_get_Transform_Private_get_Transform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectSpringEffect>.NativeClassPtr, 100673576);
			ObjectSpringEffect.NativeMethodInfoPtr_OnEnable_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectSpringEffect>.NativeClassPtr, 100673577);
			ObjectSpringEffect.NativeMethodInfoPtr_OnDisable_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectSpringEffect>.NativeClassPtr, 100673578);
			ObjectSpringEffect.NativeMethodInfoPtr_Initialize_Public_Void_ObjectSpringEffectDefinition_ITimeProvider_IGroundedStateProvider_IVelocityProvider_ICharacterInput_SpringEffectSwitchDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectSpringEffect>.NativeClassPtr, 100673579);
			ObjectSpringEffect.NativeMethodInfoPtr_SetSpringDefinition_Public_Void_ObjectSpringEffectDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectSpringEffect>.NativeClassPtr, 100673580);
			ObjectSpringEffect.NativeMethodInfoPtr_FixedUpdate_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectSpringEffect>.NativeClassPtr, 100673581);
			ObjectSpringEffect.NativeMethodInfoPtr_LateUpdate_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectSpringEffect>.NativeClassPtr, 100673582);
			ObjectSpringEffect.NativeMethodInfoPtr_Tick_Protected_Virtual_Void_ITimeProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectSpringEffect>.NativeClassPtr, 100673583);
			ObjectSpringEffect.NativeMethodInfoPtr_SmoothMovement_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectSpringEffect>.NativeClassPtr, 100673584);
			ObjectSpringEffect.NativeMethodInfoPtr_UpdateBob_Private_Void_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectSpringEffect>.NativeClassPtr, 100673585);
			ObjectSpringEffect.NativeMethodInfoPtr_UpdateSway_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectSpringEffect>.NativeClassPtr, 100673586);
			ObjectSpringEffect.NativeMethodInfoPtr_UpdateStep_Private_Void_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectSpringEffect>.NativeClassPtr, 100673587);
			ObjectSpringEffect.NativeMethodInfoPtr_UpdateCameraLag_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectSpringEffect>.NativeClassPtr, 100673588);
			ObjectSpringEffect.NativeMethodInfoPtr_OnGroundedStateChanged_Protected_Virtual_Void_GroundedStateChangeEventInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectSpringEffect>.NativeClassPtr, 100673589);
			ObjectSpringEffect.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectSpringEffect>.NativeClassPtr, 100673590);
		}

		// Token: 0x1700170E RID: 5902
		// (get) Token: 0x0600488F RID: 18575 RVA: 0x001C9D20 File Offset: 0x001C7F20
		public unsafe Transform Transform
		{
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 120203, RefRangeEnd = 120209, XrefRangeStart = 120197, XrefRangeEnd = 120203, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectSpringEffect.NativeMethodInfoPtr_get_Transform_Private_get_Transform_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr3) : null;
			}
		}

		// Token: 0x06004890 RID: 18576 RVA: 0x001C9D60 File Offset: 0x001C7F60
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 120209, XrefRangeEnd = 120215, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnEnable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectSpringEffect.NativeMethodInfoPtr_OnEnable_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004891 RID: 18577 RVA: 0x001C9D94 File Offset: 0x001C7F94
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 120215, XrefRangeEnd = 120224, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDisable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectSpringEffect.NativeMethodInfoPtr_OnDisable_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004892 RID: 18578 RVA: 0x001C9DC8 File Offset: 0x001C7FC8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 120224, XrefRangeEnd = 120242, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Initialize(ObjectSpringEffectDefinition defaultDefinition, ITimeProvider time, IGroundedStateProvider grounded, IVelocityProvider velocity, ICharacterInput input, SpringEffectSwitchDefinition effect)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(defaultDefinition);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(time);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(grounded);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(velocity);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(input);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(effect);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectSpringEffect.NativeMethodInfoPtr_Initialize_Public_Void_ObjectSpringEffectDefinition_ITimeProvider_IGroundedStateProvider_IVelocityProvider_ICharacterInput_SpringEffectSwitchDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004893 RID: 18579 RVA: 0x001C9E68 File Offset: 0x001C8068
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetSpringDefinition(ObjectSpringEffectDefinition definition)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(definition);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectSpringEffect.NativeMethodInfoPtr_SetSpringDefinition_Public_Void_ObjectSpringEffectDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004894 RID: 18580 RVA: 0x001C9EAC File Offset: 0x001C80AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 120242, XrefRangeEnd = 120248, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void FixedUpdate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectSpringEffect.NativeMethodInfoPtr_FixedUpdate_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004895 RID: 18581 RVA: 0x001C9EE0 File Offset: 0x001C80E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 120248, XrefRangeEnd = 120249, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void LateUpdate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectSpringEffect.NativeMethodInfoPtr_LateUpdate_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004896 RID: 18582 RVA: 0x001C9F14 File Offset: 0x001C8114
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 120249, XrefRangeEnd = 120314, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Tick(ITimeProvider time)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(time);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ObjectSpringEffect.NativeMethodInfoPtr_Tick_Protected_Virtual_Void_ITimeProvider_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004897 RID: 18583 RVA: 0x001C9F64 File Offset: 0x001C8164
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 120324, RefRangeEnd = 120325, XrefRangeStart = 120314, XrefRangeEnd = 120324, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SmoothMovement()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectSpringEffect.NativeMethodInfoPtr_SmoothMovement_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004898 RID: 18584 RVA: 0x001C9F98 File Offset: 0x001C8198
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 120353, RefRangeEnd = 120354, XrefRangeStart = 120325, XrefRangeEnd = 120353, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateBob(double totalTime)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref totalTime;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectSpringEffect.NativeMethodInfoPtr_UpdateBob_Private_Void_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004899 RID: 18585 RVA: 0x001C9FD8 File Offset: 0x001C81D8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 120381, RefRangeEnd = 120382, XrefRangeStart = 120354, XrefRangeEnd = 120381, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateSway()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectSpringEffect.NativeMethodInfoPtr_UpdateSway_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600489A RID: 18586 RVA: 0x001CA00C File Offset: 0x001C820C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 120399, RefRangeEnd = 120400, XrefRangeStart = 120382, XrefRangeEnd = 120399, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateStep(double totalTime)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref totalTime;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectSpringEffect.NativeMethodInfoPtr_UpdateStep_Private_Void_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600489B RID: 18587 RVA: 0x001CA04C File Offset: 0x001C824C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 120418, RefRangeEnd = 120419, XrefRangeStart = 120400, XrefRangeEnd = 120418, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateCameraLag()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectSpringEffect.NativeMethodInfoPtr_UpdateCameraLag_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600489C RID: 18588 RVA: 0x001CA080 File Offset: 0x001C8280
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 120419, XrefRangeEnd = 120437, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnGroundedStateChanged(GroundedStateChangeEventInfo eventInfo)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(eventInfo);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ObjectSpringEffect.NativeMethodInfoPtr_OnGroundedStateChanged_Protected_Virtual_Void_GroundedStateChangeEventInfo_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600489D RID: 18589 RVA: 0x001CA0D0 File Offset: 0x001C82D0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 120437, XrefRangeEnd = 120442, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObjectSpringEffect() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ObjectSpringEffect>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectSpringEffect.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600489E RID: 18590 RVA: 0x00026B6B File Offset: 0x00024D6B
		public ObjectSpringEffect(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x170016FF RID: 5887
		// (get) Token: 0x0600489F RID: 18591 RVA: 0x001CA10C File Offset: 0x001C830C
		// (set) Token: 0x060048A0 RID: 18592 RVA: 0x00026B74 File Offset: 0x00024D74
		public unsafe SpringEffectController _springEffectController
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectSpringEffect.NativeFieldInfoPtr__springEffectController);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SpringEffectController>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectSpringEffect.NativeFieldInfoPtr__springEffectController), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001700 RID: 5888
		// (get) Token: 0x060048A1 RID: 18593 RVA: 0x001CA13C File Offset: 0x001C833C
		// (set) Token: 0x060048A2 RID: 18594 RVA: 0x00026B93 File Offset: 0x00024D93
		public unsafe ObjectSpringEffectDefinition _springEffect
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectSpringEffect.NativeFieldInfoPtr__springEffect);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ObjectSpringEffectDefinition>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectSpringEffect.NativeFieldInfoPtr__springEffect), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001701 RID: 5889
		// (get) Token: 0x060048A3 RID: 18595 RVA: 0x001CA16C File Offset: 0x001C836C
		// (set) Token: 0x060048A4 RID: 18596 RVA: 0x00026BB2 File Offset: 0x00024DB2
		public unsafe SpringEffectSwitchDefinition _effectSwitch
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectSpringEffect.NativeFieldInfoPtr__effectSwitch);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SpringEffectSwitchDefinition>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectSpringEffect.NativeFieldInfoPtr__effectSwitch), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001702 RID: 5890
		// (get) Token: 0x060048A5 RID: 18597 RVA: 0x001CA19C File Offset: 0x001C839C
		// (set) Token: 0x060048A6 RID: 18598 RVA: 0x00026BD1 File Offset: 0x00024DD1
		public unsafe ITimeProvider _timeProvider
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectSpringEffect.NativeFieldInfoPtr__timeProvider);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ITimeProvider>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectSpringEffect.NativeFieldInfoPtr__timeProvider), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001703 RID: 5891
		// (get) Token: 0x060048A7 RID: 18599 RVA: 0x001CA1CC File Offset: 0x001C83CC
		// (set) Token: 0x060048A8 RID: 18600 RVA: 0x00026BF0 File Offset: 0x00024DF0
		public unsafe IGroundedStateProvider _groundedStateProvider
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectSpringEffect.NativeFieldInfoPtr__groundedStateProvider);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IGroundedStateProvider>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectSpringEffect.NativeFieldInfoPtr__groundedStateProvider), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001704 RID: 5892
		// (get) Token: 0x060048A9 RID: 18601 RVA: 0x001CA1FC File Offset: 0x001C83FC
		// (set) Token: 0x060048AA RID: 18602 RVA: 0x00026C0F File Offset: 0x00024E0F
		public unsafe IVelocityProvider _velocityProvider
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectSpringEffect.NativeFieldInfoPtr__velocityProvider);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IVelocityProvider>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectSpringEffect.NativeFieldInfoPtr__velocityProvider), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001705 RID: 5893
		// (get) Token: 0x060048AB RID: 18603 RVA: 0x001CA22C File Offset: 0x001C842C
		// (set) Token: 0x060048AC RID: 18604 RVA: 0x00026C2E File Offset: 0x00024E2E
		public unsafe ICharacterInput _characterInput
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectSpringEffect.NativeFieldInfoPtr__characterInput);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ICharacterInput>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectSpringEffect.NativeFieldInfoPtr__characterInput), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001706 RID: 5894
		// (get) Token: 0x060048AD RID: 18605 RVA: 0x001CA25C File Offset: 0x001C845C
		// (set) Token: 0x060048AE RID: 18606 RVA: 0x00026C4D File Offset: 0x00024E4D
		public unsafe float _previousBobSpeed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectSpringEffect.NativeFieldInfoPtr__previousBobSpeed);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectSpringEffect.NativeFieldInfoPtr__previousBobSpeed)) = value;
			}
		}

		// Token: 0x17001707 RID: 5895
		// (get) Token: 0x060048AF RID: 18607 RVA: 0x001CA284 File Offset: 0x001C8484
		// (set) Token: 0x060048B0 RID: 18608 RVA: 0x00026C68 File Offset: 0x00024E68
		public unsafe float _currentBobVerticalOffset
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectSpringEffect.NativeFieldInfoPtr__currentBobVerticalOffset);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectSpringEffect.NativeFieldInfoPtr__currentBobVerticalOffset)) = value;
			}
		}

		// Token: 0x17001708 RID: 5896
		// (get) Token: 0x060048B1 RID: 18609 RVA: 0x001CA2AC File Offset: 0x001C84AC
		// (set) Token: 0x060048B2 RID: 18610 RVA: 0x00026C83 File Offset: 0x00024E83
		public unsafe float _previousBobVerticalOffset
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectSpringEffect.NativeFieldInfoPtr__previousBobVerticalOffset);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectSpringEffect.NativeFieldInfoPtr__previousBobVerticalOffset)) = value;
			}
		}

		// Token: 0x17001709 RID: 5897
		// (get) Token: 0x060048B3 RID: 18611 RVA: 0x001CA2D4 File Offset: 0x001C84D4
		// (set) Token: 0x060048B4 RID: 18612 RVA: 0x00026C9E File Offset: 0x00024E9E
		public unsafe bool _bobWasElevating
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectSpringEffect.NativeFieldInfoPtr__bobWasElevating);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectSpringEffect.NativeFieldInfoPtr__bobWasElevating)) = value;
			}
		}

		// Token: 0x1700170A RID: 5898
		// (get) Token: 0x060048B5 RID: 18613 RVA: 0x001CA2FC File Offset: 0x001C84FC
		// (set) Token: 0x060048B6 RID: 18614 RVA: 0x00026CB9 File Offset: 0x00024EB9
		public unsafe Transform _cachedTransform
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectSpringEffect.NativeFieldInfoPtr__cachedTransform);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectSpringEffect.NativeFieldInfoPtr__cachedTransform), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700170B RID: 5899
		// (get) Token: 0x060048B7 RID: 18615 RVA: 0x001CA32C File Offset: 0x001C852C
		// (set) Token: 0x060048B8 RID: 18616 RVA: 0x00026CD8 File Offset: 0x00024ED8
		public unsafe Vector3 _lastObjectPosition
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectSpringEffect.NativeFieldInfoPtr__lastObjectPosition);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectSpringEffect.NativeFieldInfoPtr__lastObjectPosition)) = value;
			}
		}

		// Token: 0x1700170C RID: 5900
		// (get) Token: 0x060048B9 RID: 18617 RVA: 0x001CA354 File Offset: 0x001C8554
		// (set) Token: 0x060048BA RID: 18618 RVA: 0x00026CF3 File Offset: 0x00024EF3
		public unsafe Quaternion _lastObjectRotation
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectSpringEffect.NativeFieldInfoPtr__lastObjectRotation);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectSpringEffect.NativeFieldInfoPtr__lastObjectRotation)) = value;
			}
		}

		// Token: 0x1700170D RID: 5901
		// (get) Token: 0x060048BB RID: 18619 RVA: 0x001CA37C File Offset: 0x001C857C
		// (set) Token: 0x060048BC RID: 18620 RVA: 0x00026D0E File Offset: 0x00024F0E
		public unsafe double _timeOfLastFixedUpdate
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectSpringEffect.NativeFieldInfoPtr__timeOfLastFixedUpdate);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectSpringEffect.NativeFieldInfoPtr__timeOfLastFixedUpdate)) = value;
			}
		}

		// Token: 0x04003091 RID: 12433
		private static readonly IntPtr NativeFieldInfoPtr__springEffectController;

		// Token: 0x04003092 RID: 12434
		private static readonly IntPtr NativeFieldInfoPtr__springEffect;

		// Token: 0x04003093 RID: 12435
		private static readonly IntPtr NativeFieldInfoPtr__effectSwitch;

		// Token: 0x04003094 RID: 12436
		private static readonly IntPtr NativeFieldInfoPtr__timeProvider;

		// Token: 0x04003095 RID: 12437
		private static readonly IntPtr NativeFieldInfoPtr__groundedStateProvider;

		// Token: 0x04003096 RID: 12438
		private static readonly IntPtr NativeFieldInfoPtr__velocityProvider;

		// Token: 0x04003097 RID: 12439
		private static readonly IntPtr NativeFieldInfoPtr__characterInput;

		// Token: 0x04003098 RID: 12440
		private static readonly IntPtr NativeFieldInfoPtr__previousBobSpeed;

		// Token: 0x04003099 RID: 12441
		private static readonly IntPtr NativeFieldInfoPtr__currentBobVerticalOffset;

		// Token: 0x0400309A RID: 12442
		private static readonly IntPtr NativeFieldInfoPtr__previousBobVerticalOffset;

		// Token: 0x0400309B RID: 12443
		private static readonly IntPtr NativeFieldInfoPtr__bobWasElevating;

		// Token: 0x0400309C RID: 12444
		private static readonly IntPtr NativeFieldInfoPtr__cachedTransform;

		// Token: 0x0400309D RID: 12445
		private static readonly IntPtr NativeFieldInfoPtr__lastObjectPosition;

		// Token: 0x0400309E RID: 12446
		private static readonly IntPtr NativeFieldInfoPtr__lastObjectRotation;

		// Token: 0x0400309F RID: 12447
		private static readonly IntPtr NativeFieldInfoPtr__timeOfLastFixedUpdate;

		// Token: 0x040030A0 RID: 12448
		private static readonly IntPtr NativeMethodInfoPtr_get_Transform_Private_get_Transform_0;

		// Token: 0x040030A1 RID: 12449
		private static readonly IntPtr NativeMethodInfoPtr_OnEnable_Private_Void_0;

		// Token: 0x040030A2 RID: 12450
		private static readonly IntPtr NativeMethodInfoPtr_OnDisable_Private_Void_0;

		// Token: 0x040030A3 RID: 12451
		private static readonly IntPtr NativeMethodInfoPtr_Initialize_Public_Void_ObjectSpringEffectDefinition_ITimeProvider_IGroundedStateProvider_IVelocityProvider_ICharacterInput_SpringEffectSwitchDefinition_0;

		// Token: 0x040030A4 RID: 12452
		private static readonly IntPtr NativeMethodInfoPtr_SetSpringDefinition_Public_Void_ObjectSpringEffectDefinition_0;

		// Token: 0x040030A5 RID: 12453
		private static readonly IntPtr NativeMethodInfoPtr_FixedUpdate_Private_Void_0;

		// Token: 0x040030A6 RID: 12454
		private static readonly IntPtr NativeMethodInfoPtr_LateUpdate_Private_Void_0;

		// Token: 0x040030A7 RID: 12455
		private static readonly IntPtr NativeMethodInfoPtr_Tick_Protected_Virtual_Void_ITimeProvider_0;

		// Token: 0x040030A8 RID: 12456
		private static readonly IntPtr NativeMethodInfoPtr_SmoothMovement_Private_Void_0;

		// Token: 0x040030A9 RID: 12457
		private static readonly IntPtr NativeMethodInfoPtr_UpdateBob_Private_Void_Double_0;

		// Token: 0x040030AA RID: 12458
		private static readonly IntPtr NativeMethodInfoPtr_UpdateSway_Private_Void_0;

		// Token: 0x040030AB RID: 12459
		private static readonly IntPtr NativeMethodInfoPtr_UpdateStep_Private_Void_Double_0;

		// Token: 0x040030AC RID: 12460
		private static readonly IntPtr NativeMethodInfoPtr_UpdateCameraLag_Private_Void_0;

		// Token: 0x040030AD RID: 12461
		private static readonly IntPtr NativeMethodInfoPtr_OnGroundedStateChanged_Protected_Virtual_Void_GroundedStateChangeEventInfo_0;

		// Token: 0x040030AE RID: 12462
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
