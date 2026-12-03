using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

namespace Il2CppMonomiPark.Controller
{
	// Token: 0x02000345 RID: 837
	public class RumbleHandler : Il2CppObjectBase
	{
		// Token: 0x06004982 RID: 18818 RVA: 0x001CCA74 File Offset: 0x001CAC74
		// Note: this type is marked as 'beforefieldinit'.
		static RumbleHandler()
		{
			Il2CppClassPointerStore<RumbleHandler>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.Controller", "RumbleHandler");
			RumbleHandler.NativeMethodInfoPtr_EnableRumble_Public_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RumbleHandler>.NativeClassPtr, 100673670);
			RumbleHandler.NativeMethodInfoPtr_DisableRumble_Public_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RumbleHandler>.NativeClassPtr, 100673671);
			RumbleHandler.NativeMethodInfoPtr_IsRumbleEnabled_Public_Abstract_Virtual_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RumbleHandler>.NativeClassPtr, 100673672);
			RumbleHandler.NativeMethodInfoPtr_AddRumble_Public_Abstract_Virtual_New_Void_Rumble_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RumbleHandler>.NativeClassPtr, 100673673);
		}

		// Token: 0x06004983 RID: 18819 RVA: 0x001CCAEC File Offset: 0x001CACEC
		[CallerCount(0)]
		public unsafe virtual void EnableRumble()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RumbleHandler.NativeMethodInfoPtr_EnableRumble_Public_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004984 RID: 18820 RVA: 0x001CCB28 File Offset: 0x001CAD28
		[CallerCount(0)]
		public unsafe virtual void DisableRumble()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RumbleHandler.NativeMethodInfoPtr_DisableRumble_Public_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004985 RID: 18821 RVA: 0x001CCB64 File Offset: 0x001CAD64
		[CallerCount(0)]
		public unsafe virtual bool IsRumbleEnabled()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RumbleHandler.NativeMethodInfoPtr_IsRumbleEnabled_Public_Abstract_Virtual_New_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004986 RID: 18822 RVA: 0x001CCBAC File Offset: 0x001CADAC
		[CallerCount(0)]
		public unsafe virtual void AddRumble(Rumble rumble)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(rumble);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RumbleHandler.NativeMethodInfoPtr_AddRumble_Public_Abstract_Virtual_New_Void_Rumble_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004987 RID: 18823 RVA: 0x00027369 File Offset: 0x00025569
		public RumbleHandler(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x04003130 RID: 12592
		private static readonly IntPtr NativeMethodInfoPtr_EnableRumble_Public_Abstract_Virtual_New_Void_0;

		// Token: 0x04003131 RID: 12593
		private static readonly IntPtr NativeMethodInfoPtr_DisableRumble_Public_Abstract_Virtual_New_Void_0;

		// Token: 0x04003132 RID: 12594
		private static readonly IntPtr NativeMethodInfoPtr_IsRumbleEnabled_Public_Abstract_Virtual_New_Boolean_0;

		// Token: 0x04003133 RID: 12595
		private static readonly IntPtr NativeMethodInfoPtr_AddRumble_Public_Abstract_Virtual_New_Void_Rumble_0;
	}
}
