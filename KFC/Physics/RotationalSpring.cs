using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using UnityEngine;

namespace Il2CppMonomiPark.KFC.Physics
{
	// Token: 0x02000337 RID: 823
	public class RotationalSpring : PositionalSpring
	{
		// Token: 0x060047FD RID: 18429 RVA: 0x001C7C8C File Offset: 0x001C5E8C
		// Note: this type is marked as 'beforefieldinit'.
		static RotationalSpring()
		{
			Il2CppClassPointerStore<RotationalSpring>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.KFC.Physics", "RotationalSpring");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RotationalSpring>.NativeClassPtr);
			RotationalSpring.NativeMethodInfoPtr__ctor_Public_Void_SpringDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RotationalSpring>.NativeClassPtr, 100673517);
			RotationalSpring.NativeMethodInfoPtr_SetRestValue_Public_Virtual_Void_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RotationalSpring>.NativeClassPtr, 100673518);
			RotationalSpring.NativeMethodInfoPtr_AddForceInternal_Protected_Virtual_Void_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RotationalSpring>.NativeClassPtr, 100673519);
		}

		// Token: 0x060047FE RID: 18430 RVA: 0x001C7CF8 File Offset: 0x001C5EF8
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 119914, RefRangeEnd = 119919, XrefRangeStart = 119905, XrefRangeEnd = 119914, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RotationalSpring(SpringDefinition definition) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RotationalSpring>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(definition);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RotationalSpring.NativeMethodInfoPtr__ctor_Public_Void_SpringDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060047FF RID: 18431 RVA: 0x001C7D44 File Offset: 0x001C5F44
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 119919, XrefRangeEnd = 119922, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void SetRestValue(Vector3 newRestValue)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref newRestValue;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RotationalSpring.NativeMethodInfoPtr_SetRestValue_Public_Virtual_Void_Vector3_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004800 RID: 18432 RVA: 0x001C7D90 File Offset: 0x001C5F90
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 119922, XrefRangeEnd = 119931, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void AddForceInternal(Vector3 force)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref force;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RotationalSpring.NativeMethodInfoPtr_AddForceInternal_Protected_Virtual_Void_Vector3_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004801 RID: 18433 RVA: 0x00026716 File Offset: 0x00024916
		public RotationalSpring(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x04003031 RID: 12337
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_SpringDefinition_0;

		// Token: 0x04003032 RID: 12338
		private static readonly IntPtr NativeMethodInfoPtr_SetRestValue_Public_Virtual_Void_Vector3_0;

		// Token: 0x04003033 RID: 12339
		private static readonly IntPtr NativeMethodInfoPtr_AddForceInternal_Protected_Virtual_Void_Vector3_0;
	}
}
