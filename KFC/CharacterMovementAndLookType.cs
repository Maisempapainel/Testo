using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using UnityEngine;

namespace Il2CppMonomiPark.KFC
{
	// Token: 0x0200032B RID: 811
	public class CharacterMovementAndLookType : ScriptableObject
	{
		// Token: 0x06004724 RID: 18212 RVA: 0x001C46F0 File Offset: 0x001C28F0
		// Note: this type is marked as 'beforefieldinit'.
		static CharacterMovementAndLookType()
		{
			Il2CppClassPointerStore<CharacterMovementAndLookType>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.KFC", "CharacterMovementAndLookType");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CharacterMovementAndLookType>.NativeClassPtr);
			CharacterMovementAndLookType.NativeMethodInfoPtr_UpdateMovementAndLookVectors_Public_Abstract_Virtual_New_Void_byref_Vector3_byref_Vector3_Vector2_Quaternion_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CharacterMovementAndLookType>.NativeClassPtr, 100673390);
			CharacterMovementAndLookType.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CharacterMovementAndLookType>.NativeClassPtr, 100673391);
		}

		// Token: 0x06004725 RID: 18213 RVA: 0x001C4748 File Offset: 0x001C2948
		[CallerCount(0)]
		public unsafe virtual void UpdateMovementAndLookVectors(out Vector3 movementVector, out Vector3 lookVector, Vector2 inputVector, Quaternion cameraRotation, Vector3 upVector)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr))];
			*ptr = &movementVector;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &lookVector;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref inputVector;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref cameraRotation;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upVector;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CharacterMovementAndLookType.NativeMethodInfoPtr_UpdateMovementAndLookVectors_Public_Abstract_Virtual_New_Void_byref_Vector3_byref_Vector3_Vector2_Quaternion_Vector3_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004726 RID: 18214 RVA: 0x001C47CC File Offset: 0x001C29CC
		[CallerCount(96)]
		[CachedScanResults(RefRangeStart = 6817, RefRangeEnd = 6913, XrefRangeStart = 6817, XrefRangeEnd = 6913, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CharacterMovementAndLookType() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CharacterMovementAndLookType>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CharacterMovementAndLookType.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004727 RID: 18215 RVA: 0x00026252 File Offset: 0x00024452
		public CharacterMovementAndLookType(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x04002F93 RID: 12179
		private static readonly IntPtr NativeMethodInfoPtr_UpdateMovementAndLookVectors_Public_Abstract_Virtual_New_Void_byref_Vector3_byref_Vector3_Vector2_Quaternion_Vector3_0;

		// Token: 0x04002F94 RID: 12180
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;
	}
}
