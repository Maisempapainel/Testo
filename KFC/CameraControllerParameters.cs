using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.ScriptedValue;
using UnityEngine;

namespace Il2CppMonomiPark.KFC
{
	// Token: 0x02000329 RID: 809
	public class CameraControllerParameters : ScriptableObject
	{
		// Token: 0x060046E5 RID: 18149 RVA: 0x001C3B64 File Offset: 0x001C1D64
		// Note: this type is marked as 'beforefieldinit'.
		static CameraControllerParameters()
		{
			Il2CppClassPointerStore<CameraControllerParameters>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.KFC", "CameraControllerParameters");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CameraControllerParameters>.NativeClassPtr);
			CameraControllerParameters.NativeFieldInfoPtr__minVerticalAngle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraControllerParameters>.NativeClassPtr, "_minVerticalAngle");
			CameraControllerParameters.NativeFieldInfoPtr__maxVerticalAngle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraControllerParameters>.NativeClassPtr, "_maxVerticalAngle");
			CameraControllerParameters.NativeFieldInfoPtr__rotationSpeed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraControllerParameters>.NativeClassPtr, "_rotationSpeed");
			CameraControllerParameters.NativeFieldInfoPtr__rotationSharpness = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraControllerParameters>.NativeClassPtr, "_rotationSharpness");
			CameraControllerParameters.NativeFieldInfoPtr__followingSharpness = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraControllerParameters>.NativeClassPtr, "_followingSharpness");
			CameraControllerParameters.NativeMethodInfoPtr_get_MinVerticalAngle_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraControllerParameters>.NativeClassPtr, 100673369);
			CameraControllerParameters.NativeMethodInfoPtr_get_MaxVerticalAngle_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraControllerParameters>.NativeClassPtr, 100673370);
			CameraControllerParameters.NativeMethodInfoPtr_get_RotationSpeed_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraControllerParameters>.NativeClassPtr, 100673371);
			CameraControllerParameters.NativeMethodInfoPtr_get_RotationSharpness_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraControllerParameters>.NativeClassPtr, 100673372);
			CameraControllerParameters.NativeMethodInfoPtr_get_FollowingSharpness_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraControllerParameters>.NativeClassPtr, 100673373);
			CameraControllerParameters.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraControllerParameters>.NativeClassPtr, 100673374);
		}

		// Token: 0x1700165A RID: 5722
		// (get) Token: 0x060046E6 RID: 18150 RVA: 0x001C3C70 File Offset: 0x001C1E70
		public unsafe float MinVerticalAngle
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraControllerParameters.NativeMethodInfoPtr_get_MinVerticalAngle_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700165B RID: 5723
		// (get) Token: 0x060046E7 RID: 18151 RVA: 0x001C3CAC File Offset: 0x001C1EAC
		public unsafe float MaxVerticalAngle
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraControllerParameters.NativeMethodInfoPtr_get_MaxVerticalAngle_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700165C RID: 5724
		// (get) Token: 0x060046E8 RID: 18152 RVA: 0x001C3CE8 File Offset: 0x001C1EE8
		public unsafe float RotationSpeed
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraControllerParameters.NativeMethodInfoPtr_get_RotationSpeed_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700165D RID: 5725
		// (get) Token: 0x060046E9 RID: 18153 RVA: 0x001C3D24 File Offset: 0x001C1F24
		public unsafe float RotationSharpness
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 119315, RefRangeEnd = 119317, XrefRangeStart = 119311, XrefRangeEnd = 119315, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraControllerParameters.NativeMethodInfoPtr_get_RotationSharpness_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700165E RID: 5726
		// (get) Token: 0x060046EA RID: 18154 RVA: 0x001C3D60 File Offset: 0x001C1F60
		public unsafe float FollowingSharpness
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 119321, RefRangeEnd = 119323, XrefRangeStart = 119317, XrefRangeEnd = 119321, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraControllerParameters.NativeMethodInfoPtr_get_FollowingSharpness_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060046EB RID: 18155 RVA: 0x001C3D9C File Offset: 0x001C1F9C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 119323, XrefRangeEnd = 119324, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CameraControllerParameters() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CameraControllerParameters>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraControllerParameters.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060046EC RID: 18156 RVA: 0x0002602F File Offset: 0x0002422F
		public CameraControllerParameters(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17001655 RID: 5717
		// (get) Token: 0x060046ED RID: 18157 RVA: 0x001C3DD8 File Offset: 0x001C1FD8
		// (set) Token: 0x060046EE RID: 18158 RVA: 0x00026038 File Offset: 0x00024238
		public unsafe float _minVerticalAngle
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraControllerParameters.NativeFieldInfoPtr__minVerticalAngle);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraControllerParameters.NativeFieldInfoPtr__minVerticalAngle)) = value;
			}
		}

		// Token: 0x17001656 RID: 5718
		// (get) Token: 0x060046EF RID: 18159 RVA: 0x001C3E00 File Offset: 0x001C2000
		// (set) Token: 0x060046F0 RID: 18160 RVA: 0x00026053 File Offset: 0x00024253
		public unsafe float _maxVerticalAngle
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraControllerParameters.NativeFieldInfoPtr__maxVerticalAngle);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraControllerParameters.NativeFieldInfoPtr__maxVerticalAngle)) = value;
			}
		}

		// Token: 0x17001657 RID: 5719
		// (get) Token: 0x060046F1 RID: 18161 RVA: 0x001C3E28 File Offset: 0x001C2028
		// (set) Token: 0x060046F2 RID: 18162 RVA: 0x0002606E File Offset: 0x0002426E
		public unsafe float _rotationSpeed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraControllerParameters.NativeFieldInfoPtr__rotationSpeed);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraControllerParameters.NativeFieldInfoPtr__rotationSpeed)) = value;
			}
		}

		// Token: 0x17001658 RID: 5720
		// (get) Token: 0x060046F3 RID: 18163 RVA: 0x001C3E50 File Offset: 0x001C2050
		// (set) Token: 0x060046F4 RID: 18164 RVA: 0x00026089 File Offset: 0x00024289
		public unsafe ScriptedFloat _rotationSharpness
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraControllerParameters.NativeFieldInfoPtr__rotationSharpness);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ScriptedFloat>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraControllerParameters.NativeFieldInfoPtr__rotationSharpness), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001659 RID: 5721
		// (get) Token: 0x060046F5 RID: 18165 RVA: 0x001C3E80 File Offset: 0x001C2080
		// (set) Token: 0x060046F6 RID: 18166 RVA: 0x000260A8 File Offset: 0x000242A8
		public unsafe ScriptedFloat _followingSharpness
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraControllerParameters.NativeFieldInfoPtr__followingSharpness);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ScriptedFloat>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraControllerParameters.NativeFieldInfoPtr__followingSharpness), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04002F6B RID: 12139
		private static readonly IntPtr NativeFieldInfoPtr__minVerticalAngle;

		// Token: 0x04002F6C RID: 12140
		private static readonly IntPtr NativeFieldInfoPtr__maxVerticalAngle;

		// Token: 0x04002F6D RID: 12141
		private static readonly IntPtr NativeFieldInfoPtr__rotationSpeed;

		// Token: 0x04002F6E RID: 12142
		private static readonly IntPtr NativeFieldInfoPtr__rotationSharpness;

		// Token: 0x04002F6F RID: 12143
		private static readonly IntPtr NativeFieldInfoPtr__followingSharpness;

		// Token: 0x04002F70 RID: 12144
		private static readonly IntPtr NativeMethodInfoPtr_get_MinVerticalAngle_Public_get_Single_0;

		// Token: 0x04002F71 RID: 12145
		private static readonly IntPtr NativeMethodInfoPtr_get_MaxVerticalAngle_Public_get_Single_0;

		// Token: 0x04002F72 RID: 12146
		private static readonly IntPtr NativeMethodInfoPtr_get_RotationSpeed_Public_get_Single_0;

		// Token: 0x04002F73 RID: 12147
		private static readonly IntPtr NativeMethodInfoPtr_get_RotationSharpness_Public_get_Single_0;

		// Token: 0x04002F74 RID: 12148
		private static readonly IntPtr NativeMethodInfoPtr_get_FollowingSharpness_Public_get_Single_0;

		// Token: 0x04002F75 RID: 12149
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
