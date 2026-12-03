using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.KFC.Physics;
using Il2CppMonomiPark.SlimeRancher.Player;
using UnityEngine;

namespace Il2CppMonomiPark.KFC.FirstPerson.SpringEffect
{
	// Token: 0x0200033E RID: 830
	public class ObjectSpringEffectDefinition : ScriptableObject
	{
		// Token: 0x060048BD RID: 18621 RVA: 0x001CA3A4 File Offset: 0x001C85A4
		// Note: this type is marked as 'beforefieldinit'.
		static ObjectSpringEffectDefinition()
		{
			Il2CppClassPointerStore<ObjectSpringEffectDefinition>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.KFC.FirstPerson.SpringEffect", "ObjectSpringEffectDefinition");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ObjectSpringEffectDefinition>.NativeClassPtr);
			ObjectSpringEffectDefinition.NativeFieldInfoPtr__primaryPositionalSpringDefinition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectSpringEffectDefinition>.NativeClassPtr, "_primaryPositionalSpringDefinition");
			ObjectSpringEffectDefinition.NativeFieldInfoPtr__primaryRotationalDefinition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectSpringEffectDefinition>.NativeClassPtr, "_primaryRotationalDefinition");
			ObjectSpringEffectDefinition.NativeFieldInfoPtr__bobPositionalRate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectSpringEffectDefinition>.NativeClassPtr, "_bobPositionalRate");
			ObjectSpringEffectDefinition.NativeFieldInfoPtr__bobPositionalAmplitude = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectSpringEffectDefinition>.NativeClassPtr, "_bobPositionalAmplitude");
			ObjectSpringEffectDefinition.NativeFieldInfoPtr__bobRotationalRate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectSpringEffectDefinition>.NativeClassPtr, "_bobRotationalRate");
			ObjectSpringEffectDefinition.NativeFieldInfoPtr__bobRotationalAmplitude = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectSpringEffectDefinition>.NativeClassPtr, "_bobRotationalAmplitude");
			ObjectSpringEffectDefinition.NativeFieldInfoPtr__bobInputVelocityScale = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectSpringEffectDefinition>.NativeClassPtr, "_bobInputVelocityScale");
			ObjectSpringEffectDefinition.NativeFieldInfoPtr__bobMaxInputVelocity = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectSpringEffectDefinition>.NativeClassPtr, "_bobMaxInputVelocity");
			ObjectSpringEffectDefinition.NativeFieldInfoPtr__bobRequiresGroundContact = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectSpringEffectDefinition>.NativeClassPtr, "_bobRequiresGroundContact");
			ObjectSpringEffectDefinition.NativeFieldInfoPtr__positionFallImpact = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectSpringEffectDefinition>.NativeClassPtr, "_positionFallImpact");
			ObjectSpringEffectDefinition.NativeFieldInfoPtr__positionFallImpactSoftness = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectSpringEffectDefinition>.NativeClassPtr, "_positionFallImpactSoftness");
			ObjectSpringEffectDefinition.NativeFieldInfoPtr__rotationFallImpact = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectSpringEffectDefinition>.NativeClassPtr, "_rotationFallImpact");
			ObjectSpringEffectDefinition.NativeFieldInfoPtr__rotationFallImpactSoftness = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectSpringEffectDefinition>.NativeClassPtr, "_rotationFallImpactSoftness");
			ObjectSpringEffectDefinition.NativeFieldInfoPtr__rotationLookSway = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectSpringEffectDefinition>.NativeClassPtr, "_rotationLookSway");
			ObjectSpringEffectDefinition.NativeFieldInfoPtr__positionMaxInputVelocity = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectSpringEffectDefinition>.NativeClassPtr, "_positionMaxInputVelocity");
			ObjectSpringEffectDefinition.NativeFieldInfoPtr__rotationVerticalSway = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectSpringEffectDefinition>.NativeClassPtr, "_rotationVerticalSway");
			ObjectSpringEffectDefinition.NativeFieldInfoPtr__rotationStrafeSway = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectSpringEffectDefinition>.NativeClassPtr, "_rotationStrafeSway");
			ObjectSpringEffectDefinition.NativeFieldInfoPtr__positionMoveSlide = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectSpringEffectDefinition>.NativeClassPtr, "_positionMoveSlide");
			ObjectSpringEffectDefinition.NativeFieldInfoPtr__positionFallRetract = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectSpringEffectDefinition>.NativeClassPtr, "_positionFallRetract");
			ObjectSpringEffectDefinition.NativeFieldInfoPtr__stepMinVelocity = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectSpringEffectDefinition>.NativeClassPtr, "_stepMinVelocity");
			ObjectSpringEffectDefinition.NativeFieldInfoPtr__stepSoftness = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectSpringEffectDefinition>.NativeClassPtr, "_stepSoftness");
			ObjectSpringEffectDefinition.NativeFieldInfoPtr__stepPositionForce = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectSpringEffectDefinition>.NativeClassPtr, "_stepPositionForce");
			ObjectSpringEffectDefinition.NativeFieldInfoPtr__stepRotationForce = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectSpringEffectDefinition>.NativeClassPtr, "_stepRotationForce");
			ObjectSpringEffectDefinition.NativeFieldInfoPtr__stepForceScale = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectSpringEffectDefinition>.NativeClassPtr, "_stepForceScale");
			ObjectSpringEffectDefinition.NativeFieldInfoPtr__rotationCameraLag = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectSpringEffectDefinition>.NativeClassPtr, "_rotationCameraLag");
			ObjectSpringEffectDefinition.NativeFieldInfoPtr__positionCameraLag = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectSpringEffectDefinition>.NativeClassPtr, "_positionCameraLag");
			ObjectSpringEffectDefinition.NativeFieldInfoPtr__cameraLagRequiresGroundContact = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectSpringEffectDefinition>.NativeClassPtr, "_cameraLagRequiresGroundContact");
			ObjectSpringEffectDefinition.NativeFieldInfoPtr__cameraLagMinimumVelocityMagnitude = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectSpringEffectDefinition>.NativeClassPtr, "_cameraLagMinimumVelocityMagnitude");
			ObjectSpringEffectDefinition.NativeMethodInfoPtr_get_PrimaryPositionalSpringDefinition_Public_get_SpringDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectSpringEffectDefinition>.NativeClassPtr, 100673591);
			ObjectSpringEffectDefinition.NativeMethodInfoPtr_get_PrimaryRotationalDefinition_Public_get_SpringDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectSpringEffectDefinition>.NativeClassPtr, 100673592);
			ObjectSpringEffectDefinition.NativeMethodInfoPtr_get_BobPositionalRate_Public_get_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectSpringEffectDefinition>.NativeClassPtr, 100673593);
			ObjectSpringEffectDefinition.NativeMethodInfoPtr_get_BobPositionalAmplitude_Public_get_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectSpringEffectDefinition>.NativeClassPtr, 100673594);
			ObjectSpringEffectDefinition.NativeMethodInfoPtr_get_BobRotationalRate_Public_get_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectSpringEffectDefinition>.NativeClassPtr, 100673595);
			ObjectSpringEffectDefinition.NativeMethodInfoPtr_get_BobRotationalAmplitude_Public_get_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectSpringEffectDefinition>.NativeClassPtr, 100673596);
			ObjectSpringEffectDefinition.NativeMethodInfoPtr_get_BobInputVelocityScale_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectSpringEffectDefinition>.NativeClassPtr, 100673597);
			ObjectSpringEffectDefinition.NativeMethodInfoPtr_get_BobMaxInputVelocity_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectSpringEffectDefinition>.NativeClassPtr, 100673598);
			ObjectSpringEffectDefinition.NativeMethodInfoPtr_get_BobRequiresGroundContact_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectSpringEffectDefinition>.NativeClassPtr, 100673599);
			ObjectSpringEffectDefinition.NativeMethodInfoPtr_get_PositionFallImpact_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectSpringEffectDefinition>.NativeClassPtr, 100673600);
			ObjectSpringEffectDefinition.NativeMethodInfoPtr_get_PositionFallImpactSoftness_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectSpringEffectDefinition>.NativeClassPtr, 100673601);
			ObjectSpringEffectDefinition.NativeMethodInfoPtr_get_RotationFallImpact_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectSpringEffectDefinition>.NativeClassPtr, 100673602);
			ObjectSpringEffectDefinition.NativeMethodInfoPtr_get_RotationFallImpactSoftness_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectSpringEffectDefinition>.NativeClassPtr, 100673603);
			ObjectSpringEffectDefinition.NativeMethodInfoPtr_get_RotationLookSway_Public_get_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectSpringEffectDefinition>.NativeClassPtr, 100673604);
			ObjectSpringEffectDefinition.NativeMethodInfoPtr_get_PositionMaxInputVelocity_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectSpringEffectDefinition>.NativeClassPtr, 100673605);
			ObjectSpringEffectDefinition.NativeMethodInfoPtr_get_RotationVerticalSway_Public_get_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectSpringEffectDefinition>.NativeClassPtr, 100673606);
			ObjectSpringEffectDefinition.NativeMethodInfoPtr_get_RotationStrafeSway_Public_get_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectSpringEffectDefinition>.NativeClassPtr, 100673607);
			ObjectSpringEffectDefinition.NativeMethodInfoPtr_get_PositionMoveSlide_Public_get_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectSpringEffectDefinition>.NativeClassPtr, 100673608);
			ObjectSpringEffectDefinition.NativeMethodInfoPtr_get_PositionFallRetract_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectSpringEffectDefinition>.NativeClassPtr, 100673609);
			ObjectSpringEffectDefinition.NativeMethodInfoPtr_get_StepMinVelocity_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectSpringEffectDefinition>.NativeClassPtr, 100673610);
			ObjectSpringEffectDefinition.NativeMethodInfoPtr_get_StepSoftness_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectSpringEffectDefinition>.NativeClassPtr, 100673611);
			ObjectSpringEffectDefinition.NativeMethodInfoPtr_get_StepPositionForce_Public_get_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectSpringEffectDefinition>.NativeClassPtr, 100673612);
			ObjectSpringEffectDefinition.NativeMethodInfoPtr_get_StepRotationForce_Public_get_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectSpringEffectDefinition>.NativeClassPtr, 100673613);
			ObjectSpringEffectDefinition.NativeMethodInfoPtr_get_StepForceScale_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectSpringEffectDefinition>.NativeClassPtr, 100673614);
			ObjectSpringEffectDefinition.NativeMethodInfoPtr_get_RotationCameraLag_Public_get_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectSpringEffectDefinition>.NativeClassPtr, 100673615);
			ObjectSpringEffectDefinition.NativeMethodInfoPtr_get_PositionCameraLag_Public_get_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectSpringEffectDefinition>.NativeClassPtr, 100673616);
			ObjectSpringEffectDefinition.NativeMethodInfoPtr_get_CameraLagRequiresGroundContact_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectSpringEffectDefinition>.NativeClassPtr, 100673617);
			ObjectSpringEffectDefinition.NativeMethodInfoPtr_get_CameraLagMinimumVelocityMagnitude_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectSpringEffectDefinition>.NativeClassPtr, 100673618);
			ObjectSpringEffectDefinition.NativeMethodInfoPtr_SetPositionalValues_Public_Void_PositionScaledSpringValues_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectSpringEffectDefinition>.NativeClassPtr, 100673619);
			ObjectSpringEffectDefinition.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectSpringEffectDefinition>.NativeClassPtr, 100673620);
		}

		// Token: 0x1700172B RID: 5931
		// (get) Token: 0x060048BE RID: 18622 RVA: 0x001CA85C File Offset: 0x001C8A5C
		public unsafe SpringDefinition PrimaryPositionalSpringDefinition
		{
			[CallerCount(20)]
			[CachedScanResults(RefRangeStart = 60, RefRangeEnd = 80, XrefRangeStart = 60, XrefRangeEnd = 80, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectSpringEffectDefinition.NativeMethodInfoPtr_get_PrimaryPositionalSpringDefinition_Public_get_SpringDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SpringDefinition>(intPtr3) : null;
			}
		}

		// Token: 0x1700172C RID: 5932
		// (get) Token: 0x060048BF RID: 18623 RVA: 0x001CA89C File Offset: 0x001C8A9C
		public unsafe SpringDefinition PrimaryRotationalDefinition
		{
			[CallerCount(731)]
			[CachedScanResults(RefRangeStart = 276, RefRangeEnd = 1007, XrefRangeStart = 276, XrefRangeEnd = 1007, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectSpringEffectDefinition.NativeMethodInfoPtr_get_PrimaryRotationalDefinition_Public_get_SpringDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SpringDefinition>(intPtr3) : null;
			}
		}

		// Token: 0x1700172D RID: 5933
		// (get) Token: 0x060048C0 RID: 18624 RVA: 0x001CA8DC File Offset: 0x001C8ADC
		public unsafe Vector3 BobPositionalRate
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectSpringEffectDefinition.NativeMethodInfoPtr_get_BobPositionalRate_Public_get_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700172E RID: 5934
		// (get) Token: 0x060048C1 RID: 18625 RVA: 0x001CA918 File Offset: 0x001C8B18
		public unsafe Vector3 BobPositionalAmplitude
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectSpringEffectDefinition.NativeMethodInfoPtr_get_BobPositionalAmplitude_Public_get_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700172F RID: 5935
		// (get) Token: 0x060048C2 RID: 18626 RVA: 0x001CA954 File Offset: 0x001C8B54
		public unsafe Vector3 BobRotationalRate
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectSpringEffectDefinition.NativeMethodInfoPtr_get_BobRotationalRate_Public_get_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17001730 RID: 5936
		// (get) Token: 0x060048C3 RID: 18627 RVA: 0x001CA990 File Offset: 0x001C8B90
		public unsafe Vector3 BobRotationalAmplitude
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectSpringEffectDefinition.NativeMethodInfoPtr_get_BobRotationalAmplitude_Public_get_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17001731 RID: 5937
		// (get) Token: 0x060048C4 RID: 18628 RVA: 0x001CA9CC File Offset: 0x001C8BCC
		public unsafe float BobInputVelocityScale
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectSpringEffectDefinition.NativeMethodInfoPtr_get_BobInputVelocityScale_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17001732 RID: 5938
		// (get) Token: 0x060048C5 RID: 18629 RVA: 0x001CAA08 File Offset: 0x001C8C08
		public unsafe float BobMaxInputVelocity
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectSpringEffectDefinition.NativeMethodInfoPtr_get_BobMaxInputVelocity_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17001733 RID: 5939
		// (get) Token: 0x060048C6 RID: 18630 RVA: 0x001CAA44 File Offset: 0x001C8C44
		public unsafe bool BobRequiresGroundContact
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectSpringEffectDefinition.NativeMethodInfoPtr_get_BobRequiresGroundContact_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17001734 RID: 5940
		// (get) Token: 0x060048C7 RID: 18631 RVA: 0x001CAA80 File Offset: 0x001C8C80
		public unsafe float PositionFallImpact
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectSpringEffectDefinition.NativeMethodInfoPtr_get_PositionFallImpact_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17001735 RID: 5941
		// (get) Token: 0x060048C8 RID: 18632 RVA: 0x001CAABC File Offset: 0x001C8CBC
		public unsafe int PositionFallImpactSoftness
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectSpringEffectDefinition.NativeMethodInfoPtr_get_PositionFallImpactSoftness_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17001736 RID: 5942
		// (get) Token: 0x060048C9 RID: 18633 RVA: 0x001CAAF8 File Offset: 0x001C8CF8
		public unsafe float RotationFallImpact
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectSpringEffectDefinition.NativeMethodInfoPtr_get_RotationFallImpact_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17001737 RID: 5943
		// (get) Token: 0x060048CA RID: 18634 RVA: 0x001CAB34 File Offset: 0x001C8D34
		public unsafe int RotationFallImpactSoftness
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 106933, RefRangeEnd = 106937, XrefRangeStart = 106933, XrefRangeEnd = 106937, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectSpringEffectDefinition.NativeMethodInfoPtr_get_RotationFallImpactSoftness_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17001738 RID: 5944
		// (get) Token: 0x060048CB RID: 18635 RVA: 0x001CAB70 File Offset: 0x001C8D70
		public unsafe Vector3 RotationLookSway
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectSpringEffectDefinition.NativeMethodInfoPtr_get_RotationLookSway_Public_get_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17001739 RID: 5945
		// (get) Token: 0x060048CC RID: 18636 RVA: 0x001CABAC File Offset: 0x001C8DAC
		public unsafe float PositionMaxInputVelocity
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 120442, RefRangeEnd = 120444, XrefRangeStart = 120442, XrefRangeEnd = 120442, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectSpringEffectDefinition.NativeMethodInfoPtr_get_PositionMaxInputVelocity_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700173A RID: 5946
		// (get) Token: 0x060048CD RID: 18637 RVA: 0x001CABE8 File Offset: 0x001C8DE8
		public unsafe Vector3 RotationVerticalSway
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectSpringEffectDefinition.NativeMethodInfoPtr_get_RotationVerticalSway_Public_get_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700173B RID: 5947
		// (get) Token: 0x060048CE RID: 18638 RVA: 0x001CAC24 File Offset: 0x001C8E24
		public unsafe Vector3 RotationStrafeSway
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectSpringEffectDefinition.NativeMethodInfoPtr_get_RotationStrafeSway_Public_get_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700173C RID: 5948
		// (get) Token: 0x060048CF RID: 18639 RVA: 0x001CAC60 File Offset: 0x001C8E60
		public unsafe Vector3 PositionMoveSlide
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectSpringEffectDefinition.NativeMethodInfoPtr_get_PositionMoveSlide_Public_get_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700173D RID: 5949
		// (get) Token: 0x060048D0 RID: 18640 RVA: 0x001CAC9C File Offset: 0x001C8E9C
		public unsafe float PositionFallRetract
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectSpringEffectDefinition.NativeMethodInfoPtr_get_PositionFallRetract_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700173E RID: 5950
		// (get) Token: 0x060048D1 RID: 18641 RVA: 0x001CACD8 File Offset: 0x001C8ED8
		public unsafe float StepMinVelocity
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectSpringEffectDefinition.NativeMethodInfoPtr_get_StepMinVelocity_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700173F RID: 5951
		// (get) Token: 0x060048D2 RID: 18642 RVA: 0x001CAD14 File Offset: 0x001C8F14
		public unsafe int StepSoftness
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectSpringEffectDefinition.NativeMethodInfoPtr_get_StepSoftness_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17001740 RID: 5952
		// (get) Token: 0x060048D3 RID: 18643 RVA: 0x001CAD50 File Offset: 0x001C8F50
		public unsafe Vector3 StepPositionForce
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectSpringEffectDefinition.NativeMethodInfoPtr_get_StepPositionForce_Public_get_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17001741 RID: 5953
		// (get) Token: 0x060048D4 RID: 18644 RVA: 0x001CAD8C File Offset: 0x001C8F8C
		public unsafe Vector3 StepRotationForce
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectSpringEffectDefinition.NativeMethodInfoPtr_get_StepRotationForce_Public_get_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17001742 RID: 5954
		// (get) Token: 0x060048D5 RID: 18645 RVA: 0x001CADC8 File Offset: 0x001C8FC8
		public unsafe float StepForceScale
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectSpringEffectDefinition.NativeMethodInfoPtr_get_StepForceScale_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17001743 RID: 5955
		// (get) Token: 0x060048D6 RID: 18646 RVA: 0x001CAE04 File Offset: 0x001C9004
		public unsafe Vector2 RotationCameraLag
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectSpringEffectDefinition.NativeMethodInfoPtr_get_RotationCameraLag_Public_get_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17001744 RID: 5956
		// (get) Token: 0x060048D7 RID: 18647 RVA: 0x001CAE40 File Offset: 0x001C9040
		public unsafe Vector2 PositionCameraLag
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectSpringEffectDefinition.NativeMethodInfoPtr_get_PositionCameraLag_Public_get_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17001745 RID: 5957
		// (get) Token: 0x060048D8 RID: 18648 RVA: 0x001CAE7C File Offset: 0x001C907C
		public unsafe bool CameraLagRequiresGroundContact
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectSpringEffectDefinition.NativeMethodInfoPtr_get_CameraLagRequiresGroundContact_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17001746 RID: 5958
		// (get) Token: 0x060048D9 RID: 18649 RVA: 0x001CAEB8 File Offset: 0x001C90B8
		public unsafe float CameraLagMinimumVelocityMagnitude
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectSpringEffectDefinition.NativeMethodInfoPtr_get_CameraLagMinimumVelocityMagnitude_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060048DA RID: 18650 RVA: 0x001CAEF4 File Offset: 0x001C90F4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 120444, RefRangeEnd = 120445, XrefRangeStart = 120444, XrefRangeEnd = 120444, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetPositionalValues(FirstPersonItemsScaleControl.PositionScaledSpringValues newPositionalValues)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(newPositionalValues);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectSpringEffectDefinition.NativeMethodInfoPtr_SetPositionalValues_Public_Void_PositionScaledSpringValues_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060048DB RID: 18651 RVA: 0x001CAF38 File Offset: 0x001C9138
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 120445, XrefRangeEnd = 120450, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObjectSpringEffectDefinition() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ObjectSpringEffectDefinition>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectSpringEffectDefinition.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060048DC RID: 18652 RVA: 0x00026D29 File Offset: 0x00024F29
		public ObjectSpringEffectDefinition(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x1700170F RID: 5903
		// (get) Token: 0x060048DD RID: 18653 RVA: 0x001CAF74 File Offset: 0x001C9174
		// (set) Token: 0x060048DE RID: 18654 RVA: 0x00026D32 File Offset: 0x00024F32
		public unsafe SpringDefinition _primaryPositionalSpringDefinition
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectSpringEffectDefinition.NativeFieldInfoPtr__primaryPositionalSpringDefinition);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SpringDefinition>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectSpringEffectDefinition.NativeFieldInfoPtr__primaryPositionalSpringDefinition), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001710 RID: 5904
		// (get) Token: 0x060048DF RID: 18655 RVA: 0x001CAFA4 File Offset: 0x001C91A4
		// (set) Token: 0x060048E0 RID: 18656 RVA: 0x00026D51 File Offset: 0x00024F51
		public unsafe SpringDefinition _primaryRotationalDefinition
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectSpringEffectDefinition.NativeFieldInfoPtr__primaryRotationalDefinition);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SpringDefinition>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectSpringEffectDefinition.NativeFieldInfoPtr__primaryRotationalDefinition), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001711 RID: 5905
		// (get) Token: 0x060048E1 RID: 18657 RVA: 0x001CAFD4 File Offset: 0x001C91D4
		// (set) Token: 0x060048E2 RID: 18658 RVA: 0x00026D70 File Offset: 0x00024F70
		public unsafe Vector3 _bobPositionalRate
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectSpringEffectDefinition.NativeFieldInfoPtr__bobPositionalRate);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectSpringEffectDefinition.NativeFieldInfoPtr__bobPositionalRate)) = value;
			}
		}

		// Token: 0x17001712 RID: 5906
		// (get) Token: 0x060048E3 RID: 18659 RVA: 0x001CAFFC File Offset: 0x001C91FC
		// (set) Token: 0x060048E4 RID: 18660 RVA: 0x00026D8B File Offset: 0x00024F8B
		public unsafe Vector3 _bobPositionalAmplitude
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectSpringEffectDefinition.NativeFieldInfoPtr__bobPositionalAmplitude);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectSpringEffectDefinition.NativeFieldInfoPtr__bobPositionalAmplitude)) = value;
			}
		}

		// Token: 0x17001713 RID: 5907
		// (get) Token: 0x060048E5 RID: 18661 RVA: 0x001CB024 File Offset: 0x001C9224
		// (set) Token: 0x060048E6 RID: 18662 RVA: 0x00026DA6 File Offset: 0x00024FA6
		public unsafe Vector3 _bobRotationalRate
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectSpringEffectDefinition.NativeFieldInfoPtr__bobRotationalRate);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectSpringEffectDefinition.NativeFieldInfoPtr__bobRotationalRate)) = value;
			}
		}

		// Token: 0x17001714 RID: 5908
		// (get) Token: 0x060048E7 RID: 18663 RVA: 0x001CB04C File Offset: 0x001C924C
		// (set) Token: 0x060048E8 RID: 18664 RVA: 0x00026DC1 File Offset: 0x00024FC1
		public unsafe Vector3 _bobRotationalAmplitude
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectSpringEffectDefinition.NativeFieldInfoPtr__bobRotationalAmplitude);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectSpringEffectDefinition.NativeFieldInfoPtr__bobRotationalAmplitude)) = value;
			}
		}

		// Token: 0x17001715 RID: 5909
		// (get) Token: 0x060048E9 RID: 18665 RVA: 0x001CB074 File Offset: 0x001C9274
		// (set) Token: 0x060048EA RID: 18666 RVA: 0x00026DDC File Offset: 0x00024FDC
		public unsafe float _bobInputVelocityScale
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectSpringEffectDefinition.NativeFieldInfoPtr__bobInputVelocityScale);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectSpringEffectDefinition.NativeFieldInfoPtr__bobInputVelocityScale)) = value;
			}
		}

		// Token: 0x17001716 RID: 5910
		// (get) Token: 0x060048EB RID: 18667 RVA: 0x001CB09C File Offset: 0x001C929C
		// (set) Token: 0x060048EC RID: 18668 RVA: 0x00026DF7 File Offset: 0x00024FF7
		public unsafe float _bobMaxInputVelocity
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectSpringEffectDefinition.NativeFieldInfoPtr__bobMaxInputVelocity);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectSpringEffectDefinition.NativeFieldInfoPtr__bobMaxInputVelocity)) = value;
			}
		}

		// Token: 0x17001717 RID: 5911
		// (get) Token: 0x060048ED RID: 18669 RVA: 0x001CB0C4 File Offset: 0x001C92C4
		// (set) Token: 0x060048EE RID: 18670 RVA: 0x00026E12 File Offset: 0x00025012
		public unsafe bool _bobRequiresGroundContact
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectSpringEffectDefinition.NativeFieldInfoPtr__bobRequiresGroundContact);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectSpringEffectDefinition.NativeFieldInfoPtr__bobRequiresGroundContact)) = value;
			}
		}

		// Token: 0x17001718 RID: 5912
		// (get) Token: 0x060048EF RID: 18671 RVA: 0x001CB0EC File Offset: 0x001C92EC
		// (set) Token: 0x060048F0 RID: 18672 RVA: 0x00026E2D File Offset: 0x0002502D
		public unsafe float _positionFallImpact
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectSpringEffectDefinition.NativeFieldInfoPtr__positionFallImpact);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectSpringEffectDefinition.NativeFieldInfoPtr__positionFallImpact)) = value;
			}
		}

		// Token: 0x17001719 RID: 5913
		// (get) Token: 0x060048F1 RID: 18673 RVA: 0x001CB114 File Offset: 0x001C9314
		// (set) Token: 0x060048F2 RID: 18674 RVA: 0x00026E48 File Offset: 0x00025048
		public unsafe int _positionFallImpactSoftness
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectSpringEffectDefinition.NativeFieldInfoPtr__positionFallImpactSoftness);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectSpringEffectDefinition.NativeFieldInfoPtr__positionFallImpactSoftness)) = value;
			}
		}

		// Token: 0x1700171A RID: 5914
		// (get) Token: 0x060048F3 RID: 18675 RVA: 0x001CB13C File Offset: 0x001C933C
		// (set) Token: 0x060048F4 RID: 18676 RVA: 0x00026E63 File Offset: 0x00025063
		public unsafe float _rotationFallImpact
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectSpringEffectDefinition.NativeFieldInfoPtr__rotationFallImpact);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectSpringEffectDefinition.NativeFieldInfoPtr__rotationFallImpact)) = value;
			}
		}

		// Token: 0x1700171B RID: 5915
		// (get) Token: 0x060048F5 RID: 18677 RVA: 0x001CB164 File Offset: 0x001C9364
		// (set) Token: 0x060048F6 RID: 18678 RVA: 0x00026E7E File Offset: 0x0002507E
		public unsafe int _rotationFallImpactSoftness
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectSpringEffectDefinition.NativeFieldInfoPtr__rotationFallImpactSoftness);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectSpringEffectDefinition.NativeFieldInfoPtr__rotationFallImpactSoftness)) = value;
			}
		}

		// Token: 0x1700171C RID: 5916
		// (get) Token: 0x060048F7 RID: 18679 RVA: 0x001CB18C File Offset: 0x001C938C
		// (set) Token: 0x060048F8 RID: 18680 RVA: 0x00026E99 File Offset: 0x00025099
		public unsafe Vector3 _rotationLookSway
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectSpringEffectDefinition.NativeFieldInfoPtr__rotationLookSway);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectSpringEffectDefinition.NativeFieldInfoPtr__rotationLookSway)) = value;
			}
		}

		// Token: 0x1700171D RID: 5917
		// (get) Token: 0x060048F9 RID: 18681 RVA: 0x001CB1B4 File Offset: 0x001C93B4
		// (set) Token: 0x060048FA RID: 18682 RVA: 0x00026EB4 File Offset: 0x000250B4
		public unsafe float _positionMaxInputVelocity
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectSpringEffectDefinition.NativeFieldInfoPtr__positionMaxInputVelocity);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectSpringEffectDefinition.NativeFieldInfoPtr__positionMaxInputVelocity)) = value;
			}
		}

		// Token: 0x1700171E RID: 5918
		// (get) Token: 0x060048FB RID: 18683 RVA: 0x001CB1DC File Offset: 0x001C93DC
		// (set) Token: 0x060048FC RID: 18684 RVA: 0x00026ECF File Offset: 0x000250CF
		public unsafe Vector3 _rotationVerticalSway
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectSpringEffectDefinition.NativeFieldInfoPtr__rotationVerticalSway);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectSpringEffectDefinition.NativeFieldInfoPtr__rotationVerticalSway)) = value;
			}
		}

		// Token: 0x1700171F RID: 5919
		// (get) Token: 0x060048FD RID: 18685 RVA: 0x001CB204 File Offset: 0x001C9404
		// (set) Token: 0x060048FE RID: 18686 RVA: 0x00026EEA File Offset: 0x000250EA
		public unsafe Vector3 _rotationStrafeSway
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectSpringEffectDefinition.NativeFieldInfoPtr__rotationStrafeSway);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectSpringEffectDefinition.NativeFieldInfoPtr__rotationStrafeSway)) = value;
			}
		}

		// Token: 0x17001720 RID: 5920
		// (get) Token: 0x060048FF RID: 18687 RVA: 0x001CB22C File Offset: 0x001C942C
		// (set) Token: 0x06004900 RID: 18688 RVA: 0x00026F05 File Offset: 0x00025105
		public unsafe Vector3 _positionMoveSlide
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectSpringEffectDefinition.NativeFieldInfoPtr__positionMoveSlide);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectSpringEffectDefinition.NativeFieldInfoPtr__positionMoveSlide)) = value;
			}
		}

		// Token: 0x17001721 RID: 5921
		// (get) Token: 0x06004901 RID: 18689 RVA: 0x001CB254 File Offset: 0x001C9454
		// (set) Token: 0x06004902 RID: 18690 RVA: 0x00026F20 File Offset: 0x00025120
		public unsafe float _positionFallRetract
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectSpringEffectDefinition.NativeFieldInfoPtr__positionFallRetract);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectSpringEffectDefinition.NativeFieldInfoPtr__positionFallRetract)) = value;
			}
		}

		// Token: 0x17001722 RID: 5922
		// (get) Token: 0x06004903 RID: 18691 RVA: 0x001CB27C File Offset: 0x001C947C
		// (set) Token: 0x06004904 RID: 18692 RVA: 0x00026F3B File Offset: 0x0002513B
		public unsafe float _stepMinVelocity
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectSpringEffectDefinition.NativeFieldInfoPtr__stepMinVelocity);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectSpringEffectDefinition.NativeFieldInfoPtr__stepMinVelocity)) = value;
			}
		}

		// Token: 0x17001723 RID: 5923
		// (get) Token: 0x06004905 RID: 18693 RVA: 0x001CB2A4 File Offset: 0x001C94A4
		// (set) Token: 0x06004906 RID: 18694 RVA: 0x00026F56 File Offset: 0x00025156
		public unsafe int _stepSoftness
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectSpringEffectDefinition.NativeFieldInfoPtr__stepSoftness);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectSpringEffectDefinition.NativeFieldInfoPtr__stepSoftness)) = value;
			}
		}

		// Token: 0x17001724 RID: 5924
		// (get) Token: 0x06004907 RID: 18695 RVA: 0x001CB2CC File Offset: 0x001C94CC
		// (set) Token: 0x06004908 RID: 18696 RVA: 0x00026F71 File Offset: 0x00025171
		public unsafe Vector3 _stepPositionForce
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectSpringEffectDefinition.NativeFieldInfoPtr__stepPositionForce);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectSpringEffectDefinition.NativeFieldInfoPtr__stepPositionForce)) = value;
			}
		}

		// Token: 0x17001725 RID: 5925
		// (get) Token: 0x06004909 RID: 18697 RVA: 0x001CB2F4 File Offset: 0x001C94F4
		// (set) Token: 0x0600490A RID: 18698 RVA: 0x00026F8C File Offset: 0x0002518C
		public unsafe Vector3 _stepRotationForce
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectSpringEffectDefinition.NativeFieldInfoPtr__stepRotationForce);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectSpringEffectDefinition.NativeFieldInfoPtr__stepRotationForce)) = value;
			}
		}

		// Token: 0x17001726 RID: 5926
		// (get) Token: 0x0600490B RID: 18699 RVA: 0x001CB31C File Offset: 0x001C951C
		// (set) Token: 0x0600490C RID: 18700 RVA: 0x00026FA7 File Offset: 0x000251A7
		public unsafe float _stepForceScale
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectSpringEffectDefinition.NativeFieldInfoPtr__stepForceScale);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectSpringEffectDefinition.NativeFieldInfoPtr__stepForceScale)) = value;
			}
		}

		// Token: 0x17001727 RID: 5927
		// (get) Token: 0x0600490D RID: 18701 RVA: 0x001CB344 File Offset: 0x001C9544
		// (set) Token: 0x0600490E RID: 18702 RVA: 0x00026FC2 File Offset: 0x000251C2
		public unsafe Vector2 _rotationCameraLag
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectSpringEffectDefinition.NativeFieldInfoPtr__rotationCameraLag);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectSpringEffectDefinition.NativeFieldInfoPtr__rotationCameraLag)) = value;
			}
		}

		// Token: 0x17001728 RID: 5928
		// (get) Token: 0x0600490F RID: 18703 RVA: 0x001CB36C File Offset: 0x001C956C
		// (set) Token: 0x06004910 RID: 18704 RVA: 0x00026FDD File Offset: 0x000251DD
		public unsafe Vector2 _positionCameraLag
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectSpringEffectDefinition.NativeFieldInfoPtr__positionCameraLag);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectSpringEffectDefinition.NativeFieldInfoPtr__positionCameraLag)) = value;
			}
		}

		// Token: 0x17001729 RID: 5929
		// (get) Token: 0x06004911 RID: 18705 RVA: 0x001CB394 File Offset: 0x001C9594
		// (set) Token: 0x06004912 RID: 18706 RVA: 0x00026FF8 File Offset: 0x000251F8
		public unsafe bool _cameraLagRequiresGroundContact
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectSpringEffectDefinition.NativeFieldInfoPtr__cameraLagRequiresGroundContact);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectSpringEffectDefinition.NativeFieldInfoPtr__cameraLagRequiresGroundContact)) = value;
			}
		}

		// Token: 0x1700172A RID: 5930
		// (get) Token: 0x06004913 RID: 18707 RVA: 0x001CB3BC File Offset: 0x001C95BC
		// (set) Token: 0x06004914 RID: 18708 RVA: 0x00027013 File Offset: 0x00025213
		public unsafe float _cameraLagMinimumVelocityMagnitude
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectSpringEffectDefinition.NativeFieldInfoPtr__cameraLagMinimumVelocityMagnitude);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectSpringEffectDefinition.NativeFieldInfoPtr__cameraLagMinimumVelocityMagnitude)) = value;
			}
		}

		// Token: 0x040030AF RID: 12463
		private static readonly IntPtr NativeFieldInfoPtr__primaryPositionalSpringDefinition;

		// Token: 0x040030B0 RID: 12464
		private static readonly IntPtr NativeFieldInfoPtr__primaryRotationalDefinition;

		// Token: 0x040030B1 RID: 12465
		private static readonly IntPtr NativeFieldInfoPtr__bobPositionalRate;

		// Token: 0x040030B2 RID: 12466
		private static readonly IntPtr NativeFieldInfoPtr__bobPositionalAmplitude;

		// Token: 0x040030B3 RID: 12467
		private static readonly IntPtr NativeFieldInfoPtr__bobRotationalRate;

		// Token: 0x040030B4 RID: 12468
		private static readonly IntPtr NativeFieldInfoPtr__bobRotationalAmplitude;

		// Token: 0x040030B5 RID: 12469
		private static readonly IntPtr NativeFieldInfoPtr__bobInputVelocityScale;

		// Token: 0x040030B6 RID: 12470
		private static readonly IntPtr NativeFieldInfoPtr__bobMaxInputVelocity;

		// Token: 0x040030B7 RID: 12471
		private static readonly IntPtr NativeFieldInfoPtr__bobRequiresGroundContact;

		// Token: 0x040030B8 RID: 12472
		private static readonly IntPtr NativeFieldInfoPtr__positionFallImpact;

		// Token: 0x040030B9 RID: 12473
		private static readonly IntPtr NativeFieldInfoPtr__positionFallImpactSoftness;

		// Token: 0x040030BA RID: 12474
		private static readonly IntPtr NativeFieldInfoPtr__rotationFallImpact;

		// Token: 0x040030BB RID: 12475
		private static readonly IntPtr NativeFieldInfoPtr__rotationFallImpactSoftness;

		// Token: 0x040030BC RID: 12476
		private static readonly IntPtr NativeFieldInfoPtr__rotationLookSway;

		// Token: 0x040030BD RID: 12477
		private static readonly IntPtr NativeFieldInfoPtr__positionMaxInputVelocity;

		// Token: 0x040030BE RID: 12478
		private static readonly IntPtr NativeFieldInfoPtr__rotationVerticalSway;

		// Token: 0x040030BF RID: 12479
		private static readonly IntPtr NativeFieldInfoPtr__rotationStrafeSway;

		// Token: 0x040030C0 RID: 12480
		private static readonly IntPtr NativeFieldInfoPtr__positionMoveSlide;

		// Token: 0x040030C1 RID: 12481
		private static readonly IntPtr NativeFieldInfoPtr__positionFallRetract;

		// Token: 0x040030C2 RID: 12482
		private static readonly IntPtr NativeFieldInfoPtr__stepMinVelocity;

		// Token: 0x040030C3 RID: 12483
		private static readonly IntPtr NativeFieldInfoPtr__stepSoftness;

		// Token: 0x040030C4 RID: 12484
		private static readonly IntPtr NativeFieldInfoPtr__stepPositionForce;

		// Token: 0x040030C5 RID: 12485
		private static readonly IntPtr NativeFieldInfoPtr__stepRotationForce;

		// Token: 0x040030C6 RID: 12486
		private static readonly IntPtr NativeFieldInfoPtr__stepForceScale;

		// Token: 0x040030C7 RID: 12487
		private static readonly IntPtr NativeFieldInfoPtr__rotationCameraLag;

		// Token: 0x040030C8 RID: 12488
		private static readonly IntPtr NativeFieldInfoPtr__positionCameraLag;

		// Token: 0x040030C9 RID: 12489
		private static readonly IntPtr NativeFieldInfoPtr__cameraLagRequiresGroundContact;

		// Token: 0x040030CA RID: 12490
		private static readonly IntPtr NativeFieldInfoPtr__cameraLagMinimumVelocityMagnitude;

		// Token: 0x040030CB RID: 12491
		private static readonly IntPtr NativeMethodInfoPtr_get_PrimaryPositionalSpringDefinition_Public_get_SpringDefinition_0;

		// Token: 0x040030CC RID: 12492
		private static readonly IntPtr NativeMethodInfoPtr_get_PrimaryRotationalDefinition_Public_get_SpringDefinition_0;

		// Token: 0x040030CD RID: 12493
		private static readonly IntPtr NativeMethodInfoPtr_get_BobPositionalRate_Public_get_Vector3_0;

		// Token: 0x040030CE RID: 12494
		private static readonly IntPtr NativeMethodInfoPtr_get_BobPositionalAmplitude_Public_get_Vector3_0;

		// Token: 0x040030CF RID: 12495
		private static readonly IntPtr NativeMethodInfoPtr_get_BobRotationalRate_Public_get_Vector3_0;

		// Token: 0x040030D0 RID: 12496
		private static readonly IntPtr NativeMethodInfoPtr_get_BobRotationalAmplitude_Public_get_Vector3_0;

		// Token: 0x040030D1 RID: 12497
		private static readonly IntPtr NativeMethodInfoPtr_get_BobInputVelocityScale_Public_get_Single_0;

		// Token: 0x040030D2 RID: 12498
		private static readonly IntPtr NativeMethodInfoPtr_get_BobMaxInputVelocity_Public_get_Single_0;

		// Token: 0x040030D3 RID: 12499
		private static readonly IntPtr NativeMethodInfoPtr_get_BobRequiresGroundContact_Public_get_Boolean_0;

		// Token: 0x040030D4 RID: 12500
		private static readonly IntPtr NativeMethodInfoPtr_get_PositionFallImpact_Public_get_Single_0;

		// Token: 0x040030D5 RID: 12501
		private static readonly IntPtr NativeMethodInfoPtr_get_PositionFallImpactSoftness_Public_get_Int32_0;

		// Token: 0x040030D6 RID: 12502
		private static readonly IntPtr NativeMethodInfoPtr_get_RotationFallImpact_Public_get_Single_0;

		// Token: 0x040030D7 RID: 12503
		private static readonly IntPtr NativeMethodInfoPtr_get_RotationFallImpactSoftness_Public_get_Int32_0;

		// Token: 0x040030D8 RID: 12504
		private static readonly IntPtr NativeMethodInfoPtr_get_RotationLookSway_Public_get_Vector3_0;

		// Token: 0x040030D9 RID: 12505
		private static readonly IntPtr NativeMethodInfoPtr_get_PositionMaxInputVelocity_Public_get_Single_0;

		// Token: 0x040030DA RID: 12506
		private static readonly IntPtr NativeMethodInfoPtr_get_RotationVerticalSway_Public_get_Vector3_0;

		// Token: 0x040030DB RID: 12507
		private static readonly IntPtr NativeMethodInfoPtr_get_RotationStrafeSway_Public_get_Vector3_0;

		// Token: 0x040030DC RID: 12508
		private static readonly IntPtr NativeMethodInfoPtr_get_PositionMoveSlide_Public_get_Vector3_0;

		// Token: 0x040030DD RID: 12509
		private static readonly IntPtr NativeMethodInfoPtr_get_PositionFallRetract_Public_get_Single_0;

		// Token: 0x040030DE RID: 12510
		private static readonly IntPtr NativeMethodInfoPtr_get_StepMinVelocity_Public_get_Single_0;

		// Token: 0x040030DF RID: 12511
		private static readonly IntPtr NativeMethodInfoPtr_get_StepSoftness_Public_get_Int32_0;

		// Token: 0x040030E0 RID: 12512
		private static readonly IntPtr NativeMethodInfoPtr_get_StepPositionForce_Public_get_Vector3_0;

		// Token: 0x040030E1 RID: 12513
		private static readonly IntPtr NativeMethodInfoPtr_get_StepRotationForce_Public_get_Vector3_0;

		// Token: 0x040030E2 RID: 12514
		private static readonly IntPtr NativeMethodInfoPtr_get_StepForceScale_Public_get_Single_0;

		// Token: 0x040030E3 RID: 12515
		private static readonly IntPtr NativeMethodInfoPtr_get_RotationCameraLag_Public_get_Vector2_0;

		// Token: 0x040030E4 RID: 12516
		private static readonly IntPtr NativeMethodInfoPtr_get_PositionCameraLag_Public_get_Vector2_0;

		// Token: 0x040030E5 RID: 12517
		private static readonly IntPtr NativeMethodInfoPtr_get_CameraLagRequiresGroundContact_Public_get_Boolean_0;

		// Token: 0x040030E6 RID: 12518
		private static readonly IntPtr NativeMethodInfoPtr_get_CameraLagMinimumVelocityMagnitude_Public_get_Single_0;

		// Token: 0x040030E7 RID: 12519
		private static readonly IntPtr NativeMethodInfoPtr_SetPositionalValues_Public_Void_PositionScaledSpringValues_0;

		// Token: 0x040030E8 RID: 12520
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
