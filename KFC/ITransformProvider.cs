using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine;

namespace Il2CppMonomiPark.KFC
{
	// Token: 0x02000331 RID: 817
	public class ITransformProvider : Il2CppObjectBase
	{
		// Token: 0x0600474E RID: 18254 RVA: 0x000262F4 File Offset: 0x000244F4
		// Note: this type is marked as 'beforefieldinit'.
		static ITransformProvider()
		{
			Il2CppClassPointerStore<ITransformProvider>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.KFC", "ITransformProvider");
			ITransformProvider.NativeMethodInfoPtr_get_Transform_Public_Abstract_Virtual_New_get_Transform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ITransformProvider>.NativeClassPtr, 100673416);
		}

		// Token: 0x17001689 RID: 5769
		// (get) Token: 0x0600474F RID: 18255 RVA: 0x001C50C8 File Offset: 0x001C32C8
		public unsafe virtual Transform Transform
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ITransformProvider.NativeMethodInfoPtr_get_Transform_Public_Abstract_Virtual_New_get_Transform_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr3) : null;
			}
		}

		// Token: 0x06004750 RID: 18256 RVA: 0x00026323 File Offset: 0x00024523
		public ITransformProvider(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x04002FAD RID: 12205
		private static readonly IntPtr NativeMethodInfoPtr_get_Transform_Public_Abstract_Virtual_New_get_Transform_0;
	}
}
