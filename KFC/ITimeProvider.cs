using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

namespace Il2CppMonomiPark.KFC
{
	// Token: 0x02000330 RID: 816
	public class ITimeProvider : Il2CppObjectBase
	{
		// Token: 0x06004749 RID: 18249 RVA: 0x001C4F8C File Offset: 0x001C318C
		// Note: this type is marked as 'beforefieldinit'.
		static ITimeProvider()
		{
			Il2CppClassPointerStore<ITimeProvider>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.KFC", "ITimeProvider");
			ITimeProvider.NativeMethodInfoPtr_get_CurrentTime_Public_Abstract_Virtual_New_get_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ITimeProvider>.NativeClassPtr, 100673413);
			ITimeProvider.NativeMethodInfoPtr_get_DeltaTime_Public_Abstract_Virtual_New_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ITimeProvider>.NativeClassPtr, 100673414);
			ITimeProvider.NativeMethodInfoPtr_get_FixedDeltaTime_Public_Abstract_Virtual_New_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ITimeProvider>.NativeClassPtr, 100673415);
		}

		// Token: 0x17001686 RID: 5766
		// (get) Token: 0x0600474A RID: 18250 RVA: 0x001C4FF0 File Offset: 0x001C31F0
		public unsafe virtual double CurrentTime
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ITimeProvider.NativeMethodInfoPtr_get_CurrentTime_Public_Abstract_Virtual_New_get_Double_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17001687 RID: 5767
		// (get) Token: 0x0600474B RID: 18251 RVA: 0x001C5038 File Offset: 0x001C3238
		public unsafe virtual float DeltaTime
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ITimeProvider.NativeMethodInfoPtr_get_DeltaTime_Public_Abstract_Virtual_New_get_Single_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17001688 RID: 5768
		// (get) Token: 0x0600474C RID: 18252 RVA: 0x001C5080 File Offset: 0x001C3280
		public unsafe virtual float FixedDeltaTime
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ITimeProvider.NativeMethodInfoPtr_get_FixedDeltaTime_Public_Abstract_Virtual_New_get_Single_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600474D RID: 18253 RVA: 0x000262EB File Offset: 0x000244EB
		public ITimeProvider(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x04002FAA RID: 12202
		private static readonly IntPtr NativeMethodInfoPtr_get_CurrentTime_Public_Abstract_Virtual_New_get_Double_0;

		// Token: 0x04002FAB RID: 12203
		private static readonly IntPtr NativeMethodInfoPtr_get_DeltaTime_Public_Abstract_Virtual_New_get_Single_0;

		// Token: 0x04002FAC RID: 12204
		private static readonly IntPtr NativeMethodInfoPtr_get_FixedDeltaTime_Public_Abstract_Virtual_New_get_Single_0;
	}
}
