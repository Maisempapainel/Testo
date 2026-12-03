using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine;

namespace Il2CppMonomiPark.KFC
{
	// Token: 0x02000333 RID: 819
	public class KFCCameraHandler : MonoBehaviour
	{
		// Token: 0x06004755 RID: 18261 RVA: 0x001C51F4 File Offset: 0x001C33F4
		// Note: this type is marked as 'beforefieldinit'.
		static KFCCameraHandler()
		{
			Il2CppClassPointerStore<KFCCameraHandler>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.KFC", "KFCCameraHandler");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<KFCCameraHandler>.NativeClassPtr);
			KFCCameraHandler.NativeFieldInfoPtr_UseCharacterTimeScale = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KFCCameraHandler>.NativeClassPtr, "UseCharacterTimeScale");
			KFCCameraHandler.NativeFieldInfoPtr_CameraEnabled = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KFCCameraHandler>.NativeClassPtr, "CameraEnabled");
			KFCCameraHandler.NativeMethodInfoPtr_get_Input_Protected_Abstract_Virtual_New_get_ICharacterInput_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KFCCameraHandler>.NativeClassPtr, 100673419);
			KFCCameraHandler.NativeMethodInfoPtr_get_Camera_Protected_Abstract_Virtual_New_get_ICameraController_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KFCCameraHandler>.NativeClassPtr, 100673420);
			KFCCameraHandler.NativeMethodInfoPtr_get_DeltaTime_Private_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KFCCameraHandler>.NativeClassPtr, 100673421);
			KFCCameraHandler.NativeMethodInfoPtr_SetCameraUserControlled_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KFCCameraHandler>.NativeClassPtr, 100673422);
			KFCCameraHandler.NativeMethodInfoPtr_Awake_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KFCCameraHandler>.NativeClassPtr, 100673423);
			KFCCameraHandler.NativeMethodInfoPtr_Initialize_Protected_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KFCCameraHandler>.NativeClassPtr, 100673424);
			KFCCameraHandler.NativeMethodInfoPtr_LateUpdate_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KFCCameraHandler>.NativeClassPtr, 100673425);
			KFCCameraHandler.NativeMethodInfoPtr_CameraLateUpdate_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KFCCameraHandler>.NativeClassPtr, 100673426);
			KFCCameraHandler.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KFCCameraHandler>.NativeClassPtr, 100673427);
		}

		// Token: 0x1700168E RID: 5774
		// (get) Token: 0x06004756 RID: 18262 RVA: 0x001C5300 File Offset: 0x001C3500
		public unsafe virtual ICharacterInput Input
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), KFCCameraHandler.NativeMethodInfoPtr_get_Input_Protected_Abstract_Virtual_New_get_ICharacterInput_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ICharacterInput>(intPtr3) : null;
			}
		}

		// Token: 0x1700168F RID: 5775
		// (get) Token: 0x06004757 RID: 18263 RVA: 0x001C534C File Offset: 0x001C354C
		public unsafe virtual ICameraController Camera
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), KFCCameraHandler.NativeMethodInfoPtr_get_Camera_Protected_Abstract_Virtual_New_get_ICameraController_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ICameraController>(intPtr3) : null;
			}
		}

		// Token: 0x17001690 RID: 5776
		// (get) Token: 0x06004758 RID: 18264 RVA: 0x001C5398 File Offset: 0x001C3598
		public unsafe float DeltaTime
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 119329, XrefRangeEnd = 119334, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KFCCameraHandler.NativeMethodInfoPtr_get_DeltaTime_Private_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06004759 RID: 18265 RVA: 0x001C53D4 File Offset: 0x001C35D4
		[CallerCount(0)]
		public unsafe void SetCameraUserControlled(bool active)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref active;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KFCCameraHandler.NativeMethodInfoPtr_SetCameraUserControlled_Public_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600475A RID: 18266 RVA: 0x001C5414 File Offset: 0x001C3614
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 119334, RefRangeEnd = 119336, XrefRangeStart = 119334, XrefRangeEnd = 119334, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Awake()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KFCCameraHandler.NativeMethodInfoPtr_Awake_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600475B RID: 18267 RVA: 0x001C5448 File Offset: 0x001C3648
		[CallerCount(0)]
		public unsafe virtual void Initialize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), KFCCameraHandler.NativeMethodInfoPtr_Initialize_Protected_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600475C RID: 18268 RVA: 0x001C5484 File Offset: 0x001C3684
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 119336, XrefRangeEnd = 119337, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void LateUpdate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KFCCameraHandler.NativeMethodInfoPtr_LateUpdate_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600475D RID: 18269 RVA: 0x001C54B8 File Offset: 0x001C36B8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 119351, RefRangeEnd = 119352, XrefRangeStart = 119337, XrefRangeEnd = 119351, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CameraLateUpdate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KFCCameraHandler.NativeMethodInfoPtr_CameraLateUpdate_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600475E RID: 18270 RVA: 0x001C54EC File Offset: 0x001C36EC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 119353, RefRangeEnd = 119354, XrefRangeStart = 119352, XrefRangeEnd = 119353, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe KFCCameraHandler() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<KFCCameraHandler>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KFCCameraHandler.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600475F RID: 18271 RVA: 0x00026335 File Offset: 0x00024535
		public KFCCameraHandler(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x1700168C RID: 5772
		// (get) Token: 0x06004760 RID: 18272 RVA: 0x001C5528 File Offset: 0x001C3728
		// (set) Token: 0x06004761 RID: 18273 RVA: 0x0002633E File Offset: 0x0002453E
		public unsafe bool UseCharacterTimeScale
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KFCCameraHandler.NativeFieldInfoPtr_UseCharacterTimeScale);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KFCCameraHandler.NativeFieldInfoPtr_UseCharacterTimeScale)) = value;
			}
		}

		// Token: 0x1700168D RID: 5773
		// (get) Token: 0x06004762 RID: 18274 RVA: 0x001C5550 File Offset: 0x001C3750
		// (set) Token: 0x06004763 RID: 18275 RVA: 0x00026359 File Offset: 0x00024559
		public unsafe bool CameraEnabled
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KFCCameraHandler.NativeFieldInfoPtr_CameraEnabled);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KFCCameraHandler.NativeFieldInfoPtr_CameraEnabled)) = value;
			}
		}

		// Token: 0x04002FB0 RID: 12208
		private static readonly IntPtr NativeFieldInfoPtr_UseCharacterTimeScale;

		// Token: 0x04002FB1 RID: 12209
		private static readonly IntPtr NativeFieldInfoPtr_CameraEnabled;

		// Token: 0x04002FB2 RID: 12210
		private static readonly IntPtr NativeMethodInfoPtr_get_Input_Protected_Abstract_Virtual_New_get_ICharacterInput_0;

		// Token: 0x04002FB3 RID: 12211
		private static readonly IntPtr NativeMethodInfoPtr_get_Camera_Protected_Abstract_Virtual_New_get_ICameraController_0;

		// Token: 0x04002FB4 RID: 12212
		private static readonly IntPtr NativeMethodInfoPtr_get_DeltaTime_Private_get_Single_0;

		// Token: 0x04002FB5 RID: 12213
		private static readonly IntPtr NativeMethodInfoPtr_SetCameraUserControlled_Public_Void_Boolean_0;

		// Token: 0x04002FB6 RID: 12214
		private static readonly IntPtr NativeMethodInfoPtr_Awake_Private_Void_0;

		// Token: 0x04002FB7 RID: 12215
		private static readonly IntPtr NativeMethodInfoPtr_Initialize_Protected_Abstract_Virtual_New_Void_0;

		// Token: 0x04002FB8 RID: 12216
		private static readonly IntPtr NativeMethodInfoPtr_LateUpdate_Private_Void_0;

		// Token: 0x04002FB9 RID: 12217
		private static readonly IntPtr NativeMethodInfoPtr_CameraLateUpdate_Public_Void_0;

		// Token: 0x04002FBA RID: 12218
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;
	}
}
