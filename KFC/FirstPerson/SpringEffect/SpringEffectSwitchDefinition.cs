using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.ScriptedValue;
using UnityEngine;

namespace Il2CppMonomiPark.KFC.FirstPerson.SpringEffect
{
	// Token: 0x02000340 RID: 832
	public class SpringEffectSwitchDefinition : ScriptableObject
	{
		// Token: 0x06004928 RID: 18728 RVA: 0x001CB810 File Offset: 0x001C9A10
		// Note: this type is marked as 'beforefieldinit'.
		static SpringEffectSwitchDefinition()
		{
			Il2CppClassPointerStore<SpringEffectSwitchDefinition>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.KFC.FirstPerson.SpringEffect", "SpringEffectSwitchDefinition");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SpringEffectSwitchDefinition>.NativeClassPtr);
			SpringEffectSwitchDefinition.NativeFieldInfoPtr__springEffectMasterSwitch = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpringEffectSwitchDefinition>.NativeClassPtr, "_springEffectMasterSwitch");
			SpringEffectSwitchDefinition.NativeFieldInfoPtr__cameraMasterSwitch = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpringEffectSwitchDefinition>.NativeClassPtr, "_cameraMasterSwitch");
			SpringEffectSwitchDefinition.NativeFieldInfoPtr__cameraLandingSwitch = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpringEffectSwitchDefinition>.NativeClassPtr, "_cameraLandingSwitch");
			SpringEffectSwitchDefinition.NativeFieldInfoPtr__cameraBobSwitch = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpringEffectSwitchDefinition>.NativeClassPtr, "_cameraBobSwitch");
			SpringEffectSwitchDefinition.NativeFieldInfoPtr__cameraSwaySwitch = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpringEffectSwitchDefinition>.NativeClassPtr, "_cameraSwaySwitch");
			SpringEffectSwitchDefinition.NativeFieldInfoPtr__fpObjectMasterSwitch = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpringEffectSwitchDefinition>.NativeClassPtr, "_fpObjectMasterSwitch");
			SpringEffectSwitchDefinition.NativeFieldInfoPtr__fpObjectLandingSwitch = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpringEffectSwitchDefinition>.NativeClassPtr, "_fpObjectLandingSwitch");
			SpringEffectSwitchDefinition.NativeFieldInfoPtr__fpObjectBobSwitch = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpringEffectSwitchDefinition>.NativeClassPtr, "_fpObjectBobSwitch");
			SpringEffectSwitchDefinition.NativeFieldInfoPtr__fpObjectSwaySwitch = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpringEffectSwitchDefinition>.NativeClassPtr, "_fpObjectSwaySwitch");
			SpringEffectSwitchDefinition.NativeFieldInfoPtr__fpObjectStepSwitch = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpringEffectSwitchDefinition>.NativeClassPtr, "_fpObjectStepSwitch");
			SpringEffectSwitchDefinition.NativeFieldInfoPtr__fpObjectCameraLagSwitch = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpringEffectSwitchDefinition>.NativeClassPtr, "_fpObjectCameraLagSwitch");
			SpringEffectSwitchDefinition.NativeFieldInfoPtr__masterSRSwitch = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpringEffectSwitchDefinition>.NativeClassPtr, "_masterSRSwitch");
			SpringEffectSwitchDefinition.NativeMethodInfoPtr_OnEnable_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpringEffectSwitchDefinition>.NativeClassPtr, 100673628);
			SpringEffectSwitchDefinition.NativeMethodInfoPtr_OnDisable_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpringEffectSwitchDefinition>.NativeClassPtr, 100673629);
			SpringEffectSwitchDefinition.NativeMethodInfoPtr_SetMasterSrSwitch_Private_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpringEffectSwitchDefinition>.NativeClassPtr, 100673630);
			SpringEffectSwitchDefinition.NativeMethodInfoPtr_get_EffectsEnabled_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpringEffectSwitchDefinition>.NativeClassPtr, 100673631);
			SpringEffectSwitchDefinition.NativeMethodInfoPtr_get_CameraEffectsEnabled_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpringEffectSwitchDefinition>.NativeClassPtr, 100673632);
			SpringEffectSwitchDefinition.NativeMethodInfoPtr_get_CameraLandingEnabled_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpringEffectSwitchDefinition>.NativeClassPtr, 100673633);
			SpringEffectSwitchDefinition.NativeMethodInfoPtr_get_CameraBobEnabled_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpringEffectSwitchDefinition>.NativeClassPtr, 100673634);
			SpringEffectSwitchDefinition.NativeMethodInfoPtr_get_CameraSwayEnabled_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpringEffectSwitchDefinition>.NativeClassPtr, 100673635);
			SpringEffectSwitchDefinition.NativeMethodInfoPtr_get_fpObjectEffectsEnabled_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpringEffectSwitchDefinition>.NativeClassPtr, 100673636);
			SpringEffectSwitchDefinition.NativeMethodInfoPtr_get_fpObjectLandingEnabled_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpringEffectSwitchDefinition>.NativeClassPtr, 100673637);
			SpringEffectSwitchDefinition.NativeMethodInfoPtr_get_fpObjectBobEnabled_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpringEffectSwitchDefinition>.NativeClassPtr, 100673638);
			SpringEffectSwitchDefinition.NativeMethodInfoPtr_get_fpObjectSwayEnabled_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpringEffectSwitchDefinition>.NativeClassPtr, 100673639);
			SpringEffectSwitchDefinition.NativeMethodInfoPtr_get_fpObjectStepEnabled_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpringEffectSwitchDefinition>.NativeClassPtr, 100673640);
			SpringEffectSwitchDefinition.NativeMethodInfoPtr_get_fpObjectCameraLagEnabled_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpringEffectSwitchDefinition>.NativeClassPtr, 100673641);
			SpringEffectSwitchDefinition.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpringEffectSwitchDefinition>.NativeClassPtr, 100673642);
		}

		// Token: 0x06004929 RID: 18729 RVA: 0x001CBA5C File Offset: 0x001C9C5C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 120508, XrefRangeEnd = 120536, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnEnable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpringEffectSwitchDefinition.NativeMethodInfoPtr_OnEnable_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600492A RID: 18730 RVA: 0x001CBA90 File Offset: 0x001C9C90
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 120536, XrefRangeEnd = 120549, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDisable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpringEffectSwitchDefinition.NativeMethodInfoPtr_OnDisable_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600492B RID: 18731 RVA: 0x001CBAC4 File Offset: 0x001C9CC4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 120549, XrefRangeEnd = 120561, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetMasterSrSwitch(bool enable)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref enable;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpringEffectSwitchDefinition.NativeMethodInfoPtr_SetMasterSrSwitch_Private_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17001758 RID: 5976
		// (get) Token: 0x0600492C RID: 18732 RVA: 0x001CBB04 File Offset: 0x001C9D04
		public unsafe bool EffectsEnabled
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 120566, RefRangeEnd = 120568, XrefRangeStart = 120561, XrefRangeEnd = 120566, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpringEffectSwitchDefinition.NativeMethodInfoPtr_get_EffectsEnabled_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17001759 RID: 5977
		// (get) Token: 0x0600492D RID: 18733 RVA: 0x001CBB40 File Offset: 0x001C9D40
		public unsafe bool CameraEffectsEnabled
		{
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 120576, RefRangeEnd = 120583, XrefRangeStart = 120568, XrefRangeEnd = 120576, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpringEffectSwitchDefinition.NativeMethodInfoPtr_get_CameraEffectsEnabled_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700175A RID: 5978
		// (get) Token: 0x0600492E RID: 18734 RVA: 0x001CBB7C File Offset: 0x001C9D7C
		public unsafe bool CameraLandingEnabled
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 120583, XrefRangeEnd = 120591, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpringEffectSwitchDefinition.NativeMethodInfoPtr_get_CameraLandingEnabled_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700175B RID: 5979
		// (get) Token: 0x0600492F RID: 18735 RVA: 0x001CBBB8 File Offset: 0x001C9DB8
		public unsafe bool CameraBobEnabled
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 120591, XrefRangeEnd = 120599, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpringEffectSwitchDefinition.NativeMethodInfoPtr_get_CameraBobEnabled_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700175C RID: 5980
		// (get) Token: 0x06004930 RID: 18736 RVA: 0x001CBBF4 File Offset: 0x001C9DF4
		public unsafe bool CameraSwayEnabled
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 120599, XrefRangeEnd = 120607, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpringEffectSwitchDefinition.NativeMethodInfoPtr_get_CameraSwayEnabled_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700175D RID: 5981
		// (get) Token: 0x06004931 RID: 18737 RVA: 0x001CBC30 File Offset: 0x001C9E30
		public unsafe bool fpObjectEffectsEnabled
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 120615, RefRangeEnd = 120626, XrefRangeStart = 120607, XrefRangeEnd = 120615, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpringEffectSwitchDefinition.NativeMethodInfoPtr_get_fpObjectEffectsEnabled_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700175E RID: 5982
		// (get) Token: 0x06004932 RID: 18738 RVA: 0x001CBC6C File Offset: 0x001C9E6C
		public unsafe bool fpObjectLandingEnabled
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 120626, XrefRangeEnd = 120634, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpringEffectSwitchDefinition.NativeMethodInfoPtr_get_fpObjectLandingEnabled_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700175F RID: 5983
		// (get) Token: 0x06004933 RID: 18739 RVA: 0x001CBCA8 File Offset: 0x001C9EA8
		public unsafe bool fpObjectBobEnabled
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 120634, XrefRangeEnd = 120642, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpringEffectSwitchDefinition.NativeMethodInfoPtr_get_fpObjectBobEnabled_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17001760 RID: 5984
		// (get) Token: 0x06004934 RID: 18740 RVA: 0x001CBCE4 File Offset: 0x001C9EE4
		public unsafe bool fpObjectSwayEnabled
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 120642, XrefRangeEnd = 120650, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpringEffectSwitchDefinition.NativeMethodInfoPtr_get_fpObjectSwayEnabled_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17001761 RID: 5985
		// (get) Token: 0x06004935 RID: 18741 RVA: 0x001CBD20 File Offset: 0x001C9F20
		public unsafe bool fpObjectStepEnabled
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 120650, XrefRangeEnd = 120658, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpringEffectSwitchDefinition.NativeMethodInfoPtr_get_fpObjectStepEnabled_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17001762 RID: 5986
		// (get) Token: 0x06004936 RID: 18742 RVA: 0x001CBD5C File Offset: 0x001C9F5C
		public unsafe bool fpObjectCameraLagEnabled
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 120658, XrefRangeEnd = 120666, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpringEffectSwitchDefinition.NativeMethodInfoPtr_get_fpObjectCameraLagEnabled_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06004937 RID: 18743 RVA: 0x001CBD98 File Offset: 0x001C9F98
		[CallerCount(96)]
		[CachedScanResults(RefRangeStart = 6817, RefRangeEnd = 6913, XrefRangeStart = 6817, XrefRangeEnd = 6913, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SpringEffectSwitchDefinition() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SpringEffectSwitchDefinition>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpringEffectSwitchDefinition.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004938 RID: 18744 RVA: 0x000270D2 File Offset: 0x000252D2
		public SpringEffectSwitchDefinition(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x1700174C RID: 5964
		// (get) Token: 0x06004939 RID: 18745 RVA: 0x001CBDD4 File Offset: 0x001C9FD4
		// (set) Token: 0x0600493A RID: 18746 RVA: 0x000270DB File Offset: 0x000252DB
		public unsafe ScriptedBool _springEffectMasterSwitch
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpringEffectSwitchDefinition.NativeFieldInfoPtr__springEffectMasterSwitch);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ScriptedBool>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpringEffectSwitchDefinition.NativeFieldInfoPtr__springEffectMasterSwitch), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700174D RID: 5965
		// (get) Token: 0x0600493B RID: 18747 RVA: 0x001CBE04 File Offset: 0x001CA004
		// (set) Token: 0x0600493C RID: 18748 RVA: 0x000270FA File Offset: 0x000252FA
		public unsafe ScriptedBool _cameraMasterSwitch
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpringEffectSwitchDefinition.NativeFieldInfoPtr__cameraMasterSwitch);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ScriptedBool>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpringEffectSwitchDefinition.NativeFieldInfoPtr__cameraMasterSwitch), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700174E RID: 5966
		// (get) Token: 0x0600493D RID: 18749 RVA: 0x001CBE34 File Offset: 0x001CA034
		// (set) Token: 0x0600493E RID: 18750 RVA: 0x00027119 File Offset: 0x00025319
		public unsafe ScriptedBool _cameraLandingSwitch
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpringEffectSwitchDefinition.NativeFieldInfoPtr__cameraLandingSwitch);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ScriptedBool>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpringEffectSwitchDefinition.NativeFieldInfoPtr__cameraLandingSwitch), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700174F RID: 5967
		// (get) Token: 0x0600493F RID: 18751 RVA: 0x001CBE64 File Offset: 0x001CA064
		// (set) Token: 0x06004940 RID: 18752 RVA: 0x00027138 File Offset: 0x00025338
		public unsafe ScriptedBool _cameraBobSwitch
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpringEffectSwitchDefinition.NativeFieldInfoPtr__cameraBobSwitch);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ScriptedBool>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpringEffectSwitchDefinition.NativeFieldInfoPtr__cameraBobSwitch), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001750 RID: 5968
		// (get) Token: 0x06004941 RID: 18753 RVA: 0x001CBE94 File Offset: 0x001CA094
		// (set) Token: 0x06004942 RID: 18754 RVA: 0x00027157 File Offset: 0x00025357
		public unsafe ScriptedBool _cameraSwaySwitch
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpringEffectSwitchDefinition.NativeFieldInfoPtr__cameraSwaySwitch);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ScriptedBool>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpringEffectSwitchDefinition.NativeFieldInfoPtr__cameraSwaySwitch), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001751 RID: 5969
		// (get) Token: 0x06004943 RID: 18755 RVA: 0x001CBEC4 File Offset: 0x001CA0C4
		// (set) Token: 0x06004944 RID: 18756 RVA: 0x00027176 File Offset: 0x00025376
		public unsafe ScriptedBool _fpObjectMasterSwitch
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpringEffectSwitchDefinition.NativeFieldInfoPtr__fpObjectMasterSwitch);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ScriptedBool>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpringEffectSwitchDefinition.NativeFieldInfoPtr__fpObjectMasterSwitch), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001752 RID: 5970
		// (get) Token: 0x06004945 RID: 18757 RVA: 0x001CBEF4 File Offset: 0x001CA0F4
		// (set) Token: 0x06004946 RID: 18758 RVA: 0x00027195 File Offset: 0x00025395
		public unsafe ScriptedBool _fpObjectLandingSwitch
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpringEffectSwitchDefinition.NativeFieldInfoPtr__fpObjectLandingSwitch);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ScriptedBool>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpringEffectSwitchDefinition.NativeFieldInfoPtr__fpObjectLandingSwitch), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001753 RID: 5971
		// (get) Token: 0x06004947 RID: 18759 RVA: 0x001CBF24 File Offset: 0x001CA124
		// (set) Token: 0x06004948 RID: 18760 RVA: 0x000271B4 File Offset: 0x000253B4
		public unsafe ScriptedBool _fpObjectBobSwitch
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpringEffectSwitchDefinition.NativeFieldInfoPtr__fpObjectBobSwitch);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ScriptedBool>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpringEffectSwitchDefinition.NativeFieldInfoPtr__fpObjectBobSwitch), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001754 RID: 5972
		// (get) Token: 0x06004949 RID: 18761 RVA: 0x001CBF54 File Offset: 0x001CA154
		// (set) Token: 0x0600494A RID: 18762 RVA: 0x000271D3 File Offset: 0x000253D3
		public unsafe ScriptedBool _fpObjectSwaySwitch
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpringEffectSwitchDefinition.NativeFieldInfoPtr__fpObjectSwaySwitch);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ScriptedBool>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpringEffectSwitchDefinition.NativeFieldInfoPtr__fpObjectSwaySwitch), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001755 RID: 5973
		// (get) Token: 0x0600494B RID: 18763 RVA: 0x001CBF84 File Offset: 0x001CA184
		// (set) Token: 0x0600494C RID: 18764 RVA: 0x000271F2 File Offset: 0x000253F2
		public unsafe ScriptedBool _fpObjectStepSwitch
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpringEffectSwitchDefinition.NativeFieldInfoPtr__fpObjectStepSwitch);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ScriptedBool>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpringEffectSwitchDefinition.NativeFieldInfoPtr__fpObjectStepSwitch), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001756 RID: 5974
		// (get) Token: 0x0600494D RID: 18765 RVA: 0x001CBFB4 File Offset: 0x001CA1B4
		// (set) Token: 0x0600494E RID: 18766 RVA: 0x00027211 File Offset: 0x00025411
		public unsafe ScriptedBool _fpObjectCameraLagSwitch
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpringEffectSwitchDefinition.NativeFieldInfoPtr__fpObjectCameraLagSwitch);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ScriptedBool>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpringEffectSwitchDefinition.NativeFieldInfoPtr__fpObjectCameraLagSwitch), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001757 RID: 5975
		// (get) Token: 0x0600494F RID: 18767 RVA: 0x001CBFE4 File Offset: 0x001CA1E4
		// (set) Token: 0x06004950 RID: 18768 RVA: 0x00027230 File Offset: 0x00025430
		public unsafe ScriptedBool _masterSRSwitch
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpringEffectSwitchDefinition.NativeFieldInfoPtr__masterSRSwitch);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ScriptedBool>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpringEffectSwitchDefinition.NativeFieldInfoPtr__masterSRSwitch), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040030F5 RID: 12533
		private static readonly IntPtr NativeFieldInfoPtr__springEffectMasterSwitch;

		// Token: 0x040030F6 RID: 12534
		private static readonly IntPtr NativeFieldInfoPtr__cameraMasterSwitch;

		// Token: 0x040030F7 RID: 12535
		private static readonly IntPtr NativeFieldInfoPtr__cameraLandingSwitch;

		// Token: 0x040030F8 RID: 12536
		private static readonly IntPtr NativeFieldInfoPtr__cameraBobSwitch;

		// Token: 0x040030F9 RID: 12537
		private static readonly IntPtr NativeFieldInfoPtr__cameraSwaySwitch;

		// Token: 0x040030FA RID: 12538
		private static readonly IntPtr NativeFieldInfoPtr__fpObjectMasterSwitch;

		// Token: 0x040030FB RID: 12539
		private static readonly IntPtr NativeFieldInfoPtr__fpObjectLandingSwitch;

		// Token: 0x040030FC RID: 12540
		private static readonly IntPtr NativeFieldInfoPtr__fpObjectBobSwitch;

		// Token: 0x040030FD RID: 12541
		private static readonly IntPtr NativeFieldInfoPtr__fpObjectSwaySwitch;

		// Token: 0x040030FE RID: 12542
		private static readonly IntPtr NativeFieldInfoPtr__fpObjectStepSwitch;

		// Token: 0x040030FF RID: 12543
		private static readonly IntPtr NativeFieldInfoPtr__fpObjectCameraLagSwitch;

		// Token: 0x04003100 RID: 12544
		private static readonly IntPtr NativeFieldInfoPtr__masterSRSwitch;

		// Token: 0x04003101 RID: 12545
		private static readonly IntPtr NativeMethodInfoPtr_OnEnable_Private_Void_0;

		// Token: 0x04003102 RID: 12546
		private static readonly IntPtr NativeMethodInfoPtr_OnDisable_Private_Void_0;

		// Token: 0x04003103 RID: 12547
		private static readonly IntPtr NativeMethodInfoPtr_SetMasterSrSwitch_Private_Void_Boolean_0;

		// Token: 0x04003104 RID: 12548
		private static readonly IntPtr NativeMethodInfoPtr_get_EffectsEnabled_Public_get_Boolean_0;

		// Token: 0x04003105 RID: 12549
		private static readonly IntPtr NativeMethodInfoPtr_get_CameraEffectsEnabled_Public_get_Boolean_0;

		// Token: 0x04003106 RID: 12550
		private static readonly IntPtr NativeMethodInfoPtr_get_CameraLandingEnabled_Public_get_Boolean_0;

		// Token: 0x04003107 RID: 12551
		private static readonly IntPtr NativeMethodInfoPtr_get_CameraBobEnabled_Public_get_Boolean_0;

		// Token: 0x04003108 RID: 12552
		private static readonly IntPtr NativeMethodInfoPtr_get_CameraSwayEnabled_Public_get_Boolean_0;

		// Token: 0x04003109 RID: 12553
		private static readonly IntPtr NativeMethodInfoPtr_get_fpObjectEffectsEnabled_Public_get_Boolean_0;

		// Token: 0x0400310A RID: 12554
		private static readonly IntPtr NativeMethodInfoPtr_get_fpObjectLandingEnabled_Public_get_Boolean_0;

		// Token: 0x0400310B RID: 12555
		private static readonly IntPtr NativeMethodInfoPtr_get_fpObjectBobEnabled_Public_get_Boolean_0;

		// Token: 0x0400310C RID: 12556
		private static readonly IntPtr NativeMethodInfoPtr_get_fpObjectSwayEnabled_Public_get_Boolean_0;

		// Token: 0x0400310D RID: 12557
		private static readonly IntPtr NativeMethodInfoPtr_get_fpObjectStepEnabled_Public_get_Boolean_0;

		// Token: 0x0400310E RID: 12558
		private static readonly IntPtr NativeMethodInfoPtr_get_fpObjectCameraLagEnabled_Public_get_Boolean_0;

		// Token: 0x0400310F RID: 12559
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
