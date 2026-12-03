using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine;

namespace Il2CppMonomiPark.KFC
{
	// Token: 0x02000335 RID: 821
	public class KFCCharacterHandler : MonoBehaviour
	{
		// Token: 0x060047D1 RID: 18385 RVA: 0x001C72A4 File Offset: 0x001C54A4
		// Note: this type is marked as 'beforefieldinit'.
		static KFCCharacterHandler()
		{
			Il2CppClassPointerStore<KFCCharacterHandler>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.KFC", "KFCCharacterHandler");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<KFCCharacterHandler>.NativeClassPtr);
			KFCCharacterHandler.NativeFieldInfoPtr_CharacterEnabled = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KFCCharacterHandler>.NativeClassPtr, "CharacterEnabled");
			KFCCharacterHandler.NativeMethodInfoPtr_get_Input_Protected_Abstract_Virtual_New_get_ICharacterInput_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KFCCharacterHandler>.NativeClassPtr, 100673495);
			KFCCharacterHandler.NativeMethodInfoPtr_get_Camera_Protected_Abstract_Virtual_New_get_ITransformProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KFCCharacterHandler>.NativeClassPtr, 100673496);
			KFCCharacterHandler.NativeMethodInfoPtr_get_Character_Protected_Abstract_Virtual_New_get_KFCCharacterController_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KFCCharacterHandler>.NativeClassPtr, 100673497);
			KFCCharacterHandler.NativeMethodInfoPtr_Awake_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KFCCharacterHandler>.NativeClassPtr, 100673498);
			KFCCharacterHandler.NativeMethodInfoPtr_Initialize_Protected_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KFCCharacterHandler>.NativeClassPtr, 100673499);
			KFCCharacterHandler.NativeMethodInfoPtr_Update_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KFCCharacterHandler>.NativeClassPtr, 100673500);
			KFCCharacterHandler.NativeMethodInfoPtr_CharacterUpdate_Protected_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KFCCharacterHandler>.NativeClassPtr, 100673501);
			KFCCharacterHandler.NativeMethodInfoPtr_SetSimulationEnabled_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KFCCharacterHandler>.NativeClassPtr, 100673502);
			KFCCharacterHandler.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KFCCharacterHandler>.NativeClassPtr, 100673503);
		}

		// Token: 0x170016B5 RID: 5813
		// (get) Token: 0x060047D2 RID: 18386 RVA: 0x001C739C File Offset: 0x001C559C
		public unsafe virtual ICharacterInput Input
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), KFCCharacterHandler.NativeMethodInfoPtr_get_Input_Protected_Abstract_Virtual_New_get_ICharacterInput_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ICharacterInput>(intPtr3) : null;
			}
		}

		// Token: 0x170016B6 RID: 5814
		// (get) Token: 0x060047D3 RID: 18387 RVA: 0x001C73E8 File Offset: 0x001C55E8
		public unsafe virtual ITransformProvider Camera
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), KFCCharacterHandler.NativeMethodInfoPtr_get_Camera_Protected_Abstract_Virtual_New_get_ITransformProvider_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ITransformProvider>(intPtr3) : null;
			}
		}

		// Token: 0x170016B7 RID: 5815
		// (get) Token: 0x060047D4 RID: 18388 RVA: 0x001C7434 File Offset: 0x001C5634
		public unsafe virtual KFCCharacterController Character
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), KFCCharacterHandler.NativeMethodInfoPtr_get_Character_Protected_Abstract_Virtual_New_get_KFCCharacterController_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<KFCCharacterController>(intPtr3) : null;
			}
		}

		// Token: 0x060047D5 RID: 18389 RVA: 0x001C7480 File Offset: 0x001C5680
		[CallerCount(0)]
		public unsafe void Awake()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KFCCharacterHandler.NativeMethodInfoPtr_Awake_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060047D6 RID: 18390 RVA: 0x001C74B4 File Offset: 0x001C56B4
		[CallerCount(0)]
		public unsafe virtual void Initialize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), KFCCharacterHandler.NativeMethodInfoPtr_Initialize_Protected_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060047D7 RID: 18391 RVA: 0x001C74F0 File Offset: 0x001C56F0
		[CallerCount(0)]
		public unsafe void Update()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KFCCharacterHandler.NativeMethodInfoPtr_Update_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060047D8 RID: 18392 RVA: 0x001C7524 File Offset: 0x001C5724
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 119832, RefRangeEnd = 119833, XrefRangeStart = 119824, XrefRangeEnd = 119832, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void CharacterUpdate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), KFCCharacterHandler.NativeMethodInfoPtr_CharacterUpdate_Protected_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060047D9 RID: 18393 RVA: 0x001C7560 File Offset: 0x001C5760
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 119834, RefRangeEnd = 119836, XrefRangeStart = 119833, XrefRangeEnd = 119834, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetSimulationEnabled(bool enabled)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref enabled;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KFCCharacterHandler.NativeMethodInfoPtr_SetSimulationEnabled_Public_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060047DA RID: 18394 RVA: 0x001C75A0 File Offset: 0x001C57A0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 55088, RefRangeEnd = 55089, XrefRangeStart = 55088, XrefRangeEnd = 55089, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe KFCCharacterHandler() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<KFCCharacterHandler>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KFCCharacterHandler.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060047DB RID: 18395 RVA: 0x00026609 File Offset: 0x00024809
		public KFCCharacterHandler(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x170016B4 RID: 5812
		// (get) Token: 0x060047DC RID: 18396 RVA: 0x001C75DC File Offset: 0x001C57DC
		// (set) Token: 0x060047DD RID: 18397 RVA: 0x00026612 File Offset: 0x00024812
		public unsafe bool CharacterEnabled
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KFCCharacterHandler.NativeFieldInfoPtr_CharacterEnabled);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KFCCharacterHandler.NativeFieldInfoPtr_CharacterEnabled)) = value;
			}
		}

		// Token: 0x04003012 RID: 12306
		private static readonly IntPtr NativeFieldInfoPtr_CharacterEnabled;

		// Token: 0x04003013 RID: 12307
		private static readonly IntPtr NativeMethodInfoPtr_get_Input_Protected_Abstract_Virtual_New_get_ICharacterInput_0;

		// Token: 0x04003014 RID: 12308
		private static readonly IntPtr NativeMethodInfoPtr_get_Camera_Protected_Abstract_Virtual_New_get_ITransformProvider_0;

		// Token: 0x04003015 RID: 12309
		private static readonly IntPtr NativeMethodInfoPtr_get_Character_Protected_Abstract_Virtual_New_get_KFCCharacterController_0;

		// Token: 0x04003016 RID: 12310
		private static readonly IntPtr NativeMethodInfoPtr_Awake_Private_Void_0;

		// Token: 0x04003017 RID: 12311
		private static readonly IntPtr NativeMethodInfoPtr_Initialize_Protected_Abstract_Virtual_New_Void_0;

		// Token: 0x04003018 RID: 12312
		private static readonly IntPtr NativeMethodInfoPtr_Update_Private_Void_0;

		// Token: 0x04003019 RID: 12313
		private static readonly IntPtr NativeMethodInfoPtr_CharacterUpdate_Protected_Virtual_New_Void_0;

		// Token: 0x0400301A RID: 12314
		private static readonly IntPtr NativeMethodInfoPtr_SetSimulationEnabled_Public_Void_Boolean_0;

		// Token: 0x0400301B RID: 12315
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;
	}
}
