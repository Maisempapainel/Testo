using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using UnityEngine;

namespace Il2CppMonomiPark.KFC
{
	// Token: 0x02000332 RID: 818
	public class IVelocityProvider : Il2CppObjectBase
	{
		// Token: 0x06004751 RID: 18257 RVA: 0x001C5114 File Offset: 0x001C3314
		// Note: this type is marked as 'beforefieldinit'.
		static IVelocityProvider()
		{
			Il2CppClassPointerStore<IVelocityProvider>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.KFC", "IVelocityProvider");
			IVelocityProvider.NativeMethodInfoPtr_get_Velocity_Public_Abstract_Virtual_New_get_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IVelocityProvider>.NativeClassPtr, 100673417);
			IVelocityProvider.NativeMethodInfoPtr_get_LocalVelocity_Public_Abstract_Virtual_New_get_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IVelocityProvider>.NativeClassPtr, 100673418);
		}

		// Token: 0x1700168A RID: 5770
		// (get) Token: 0x06004752 RID: 18258 RVA: 0x001C5164 File Offset: 0x001C3364
		public unsafe virtual Vector3 Velocity
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IVelocityProvider.NativeMethodInfoPtr_get_Velocity_Public_Abstract_Virtual_New_get_Vector3_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700168B RID: 5771
		// (get) Token: 0x06004753 RID: 18259 RVA: 0x001C51AC File Offset: 0x001C33AC
		public unsafe virtual Vector3 LocalVelocity
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IVelocityProvider.NativeMethodInfoPtr_get_LocalVelocity_Public_Abstract_Virtual_New_get_Vector3_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06004754 RID: 18260 RVA: 0x0002632C File Offset: 0x0002452C
		public IVelocityProvider(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x04002FAE RID: 12206
		private static readonly IntPtr NativeMethodInfoPtr_get_Velocity_Public_Abstract_Virtual_New_get_Vector3_0;

		// Token: 0x04002FAF RID: 12207
		private static readonly IntPtr NativeMethodInfoPtr_get_LocalVelocity_Public_Abstract_Virtual_New_get_Vector3_0;
	}
}
