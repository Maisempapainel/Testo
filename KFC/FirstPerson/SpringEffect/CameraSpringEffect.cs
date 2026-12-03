using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine;

namespace Il2CppMonomiPark.KFC.FirstPerson.SpringEffect
{
	// Token: 0x0200033A RID: 826
	public class CameraSpringEffect : FirstPersonSpringEffect
	{
		// Token: 0x06004839 RID: 18489 RVA: 0x001C8904 File Offset: 0x001C6B04
		// Note: this type is marked as 'beforefieldinit'.
		static CameraSpringEffect()
		{
			Il2CppClassPointerStore<CameraSpringEffect>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.KFC.FirstPerson.SpringEffect", "CameraSpringEffect");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CameraSpringEffect>.NativeClassPtr);
			CameraSpringEffect.NativeFieldInfoPtr__springEffectController = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraSpringEffect>.NativeClassPtr, "_springEffectController");
			CameraSpringEffect.NativeFieldInfoPtr__timeProvider = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraSpringEffect>.NativeClassPtr, "_timeProvider");
			CameraSpringEffect.NativeFieldInfoPtr__groundedStateProvider = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraSpringEffect>.NativeClassPtr, "_groundedStateProvider");
			CameraSpringEffect.NativeFieldInfoPtr__velocityProvider = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraSpringEffect>.NativeClassPtr, "_velocityProvider");
			CameraSpringEffect.NativeFieldInfoPtr__previousBobSpeed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraSpringEffect>.NativeClassPtr, "_previousBobSpeed");
			CameraSpringEffect.NativeFieldInfoPtr__springEffect = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraSpringEffect>.NativeClassPtr, "_springEffect");
			CameraSpringEffect.NativeFieldInfoPtr__effectSwitch = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraSpringEffect>.NativeClassPtr, "_effectSwitch");
			CameraSpringEffect.NativeMethodInfoPtr_OnEnable_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraSpringEffect>.NativeClassPtr, 100673543);
			CameraSpringEffect.NativeMethodInfoPtr_OnDisable_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraSpringEffect>.NativeClassPtr, 100673544);
			CameraSpringEffect.NativeMethodInfoPtr_Initialize_Public_Void_CameraSpringEffectDefinition_ITimeProvider_IGroundedStateProvider_IVelocityProvider_SpringEffectSwitchDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraSpringEffect>.NativeClassPtr, 100673545);
			CameraSpringEffect.NativeMethodInfoPtr_SetSpringDefinition_Public_Void_CameraSpringEffectDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraSpringEffect>.NativeClassPtr, 100673546);
			CameraSpringEffect.NativeMethodInfoPtr_FixedUpdate_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraSpringEffect>.NativeClassPtr, 100673547);
			CameraSpringEffect.NativeMethodInfoPtr_Tick_Protected_Virtual_Void_ITimeProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraSpringEffect>.NativeClassPtr, 100673548);
			CameraSpringEffect.NativeMethodInfoPtr_get_PositionalSpringValue_Public_get_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraSpringEffect>.NativeClassPtr, 100673549);
			CameraSpringEffect.NativeMethodInfoPtr_get_RotationalSpringValue_Public_get_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraSpringEffect>.NativeClassPtr, 100673550);
			CameraSpringEffect.NativeMethodInfoPtr_UpdateBob_Private_Void_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraSpringEffect>.NativeClassPtr, 100673551);
			CameraSpringEffect.NativeMethodInfoPtr_UpdateSway_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraSpringEffect>.NativeClassPtr, 100673552);
			CameraSpringEffect.NativeMethodInfoPtr_OnGroundedStateChanged_Protected_Virtual_Void_GroundedStateChangeEventInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraSpringEffect>.NativeClassPtr, 100673553);
			CameraSpringEffect.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraSpringEffect>.NativeClassPtr, 100673554);
		}

		// Token: 0x0600483A RID: 18490 RVA: 0x001C8AB0 File Offset: 0x001C6CB0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 120045, XrefRangeEnd = 120047, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnEnable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraSpringEffect.NativeMethodInfoPtr_OnEnable_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600483B RID: 18491 RVA: 0x001C8AE4 File Offset: 0x001C6CE4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 120047, XrefRangeEnd = 120056, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDisable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraSpringEffect.NativeMethodInfoPtr_OnDisable_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600483C RID: 18492 RVA: 0x001C8B18 File Offset: 0x001C6D18
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 120056, XrefRangeEnd = 120073, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Initialize(CameraSpringEffectDefinition defaultDefinition, ITimeProvider time, IGroundedStateProvider grounded, IVelocityProvider velocity, SpringEffectSwitchDefinition effect)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(defaultDefinition);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(time);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(grounded);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(velocity);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(effect);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraSpringEffect.NativeMethodInfoPtr_Initialize_Public_Void_CameraSpringEffectDefinition_ITimeProvider_IGroundedStateProvider_IVelocityProvider_SpringEffectSwitchDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600483D RID: 18493 RVA: 0x001C8BA4 File Offset: 0x001C6DA4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetSpringDefinition(CameraSpringEffectDefinition definition)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(definition);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraSpringEffect.NativeMethodInfoPtr_SetSpringDefinition_Public_Void_CameraSpringEffectDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600483E RID: 18494 RVA: 0x001C8BE8 File Offset: 0x001C6DE8
		[CallerCount(0)]
		public unsafe void FixedUpdate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraSpringEffect.NativeMethodInfoPtr_FixedUpdate_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600483F RID: 18495 RVA: 0x001C8C1C File Offset: 0x001C6E1C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 120073, XrefRangeEnd = 120117, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Tick(ITimeProvider time)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(time);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CameraSpringEffect.NativeMethodInfoPtr_Tick_Protected_Virtual_Void_ITimeProvider_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170016DF RID: 5855
		// (get) Token: 0x06004840 RID: 18496 RVA: 0x001C8C6C File Offset: 0x001C6E6C
		public unsafe Vector3 PositionalSpringValue
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraSpringEffect.NativeMethodInfoPtr_get_PositionalSpringValue_Public_get_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170016E0 RID: 5856
		// (get) Token: 0x06004841 RID: 18497 RVA: 0x001C8CA8 File Offset: 0x001C6EA8
		public unsafe Vector3 RotationalSpringValue
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraSpringEffect.NativeMethodInfoPtr_get_RotationalSpringValue_Public_get_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06004842 RID: 18498 RVA: 0x001C8CE4 File Offset: 0x001C6EE4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 120143, RefRangeEnd = 120144, XrefRangeStart = 120117, XrefRangeEnd = 120143, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateBob(double totalTime)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref totalTime;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraSpringEffect.NativeMethodInfoPtr_UpdateBob_Private_Void_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004843 RID: 18499 RVA: 0x001C8D24 File Offset: 0x001C6F24
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 120144, XrefRangeEnd = 120150, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateSway()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraSpringEffect.NativeMethodInfoPtr_UpdateSway_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004844 RID: 18500 RVA: 0x001C8D58 File Offset: 0x001C6F58
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 120150, XrefRangeEnd = 120168, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnGroundedStateChanged(GroundedStateChangeEventInfo eventInfo)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(eventInfo);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CameraSpringEffect.NativeMethodInfoPtr_OnGroundedStateChanged_Protected_Virtual_Void_GroundedStateChangeEventInfo_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004845 RID: 18501 RVA: 0x001C8DA8 File Offset: 0x001C6FA8
		[CallerCount(391)]
		[CachedScanResults(RefRangeStart = 1566, RefRangeEnd = 1957, XrefRangeStart = 1566, XrefRangeEnd = 1957, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CameraSpringEffect() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CameraSpringEffect>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraSpringEffect.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004846 RID: 18502 RVA: 0x000268BB File Offset: 0x00024ABB
		public CameraSpringEffect(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x170016D8 RID: 5848
		// (get) Token: 0x06004847 RID: 18503 RVA: 0x001C8DE4 File Offset: 0x001C6FE4
		// (set) Token: 0x06004848 RID: 18504 RVA: 0x000268C4 File Offset: 0x00024AC4
		public unsafe SpringEffectController _springEffectController
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraSpringEffect.NativeFieldInfoPtr__springEffectController);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SpringEffectController>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraSpringEffect.NativeFieldInfoPtr__springEffectController), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170016D9 RID: 5849
		// (get) Token: 0x06004849 RID: 18505 RVA: 0x001C8E14 File Offset: 0x001C7014
		// (set) Token: 0x0600484A RID: 18506 RVA: 0x000268E3 File Offset: 0x00024AE3
		public unsafe ITimeProvider _timeProvider
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraSpringEffect.NativeFieldInfoPtr__timeProvider);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ITimeProvider>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraSpringEffect.NativeFieldInfoPtr__timeProvider), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170016DA RID: 5850
		// (get) Token: 0x0600484B RID: 18507 RVA: 0x001C8E44 File Offset: 0x001C7044
		// (set) Token: 0x0600484C RID: 18508 RVA: 0x00026902 File Offset: 0x00024B02
		public unsafe IGroundedStateProvider _groundedStateProvider
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraSpringEffect.NativeFieldInfoPtr__groundedStateProvider);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IGroundedStateProvider>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraSpringEffect.NativeFieldInfoPtr__groundedStateProvider), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170016DB RID: 5851
		// (get) Token: 0x0600484D RID: 18509 RVA: 0x001C8E74 File Offset: 0x001C7074
		// (set) Token: 0x0600484E RID: 18510 RVA: 0x00026921 File Offset: 0x00024B21
		public unsafe IVelocityProvider _velocityProvider
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraSpringEffect.NativeFieldInfoPtr__velocityProvider);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IVelocityProvider>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraSpringEffect.NativeFieldInfoPtr__velocityProvider), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170016DC RID: 5852
		// (get) Token: 0x0600484F RID: 18511 RVA: 0x001C8EA4 File Offset: 0x001C70A4
		// (set) Token: 0x06004850 RID: 18512 RVA: 0x00026940 File Offset: 0x00024B40
		public unsafe float _previousBobSpeed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraSpringEffect.NativeFieldInfoPtr__previousBobSpeed);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraSpringEffect.NativeFieldInfoPtr__previousBobSpeed)) = value;
			}
		}

		// Token: 0x170016DD RID: 5853
		// (get) Token: 0x06004851 RID: 18513 RVA: 0x001C8ECC File Offset: 0x001C70CC
		// (set) Token: 0x06004852 RID: 18514 RVA: 0x0002695B File Offset: 0x00024B5B
		public unsafe CameraSpringEffectDefinition _springEffect
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraSpringEffect.NativeFieldInfoPtr__springEffect);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CameraSpringEffectDefinition>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraSpringEffect.NativeFieldInfoPtr__springEffect), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170016DE RID: 5854
		// (get) Token: 0x06004853 RID: 18515 RVA: 0x001C8EFC File Offset: 0x001C70FC
		// (set) Token: 0x06004854 RID: 18516 RVA: 0x0002697A File Offset: 0x00024B7A
		public unsafe SpringEffectSwitchDefinition _effectSwitch
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraSpringEffect.NativeFieldInfoPtr__effectSwitch);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SpringEffectSwitchDefinition>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraSpringEffect.NativeFieldInfoPtr__effectSwitch), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04003059 RID: 12377
		private static readonly IntPtr NativeFieldInfoPtr__springEffectController;

		// Token: 0x0400305A RID: 12378
		private static readonly IntPtr NativeFieldInfoPtr__timeProvider;

		// Token: 0x0400305B RID: 12379
		private static readonly IntPtr NativeFieldInfoPtr__groundedStateProvider;

		// Token: 0x0400305C RID: 12380
		private static readonly IntPtr NativeFieldInfoPtr__velocityProvider;

		// Token: 0x0400305D RID: 12381
		private static readonly IntPtr NativeFieldInfoPtr__previousBobSpeed;

		// Token: 0x0400305E RID: 12382
		private static readonly IntPtr NativeFieldInfoPtr__springEffect;

		// Token: 0x0400305F RID: 12383
		private static readonly IntPtr NativeFieldInfoPtr__effectSwitch;

		// Token: 0x04003060 RID: 12384
		private static readonly IntPtr NativeMethodInfoPtr_OnEnable_Private_Void_0;

		// Token: 0x04003061 RID: 12385
		private static readonly IntPtr NativeMethodInfoPtr_OnDisable_Private_Void_0;

		// Token: 0x04003062 RID: 12386
		private static readonly IntPtr NativeMethodInfoPtr_Initialize_Public_Void_CameraSpringEffectDefinition_ITimeProvider_IGroundedStateProvider_IVelocityProvider_SpringEffectSwitchDefinition_0;

		// Token: 0x04003063 RID: 12387
		private static readonly IntPtr NativeMethodInfoPtr_SetSpringDefinition_Public_Void_CameraSpringEffectDefinition_0;

		// Token: 0x04003064 RID: 12388
		private static readonly IntPtr NativeMethodInfoPtr_FixedUpdate_Private_Void_0;

		// Token: 0x04003065 RID: 12389
		private static readonly IntPtr NativeMethodInfoPtr_Tick_Protected_Virtual_Void_ITimeProvider_0;

		// Token: 0x04003066 RID: 12390
		private static readonly IntPtr NativeMethodInfoPtr_get_PositionalSpringValue_Public_get_Vector3_0;

		// Token: 0x04003067 RID: 12391
		private static readonly IntPtr NativeMethodInfoPtr_get_RotationalSpringValue_Public_get_Vector3_0;

		// Token: 0x04003068 RID: 12392
		private static readonly IntPtr NativeMethodInfoPtr_UpdateBob_Private_Void_Double_0;

		// Token: 0x04003069 RID: 12393
		private static readonly IntPtr NativeMethodInfoPtr_UpdateSway_Private_Void_0;

		// Token: 0x0400306A RID: 12394
		private static readonly IntPtr NativeMethodInfoPtr_OnGroundedStateChanged_Protected_Virtual_Void_GroundedStateChangeEventInfo_0;

		// Token: 0x0400306B RID: 12395
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
