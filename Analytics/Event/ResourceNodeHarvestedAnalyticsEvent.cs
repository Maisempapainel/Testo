using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.Analytics.Event
{
	// Token: 0x02000E03 RID: 3587
	public class ResourceNodeHarvestedAnalyticsEvent : Il2CppSystem.Object
	{
		// Token: 0x060124DB RID: 74971 RVA: 0x004986F0 File Offset: 0x004968F0
		// Note: this type is marked as 'beforefieldinit'.
		static ResourceNodeHarvestedAnalyticsEvent()
		{
			Il2CppClassPointerStore<ResourceNodeHarvestedAnalyticsEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Analytics.Event", "ResourceNodeHarvestedAnalyticsEvent");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ResourceNodeHarvestedAnalyticsEvent>.NativeClassPtr);
			ResourceNodeHarvestedAnalyticsEvent.NativeFieldInfoPtr__nodeId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceNodeHarvestedAnalyticsEvent>.NativeClassPtr, "_nodeId");
			ResourceNodeHarvestedAnalyticsEvent.NativeFieldInfoPtr__resourceName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceNodeHarvestedAnalyticsEvent>.NativeClassPtr, "_resourceName");
			ResourceNodeHarvestedAnalyticsEvent.NativeFieldInfoPtr__nodePosition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceNodeHarvestedAnalyticsEvent>.NativeClassPtr, "_nodePosition");
			ResourceNodeHarvestedAnalyticsEvent.NativeFieldInfoPtr__sceneAnalyticsEventData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceNodeHarvestedAnalyticsEvent>.NativeClassPtr, "_sceneAnalyticsEventData");
			ResourceNodeHarvestedAnalyticsEvent.NativeFieldInfoPtr__playerLocationAnalyticsEventData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceNodeHarvestedAnalyticsEvent>.NativeClassPtr, "_playerLocationAnalyticsEventData");
			ResourceNodeHarvestedAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_String_String_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceNodeHarvestedAnalyticsEvent>.NativeClassPtr, 100699523);
			ResourceNodeHarvestedAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_String_String_Vector3_SceneAnalyticsEventData_PlayerLocationAnalyticsEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceNodeHarvestedAnalyticsEvent>.NativeClassPtr, 100699524);
			ResourceNodeHarvestedAnalyticsEvent.NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceNodeHarvestedAnalyticsEvent>.NativeClassPtr, 100699525);
			ResourceNodeHarvestedAnalyticsEvent.NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceNodeHarvestedAnalyticsEvent>.NativeClassPtr, 100699526);
		}

		// Token: 0x060124DC RID: 74972 RVA: 0x004987D4 File Offset: 0x004969D4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 369238, RefRangeEnd = 369239, XrefRangeStart = 369201, XrefRangeEnd = 369238, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ResourceNodeHarvestedAnalyticsEvent(string nodeId, string resourceName, Vector3 nodePosition) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ResourceNodeHarvestedAnalyticsEvent>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(nodeId);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(resourceName);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref nodePosition;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceNodeHarvestedAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_String_String_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060124DD RID: 74973 RVA: 0x00498840 File Offset: 0x00496A40
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 369239, XrefRangeEnd = 369271, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ResourceNodeHarvestedAnalyticsEvent(string nodeId, string resourceName, Vector3 nodePosition, SceneAnalyticsEventData sceneAnalyticsEventData, PlayerLocationAnalyticsEventData playerLocationAnalyticsEventData) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ResourceNodeHarvestedAnalyticsEvent>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(nodeId);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(resourceName);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref nodePosition;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sceneAnalyticsEventData);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(playerLocationAnalyticsEventData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceNodeHarvestedAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_String_String_Vector3_SceneAnalyticsEventData_PlayerLocationAnalyticsEventData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060124DE RID: 74974 RVA: 0x004988D4 File Offset: 0x00496AD4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 369271, XrefRangeEnd = 369273, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual string GetName()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceNodeHarvestedAnalyticsEvent.NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060124DF RID: 74975 RVA: 0x0049890C File Offset: 0x00496B0C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 369273, XrefRangeEnd = 369330, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Dictionary<string, Il2CppSystem.Object> GetBody()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceNodeHarvestedAnalyticsEvent.NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Dictionary<string, Il2CppSystem.Object>>(intPtr3) : null;
		}

		// Token: 0x060124E0 RID: 74976 RVA: 0x0009C0A0 File Offset: 0x0009A2A0
		public ResourceNodeHarvestedAnalyticsEvent(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17005E2C RID: 24108
		// (get) Token: 0x060124E1 RID: 74977 RVA: 0x0049894C File Offset: 0x00496B4C
		// (set) Token: 0x060124E2 RID: 74978 RVA: 0x0009C0A9 File Offset: 0x0009A2A9
		public unsafe AnalyticsEventField<string> _nodeId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceNodeHarvestedAnalyticsEvent.NativeFieldInfoPtr__nodeId);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceNodeHarvestedAnalyticsEvent.NativeFieldInfoPtr__nodeId), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005E2D RID: 24109
		// (get) Token: 0x060124E3 RID: 74979 RVA: 0x0049897C File Offset: 0x00496B7C
		// (set) Token: 0x060124E4 RID: 74980 RVA: 0x0009C0C8 File Offset: 0x0009A2C8
		public unsafe AnalyticsEventField<string> _resourceName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceNodeHarvestedAnalyticsEvent.NativeFieldInfoPtr__resourceName);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceNodeHarvestedAnalyticsEvent.NativeFieldInfoPtr__resourceName), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005E2E RID: 24110
		// (get) Token: 0x060124E5 RID: 74981 RVA: 0x004989AC File Offset: 0x00496BAC
		// (set) Token: 0x060124E6 RID: 74982 RVA: 0x0009C0E7 File Offset: 0x0009A2E7
		public unsafe AnalyticsEventField<string> _nodePosition
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceNodeHarvestedAnalyticsEvent.NativeFieldInfoPtr__nodePosition);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceNodeHarvestedAnalyticsEvent.NativeFieldInfoPtr__nodePosition), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005E2F RID: 24111
		// (get) Token: 0x060124E7 RID: 74983 RVA: 0x004989DC File Offset: 0x00496BDC
		// (set) Token: 0x060124E8 RID: 74984 RVA: 0x0009C106 File Offset: 0x0009A306
		public unsafe SceneAnalyticsEventData _sceneAnalyticsEventData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceNodeHarvestedAnalyticsEvent.NativeFieldInfoPtr__sceneAnalyticsEventData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SceneAnalyticsEventData>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceNodeHarvestedAnalyticsEvent.NativeFieldInfoPtr__sceneAnalyticsEventData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005E30 RID: 24112
		// (get) Token: 0x060124E9 RID: 74985 RVA: 0x00498A0C File Offset: 0x00496C0C
		// (set) Token: 0x060124EA RID: 74986 RVA: 0x0009C125 File Offset: 0x0009A325
		public unsafe PlayerLocationAnalyticsEventData _playerLocationAnalyticsEventData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceNodeHarvestedAnalyticsEvent.NativeFieldInfoPtr__playerLocationAnalyticsEventData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PlayerLocationAnalyticsEventData>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceNodeHarvestedAnalyticsEvent.NativeFieldInfoPtr__playerLocationAnalyticsEventData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400BE48 RID: 48712
		private static readonly IntPtr NativeFieldInfoPtr__nodeId;

		// Token: 0x0400BE49 RID: 48713
		private static readonly IntPtr NativeFieldInfoPtr__resourceName;

		// Token: 0x0400BE4A RID: 48714
		private static readonly IntPtr NativeFieldInfoPtr__nodePosition;

		// Token: 0x0400BE4B RID: 48715
		private static readonly IntPtr NativeFieldInfoPtr__sceneAnalyticsEventData;

		// Token: 0x0400BE4C RID: 48716
		private static readonly IntPtr NativeFieldInfoPtr__playerLocationAnalyticsEventData;

		// Token: 0x0400BE4D RID: 48717
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_String_Vector3_0;

		// Token: 0x0400BE4E RID: 48718
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_String_Vector3_SceneAnalyticsEventData_PlayerLocationAnalyticsEventData_0;

		// Token: 0x0400BE4F RID: 48719
		private static readonly IntPtr NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0;

		// Token: 0x0400BE50 RID: 48720
		private static readonly IntPtr NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0;

		// Token: 0x02001935 RID: 6453
		[ObfuscatedName("MonomiPark.SlimeRancher.Analytics.Event.ResourceNodeHarvestedAnalyticsEvent+<>c")]
		[Serializable]
		public sealed class __c : Il2CppSystem.Object
		{
			// Token: 0x0601A1C2 RID: 106946 RVA: 0x0060DB74 File Offset: 0x0060BD74
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<ResourceNodeHarvestedAnalyticsEvent.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ResourceNodeHarvestedAnalyticsEvent>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ResourceNodeHarvestedAnalyticsEvent.__c>.NativeClassPtr);
				ResourceNodeHarvestedAnalyticsEvent.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceNodeHarvestedAnalyticsEvent.__c>.NativeClassPtr, "<>9");
				ResourceNodeHarvestedAnalyticsEvent.__c.NativeFieldInfoPtr___9__8_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceNodeHarvestedAnalyticsEvent.__c>.NativeClassPtr, "<>9__8_0");
				ResourceNodeHarvestedAnalyticsEvent.__c.NativeFieldInfoPtr___9__8_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceNodeHarvestedAnalyticsEvent.__c>.NativeClassPtr, "<>9__8_1");
				ResourceNodeHarvestedAnalyticsEvent.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceNodeHarvestedAnalyticsEvent.__c>.NativeClassPtr, 100699528);
				ResourceNodeHarvestedAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__8_0_Internal_String_KeyValuePair_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceNodeHarvestedAnalyticsEvent.__c>.NativeClassPtr, 100699529);
				ResourceNodeHarvestedAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__8_1_Internal_Object_KeyValuePair_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceNodeHarvestedAnalyticsEvent.__c>.NativeClassPtr, 100699530);
			}

			// Token: 0x0601A1C3 RID: 106947 RVA: 0x0060DC18 File Offset: 0x0060BE18
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ResourceNodeHarvestedAnalyticsEvent.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceNodeHarvestedAnalyticsEvent.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601A1C4 RID: 106948 RVA: 0x0060DC54 File Offset: 0x0060BE54
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 369199, XrefRangeEnd = 369200, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _GetBody_b__8_0(KeyValuePair<string, Il2CppSystem.Object> k)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(k));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceNodeHarvestedAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__8_0_Internal_String_KeyValuePair_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x0601A1C5 RID: 106949 RVA: 0x0060DCA4 File Offset: 0x0060BEA4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 369200, XrefRangeEnd = 369201, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Il2CppSystem.Object _GetBody_b__8_1(KeyValuePair<string, Il2CppSystem.Object> v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(v));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceNodeHarvestedAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__8_1_Internal_Object_KeyValuePair_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppSystem.Object>(intPtr3) : null;
			}

			// Token: 0x0601A1C6 RID: 106950 RVA: 0x000D9CC8 File Offset: 0x000D7EC8
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x1700849B RID: 33947
			// (get) Token: 0x0601A1C7 RID: 106951 RVA: 0x0060DCFC File Offset: 0x0060BEFC
			// (set) Token: 0x0601A1C8 RID: 106952 RVA: 0x000D9CD1 File Offset: 0x000D7ED1
			public unsafe static ResourceNodeHarvestedAnalyticsEvent.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ResourceNodeHarvestedAnalyticsEvent.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ResourceNodeHarvestedAnalyticsEvent.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ResourceNodeHarvestedAnalyticsEvent.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700849C RID: 33948
			// (get) Token: 0x0601A1C9 RID: 106953 RVA: 0x0060DD24 File Offset: 0x0060BF24
			// (set) Token: 0x0601A1CA RID: 106954 RVA: 0x000D9CE3 File Offset: 0x000D7EE3
			public unsafe static Func<KeyValuePair<string, Il2CppSystem.Object>, string> __9__8_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ResourceNodeHarvestedAnalyticsEvent.__c.NativeFieldInfoPtr___9__8_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<string, Il2CppSystem.Object>, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ResourceNodeHarvestedAnalyticsEvent.__c.NativeFieldInfoPtr___9__8_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700849D RID: 33949
			// (get) Token: 0x0601A1CB RID: 106955 RVA: 0x0060DD4C File Offset: 0x0060BF4C
			// (set) Token: 0x0601A1CC RID: 106956 RVA: 0x000D9CF5 File Offset: 0x000D7EF5
			public unsafe static Func<KeyValuePair<string, Il2CppSystem.Object>, Il2CppSystem.Object> __9__8_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ResourceNodeHarvestedAnalyticsEvent.__c.NativeFieldInfoPtr___9__8_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<string, Il2CppSystem.Object>, Il2CppSystem.Object>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ResourceNodeHarvestedAnalyticsEvent.__c.NativeFieldInfoPtr___9__8_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04010D5A RID: 68954
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04010D5B RID: 68955
			private static readonly IntPtr NativeFieldInfoPtr___9__8_0;

			// Token: 0x04010D5C RID: 68956
			private static readonly IntPtr NativeFieldInfoPtr___9__8_1;

			// Token: 0x04010D5D RID: 68957
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04010D5E RID: 68958
			private static readonly IntPtr NativeMethodInfoPtr__GetBody_b__8_0_Internal_String_KeyValuePair_2_String_Object_0;

			// Token: 0x04010D5F RID: 68959
			private static readonly IntPtr NativeMethodInfoPtr__GetBody_b__8_1_Internal_Object_KeyValuePair_2_String_Object_0;
		}
	}
}
