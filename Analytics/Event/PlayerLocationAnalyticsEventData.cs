using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace Il2CppMonomiPark.SlimeRancher.Analytics.Event
{
	// Token: 0x02000DF1 RID: 3569
	public class PlayerLocationAnalyticsEventData : Object
	{
		// Token: 0x060123EA RID: 74730 RVA: 0x00495468 File Offset: 0x00493668
		// Note: this type is marked as 'beforefieldinit'.
		static PlayerLocationAnalyticsEventData()
		{
			Il2CppClassPointerStore<PlayerLocationAnalyticsEventData>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Analytics.Event", "PlayerLocationAnalyticsEventData");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PlayerLocationAnalyticsEventData>.NativeClassPtr);
			PlayerLocationAnalyticsEventData.NativeFieldInfoPtr__playerSceneGroup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerLocationAnalyticsEventData>.NativeClassPtr, "_playerSceneGroup");
			PlayerLocationAnalyticsEventData.NativeFieldInfoPtr__playerZone = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerLocationAnalyticsEventData>.NativeClassPtr, "_playerZone");
			PlayerLocationAnalyticsEventData.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerLocationAnalyticsEventData>.NativeClassPtr, 100699398);
			PlayerLocationAnalyticsEventData.NativeMethodInfoPtr__ctor_Public_Void_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerLocationAnalyticsEventData>.NativeClassPtr, 100699399);
			PlayerLocationAnalyticsEventData.NativeMethodInfoPtr_SetPlayerSceneGroupValue_Public_Virtual_Final_New_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerLocationAnalyticsEventData>.NativeClassPtr, 100699400);
			PlayerLocationAnalyticsEventData.NativeMethodInfoPtr_SetPlayerZoneValue_Public_Virtual_Final_New_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerLocationAnalyticsEventData>.NativeClassPtr, 100699401);
			PlayerLocationAnalyticsEventData.NativeMethodInfoPtr_GetBody_Public_Dictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerLocationAnalyticsEventData>.NativeClassPtr, 100699402);
		}

		// Token: 0x060123EB RID: 74731 RVA: 0x00495524 File Offset: 0x00493724
		[CallerCount(26)]
		[CachedScanResults(RefRangeStart = 367368, RefRangeEnd = 367394, XrefRangeStart = 367322, XrefRangeEnd = 367368, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PlayerLocationAnalyticsEventData() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PlayerLocationAnalyticsEventData>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerLocationAnalyticsEventData.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060123EC RID: 74732 RVA: 0x00495560 File Offset: 0x00493760
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 367394, XrefRangeEnd = 367415, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PlayerLocationAnalyticsEventData(string playerSceneGroup, string playerZone) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PlayerLocationAnalyticsEventData>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(playerSceneGroup);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(playerZone);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerLocationAnalyticsEventData.NativeMethodInfoPtr__ctor_Public_Void_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060123ED RID: 74733 RVA: 0x004955C0 File Offset: 0x004937C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 367415, XrefRangeEnd = 367418, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void SetPlayerSceneGroupValue(string value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerLocationAnalyticsEventData.NativeMethodInfoPtr_SetPlayerSceneGroupValue_Public_Virtual_Final_New_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060123EE RID: 74734 RVA: 0x00495604 File Offset: 0x00493804
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 367418, XrefRangeEnd = 367421, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void SetPlayerZoneValue(string value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerLocationAnalyticsEventData.NativeMethodInfoPtr_SetPlayerZoneValue_Public_Virtual_Final_New_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060123EF RID: 74735 RVA: 0x00495648 File Offset: 0x00493848
		[CallerCount(26)]
		[CachedScanResults(RefRangeStart = 367435, RefRangeEnd = 367461, XrefRangeStart = 367421, XrefRangeEnd = 367435, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Dictionary<string, Object> GetBody()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerLocationAnalyticsEventData.NativeMethodInfoPtr_GetBody_Public_Dictionary_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Dictionary<string, Object>>(intPtr3) : null;
		}

		// Token: 0x060123F0 RID: 74736 RVA: 0x0009B800 File Offset: 0x00099A00
		public PlayerLocationAnalyticsEventData(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17005DEA RID: 24042
		// (get) Token: 0x060123F1 RID: 74737 RVA: 0x00495688 File Offset: 0x00493888
		// (set) Token: 0x060123F2 RID: 74738 RVA: 0x0009B809 File Offset: 0x00099A09
		public unsafe AnalyticsEventField<string> _playerSceneGroup
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerLocationAnalyticsEventData.NativeFieldInfoPtr__playerSceneGroup);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerLocationAnalyticsEventData.NativeFieldInfoPtr__playerSceneGroup), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005DEB RID: 24043
		// (get) Token: 0x060123F3 RID: 74739 RVA: 0x004956B8 File Offset: 0x004938B8
		// (set) Token: 0x060123F4 RID: 74740 RVA: 0x0009B828 File Offset: 0x00099A28
		public unsafe AnalyticsEventField<string> _playerZone
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerLocationAnalyticsEventData.NativeFieldInfoPtr__playerZone);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerLocationAnalyticsEventData.NativeFieldInfoPtr__playerZone), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400BDBD RID: 48573
		private static readonly IntPtr NativeFieldInfoPtr__playerSceneGroup;

		// Token: 0x0400BDBE RID: 48574
		private static readonly IntPtr NativeFieldInfoPtr__playerZone;

		// Token: 0x0400BDBF RID: 48575
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0400BDC0 RID: 48576
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_String_0;

		// Token: 0x0400BDC1 RID: 48577
		private static readonly IntPtr NativeMethodInfoPtr_SetPlayerSceneGroupValue_Public_Virtual_Final_New_Void_String_0;

		// Token: 0x0400BDC2 RID: 48578
		private static readonly IntPtr NativeMethodInfoPtr_SetPlayerZoneValue_Public_Virtual_Final_New_Void_String_0;

		// Token: 0x0400BDC3 RID: 48579
		private static readonly IntPtr NativeMethodInfoPtr_GetBody_Public_Dictionary_2_String_Object_0;
	}
}
