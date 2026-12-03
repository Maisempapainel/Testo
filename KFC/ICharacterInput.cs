using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using UnityEngine;

namespace Il2CppMonomiPark.KFC
{
	// Token: 0x0200032D RID: 813
	public class ICharacterInput : Il2CppObjectBase
	{
		// Token: 0x0600472D RID: 18221 RVA: 0x001C4960 File Offset: 0x001C2B60
		// Note: this type is marked as 'beforefieldinit'.
		static ICharacterInput()
		{
			Il2CppClassPointerStore<ICharacterInput>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.KFC", "ICharacterInput");
			ICharacterInput.NativeMethodInfoPtr_get_MovementInput_Public_Abstract_Virtual_New_get_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ICharacterInput>.NativeClassPtr, 100673395);
			ICharacterInput.NativeMethodInfoPtr_get_LookInput_Public_Abstract_Virtual_New_get_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ICharacterInput>.NativeClassPtr, 100673396);
		}

		// Token: 0x1700167B RID: 5755
		// (get) Token: 0x0600472E RID: 18222 RVA: 0x001C49B0 File Offset: 0x001C2BB0
		public unsafe virtual Vector2 MovementInput
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ICharacterInput.NativeMethodInfoPtr_get_MovementInput_Public_Abstract_Virtual_New_get_Vector2_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700167C RID: 5756
		// (get) Token: 0x0600472F RID: 18223 RVA: 0x001C49F8 File Offset: 0x001C2BF8
		public unsafe virtual Vector2 LookInput
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ICharacterInput.NativeMethodInfoPtr_get_LookInput_Public_Abstract_Virtual_New_get_Vector2_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06004730 RID: 18224 RVA: 0x00026264 File Offset: 0x00024464
		public ICharacterInput(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x04002F98 RID: 12184
		private static readonly IntPtr NativeMethodInfoPtr_get_MovementInput_Public_Abstract_Virtual_New_get_Vector2_0;

		// Token: 0x04002F99 RID: 12185
		private static readonly IntPtr NativeMethodInfoPtr_get_LookInput_Public_Abstract_Virtual_New_get_Vector2_0;
	}
}
