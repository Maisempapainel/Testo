using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.KFC.FirstPerson.SpringEffect;
using UnityEngine;

namespace Il2CppMonomiPark.KFC.FirstPerson
{
	// Token: 0x02000339 RID: 825
	public class FirstPersonCameraController : MonoBehaviour
	{
		// Token: 0x06004820 RID: 18464 RVA: 0x001C83B8 File Offset: 0x001C65B8
		// Note: this type is marked as 'beforefieldinit'.
		static FirstPersonCameraController()
		{
			Il2CppClassPointerStore<FirstPersonCameraController>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.KFC.FirstPerson", "FirstPersonCameraController");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FirstPersonCameraController>.NativeClassPtr);
			FirstPersonCameraController.NativeFieldInfoPtr__parameters = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FirstPersonCameraController>.NativeClassPtr, "_parameters");
			FirstPersonCameraController.NativeFieldInfoPtr__planarDirection = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FirstPersonCameraController>.NativeClassPtr, "_planarDirection");
			FirstPersonCameraController.NativeFieldInfoPtr__followTransform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FirstPersonCameraController>.NativeClassPtr, "_followTransform");
			FirstPersonCameraController.NativeFieldInfoPtr__targetVerticalAngle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FirstPersonCameraController>.NativeClassPtr, "_targetVerticalAngle");
			FirstPersonCameraController.NativeFieldInfoPtr__cachedTransform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FirstPersonCameraController>.NativeClassPtr, "_cachedTransform");
			FirstPersonCameraController.NativeFieldInfoPtr_CameraSpringEffect = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FirstPersonCameraController>.NativeClassPtr, "CameraSpringEffect");
			FirstPersonCameraController.NativeMethodInfoPtr_Awake_Protected_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FirstPersonCameraController>.NativeClassPtr, 100673532);
			FirstPersonCameraController.NativeMethodInfoPtr_Initialize_Protected_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FirstPersonCameraController>.NativeClassPtr, 100673533);
			FirstPersonCameraController.NativeMethodInfoPtr_get_Transform_Public_Virtual_Final_New_get_Transform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FirstPersonCameraController>.NativeClassPtr, 100673534);
			FirstPersonCameraController.NativeMethodInfoPtr_GetTargetPosition_Public_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FirstPersonCameraController>.NativeClassPtr, 100673535);
			FirstPersonCameraController.NativeMethodInfoPtr_GetAnchorTransformPoint_Protected_Static_Vector3_Vector3_Transform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FirstPersonCameraController>.NativeClassPtr, 100673536);
			FirstPersonCameraController.NativeMethodInfoPtr_SetFollowTransform_Public_Virtual_Final_New_Void_Transform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FirstPersonCameraController>.NativeClassPtr, 100673537);
			FirstPersonCameraController.NativeMethodInfoPtr_UpdatePositionAndRotation_Public_Virtual_Final_New_Void_Vector3_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FirstPersonCameraController>.NativeClassPtr, 100673538);
			FirstPersonCameraController.NativeMethodInfoPtr_SetRotation_Public_Virtual_Final_New_Void_Quaternion_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FirstPersonCameraController>.NativeClassPtr, 100673539);
			FirstPersonCameraController.NativeMethodInfoPtr_ResetRotation_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FirstPersonCameraController>.NativeClassPtr, 100673540);
			FirstPersonCameraController.NativeMethodInfoPtr_ResetPosition_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FirstPersonCameraController>.NativeClassPtr, 100673541);
			FirstPersonCameraController.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FirstPersonCameraController>.NativeClassPtr, 100673542);
		}

		// Token: 0x06004821 RID: 18465 RVA: 0x001C853C File Offset: 0x001C673C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 119933, RefRangeEnd = 119934, XrefRangeStart = 119933, XrefRangeEnd = 119933, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Awake()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), FirstPersonCameraController.NativeMethodInfoPtr_Awake_Protected_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004822 RID: 18466 RVA: 0x001C8578 File Offset: 0x001C6778
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 119934, XrefRangeEnd = 119943, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Initialize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), FirstPersonCameraController.NativeMethodInfoPtr_Initialize_Protected_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170016D7 RID: 5847
		// (get) Token: 0x06004823 RID: 18467 RVA: 0x001C85B4 File Offset: 0x001C67B4
		public unsafe virtual Transform Transform
		{
			[CallerCount(9)]
			[CachedScanResults(RefRangeStart = 119949, RefRangeEnd = 119958, XrefRangeStart = 119943, XrefRangeEnd = 119949, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FirstPersonCameraController.NativeMethodInfoPtr_get_Transform_Public_Virtual_Final_New_get_Transform_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr3) : null;
			}
		}

		// Token: 0x06004824 RID: 18468 RVA: 0x001C85F4 File Offset: 0x001C67F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 119958, XrefRangeEnd = 119968, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Vector3 GetTargetPosition()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FirstPersonCameraController.NativeMethodInfoPtr_GetTargetPosition_Public_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004825 RID: 18469 RVA: 0x001C8630 File Offset: 0x001C6830
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 119968, XrefRangeEnd = 119971, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Vector3 GetAnchorTransformPoint(Vector3 localPosition, Transform anchor)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref localPosition;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(anchor);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FirstPersonCameraController.NativeMethodInfoPtr_GetAnchorTransformPoint_Protected_Static_Vector3_Vector3_Transform_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004826 RID: 18470 RVA: 0x001C8680 File Offset: 0x001C6880
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 119971, XrefRangeEnd = 119976, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void SetFollowTransform(Transform t)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FirstPersonCameraController.NativeMethodInfoPtr_SetFollowTransform_Public_Virtual_Final_New_Void_Transform_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004827 RID: 18471 RVA: 0x001C86C4 File Offset: 0x001C68C4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 120018, RefRangeEnd = 120019, XrefRangeStart = 119976, XrefRangeEnd = 120018, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void UpdatePositionAndRotation(Vector3 rotationInput, float deltaTime)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref rotationInput;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref deltaTime;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FirstPersonCameraController.NativeMethodInfoPtr_UpdatePositionAndRotation_Public_Virtual_Final_New_Void_Vector3_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004828 RID: 18472 RVA: 0x001C8710 File Offset: 0x001C6910
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 120019, XrefRangeEnd = 120024, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void SetRotation(Quaternion q)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref q;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FirstPersonCameraController.NativeMethodInfoPtr_SetRotation_Public_Virtual_Final_New_Void_Quaternion_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004829 RID: 18473 RVA: 0x001C8750 File Offset: 0x001C6950
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 120032, RefRangeEnd = 120035, XrefRangeStart = 120024, XrefRangeEnd = 120032, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void ResetRotation()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FirstPersonCameraController.NativeMethodInfoPtr_ResetRotation_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600482A RID: 18474 RVA: 0x001C8784 File Offset: 0x001C6984
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 120042, RefRangeEnd = 120045, XrefRangeStart = 120035, XrefRangeEnd = 120042, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void ResetPosition()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FirstPersonCameraController.NativeMethodInfoPtr_ResetPosition_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600482B RID: 18475 RVA: 0x001C87B8 File Offset: 0x001C69B8
		[CallerCount(391)]
		[CachedScanResults(RefRangeStart = 1566, RefRangeEnd = 1957, XrefRangeStart = 1566, XrefRangeEnd = 1957, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe FirstPersonCameraController() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FirstPersonCameraController>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FirstPersonCameraController.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600482C RID: 18476 RVA: 0x00026800 File Offset: 0x00024A00
		public FirstPersonCameraController(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x170016D1 RID: 5841
		// (get) Token: 0x0600482D RID: 18477 RVA: 0x001C87F4 File Offset: 0x001C69F4
		// (set) Token: 0x0600482E RID: 18478 RVA: 0x00026809 File Offset: 0x00024A09
		public unsafe CameraControllerParameters _parameters
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonCameraController.NativeFieldInfoPtr__parameters);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CameraControllerParameters>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonCameraController.NativeFieldInfoPtr__parameters), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170016D2 RID: 5842
		// (get) Token: 0x0600482F RID: 18479 RVA: 0x001C8824 File Offset: 0x001C6A24
		// (set) Token: 0x06004830 RID: 18480 RVA: 0x00026828 File Offset: 0x00024A28
		public unsafe Vector3 _planarDirection
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonCameraController.NativeFieldInfoPtr__planarDirection);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonCameraController.NativeFieldInfoPtr__planarDirection)) = value;
			}
		}

		// Token: 0x170016D3 RID: 5843
		// (get) Token: 0x06004831 RID: 18481 RVA: 0x001C884C File Offset: 0x001C6A4C
		// (set) Token: 0x06004832 RID: 18482 RVA: 0x00026843 File Offset: 0x00024A43
		public unsafe Transform _followTransform
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonCameraController.NativeFieldInfoPtr__followTransform);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonCameraController.NativeFieldInfoPtr__followTransform), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170016D4 RID: 5844
		// (get) Token: 0x06004833 RID: 18483 RVA: 0x001C887C File Offset: 0x001C6A7C
		// (set) Token: 0x06004834 RID: 18484 RVA: 0x00026862 File Offset: 0x00024A62
		public unsafe float _targetVerticalAngle
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonCameraController.NativeFieldInfoPtr__targetVerticalAngle);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonCameraController.NativeFieldInfoPtr__targetVerticalAngle)) = value;
			}
		}

		// Token: 0x170016D5 RID: 5845
		// (get) Token: 0x06004835 RID: 18485 RVA: 0x001C88A4 File Offset: 0x001C6AA4
		// (set) Token: 0x06004836 RID: 18486 RVA: 0x0002687D File Offset: 0x00024A7D
		public unsafe Transform _cachedTransform
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonCameraController.NativeFieldInfoPtr__cachedTransform);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonCameraController.NativeFieldInfoPtr__cachedTransform), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170016D6 RID: 5846
		// (get) Token: 0x06004837 RID: 18487 RVA: 0x001C88D4 File Offset: 0x001C6AD4
		// (set) Token: 0x06004838 RID: 18488 RVA: 0x0002689C File Offset: 0x00024A9C
		public unsafe CameraSpringEffect CameraSpringEffect
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonCameraController.NativeFieldInfoPtr_CameraSpringEffect);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CameraSpringEffect>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonCameraController.NativeFieldInfoPtr_CameraSpringEffect), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04003048 RID: 12360
		private static readonly IntPtr NativeFieldInfoPtr__parameters;

		// Token: 0x04003049 RID: 12361
		private static readonly IntPtr NativeFieldInfoPtr__planarDirection;

		// Token: 0x0400304A RID: 12362
		private static readonly IntPtr NativeFieldInfoPtr__followTransform;

		// Token: 0x0400304B RID: 12363
		private static readonly IntPtr NativeFieldInfoPtr__targetVerticalAngle;

		// Token: 0x0400304C RID: 12364
		private static readonly IntPtr NativeFieldInfoPtr__cachedTransform;

		// Token: 0x0400304D RID: 12365
		private static readonly IntPtr NativeFieldInfoPtr_CameraSpringEffect;

		// Token: 0x0400304E RID: 12366
		private static readonly IntPtr NativeMethodInfoPtr_Awake_Protected_Virtual_New_Void_0;

		// Token: 0x0400304F RID: 12367
		private static readonly IntPtr NativeMethodInfoPtr_Initialize_Protected_Virtual_New_Void_0;

		// Token: 0x04003050 RID: 12368
		private static readonly IntPtr NativeMethodInfoPtr_get_Transform_Public_Virtual_Final_New_get_Transform_0;

		// Token: 0x04003051 RID: 12369
		private static readonly IntPtr NativeMethodInfoPtr_GetTargetPosition_Public_Vector3_0;

		// Token: 0x04003052 RID: 12370
		private static readonly IntPtr NativeMethodInfoPtr_GetAnchorTransformPoint_Protected_Static_Vector3_Vector3_Transform_0;

		// Token: 0x04003053 RID: 12371
		private static readonly IntPtr NativeMethodInfoPtr_SetFollowTransform_Public_Virtual_Final_New_Void_Transform_0;

		// Token: 0x04003054 RID: 12372
		private static readonly IntPtr NativeMethodInfoPtr_UpdatePositionAndRotation_Public_Virtual_Final_New_Void_Vector3_Single_0;

		// Token: 0x04003055 RID: 12373
		private static readonly IntPtr NativeMethodInfoPtr_SetRotation_Public_Virtual_Final_New_Void_Quaternion_0;

		// Token: 0x04003056 RID: 12374
		private static readonly IntPtr NativeMethodInfoPtr_ResetRotation_Public_Virtual_Final_New_Void_0;

		// Token: 0x04003057 RID: 12375
		private static readonly IntPtr NativeMethodInfoPtr_ResetPosition_Public_Virtual_Final_New_Void_0;

		// Token: 0x04003058 RID: 12376
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
