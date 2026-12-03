using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

namespace Il2CppMonomiPark.SlimeRancher.Analytics.Event
{
	// Token: 0x02000DE1 RID: 3553
	public class IPlayerLocationAnalyticsEvent : Il2CppObjectBase
	{
		// Token: 0x06012358 RID: 74584 RVA: 0x00493604 File Offset: 0x00491804
		// Note: this type is marked as 'beforefieldinit'.
		static IPlayerLocationAnalyticsEvent()
		{
			Il2CppClassPointerStore<IPlayerLocationAnalyticsEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Analytics.Event", "IPlayerLocationAnalyticsEvent");
			IPlayerLocationAnalyticsEvent.NativeMethodInfoPtr_SetPlayerSceneGroupValue_Public_Abstract_Virtual_New_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IPlayerLocationAnalyticsEvent>.NativeClassPtr, 100699321);
			IPlayerLocationAnalyticsEvent.NativeMethodInfoPtr_SetPlayerZoneValue_Public_Abstract_Virtual_New_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IPlayerLocationAnalyticsEvent>.NativeClassPtr, 100699322);
		}

		// Token: 0x06012359 RID: 74585 RVA: 0x00493654 File Offset: 0x00491854
		[CallerCount(0)]
		public unsafe virtual void SetPlayerSceneGroupValue(string value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IPlayerLocationAnalyticsEvent.NativeMethodInfoPtr_SetPlayerSceneGroupValue_Public_Abstract_Virtual_New_Void_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601235A RID: 74586 RVA: 0x004936A4 File Offset: 0x004918A4
		[CallerCount(0)]
		public unsafe virtual void SetPlayerZoneValue(string value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IPlayerLocationAnalyticsEvent.NativeMethodInfoPtr_SetPlayerZoneValue_Public_Abstract_Virtual_New_Void_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601235B RID: 74587 RVA: 0x0009B37E File Offset: 0x0009957E
		public IPlayerLocationAnalyticsEvent(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x0400BD6C RID: 48492
		private static readonly IntPtr NativeMethodInfoPtr_SetPlayerSceneGroupValue_Public_Abstract_Virtual_New_Void_String_0;

		// Token: 0x0400BD6D RID: 48493
		private static readonly IntPtr NativeMethodInfoPtr_SetPlayerZoneValue_Public_Abstract_Virtual_New_Void_String_0;
	}
}
