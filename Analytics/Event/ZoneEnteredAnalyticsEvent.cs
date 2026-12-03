using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace Il2CppMonomiPark.SlimeRancher.Analytics.Event
{
	// Token: 0x02000E14 RID: 3604
	public class ZoneEnteredAnalyticsEvent : Object
	{
		// Token: 0x060125C7 RID: 75207 RVA: 0x0049B5C8 File Offset: 0x004997C8
		// Note: this type is marked as 'beforefieldinit'.
		static ZoneEnteredAnalyticsEvent()
		{
			Il2CppClassPointerStore<ZoneEnteredAnalyticsEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Analytics.Event", "ZoneEnteredAnalyticsEvent");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ZoneEnteredAnalyticsEvent>.NativeClassPtr);
			ZoneEnteredAnalyticsEvent.NativeFieldInfoPtr__id = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ZoneEnteredAnalyticsEvent>.NativeClassPtr, "_id");
			ZoneEnteredAnalyticsEvent.NativeFieldInfoPtr__sceneAnalyticsEventData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ZoneEnteredAnalyticsEvent>.NativeClassPtr, "_sceneAnalyticsEventData");
			ZoneEnteredAnalyticsEvent.NativeFieldInfoPtr__playerLocationAnalyticsEventData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ZoneEnteredAnalyticsEvent>.NativeClassPtr, "_playerLocationAnalyticsEventData");
			ZoneEnteredAnalyticsEvent.NativeFieldInfoPtr__weatherAnalyticsEventData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ZoneEnteredAnalyticsEvent>.NativeClassPtr, "_weatherAnalyticsEventData");
			ZoneEnteredAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ZoneEnteredAnalyticsEvent>.NativeClassPtr, 100699623);
			ZoneEnteredAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_String_SceneAnalyticsEventData_PlayerLocationAnalyticsEventData_WeatherAnalyticsEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ZoneEnteredAnalyticsEvent>.NativeClassPtr, 100699624);
			ZoneEnteredAnalyticsEvent.NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ZoneEnteredAnalyticsEvent>.NativeClassPtr, 100699625);
			ZoneEnteredAnalyticsEvent.NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ZoneEnteredAnalyticsEvent>.NativeClassPtr, 100699626);
		}

		// Token: 0x060125C8 RID: 75208 RVA: 0x0049B698 File Offset: 0x00499898
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 370902, RefRangeEnd = 370903, XrefRangeStart = 370877, XrefRangeEnd = 370902, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ZoneEnteredAnalyticsEvent(string zoneId) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ZoneEnteredAnalyticsEvent>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(zoneId);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ZoneEnteredAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060125C9 RID: 75209 RVA: 0x0049B6E4 File Offset: 0x004998E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 370903, XrefRangeEnd = 370919, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ZoneEnteredAnalyticsEvent(string zoneId, SceneAnalyticsEventData sceneAnalyticsEventData, PlayerLocationAnalyticsEventData playerLocationAnalyticsEventData, WeatherAnalyticsEventData weatherAnalyticsEventData) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ZoneEnteredAnalyticsEvent>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(zoneId);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sceneAnalyticsEventData);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(playerLocationAnalyticsEventData);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weatherAnalyticsEventData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ZoneEnteredAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_String_SceneAnalyticsEventData_PlayerLocationAnalyticsEventData_WeatherAnalyticsEventData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060125CA RID: 75210 RVA: 0x0049B768 File Offset: 0x00499968
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 370919, XrefRangeEnd = 370921, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual string GetName()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ZoneEnteredAnalyticsEvent.NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060125CB RID: 75211 RVA: 0x0049B7A0 File Offset: 0x004999A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 370921, XrefRangeEnd = 370980, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Dictionary<string, Object> GetBody()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ZoneEnteredAnalyticsEvent.NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Dictionary<string, Object>>(intPtr3) : null;
		}

		// Token: 0x060125CC RID: 75212 RVA: 0x0009C95B File Offset: 0x0009AB5B
		public ZoneEnteredAnalyticsEvent(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17005E70 RID: 24176
		// (get) Token: 0x060125CD RID: 75213 RVA: 0x0049B7E0 File Offset: 0x004999E0
		// (set) Token: 0x060125CE RID: 75214 RVA: 0x0009C964 File Offset: 0x0009AB64
		public unsafe AnalyticsEventField<string> _id
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZoneEnteredAnalyticsEvent.NativeFieldInfoPtr__id);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZoneEnteredAnalyticsEvent.NativeFieldInfoPtr__id), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005E71 RID: 24177
		// (get) Token: 0x060125CF RID: 75215 RVA: 0x0049B810 File Offset: 0x00499A10
		// (set) Token: 0x060125D0 RID: 75216 RVA: 0x0009C983 File Offset: 0x0009AB83
		public unsafe SceneAnalyticsEventData _sceneAnalyticsEventData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZoneEnteredAnalyticsEvent.NativeFieldInfoPtr__sceneAnalyticsEventData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SceneAnalyticsEventData>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZoneEnteredAnalyticsEvent.NativeFieldInfoPtr__sceneAnalyticsEventData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005E72 RID: 24178
		// (get) Token: 0x060125D1 RID: 75217 RVA: 0x0049B840 File Offset: 0x00499A40
		// (set) Token: 0x060125D2 RID: 75218 RVA: 0x0009C9A2 File Offset: 0x0009ABA2
		public unsafe PlayerLocationAnalyticsEventData _playerLocationAnalyticsEventData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZoneEnteredAnalyticsEvent.NativeFieldInfoPtr__playerLocationAnalyticsEventData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PlayerLocationAnalyticsEventData>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZoneEnteredAnalyticsEvent.NativeFieldInfoPtr__playerLocationAnalyticsEventData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005E73 RID: 24179
		// (get) Token: 0x060125D3 RID: 75219 RVA: 0x0049B870 File Offset: 0x00499A70
		// (set) Token: 0x060125D4 RID: 75220 RVA: 0x0009C9C1 File Offset: 0x0009ABC1
		public unsafe WeatherAnalyticsEventData _weatherAnalyticsEventData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZoneEnteredAnalyticsEvent.NativeFieldInfoPtr__weatherAnalyticsEventData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<WeatherAnalyticsEventData>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZoneEnteredAnalyticsEvent.NativeFieldInfoPtr__weatherAnalyticsEventData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400BECE RID: 48846
		private static readonly IntPtr NativeFieldInfoPtr__id;

		// Token: 0x0400BECF RID: 48847
		private static readonly IntPtr NativeFieldInfoPtr__sceneAnalyticsEventData;

		// Token: 0x0400BED0 RID: 48848
		private static readonly IntPtr NativeFieldInfoPtr__playerLocationAnalyticsEventData;

		// Token: 0x0400BED1 RID: 48849
		private static readonly IntPtr NativeFieldInfoPtr__weatherAnalyticsEventData;

		// Token: 0x0400BED2 RID: 48850
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

		// Token: 0x0400BED3 RID: 48851
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_SceneAnalyticsEventData_PlayerLocationAnalyticsEventData_WeatherAnalyticsEventData_0;

		// Token: 0x0400BED4 RID: 48852
		private static readonly IntPtr NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0;

		// Token: 0x0400BED5 RID: 48853
		private static readonly IntPtr NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0;

		// Token: 0x0200193D RID: 6461
		[ObfuscatedName("MonomiPark.SlimeRancher.Analytics.Event.ZoneEnteredAnalyticsEvent+<>c")]
		[Serializable]
		public sealed class __c : Object
		{
			// Token: 0x0601A21A RID: 107034 RVA: 0x0060EB74 File Offset: 0x0060CD74
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<ZoneEnteredAnalyticsEvent.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ZoneEnteredAnalyticsEvent>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ZoneEnteredAnalyticsEvent.__c>.NativeClassPtr);
				ZoneEnteredAnalyticsEvent.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ZoneEnteredAnalyticsEvent.__c>.NativeClassPtr, "<>9");
				ZoneEnteredAnalyticsEvent.__c.NativeFieldInfoPtr___9__7_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ZoneEnteredAnalyticsEvent.__c>.NativeClassPtr, "<>9__7_0");
				ZoneEnteredAnalyticsEvent.__c.NativeFieldInfoPtr___9__7_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ZoneEnteredAnalyticsEvent.__c>.NativeClassPtr, "<>9__7_1");
				ZoneEnteredAnalyticsEvent.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ZoneEnteredAnalyticsEvent.__c>.NativeClassPtr, 100699628);
				ZoneEnteredAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__7_0_Internal_String_KeyValuePair_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ZoneEnteredAnalyticsEvent.__c>.NativeClassPtr, 100699629);
				ZoneEnteredAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__7_1_Internal_Object_KeyValuePair_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ZoneEnteredAnalyticsEvent.__c>.NativeClassPtr, 100699630);
			}

			// Token: 0x0601A21B RID: 107035 RVA: 0x0060EC18 File Offset: 0x0060CE18
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ZoneEnteredAnalyticsEvent.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ZoneEnteredAnalyticsEvent.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601A21C RID: 107036 RVA: 0x0060EC54 File Offset: 0x0060CE54
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 370875, XrefRangeEnd = 370876, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _GetBody_b__7_0(KeyValuePair<string, Object> k)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(k));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ZoneEnteredAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__7_0_Internal_String_KeyValuePair_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x0601A21D RID: 107037 RVA: 0x0060ECA4 File Offset: 0x0060CEA4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 370876, XrefRangeEnd = 370877, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Object _GetBody_b__7_1(KeyValuePair<string, Object> v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(v));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ZoneEnteredAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__7_1_Internal_Object_KeyValuePair_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}

			// Token: 0x0601A21E RID: 107038 RVA: 0x000D9EC0 File Offset: 0x000D80C0
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x170084B3 RID: 33971
			// (get) Token: 0x0601A21F RID: 107039 RVA: 0x0060ECFC File Offset: 0x0060CEFC
			// (set) Token: 0x0601A220 RID: 107040 RVA: 0x000D9EC9 File Offset: 0x000D80C9
			public unsafe static ZoneEnteredAnalyticsEvent.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ZoneEnteredAnalyticsEvent.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ZoneEnteredAnalyticsEvent.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ZoneEnteredAnalyticsEvent.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170084B4 RID: 33972
			// (get) Token: 0x0601A221 RID: 107041 RVA: 0x0060ED24 File Offset: 0x0060CF24
			// (set) Token: 0x0601A222 RID: 107042 RVA: 0x000D9EDB File Offset: 0x000D80DB
			public unsafe static Func<KeyValuePair<string, Object>, string> __9__7_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ZoneEnteredAnalyticsEvent.__c.NativeFieldInfoPtr___9__7_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<string, Object>, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ZoneEnteredAnalyticsEvent.__c.NativeFieldInfoPtr___9__7_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170084B5 RID: 33973
			// (get) Token: 0x0601A223 RID: 107043 RVA: 0x0060ED4C File Offset: 0x0060CF4C
			// (set) Token: 0x0601A224 RID: 107044 RVA: 0x000D9EED File Offset: 0x000D80ED
			public unsafe static Func<KeyValuePair<string, Object>, Object> __9__7_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ZoneEnteredAnalyticsEvent.__c.NativeFieldInfoPtr___9__7_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<string, Object>, Object>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ZoneEnteredAnalyticsEvent.__c.NativeFieldInfoPtr___9__7_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04010D8A RID: 69002
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04010D8B RID: 69003
			private static readonly IntPtr NativeFieldInfoPtr___9__7_0;

			// Token: 0x04010D8C RID: 69004
			private static readonly IntPtr NativeFieldInfoPtr___9__7_1;

			// Token: 0x04010D8D RID: 69005
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04010D8E RID: 69006
			private static readonly IntPtr NativeMethodInfoPtr__GetBody_b__7_0_Internal_String_KeyValuePair_2_String_Object_0;

			// Token: 0x04010D8F RID: 69007
			private static readonly IntPtr NativeMethodInfoPtr__GetBody_b__7_1_Internal_Object_KeyValuePair_2_String_Object_0;
		}
	}
}
