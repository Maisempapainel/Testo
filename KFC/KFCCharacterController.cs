using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppKinematicCharacterController;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Reflection;
using UnityEngine;

namespace Il2CppMonomiPark.KFC
{
	// Token: 0x02000334 RID: 820
	public class KFCCharacterController : MonoBehaviour
	{
		// Token: 0x06004764 RID: 18276 RVA: 0x001C5578 File Offset: 0x001C3778
		// Note: this type is marked as 'beforefieldinit'.
		static KFCCharacterController()
		{
			Il2CppClassPointerStore<KFCCharacterController>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.KFC", "KFCCharacterController");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<KFCCharacterController>.NativeClassPtr);
			KFCCharacterController.NativeFieldInfoPtr__parameters = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KFCCharacterController>.NativeClassPtr, "_parameters");
			KFCCharacterController.NativeFieldInfoPtr__ignoredColliders = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KFCCharacterController>.NativeClassPtr, "_ignoredColliders");
			KFCCharacterController.NativeFieldInfoPtr__externallyAddedForceThisFrame = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KFCCharacterController>.NativeClassPtr, "_externallyAddedForceThisFrame");
			KFCCharacterController.NativeFieldInfoPtr__externallyAddedForceOverFrames = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KFCCharacterController>.NativeClassPtr, "_externallyAddedForceOverFrames");
			KFCCharacterController.NativeFieldInfoPtr__motor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KFCCharacterController>.NativeClassPtr, "_motor");
			KFCCharacterController.NativeFieldInfoPtr_AbilityBehaviors = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KFCCharacterController>.NativeClassPtr, "AbilityBehaviors");
			KFCCharacterController.NativeFieldInfoPtr_MaxHeight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KFCCharacterController>.NativeClassPtr, "MaxHeight");
			KFCCharacterController.NativeFieldInfoPtr_GroundStateChangeEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KFCCharacterController>.NativeClassPtr, "GroundStateChangeEvent");
			KFCCharacterController.NativeFieldInfoPtr__currentTimeOverride = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KFCCharacterController>.NativeClassPtr, "_currentTimeOverride");
			KFCCharacterController.NativeFieldInfoPtr__deltaTimeOverride = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KFCCharacterController>.NativeClassPtr, "_deltaTimeOverride");
			KFCCharacterController.NativeFieldInfoPtr__fixedDeltaTimeOverride = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KFCCharacterController>.NativeClassPtr, "_fixedDeltaTimeOverride");
			KFCCharacterController.NativeFieldInfoPtr_LookVector = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KFCCharacterController>.NativeClassPtr, "LookVector");
			KFCCharacterController.NativeFieldInfoPtr_MovementVector = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KFCCharacterController>.NativeClassPtr, "MovementVector");
			KFCCharacterController.NativeFieldInfoPtr__gravityMagnitude = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KFCCharacterController>.NativeClassPtr, "_gravityMagnitude");
			KFCCharacterController.NativeFieldInfoPtr__GravityAmount_k__BackingField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KFCCharacterController>.NativeClassPtr, "<GravityAmount>k__BackingField");
			KFCCharacterController.NativeFieldInfoPtr__BypassGravity_k__BackingField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KFCCharacterController>.NativeClassPtr, "<BypassGravity>k__BackingField");
			KFCCharacterController.NativeFieldInfoPtr__InputVector_k__BackingField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KFCCharacterController>.NativeClassPtr, "<InputVector>k__BackingField");
			KFCCharacterController.NativeFieldInfoPtr__local_stepOnListeners = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KFCCharacterController>.NativeClassPtr, "_local_stepOnListeners");
			KFCCharacterController.NativeFieldInfoPtr__local_collisionListeners = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KFCCharacterController>.NativeClassPtr, "_local_collisionListeners");
			KFCCharacterController.NativeFieldInfoPtr__local_hits = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KFCCharacterController>.NativeClassPtr, "_local_hits");
			KFCCharacterController.NativeMethodInfoPtr_add_GroundStateChangeEvent_Private_add_Void_GroundedStateChangeHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KFCCharacterController>.NativeClassPtr, 100673428);
			KFCCharacterController.NativeMethodInfoPtr_remove_GroundStateChangeEvent_Private_rem_Void_GroundedStateChangeHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KFCCharacterController>.NativeClassPtr, 100673429);
			KFCCharacterController.NativeMethodInfoPtr_add_OnGroundedStateChanged_Public_Virtual_Final_New_add_Void_GroundedStateChangeHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KFCCharacterController>.NativeClassPtr, 100673430);
			KFCCharacterController.NativeMethodInfoPtr_remove_OnGroundedStateChanged_Public_Virtual_Final_New_rem_Void_GroundedStateChangeHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KFCCharacterController>.NativeClassPtr, 100673431);
			KFCCharacterController.NativeMethodInfoPtr_get_Motor_Public_get_KinematicCharacterMotor_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KFCCharacterController>.NativeClassPtr, 100673432);
			KFCCharacterController.NativeMethodInfoPtr_get_CurrentTime_Public_Virtual_Final_New_get_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KFCCharacterController>.NativeClassPtr, 100673433);
			KFCCharacterController.NativeMethodInfoPtr_get_DeltaTime_Public_Virtual_Final_New_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KFCCharacterController>.NativeClassPtr, 100673434);
			KFCCharacterController.NativeMethodInfoPtr_get_FixedDeltaTime_Public_Virtual_Final_New_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KFCCharacterController>.NativeClassPtr, 100673435);
			KFCCharacterController.NativeMethodInfoPtr_get_Gravity_Private_get_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KFCCharacterController>.NativeClassPtr, 100673436);
			KFCCharacterController.NativeMethodInfoPtr_get_GravityMagnitude_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KFCCharacterController>.NativeClassPtr, 100673437);
			KFCCharacterController.NativeMethodInfoPtr_set_GravityMagnitude_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KFCCharacterController>.NativeClassPtr, 100673438);
			KFCCharacterController.NativeMethodInfoPtr_get_GravityAmount_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KFCCharacterController>.NativeClassPtr, 100673439);
			KFCCharacterController.NativeMethodInfoPtr_set_GravityAmount_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KFCCharacterController>.NativeClassPtr, 100673440);
			KFCCharacterController.NativeMethodInfoPtr_get_BypassGravity_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KFCCharacterController>.NativeClassPtr, 100673441);
			KFCCharacterController.NativeMethodInfoPtr_set_BypassGravity_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KFCCharacterController>.NativeClassPtr, 100673442);
			KFCCharacterController.NativeMethodInfoPtr_get_IsGrounded_Public_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KFCCharacterController>.NativeClassPtr, 100673443);
			KFCCharacterController.NativeMethodInfoPtr_get_CharacterUp_Public_get_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KFCCharacterController>.NativeClassPtr, 100673444);
			KFCCharacterController.NativeMethodInfoPtr_get_Position_Public_Virtual_New_get_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KFCCharacterController>.NativeClassPtr, 100673445);
			KFCCharacterController.NativeMethodInfoPtr_set_Position_Public_Virtual_New_set_Void_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KFCCharacterController>.NativeClassPtr, 100673446);
			KFCCharacterController.NativeMethodInfoPtr_get_Rotation_Public_Virtual_New_get_Quaternion_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KFCCharacterController>.NativeClassPtr, 100673447);
			KFCCharacterController.NativeMethodInfoPtr_set_Rotation_Public_Virtual_New_set_Void_Quaternion_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KFCCharacterController>.NativeClassPtr, 100673448);
			KFCCharacterController.NativeMethodInfoPtr_get_Velocity_Public_Virtual_Final_New_get_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KFCCharacterController>.NativeClassPtr, 100673449);
			KFCCharacterController.NativeMethodInfoPtr_get_LocalVelocity_Public_Virtual_Final_New_get_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KFCCharacterController>.NativeClassPtr, 100673450);
			KFCCharacterController.NativeMethodInfoPtr_get_InputVector_Protected_get_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KFCCharacterController>.NativeClassPtr, 100673451);
			KFCCharacterController.NativeMethodInfoPtr_set_InputVector_Protected_set_Void_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KFCCharacterController>.NativeClassPtr, 100673452);
			KFCCharacterController.NativeMethodInfoPtr_Awake_Protected_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KFCCharacterController>.NativeClassPtr, 100673453);
			KFCCharacterController.NativeMethodInfoPtr_OnEnable_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KFCCharacterController>.NativeClassPtr, 100673454);
			KFCCharacterController.NativeMethodInfoPtr_OnDisable_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KFCCharacterController>.NativeClassPtr, 100673455);
			KFCCharacterController.NativeMethodInfoPtr_SetTimeOverrideEnabled_Public_Void_Boolean_Nullable_1_Single_Nullable_1_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KFCCharacterController>.NativeClassPtr, 100673456);
			KFCCharacterController.NativeMethodInfoPtr_IncrementCurrentTimeOverride_Public_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KFCCharacterController>.NativeClassPtr, 100673457);
			KFCCharacterController.NativeMethodInfoPtr_InitializeMotor_Protected_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KFCCharacterController>.NativeClassPtr, 100673458);
			KFCCharacterController.NativeMethodInfoPtr_InitializeAbilities_Protected_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KFCCharacterController>.NativeClassPtr, 100673459);
			KFCCharacterController.NativeMethodInfoPtr_UpdateRotation_Public_Virtual_Final_New_Void_byref_Quaternion_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KFCCharacterController>.NativeClassPtr, 100673460);
			KFCCharacterController.NativeMethodInfoPtr_UpdateVelocity_Public_Virtual_Final_New_Void_byref_Vector3_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KFCCharacterController>.NativeClassPtr, 100673461);
			KFCCharacterController.NativeMethodInfoPtr_HandleStablyGroundedVelocity_Protected_Virtual_New_Void_byref_Vector3_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KFCCharacterController>.NativeClassPtr, 100673462);
			KFCCharacterController.NativeMethodInfoPtr_HandleStablyGroundedDrag_Protected_Virtual_New_Void_byref_Vector3_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KFCCharacterController>.NativeClassPtr, 100673463);
			KFCCharacterController.NativeMethodInfoPtr_HandleHorizontalAirborneMovement_Protected_Virtual_New_Void_byref_Vector3_Single_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KFCCharacterController>.NativeClassPtr, 100673464);
			KFCCharacterController.NativeMethodInfoPtr_HandleAirborneDrag_Protected_Virtual_New_Void_byref_Vector3_Single_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KFCCharacterController>.NativeClassPtr, 100673465);
			KFCCharacterController.NativeMethodInfoPtr_HandleGravity_Protected_Virtual_New_Void_byref_Vector3_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KFCCharacterController>.NativeClassPtr, 100673466);
			KFCCharacterController.NativeMethodInfoPtr_ClampAirborneHorizontalVelocity_Protected_Virtual_New_Void_byref_Vector3_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KFCCharacterController>.NativeClassPtr, 100673467);
			KFCCharacterController.NativeMethodInfoPtr_HandleGroundOnAirborneMovement_Protected_Virtual_New_Void_byref_Vector3_byref_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KFCCharacterController>.NativeClassPtr, 100673468);
			KFCCharacterController.NativeMethodInfoPtr_BeforeCharacterUpdate_Public_Virtual_Final_New_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KFCCharacterController>.NativeClassPtr, 100673469);
			KFCCharacterController.NativeMethodInfoPtr_PostGroundingUpdate_Public_Virtual_Final_New_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KFCCharacterController>.NativeClassPtr, 100673470);
			KFCCharacterController.NativeMethodInfoPtr_AfterCharacterUpdate_Public_Virtual_Final_New_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KFCCharacterController>.NativeClassPtr, 100673471);
			KFCCharacterController.NativeMethodInfoPtr_IsColliderValidForCollisions_Public_Virtual_New_Boolean_Collider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KFCCharacterController>.NativeClassPtr, 100673472);
			KFCCharacterController.NativeMethodInfoPtr_OnGroundHit_Public_Virtual_Final_New_Void_Collider_Vector3_Vector3_byref_HitStabilityReport_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KFCCharacterController>.NativeClassPtr, 100673473);
			KFCCharacterController.NativeMethodInfoPtr_OnMovementHit_Public_Virtual_Final_New_Void_Collider_Vector3_Vector3_byref_HitStabilityReport_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KFCCharacterController>.NativeClassPtr, 100673474);
			KFCCharacterController.NativeMethodInfoPtr_ProcessHitStabilityReport_Public_Virtual_Final_New_Void_Collider_Vector3_Vector3_Vector3_Quaternion_byref_HitStabilityReport_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KFCCharacterController>.NativeClassPtr, 100673475);
			KFCCharacterController.NativeMethodInfoPtr_OnDiscreteCollisionDetected_Public_Virtual_Final_New_Void_Collider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KFCCharacterController>.NativeClassPtr, 100673476);
			KFCCharacterController.NativeMethodInfoPtr_GetAbility_Public_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KFCCharacterController>.NativeClassPtr, 100673477);
			KFCCharacterController.NativeMethodInfoPtr_UpdateAnimator_Protected_Virtual_New_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KFCCharacterController>.NativeClassPtr, 100673478);
			KFCCharacterController.NativeMethodInfoPtr_UpdateAbilities_Private_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KFCCharacterController>.NativeClassPtr, 100673479);
			KFCCharacterController.NativeMethodInfoPtr_ForceStopAbilities_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KFCCharacterController>.NativeClassPtr, 100673480);
			KFCCharacterController.NativeMethodInfoPtr_TryStopAbilities_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KFCCharacterController>.NativeClassPtr, 100673481);
			KFCCharacterController.NativeMethodInfoPtr_TryStartAbilities_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KFCCharacterController>.NativeClassPtr, 100673482);
			KFCCharacterController.NativeMethodInfoPtr_TryStopAbility_Private_Void_IAbilityBehavior_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KFCCharacterController>.NativeClassPtr, 100673483);
			KFCCharacterController.NativeMethodInfoPtr_TryStartAbility_Private_Void_IAbilityBehavior_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KFCCharacterController>.NativeClassPtr, 100673484);
			KFCCharacterController.NativeMethodInfoPtr_LateUpdateActiveAbilities_Private_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KFCCharacterController>.NativeClassPtr, 100673485);
			KFCCharacterController.NativeMethodInfoPtr_AddForce_Public_Virtual_Final_New_Void_Vector3_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KFCCharacterController>.NativeClassPtr, 100673486);
			KFCCharacterController.NativeMethodInfoPtr_ResetVelocity_Public_Virtual_Final_New_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KFCCharacterController>.NativeClassPtr, 100673487);
			KFCCharacterController.NativeMethodInfoPtr_UpdateVelocityWithExternalForces_Private_Void_byref_Vector3_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KFCCharacterController>.NativeClassPtr, 100673488);
			KFCCharacterController.NativeMethodInfoPtr_UpdateVelocityForActiveAbilities_Private_Void_byref_Vector3_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KFCCharacterController>.NativeClassPtr, 100673489);
			KFCCharacterController.NativeMethodInfoPtr_EnableAbilities_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KFCCharacterController>.NativeClassPtr, 100673490);
			KFCCharacterController.NativeMethodInfoPtr_DisableAbilities_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KFCCharacterController>.NativeClassPtr, 100673491);
			KFCCharacterController.NativeMethodInfoPtr_UpdateMovementAndLookVectors_Public_Void_Vector2_Quaternion_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KFCCharacterController>.NativeClassPtr, 100673492);
			KFCCharacterController.NativeMethodInfoPtr_HasCollisionInGivenDirectionAndDistance_Public_Boolean_Vector3_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KFCCharacterController>.NativeClassPtr, 100673493);
			KFCCharacterController.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KFCCharacterController>.NativeClassPtr, 100673494);
		}

		// Token: 0x06004765 RID: 18277 RVA: 0x001C5C74 File Offset: 0x001C3E74
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 119358, RefRangeEnd = 119362, XrefRangeStart = 119354, XrefRangeEnd = 119358, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_GroundStateChangeEvent(IGroundedStateProvider.GroundedStateChangeHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KFCCharacterController.NativeMethodInfoPtr_add_GroundStateChangeEvent_Private_add_Void_GroundedStateChangeHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004766 RID: 18278 RVA: 0x001C5CB8 File Offset: 0x001C3EB8
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 119366, RefRangeEnd = 119369, XrefRangeStart = 119362, XrefRangeEnd = 119366, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_GroundStateChangeEvent(IGroundedStateProvider.GroundedStateChangeHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KFCCharacterController.NativeMethodInfoPtr_remove_GroundStateChangeEvent_Private_rem_Void_GroundedStateChangeHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004767 RID: 18279 RVA: 0x001C5CFC File Offset: 0x001C3EFC
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 119358, RefRangeEnd = 119362, XrefRangeStart = 119358, XrefRangeEnd = 119362, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void add_OnGroundedStateChanged(IGroundedStateProvider.GroundedStateChangeHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KFCCharacterController.NativeMethodInfoPtr_add_OnGroundedStateChanged_Public_Virtual_Final_New_add_Void_GroundedStateChangeHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004768 RID: 18280 RVA: 0x001C5D40 File Offset: 0x001C3F40
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 119366, RefRangeEnd = 119369, XrefRangeStart = 119366, XrefRangeEnd = 119369, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void remove_OnGroundedStateChanged(IGroundedStateProvider.GroundedStateChangeHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KFCCharacterController.NativeMethodInfoPtr_remove_OnGroundedStateChanged_Public_Virtual_Final_New_rem_Void_GroundedStateChangeHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170016A5 RID: 5797
		// (get) Token: 0x06004769 RID: 18281 RVA: 0x001C5D84 File Offset: 0x001C3F84
		public unsafe KinematicCharacterMotor Motor
		{
			[CallerCount(23)]
			[CachedScanResults(RefRangeStart = 119369, RefRangeEnd = 119392, XrefRangeStart = 119369, XrefRangeEnd = 119369, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KFCCharacterController.NativeMethodInfoPtr_get_Motor_Public_get_KinematicCharacterMotor_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<KinematicCharacterMotor>(intPtr3) : null;
			}
		}

		// Token: 0x170016A6 RID: 5798
		// (get) Token: 0x0600476A RID: 18282 RVA: 0x001C5DC4 File Offset: 0x001C3FC4
		public unsafe virtual double CurrentTime
		{
			[CallerCount(18)]
			[CachedScanResults(RefRangeStart = 119394, RefRangeEnd = 119412, XrefRangeStart = 119392, XrefRangeEnd = 119394, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KFCCharacterController.NativeMethodInfoPtr_get_CurrentTime_Public_Virtual_Final_New_get_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170016A7 RID: 5799
		// (get) Token: 0x0600476B RID: 18283 RVA: 0x001C5E00 File Offset: 0x001C4000
		public unsafe virtual float DeltaTime
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 119412, XrefRangeEnd = 119414, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KFCCharacterController.NativeMethodInfoPtr_get_DeltaTime_Public_Virtual_Final_New_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170016A8 RID: 5800
		// (get) Token: 0x0600476C RID: 18284 RVA: 0x001C5E3C File Offset: 0x001C403C
		public unsafe virtual float FixedDeltaTime
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 119416, RefRangeEnd = 119420, XrefRangeStart = 119414, XrefRangeEnd = 119416, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KFCCharacterController.NativeMethodInfoPtr_get_FixedDeltaTime_Public_Virtual_Final_New_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170016A9 RID: 5801
		// (get) Token: 0x0600476D RID: 18285 RVA: 0x001C5E78 File Offset: 0x001C4078
		public unsafe Vector3 Gravity
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 119420, XrefRangeEnd = 119422, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KFCCharacterController.NativeMethodInfoPtr_get_Gravity_Private_get_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170016AA RID: 5802
		// (get) Token: 0x0600476E RID: 18286 RVA: 0x001C5EB4 File Offset: 0x001C40B4
		// (set) Token: 0x0600476F RID: 18287 RVA: 0x001C5EF0 File Offset: 0x001C40F0
		public unsafe float GravityMagnitude
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 119430, RefRangeEnd = 119432, XrefRangeStart = 119422, XrefRangeEnd = 119430, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KFCCharacterController.NativeMethodInfoPtr_get_GravityMagnitude_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 119432, XrefRangeEnd = 119435, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KFCCharacterController.NativeMethodInfoPtr_set_GravityMagnitude_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x170016AB RID: 5803
		// (get) Token: 0x06004770 RID: 18288 RVA: 0x001C5F30 File Offset: 0x001C4130
		// (set) Token: 0x06004771 RID: 18289 RVA: 0x001C5F6C File Offset: 0x001C416C
		public unsafe float GravityAmount
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KFCCharacterController.NativeMethodInfoPtr_get_GravityAmount_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KFCCharacterController.NativeMethodInfoPtr_set_GravityAmount_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x170016AC RID: 5804
		// (get) Token: 0x06004772 RID: 18290 RVA: 0x001C5FAC File Offset: 0x001C41AC
		// (set) Token: 0x06004773 RID: 18291 RVA: 0x001C5FE8 File Offset: 0x001C41E8
		public unsafe bool BypassGravity
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KFCCharacterController.NativeMethodInfoPtr_get_BypassGravity_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KFCCharacterController.NativeMethodInfoPtr_set_BypassGravity_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x170016AD RID: 5805
		// (get) Token: 0x06004774 RID: 18292 RVA: 0x001C6028 File Offset: 0x001C4228
		public unsafe virtual bool IsGrounded
		{
			[CallerCount(12)]
			[CachedScanResults(RefRangeStart = 119435, RefRangeEnd = 119447, XrefRangeStart = 119435, XrefRangeEnd = 119435, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KFCCharacterController.NativeMethodInfoPtr_get_IsGrounded_Public_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170016AE RID: 5806
		// (get) Token: 0x06004775 RID: 18293 RVA: 0x001C6064 File Offset: 0x001C4264
		public unsafe Vector3 CharacterUp
		{
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 119447, RefRangeEnd = 119454, XrefRangeStart = 119447, XrefRangeEnd = 119447, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KFCCharacterController.NativeMethodInfoPtr_get_CharacterUp_Public_get_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170016AF RID: 5807
		// (get) Token: 0x06004776 RID: 18294 RVA: 0x001C60A0 File Offset: 0x001C42A0
		// (set) Token: 0x06004777 RID: 18295 RVA: 0x001C60E8 File Offset: 0x001C42E8
		public unsafe virtual Vector3 Position
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 119455, RefRangeEnd = 119456, XrefRangeStart = 119454, XrefRangeEnd = 119455, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), KFCCharacterController.NativeMethodInfoPtr_get_Position_Public_Virtual_New_get_Vector3_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 119457, RefRangeEnd = 119458, XrefRangeStart = 119456, XrefRangeEnd = 119457, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), KFCCharacterController.NativeMethodInfoPtr_set_Position_Public_Virtual_New_set_Void_Vector3_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x170016B0 RID: 5808
		// (get) Token: 0x06004778 RID: 18296 RVA: 0x001C6134 File Offset: 0x001C4334
		// (set) Token: 0x06004779 RID: 18297 RVA: 0x001C617C File Offset: 0x001C437C
		public unsafe virtual Quaternion Rotation
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 119459, RefRangeEnd = 119460, XrefRangeStart = 119458, XrefRangeEnd = 119459, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), KFCCharacterController.NativeMethodInfoPtr_get_Rotation_Public_Virtual_New_get_Quaternion_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 119461, RefRangeEnd = 119462, XrefRangeStart = 119460, XrefRangeEnd = 119461, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), KFCCharacterController.NativeMethodInfoPtr_set_Rotation_Public_Virtual_New_set_Void_Quaternion_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x170016B1 RID: 5809
		// (get) Token: 0x0600477A RID: 18298 RVA: 0x001C61C8 File Offset: 0x001C43C8
		public unsafe virtual Vector3 Velocity
		{
			[CallerCount(10)]
			[CachedScanResults(RefRangeStart = 119463, RefRangeEnd = 119473, XrefRangeStart = 119462, XrefRangeEnd = 119463, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KFCCharacterController.NativeMethodInfoPtr_get_Velocity_Public_Virtual_Final_New_get_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170016B2 RID: 5810
		// (get) Token: 0x0600477B RID: 18299 RVA: 0x001C6204 File Offset: 0x001C4404
		public unsafe virtual Vector3 LocalVelocity
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 119473, XrefRangeEnd = 119475, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KFCCharacterController.NativeMethodInfoPtr_get_LocalVelocity_Public_Virtual_Final_New_get_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170016B3 RID: 5811
		// (get) Token: 0x0600477C RID: 18300 RVA: 0x001C6240 File Offset: 0x001C4440
		// (set) Token: 0x0600477D RID: 18301 RVA: 0x001C627C File Offset: 0x001C447C
		public unsafe Vector2 InputVector
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KFCCharacterController.NativeMethodInfoPtr_get_InputVector_Protected_get_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KFCCharacterController.NativeMethodInfoPtr_set_InputVector_Protected_set_Void_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600477E RID: 18302 RVA: 0x001C62BC File Offset: 0x001C44BC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 119480, RefRangeEnd = 119481, XrefRangeStart = 119475, XrefRangeEnd = 119480, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Awake()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), KFCCharacterController.NativeMethodInfoPtr_Awake_Protected_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600477F RID: 18303 RVA: 0x001C62F8 File Offset: 0x001C44F8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 119481, XrefRangeEnd = 119486, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnEnable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KFCCharacterController.NativeMethodInfoPtr_OnEnable_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004780 RID: 18304 RVA: 0x001C632C File Offset: 0x001C452C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 119491, RefRangeEnd = 119492, XrefRangeStart = 119486, XrefRangeEnd = 119491, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDisable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KFCCharacterController.NativeMethodInfoPtr_OnDisable_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004781 RID: 18305 RVA: 0x001C6360 File Offset: 0x001C4560
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 119501, RefRangeEnd = 119503, XrefRangeStart = 119492, XrefRangeEnd = 119501, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetTimeOverrideEnabled(bool enabled, Nullable<float> fixedDeltaTime = null, Nullable<float> deltaTime = null)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref enabled;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(fixedDeltaTime));
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(deltaTime));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KFCCharacterController.NativeMethodInfoPtr_SetTimeOverrideEnabled_Public_Void_Boolean_Nullable_1_Single_Nullable_1_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004782 RID: 18306 RVA: 0x001C63CC File Offset: 0x001C45CC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 119508, RefRangeEnd = 119509, XrefRangeStart = 119503, XrefRangeEnd = 119508, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void IncrementCurrentTimeOverride(float deltaTime)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref deltaTime;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KFCCharacterController.NativeMethodInfoPtr_IncrementCurrentTimeOverride_Public_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004783 RID: 18307 RVA: 0x001C640C File Offset: 0x001C460C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 119509, XrefRangeEnd = 119518, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void InitializeMotor()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), KFCCharacterController.NativeMethodInfoPtr_InitializeMotor_Protected_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004784 RID: 18308 RVA: 0x001C6448 File Offset: 0x001C4648
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 119518, XrefRangeEnd = 119532, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void InitializeAbilities()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), KFCCharacterController.NativeMethodInfoPtr_InitializeAbilities_Protected_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004785 RID: 18309 RVA: 0x001C6484 File Offset: 0x001C4684
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 119532, XrefRangeEnd = 119536, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void UpdateRotation(ref Quaternion currentRotation, float deltaTime)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = &currentRotation;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref deltaTime;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KFCCharacterController.NativeMethodInfoPtr_UpdateRotation_Public_Virtual_Final_New_Void_byref_Quaternion_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004786 RID: 18310 RVA: 0x001C64D0 File Offset: 0x001C46D0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 119536, XrefRangeEnd = 119547, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void UpdateVelocity(ref Vector3 currentVelocity, float deltaTime)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = &currentVelocity;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref deltaTime;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KFCCharacterController.NativeMethodInfoPtr_UpdateVelocity_Public_Virtual_Final_New_Void_byref_Vector3_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004787 RID: 18311 RVA: 0x001C651C File Offset: 0x001C471C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 119547, XrefRangeEnd = 119554, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void HandleStablyGroundedVelocity(ref Vector3 currentVelocity, float deltaTime)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = &currentVelocity;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref deltaTime;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), KFCCharacterController.NativeMethodInfoPtr_HandleStablyGroundedVelocity_Protected_Virtual_New_Void_byref_Vector3_Single_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004788 RID: 18312 RVA: 0x001C6574 File Offset: 0x001C4774
		[CallerCount(0)]
		public unsafe virtual void HandleStablyGroundedDrag(ref Vector3 currentVelocity, float deltaTime)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = &currentVelocity;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref deltaTime;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), KFCCharacterController.NativeMethodInfoPtr_HandleStablyGroundedDrag_Protected_Virtual_New_Void_byref_Vector3_Single_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004789 RID: 18313 RVA: 0x001C65CC File Offset: 0x001C47CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 119554, XrefRangeEnd = 119564, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void HandleHorizontalAirborneMovement(ref Vector3 currentVelocity, float deltaTime, Vector3 movementVector)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = &currentVelocity;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref deltaTime;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref movementVector;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), KFCCharacterController.NativeMethodInfoPtr_HandleHorizontalAirborneMovement_Protected_Virtual_New_Void_byref_Vector3_Single_Vector3_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600478A RID: 18314 RVA: 0x001C6634 File Offset: 0x001C4834
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 119564, XrefRangeEnd = 119567, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void HandleAirborneDrag(ref Vector3 currentVelocity, float deltaTime, Vector3 movementVector)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = &currentVelocity;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref deltaTime;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref movementVector;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), KFCCharacterController.NativeMethodInfoPtr_HandleAirborneDrag_Protected_Virtual_New_Void_byref_Vector3_Single_Vector3_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600478B RID: 18315 RVA: 0x001C669C File Offset: 0x001C489C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 119567, XrefRangeEnd = 119571, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void HandleGravity(ref Vector3 currentVelocity, float deltaTime)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = &currentVelocity;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref deltaTime;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), KFCCharacterController.NativeMethodInfoPtr_HandleGravity_Protected_Virtual_New_Void_byref_Vector3_Single_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600478C RID: 18316 RVA: 0x001C66F4 File Offset: 0x001C48F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 119571, XrefRangeEnd = 119578, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void ClampAirborneHorizontalVelocity(ref Vector3 currentVelocity, float deltaTime)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = &currentVelocity;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref deltaTime;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), KFCCharacterController.NativeMethodInfoPtr_ClampAirborneHorizontalVelocity_Protected_Virtual_New_Void_byref_Vector3_Single_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600478D RID: 18317 RVA: 0x001C674C File Offset: 0x001C494C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 119582, RefRangeEnd = 119583, XrefRangeStart = 119578, XrefRangeEnd = 119582, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void HandleGroundOnAirborneMovement(ref Vector3 currentVelocity, ref Vector3 addedVelocity)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = &currentVelocity;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &addedVelocity;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), KFCCharacterController.NativeMethodInfoPtr_HandleGroundOnAirborneMovement_Protected_Virtual_New_Void_byref_Vector3_byref_Vector3_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600478E RID: 18318 RVA: 0x001C67A4 File Offset: 0x001C49A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 119583, XrefRangeEnd = 119584, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void BeforeCharacterUpdate(float deltaTime)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref deltaTime;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KFCCharacterController.NativeMethodInfoPtr_BeforeCharacterUpdate_Public_Virtual_Final_New_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600478F RID: 18319 RVA: 0x001C67E4 File Offset: 0x001C49E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 119584, XrefRangeEnd = 119586, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void PostGroundingUpdate(float deltaTime)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref deltaTime;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KFCCharacterController.NativeMethodInfoPtr_PostGroundingUpdate_Public_Virtual_Final_New_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004790 RID: 18320 RVA: 0x001C6824 File Offset: 0x001C4A24
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 119586, XrefRangeEnd = 119593, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void AfterCharacterUpdate(float deltaTime)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref deltaTime;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KFCCharacterController.NativeMethodInfoPtr_AfterCharacterUpdate_Public_Virtual_Final_New_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004791 RID: 18321 RVA: 0x001C6864 File Offset: 0x001C4A64
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 119597, RefRangeEnd = 119598, XrefRangeStart = 119593, XrefRangeEnd = 119597, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool IsColliderValidForCollisions(Collider coll)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(coll);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), KFCCharacterController.NativeMethodInfoPtr_IsColliderValidForCollisions_Public_Virtual_New_Boolean_Collider_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004792 RID: 18322 RVA: 0x001C68BC File Offset: 0x001C4ABC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 119598, XrefRangeEnd = 119622, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnGroundHit(Collider hitCollider, Vector3 hitNormal, Vector3 hitPoint, ref HitStabilityReport hitStabilityReport)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(hitCollider);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref hitNormal;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref hitPoint;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(hitStabilityReport));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KFCCharacterController.NativeMethodInfoPtr_OnGroundHit_Public_Virtual_Final_New_Void_Collider_Vector3_Vector3_byref_HitStabilityReport_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004793 RID: 18323 RVA: 0x001C6934 File Offset: 0x001C4B34
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 119622, XrefRangeEnd = 119647, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnMovementHit(Collider hitCollider, Vector3 hitNormal, Vector3 hitPoint, ref HitStabilityReport hitStabilityReport)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(hitCollider);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref hitNormal;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref hitPoint;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(hitStabilityReport));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KFCCharacterController.NativeMethodInfoPtr_OnMovementHit_Public_Virtual_Final_New_Void_Collider_Vector3_Vector3_byref_HitStabilityReport_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004794 RID: 18324 RVA: 0x001C69AC File Offset: 0x001C4BAC
		[CallerCount(19222)]
		[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void ProcessHitStabilityReport(Collider hitCollider, Vector3 hitNormal, Vector3 hitPoint, Vector3 atCharacterPosition, Quaternion atCharacterRotation, ref HitStabilityReport hitStabilityReport)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(hitCollider);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref hitNormal;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref hitPoint;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref atCharacterPosition;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref atCharacterRotation;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(hitStabilityReport));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KFCCharacterController.NativeMethodInfoPtr_ProcessHitStabilityReport_Public_Virtual_Final_New_Void_Collider_Vector3_Vector3_Vector3_Quaternion_byref_HitStabilityReport_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004795 RID: 18325 RVA: 0x001C6A40 File Offset: 0x001C4C40
		[CallerCount(19222)]
		[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnDiscreteCollisionDetected(Collider hitCollider)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(hitCollider);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KFCCharacterController.NativeMethodInfoPtr_OnDiscreteCollisionDetected_Public_Virtual_Final_New_Void_Collider_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004796 RID: 18326 RVA: 0x001C6A84 File Offset: 0x001C4C84
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 119653, RefRangeEnd = 119663, XrefRangeStart = 119647, XrefRangeEnd = 119653, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe T GetAbility<T>()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KFCCharacterController.MethodInfoStoreGeneric_GetAbility_Public_T_0<T>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
		}

		// Token: 0x06004797 RID: 18327 RVA: 0x001C6AC0 File Offset: 0x001C4CC0
		[CallerCount(19222)]
		[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void UpdateAnimator(float deltaTime)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref deltaTime;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), KFCCharacterController.NativeMethodInfoPtr_UpdateAnimator_Protected_Virtual_New_Void_Single_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004798 RID: 18328 RVA: 0x001C6B0C File Offset: 0x001C4D0C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 119679, RefRangeEnd = 119680, XrefRangeStart = 119663, XrefRangeEnd = 119679, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateAbilities(float deltaTime)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref deltaTime;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KFCCharacterController.NativeMethodInfoPtr_UpdateAbilities_Private_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004799 RID: 18329 RVA: 0x001C6B4C File Offset: 0x001C4D4C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 119687, RefRangeEnd = 119688, XrefRangeStart = 119680, XrefRangeEnd = 119687, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ForceStopAbilities()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KFCCharacterController.NativeMethodInfoPtr_ForceStopAbilities_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600479A RID: 18330 RVA: 0x001C6B80 File Offset: 0x001C4D80
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 119688, XrefRangeEnd = 119696, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void TryStopAbilities()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KFCCharacterController.NativeMethodInfoPtr_TryStopAbilities_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600479B RID: 18331 RVA: 0x001C6BB4 File Offset: 0x001C4DB4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 119716, RefRangeEnd = 119717, XrefRangeStart = 119696, XrefRangeEnd = 119716, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void TryStartAbilities()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KFCCharacterController.NativeMethodInfoPtr_TryStartAbilities_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600479C RID: 18332 RVA: 0x001C6BE8 File Offset: 0x001C4DE8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 119724, RefRangeEnd = 119726, XrefRangeStart = 119717, XrefRangeEnd = 119724, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void TryStopAbility(IAbilityBehavior behavior)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(behavior);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KFCCharacterController.NativeMethodInfoPtr_TryStopAbility_Private_Void_IAbilityBehavior_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600479D RID: 18333 RVA: 0x001C6C2C File Offset: 0x001C4E2C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 119726, XrefRangeEnd = 119745, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void TryStartAbility(IAbilityBehavior abilityBehavior)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(abilityBehavior);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KFCCharacterController.NativeMethodInfoPtr_TryStartAbility_Private_Void_IAbilityBehavior_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600479E RID: 18334 RVA: 0x001C6C70 File Offset: 0x001C4E70
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void LateUpdateActiveAbilities(float deltaTime)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref deltaTime;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KFCCharacterController.NativeMethodInfoPtr_LateUpdateActiveAbilities_Private_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600479F RID: 18335 RVA: 0x001C6CB0 File Offset: 0x001C4EB0
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 119746, RefRangeEnd = 119754, XrefRangeStart = 119745, XrefRangeEnd = 119746, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void AddForce(Vector3 force, int frames = 0)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref force;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref frames;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KFCCharacterController.NativeMethodInfoPtr_AddForce_Public_Virtual_Final_New_Void_Vector3_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060047A0 RID: 18336 RVA: 0x001C6CFC File Offset: 0x001C4EFC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 119754, XrefRangeEnd = 119758, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void ResetVelocity(bool yOnly)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref yOnly;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KFCCharacterController.NativeMethodInfoPtr_ResetVelocity_Public_Virtual_Final_New_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060047A1 RID: 18337 RVA: 0x001C6D3C File Offset: 0x001C4F3C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 119765, RefRangeEnd = 119766, XrefRangeStart = 119758, XrefRangeEnd = 119765, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateVelocityWithExternalForces(ref Vector3 currentVelocity, float deltaTime)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = &currentVelocity;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref deltaTime;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KFCCharacterController.NativeMethodInfoPtr_UpdateVelocityWithExternalForces_Private_Void_byref_Vector3_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060047A2 RID: 18338 RVA: 0x001C6D88 File Offset: 0x001C4F88
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 119766, XrefRangeEnd = 119773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateVelocityForActiveAbilities(ref Vector3 currentVelocity, float deltaTime)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = &currentVelocity;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref deltaTime;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KFCCharacterController.NativeMethodInfoPtr_UpdateVelocityForActiveAbilities_Private_Void_byref_Vector3_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060047A3 RID: 18339 RVA: 0x001C6DD4 File Offset: 0x001C4FD4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 119778, RefRangeEnd = 119779, XrefRangeStart = 119773, XrefRangeEnd = 119778, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EnableAbilities()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KFCCharacterController.NativeMethodInfoPtr_EnableAbilities_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060047A4 RID: 18340 RVA: 0x001C6E08 File Offset: 0x001C5008
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 119491, RefRangeEnd = 119492, XrefRangeStart = 119491, XrefRangeEnd = 119492, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DisableAbilities()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KFCCharacterController.NativeMethodInfoPtr_DisableAbilities_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060047A5 RID: 18341 RVA: 0x001C6E3C File Offset: 0x001C503C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 119791, RefRangeEnd = 119792, XrefRangeStart = 119779, XrefRangeEnd = 119791, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateMovementAndLookVectors(Vector2 inputVector, Quaternion cameraRotation)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref inputVector;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref cameraRotation;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KFCCharacterController.NativeMethodInfoPtr_UpdateMovementAndLookVectors_Public_Void_Vector2_Quaternion_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060047A6 RID: 18342 RVA: 0x001C6E88 File Offset: 0x001C5088
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 119793, RefRangeEnd = 119795, XrefRangeStart = 119792, XrefRangeEnd = 119793, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool HasCollisionInGivenDirectionAndDistance(Vector3 direction, float distance)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref direction;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref distance;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KFCCharacterController.NativeMethodInfoPtr_HasCollisionInGivenDirectionAndDistance_Public_Boolean_Vector3_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060047A7 RID: 18343 RVA: 0x001C6EE0 File Offset: 0x001C50E0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 119823, RefRangeEnd = 119824, XrefRangeStart = 119795, XrefRangeEnd = 119823, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe KFCCharacterController() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<KFCCharacterController>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KFCCharacterController.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060047A8 RID: 18344 RVA: 0x00026374 File Offset: 0x00024574
		public KFCCharacterController(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17001691 RID: 5777
		// (get) Token: 0x060047A9 RID: 18345 RVA: 0x001C6F1C File Offset: 0x001C511C
		// (set) Token: 0x060047AA RID: 18346 RVA: 0x0002637D File Offset: 0x0002457D
		public unsafe CharacterControllerParameters _parameters
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KFCCharacterController.NativeFieldInfoPtr__parameters);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CharacterControllerParameters>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(KFCCharacterController.NativeFieldInfoPtr__parameters), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001692 RID: 5778
		// (get) Token: 0x060047AB RID: 18347 RVA: 0x001C6F4C File Offset: 0x001C514C
		// (set) Token: 0x060047AC RID: 18348 RVA: 0x0002639C File Offset: 0x0002459C
		public unsafe List<Collider> _ignoredColliders
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KFCCharacterController.NativeFieldInfoPtr__ignoredColliders);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<Collider>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(KFCCharacterController.NativeFieldInfoPtr__ignoredColliders), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001693 RID: 5779
		// (get) Token: 0x060047AD RID: 18349 RVA: 0x001C6F7C File Offset: 0x001C517C
		// (set) Token: 0x060047AE RID: 18350 RVA: 0x000263BB File Offset: 0x000245BB
		public unsafe Vector3 _externallyAddedForceThisFrame
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KFCCharacterController.NativeFieldInfoPtr__externallyAddedForceThisFrame);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KFCCharacterController.NativeFieldInfoPtr__externallyAddedForceThisFrame)) = value;
			}
		}

		// Token: 0x17001694 RID: 5780
		// (get) Token: 0x060047AF RID: 18351 RVA: 0x001C6FA4 File Offset: 0x001C51A4
		// (set) Token: 0x060047B0 RID: 18352 RVA: 0x000263D6 File Offset: 0x000245D6
		public unsafe Il2CppStructArray<Vector3> _externallyAddedForceOverFrames
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KFCCharacterController.NativeFieldInfoPtr__externallyAddedForceOverFrames);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector3>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(KFCCharacterController.NativeFieldInfoPtr__externallyAddedForceOverFrames), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001695 RID: 5781
		// (get) Token: 0x060047B1 RID: 18353 RVA: 0x001C6FD4 File Offset: 0x001C51D4
		// (set) Token: 0x060047B2 RID: 18354 RVA: 0x000263F5 File Offset: 0x000245F5
		public unsafe KinematicCharacterMotor _motor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KFCCharacterController.NativeFieldInfoPtr__motor);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<KinematicCharacterMotor>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(KFCCharacterController.NativeFieldInfoPtr__motor), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001696 RID: 5782
		// (get) Token: 0x060047B3 RID: 18355 RVA: 0x001C7004 File Offset: 0x001C5204
		// (set) Token: 0x060047B4 RID: 18356 RVA: 0x00026414 File Offset: 0x00024614
		public unsafe Il2CppReferenceArray<IAbilityBehavior> AbilityBehaviors
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KFCCharacterController.NativeFieldInfoPtr_AbilityBehaviors);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<IAbilityBehavior>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(KFCCharacterController.NativeFieldInfoPtr_AbilityBehaviors), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001697 RID: 5783
		// (get) Token: 0x060047B5 RID: 18357 RVA: 0x001C7034 File Offset: 0x001C5234
		// (set) Token: 0x060047B6 RID: 18358 RVA: 0x00026433 File Offset: 0x00024633
		public unsafe float MaxHeight
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KFCCharacterController.NativeFieldInfoPtr_MaxHeight);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KFCCharacterController.NativeFieldInfoPtr_MaxHeight)) = value;
			}
		}

		// Token: 0x17001698 RID: 5784
		// (get) Token: 0x060047B7 RID: 18359 RVA: 0x001C705C File Offset: 0x001C525C
		// (set) Token: 0x060047B8 RID: 18360 RVA: 0x0002644E File Offset: 0x0002464E
		public unsafe IGroundedStateProvider.GroundedStateChangeHandler GroundStateChangeEvent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KFCCharacterController.NativeFieldInfoPtr_GroundStateChangeEvent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IGroundedStateProvider.GroundedStateChangeHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(KFCCharacterController.NativeFieldInfoPtr_GroundStateChangeEvent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001699 RID: 5785
		// (get) Token: 0x060047B9 RID: 18361 RVA: 0x001C708C File Offset: 0x001C528C
		// (set) Token: 0x060047BA RID: 18362 RVA: 0x0002646D File Offset: 0x0002466D
		public Nullable<double> _currentTimeOverride
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KFCCharacterController.NativeFieldInfoPtr__currentTimeOverride);
				return new Nullable<double>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Nullable<double>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KFCCharacterController.NativeFieldInfoPtr__currentTimeOverride), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Nullable<double>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x1700169A RID: 5786
		// (get) Token: 0x060047BB RID: 18363 RVA: 0x001C70BC File Offset: 0x001C52BC
		// (set) Token: 0x060047BC RID: 18364 RVA: 0x0002649B File Offset: 0x0002469B
		public Nullable<float> _deltaTimeOverride
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KFCCharacterController.NativeFieldInfoPtr__deltaTimeOverride);
				return new Nullable<float>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Nullable<float>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KFCCharacterController.NativeFieldInfoPtr__deltaTimeOverride), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Nullable<float>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x1700169B RID: 5787
		// (get) Token: 0x060047BD RID: 18365 RVA: 0x001C70EC File Offset: 0x001C52EC
		// (set) Token: 0x060047BE RID: 18366 RVA: 0x000264C9 File Offset: 0x000246C9
		public Nullable<float> _fixedDeltaTimeOverride
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KFCCharacterController.NativeFieldInfoPtr__fixedDeltaTimeOverride);
				return new Nullable<float>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Nullable<float>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KFCCharacterController.NativeFieldInfoPtr__fixedDeltaTimeOverride), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Nullable<float>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x1700169C RID: 5788
		// (get) Token: 0x060047BF RID: 18367 RVA: 0x001C711C File Offset: 0x001C531C
		// (set) Token: 0x060047C0 RID: 18368 RVA: 0x000264F7 File Offset: 0x000246F7
		public unsafe Vector3 LookVector
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KFCCharacterController.NativeFieldInfoPtr_LookVector);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KFCCharacterController.NativeFieldInfoPtr_LookVector)) = value;
			}
		}

		// Token: 0x1700169D RID: 5789
		// (get) Token: 0x060047C1 RID: 18369 RVA: 0x001C7144 File Offset: 0x001C5344
		// (set) Token: 0x060047C2 RID: 18370 RVA: 0x00026512 File Offset: 0x00024712
		public unsafe Vector3 MovementVector
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KFCCharacterController.NativeFieldInfoPtr_MovementVector);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KFCCharacterController.NativeFieldInfoPtr_MovementVector)) = value;
			}
		}

		// Token: 0x1700169E RID: 5790
		// (get) Token: 0x060047C3 RID: 18371 RVA: 0x001C716C File Offset: 0x001C536C
		// (set) Token: 0x060047C4 RID: 18372 RVA: 0x0002652D File Offset: 0x0002472D
		public Nullable<float> _gravityMagnitude
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KFCCharacterController.NativeFieldInfoPtr__gravityMagnitude);
				return new Nullable<float>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Nullable<float>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KFCCharacterController.NativeFieldInfoPtr__gravityMagnitude), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Nullable<float>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x1700169F RID: 5791
		// (get) Token: 0x060047C5 RID: 18373 RVA: 0x001C719C File Offset: 0x001C539C
		// (set) Token: 0x060047C6 RID: 18374 RVA: 0x0002655B File Offset: 0x0002475B
		public unsafe float _GravityAmount_k__BackingField
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KFCCharacterController.NativeFieldInfoPtr__GravityAmount_k__BackingField);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KFCCharacterController.NativeFieldInfoPtr__GravityAmount_k__BackingField)) = value;
			}
		}

		// Token: 0x170016A0 RID: 5792
		// (get) Token: 0x060047C7 RID: 18375 RVA: 0x001C71C4 File Offset: 0x001C53C4
		// (set) Token: 0x060047C8 RID: 18376 RVA: 0x00026576 File Offset: 0x00024776
		public unsafe bool _BypassGravity_k__BackingField
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KFCCharacterController.NativeFieldInfoPtr__BypassGravity_k__BackingField);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KFCCharacterController.NativeFieldInfoPtr__BypassGravity_k__BackingField)) = value;
			}
		}

		// Token: 0x170016A1 RID: 5793
		// (get) Token: 0x060047C9 RID: 18377 RVA: 0x001C71EC File Offset: 0x001C53EC
		// (set) Token: 0x060047CA RID: 18378 RVA: 0x00026591 File Offset: 0x00024791
		public unsafe Vector2 _InputVector_k__BackingField
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KFCCharacterController.NativeFieldInfoPtr__InputVector_k__BackingField);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KFCCharacterController.NativeFieldInfoPtr__InputVector_k__BackingField)) = value;
			}
		}

		// Token: 0x170016A2 RID: 5794
		// (get) Token: 0x060047CB RID: 18379 RVA: 0x001C7214 File Offset: 0x001C5414
		// (set) Token: 0x060047CC RID: 18380 RVA: 0x000265AC File Offset: 0x000247AC
		public unsafe List<IControllerStepOnListener> _local_stepOnListeners
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KFCCharacterController.NativeFieldInfoPtr__local_stepOnListeners);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<IControllerStepOnListener>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(KFCCharacterController.NativeFieldInfoPtr__local_stepOnListeners), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170016A3 RID: 5795
		// (get) Token: 0x060047CD RID: 18381 RVA: 0x001C7244 File Offset: 0x001C5444
		// (set) Token: 0x060047CE RID: 18382 RVA: 0x000265CB File Offset: 0x000247CB
		public unsafe List<IControllerCollisionListener> _local_collisionListeners
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KFCCharacterController.NativeFieldInfoPtr__local_collisionListeners);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<IControllerCollisionListener>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(KFCCharacterController.NativeFieldInfoPtr__local_collisionListeners), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170016A4 RID: 5796
		// (get) Token: 0x060047CF RID: 18383 RVA: 0x001C7274 File Offset: 0x001C5474
		// (set) Token: 0x060047D0 RID: 18384 RVA: 0x000265EA File Offset: 0x000247EA
		public unsafe Il2CppStructArray<RaycastHit> _local_hits
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KFCCharacterController.NativeFieldInfoPtr__local_hits);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<RaycastHit>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(KFCCharacterController.NativeFieldInfoPtr__local_hits), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04002FBB RID: 12219
		private static readonly IntPtr NativeFieldInfoPtr__parameters;

		// Token: 0x04002FBC RID: 12220
		private static readonly IntPtr NativeFieldInfoPtr__ignoredColliders;

		// Token: 0x04002FBD RID: 12221
		private static readonly IntPtr NativeFieldInfoPtr__externallyAddedForceThisFrame;

		// Token: 0x04002FBE RID: 12222
		private static readonly IntPtr NativeFieldInfoPtr__externallyAddedForceOverFrames;

		// Token: 0x04002FBF RID: 12223
		private static readonly IntPtr NativeFieldInfoPtr__motor;

		// Token: 0x04002FC0 RID: 12224
		private static readonly IntPtr NativeFieldInfoPtr_AbilityBehaviors;

		// Token: 0x04002FC1 RID: 12225
		private static readonly IntPtr NativeFieldInfoPtr_MaxHeight;

		// Token: 0x04002FC2 RID: 12226
		private static readonly IntPtr NativeFieldInfoPtr_GroundStateChangeEvent;

		// Token: 0x04002FC3 RID: 12227
		private static readonly IntPtr NativeFieldInfoPtr__currentTimeOverride;

		// Token: 0x04002FC4 RID: 12228
		private static readonly IntPtr NativeFieldInfoPtr__deltaTimeOverride;

		// Token: 0x04002FC5 RID: 12229
		private static readonly IntPtr NativeFieldInfoPtr__fixedDeltaTimeOverride;

		// Token: 0x04002FC6 RID: 12230
		private static readonly IntPtr NativeFieldInfoPtr_LookVector;

		// Token: 0x04002FC7 RID: 12231
		private static readonly IntPtr NativeFieldInfoPtr_MovementVector;

		// Token: 0x04002FC8 RID: 12232
		private static readonly IntPtr NativeFieldInfoPtr__gravityMagnitude;

		// Token: 0x04002FC9 RID: 12233
		private static readonly IntPtr NativeFieldInfoPtr__GravityAmount_k__BackingField;

		// Token: 0x04002FCA RID: 12234
		private static readonly IntPtr NativeFieldInfoPtr__BypassGravity_k__BackingField;

		// Token: 0x04002FCB RID: 12235
		private static readonly IntPtr NativeFieldInfoPtr__InputVector_k__BackingField;

		// Token: 0x04002FCC RID: 12236
		private static readonly IntPtr NativeFieldInfoPtr__local_stepOnListeners;

		// Token: 0x04002FCD RID: 12237
		private static readonly IntPtr NativeFieldInfoPtr__local_collisionListeners;

		// Token: 0x04002FCE RID: 12238
		private static readonly IntPtr NativeFieldInfoPtr__local_hits;

		// Token: 0x04002FCF RID: 12239
		private static readonly IntPtr NativeMethodInfoPtr_add_GroundStateChangeEvent_Private_add_Void_GroundedStateChangeHandler_0;

		// Token: 0x04002FD0 RID: 12240
		private static readonly IntPtr NativeMethodInfoPtr_remove_GroundStateChangeEvent_Private_rem_Void_GroundedStateChangeHandler_0;

		// Token: 0x04002FD1 RID: 12241
		private static readonly IntPtr NativeMethodInfoPtr_add_OnGroundedStateChanged_Public_Virtual_Final_New_add_Void_GroundedStateChangeHandler_0;

		// Token: 0x04002FD2 RID: 12242
		private static readonly IntPtr NativeMethodInfoPtr_remove_OnGroundedStateChanged_Public_Virtual_Final_New_rem_Void_GroundedStateChangeHandler_0;

		// Token: 0x04002FD3 RID: 12243
		private static readonly IntPtr NativeMethodInfoPtr_get_Motor_Public_get_KinematicCharacterMotor_0;

		// Token: 0x04002FD4 RID: 12244
		private static readonly IntPtr NativeMethodInfoPtr_get_CurrentTime_Public_Virtual_Final_New_get_Double_0;

		// Token: 0x04002FD5 RID: 12245
		private static readonly IntPtr NativeMethodInfoPtr_get_DeltaTime_Public_Virtual_Final_New_get_Single_0;

		// Token: 0x04002FD6 RID: 12246
		private static readonly IntPtr NativeMethodInfoPtr_get_FixedDeltaTime_Public_Virtual_Final_New_get_Single_0;

		// Token: 0x04002FD7 RID: 12247
		private static readonly IntPtr NativeMethodInfoPtr_get_Gravity_Private_get_Vector3_0;

		// Token: 0x04002FD8 RID: 12248
		private static readonly IntPtr NativeMethodInfoPtr_get_GravityMagnitude_Public_get_Single_0;

		// Token: 0x04002FD9 RID: 12249
		private static readonly IntPtr NativeMethodInfoPtr_set_GravityMagnitude_Public_set_Void_Single_0;

		// Token: 0x04002FDA RID: 12250
		private static readonly IntPtr NativeMethodInfoPtr_get_GravityAmount_Public_get_Single_0;

		// Token: 0x04002FDB RID: 12251
		private static readonly IntPtr NativeMethodInfoPtr_set_GravityAmount_Public_set_Void_Single_0;

		// Token: 0x04002FDC RID: 12252
		private static readonly IntPtr NativeMethodInfoPtr_get_BypassGravity_Public_get_Boolean_0;

		// Token: 0x04002FDD RID: 12253
		private static readonly IntPtr NativeMethodInfoPtr_set_BypassGravity_Public_set_Void_Boolean_0;

		// Token: 0x04002FDE RID: 12254
		private static readonly IntPtr NativeMethodInfoPtr_get_IsGrounded_Public_Virtual_Final_New_get_Boolean_0;

		// Token: 0x04002FDF RID: 12255
		private static readonly IntPtr NativeMethodInfoPtr_get_CharacterUp_Public_get_Vector3_0;

		// Token: 0x04002FE0 RID: 12256
		private static readonly IntPtr NativeMethodInfoPtr_get_Position_Public_Virtual_New_get_Vector3_0;

		// Token: 0x04002FE1 RID: 12257
		private static readonly IntPtr NativeMethodInfoPtr_set_Position_Public_Virtual_New_set_Void_Vector3_0;

		// Token: 0x04002FE2 RID: 12258
		private static readonly IntPtr NativeMethodInfoPtr_get_Rotation_Public_Virtual_New_get_Quaternion_0;

		// Token: 0x04002FE3 RID: 12259
		private static readonly IntPtr NativeMethodInfoPtr_set_Rotation_Public_Virtual_New_set_Void_Quaternion_0;

		// Token: 0x04002FE4 RID: 12260
		private static readonly IntPtr NativeMethodInfoPtr_get_Velocity_Public_Virtual_Final_New_get_Vector3_0;

		// Token: 0x04002FE5 RID: 12261
		private static readonly IntPtr NativeMethodInfoPtr_get_LocalVelocity_Public_Virtual_Final_New_get_Vector3_0;

		// Token: 0x04002FE6 RID: 12262
		private static readonly IntPtr NativeMethodInfoPtr_get_InputVector_Protected_get_Vector2_0;

		// Token: 0x04002FE7 RID: 12263
		private static readonly IntPtr NativeMethodInfoPtr_set_InputVector_Protected_set_Void_Vector2_0;

		// Token: 0x04002FE8 RID: 12264
		private static readonly IntPtr NativeMethodInfoPtr_Awake_Protected_Virtual_New_Void_0;

		// Token: 0x04002FE9 RID: 12265
		private static readonly IntPtr NativeMethodInfoPtr_OnEnable_Private_Void_0;

		// Token: 0x04002FEA RID: 12266
		private static readonly IntPtr NativeMethodInfoPtr_OnDisable_Private_Void_0;

		// Token: 0x04002FEB RID: 12267
		private static readonly IntPtr NativeMethodInfoPtr_SetTimeOverrideEnabled_Public_Void_Boolean_Nullable_1_Single_Nullable_1_Single_0;

		// Token: 0x04002FEC RID: 12268
		private static readonly IntPtr NativeMethodInfoPtr_IncrementCurrentTimeOverride_Public_Void_Single_0;

		// Token: 0x04002FED RID: 12269
		private static readonly IntPtr NativeMethodInfoPtr_InitializeMotor_Protected_Virtual_New_Void_0;

		// Token: 0x04002FEE RID: 12270
		private static readonly IntPtr NativeMethodInfoPtr_InitializeAbilities_Protected_Virtual_New_Void_0;

		// Token: 0x04002FEF RID: 12271
		private static readonly IntPtr NativeMethodInfoPtr_UpdateRotation_Public_Virtual_Final_New_Void_byref_Quaternion_Single_0;

		// Token: 0x04002FF0 RID: 12272
		private static readonly IntPtr NativeMethodInfoPtr_UpdateVelocity_Public_Virtual_Final_New_Void_byref_Vector3_Single_0;

		// Token: 0x04002FF1 RID: 12273
		private static readonly IntPtr NativeMethodInfoPtr_HandleStablyGroundedVelocity_Protected_Virtual_New_Void_byref_Vector3_Single_0;

		// Token: 0x04002FF2 RID: 12274
		private static readonly IntPtr NativeMethodInfoPtr_HandleStablyGroundedDrag_Protected_Virtual_New_Void_byref_Vector3_Single_0;

		// Token: 0x04002FF3 RID: 12275
		private static readonly IntPtr NativeMethodInfoPtr_HandleHorizontalAirborneMovement_Protected_Virtual_New_Void_byref_Vector3_Single_Vector3_0;

		// Token: 0x04002FF4 RID: 12276
		private static readonly IntPtr NativeMethodInfoPtr_HandleAirborneDrag_Protected_Virtual_New_Void_byref_Vector3_Single_Vector3_0;

		// Token: 0x04002FF5 RID: 12277
		private static readonly IntPtr NativeMethodInfoPtr_HandleGravity_Protected_Virtual_New_Void_byref_Vector3_Single_0;

		// Token: 0x04002FF6 RID: 12278
		private static readonly IntPtr NativeMethodInfoPtr_ClampAirborneHorizontalVelocity_Protected_Virtual_New_Void_byref_Vector3_Single_0;

		// Token: 0x04002FF7 RID: 12279
		private static readonly IntPtr NativeMethodInfoPtr_HandleGroundOnAirborneMovement_Protected_Virtual_New_Void_byref_Vector3_byref_Vector3_0;

		// Token: 0x04002FF8 RID: 12280
		private static readonly IntPtr NativeMethodInfoPtr_BeforeCharacterUpdate_Public_Virtual_Final_New_Void_Single_0;

		// Token: 0x04002FF9 RID: 12281
		private static readonly IntPtr NativeMethodInfoPtr_PostGroundingUpdate_Public_Virtual_Final_New_Void_Single_0;

		// Token: 0x04002FFA RID: 12282
		private static readonly IntPtr NativeMethodInfoPtr_AfterCharacterUpdate_Public_Virtual_Final_New_Void_Single_0;

		// Token: 0x04002FFB RID: 12283
		private static readonly IntPtr NativeMethodInfoPtr_IsColliderValidForCollisions_Public_Virtual_New_Boolean_Collider_0;

		// Token: 0x04002FFC RID: 12284
		private static readonly IntPtr NativeMethodInfoPtr_OnGroundHit_Public_Virtual_Final_New_Void_Collider_Vector3_Vector3_byref_HitStabilityReport_0;

		// Token: 0x04002FFD RID: 12285
		private static readonly IntPtr NativeMethodInfoPtr_OnMovementHit_Public_Virtual_Final_New_Void_Collider_Vector3_Vector3_byref_HitStabilityReport_0;

		// Token: 0x04002FFE RID: 12286
		private static readonly IntPtr NativeMethodInfoPtr_ProcessHitStabilityReport_Public_Virtual_Final_New_Void_Collider_Vector3_Vector3_Vector3_Quaternion_byref_HitStabilityReport_0;

		// Token: 0x04002FFF RID: 12287
		private static readonly IntPtr NativeMethodInfoPtr_OnDiscreteCollisionDetected_Public_Virtual_Final_New_Void_Collider_0;

		// Token: 0x04003000 RID: 12288
		private static readonly IntPtr NativeMethodInfoPtr_GetAbility_Public_T_0;

		// Token: 0x04003001 RID: 12289
		private static readonly IntPtr NativeMethodInfoPtr_UpdateAnimator_Protected_Virtual_New_Void_Single_0;

		// Token: 0x04003002 RID: 12290
		private static readonly IntPtr NativeMethodInfoPtr_UpdateAbilities_Private_Void_Single_0;

		// Token: 0x04003003 RID: 12291
		private static readonly IntPtr NativeMethodInfoPtr_ForceStopAbilities_Protected_Void_0;

		// Token: 0x04003004 RID: 12292
		private static readonly IntPtr NativeMethodInfoPtr_TryStopAbilities_Protected_Void_0;

		// Token: 0x04003005 RID: 12293
		private static readonly IntPtr NativeMethodInfoPtr_TryStartAbilities_Private_Void_0;

		// Token: 0x04003006 RID: 12294
		private static readonly IntPtr NativeMethodInfoPtr_TryStopAbility_Private_Void_IAbilityBehavior_0;

		// Token: 0x04003007 RID: 12295
		private static readonly IntPtr NativeMethodInfoPtr_TryStartAbility_Private_Void_IAbilityBehavior_0;

		// Token: 0x04003008 RID: 12296
		private static readonly IntPtr NativeMethodInfoPtr_LateUpdateActiveAbilities_Private_Void_Single_0;

		// Token: 0x04003009 RID: 12297
		private static readonly IntPtr NativeMethodInfoPtr_AddForce_Public_Virtual_Final_New_Void_Vector3_Int32_0;

		// Token: 0x0400300A RID: 12298
		private static readonly IntPtr NativeMethodInfoPtr_ResetVelocity_Public_Virtual_Final_New_Void_Boolean_0;

		// Token: 0x0400300B RID: 12299
		private static readonly IntPtr NativeMethodInfoPtr_UpdateVelocityWithExternalForces_Private_Void_byref_Vector3_Single_0;

		// Token: 0x0400300C RID: 12300
		private static readonly IntPtr NativeMethodInfoPtr_UpdateVelocityForActiveAbilities_Private_Void_byref_Vector3_Single_0;

		// Token: 0x0400300D RID: 12301
		private static readonly IntPtr NativeMethodInfoPtr_EnableAbilities_Protected_Void_0;

		// Token: 0x0400300E RID: 12302
		private static readonly IntPtr NativeMethodInfoPtr_DisableAbilities_Protected_Void_0;

		// Token: 0x0400300F RID: 12303
		private static readonly IntPtr NativeMethodInfoPtr_UpdateMovementAndLookVectors_Public_Void_Vector2_Quaternion_0;

		// Token: 0x04003010 RID: 12304
		private static readonly IntPtr NativeMethodInfoPtr_HasCollisionInGivenDirectionAndDistance_Public_Boolean_Vector3_Single_0;

		// Token: 0x04003011 RID: 12305
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x020012F7 RID: 4855
		private sealed class MethodInfoStoreGeneric_GetAbility_Public_T_0<T>
		{
			// Token: 0x0400E60C RID: 58892
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(KFCCharacterController.NativeMethodInfoPtr_GetAbility_Public_T_0, Il2CppClassPointerStore<KFCCharacterController>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr))
			}))));
		}
	}
}
