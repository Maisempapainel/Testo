using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

namespace Il2CppMonomiPark.UnitPropertySystem
{
	// Token: 0x020002FF RID: 767
	public class IStatusEffectConsumer : Il2CppObjectBase
	{
		// Token: 0x06004516 RID: 17686 RVA: 0x001BCDB8 File Offset: 0x001BAFB8
		// Note: this type is marked as 'beforefieldinit'.
		static IStatusEffectConsumer()
		{
			Il2CppClassPointerStore<IStatusEffectConsumer>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.UnitPropertySystem", "IStatusEffectConsumer");
			IStatusEffectConsumer.NativeMethodInfoPtr_ApplyStatusEffect_Public_Abstract_Virtual_New_Boolean_StatusEffectDefinition_Double_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IStatusEffectConsumer>.NativeClassPtr, 100673136);
			IStatusEffectConsumer.NativeMethodInfoPtr_HasStatusEffect_Public_Abstract_Virtual_New_Boolean_StatusEffectDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IStatusEffectConsumer>.NativeClassPtr, 100673137);
			IStatusEffectConsumer.NativeMethodInfoPtr_ClearStatusEffect_Public_Abstract_Virtual_New_Void_StatusEffectDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IStatusEffectConsumer>.NativeClassPtr, 100673138);
			IStatusEffectConsumer.NativeMethodInfoPtr_GetStatusEffectExpirationTime_Public_Abstract_Virtual_New_Double_StatusEffectDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IStatusEffectConsumer>.NativeClassPtr, 100673139);
		}

		// Token: 0x06004517 RID: 17687 RVA: 0x001BCE30 File Offset: 0x001BB030
		[CallerCount(0)]
		public unsafe virtual bool ApplyStatusEffect(StatusEffectDefinition statusEffectDefinition, double expirationTime, bool allowRefresh)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(statusEffectDefinition);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref expirationTime;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref allowRefresh;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IStatusEffectConsumer.NativeMethodInfoPtr_ApplyStatusEffect_Public_Abstract_Virtual_New_Boolean_StatusEffectDefinition_Double_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004518 RID: 17688 RVA: 0x001BCEA4 File Offset: 0x001BB0A4
		[CallerCount(0)]
		public unsafe virtual bool HasStatusEffect(StatusEffectDefinition statusEffectDefinition)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(statusEffectDefinition);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IStatusEffectConsumer.NativeMethodInfoPtr_HasStatusEffect_Public_Abstract_Virtual_New_Boolean_StatusEffectDefinition_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004519 RID: 17689 RVA: 0x001BCEFC File Offset: 0x001BB0FC
		[CallerCount(0)]
		public unsafe virtual void ClearStatusEffect(StatusEffectDefinition statusEffectDefinition)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(statusEffectDefinition);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IStatusEffectConsumer.NativeMethodInfoPtr_ClearStatusEffect_Public_Abstract_Virtual_New_Void_StatusEffectDefinition_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600451A RID: 17690 RVA: 0x001BCF4C File Offset: 0x001BB14C
		[CallerCount(0)]
		public unsafe virtual double GetStatusEffectExpirationTime(StatusEffectDefinition statusEffectDefinition)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(statusEffectDefinition);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IStatusEffectConsumer.NativeMethodInfoPtr_GetStatusEffectExpirationTime_Public_Abstract_Virtual_New_Double_StatusEffectDefinition_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600451B RID: 17691 RVA: 0x0002538B File Offset: 0x0002358B
		public IStatusEffectConsumer(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x04002E3F RID: 11839
		private static readonly IntPtr NativeMethodInfoPtr_ApplyStatusEffect_Public_Abstract_Virtual_New_Boolean_StatusEffectDefinition_Double_Boolean_0;

		// Token: 0x04002E40 RID: 11840
		private static readonly IntPtr NativeMethodInfoPtr_HasStatusEffect_Public_Abstract_Virtual_New_Boolean_StatusEffectDefinition_0;

		// Token: 0x04002E41 RID: 11841
		private static readonly IntPtr NativeMethodInfoPtr_ClearStatusEffect_Public_Abstract_Virtual_New_Void_StatusEffectDefinition_0;

		// Token: 0x04002E42 RID: 11842
		private static readonly IntPtr NativeMethodInfoPtr_GetStatusEffectExpirationTime_Public_Abstract_Virtual_New_Double_StatusEffectDefinition_0;
	}
}
