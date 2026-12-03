using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace Il2CppMonomiPark.SlimeRancher.Analytics.Event
{
	// Token: 0x02000DF4 RID: 3572
	public class PlayerSpentAnalyticsEvent : Object
	{
		// Token: 0x06012409 RID: 74761 RVA: 0x00495B40 File Offset: 0x00493D40
		// Note: this type is marked as 'beforefieldinit'.
		static PlayerSpentAnalyticsEvent()
		{
			Il2CppClassPointerStore<PlayerSpentAnalyticsEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Analytics.Event", "PlayerSpentAnalyticsEvent");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PlayerSpentAnalyticsEvent>.NativeClassPtr);
			PlayerSpentAnalyticsEvent.NativeFieldInfoPtr__spendId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerSpentAnalyticsEvent>.NativeClassPtr, "_spendId");
			PlayerSpentAnalyticsEvent.NativeFieldInfoPtr__currencyType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerSpentAnalyticsEvent>.NativeClassPtr, "_currencyType");
			PlayerSpentAnalyticsEvent.NativeFieldInfoPtr__amount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerSpentAnalyticsEvent>.NativeClassPtr, "_amount");
			PlayerSpentAnalyticsEvent.NativeFieldInfoPtr__sceneAnalyticsEventData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerSpentAnalyticsEvent>.NativeClassPtr, "_sceneAnalyticsEventData");
			PlayerSpentAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_String_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerSpentAnalyticsEvent>.NativeClassPtr, 100699415);
			PlayerSpentAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_String_String_Int32_SceneAnalyticsEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerSpentAnalyticsEvent>.NativeClassPtr, 100699416);
			PlayerSpentAnalyticsEvent.NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerSpentAnalyticsEvent>.NativeClassPtr, 100699417);
			PlayerSpentAnalyticsEvent.NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerSpentAnalyticsEvent>.NativeClassPtr, 100699418);
		}

		// Token: 0x0601240A RID: 74762 RVA: 0x00495C10 File Offset: 0x00493E10
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 367603, RefRangeEnd = 367606, XrefRangeStart = 367570, XrefRangeEnd = 367603, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PlayerSpentAnalyticsEvent(string spendId, string currencyType, int amount) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PlayerSpentAnalyticsEvent>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(spendId);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(currencyType);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref amount;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerSpentAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_String_String_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601240B RID: 74763 RVA: 0x00495C7C File Offset: 0x00493E7C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 367606, XrefRangeEnd = 367638, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PlayerSpentAnalyticsEvent(string spendId, string currencyType, int amount, SceneAnalyticsEventData sceneAnalyticsEventData) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PlayerSpentAnalyticsEvent>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(spendId);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(currencyType);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref amount;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sceneAnalyticsEventData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerSpentAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_String_String_Int32_SceneAnalyticsEventData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601240C RID: 74764 RVA: 0x00495CFC File Offset: 0x00493EFC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 367638, XrefRangeEnd = 367640, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual string GetName()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerSpentAnalyticsEvent.NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0601240D RID: 74765 RVA: 0x00495D34 File Offset: 0x00493F34
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 367640, XrefRangeEnd = 367694, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Dictionary<string, Object> GetBody()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerSpentAnalyticsEvent.NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Dictionary<string, Object>>(intPtr3) : null;
		}

		// Token: 0x0601240E RID: 74766 RVA: 0x0009B8D5 File Offset: 0x00099AD5
		public PlayerSpentAnalyticsEvent(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17005DF0 RID: 24048
		// (get) Token: 0x0601240F RID: 74767 RVA: 0x00495D74 File Offset: 0x00493F74
		// (set) Token: 0x06012410 RID: 74768 RVA: 0x0009B8DE File Offset: 0x00099ADE
		public unsafe AnalyticsEventField<string> _spendId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerSpentAnalyticsEvent.NativeFieldInfoPtr__spendId);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerSpentAnalyticsEvent.NativeFieldInfoPtr__spendId), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005DF1 RID: 24049
		// (get) Token: 0x06012411 RID: 74769 RVA: 0x00495DA4 File Offset: 0x00493FA4
		// (set) Token: 0x06012412 RID: 74770 RVA: 0x0009B8FD File Offset: 0x00099AFD
		public unsafe AnalyticsEventField<string> _currencyType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerSpentAnalyticsEvent.NativeFieldInfoPtr__currencyType);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerSpentAnalyticsEvent.NativeFieldInfoPtr__currencyType), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005DF2 RID: 24050
		// (get) Token: 0x06012413 RID: 74771 RVA: 0x00495DD4 File Offset: 0x00493FD4
		// (set) Token: 0x06012414 RID: 74772 RVA: 0x0009B91C File Offset: 0x00099B1C
		public unsafe AnalyticsEventField<int> _amount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerSpentAnalyticsEvent.NativeFieldInfoPtr__amount);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerSpentAnalyticsEvent.NativeFieldInfoPtr__amount), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005DF3 RID: 24051
		// (get) Token: 0x06012415 RID: 74773 RVA: 0x00495E04 File Offset: 0x00494004
		// (set) Token: 0x06012416 RID: 74774 RVA: 0x0009B93B File Offset: 0x00099B3B
		public unsafe SceneAnalyticsEventData _sceneAnalyticsEventData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerSpentAnalyticsEvent.NativeFieldInfoPtr__sceneAnalyticsEventData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SceneAnalyticsEventData>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerSpentAnalyticsEvent.NativeFieldInfoPtr__sceneAnalyticsEventData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400BDD0 RID: 48592
		private static readonly IntPtr NativeFieldInfoPtr__spendId;

		// Token: 0x0400BDD1 RID: 48593
		private static readonly IntPtr NativeFieldInfoPtr__currencyType;

		// Token: 0x0400BDD2 RID: 48594
		private static readonly IntPtr NativeFieldInfoPtr__amount;

		// Token: 0x0400BDD3 RID: 48595
		private static readonly IntPtr NativeFieldInfoPtr__sceneAnalyticsEventData;

		// Token: 0x0400BDD4 RID: 48596
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_String_Int32_0;

		// Token: 0x0400BDD5 RID: 48597
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_String_Int32_SceneAnalyticsEventData_0;

		// Token: 0x0400BDD6 RID: 48598
		private static readonly IntPtr NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0;

		// Token: 0x0400BDD7 RID: 48599
		private static readonly IntPtr NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0;

		// Token: 0x02001929 RID: 6441
		[ObfuscatedName("MonomiPark.SlimeRancher.Analytics.Event.PlayerSpentAnalyticsEvent+<>c")]
		[Serializable]
		public sealed class __c : Object
		{
			// Token: 0x0601A13E RID: 106814 RVA: 0x0060C374 File Offset: 0x0060A574
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<PlayerSpentAnalyticsEvent.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<PlayerSpentAnalyticsEvent>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PlayerSpentAnalyticsEvent.__c>.NativeClassPtr);
				PlayerSpentAnalyticsEvent.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerSpentAnalyticsEvent.__c>.NativeClassPtr, "<>9");
				PlayerSpentAnalyticsEvent.__c.NativeFieldInfoPtr___9__7_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerSpentAnalyticsEvent.__c>.NativeClassPtr, "<>9__7_0");
				PlayerSpentAnalyticsEvent.__c.NativeFieldInfoPtr___9__7_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerSpentAnalyticsEvent.__c>.NativeClassPtr, "<>9__7_1");
				PlayerSpentAnalyticsEvent.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerSpentAnalyticsEvent.__c>.NativeClassPtr, 100699420);
				PlayerSpentAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__7_0_Internal_String_KeyValuePair_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerSpentAnalyticsEvent.__c>.NativeClassPtr, 100699421);
				PlayerSpentAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__7_1_Internal_Object_KeyValuePair_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerSpentAnalyticsEvent.__c>.NativeClassPtr, 100699422);
			}

			// Token: 0x0601A13F RID: 106815 RVA: 0x0060C418 File Offset: 0x0060A618
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PlayerSpentAnalyticsEvent.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerSpentAnalyticsEvent.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601A140 RID: 106816 RVA: 0x0060C454 File Offset: 0x0060A654
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 367568, XrefRangeEnd = 367569, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _GetBody_b__7_0(KeyValuePair<string, Object> k)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(k));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerSpentAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__7_0_Internal_String_KeyValuePair_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x0601A141 RID: 106817 RVA: 0x0060C4A4 File Offset: 0x0060A6A4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 367569, XrefRangeEnd = 367570, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Object _GetBody_b__7_1(KeyValuePair<string, Object> v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(v));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerSpentAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__7_1_Internal_Object_KeyValuePair_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}

			// Token: 0x0601A142 RID: 106818 RVA: 0x000D99D4 File Offset: 0x000D7BD4
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17008477 RID: 33911
			// (get) Token: 0x0601A143 RID: 106819 RVA: 0x0060C4FC File Offset: 0x0060A6FC
			// (set) Token: 0x0601A144 RID: 106820 RVA: 0x000D99DD File Offset: 0x000D7BDD
			public unsafe static PlayerSpentAnalyticsEvent.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerSpentAnalyticsEvent.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<PlayerSpentAnalyticsEvent.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerSpentAnalyticsEvent.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17008478 RID: 33912
			// (get) Token: 0x0601A145 RID: 106821 RVA: 0x0060C524 File Offset: 0x0060A724
			// (set) Token: 0x0601A146 RID: 106822 RVA: 0x000D99EF File Offset: 0x000D7BEF
			public unsafe static Func<KeyValuePair<string, Object>, string> __9__7_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerSpentAnalyticsEvent.__c.NativeFieldInfoPtr___9__7_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<string, Object>, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerSpentAnalyticsEvent.__c.NativeFieldInfoPtr___9__7_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17008479 RID: 33913
			// (get) Token: 0x0601A147 RID: 106823 RVA: 0x0060C54C File Offset: 0x0060A74C
			// (set) Token: 0x0601A148 RID: 106824 RVA: 0x000D9A01 File Offset: 0x000D7C01
			public unsafe static Func<KeyValuePair<string, Object>, Object> __9__7_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerSpentAnalyticsEvent.__c.NativeFieldInfoPtr___9__7_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<string, Object>, Object>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerSpentAnalyticsEvent.__c.NativeFieldInfoPtr___9__7_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04010D12 RID: 68882
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04010D13 RID: 68883
			private static readonly IntPtr NativeFieldInfoPtr___9__7_0;

			// Token: 0x04010D14 RID: 68884
			private static readonly IntPtr NativeFieldInfoPtr___9__7_1;

			// Token: 0x04010D15 RID: 68885
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04010D16 RID: 68886
			private static readonly IntPtr NativeMethodInfoPtr__GetBody_b__7_0_Internal_String_KeyValuePair_2_String_Object_0;

			// Token: 0x04010D17 RID: 68887
			private static readonly IntPtr NativeMethodInfoPtr__GetBody_b__7_1_Internal_Object_KeyValuePair_2_String_Object_0;
		}
	}
}
