using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace Il2CppMonomiPark.SlimeRancher.Analytics.Event
{
	// Token: 0x02000E05 RID: 3589
	public class SceneSessionEndAnalyticsEvent : Object
	{
		// Token: 0x060124F8 RID: 75000 RVA: 0x00498CA8 File Offset: 0x00496EA8
		// Note: this type is marked as 'beforefieldinit'.
		static SceneSessionEndAnalyticsEvent()
		{
			Il2CppClassPointerStore<SceneSessionEndAnalyticsEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Analytics.Event", "SceneSessionEndAnalyticsEvent");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SceneSessionEndAnalyticsEvent>.NativeClassPtr);
			SceneSessionEndAnalyticsEvent.NativeFieldInfoPtr__sceneAnalyticsEventData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSessionEndAnalyticsEvent>.NativeClassPtr, "_sceneAnalyticsEventData");
			SceneSessionEndAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneSessionEndAnalyticsEvent>.NativeClassPtr, 100699534);
			SceneSessionEndAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_SceneAnalyticsEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneSessionEndAnalyticsEvent>.NativeClassPtr, 100699535);
			SceneSessionEndAnalyticsEvent.NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneSessionEndAnalyticsEvent>.NativeClassPtr, 100699536);
			SceneSessionEndAnalyticsEvent.NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneSessionEndAnalyticsEvent>.NativeClassPtr, 100699537);
		}

		// Token: 0x060124F9 RID: 75001 RVA: 0x00498D3C File Offset: 0x00496F3C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 367563, RefRangeEnd = 367564, XrefRangeStart = 367563, XrefRangeEnd = 367564, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SceneSessionEndAnalyticsEvent() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SceneSessionEndAnalyticsEvent>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneSessionEndAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060124FA RID: 75002 RVA: 0x00498D78 File Offset: 0x00496F78
		[CallerCount(445)]
		[CachedScanResults(RefRangeStart = 39416, RefRangeEnd = 39861, XrefRangeStart = 39416, XrefRangeEnd = 39861, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SceneSessionEndAnalyticsEvent(SceneAnalyticsEventData sceneAnalyticsEventData) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SceneSessionEndAnalyticsEvent>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(sceneAnalyticsEventData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneSessionEndAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_SceneAnalyticsEventData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060124FB RID: 75003 RVA: 0x00498DC4 File Offset: 0x00496FC4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 369548, XrefRangeEnd = 369550, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual string GetName()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneSessionEndAnalyticsEvent.NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060124FC RID: 75004 RVA: 0x00498DFC File Offset: 0x00496FFC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Dictionary<string, Object> GetBody()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneSessionEndAnalyticsEvent.NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Dictionary<string, Object>>(intPtr3) : null;
		}

		// Token: 0x060124FD RID: 75005 RVA: 0x0009C1C9 File Offset: 0x0009A3C9
		public SceneSessionEndAnalyticsEvent(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17005E35 RID: 24117
		// (get) Token: 0x060124FE RID: 75006 RVA: 0x00498E3C File Offset: 0x0049703C
		// (set) Token: 0x060124FF RID: 75007 RVA: 0x0009C1D2 File Offset: 0x0009A3D2
		public unsafe SceneAnalyticsEventData _sceneAnalyticsEventData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSessionEndAnalyticsEvent.NativeFieldInfoPtr__sceneAnalyticsEventData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SceneAnalyticsEventData>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSessionEndAnalyticsEvent.NativeFieldInfoPtr__sceneAnalyticsEventData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400BE58 RID: 48728
		private static readonly IntPtr NativeFieldInfoPtr__sceneAnalyticsEventData;

		// Token: 0x0400BE59 RID: 48729
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0400BE5A RID: 48730
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_SceneAnalyticsEventData_0;

		// Token: 0x0400BE5B RID: 48731
		private static readonly IntPtr NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0;

		// Token: 0x0400BE5C RID: 48732
		private static readonly IntPtr NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0;
	}
}
