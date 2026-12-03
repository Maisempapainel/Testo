using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace Il2CppMonomiPark.SlimeRancher.Analytics.Event
{
	// Token: 0x02000E13 RID: 3603
	public class WeatherAnalyticsEventData : Object
	{
		// Token: 0x060125BE RID: 75198 RVA: 0x0049B3A0 File Offset: 0x004995A0
		// Note: this type is marked as 'beforefieldinit'.
		static WeatherAnalyticsEventData()
		{
			Il2CppClassPointerStore<WeatherAnalyticsEventData>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Analytics.Event", "WeatherAnalyticsEventData");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WeatherAnalyticsEventData>.NativeClassPtr);
			WeatherAnalyticsEventData.NativeFieldInfoPtr__current_weather = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WeatherAnalyticsEventData>.NativeClassPtr, "_current_weather");
			WeatherAnalyticsEventData.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WeatherAnalyticsEventData>.NativeClassPtr, 100699618);
			WeatherAnalyticsEventData.NativeMethodInfoPtr__ctor_Protected_Void_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WeatherAnalyticsEventData>.NativeClassPtr, 100699619);
			WeatherAnalyticsEventData.NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WeatherAnalyticsEventData>.NativeClassPtr, 100699620);
			WeatherAnalyticsEventData.NativeMethodInfoPtr_SetCurrentWeathersValue_Public_Virtual_Final_New_Void_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WeatherAnalyticsEventData>.NativeClassPtr, 100699621);
			WeatherAnalyticsEventData.NativeMethodInfoPtr_CreateTestData_Public_Static_WeatherAnalyticsEventData_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WeatherAnalyticsEventData>.NativeClassPtr, 100699622);
		}

		// Token: 0x060125BF RID: 75199 RVA: 0x0049B448 File Offset: 0x00499648
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 370827, RefRangeEnd = 370829, XrefRangeStart = 370791, XrefRangeEnd = 370827, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe WeatherAnalyticsEventData() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WeatherAnalyticsEventData>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WeatherAnalyticsEventData.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060125C0 RID: 75200 RVA: 0x0049B484 File Offset: 0x00499684
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 370829, XrefRangeEnd = 370840, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe WeatherAnalyticsEventData(Il2CppStringArray weathers) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WeatherAnalyticsEventData>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(weathers);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WeatherAnalyticsEventData.NativeMethodInfoPtr__ctor_Protected_Void_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060125C1 RID: 75201 RVA: 0x0049B4D0 File Offset: 0x004996D0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 370850, RefRangeEnd = 370851, XrefRangeStart = 370840, XrefRangeEnd = 370850, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Dictionary<string, Object> GetBody()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WeatherAnalyticsEventData.NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Dictionary<string, Object>>(intPtr3) : null;
		}

		// Token: 0x060125C2 RID: 75202 RVA: 0x0049B510 File Offset: 0x00499710
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 370858, RefRangeEnd = 370861, XrefRangeStart = 370851, XrefRangeEnd = 370858, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void SetCurrentWeathersValue(Il2CppStringArray values)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(values);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WeatherAnalyticsEventData.NativeMethodInfoPtr_SetCurrentWeathersValue_Public_Virtual_Final_New_Void_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060125C3 RID: 75203 RVA: 0x0049B554 File Offset: 0x00499754
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 370861, XrefRangeEnd = 370875, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static WeatherAnalyticsEventData CreateTestData(Il2CppStringArray weathers)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(weathers);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WeatherAnalyticsEventData.NativeMethodInfoPtr_CreateTestData_Public_Static_WeatherAnalyticsEventData_Il2CppStringArray_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<WeatherAnalyticsEventData>(intPtr3) : null;
		}

		// Token: 0x060125C4 RID: 75204 RVA: 0x0009C933 File Offset: 0x0009AB33
		public WeatherAnalyticsEventData(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17005E6F RID: 24175
		// (get) Token: 0x060125C5 RID: 75205 RVA: 0x0049B598 File Offset: 0x00499798
		// (set) Token: 0x060125C6 RID: 75206 RVA: 0x0009C93C File Offset: 0x0009AB3C
		public unsafe AnalyticsEventField<string> _current_weather
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WeatherAnalyticsEventData.NativeFieldInfoPtr__current_weather);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WeatherAnalyticsEventData.NativeFieldInfoPtr__current_weather), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400BEC8 RID: 48840
		private static readonly IntPtr NativeFieldInfoPtr__current_weather;

		// Token: 0x0400BEC9 RID: 48841
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0400BECA RID: 48842
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_Il2CppStringArray_0;

		// Token: 0x0400BECB RID: 48843
		private static readonly IntPtr NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0;

		// Token: 0x0400BECC RID: 48844
		private static readonly IntPtr NativeMethodInfoPtr_SetCurrentWeathersValue_Public_Virtual_Final_New_Void_Il2CppStringArray_0;

		// Token: 0x0400BECD RID: 48845
		private static readonly IntPtr NativeMethodInfoPtr_CreateTestData_Public_Static_WeatherAnalyticsEventData_Il2CppStringArray_0;
	}
}
