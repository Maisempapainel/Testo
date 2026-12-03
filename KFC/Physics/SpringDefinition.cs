using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;
using UnityEngine;

namespace Il2CppMonomiPark.KFC.Physics
{
	// Token: 0x02000338 RID: 824
	[Serializable]
	public class SpringDefinition : Il2CppSystem.Object
	{
		// Token: 0x06004802 RID: 18434 RVA: 0x001C7DDC File Offset: 0x001C5FDC
		// Note: this type is marked as 'beforefieldinit'.
		static SpringDefinition()
		{
			Il2CppClassPointerStore<SpringDefinition>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.KFC.Physics", "SpringDefinition");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SpringDefinition>.NativeClassPtr);
			SpringDefinition.NativeFieldInfoPtr__stiffness = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpringDefinition>.NativeClassPtr, "_stiffness");
			SpringDefinition.NativeFieldInfoPtr__damping = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpringDefinition>.NativeClassPtr, "_damping");
			SpringDefinition.NativeFieldInfoPtr__velocityFadeInLength = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpringDefinition>.NativeClassPtr, "_velocityFadeInLength");
			SpringDefinition.NativeFieldInfoPtr__maxSoftForceFrames = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpringDefinition>.NativeClassPtr, "_maxSoftForceFrames");
			SpringDefinition.NativeFieldInfoPtr__minVelocity = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpringDefinition>.NativeClassPtr, "_minVelocity");
			SpringDefinition.NativeFieldInfoPtr__maxVelocity = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpringDefinition>.NativeClassPtr, "_maxVelocity");
			SpringDefinition.NativeFieldInfoPtr__minValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpringDefinition>.NativeClassPtr, "_minValue");
			SpringDefinition.NativeFieldInfoPtr__maxValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpringDefinition>.NativeClassPtr, "_maxValue");
			SpringDefinition.NativeMethodInfoPtr_get_Stiffness_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpringDefinition>.NativeClassPtr, 100673520);
			SpringDefinition.NativeMethodInfoPtr_get_Damping_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpringDefinition>.NativeClassPtr, 100673521);
			SpringDefinition.NativeMethodInfoPtr_get_VelocityFadeInLength_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpringDefinition>.NativeClassPtr, 100673522);
			SpringDefinition.NativeMethodInfoPtr_get_MaxSoftForceFrames_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpringDefinition>.NativeClassPtr, 100673523);
			SpringDefinition.NativeMethodInfoPtr_get_MinVelocity_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpringDefinition>.NativeClassPtr, 100673524);
			SpringDefinition.NativeMethodInfoPtr_get_MaxVelocity_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpringDefinition>.NativeClassPtr, 100673525);
			SpringDefinition.NativeMethodInfoPtr_get_MinValue_Public_get_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpringDefinition>.NativeClassPtr, 100673526);
			SpringDefinition.NativeMethodInfoPtr_get_MaxValue_Public_get_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpringDefinition>.NativeClassPtr, 100673527);
			SpringDefinition.NativeMethodInfoPtr_SetMinValue_Public_Void_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpringDefinition>.NativeClassPtr, 100673528);
			SpringDefinition.NativeMethodInfoPtr_SetMaxValue_Public_Void_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpringDefinition>.NativeClassPtr, 100673529);
			SpringDefinition.NativeMethodInfoPtr_SetMaxVelocity_Public_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpringDefinition>.NativeClassPtr, 100673530);
			SpringDefinition.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpringDefinition>.NativeClassPtr, 100673531);
		}

		// Token: 0x170016C9 RID: 5833
		// (get) Token: 0x06004803 RID: 18435 RVA: 0x001C7F9C File Offset: 0x001C619C
		public unsafe float Stiffness
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpringDefinition.NativeMethodInfoPtr_get_Stiffness_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170016CA RID: 5834
		// (get) Token: 0x06004804 RID: 18436 RVA: 0x001C7FD8 File Offset: 0x001C61D8
		public unsafe float Damping
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpringDefinition.NativeMethodInfoPtr_get_Damping_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170016CB RID: 5835
		// (get) Token: 0x06004805 RID: 18437 RVA: 0x001C8014 File Offset: 0x001C6214
		public unsafe float VelocityFadeInLength
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpringDefinition.NativeMethodInfoPtr_get_VelocityFadeInLength_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170016CC RID: 5836
		// (get) Token: 0x06004806 RID: 18438 RVA: 0x001C8050 File Offset: 0x001C6250
		public unsafe int MaxSoftForceFrames
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpringDefinition.NativeMethodInfoPtr_get_MaxSoftForceFrames_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170016CD RID: 5837
		// (get) Token: 0x06004807 RID: 18439 RVA: 0x001C808C File Offset: 0x001C628C
		public unsafe float MinVelocity
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpringDefinition.NativeMethodInfoPtr_get_MinVelocity_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170016CE RID: 5838
		// (get) Token: 0x06004808 RID: 18440 RVA: 0x001C80C8 File Offset: 0x001C62C8
		public unsafe float MaxVelocity
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpringDefinition.NativeMethodInfoPtr_get_MaxVelocity_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170016CF RID: 5839
		// (get) Token: 0x06004809 RID: 18441 RVA: 0x001C8104 File Offset: 0x001C6304
		public unsafe Vector3 MinValue
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpringDefinition.NativeMethodInfoPtr_get_MinValue_Public_get_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170016D0 RID: 5840
		// (get) Token: 0x0600480A RID: 18442 RVA: 0x001C8140 File Offset: 0x001C6340
		public unsafe Vector3 MaxValue
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpringDefinition.NativeMethodInfoPtr_get_MaxValue_Public_get_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600480B RID: 18443 RVA: 0x001C817C File Offset: 0x001C637C
		[CallerCount(0)]
		public unsafe void SetMinValue(Vector3 newMinValue)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref newMinValue;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpringDefinition.NativeMethodInfoPtr_SetMinValue_Public_Void_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600480C RID: 18444 RVA: 0x001C81BC File Offset: 0x001C63BC
		[CallerCount(0)]
		public unsafe void SetMaxValue(Vector3 newMaxValue)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref newMaxValue;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpringDefinition.NativeMethodInfoPtr_SetMaxValue_Public_Void_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600480D RID: 18445 RVA: 0x001C81FC File Offset: 0x001C63FC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 119931, RefRangeEnd = 119932, XrefRangeStart = 119931, XrefRangeEnd = 119931, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetMaxVelocity(float newMaxVelocity)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref newMaxVelocity;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpringDefinition.NativeMethodInfoPtr_SetMaxVelocity_Public_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600480E RID: 18446 RVA: 0x001C823C File Offset: 0x001C643C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 119932, XrefRangeEnd = 119933, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SpringDefinition() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SpringDefinition>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpringDefinition.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600480F RID: 18447 RVA: 0x0002671F File Offset: 0x0002491F
		public SpringDefinition(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x170016C1 RID: 5825
		// (get) Token: 0x06004810 RID: 18448 RVA: 0x001C8278 File Offset: 0x001C6478
		// (set) Token: 0x06004811 RID: 18449 RVA: 0x00026728 File Offset: 0x00024928
		public unsafe float _stiffness
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpringDefinition.NativeFieldInfoPtr__stiffness);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpringDefinition.NativeFieldInfoPtr__stiffness)) = value;
			}
		}

		// Token: 0x170016C2 RID: 5826
		// (get) Token: 0x06004812 RID: 18450 RVA: 0x001C82A0 File Offset: 0x001C64A0
		// (set) Token: 0x06004813 RID: 18451 RVA: 0x00026743 File Offset: 0x00024943
		public unsafe float _damping
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpringDefinition.NativeFieldInfoPtr__damping);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpringDefinition.NativeFieldInfoPtr__damping)) = value;
			}
		}

		// Token: 0x170016C3 RID: 5827
		// (get) Token: 0x06004814 RID: 18452 RVA: 0x001C82C8 File Offset: 0x001C64C8
		// (set) Token: 0x06004815 RID: 18453 RVA: 0x0002675E File Offset: 0x0002495E
		public unsafe float _velocityFadeInLength
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpringDefinition.NativeFieldInfoPtr__velocityFadeInLength);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpringDefinition.NativeFieldInfoPtr__velocityFadeInLength)) = value;
			}
		}

		// Token: 0x170016C4 RID: 5828
		// (get) Token: 0x06004816 RID: 18454 RVA: 0x001C82F0 File Offset: 0x001C64F0
		// (set) Token: 0x06004817 RID: 18455 RVA: 0x00026779 File Offset: 0x00024979
		public unsafe int _maxSoftForceFrames
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpringDefinition.NativeFieldInfoPtr__maxSoftForceFrames);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpringDefinition.NativeFieldInfoPtr__maxSoftForceFrames)) = value;
			}
		}

		// Token: 0x170016C5 RID: 5829
		// (get) Token: 0x06004818 RID: 18456 RVA: 0x001C8318 File Offset: 0x001C6518
		// (set) Token: 0x06004819 RID: 18457 RVA: 0x00026794 File Offset: 0x00024994
		public unsafe float _minVelocity
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpringDefinition.NativeFieldInfoPtr__minVelocity);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpringDefinition.NativeFieldInfoPtr__minVelocity)) = value;
			}
		}

		// Token: 0x170016C6 RID: 5830
		// (get) Token: 0x0600481A RID: 18458 RVA: 0x001C8340 File Offset: 0x001C6540
		// (set) Token: 0x0600481B RID: 18459 RVA: 0x000267AF File Offset: 0x000249AF
		public unsafe float _maxVelocity
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpringDefinition.NativeFieldInfoPtr__maxVelocity);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpringDefinition.NativeFieldInfoPtr__maxVelocity)) = value;
			}
		}

		// Token: 0x170016C7 RID: 5831
		// (get) Token: 0x0600481C RID: 18460 RVA: 0x001C8368 File Offset: 0x001C6568
		// (set) Token: 0x0600481D RID: 18461 RVA: 0x000267CA File Offset: 0x000249CA
		public unsafe Vector3 _minValue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpringDefinition.NativeFieldInfoPtr__minValue);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpringDefinition.NativeFieldInfoPtr__minValue)) = value;
			}
		}

		// Token: 0x170016C8 RID: 5832
		// (get) Token: 0x0600481E RID: 18462 RVA: 0x001C8390 File Offset: 0x001C6590
		// (set) Token: 0x0600481F RID: 18463 RVA: 0x000267E5 File Offset: 0x000249E5
		public unsafe Vector3 _maxValue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpringDefinition.NativeFieldInfoPtr__maxValue);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpringDefinition.NativeFieldInfoPtr__maxValue)) = value;
			}
		}

		// Token: 0x04003034 RID: 12340
		private static readonly IntPtr NativeFieldInfoPtr__stiffness;

		// Token: 0x04003035 RID: 12341
		private static readonly IntPtr NativeFieldInfoPtr__damping;

		// Token: 0x04003036 RID: 12342
		private static readonly IntPtr NativeFieldInfoPtr__velocityFadeInLength;

		// Token: 0x04003037 RID: 12343
		private static readonly IntPtr NativeFieldInfoPtr__maxSoftForceFrames;

		// Token: 0x04003038 RID: 12344
		private static readonly IntPtr NativeFieldInfoPtr__minVelocity;

		// Token: 0x04003039 RID: 12345
		private static readonly IntPtr NativeFieldInfoPtr__maxVelocity;

		// Token: 0x0400303A RID: 12346
		private static readonly IntPtr NativeFieldInfoPtr__minValue;

		// Token: 0x0400303B RID: 12347
		private static readonly IntPtr NativeFieldInfoPtr__maxValue;

		// Token: 0x0400303C RID: 12348
		private static readonly IntPtr NativeMethodInfoPtr_get_Stiffness_Public_get_Single_0;

		// Token: 0x0400303D RID: 12349
		private static readonly IntPtr NativeMethodInfoPtr_get_Damping_Public_get_Single_0;

		// Token: 0x0400303E RID: 12350
		private static readonly IntPtr NativeMethodInfoPtr_get_VelocityFadeInLength_Public_get_Single_0;

		// Token: 0x0400303F RID: 12351
		private static readonly IntPtr NativeMethodInfoPtr_get_MaxSoftForceFrames_Public_get_Int32_0;

		// Token: 0x04003040 RID: 12352
		private static readonly IntPtr NativeMethodInfoPtr_get_MinVelocity_Public_get_Single_0;

		// Token: 0x04003041 RID: 12353
		private static readonly IntPtr NativeMethodInfoPtr_get_MaxVelocity_Public_get_Single_0;

		// Token: 0x04003042 RID: 12354
		private static readonly IntPtr NativeMethodInfoPtr_get_MinValue_Public_get_Vector3_0;

		// Token: 0x04003043 RID: 12355
		private static readonly IntPtr NativeMethodInfoPtr_get_MaxValue_Public_get_Vector3_0;

		// Token: 0x04003044 RID: 12356
		private static readonly IntPtr NativeMethodInfoPtr_SetMinValue_Public_Void_Vector3_0;

		// Token: 0x04003045 RID: 12357
		private static readonly IntPtr NativeMethodInfoPtr_SetMaxValue_Public_Void_Vector3_0;

		// Token: 0x04003046 RID: 12358
		private static readonly IntPtr NativeMethodInfoPtr_SetMaxVelocity_Public_Void_Single_0;

		// Token: 0x04003047 RID: 12359
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
