using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace Il2CppMonomiPark.SlimeRancher.Analytics.Event
{
	// Token: 0x02000E06 RID: 3590
	public class SceneSessionStartAnalyticsEvent : Object
	{
		// Token: 0x06012500 RID: 75008 RVA: 0x00498E6C File Offset: 0x0049706C
		// Note: this type is marked as 'beforefieldinit'.
		static SceneSessionStartAnalyticsEvent()
		{
			Il2CppClassPointerStore<SceneSessionStartAnalyticsEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Analytics.Event", "SceneSessionStartAnalyticsEvent");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SceneSessionStartAnalyticsEvent>.NativeClassPtr);
			SceneSessionStartAnalyticsEvent.NativeFieldInfoPtr__sceneAnalyticsEventData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSessionStartAnalyticsEvent>.NativeClassPtr, "_sceneAnalyticsEventData");
			SceneSessionStartAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneSessionStartAnalyticsEvent>.NativeClassPtr, 100699538);
			SceneSessionStartAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_SceneAnalyticsEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneSessionStartAnalyticsEvent>.NativeClassPtr, 100699539);
			SceneSessionStartAnalyticsEvent.NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneSessionStartAnalyticsEvent>.NativeClassPtr, 100699540);
			SceneSessionStartAnalyticsEvent.NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneSessionStartAnalyticsEvent>.NativeClassPtr, 100699541);
		}

		// Token: 0x06012501 RID: 75009 RVA: 0x00498F00 File Offset: 0x00497100
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 367563, RefRangeEnd = 367564, XrefRangeStart = 367563, XrefRangeEnd = 367564, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SceneSessionStartAnalyticsEvent() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SceneSessionStartAnalyticsEvent>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneSessionStartAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06012502 RID: 75010 RVA: 0x00498F3C File Offset: 0x0049713C
		[CallerCount(445)]
		[CachedScanResults(RefRangeStart = 39416, RefRangeEnd = 39861, XrefRangeStart = 39416, XrefRangeEnd = 39861, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SceneSessionStartAnalyticsEvent(SceneAnalyticsEventData sceneAnalyticsEventData) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SceneSessionStartAnalyticsEvent>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(sceneAnalyticsEventData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneSessionStartAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_SceneAnalyticsEventData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06012503 RID: 75011 RVA: 0x00498F88 File Offset: 0x00497188
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 369550, XrefRangeEnd = 369552, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual string GetName()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneSessionStartAnalyticsEvent.NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06012504 RID: 75012 RVA: 0x00498FC0 File Offset: 0x004971C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Dictionary<string, Object> GetBody()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneSessionStartAnalyticsEvent.NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Dictionary<string, Object>>(intPtr3) : null;
		}

		// Token: 0x06012505 RID: 75013 RVA: 0x0009C1F1 File Offset: 0x0009A3F1
		public SceneSessionStartAnalyticsEvent(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17005E36 RID: 24118
		// (get) Token: 0x06012506 RID: 75014 RVA: 0x00499000 File Offset: 0x00497200
		// (set) Token: 0x06012507 RID: 75015 RVA: 0x0009C1FA File Offset: 0x0009A3FA
		public unsafe SceneAnalyticsEventData _sceneAnalyticsEventData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSessionStartAnalyticsEvent.NativeFieldInfoPtr__sceneAnalyticsEventData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SceneAnalyticsEventData>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSessionStartAnalyticsEvent.NativeFieldInfoPtr__sceneAnalyticsEventData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400BE5D RID: 48733
		private static readonly IntPtr NativeFieldInfoPtr__sceneAnalyticsEventData;

		// Token: 0x0400BE5E RID: 48734
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0400BE5F RID: 48735
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_SceneAnalyticsEventData_0;

		// Token: 0x0400BE60 RID: 48736
		private static readonly IntPtr NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0;

		// Token: 0x0400BE61 RID: 48737
		private static readonly IntPtr NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0;
	}
}
