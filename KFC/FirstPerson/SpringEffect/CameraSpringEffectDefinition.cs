using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.KFC.Physics;
using UnityEngine;

namespace Il2CppMonomiPark.KFC.FirstPerson.SpringEffect
{
	// Token: 0x0200033B RID: 827
	public class CameraSpringEffectDefinition : ScriptableObject
	{
		// Token: 0x06004855 RID: 18517 RVA: 0x001C8F2C File Offset: 0x001C712C
		// Note: this type is marked as 'beforefieldinit'.
		static CameraSpringEffectDefinition()
		{
			Il2CppClassPointerStore<CameraSpringEffectDefinition>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.KFC.FirstPerson.SpringEffect", "CameraSpringEffectDefinition");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CameraSpringEffectDefinition>.NativeClassPtr);
			CameraSpringEffectDefinition.NativeFieldInfoPtr__primaryPositionalSpringDefinition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraSpringEffectDefinition>.NativeClassPtr, "_primaryPositionalSpringDefinition");
			CameraSpringEffectDefinition.NativeFieldInfoPtr__primaryRotationalDefinition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraSpringEffectDefinition>.NativeClassPtr, "_primaryRotationalDefinition");
			CameraSpringEffectDefinition.NativeFieldInfoPtr__bobPositionalRate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraSpringEffectDefinition>.NativeClassPtr, "_bobPositionalRate");
			CameraSpringEffectDefinition.NativeFieldInfoPtr__bobPositionalAmplitude = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraSpringEffectDefinition>.NativeClassPtr, "_bobPositionalAmplitude");
			CameraSpringEffectDefinition.NativeFieldInfoPtr__bobRotationalRate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraSpringEffectDefinition>.NativeClassPtr, "_bobRotationalRate");
			CameraSpringEffectDefinition.NativeFieldInfoPtr__bobRotationalAmplitude = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraSpringEffectDefinition>.NativeClassPtr, "_bobRotationalAmplitude");
			CameraSpringEffectDefinition.NativeFieldInfoPtr__bobInputVelocityScale = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraSpringEffectDefinition>.NativeClassPtr, "_bobInputVelocityScale");
			CameraSpringEffectDefinition.NativeFieldInfoPtr__bobMaxInputVelocity = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraSpringEffectDefinition>.NativeClassPtr, "_bobMaxInputVelocity");
			CameraSpringEffectDefinition.NativeFieldInfoPtr__bobRequiresGroundContact = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraSpringEffectDefinition>.NativeClassPtr, "_bobRequiresGroundContact");
			CameraSpringEffectDefinition.NativeFieldInfoPtr__positionFallImpact = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraSpringEffectDefinition>.NativeClassPtr, "_positionFallImpact");
			CameraSpringEffectDefinition.NativeFieldInfoPtr__positionFallImpactSoftness = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraSpringEffectDefinition>.NativeClassPtr, "_positionFallImpactSoftness");
			CameraSpringEffectDefinition.NativeFieldInfoPtr__rotationFallImpact = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraSpringEffectDefinition>.NativeClassPtr, "_rotationFallImpact");
			CameraSpringEffectDefinition.NativeFieldInfoPtr__rotationFallImpactSoftness = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraSpringEffectDefinition>.NativeClassPtr, "_rotationFallImpactSoftness");
			CameraSpringEffectDefinition.NativeFieldInfoPtr__rotationStrafeRoll = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraSpringEffectDefinition>.NativeClassPtr, "_rotationStrafeRoll");
			CameraSpringEffectDefinition.NativeMethodInfoPtr_get_PrimaryPositionalSpringDefinition_Public_get_SpringDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraSpringEffectDefinition>.NativeClassPtr, 100673555);
			CameraSpringEffectDefinition.NativeMethodInfoPtr_get_PrimaryRotationalDefinition_Public_get_SpringDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraSpringEffectDefinition>.NativeClassPtr, 100673556);
			CameraSpringEffectDefinition.NativeMethodInfoPtr_get_BobPositionalRate_Public_get_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraSpringEffectDefinition>.NativeClassPtr, 100673557);
			CameraSpringEffectDefinition.NativeMethodInfoPtr_get_BobPositionalAmplitude_Public_get_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraSpringEffectDefinition>.NativeClassPtr, 100673558);
			CameraSpringEffectDefinition.NativeMethodInfoPtr_get_BobRotationalRate_Public_get_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraSpringEffectDefinition>.NativeClassPtr, 100673559);
			CameraSpringEffectDefinition.NativeMethodInfoPtr_get_BobRotationalAmplitude_Public_get_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraSpringEffectDefinition>.NativeClassPtr, 100673560);
			CameraSpringEffectDefinition.NativeMethodInfoPtr_get_BobInputVelocityScale_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraSpringEffectDefinition>.NativeClassPtr, 100673561);
			CameraSpringEffectDefinition.NativeMethodInfoPtr_get_BobMaxInputVelocity_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraSpringEffectDefinition>.NativeClassPtr, 100673562);
			CameraSpringEffectDefinition.NativeMethodInfoPtr_get_BobRequiresGroundContact_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraSpringEffectDefinition>.NativeClassPtr, 100673563);
			CameraSpringEffectDefinition.NativeMethodInfoPtr_get_PositionFallImpact_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraSpringEffectDefinition>.NativeClassPtr, 100673564);
			CameraSpringEffectDefinition.NativeMethodInfoPtr_get_PositionFallImpactSoftness_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraSpringEffectDefinition>.NativeClassPtr, 100673565);
			CameraSpringEffectDefinition.NativeMethodInfoPtr_get_RotationFallImpact_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraSpringEffectDefinition>.NativeClassPtr, 100673566);
			CameraSpringEffectDefinition.NativeMethodInfoPtr_get_RotationFallImpactSoftness_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraSpringEffectDefinition>.NativeClassPtr, 100673567);
			CameraSpringEffectDefinition.NativeMethodInfoPtr_get_RotationStrafeRoll_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraSpringEffectDefinition>.NativeClassPtr, 100673568);
			CameraSpringEffectDefinition.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraSpringEffectDefinition>.NativeClassPtr, 100673569);
		}

		// Token: 0x170016EF RID: 5871
		// (get) Token: 0x06004856 RID: 18518 RVA: 0x001C91A0 File Offset: 0x001C73A0
		public unsafe SpringDefinition PrimaryPositionalSpringDefinition
		{
			[CallerCount(20)]
			[CachedScanResults(RefRangeStart = 60, RefRangeEnd = 80, XrefRangeStart = 60, XrefRangeEnd = 80, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraSpringEffectDefinition.NativeMethodInfoPtr_get_PrimaryPositionalSpringDefinition_Public_get_SpringDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SpringDefinition>(intPtr3) : null;
			}
		}

		// Token: 0x170016F0 RID: 5872
		// (get) Token: 0x06004857 RID: 18519 RVA: 0x001C91E0 File Offset: 0x001C73E0
		public unsafe SpringDefinition PrimaryRotationalDefinition
		{
			[CallerCount(731)]
			[CachedScanResults(RefRangeStart = 276, RefRangeEnd = 1007, XrefRangeStart = 276, XrefRangeEnd = 1007, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraSpringEffectDefinition.NativeMethodInfoPtr_get_PrimaryRotationalDefinition_Public_get_SpringDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SpringDefinition>(intPtr3) : null;
			}
		}

		// Token: 0x170016F1 RID: 5873
		// (get) Token: 0x06004858 RID: 18520 RVA: 0x001C9220 File Offset: 0x001C7420
		public unsafe Vector3 BobPositionalRate
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraSpringEffectDefinition.NativeMethodInfoPtr_get_BobPositionalRate_Public_get_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170016F2 RID: 5874
		// (get) Token: 0x06004859 RID: 18521 RVA: 0x001C925C File Offset: 0x001C745C
		public unsafe Vector3 BobPositionalAmplitude
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraSpringEffectDefinition.NativeMethodInfoPtr_get_BobPositionalAmplitude_Public_get_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170016F3 RID: 5875
		// (get) Token: 0x0600485A RID: 18522 RVA: 0x001C9298 File Offset: 0x001C7498
		public unsafe Vector3 BobRotationalRate
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraSpringEffectDefinition.NativeMethodInfoPtr_get_BobRotationalRate_Public_get_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170016F4 RID: 5876
		// (get) Token: 0x0600485B RID: 18523 RVA: 0x001C92D4 File Offset: 0x001C74D4
		public unsafe Vector3 BobRotationalAmplitude
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraSpringEffectDefinition.NativeMethodInfoPtr_get_BobRotationalAmplitude_Public_get_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170016F5 RID: 5877
		// (get) Token: 0x0600485C RID: 18524 RVA: 0x001C9310 File Offset: 0x001C7510
		public unsafe float BobInputVelocityScale
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraSpringEffectDefinition.NativeMethodInfoPtr_get_BobInputVelocityScale_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170016F6 RID: 5878
		// (get) Token: 0x0600485D RID: 18525 RVA: 0x001C934C File Offset: 0x001C754C
		public unsafe float BobMaxInputVelocity
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraSpringEffectDefinition.NativeMethodInfoPtr_get_BobMaxInputVelocity_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170016F7 RID: 5879
		// (get) Token: 0x0600485E RID: 18526 RVA: 0x001C9388 File Offset: 0x001C7588
		public unsafe bool BobRequiresGroundContact
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraSpringEffectDefinition.NativeMethodInfoPtr_get_BobRequiresGroundContact_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170016F8 RID: 5880
		// (get) Token: 0x0600485F RID: 18527 RVA: 0x001C93C4 File Offset: 0x001C75C4
		public unsafe float PositionFallImpact
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraSpringEffectDefinition.NativeMethodInfoPtr_get_PositionFallImpact_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170016F9 RID: 5881
		// (get) Token: 0x06004860 RID: 18528 RVA: 0x001C9400 File Offset: 0x001C7600
		public unsafe int PositionFallImpactSoftness
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraSpringEffectDefinition.NativeMethodInfoPtr_get_PositionFallImpactSoftness_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170016FA RID: 5882
		// (get) Token: 0x06004861 RID: 18529 RVA: 0x001C943C File Offset: 0x001C763C
		public unsafe float RotationFallImpact
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraSpringEffectDefinition.NativeMethodInfoPtr_get_RotationFallImpact_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170016FB RID: 5883
		// (get) Token: 0x06004862 RID: 18530 RVA: 0x001C9478 File Offset: 0x001C7678
		public unsafe int RotationFallImpactSoftness
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 106933, RefRangeEnd = 106937, XrefRangeStart = 106933, XrefRangeEnd = 106937, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraSpringEffectDefinition.NativeMethodInfoPtr_get_RotationFallImpactSoftness_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170016FC RID: 5884
		// (get) Token: 0x06004863 RID: 18531 RVA: 0x001C94B4 File Offset: 0x001C76B4
		public unsafe float RotationStrafeRoll
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 29954, RefRangeEnd = 29955, XrefRangeStart = 29954, XrefRangeEnd = 29955, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraSpringEffectDefinition.NativeMethodInfoPtr_get_RotationStrafeRoll_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06004864 RID: 18532 RVA: 0x001C94F0 File Offset: 0x001C76F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 120168, XrefRangeEnd = 120173, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CameraSpringEffectDefinition() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CameraSpringEffectDefinition>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraSpringEffectDefinition.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004865 RID: 18533 RVA: 0x00026999 File Offset: 0x00024B99
		public CameraSpringEffectDefinition(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x170016E1 RID: 5857
		// (get) Token: 0x06004866 RID: 18534 RVA: 0x001C952C File Offset: 0x001C772C
		// (set) Token: 0x06004867 RID: 18535 RVA: 0x000269A2 File Offset: 0x00024BA2
		public unsafe SpringDefinition _primaryPositionalSpringDefinition
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraSpringEffectDefinition.NativeFieldInfoPtr__primaryPositionalSpringDefinition);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SpringDefinition>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraSpringEffectDefinition.NativeFieldInfoPtr__primaryPositionalSpringDefinition), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170016E2 RID: 5858
		// (get) Token: 0x06004868 RID: 18536 RVA: 0x001C955C File Offset: 0x001C775C
		// (set) Token: 0x06004869 RID: 18537 RVA: 0x000269C1 File Offset: 0x00024BC1
		public unsafe SpringDefinition _primaryRotationalDefinition
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraSpringEffectDefinition.NativeFieldInfoPtr__primaryRotationalDefinition);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SpringDefinition>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraSpringEffectDefinition.NativeFieldInfoPtr__primaryRotationalDefinition), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170016E3 RID: 5859
		// (get) Token: 0x0600486A RID: 18538 RVA: 0x001C958C File Offset: 0x001C778C
		// (set) Token: 0x0600486B RID: 18539 RVA: 0x000269E0 File Offset: 0x00024BE0
		public unsafe Vector3 _bobPositionalRate
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraSpringEffectDefinition.NativeFieldInfoPtr__bobPositionalRate);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraSpringEffectDefinition.NativeFieldInfoPtr__bobPositionalRate)) = value;
			}
		}

		// Token: 0x170016E4 RID: 5860
		// (get) Token: 0x0600486C RID: 18540 RVA: 0x001C95B4 File Offset: 0x001C77B4
		// (set) Token: 0x0600486D RID: 18541 RVA: 0x000269FB File Offset: 0x00024BFB
		public unsafe Vector3 _bobPositionalAmplitude
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraSpringEffectDefinition.NativeFieldInfoPtr__bobPositionalAmplitude);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraSpringEffectDefinition.NativeFieldInfoPtr__bobPositionalAmplitude)) = value;
			}
		}

		// Token: 0x170016E5 RID: 5861
		// (get) Token: 0x0600486E RID: 18542 RVA: 0x001C95DC File Offset: 0x001C77DC
		// (set) Token: 0x0600486F RID: 18543 RVA: 0x00026A16 File Offset: 0x00024C16
		public unsafe Vector3 _bobRotationalRate
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraSpringEffectDefinition.NativeFieldInfoPtr__bobRotationalRate);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraSpringEffectDefinition.NativeFieldInfoPtr__bobRotationalRate)) = value;
			}
		}

		// Token: 0x170016E6 RID: 5862
		// (get) Token: 0x06004870 RID: 18544 RVA: 0x001C9604 File Offset: 0x001C7804
		// (set) Token: 0x06004871 RID: 18545 RVA: 0x00026A31 File Offset: 0x00024C31
		public unsafe Vector3 _bobRotationalAmplitude
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraSpringEffectDefinition.NativeFieldInfoPtr__bobRotationalAmplitude);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraSpringEffectDefinition.NativeFieldInfoPtr__bobRotationalAmplitude)) = value;
			}
		}

		// Token: 0x170016E7 RID: 5863
		// (get) Token: 0x06004872 RID: 18546 RVA: 0x001C962C File Offset: 0x001C782C
		// (set) Token: 0x06004873 RID: 18547 RVA: 0x00026A4C File Offset: 0x00024C4C
		public unsafe float _bobInputVelocityScale
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraSpringEffectDefinition.NativeFieldInfoPtr__bobInputVelocityScale);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraSpringEffectDefinition.NativeFieldInfoPtr__bobInputVelocityScale)) = value;
			}
		}

		// Token: 0x170016E8 RID: 5864
		// (get) Token: 0x06004874 RID: 18548 RVA: 0x001C9654 File Offset: 0x001C7854
		// (set) Token: 0x06004875 RID: 18549 RVA: 0x00026A67 File Offset: 0x00024C67
		public unsafe float _bobMaxInputVelocity
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraSpringEffectDefinition.NativeFieldInfoPtr__bobMaxInputVelocity);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraSpringEffectDefinition.NativeFieldInfoPtr__bobMaxInputVelocity)) = value;
			}
		}

		// Token: 0x170016E9 RID: 5865
		// (get) Token: 0x06004876 RID: 18550 RVA: 0x001C967C File Offset: 0x001C787C
		// (set) Token: 0x06004877 RID: 18551 RVA: 0x00026A82 File Offset: 0x00024C82
		public unsafe bool _bobRequiresGroundContact
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraSpringEffectDefinition.NativeFieldInfoPtr__bobRequiresGroundContact);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraSpringEffectDefinition.NativeFieldInfoPtr__bobRequiresGroundContact)) = value;
			}
		}

		// Token: 0x170016EA RID: 5866
		// (get) Token: 0x06004878 RID: 18552 RVA: 0x001C96A4 File Offset: 0x001C78A4
		// (set) Token: 0x06004879 RID: 18553 RVA: 0x00026A9D File Offset: 0x00024C9D
		public unsafe float _positionFallImpact
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraSpringEffectDefinition.NativeFieldInfoPtr__positionFallImpact);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraSpringEffectDefinition.NativeFieldInfoPtr__positionFallImpact)) = value;
			}
		}

		// Token: 0x170016EB RID: 5867
		// (get) Token: 0x0600487A RID: 18554 RVA: 0x001C96CC File Offset: 0x001C78CC
		// (set) Token: 0x0600487B RID: 18555 RVA: 0x00026AB8 File Offset: 0x00024CB8
		public unsafe int _positionFallImpactSoftness
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraSpringEffectDefinition.NativeFieldInfoPtr__positionFallImpactSoftness);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraSpringEffectDefinition.NativeFieldInfoPtr__positionFallImpactSoftness)) = value;
			}
		}

		// Token: 0x170016EC RID: 5868
		// (get) Token: 0x0600487C RID: 18556 RVA: 0x001C96F4 File Offset: 0x001C78F4
		// (set) Token: 0x0600487D RID: 18557 RVA: 0x00026AD3 File Offset: 0x00024CD3
		public unsafe float _rotationFallImpact
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraSpringEffectDefinition.NativeFieldInfoPtr__rotationFallImpact);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraSpringEffectDefinition.NativeFieldInfoPtr__rotationFallImpact)) = value;
			}
		}

		// Token: 0x170016ED RID: 5869
		// (get) Token: 0x0600487E RID: 18558 RVA: 0x001C971C File Offset: 0x001C791C
		// (set) Token: 0x0600487F RID: 18559 RVA: 0x00026AEE File Offset: 0x00024CEE
		public unsafe int _rotationFallImpactSoftness
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraSpringEffectDefinition.NativeFieldInfoPtr__rotationFallImpactSoftness);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraSpringEffectDefinition.NativeFieldInfoPtr__rotationFallImpactSoftness)) = value;
			}
		}

		// Token: 0x170016EE RID: 5870
		// (get) Token: 0x06004880 RID: 18560 RVA: 0x001C9744 File Offset: 0x001C7944
		// (set) Token: 0x06004881 RID: 18561 RVA: 0x00026B09 File Offset: 0x00024D09
		public unsafe float _rotationStrafeRoll
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraSpringEffectDefinition.NativeFieldInfoPtr__rotationStrafeRoll);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraSpringEffectDefinition.NativeFieldInfoPtr__rotationStrafeRoll)) = value;
			}
		}

		// Token: 0x0400306C RID: 12396
		private static readonly IntPtr NativeFieldInfoPtr__primaryPositionalSpringDefinition;

		// Token: 0x0400306D RID: 12397
		private static readonly IntPtr NativeFieldInfoPtr__primaryRotationalDefinition;

		// Token: 0x0400306E RID: 12398
		private static readonly IntPtr NativeFieldInfoPtr__bobPositionalRate;

		// Token: 0x0400306F RID: 12399
		private static readonly IntPtr NativeFieldInfoPtr__bobPositionalAmplitude;

		// Token: 0x04003070 RID: 12400
		private static readonly IntPtr NativeFieldInfoPtr__bobRotationalRate;

		// Token: 0x04003071 RID: 12401
		private static readonly IntPtr NativeFieldInfoPtr__bobRotationalAmplitude;

		// Token: 0x04003072 RID: 12402
		private static readonly IntPtr NativeFieldInfoPtr__bobInputVelocityScale;

		// Token: 0x04003073 RID: 12403
		private static readonly IntPtr NativeFieldInfoPtr__bobMaxInputVelocity;

		// Token: 0x04003074 RID: 12404
		private static readonly IntPtr NativeFieldInfoPtr__bobRequiresGroundContact;

		// Token: 0x04003075 RID: 12405
		private static readonly IntPtr NativeFieldInfoPtr__positionFallImpact;

		// Token: 0x04003076 RID: 12406
		private static readonly IntPtr NativeFieldInfoPtr__positionFallImpactSoftness;

		// Token: 0x04003077 RID: 12407
		private static readonly IntPtr NativeFieldInfoPtr__rotationFallImpact;

		// Token: 0x04003078 RID: 12408
		private static readonly IntPtr NativeFieldInfoPtr__rotationFallImpactSoftness;

		// Token: 0x04003079 RID: 12409
		private static readonly IntPtr NativeFieldInfoPtr__rotationStrafeRoll;

		// Token: 0x0400307A RID: 12410
		private static readonly IntPtr NativeMethodInfoPtr_get_PrimaryPositionalSpringDefinition_Public_get_SpringDefinition_0;

		// Token: 0x0400307B RID: 12411
		private static readonly IntPtr NativeMethodInfoPtr_get_PrimaryRotationalDefinition_Public_get_SpringDefinition_0;

		// Token: 0x0400307C RID: 12412
		private static readonly IntPtr NativeMethodInfoPtr_get_BobPositionalRate_Public_get_Vector3_0;

		// Token: 0x0400307D RID: 12413
		private static readonly IntPtr NativeMethodInfoPtr_get_BobPositionalAmplitude_Public_get_Vector3_0;

		// Token: 0x0400307E RID: 12414
		private static readonly IntPtr NativeMethodInfoPtr_get_BobRotationalRate_Public_get_Vector3_0;

		// Token: 0x0400307F RID: 12415
		private static readonly IntPtr NativeMethodInfoPtr_get_BobRotationalAmplitude_Public_get_Vector3_0;

		// Token: 0x04003080 RID: 12416
		private static readonly IntPtr NativeMethodInfoPtr_get_BobInputVelocityScale_Public_get_Single_0;

		// Token: 0x04003081 RID: 12417
		private static readonly IntPtr NativeMethodInfoPtr_get_BobMaxInputVelocity_Public_get_Single_0;

		// Token: 0x04003082 RID: 12418
		private static readonly IntPtr NativeMethodInfoPtr_get_BobRequiresGroundContact_Public_get_Boolean_0;

		// Token: 0x04003083 RID: 12419
		private static readonly IntPtr NativeMethodInfoPtr_get_PositionFallImpact_Public_get_Single_0;

		// Token: 0x04003084 RID: 12420
		private static readonly IntPtr NativeMethodInfoPtr_get_PositionFallImpactSoftness_Public_get_Int32_0;

		// Token: 0x04003085 RID: 12421
		private static readonly IntPtr NativeMethodInfoPtr_get_RotationFallImpact_Public_get_Single_0;

		// Token: 0x04003086 RID: 12422
		private static readonly IntPtr NativeMethodInfoPtr_get_RotationFallImpactSoftness_Public_get_Int32_0;

		// Token: 0x04003087 RID: 12423
		private static readonly IntPtr NativeMethodInfoPtr_get_RotationStrafeRoll_Public_get_Single_0;

		// Token: 0x04003088 RID: 12424
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
