using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine;

namespace Il2CppMonomiPark.KFC
{
	// Token: 0x0200032A RID: 810
	public class CharacterControllerParameters : ScriptableObject
	{
		// Token: 0x060046F7 RID: 18167 RVA: 0x001C3EB0 File Offset: 0x001C20B0
		// Note: this type is marked as 'beforefieldinit'.
		static CharacterControllerParameters()
		{
			Il2CppClassPointerStore<CharacterControllerParameters>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.KFC", "CharacterControllerParameters");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CharacterControllerParameters>.NativeClassPtr);
			CharacterControllerParameters.NativeFieldInfoPtr__maxGroundedMoveSpeed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CharacterControllerParameters>.NativeClassPtr, "_maxGroundedMoveSpeed");
			CharacterControllerParameters.NativeFieldInfoPtr__stableMovementSharpness = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CharacterControllerParameters>.NativeClassPtr, "_stableMovementSharpness");
			CharacterControllerParameters.NativeFieldInfoPtr__orientationSharpness = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CharacterControllerParameters>.NativeClassPtr, "_orientationSharpness");
			CharacterControllerParameters.NativeFieldInfoPtr__groundedDrag = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CharacterControllerParameters>.NativeClassPtr, "_groundedDrag");
			CharacterControllerParameters.NativeFieldInfoPtr__maxAirMoveSpeed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CharacterControllerParameters>.NativeClassPtr, "_maxAirMoveSpeed");
			CharacterControllerParameters.NativeFieldInfoPtr__airAccelerationSpeed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CharacterControllerParameters>.NativeClassPtr, "_airAccelerationSpeed");
			CharacterControllerParameters.NativeFieldInfoPtr__airMovementSharpness = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CharacterControllerParameters>.NativeClassPtr, "_airMovementSharpness");
			CharacterControllerParameters.NativeFieldInfoPtr__airDecelerationSharpness = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CharacterControllerParameters>.NativeClassPtr, "_airDecelerationSharpness");
			CharacterControllerParameters.NativeFieldInfoPtr__airborneDrag = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CharacterControllerParameters>.NativeClassPtr, "_airborneDrag");
			CharacterControllerParameters.NativeFieldInfoPtr__gravityMagnitude = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CharacterControllerParameters>.NativeClassPtr, "_gravityMagnitude");
			CharacterControllerParameters.NativeFieldInfoPtr__maxExternalForceFrames = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CharacterControllerParameters>.NativeClassPtr, "_maxExternalForceFrames");
			CharacterControllerParameters.NativeFieldInfoPtr__gravityAccumulationSharpness = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CharacterControllerParameters>.NativeClassPtr, "_gravityAccumulationSharpness");
			CharacterControllerParameters.NativeFieldInfoPtr__defaultMovementAndLookType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CharacterControllerParameters>.NativeClassPtr, "_defaultMovementAndLookType");
			CharacterControllerParameters.NativeFieldInfoPtr__abilityData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CharacterControllerParameters>.NativeClassPtr, "_abilityData");
			CharacterControllerParameters.NativeMethodInfoPtr_get_MaxGroundedMoveSpeed_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CharacterControllerParameters>.NativeClassPtr, 100673375);
			CharacterControllerParameters.NativeMethodInfoPtr_get_StableMovementSharpness_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CharacterControllerParameters>.NativeClassPtr, 100673376);
			CharacterControllerParameters.NativeMethodInfoPtr_get_OrientationSharpness_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CharacterControllerParameters>.NativeClassPtr, 100673377);
			CharacterControllerParameters.NativeMethodInfoPtr_get_MaxAirMoveSpeed_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CharacterControllerParameters>.NativeClassPtr, 100673378);
			CharacterControllerParameters.NativeMethodInfoPtr_get_AirAccelerationSpeed_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CharacterControllerParameters>.NativeClassPtr, 100673379);
			CharacterControllerParameters.NativeMethodInfoPtr_get_AirMovementSharpness_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CharacterControllerParameters>.NativeClassPtr, 100673380);
			CharacterControllerParameters.NativeMethodInfoPtr_get_AirDecelerationSharpness_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CharacterControllerParameters>.NativeClassPtr, 100673381);
			CharacterControllerParameters.NativeMethodInfoPtr_get_GravityAccumulationSharpness_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CharacterControllerParameters>.NativeClassPtr, 100673382);
			CharacterControllerParameters.NativeMethodInfoPtr_get_GravityMagnitude_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CharacterControllerParameters>.NativeClassPtr, 100673383);
			CharacterControllerParameters.NativeMethodInfoPtr_get_GroundedDrag_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CharacterControllerParameters>.NativeClassPtr, 100673384);
			CharacterControllerParameters.NativeMethodInfoPtr_get_AirborneDrag_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CharacterControllerParameters>.NativeClassPtr, 100673385);
			CharacterControllerParameters.NativeMethodInfoPtr_get_MaxExternalForceFrames_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CharacterControllerParameters>.NativeClassPtr, 100673386);
			CharacterControllerParameters.NativeMethodInfoPtr_get_DefaultMovementAndLookType_Public_get_CharacterMovementAndLookType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CharacterControllerParameters>.NativeClassPtr, 100673387);
			CharacterControllerParameters.NativeMethodInfoPtr_get_AbilityData_Public_get_Il2CppReferenceArray_1_AbilityData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CharacterControllerParameters>.NativeClassPtr, 100673388);
			CharacterControllerParameters.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CharacterControllerParameters>.NativeClassPtr, 100673389);
		}

		// Token: 0x1700166D RID: 5741
		// (get) Token: 0x060046F8 RID: 18168 RVA: 0x001C4124 File Offset: 0x001C2324
		public unsafe float MaxGroundedMoveSpeed
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CharacterControllerParameters.NativeMethodInfoPtr_get_MaxGroundedMoveSpeed_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700166E RID: 5742
		// (get) Token: 0x060046F9 RID: 18169 RVA: 0x001C4160 File Offset: 0x001C2360
		public unsafe float StableMovementSharpness
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CharacterControllerParameters.NativeMethodInfoPtr_get_StableMovementSharpness_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700166F RID: 5743
		// (get) Token: 0x060046FA RID: 18170 RVA: 0x001C419C File Offset: 0x001C239C
		public unsafe float OrientationSharpness
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CharacterControllerParameters.NativeMethodInfoPtr_get_OrientationSharpness_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17001670 RID: 5744
		// (get) Token: 0x060046FB RID: 18171 RVA: 0x001C41D8 File Offset: 0x001C23D8
		public unsafe float MaxAirMoveSpeed
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 29080, RefRangeEnd = 29081, XrefRangeStart = 29080, XrefRangeEnd = 29081, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CharacterControllerParameters.NativeMethodInfoPtr_get_MaxAirMoveSpeed_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17001671 RID: 5745
		// (get) Token: 0x060046FC RID: 18172 RVA: 0x001C4214 File Offset: 0x001C2414
		public unsafe float AirAccelerationSpeed
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CharacterControllerParameters.NativeMethodInfoPtr_get_AirAccelerationSpeed_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17001672 RID: 5746
		// (get) Token: 0x060046FD RID: 18173 RVA: 0x001C4250 File Offset: 0x001C2450
		public unsafe float AirMovementSharpness
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CharacterControllerParameters.NativeMethodInfoPtr_get_AirMovementSharpness_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17001673 RID: 5747
		// (get) Token: 0x060046FE RID: 18174 RVA: 0x001C428C File Offset: 0x001C248C
		public unsafe float AirDecelerationSharpness
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CharacterControllerParameters.NativeMethodInfoPtr_get_AirDecelerationSharpness_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17001674 RID: 5748
		// (get) Token: 0x060046FF RID: 18175 RVA: 0x001C42C8 File Offset: 0x001C24C8
		public unsafe float GravityAccumulationSharpness
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 94959, RefRangeEnd = 94960, XrefRangeStart = 94959, XrefRangeEnd = 94960, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CharacterControllerParameters.NativeMethodInfoPtr_get_GravityAccumulationSharpness_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17001675 RID: 5749
		// (get) Token: 0x06004700 RID: 18176 RVA: 0x001C4304 File Offset: 0x001C2504
		public unsafe float GravityMagnitude
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CharacterControllerParameters.NativeMethodInfoPtr_get_GravityMagnitude_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17001676 RID: 5750
		// (get) Token: 0x06004701 RID: 18177 RVA: 0x001C4340 File Offset: 0x001C2540
		public unsafe float GroundedDrag
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CharacterControllerParameters.NativeMethodInfoPtr_get_GroundedDrag_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17001677 RID: 5751
		// (get) Token: 0x06004702 RID: 18178 RVA: 0x001C437C File Offset: 0x001C257C
		public unsafe float AirborneDrag
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CharacterControllerParameters.NativeMethodInfoPtr_get_AirborneDrag_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17001678 RID: 5752
		// (get) Token: 0x06004703 RID: 18179 RVA: 0x001C43B8 File Offset: 0x001C25B8
		public unsafe int MaxExternalForceFrames
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 37129, RefRangeEnd = 37131, XrefRangeStart = 37129, XrefRangeEnd = 37131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CharacterControllerParameters.NativeMethodInfoPtr_get_MaxExternalForceFrames_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17001679 RID: 5753
		// (get) Token: 0x06004704 RID: 18180 RVA: 0x001C43F4 File Offset: 0x001C25F4
		public unsafe CharacterMovementAndLookType DefaultMovementAndLookType
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CharacterControllerParameters.NativeMethodInfoPtr_get_DefaultMovementAndLookType_Public_get_CharacterMovementAndLookType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<CharacterMovementAndLookType>(intPtr3) : null;
			}
		}

		// Token: 0x1700167A RID: 5754
		// (get) Token: 0x06004705 RID: 18181 RVA: 0x001C4434 File Offset: 0x001C2634
		public unsafe Il2CppReferenceArray<AbilityData> AbilityData
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 35547, RefRangeEnd = 35549, XrefRangeStart = 35547, XrefRangeEnd = 35549, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CharacterControllerParameters.NativeMethodInfoPtr_get_AbilityData_Public_get_Il2CppReferenceArray_1_AbilityData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<AbilityData>>(intPtr3) : null;
			}
		}

		// Token: 0x06004706 RID: 18182 RVA: 0x001C4474 File Offset: 0x001C2674
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 119324, XrefRangeEnd = 119325, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CharacterControllerParameters() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CharacterControllerParameters>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CharacterControllerParameters.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004707 RID: 18183 RVA: 0x000260C7 File Offset: 0x000242C7
		public CharacterControllerParameters(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x1700165F RID: 5727
		// (get) Token: 0x06004708 RID: 18184 RVA: 0x001C44B0 File Offset: 0x001C26B0
		// (set) Token: 0x06004709 RID: 18185 RVA: 0x000260D0 File Offset: 0x000242D0
		public unsafe float _maxGroundedMoveSpeed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CharacterControllerParameters.NativeFieldInfoPtr__maxGroundedMoveSpeed);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CharacterControllerParameters.NativeFieldInfoPtr__maxGroundedMoveSpeed)) = value;
			}
		}

		// Token: 0x17001660 RID: 5728
		// (get) Token: 0x0600470A RID: 18186 RVA: 0x001C44D8 File Offset: 0x001C26D8
		// (set) Token: 0x0600470B RID: 18187 RVA: 0x000260EB File Offset: 0x000242EB
		public unsafe float _stableMovementSharpness
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CharacterControllerParameters.NativeFieldInfoPtr__stableMovementSharpness);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CharacterControllerParameters.NativeFieldInfoPtr__stableMovementSharpness)) = value;
			}
		}

		// Token: 0x17001661 RID: 5729
		// (get) Token: 0x0600470C RID: 18188 RVA: 0x001C4500 File Offset: 0x001C2700
		// (set) Token: 0x0600470D RID: 18189 RVA: 0x00026106 File Offset: 0x00024306
		public unsafe float _orientationSharpness
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CharacterControllerParameters.NativeFieldInfoPtr__orientationSharpness);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CharacterControllerParameters.NativeFieldInfoPtr__orientationSharpness)) = value;
			}
		}

		// Token: 0x17001662 RID: 5730
		// (get) Token: 0x0600470E RID: 18190 RVA: 0x001C4528 File Offset: 0x001C2728
		// (set) Token: 0x0600470F RID: 18191 RVA: 0x00026121 File Offset: 0x00024321
		public unsafe float _groundedDrag
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CharacterControllerParameters.NativeFieldInfoPtr__groundedDrag);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CharacterControllerParameters.NativeFieldInfoPtr__groundedDrag)) = value;
			}
		}

		// Token: 0x17001663 RID: 5731
		// (get) Token: 0x06004710 RID: 18192 RVA: 0x001C4550 File Offset: 0x001C2750
		// (set) Token: 0x06004711 RID: 18193 RVA: 0x0002613C File Offset: 0x0002433C
		public unsafe float _maxAirMoveSpeed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CharacterControllerParameters.NativeFieldInfoPtr__maxAirMoveSpeed);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CharacterControllerParameters.NativeFieldInfoPtr__maxAirMoveSpeed)) = value;
			}
		}

		// Token: 0x17001664 RID: 5732
		// (get) Token: 0x06004712 RID: 18194 RVA: 0x001C4578 File Offset: 0x001C2778
		// (set) Token: 0x06004713 RID: 18195 RVA: 0x00026157 File Offset: 0x00024357
		public unsafe float _airAccelerationSpeed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CharacterControllerParameters.NativeFieldInfoPtr__airAccelerationSpeed);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CharacterControllerParameters.NativeFieldInfoPtr__airAccelerationSpeed)) = value;
			}
		}

		// Token: 0x17001665 RID: 5733
		// (get) Token: 0x06004714 RID: 18196 RVA: 0x001C45A0 File Offset: 0x001C27A0
		// (set) Token: 0x06004715 RID: 18197 RVA: 0x00026172 File Offset: 0x00024372
		public unsafe float _airMovementSharpness
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CharacterControllerParameters.NativeFieldInfoPtr__airMovementSharpness);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CharacterControllerParameters.NativeFieldInfoPtr__airMovementSharpness)) = value;
			}
		}

		// Token: 0x17001666 RID: 5734
		// (get) Token: 0x06004716 RID: 18198 RVA: 0x001C45C8 File Offset: 0x001C27C8
		// (set) Token: 0x06004717 RID: 18199 RVA: 0x0002618D File Offset: 0x0002438D
		public unsafe float _airDecelerationSharpness
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CharacterControllerParameters.NativeFieldInfoPtr__airDecelerationSharpness);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CharacterControllerParameters.NativeFieldInfoPtr__airDecelerationSharpness)) = value;
			}
		}

		// Token: 0x17001667 RID: 5735
		// (get) Token: 0x06004718 RID: 18200 RVA: 0x001C45F0 File Offset: 0x001C27F0
		// (set) Token: 0x06004719 RID: 18201 RVA: 0x000261A8 File Offset: 0x000243A8
		public unsafe float _airborneDrag
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CharacterControllerParameters.NativeFieldInfoPtr__airborneDrag);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CharacterControllerParameters.NativeFieldInfoPtr__airborneDrag)) = value;
			}
		}

		// Token: 0x17001668 RID: 5736
		// (get) Token: 0x0600471A RID: 18202 RVA: 0x001C4618 File Offset: 0x001C2818
		// (set) Token: 0x0600471B RID: 18203 RVA: 0x000261C3 File Offset: 0x000243C3
		public unsafe float _gravityMagnitude
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CharacterControllerParameters.NativeFieldInfoPtr__gravityMagnitude);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CharacterControllerParameters.NativeFieldInfoPtr__gravityMagnitude)) = value;
			}
		}

		// Token: 0x17001669 RID: 5737
		// (get) Token: 0x0600471C RID: 18204 RVA: 0x001C4640 File Offset: 0x001C2840
		// (set) Token: 0x0600471D RID: 18205 RVA: 0x000261DE File Offset: 0x000243DE
		public unsafe int _maxExternalForceFrames
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CharacterControllerParameters.NativeFieldInfoPtr__maxExternalForceFrames);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CharacterControllerParameters.NativeFieldInfoPtr__maxExternalForceFrames)) = value;
			}
		}

		// Token: 0x1700166A RID: 5738
		// (get) Token: 0x0600471E RID: 18206 RVA: 0x001C4668 File Offset: 0x001C2868
		// (set) Token: 0x0600471F RID: 18207 RVA: 0x000261F9 File Offset: 0x000243F9
		public unsafe float _gravityAccumulationSharpness
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CharacterControllerParameters.NativeFieldInfoPtr__gravityAccumulationSharpness);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CharacterControllerParameters.NativeFieldInfoPtr__gravityAccumulationSharpness)) = value;
			}
		}

		// Token: 0x1700166B RID: 5739
		// (get) Token: 0x06004720 RID: 18208 RVA: 0x001C4690 File Offset: 0x001C2890
		// (set) Token: 0x06004721 RID: 18209 RVA: 0x00026214 File Offset: 0x00024414
		public unsafe CharacterMovementAndLookType _defaultMovementAndLookType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CharacterControllerParameters.NativeFieldInfoPtr__defaultMovementAndLookType);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CharacterMovementAndLookType>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CharacterControllerParameters.NativeFieldInfoPtr__defaultMovementAndLookType), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700166C RID: 5740
		// (get) Token: 0x06004722 RID: 18210 RVA: 0x001C46C0 File Offset: 0x001C28C0
		// (set) Token: 0x06004723 RID: 18211 RVA: 0x00026233 File Offset: 0x00024433
		public unsafe Il2CppReferenceArray<AbilityData> _abilityData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CharacterControllerParameters.NativeFieldInfoPtr__abilityData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<AbilityData>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CharacterControllerParameters.NativeFieldInfoPtr__abilityData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04002F76 RID: 12150
		private static readonly IntPtr NativeFieldInfoPtr__maxGroundedMoveSpeed;

		// Token: 0x04002F77 RID: 12151
		private static readonly IntPtr NativeFieldInfoPtr__stableMovementSharpness;

		// Token: 0x04002F78 RID: 12152
		private static readonly IntPtr NativeFieldInfoPtr__orientationSharpness;

		// Token: 0x04002F79 RID: 12153
		private static readonly IntPtr NativeFieldInfoPtr__groundedDrag;

		// Token: 0x04002F7A RID: 12154
		private static readonly IntPtr NativeFieldInfoPtr__maxAirMoveSpeed;

		// Token: 0x04002F7B RID: 12155
		private static readonly IntPtr NativeFieldInfoPtr__airAccelerationSpeed;

		// Token: 0x04002F7C RID: 12156
		private static readonly IntPtr NativeFieldInfoPtr__airMovementSharpness;

		// Token: 0x04002F7D RID: 12157
		private static readonly IntPtr NativeFieldInfoPtr__airDecelerationSharpness;

		// Token: 0x04002F7E RID: 12158
		private static readonly IntPtr NativeFieldInfoPtr__airborneDrag;

		// Token: 0x04002F7F RID: 12159
		private static readonly IntPtr NativeFieldInfoPtr__gravityMagnitude;

		// Token: 0x04002F80 RID: 12160
		private static readonly IntPtr NativeFieldInfoPtr__maxExternalForceFrames;

		// Token: 0x04002F81 RID: 12161
		private static readonly IntPtr NativeFieldInfoPtr__gravityAccumulationSharpness;

		// Token: 0x04002F82 RID: 12162
		private static readonly IntPtr NativeFieldInfoPtr__defaultMovementAndLookType;

		// Token: 0x04002F83 RID: 12163
		private static readonly IntPtr NativeFieldInfoPtr__abilityData;

		// Token: 0x04002F84 RID: 12164
		private static readonly IntPtr NativeMethodInfoPtr_get_MaxGroundedMoveSpeed_Public_get_Single_0;

		// Token: 0x04002F85 RID: 12165
		private static readonly IntPtr NativeMethodInfoPtr_get_StableMovementSharpness_Public_get_Single_0;

		// Token: 0x04002F86 RID: 12166
		private static readonly IntPtr NativeMethodInfoPtr_get_OrientationSharpness_Public_get_Single_0;

		// Token: 0x04002F87 RID: 12167
		private static readonly IntPtr NativeMethodInfoPtr_get_MaxAirMoveSpeed_Public_get_Single_0;

		// Token: 0x04002F88 RID: 12168
		private static readonly IntPtr NativeMethodInfoPtr_get_AirAccelerationSpeed_Public_get_Single_0;

		// Token: 0x04002F89 RID: 12169
		private static readonly IntPtr NativeMethodInfoPtr_get_AirMovementSharpness_Public_get_Single_0;

		// Token: 0x04002F8A RID: 12170
		private static readonly IntPtr NativeMethodInfoPtr_get_AirDecelerationSharpness_Public_get_Single_0;

		// Token: 0x04002F8B RID: 12171
		private static readonly IntPtr NativeMethodInfoPtr_get_GravityAccumulationSharpness_Public_get_Single_0;

		// Token: 0x04002F8C RID: 12172
		private static readonly IntPtr NativeMethodInfoPtr_get_GravityMagnitude_Public_get_Single_0;

		// Token: 0x04002F8D RID: 12173
		private static readonly IntPtr NativeMethodInfoPtr_get_GroundedDrag_Public_get_Single_0;

		// Token: 0x04002F8E RID: 12174
		private static readonly IntPtr NativeMethodInfoPtr_get_AirborneDrag_Public_get_Single_0;

		// Token: 0x04002F8F RID: 12175
		private static readonly IntPtr NativeMethodInfoPtr_get_MaxExternalForceFrames_Public_get_Int32_0;

		// Token: 0x04002F90 RID: 12176
		private static readonly IntPtr NativeMethodInfoPtr_get_DefaultMovementAndLookType_Public_get_CharacterMovementAndLookType_0;

		// Token: 0x04002F91 RID: 12177
		private static readonly IntPtr NativeMethodInfoPtr_get_AbilityData_Public_get_Il2CppReferenceArray_1_AbilityData_0;

		// Token: 0x04002F92 RID: 12178
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
