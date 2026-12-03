using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.KFC.Physics;
using UnityEngine;

namespace Il2CppMonomiPark.KFC.FirstPerson.SpringEffect
{
	// Token: 0x0200033C RID: 828
	public class FirstPersonSpringEffect : MonoBehaviour
	{
		// Token: 0x06004882 RID: 18562 RVA: 0x001C976C File Offset: 0x001C796C
		// Note: this type is marked as 'beforefieldinit'.
		static FirstPersonSpringEffect()
		{
			Il2CppClassPointerStore<FirstPersonSpringEffect>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.KFC.FirstPerson.SpringEffect", "FirstPersonSpringEffect");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FirstPersonSpringEffect>.NativeClassPtr);
			FirstPersonSpringEffect.NativeFieldInfoPtr_PrimaryPositionalSpring = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FirstPersonSpringEffect>.NativeClassPtr, "PrimaryPositionalSpring");
			FirstPersonSpringEffect.NativeFieldInfoPtr_PrimaryRotationalSpring = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FirstPersonSpringEffect>.NativeClassPtr, "PrimaryRotationalSpring");
			FirstPersonSpringEffect.NativeMethodInfoPtr_AddPositionalForce_Public_Virtual_New_Void_Vector3_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FirstPersonSpringEffect>.NativeClassPtr, 100673570);
			FirstPersonSpringEffect.NativeMethodInfoPtr_AddRotationalForce_Public_Virtual_New_Void_Vector3_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FirstPersonSpringEffect>.NativeClassPtr, 100673571);
			FirstPersonSpringEffect.NativeMethodInfoPtr_InitializeSprings_Protected_Virtual_New_Void_SpringDefinition_SpringDefinition_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FirstPersonSpringEffect>.NativeClassPtr, 100673572);
			FirstPersonSpringEffect.NativeMethodInfoPtr_Tick_Protected_Virtual_New_Void_ITimeProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FirstPersonSpringEffect>.NativeClassPtr, 100673573);
			FirstPersonSpringEffect.NativeMethodInfoPtr_OnGroundedStateChanged_Protected_Abstract_Virtual_New_Void_GroundedStateChangeEventInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FirstPersonSpringEffect>.NativeClassPtr, 100673574);
			FirstPersonSpringEffect.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FirstPersonSpringEffect>.NativeClassPtr, 100673575);
		}

		// Token: 0x06004883 RID: 18563 RVA: 0x001C983C File Offset: 0x001C7A3C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 120173, XrefRangeEnd = 120174, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void AddPositionalForce(Vector3 force, int frames = 1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref force;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref frames;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), FirstPersonSpringEffect.NativeMethodInfoPtr_AddPositionalForce_Public_Virtual_New_Void_Vector3_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004884 RID: 18564 RVA: 0x001C9894 File Offset: 0x001C7A94
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 120174, XrefRangeEnd = 120175, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void AddRotationalForce(Vector3 force, int frames = 1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref force;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref frames;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), FirstPersonSpringEffect.NativeMethodInfoPtr_AddRotationalForce_Public_Virtual_New_Void_Vector3_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004885 RID: 18565 RVA: 0x001C98EC File Offset: 0x001C7AEC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 120175, XrefRangeEnd = 120189, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void InitializeSprings(SpringDefinition positionDef, SpringDefinition rotationalDef, double currentTime)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(positionDef);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(rotationalDef);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref currentTime;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), FirstPersonSpringEffect.NativeMethodInfoPtr_InitializeSprings_Protected_Virtual_New_Void_SpringDefinition_SpringDefinition_Double_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004886 RID: 18566 RVA: 0x001C995C File Offset: 0x001C7B5C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 120189, XrefRangeEnd = 120197, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Tick(ITimeProvider time)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(time);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), FirstPersonSpringEffect.NativeMethodInfoPtr_Tick_Protected_Virtual_New_Void_ITimeProvider_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004887 RID: 18567 RVA: 0x001C99AC File Offset: 0x001C7BAC
		[CallerCount(0)]
		public unsafe virtual void OnGroundedStateChanged(GroundedStateChangeEventInfo eventInfo)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(eventInfo);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), FirstPersonSpringEffect.NativeMethodInfoPtr_OnGroundedStateChanged_Protected_Abstract_Virtual_New_Void_GroundedStateChangeEventInfo_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004888 RID: 18568 RVA: 0x001C99FC File Offset: 0x001C7BFC
		[CallerCount(391)]
		[CachedScanResults(RefRangeStart = 1566, RefRangeEnd = 1957, XrefRangeStart = 1566, XrefRangeEnd = 1957, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe FirstPersonSpringEffect() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FirstPersonSpringEffect>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FirstPersonSpringEffect.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004889 RID: 18569 RVA: 0x00026B24 File Offset: 0x00024D24
		public FirstPersonSpringEffect(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x170016FD RID: 5885
		// (get) Token: 0x0600488A RID: 18570 RVA: 0x001C9A38 File Offset: 0x001C7C38
		// (set) Token: 0x0600488B RID: 18571 RVA: 0x00026B2D File Offset: 0x00024D2D
		public unsafe PositionalSpring PrimaryPositionalSpring
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonSpringEffect.NativeFieldInfoPtr_PrimaryPositionalSpring);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PositionalSpring>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonSpringEffect.NativeFieldInfoPtr_PrimaryPositionalSpring), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170016FE RID: 5886
		// (get) Token: 0x0600488C RID: 18572 RVA: 0x001C9A68 File Offset: 0x001C7C68
		// (set) Token: 0x0600488D RID: 18573 RVA: 0x00026B4C File Offset: 0x00024D4C
		public unsafe RotationalSpring PrimaryRotationalSpring
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonSpringEffect.NativeFieldInfoPtr_PrimaryRotationalSpring);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RotationalSpring>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonSpringEffect.NativeFieldInfoPtr_PrimaryRotationalSpring), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04003089 RID: 12425
		private static readonly IntPtr NativeFieldInfoPtr_PrimaryPositionalSpring;

		// Token: 0x0400308A RID: 12426
		private static readonly IntPtr NativeFieldInfoPtr_PrimaryRotationalSpring;

		// Token: 0x0400308B RID: 12427
		private static readonly IntPtr NativeMethodInfoPtr_AddPositionalForce_Public_Virtual_New_Void_Vector3_Int32_0;

		// Token: 0x0400308C RID: 12428
		private static readonly IntPtr NativeMethodInfoPtr_AddRotationalForce_Public_Virtual_New_Void_Vector3_Int32_0;

		// Token: 0x0400308D RID: 12429
		private static readonly IntPtr NativeMethodInfoPtr_InitializeSprings_Protected_Virtual_New_Void_SpringDefinition_SpringDefinition_Double_0;

		// Token: 0x0400308E RID: 12430
		private static readonly IntPtr NativeMethodInfoPtr_Tick_Protected_Virtual_New_Void_ITimeProvider_0;

		// Token: 0x0400308F RID: 12431
		private static readonly IntPtr NativeMethodInfoPtr_OnGroundedStateChanged_Protected_Abstract_Virtual_New_Void_GroundedStateChangeEventInfo_0;

		// Token: 0x04003090 RID: 12432
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;
	}
}
