using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using UnityEngine;

namespace Il2CppMonomiPark.KFC.Physics
{
	// Token: 0x02000336 RID: 822
	public class PositionalSpring : Il2CppSystem.Object
	{
		// Token: 0x060047DE RID: 18398 RVA: 0x001C7604 File Offset: 0x001C5804
		// Note: this type is marked as 'beforefieldinit'.
		static PositionalSpring()
		{
			Il2CppClassPointerStore<PositionalSpring>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.KFC.Physics", "PositionalSpring");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PositionalSpring>.NativeClassPtr);
			PositionalSpring.NativeFieldInfoPtr_Definition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PositionalSpring>.NativeClassPtr, "Definition");
			PositionalSpring.NativeFieldInfoPtr__value = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PositionalSpring>.NativeClassPtr, "_value");
			PositionalSpring.NativeFieldInfoPtr_Velocity = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PositionalSpring>.NativeClassPtr, "Velocity");
			PositionalSpring.NativeFieldInfoPtr_RestValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PositionalSpring>.NativeClassPtr, "RestValue");
			PositionalSpring.NativeFieldInfoPtr_VelocityFadeInCap = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PositionalSpring>.NativeClassPtr, "VelocityFadeInCap");
			PositionalSpring.NativeFieldInfoPtr__velocityFadeInEndTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PositionalSpring>.NativeClassPtr, "_velocityFadeInEndTime");
			PositionalSpring.NativeFieldInfoPtr__softForceFrames = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PositionalSpring>.NativeClassPtr, "_softForceFrames");
			PositionalSpring.NativeFieldInfoPtr_Resting = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PositionalSpring>.NativeClassPtr, "Resting");
			PositionalSpring.NativeMethodInfoPtr_get_Value_Public_get_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PositionalSpring>.NativeClassPtr, 100673504);
			PositionalSpring.NativeMethodInfoPtr_SetRestValue_Public_Virtual_New_Void_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PositionalSpring>.NativeClassPtr, 100673505);
			PositionalSpring.NativeMethodInfoPtr__ctor_Public_Void_SpringDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PositionalSpring>.NativeClassPtr, 100673506);
			PositionalSpring.NativeMethodInfoPtr_ChangeDefinition_Public_Void_SpringDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PositionalSpring>.NativeClassPtr, 100673507);
			PositionalSpring.NativeMethodInfoPtr_Initialize_Public_Virtual_New_Void_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PositionalSpring>.NativeClassPtr, 100673508);
			PositionalSpring.NativeMethodInfoPtr_Reset_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PositionalSpring>.NativeClassPtr, 100673509);
			PositionalSpring.NativeMethodInfoPtr_Stop_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PositionalSpring>.NativeClassPtr, 100673510);
			PositionalSpring.NativeMethodInfoPtr_Tick_Public_Void_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PositionalSpring>.NativeClassPtr, 100673511);
			PositionalSpring.NativeMethodInfoPtr_AddForce_Public_Void_Vector3_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PositionalSpring>.NativeClassPtr, 100673512);
			PositionalSpring.NativeMethodInfoPtr_AddForceInternal_Protected_Virtual_New_Void_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PositionalSpring>.NativeClassPtr, 100673513);
			PositionalSpring.NativeMethodInfoPtr_AddSoftForce_Private_Void_Vector3_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PositionalSpring>.NativeClassPtr, 100673514);
			PositionalSpring.NativeMethodInfoPtr_Calculate_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PositionalSpring>.NativeClassPtr, 100673515);
			PositionalSpring.NativeMethodInfoPtr_Move_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PositionalSpring>.NativeClassPtr, 100673516);
		}

		// Token: 0x170016C0 RID: 5824
		// (get) Token: 0x060047DF RID: 18399 RVA: 0x001C77D8 File Offset: 0x001C59D8
		public unsafe Vector3 Value
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PositionalSpring.NativeMethodInfoPtr_get_Value_Public_get_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060047E0 RID: 18400 RVA: 0x001C7814 File Offset: 0x001C5A14
		[CallerCount(0)]
		public unsafe virtual void SetRestValue(Vector3 newRestValue)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref newRestValue;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PositionalSpring.NativeMethodInfoPtr_SetRestValue_Public_Virtual_New_Void_Vector3_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060047E1 RID: 18401 RVA: 0x001C7860 File Offset: 0x001C5A60
		[CallerCount(445)]
		[CachedScanResults(RefRangeStart = 39416, RefRangeEnd = 39861, XrefRangeStart = 39416, XrefRangeEnd = 39861, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PositionalSpring(SpringDefinition springDefinition) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PositionalSpring>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(springDefinition);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PositionalSpring.NativeMethodInfoPtr__ctor_Public_Void_SpringDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060047E2 RID: 18402 RVA: 0x001C78AC File Offset: 0x001C5AAC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 77977, RefRangeEnd = 77979, XrefRangeStart = 77977, XrefRangeEnd = 77979, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ChangeDefinition(SpringDefinition def)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(def);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PositionalSpring.NativeMethodInfoPtr_ChangeDefinition_Public_Void_SpringDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060047E3 RID: 18403 RVA: 0x001C78F0 File Offset: 0x001C5AF0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 119836, XrefRangeEnd = 119842, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Initialize(double currentTime)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref currentTime;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PositionalSpring.NativeMethodInfoPtr_Initialize_Public_Virtual_New_Void_Double_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060047E4 RID: 18404 RVA: 0x001C793C File Offset: 0x001C5B3C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 119847, RefRangeEnd = 119849, XrefRangeStart = 119842, XrefRangeEnd = 119847, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Reset()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PositionalSpring.NativeMethodInfoPtr_Reset_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060047E5 RID: 18405 RVA: 0x001C7970 File Offset: 0x001C5B70
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 119849, XrefRangeEnd = 119854, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Stop(bool includeSoftForce)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref includeSoftForce;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PositionalSpring.NativeMethodInfoPtr_Stop_Public_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060047E6 RID: 18406 RVA: 0x001C79B0 File Offset: 0x001C5BB0
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 119867, RefRangeEnd = 119873, XrefRangeStart = 119854, XrefRangeEnd = 119867, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Tick(double currentTime)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref currentTime;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PositionalSpring.NativeMethodInfoPtr_Tick_Public_Void_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060047E7 RID: 18407 RVA: 0x001C79F0 File Offset: 0x001C5BF0
		[CallerCount(14)]
		[CachedScanResults(RefRangeStart = 119873, RefRangeEnd = 119887, XrefRangeStart = 119873, XrefRangeEnd = 119873, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddForce(Vector3 force, int frames = 1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref force;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref frames;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PositionalSpring.NativeMethodInfoPtr_AddForce_Public_Void_Vector3_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060047E8 RID: 18408 RVA: 0x001C7A3C File Offset: 0x001C5C3C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 119887, XrefRangeEnd = 119888, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void AddForceInternal(Vector3 force)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref force;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PositionalSpring.NativeMethodInfoPtr_AddForceInternal_Protected_Virtual_New_Void_Vector3_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060047E9 RID: 18409 RVA: 0x001C7A88 File Offset: 0x001C5C88
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 119888, XrefRangeEnd = 119898, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddSoftForce(Vector3 force, float frames)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref force;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref frames;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PositionalSpring.NativeMethodInfoPtr_AddSoftForce_Private_Void_Vector3_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060047EA RID: 18410 RVA: 0x001C7AD4 File Offset: 0x001C5CD4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 119901, RefRangeEnd = 119902, XrefRangeStart = 119898, XrefRangeEnd = 119901, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Calculate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PositionalSpring.NativeMethodInfoPtr_Calculate_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060047EB RID: 18411 RVA: 0x001C7B08 File Offset: 0x001C5D08
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 119904, RefRangeEnd = 119905, XrefRangeStart = 119902, XrefRangeEnd = 119904, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Move()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PositionalSpring.NativeMethodInfoPtr_Move_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060047EC RID: 18412 RVA: 0x0002662D File Offset: 0x0002482D
		public PositionalSpring(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x170016B8 RID: 5816
		// (get) Token: 0x060047ED RID: 18413 RVA: 0x001C7B3C File Offset: 0x001C5D3C
		// (set) Token: 0x060047EE RID: 18414 RVA: 0x00026636 File Offset: 0x00024836
		public unsafe SpringDefinition Definition
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PositionalSpring.NativeFieldInfoPtr_Definition);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SpringDefinition>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PositionalSpring.NativeFieldInfoPtr_Definition), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170016B9 RID: 5817
		// (get) Token: 0x060047EF RID: 18415 RVA: 0x001C7B6C File Offset: 0x001C5D6C
		// (set) Token: 0x060047F0 RID: 18416 RVA: 0x00026655 File Offset: 0x00024855
		public unsafe Vector3 _value
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PositionalSpring.NativeFieldInfoPtr__value);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PositionalSpring.NativeFieldInfoPtr__value)) = value;
			}
		}

		// Token: 0x170016BA RID: 5818
		// (get) Token: 0x060047F1 RID: 18417 RVA: 0x001C7B94 File Offset: 0x001C5D94
		// (set) Token: 0x060047F2 RID: 18418 RVA: 0x00026670 File Offset: 0x00024870
		public unsafe Vector3 Velocity
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PositionalSpring.NativeFieldInfoPtr_Velocity);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PositionalSpring.NativeFieldInfoPtr_Velocity)) = value;
			}
		}

		// Token: 0x170016BB RID: 5819
		// (get) Token: 0x060047F3 RID: 18419 RVA: 0x001C7BBC File Offset: 0x001C5DBC
		// (set) Token: 0x060047F4 RID: 18420 RVA: 0x0002668B File Offset: 0x0002488B
		public unsafe Vector3 RestValue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PositionalSpring.NativeFieldInfoPtr_RestValue);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PositionalSpring.NativeFieldInfoPtr_RestValue)) = value;
			}
		}

		// Token: 0x170016BC RID: 5820
		// (get) Token: 0x060047F5 RID: 18421 RVA: 0x001C7BE4 File Offset: 0x001C5DE4
		// (set) Token: 0x060047F6 RID: 18422 RVA: 0x000266A6 File Offset: 0x000248A6
		public unsafe float VelocityFadeInCap
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PositionalSpring.NativeFieldInfoPtr_VelocityFadeInCap);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PositionalSpring.NativeFieldInfoPtr_VelocityFadeInCap)) = value;
			}
		}

		// Token: 0x170016BD RID: 5821
		// (get) Token: 0x060047F7 RID: 18423 RVA: 0x001C7C0C File Offset: 0x001C5E0C
		// (set) Token: 0x060047F8 RID: 18424 RVA: 0x000266C1 File Offset: 0x000248C1
		public unsafe double _velocityFadeInEndTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PositionalSpring.NativeFieldInfoPtr__velocityFadeInEndTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PositionalSpring.NativeFieldInfoPtr__velocityFadeInEndTime)) = value;
			}
		}

		// Token: 0x170016BE RID: 5822
		// (get) Token: 0x060047F9 RID: 18425 RVA: 0x001C7C34 File Offset: 0x001C5E34
		// (set) Token: 0x060047FA RID: 18426 RVA: 0x000266DC File Offset: 0x000248DC
		public unsafe Il2CppStructArray<Vector3> _softForceFrames
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PositionalSpring.NativeFieldInfoPtr__softForceFrames);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector3>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PositionalSpring.NativeFieldInfoPtr__softForceFrames), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170016BF RID: 5823
		// (get) Token: 0x060047FB RID: 18427 RVA: 0x001C7C64 File Offset: 0x001C5E64
		// (set) Token: 0x060047FC RID: 18428 RVA: 0x000266FB File Offset: 0x000248FB
		public unsafe bool Resting
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PositionalSpring.NativeFieldInfoPtr_Resting);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PositionalSpring.NativeFieldInfoPtr_Resting)) = value;
			}
		}

		// Token: 0x0400301C RID: 12316
		private static readonly IntPtr NativeFieldInfoPtr_Definition;

		// Token: 0x0400301D RID: 12317
		private static readonly IntPtr NativeFieldInfoPtr__value;

		// Token: 0x0400301E RID: 12318
		private static readonly IntPtr NativeFieldInfoPtr_Velocity;

		// Token: 0x0400301F RID: 12319
		private static readonly IntPtr NativeFieldInfoPtr_RestValue;

		// Token: 0x04003020 RID: 12320
		private static readonly IntPtr NativeFieldInfoPtr_VelocityFadeInCap;

		// Token: 0x04003021 RID: 12321
		private static readonly IntPtr NativeFieldInfoPtr__velocityFadeInEndTime;

		// Token: 0x04003022 RID: 12322
		private static readonly IntPtr NativeFieldInfoPtr__softForceFrames;

		// Token: 0x04003023 RID: 12323
		private static readonly IntPtr NativeFieldInfoPtr_Resting;

		// Token: 0x04003024 RID: 12324
		private static readonly IntPtr NativeMethodInfoPtr_get_Value_Public_get_Vector3_0;

		// Token: 0x04003025 RID: 12325
		private static readonly IntPtr NativeMethodInfoPtr_SetRestValue_Public_Virtual_New_Void_Vector3_0;

		// Token: 0x04003026 RID: 12326
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_SpringDefinition_0;

		// Token: 0x04003027 RID: 12327
		private static readonly IntPtr NativeMethodInfoPtr_ChangeDefinition_Public_Void_SpringDefinition_0;

		// Token: 0x04003028 RID: 12328
		private static readonly IntPtr NativeMethodInfoPtr_Initialize_Public_Virtual_New_Void_Double_0;

		// Token: 0x04003029 RID: 12329
		private static readonly IntPtr NativeMethodInfoPtr_Reset_Public_Void_0;

		// Token: 0x0400302A RID: 12330
		private static readonly IntPtr NativeMethodInfoPtr_Stop_Public_Void_Boolean_0;

		// Token: 0x0400302B RID: 12331
		private static readonly IntPtr NativeMethodInfoPtr_Tick_Public_Void_Double_0;

		// Token: 0x0400302C RID: 12332
		private static readonly IntPtr NativeMethodInfoPtr_AddForce_Public_Void_Vector3_Int32_0;

		// Token: 0x0400302D RID: 12333
		private static readonly IntPtr NativeMethodInfoPtr_AddForceInternal_Protected_Virtual_New_Void_Vector3_0;

		// Token: 0x0400302E RID: 12334
		private static readonly IntPtr NativeMethodInfoPtr_AddSoftForce_Private_Void_Vector3_Single_0;

		// Token: 0x0400302F RID: 12335
		private static readonly IntPtr NativeMethodInfoPtr_Calculate_Private_Void_0;

		// Token: 0x04003030 RID: 12336
		private static readonly IntPtr NativeMethodInfoPtr_Move_Private_Void_0;
	}
}
