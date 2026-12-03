using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppMonomiPark.Controller
{
	// Token: 0x02000346 RID: 838
	public class SustainedRumble : Rumble
	{
		// Token: 0x06004988 RID: 18824 RVA: 0x001CCBFC File Offset: 0x001CADFC
		// Note: this type is marked as 'beforefieldinit'.
		static SustainedRumble()
		{
			Il2CppClassPointerStore<SustainedRumble>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.Controller", "SustainedRumble");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SustainedRumble>.NativeClassPtr);
			SustainedRumble.NativeFieldInfoPtr_power = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SustainedRumble>.NativeClassPtr, "power");
			SustainedRumble.NativeFieldInfoPtr_isFinished = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SustainedRumble>.NativeClassPtr, "isFinished");
			SustainedRumble.NativeMethodInfoPtr__ctor_Public_Void_Motor_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SustainedRumble>.NativeClassPtr, 100673674);
			SustainedRumble.NativeMethodInfoPtr_CurrentPower_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SustainedRumble>.NativeClassPtr, 100673675);
			SustainedRumble.NativeMethodInfoPtr_UpdatePower_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SustainedRumble>.NativeClassPtr, 100673676);
			SustainedRumble.NativeMethodInfoPtr_FinishRumble_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SustainedRumble>.NativeClassPtr, 100673677);
			SustainedRumble.NativeMethodInfoPtr_IsFinished_Public_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SustainedRumble>.NativeClassPtr, 100673678);
		}

		// Token: 0x06004989 RID: 18825 RVA: 0x001CCCB8 File Offset: 0x001CAEB8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 120820, XrefRangeEnd = 120824, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SustainedRumble(Rumble.Motor motor, int power) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SustainedRumble>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref motor;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref power;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SustainedRumble.NativeMethodInfoPtr__ctor_Public_Void_Motor_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600498A RID: 18826 RVA: 0x001CCD10 File Offset: 0x001CAF10
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 269, RefRangeEnd = 276, XrefRangeStart = 269, XrefRangeEnd = 276, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int CurrentPower()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SustainedRumble.NativeMethodInfoPtr_CurrentPower_Public_Virtual_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600498B RID: 18827 RVA: 0x001CCD58 File Offset: 0x001CAF58
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 68904, RefRangeEnd = 68910, XrefRangeStart = 68904, XrefRangeEnd = 68910, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdatePower(int power)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref power;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SustainedRumble.NativeMethodInfoPtr_UpdatePower_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600498C RID: 18828 RVA: 0x001CCD98 File Offset: 0x001CAF98
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 120824, RefRangeEnd = 120826, XrefRangeStart = 120824, XrefRangeEnd = 120824, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void FinishRumble()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SustainedRumble.NativeMethodInfoPtr_FinishRumble_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600498D RID: 18829 RVA: 0x001CCDCC File Offset: 0x001CAFCC
		[CallerCount(0)]
		public unsafe override bool IsFinished()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SustainedRumble.NativeMethodInfoPtr_IsFinished_Public_Virtual_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600498E RID: 18830 RVA: 0x00027372 File Offset: 0x00025572
		public SustainedRumble(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x1700176C RID: 5996
		// (get) Token: 0x0600498F RID: 18831 RVA: 0x001CCE14 File Offset: 0x001CB014
		// (set) Token: 0x06004990 RID: 18832 RVA: 0x0002737B File Offset: 0x0002557B
		public unsafe int power
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SustainedRumble.NativeFieldInfoPtr_power);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SustainedRumble.NativeFieldInfoPtr_power)) = value;
			}
		}

		// Token: 0x1700176D RID: 5997
		// (get) Token: 0x06004991 RID: 18833 RVA: 0x001CCE3C File Offset: 0x001CB03C
		// (set) Token: 0x06004992 RID: 18834 RVA: 0x00027396 File Offset: 0x00025596
		public unsafe bool isFinished
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SustainedRumble.NativeFieldInfoPtr_isFinished);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SustainedRumble.NativeFieldInfoPtr_isFinished)) = value;
			}
		}

		// Token: 0x04003134 RID: 12596
		private static readonly IntPtr NativeFieldInfoPtr_power;

		// Token: 0x04003135 RID: 12597
		private static readonly IntPtr NativeFieldInfoPtr_isFinished;

		// Token: 0x04003136 RID: 12598
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Motor_Int32_0;

		// Token: 0x04003137 RID: 12599
		private static readonly IntPtr NativeMethodInfoPtr_CurrentPower_Public_Virtual_Int32_0;

		// Token: 0x04003138 RID: 12600
		private static readonly IntPtr NativeMethodInfoPtr_UpdatePower_Public_Void_Int32_0;

		// Token: 0x04003139 RID: 12601
		private static readonly IntPtr NativeMethodInfoPtr_FinishRumble_Public_Void_0;

		// Token: 0x0400313A RID: 12602
		private static readonly IntPtr NativeMethodInfoPtr_IsFinished_Public_Virtual_Boolean_0;
	}
}
