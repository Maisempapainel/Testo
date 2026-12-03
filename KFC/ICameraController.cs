using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using UnityEngine;

namespace Il2CppMonomiPark.KFC
{
	// Token: 0x0200032C RID: 812
	public class ICameraController : Il2CppObjectBase
	{
		// Token: 0x06004728 RID: 18216 RVA: 0x001C4808 File Offset: 0x001C2A08
		// Note: this type is marked as 'beforefieldinit'.
		static ICameraController()
		{
			Il2CppClassPointerStore<ICameraController>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.KFC", "ICameraController");
			ICameraController.NativeMethodInfoPtr_SetFollowTransform_Public_Abstract_Virtual_New_Void_Transform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ICameraController>.NativeClassPtr, 100673392);
			ICameraController.NativeMethodInfoPtr_UpdatePositionAndRotation_Public_Abstract_Virtual_New_Void_Vector3_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ICameraController>.NativeClassPtr, 100673393);
			ICameraController.NativeMethodInfoPtr_SetRotation_Public_Abstract_Virtual_New_Void_Quaternion_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ICameraController>.NativeClassPtr, 100673394);
		}

		// Token: 0x06004729 RID: 18217 RVA: 0x001C486C File Offset: 0x001C2A6C
		[CallerCount(0)]
		public unsafe virtual void SetFollowTransform(Transform t)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ICameraController.NativeMethodInfoPtr_SetFollowTransform_Public_Abstract_Virtual_New_Void_Transform_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600472A RID: 18218 RVA: 0x001C48BC File Offset: 0x001C2ABC
		[CallerCount(0)]
		public unsafe virtual void UpdatePositionAndRotation(Vector3 rotationInput, float deltaTime)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref rotationInput;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref deltaTime;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ICameraController.NativeMethodInfoPtr_UpdatePositionAndRotation_Public_Abstract_Virtual_New_Void_Vector3_Single_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600472B RID: 18219 RVA: 0x001C4914 File Offset: 0x001C2B14
		[CallerCount(0)]
		public unsafe virtual void SetRotation(Quaternion q)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref q;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ICameraController.NativeMethodInfoPtr_SetRotation_Public_Abstract_Virtual_New_Void_Quaternion_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600472C RID: 18220 RVA: 0x0002625B File Offset: 0x0002445B
		public ICameraController(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x04002F95 RID: 12181
		private static readonly IntPtr NativeMethodInfoPtr_SetFollowTransform_Public_Abstract_Virtual_New_Void_Transform_0;

		// Token: 0x04002F96 RID: 12182
		private static readonly IntPtr NativeMethodInfoPtr_UpdatePositionAndRotation_Public_Abstract_Virtual_New_Void_Vector3_Single_0;

		// Token: 0x04002F97 RID: 12183
		private static readonly IntPtr NativeMethodInfoPtr_SetRotation_Public_Abstract_Virtual_New_Void_Quaternion_0;
	}
}
