using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace Il2CppMonomiPark.SlimeRancher.Analytics
{
	// Token: 0x02000DC3 RID: 3523
	public class IAnalyticsEvent : Il2CppObjectBase
	{
		// Token: 0x060121B1 RID: 74161 RVA: 0x0048DC78 File Offset: 0x0048BE78
		// Note: this type is marked as 'beforefieldinit'.
		static IAnalyticsEvent()
		{
			Il2CppClassPointerStore<IAnalyticsEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Analytics", "IAnalyticsEvent");
			IAnalyticsEvent.NativeMethodInfoPtr_GetName_Public_Abstract_Virtual_New_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IAnalyticsEvent>.NativeClassPtr, 100699065);
			IAnalyticsEvent.NativeMethodInfoPtr_GetBody_Public_Abstract_Virtual_New_Dictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IAnalyticsEvent>.NativeClassPtr, 100699066);
		}

		// Token: 0x060121B2 RID: 74162 RVA: 0x0048DCC8 File Offset: 0x0048BEC8
		[CallerCount(0)]
		public unsafe virtual string GetName()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IAnalyticsEvent.NativeMethodInfoPtr_GetName_Public_Abstract_Virtual_New_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060121B3 RID: 74163 RVA: 0x0048DD0C File Offset: 0x0048BF0C
		[CallerCount(0)]
		public unsafe virtual Dictionary<string, Object> GetBody()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IAnalyticsEvent.NativeMethodInfoPtr_GetBody_Public_Abstract_Virtual_New_Dictionary_2_String_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Dictionary<string, Object>>(intPtr3) : null;
		}

		// Token: 0x060121B4 RID: 74164 RVA: 0x0009A4F3 File Offset: 0x000986F3
		public IAnalyticsEvent(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x0400BC6E RID: 48238
		private static readonly IntPtr NativeMethodInfoPtr_GetName_Public_Abstract_Virtual_New_String_0;

		// Token: 0x0400BC6F RID: 48239
		private static readonly IntPtr NativeMethodInfoPtr_GetBody_Public_Abstract_Virtual_New_Dictionary_2_String_Object_0;
	}
}
