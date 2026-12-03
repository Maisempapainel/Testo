using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace Il2CppMonomiPark.SlimeRancher.Analytics.Event
{
	// Token: 0x02000E09 RID: 3593
	public class SessionMetadataAnalyticsEvent : Object
	{
		// Token: 0x0601252E RID: 75054 RVA: 0x00499628 File Offset: 0x00497828
		// Note: this type is marked as 'beforefieldinit'.
		static SessionMetadataAnalyticsEvent()
		{
			Il2CppClassPointerStore<SessionMetadataAnalyticsEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Analytics.Event", "SessionMetadataAnalyticsEvent");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SessionMetadataAnalyticsEvent>.NativeClassPtr);
			SessionMetadataAnalyticsEvent.NativeFieldInfoPtr__platform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SessionMetadataAnalyticsEvent>.NativeClassPtr, "_platform");
			SessionMetadataAnalyticsEvent.NativeFieldInfoPtr__sdkVer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SessionMetadataAnalyticsEvent>.NativeClassPtr, "_sdkVer");
			SessionMetadataAnalyticsEvent.NativeFieldInfoPtr__appId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SessionMetadataAnalyticsEvent>.NativeClassPtr, "_appId");
			SessionMetadataAnalyticsEvent.NativeFieldInfoPtr__appVer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SessionMetadataAnalyticsEvent>.NativeClassPtr, "_appVer");
			SessionMetadataAnalyticsEvent.NativeFieldInfoPtr__appBuildId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SessionMetadataAnalyticsEvent>.NativeClassPtr, "_appBuildId");
			SessionMetadataAnalyticsEvent.NativeFieldInfoPtr__playfabUserId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SessionMetadataAnalyticsEvent>.NativeClassPtr, "_playfabUserId");
			SessionMetadataAnalyticsEvent.NativeFieldInfoPtr__unityUserId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SessionMetadataAnalyticsEvent>.NativeClassPtr, "_unityUserId");
			SessionMetadataAnalyticsEvent.NativeFieldInfoPtr__unitySessionId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SessionMetadataAnalyticsEvent>.NativeClassPtr, "_unitySessionId");
			SessionMetadataAnalyticsEvent.NativeFieldInfoPtr__sr2AnalyticsId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SessionMetadataAnalyticsEvent>.NativeClassPtr, "_sr2AnalyticsId");
			SessionMetadataAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_String_String_String_String_String_String_String_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SessionMetadataAnalyticsEvent>.NativeClassPtr, 100699548);
			SessionMetadataAnalyticsEvent.NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SessionMetadataAnalyticsEvent>.NativeClassPtr, 100699549);
			SessionMetadataAnalyticsEvent.NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SessionMetadataAnalyticsEvent>.NativeClassPtr, 100699550);
		}

		// Token: 0x0601252F RID: 75055 RVA: 0x00499748 File Offset: 0x00497948
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 369839, RefRangeEnd = 369840, XrefRangeStart = 369762, XrefRangeEnd = 369839, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SessionMetadataAnalyticsEvent(string platform, string sdkVer, string appId, string appVer, string playfabUserId, string unityUserId, string unitySessionId, string appBuildId, string sr2AnalyticsId) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SessionMetadataAnalyticsEvent>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(platform);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(sdkVer);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(appId);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(appVer);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(playfabUserId);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(unityUserId);
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(unitySessionId);
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(appBuildId);
			ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(sr2AnalyticsId);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SessionMetadataAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_String_String_String_String_String_String_String_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06012530 RID: 75056 RVA: 0x0049982C File Offset: 0x00497A2C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 369840, XrefRangeEnd = 369842, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual string GetName()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SessionMetadataAnalyticsEvent.NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06012531 RID: 75057 RVA: 0x00499864 File Offset: 0x00497A64
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 369842, XrefRangeEnd = 369884, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Dictionary<string, Object> GetBody()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SessionMetadataAnalyticsEvent.NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Dictionary<string, Object>>(intPtr3) : null;
		}

		// Token: 0x06012532 RID: 75058 RVA: 0x0009C3DD File Offset: 0x0009A5DD
		public SessionMetadataAnalyticsEvent(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17005E45 RID: 24133
		// (get) Token: 0x06012533 RID: 75059 RVA: 0x004998A4 File Offset: 0x00497AA4
		// (set) Token: 0x06012534 RID: 75060 RVA: 0x0009C3E6 File Offset: 0x0009A5E6
		public unsafe AnalyticsEventField<string> _platform
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SessionMetadataAnalyticsEvent.NativeFieldInfoPtr__platform);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SessionMetadataAnalyticsEvent.NativeFieldInfoPtr__platform), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005E46 RID: 24134
		// (get) Token: 0x06012535 RID: 75061 RVA: 0x004998D4 File Offset: 0x00497AD4
		// (set) Token: 0x06012536 RID: 75062 RVA: 0x0009C405 File Offset: 0x0009A605
		public unsafe AnalyticsEventField<string> _sdkVer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SessionMetadataAnalyticsEvent.NativeFieldInfoPtr__sdkVer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SessionMetadataAnalyticsEvent.NativeFieldInfoPtr__sdkVer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005E47 RID: 24135
		// (get) Token: 0x06012537 RID: 75063 RVA: 0x00499904 File Offset: 0x00497B04
		// (set) Token: 0x06012538 RID: 75064 RVA: 0x0009C424 File Offset: 0x0009A624
		public unsafe AnalyticsEventField<string> _appId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SessionMetadataAnalyticsEvent.NativeFieldInfoPtr__appId);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SessionMetadataAnalyticsEvent.NativeFieldInfoPtr__appId), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005E48 RID: 24136
		// (get) Token: 0x06012539 RID: 75065 RVA: 0x00499934 File Offset: 0x00497B34
		// (set) Token: 0x0601253A RID: 75066 RVA: 0x0009C443 File Offset: 0x0009A643
		public unsafe AnalyticsEventField<string> _appVer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SessionMetadataAnalyticsEvent.NativeFieldInfoPtr__appVer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SessionMetadataAnalyticsEvent.NativeFieldInfoPtr__appVer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005E49 RID: 24137
		// (get) Token: 0x0601253B RID: 75067 RVA: 0x00499964 File Offset: 0x00497B64
		// (set) Token: 0x0601253C RID: 75068 RVA: 0x0009C462 File Offset: 0x0009A662
		public unsafe AnalyticsEventField<string> _appBuildId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SessionMetadataAnalyticsEvent.NativeFieldInfoPtr__appBuildId);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SessionMetadataAnalyticsEvent.NativeFieldInfoPtr__appBuildId), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005E4A RID: 24138
		// (get) Token: 0x0601253D RID: 75069 RVA: 0x00499994 File Offset: 0x00497B94
		// (set) Token: 0x0601253E RID: 75070 RVA: 0x0009C481 File Offset: 0x0009A681
		public unsafe AnalyticsEventField<string> _playfabUserId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SessionMetadataAnalyticsEvent.NativeFieldInfoPtr__playfabUserId);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SessionMetadataAnalyticsEvent.NativeFieldInfoPtr__playfabUserId), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005E4B RID: 24139
		// (get) Token: 0x0601253F RID: 75071 RVA: 0x004999C4 File Offset: 0x00497BC4
		// (set) Token: 0x06012540 RID: 75072 RVA: 0x0009C4A0 File Offset: 0x0009A6A0
		public unsafe AnalyticsEventField<string> _unityUserId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SessionMetadataAnalyticsEvent.NativeFieldInfoPtr__unityUserId);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SessionMetadataAnalyticsEvent.NativeFieldInfoPtr__unityUserId), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005E4C RID: 24140
		// (get) Token: 0x06012541 RID: 75073 RVA: 0x004999F4 File Offset: 0x00497BF4
		// (set) Token: 0x06012542 RID: 75074 RVA: 0x0009C4BF File Offset: 0x0009A6BF
		public unsafe AnalyticsEventField<string> _unitySessionId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SessionMetadataAnalyticsEvent.NativeFieldInfoPtr__unitySessionId);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SessionMetadataAnalyticsEvent.NativeFieldInfoPtr__unitySessionId), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005E4D RID: 24141
		// (get) Token: 0x06012543 RID: 75075 RVA: 0x00499A24 File Offset: 0x00497C24
		// (set) Token: 0x06012544 RID: 75076 RVA: 0x0009C4DE File Offset: 0x0009A6DE
		public unsafe AnalyticsEventField<string> _sr2AnalyticsId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SessionMetadataAnalyticsEvent.NativeFieldInfoPtr__sr2AnalyticsId);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SessionMetadataAnalyticsEvent.NativeFieldInfoPtr__sr2AnalyticsId), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400BE76 RID: 48758
		private static readonly IntPtr NativeFieldInfoPtr__platform;

		// Token: 0x0400BE77 RID: 48759
		private static readonly IntPtr NativeFieldInfoPtr__sdkVer;

		// Token: 0x0400BE78 RID: 48760
		private static readonly IntPtr NativeFieldInfoPtr__appId;

		// Token: 0x0400BE79 RID: 48761
		private static readonly IntPtr NativeFieldInfoPtr__appVer;

		// Token: 0x0400BE7A RID: 48762
		private static readonly IntPtr NativeFieldInfoPtr__appBuildId;

		// Token: 0x0400BE7B RID: 48763
		private static readonly IntPtr NativeFieldInfoPtr__playfabUserId;

		// Token: 0x0400BE7C RID: 48764
		private static readonly IntPtr NativeFieldInfoPtr__unityUserId;

		// Token: 0x0400BE7D RID: 48765
		private static readonly IntPtr NativeFieldInfoPtr__unitySessionId;

		// Token: 0x0400BE7E RID: 48766
		private static readonly IntPtr NativeFieldInfoPtr__sr2AnalyticsId;

		// Token: 0x0400BE7F RID: 48767
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_String_String_String_String_String_String_String_String_0;

		// Token: 0x0400BE80 RID: 48768
		private static readonly IntPtr NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0;

		// Token: 0x0400BE81 RID: 48769
		private static readonly IntPtr NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0;
	}
}
