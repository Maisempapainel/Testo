using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace Il2CppMonomiPark.Controller
{
	// Token: 0x02000344 RID: 836
	public class Rumble : Object
	{
		// Token: 0x06004978 RID: 18808 RVA: 0x001CC868 File Offset: 0x001CAA68
		// Note: this type is marked as 'beforefieldinit'.
		static Rumble()
		{
			Il2CppClassPointerStore<Rumble>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.Controller", "Rumble");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Rumble>.NativeClassPtr);
			Rumble.NativeFieldInfoPtr_motorComparer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Rumble>.NativeClassPtr, "motorComparer");
			Rumble.NativeFieldInfoPtr_motor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Rumble>.NativeClassPtr, "motor");
			Rumble.NativeMethodInfoPtr__ctor_Public_Void_Motor_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Rumble>.NativeClassPtr, 100673662);
			Rumble.NativeMethodInfoPtr_GetMotor_Public_Motor_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Rumble>.NativeClassPtr, 100673663);
			Rumble.NativeMethodInfoPtr_CurrentPower_Public_Abstract_Virtual_New_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Rumble>.NativeClassPtr, 100673664);
			Rumble.NativeMethodInfoPtr_IsFinished_Public_Abstract_Virtual_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Rumble>.NativeClassPtr, 100673665);
		}

		// Token: 0x06004979 RID: 18809 RVA: 0x001CC910 File Offset: 0x001CAB10
		[CallerCount(42)]
		[CachedScanResults(RefRangeStart = 8867, RefRangeEnd = 8909, XrefRangeStart = 8867, XrefRangeEnd = 8909, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Rumble(Rumble.Motor motor) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Rumble>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref motor;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Rumble.NativeMethodInfoPtr__ctor_Public_Void_Motor_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600497A RID: 18810 RVA: 0x001CC958 File Offset: 0x001CAB58
		[CallerCount(13)]
		[CachedScanResults(RefRangeStart = 1045, RefRangeEnd = 1058, XrefRangeStart = 1045, XrefRangeEnd = 1058, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Rumble.Motor GetMotor()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Rumble.NativeMethodInfoPtr_GetMotor_Public_Motor_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600497B RID: 18811 RVA: 0x001CC994 File Offset: 0x001CAB94
		[CallerCount(0)]
		public unsafe virtual int CurrentPower()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Rumble.NativeMethodInfoPtr_CurrentPower_Public_Abstract_Virtual_New_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600497C RID: 18812 RVA: 0x001CC9DC File Offset: 0x001CABDC
		[CallerCount(0)]
		public unsafe virtual bool IsFinished()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Rumble.NativeMethodInfoPtr_IsFinished_Public_Abstract_Virtual_New_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600497D RID: 18813 RVA: 0x00027333 File Offset: 0x00025533
		public Rumble(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x1700176A RID: 5994
		// (get) Token: 0x0600497E RID: 18814 RVA: 0x001CCA24 File Offset: 0x001CAC24
		// (set) Token: 0x0600497F RID: 18815 RVA: 0x0002733C File Offset: 0x0002553C
		public unsafe static IEqualityComparer<Rumble.Motor> motorComparer
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Rumble.NativeFieldInfoPtr_motorComparer, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEqualityComparer<Rumble.Motor>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Rumble.NativeFieldInfoPtr_motorComparer, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700176B RID: 5995
		// (get) Token: 0x06004980 RID: 18816 RVA: 0x001CCA4C File Offset: 0x001CAC4C
		// (set) Token: 0x06004981 RID: 18817 RVA: 0x0002734E File Offset: 0x0002554E
		public unsafe Rumble.Motor motor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Rumble.NativeFieldInfoPtr_motor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Rumble.NativeFieldInfoPtr_motor)) = value;
			}
		}

		// Token: 0x0400312A RID: 12586
		private static readonly IntPtr NativeFieldInfoPtr_motorComparer;

		// Token: 0x0400312B RID: 12587
		private static readonly IntPtr NativeFieldInfoPtr_motor;

		// Token: 0x0400312C RID: 12588
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Motor_0;

		// Token: 0x0400312D RID: 12589
		private static readonly IntPtr NativeMethodInfoPtr_GetMotor_Public_Motor_0;

		// Token: 0x0400312E RID: 12590
		private static readonly IntPtr NativeMethodInfoPtr_CurrentPower_Public_Abstract_Virtual_New_Int32_0;

		// Token: 0x0400312F RID: 12591
		private static readonly IntPtr NativeMethodInfoPtr_IsFinished_Public_Abstract_Virtual_New_Boolean_0;

		// Token: 0x020012F8 RID: 4856
		[OriginalName("Assembly-CSharp.dll", "", "Motor")]
		public enum Motor
		{
			// Token: 0x0400E60E RID: 58894
			LARGE,
			// Token: 0x0400E60F RID: 58895
			SMALL,
			// Token: 0x0400E610 RID: 58896
			LEFT,
			// Token: 0x0400E611 RID: 58897
			RIGHT
		}

		// Token: 0x020012F9 RID: 4857
		public class MotorComparer : Object
		{
			// Token: 0x0601615B RID: 90459 RVA: 0x0054C1A8 File Offset: 0x0054A3A8
			// Note: this type is marked as 'beforefieldinit'.
			static MotorComparer()
			{
				Il2CppClassPointerStore<Rumble.MotorComparer>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Rumble>.NativeClassPtr, "MotorComparer");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Rumble.MotorComparer>.NativeClassPtr);
				Rumble.MotorComparer.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_Motor_Motor_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Rumble.MotorComparer>.NativeClassPtr, 100673667);
				Rumble.MotorComparer.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Final_New_Int32_Motor_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Rumble.MotorComparer>.NativeClassPtr, 100673668);
				Rumble.MotorComparer.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Rumble.MotorComparer>.NativeClassPtr, 100673669);
			}

			// Token: 0x0601615C RID: 90460 RVA: 0x0054C210 File Offset: 0x0054A410
			[CallerCount(0)]
			public unsafe virtual bool Equals(Rumble.Motor motor1, Rumble.Motor motor2)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref motor1;
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref motor2;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Rumble.MotorComparer.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_Motor_Motor_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0601615D RID: 90461 RVA: 0x0054C268 File Offset: 0x0054A468
			[CallerCount(0)]
			public unsafe virtual int GetHashCode(Rumble.Motor motor)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref motor;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Rumble.MotorComparer.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Final_New_Int32_Motor_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0601615E RID: 90462 RVA: 0x0054C2B4 File Offset: 0x0054A4B4
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe MotorComparer() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Rumble.MotorComparer>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Rumble.MotorComparer.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601615F RID: 90463 RVA: 0x000BBCAD File Offset: 0x000B9EAD
			public MotorComparer(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x0400E612 RID: 58898
			private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_Motor_Motor_0;

			// Token: 0x0400E613 RID: 58899
			private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Final_New_Int32_Motor_0;

			// Token: 0x0400E614 RID: 58900
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}
	}
}
