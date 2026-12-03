using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppMonomiPark.Controller
{
	// Token: 0x02000343 RID: 835
	public class PulseRumble : Rumble
	{
		// Token: 0x0600496F RID: 18799 RVA: 0x001CC690 File Offset: 0x001CA890
		// Note: this type is marked as 'beforefieldinit'.
		static PulseRumble()
		{
			Il2CppClassPointerStore<PulseRumble>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.Controller", "PulseRumble");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PulseRumble>.NativeClassPtr);
			PulseRumble.NativeFieldInfoPtr_maxPower = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PulseRumble>.NativeClassPtr, "maxPower");
			PulseRumble.NativeFieldInfoPtr_stopTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PulseRumble>.NativeClassPtr, "stopTime");
			PulseRumble.NativeMethodInfoPtr__ctor_Public_Void_Motor_Int32_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PulseRumble>.NativeClassPtr, 100673659);
			PulseRumble.NativeMethodInfoPtr_CurrentPower_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PulseRumble>.NativeClassPtr, 100673660);
			PulseRumble.NativeMethodInfoPtr_IsFinished_Public_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PulseRumble>.NativeClassPtr, 100673661);
		}

		// Token: 0x06004970 RID: 18800 RVA: 0x001CC724 File Offset: 0x001CA924
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 120814, XrefRangeEnd = 120819, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PulseRumble(Rumble.Motor motor, int maxPower, float duration) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PulseRumble>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref motor;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref maxPower;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref duration;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PulseRumble.NativeMethodInfoPtr__ctor_Public_Void_Motor_Int32_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004971 RID: 18801 RVA: 0x001CC788 File Offset: 0x001CA988
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 269, RefRangeEnd = 276, XrefRangeStart = 269, XrefRangeEnd = 276, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int CurrentPower()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PulseRumble.NativeMethodInfoPtr_CurrentPower_Public_Virtual_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004972 RID: 18802 RVA: 0x001CC7D0 File Offset: 0x001CA9D0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 120819, XrefRangeEnd = 120820, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool IsFinished()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PulseRumble.NativeMethodInfoPtr_IsFinished_Public_Virtual_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004973 RID: 18803 RVA: 0x000272F4 File Offset: 0x000254F4
		public PulseRumble(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17001768 RID: 5992
		// (get) Token: 0x06004974 RID: 18804 RVA: 0x001CC818 File Offset: 0x001CAA18
		// (set) Token: 0x06004975 RID: 18805 RVA: 0x000272FD File Offset: 0x000254FD
		public unsafe int maxPower
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PulseRumble.NativeFieldInfoPtr_maxPower);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PulseRumble.NativeFieldInfoPtr_maxPower)) = value;
			}
		}

		// Token: 0x17001769 RID: 5993
		// (get) Token: 0x06004976 RID: 18806 RVA: 0x001CC840 File Offset: 0x001CAA40
		// (set) Token: 0x06004977 RID: 18807 RVA: 0x00027318 File Offset: 0x00025518
		public unsafe double stopTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PulseRumble.NativeFieldInfoPtr_stopTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PulseRumble.NativeFieldInfoPtr_stopTime)) = value;
			}
		}

		// Token: 0x04003125 RID: 12581
		private static readonly IntPtr NativeFieldInfoPtr_maxPower;

		// Token: 0x04003126 RID: 12582
		private static readonly IntPtr NativeFieldInfoPtr_stopTime;

		// Token: 0x04003127 RID: 12583
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Motor_Int32_Single_0;

		// Token: 0x04003128 RID: 12584
		private static readonly IntPtr NativeMethodInfoPtr_CurrentPower_Public_Virtual_Int32_0;

		// Token: 0x04003129 RID: 12585
		private static readonly IntPtr NativeMethodInfoPtr_IsFinished_Public_Virtual_Boolean_0;
	}
}
