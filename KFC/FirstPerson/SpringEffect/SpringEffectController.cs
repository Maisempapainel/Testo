using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine;

namespace Il2CppMonomiPark.KFC.FirstPerson.SpringEffect
{
	// Token: 0x0200033F RID: 831
	public class SpringEffectController : ScriptableObject
	{
		// Token: 0x06004915 RID: 18709 RVA: 0x001CB3E4 File Offset: 0x001C95E4
		// Note: this type is marked as 'beforefieldinit'.
		static SpringEffectController()
		{
			Il2CppClassPointerStore<SpringEffectController>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.KFC.FirstPerson.SpringEffect", "SpringEffectController");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SpringEffectController>.NativeClassPtr);
			SpringEffectController.NativeFieldInfoPtr__defaultCameraEffect = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpringEffectController>.NativeClassPtr, "_defaultCameraEffect");
			SpringEffectController.NativeFieldInfoPtr__defaultObjectEffect = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpringEffectController>.NativeClassPtr, "_defaultObjectEffect");
			SpringEffectController.NativeFieldInfoPtr__effectSwitch = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpringEffectController>.NativeClassPtr, "_effectSwitch");
			SpringEffectController.NativeFieldInfoPtr__cameraSpringEffect = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpringEffectController>.NativeClassPtr, "_cameraSpringEffect");
			SpringEffectController.NativeFieldInfoPtr__objectSpringEffect = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpringEffectController>.NativeClassPtr, "_objectSpringEffect");
			SpringEffectController.NativeMethodInfoPtr_RegisterCameraSpringEffect_Public_Void_CameraSpringEffect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpringEffectController>.NativeClassPtr, 100673621);
			SpringEffectController.NativeMethodInfoPtr_UnregisterCameraSpringEffect_Public_Void_CameraSpringEffect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpringEffectController>.NativeClassPtr, 100673622);
			SpringEffectController.NativeMethodInfoPtr_RegisterObjectSpringEffect_Public_Void_ObjectSpringEffect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpringEffectController>.NativeClassPtr, 100673623);
			SpringEffectController.NativeMethodInfoPtr_UnregisterObjectSpringEffect_Public_Void_ObjectSpringEffect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpringEffectController>.NativeClassPtr, 100673624);
			SpringEffectController.NativeMethodInfoPtr_Initialize_Public_Void_ITimeProvider_IGroundedStateProvider_IVelocityProvider_ICharacterInput_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpringEffectController>.NativeClassPtr, 100673625);
			SpringEffectController.NativeMethodInfoPtr_UpdateSpringDefinitions_Public_Void_CameraSpringEffectDefinition_ObjectSpringEffectDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpringEffectController>.NativeClassPtr, 100673626);
			SpringEffectController.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpringEffectController>.NativeClassPtr, 100673627);
		}

		// Token: 0x06004916 RID: 18710 RVA: 0x001CB504 File Offset: 0x001C9704
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RegisterCameraSpringEffect(CameraSpringEffect effect)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(effect);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpringEffectController.NativeMethodInfoPtr_RegisterCameraSpringEffect_Public_Void_CameraSpringEffect_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004917 RID: 18711 RVA: 0x001CB548 File Offset: 0x001C9748
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UnregisterCameraSpringEffect(CameraSpringEffect effect)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(effect);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpringEffectController.NativeMethodInfoPtr_UnregisterCameraSpringEffect_Public_Void_CameraSpringEffect_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004918 RID: 18712 RVA: 0x001CB58C File Offset: 0x001C978C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RegisterObjectSpringEffect(ObjectSpringEffect effect)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(effect);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpringEffectController.NativeMethodInfoPtr_RegisterObjectSpringEffect_Public_Void_ObjectSpringEffect_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004919 RID: 18713 RVA: 0x001CB5D0 File Offset: 0x001C97D0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 120451, RefRangeEnd = 120452, XrefRangeStart = 120450, XrefRangeEnd = 120451, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UnregisterObjectSpringEffect(ObjectSpringEffect effect)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(effect);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpringEffectController.NativeMethodInfoPtr_UnregisterObjectSpringEffect_Public_Void_ObjectSpringEffect_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600491A RID: 18714 RVA: 0x001CB614 File Offset: 0x001C9814
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 120491, RefRangeEnd = 120492, XrefRangeStart = 120452, XrefRangeEnd = 120491, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Initialize(ITimeProvider timeProvider, IGroundedStateProvider groundedStateProvider, IVelocityProvider velocityProvider, ICharacterInput input)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(timeProvider);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(groundedStateProvider);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(velocityProvider);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(input);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpringEffectController.NativeMethodInfoPtr_Initialize_Public_Void_ITimeProvider_IGroundedStateProvider_IVelocityProvider_ICharacterInput_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600491B RID: 18715 RVA: 0x001CB690 File Offset: 0x001C9890
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 120507, RefRangeEnd = 120508, XrefRangeStart = 120492, XrefRangeEnd = 120507, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateSpringDefinitions(CameraSpringEffectDefinition cameraDef, ObjectSpringEffectDefinition objectDef)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(cameraDef);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(objectDef);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpringEffectController.NativeMethodInfoPtr_UpdateSpringDefinitions_Public_Void_CameraSpringEffectDefinition_ObjectSpringEffectDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600491C RID: 18716 RVA: 0x001CB6E4 File Offset: 0x001C98E4
		[CallerCount(96)]
		[CachedScanResults(RefRangeStart = 6817, RefRangeEnd = 6913, XrefRangeStart = 6817, XrefRangeEnd = 6913, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SpringEffectController() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SpringEffectController>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpringEffectController.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600491D RID: 18717 RVA: 0x0002702E File Offset: 0x0002522E
		public SpringEffectController(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17001747 RID: 5959
		// (get) Token: 0x0600491E RID: 18718 RVA: 0x001CB720 File Offset: 0x001C9920
		// (set) Token: 0x0600491F RID: 18719 RVA: 0x00027037 File Offset: 0x00025237
		public unsafe CameraSpringEffectDefinition _defaultCameraEffect
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpringEffectController.NativeFieldInfoPtr__defaultCameraEffect);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CameraSpringEffectDefinition>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpringEffectController.NativeFieldInfoPtr__defaultCameraEffect), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001748 RID: 5960
		// (get) Token: 0x06004920 RID: 18720 RVA: 0x001CB750 File Offset: 0x001C9950
		// (set) Token: 0x06004921 RID: 18721 RVA: 0x00027056 File Offset: 0x00025256
		public unsafe ObjectSpringEffectDefinition _defaultObjectEffect
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpringEffectController.NativeFieldInfoPtr__defaultObjectEffect);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ObjectSpringEffectDefinition>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpringEffectController.NativeFieldInfoPtr__defaultObjectEffect), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001749 RID: 5961
		// (get) Token: 0x06004922 RID: 18722 RVA: 0x001CB780 File Offset: 0x001C9980
		// (set) Token: 0x06004923 RID: 18723 RVA: 0x00027075 File Offset: 0x00025275
		public unsafe SpringEffectSwitchDefinition _effectSwitch
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpringEffectController.NativeFieldInfoPtr__effectSwitch);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SpringEffectSwitchDefinition>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpringEffectController.NativeFieldInfoPtr__effectSwitch), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700174A RID: 5962
		// (get) Token: 0x06004924 RID: 18724 RVA: 0x001CB7B0 File Offset: 0x001C99B0
		// (set) Token: 0x06004925 RID: 18725 RVA: 0x00027094 File Offset: 0x00025294
		public unsafe CameraSpringEffect _cameraSpringEffect
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpringEffectController.NativeFieldInfoPtr__cameraSpringEffect);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CameraSpringEffect>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpringEffectController.NativeFieldInfoPtr__cameraSpringEffect), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700174B RID: 5963
		// (get) Token: 0x06004926 RID: 18726 RVA: 0x001CB7E0 File Offset: 0x001C99E0
		// (set) Token: 0x06004927 RID: 18727 RVA: 0x000270B3 File Offset: 0x000252B3
		public unsafe ObjectSpringEffect _objectSpringEffect
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpringEffectController.NativeFieldInfoPtr__objectSpringEffect);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ObjectSpringEffect>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpringEffectController.NativeFieldInfoPtr__objectSpringEffect), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040030E9 RID: 12521
		private static readonly IntPtr NativeFieldInfoPtr__defaultCameraEffect;

		// Token: 0x040030EA RID: 12522
		private static readonly IntPtr NativeFieldInfoPtr__defaultObjectEffect;

		// Token: 0x040030EB RID: 12523
		private static readonly IntPtr NativeFieldInfoPtr__effectSwitch;

		// Token: 0x040030EC RID: 12524
		private static readonly IntPtr NativeFieldInfoPtr__cameraSpringEffect;

		// Token: 0x040030ED RID: 12525
		private static readonly IntPtr NativeFieldInfoPtr__objectSpringEffect;

		// Token: 0x040030EE RID: 12526
		private static readonly IntPtr NativeMethodInfoPtr_RegisterCameraSpringEffect_Public_Void_CameraSpringEffect_0;

		// Token: 0x040030EF RID: 12527
		private static readonly IntPtr NativeMethodInfoPtr_UnregisterCameraSpringEffect_Public_Void_CameraSpringEffect_0;

		// Token: 0x040030F0 RID: 12528
		private static readonly IntPtr NativeMethodInfoPtr_RegisterObjectSpringEffect_Public_Void_ObjectSpringEffect_0;

		// Token: 0x040030F1 RID: 12529
		private static readonly IntPtr NativeMethodInfoPtr_UnregisterObjectSpringEffect_Public_Void_ObjectSpringEffect_0;

		// Token: 0x040030F2 RID: 12530
		private static readonly IntPtr NativeMethodInfoPtr_Initialize_Public_Void_ITimeProvider_IGroundedStateProvider_IVelocityProvider_ICharacterInput_0;

		// Token: 0x040030F3 RID: 12531
		private static readonly IntPtr NativeMethodInfoPtr_UpdateSpringDefinitions_Public_Void_CameraSpringEffectDefinition_ObjectSpringEffectDefinition_0;

		// Token: 0x040030F4 RID: 12532
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
