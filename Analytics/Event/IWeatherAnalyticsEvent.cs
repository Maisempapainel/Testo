using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace Il2CppMonomiPark.SlimeRancher.Analytics.Event
{
	// Token: 0x02000DE2 RID: 3554
	public class IWeatherAnalyticsEvent : Il2CppObjectBase
	{
		// Token: 0x0601235C RID: 74588 RVA: 0x004936F4 File Offset: 0x004918F4
		// Note: this type is marked as 'beforefieldinit'.
		static IWeatherAnalyticsEvent()
		{
			Il2CppClassPointerStore<IWeatherAnalyticsEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Analytics.Event", "IWeatherAnalyticsEvent");
			IWeatherAnalyticsEvent.NativeMethodInfoPtr_SetCurrentWeathersValue_Public_Abstract_Virtual_New_Void_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IWeatherAnalyticsEvent>.NativeClassPtr, 100699323);
			IWeatherAnalyticsEvent.NativeMethodInfoPtr_GetBody_Public_Abstract_Virtual_New_Dictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IWeatherAnalyticsEvent>.NativeClassPtr, 100699324);
		}

		// Token: 0x0601235D RID: 74589 RVA: 0x00493744 File Offset: 0x00491944
		[CallerCount(0)]
		public unsafe virtual void SetCurrentWeathersValue(Il2CppStringArray values)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(values);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IWeatherAnalyticsEvent.NativeMethodInfoPtr_SetCurrentWeathersValue_Public_Abstract_Virtual_New_Void_Il2CppStringArray_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601235E RID: 74590 RVA: 0x00493794 File Offset: 0x00491994
		[CallerCount(0)]
		public unsafe virtual Dictionary<string, Object> GetBody()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IWeatherAnalyticsEvent.NativeMethodInfoPtr_GetBody_Public_Abstract_Virtual_New_Dictionary_2_String_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Dictionary<string, Object>>(intPtr3) : null;
		}

		// Token: 0x0601235F RID: 74591 RVA: 0x0009B387 File Offset: 0x00099587
		public IWeatherAnalyticsEvent(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x0400BD6E RID: 48494
		private static readonly IntPtr NativeMethodInfoPtr_SetCurrentWeathersValue_Public_Abstract_Virtual_New_Void_Il2CppStringArray_0;

		// Token: 0x0400BD6F RID: 48495
		private static readonly IntPtr NativeMethodInfoPtr_GetBody_Public_Abstract_Virtual_New_Dictionary_2_String_Object_0;
	}
}
