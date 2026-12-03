using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.Economy;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace Il2CppMonomiPark.SlimeRancher.Analytics.Event
{
	// Token: 0x02000E0B RID: 3595
	public class ShopItemPurchasedAnalyticsEvent : Object
	{
		// Token: 0x0601254A RID: 75082 RVA: 0x00499B74 File Offset: 0x00497D74
		// Note: this type is marked as 'beforefieldinit'.
		static ShopItemPurchasedAnalyticsEvent()
		{
			Il2CppClassPointerStore<ShopItemPurchasedAnalyticsEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Analytics.Event", "ShopItemPurchasedAnalyticsEvent");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ShopItemPurchasedAnalyticsEvent>.NativeClassPtr);
			ShopItemPurchasedAnalyticsEvent.NativeFieldInfoPtr_UNLOCK_TYPE_STRINGS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShopItemPurchasedAnalyticsEvent>.NativeClassPtr, "UNLOCK_TYPE_STRINGS");
			ShopItemPurchasedAnalyticsEvent.NativeFieldInfoPtr__uiSessionId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShopItemPurchasedAnalyticsEvent>.NativeClassPtr, "_uiSessionId");
			ShopItemPurchasedAnalyticsEvent.NativeFieldInfoPtr__itemName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShopItemPurchasedAnalyticsEvent>.NativeClassPtr, "_itemName");
			ShopItemPurchasedAnalyticsEvent.NativeFieldInfoPtr__shopName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShopItemPurchasedAnalyticsEvent>.NativeClassPtr, "_shopName");
			ShopItemPurchasedAnalyticsEvent.NativeFieldInfoPtr__purchaseType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShopItemPurchasedAnalyticsEvent>.NativeClassPtr, "_purchaseType");
			ShopItemPurchasedAnalyticsEvent.NativeFieldInfoPtr__amount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShopItemPurchasedAnalyticsEvent>.NativeClassPtr, "_amount");
			ShopItemPurchasedAnalyticsEvent.NativeFieldInfoPtr__spendId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShopItemPurchasedAnalyticsEvent>.NativeClassPtr, "_spendId");
			ShopItemPurchasedAnalyticsEvent.NativeFieldInfoPtr__sceneAnalyticsEventData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShopItemPurchasedAnalyticsEvent>.NativeClassPtr, "_sceneAnalyticsEventData");
			ShopItemPurchasedAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_Guid_String_String_AcquireGadgetType_Int32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShopItemPurchasedAnalyticsEvent>.NativeClassPtr, 100699554);
			ShopItemPurchasedAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_Guid_String_String_AcquireGadgetType_Int32_String_SceneAnalyticsEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShopItemPurchasedAnalyticsEvent>.NativeClassPtr, 100699555);
			ShopItemPurchasedAnalyticsEvent.NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShopItemPurchasedAnalyticsEvent>.NativeClassPtr, 100699556);
			ShopItemPurchasedAnalyticsEvent.NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShopItemPurchasedAnalyticsEvent>.NativeClassPtr, 100699557);
		}

		// Token: 0x0601254B RID: 75083 RVA: 0x00499C94 File Offset: 0x00497E94
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 369896, RefRangeEnd = 369897, XrefRangeStart = 369894, XrefRangeEnd = 369896, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ShopItemPurchasedAnalyticsEvent(Guid uiSessionId, string itemName, string shopName, AcquireGadgetType purchaseType, int amount, string spendId) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ShopItemPurchasedAnalyticsEvent>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref uiSessionId;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(itemName);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(shopName);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref purchaseType;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref amount;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(spendId);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShopItemPurchasedAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_Guid_String_String_AcquireGadgetType_Int32_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601254C RID: 75084 RVA: 0x00499D30 File Offset: 0x00497F30
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 369960, RefRangeEnd = 369961, XrefRangeStart = 369897, XrefRangeEnd = 369960, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ShopItemPurchasedAnalyticsEvent(Guid uiSessionId, string itemName, string shopName, AcquireGadgetType purchaseType, int amount, string spendId, SceneAnalyticsEventData sceneAnalyticsEventData) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ShopItemPurchasedAnalyticsEvent>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref uiSessionId;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(itemName);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(shopName);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref purchaseType;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref amount;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(spendId);
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sceneAnalyticsEventData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShopItemPurchasedAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_Guid_String_String_AcquireGadgetType_Int32_String_SceneAnalyticsEventData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601254D RID: 75085 RVA: 0x00499DE0 File Offset: 0x00497FE0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 369961, XrefRangeEnd = 369963, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual string GetName()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShopItemPurchasedAnalyticsEvent.NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0601254E RID: 75086 RVA: 0x00499E18 File Offset: 0x00498018
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 369963, XrefRangeEnd = 370029, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Dictionary<string, Object> GetBody()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShopItemPurchasedAnalyticsEvent.NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Dictionary<string, Object>>(intPtr3) : null;
		}

		// Token: 0x0601254F RID: 75087 RVA: 0x0009C506 File Offset: 0x0009A706
		public ShopItemPurchasedAnalyticsEvent(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17005E4E RID: 24142
		// (get) Token: 0x06012550 RID: 75088 RVA: 0x00499E58 File Offset: 0x00498058
		// (set) Token: 0x06012551 RID: 75089 RVA: 0x0009C50F File Offset: 0x0009A70F
		public unsafe static Dictionary<AcquireGadgetType, string> UNLOCK_TYPE_STRINGS
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ShopItemPurchasedAnalyticsEvent.NativeFieldInfoPtr_UNLOCK_TYPE_STRINGS, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<AcquireGadgetType, string>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShopItemPurchasedAnalyticsEvent.NativeFieldInfoPtr_UNLOCK_TYPE_STRINGS, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005E4F RID: 24143
		// (get) Token: 0x06012552 RID: 75090 RVA: 0x00499E80 File Offset: 0x00498080
		// (set) Token: 0x06012553 RID: 75091 RVA: 0x0009C521 File Offset: 0x0009A721
		public unsafe AnalyticsEventField<string> _uiSessionId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShopItemPurchasedAnalyticsEvent.NativeFieldInfoPtr__uiSessionId);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShopItemPurchasedAnalyticsEvent.NativeFieldInfoPtr__uiSessionId), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005E50 RID: 24144
		// (get) Token: 0x06012554 RID: 75092 RVA: 0x00499EB0 File Offset: 0x004980B0
		// (set) Token: 0x06012555 RID: 75093 RVA: 0x0009C540 File Offset: 0x0009A740
		public unsafe AnalyticsEventField<string> _itemName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShopItemPurchasedAnalyticsEvent.NativeFieldInfoPtr__itemName);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShopItemPurchasedAnalyticsEvent.NativeFieldInfoPtr__itemName), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005E51 RID: 24145
		// (get) Token: 0x06012556 RID: 75094 RVA: 0x00499EE0 File Offset: 0x004980E0
		// (set) Token: 0x06012557 RID: 75095 RVA: 0x0009C55F File Offset: 0x0009A75F
		public unsafe AnalyticsEventField<string> _shopName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShopItemPurchasedAnalyticsEvent.NativeFieldInfoPtr__shopName);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShopItemPurchasedAnalyticsEvent.NativeFieldInfoPtr__shopName), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005E52 RID: 24146
		// (get) Token: 0x06012558 RID: 75096 RVA: 0x00499F10 File Offset: 0x00498110
		// (set) Token: 0x06012559 RID: 75097 RVA: 0x0009C57E File Offset: 0x0009A77E
		public unsafe AnalyticsEventField<string> _purchaseType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShopItemPurchasedAnalyticsEvent.NativeFieldInfoPtr__purchaseType);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShopItemPurchasedAnalyticsEvent.NativeFieldInfoPtr__purchaseType), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005E53 RID: 24147
		// (get) Token: 0x0601255A RID: 75098 RVA: 0x00499F40 File Offset: 0x00498140
		// (set) Token: 0x0601255B RID: 75099 RVA: 0x0009C59D File Offset: 0x0009A79D
		public unsafe AnalyticsEventField<int> _amount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShopItemPurchasedAnalyticsEvent.NativeFieldInfoPtr__amount);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShopItemPurchasedAnalyticsEvent.NativeFieldInfoPtr__amount), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005E54 RID: 24148
		// (get) Token: 0x0601255C RID: 75100 RVA: 0x00499F70 File Offset: 0x00498170
		// (set) Token: 0x0601255D RID: 75101 RVA: 0x0009C5BC File Offset: 0x0009A7BC
		public unsafe AnalyticsEventField<string> _spendId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShopItemPurchasedAnalyticsEvent.NativeFieldInfoPtr__spendId);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShopItemPurchasedAnalyticsEvent.NativeFieldInfoPtr__spendId), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005E55 RID: 24149
		// (get) Token: 0x0601255E RID: 75102 RVA: 0x00499FA0 File Offset: 0x004981A0
		// (set) Token: 0x0601255F RID: 75103 RVA: 0x0009C5DB File Offset: 0x0009A7DB
		public unsafe SceneAnalyticsEventData _sceneAnalyticsEventData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShopItemPurchasedAnalyticsEvent.NativeFieldInfoPtr__sceneAnalyticsEventData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SceneAnalyticsEventData>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShopItemPurchasedAnalyticsEvent.NativeFieldInfoPtr__sceneAnalyticsEventData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400BE85 RID: 48773
		private static readonly IntPtr NativeFieldInfoPtr_UNLOCK_TYPE_STRINGS;

		// Token: 0x0400BE86 RID: 48774
		private static readonly IntPtr NativeFieldInfoPtr__uiSessionId;

		// Token: 0x0400BE87 RID: 48775
		private static readonly IntPtr NativeFieldInfoPtr__itemName;

		// Token: 0x0400BE88 RID: 48776
		private static readonly IntPtr NativeFieldInfoPtr__shopName;

		// Token: 0x0400BE89 RID: 48777
		private static readonly IntPtr NativeFieldInfoPtr__purchaseType;

		// Token: 0x0400BE8A RID: 48778
		private static readonly IntPtr NativeFieldInfoPtr__amount;

		// Token: 0x0400BE8B RID: 48779
		private static readonly IntPtr NativeFieldInfoPtr__spendId;

		// Token: 0x0400BE8C RID: 48780
		private static readonly IntPtr NativeFieldInfoPtr__sceneAnalyticsEventData;

		// Token: 0x0400BE8D RID: 48781
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Guid_String_String_AcquireGadgetType_Int32_String_0;

		// Token: 0x0400BE8E RID: 48782
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Guid_String_String_AcquireGadgetType_Int32_String_SceneAnalyticsEventData_0;

		// Token: 0x0400BE8F RID: 48783
		private static readonly IntPtr NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0;

		// Token: 0x0400BE90 RID: 48784
		private static readonly IntPtr NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0;

		// Token: 0x02001936 RID: 6454
		[ObfuscatedName("MonomiPark.SlimeRancher.Analytics.Event.ShopItemPurchasedAnalyticsEvent+<>c")]
		[Serializable]
		public sealed class __c : Object
		{
			// Token: 0x0601A1CD RID: 106957 RVA: 0x0060DD74 File Offset: 0x0060BF74
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<ShopItemPurchasedAnalyticsEvent.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ShopItemPurchasedAnalyticsEvent>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ShopItemPurchasedAnalyticsEvent.__c>.NativeClassPtr);
				ShopItemPurchasedAnalyticsEvent.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShopItemPurchasedAnalyticsEvent.__c>.NativeClassPtr, "<>9");
				ShopItemPurchasedAnalyticsEvent.__c.NativeFieldInfoPtr___9__11_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShopItemPurchasedAnalyticsEvent.__c>.NativeClassPtr, "<>9__11_0");
				ShopItemPurchasedAnalyticsEvent.__c.NativeFieldInfoPtr___9__11_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShopItemPurchasedAnalyticsEvent.__c>.NativeClassPtr, "<>9__11_1");
				ShopItemPurchasedAnalyticsEvent.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShopItemPurchasedAnalyticsEvent.__c>.NativeClassPtr, 100699560);
				ShopItemPurchasedAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__11_0_Internal_String_KeyValuePair_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShopItemPurchasedAnalyticsEvent.__c>.NativeClassPtr, 100699561);
				ShopItemPurchasedAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__11_1_Internal_Object_KeyValuePair_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShopItemPurchasedAnalyticsEvent.__c>.NativeClassPtr, 100699562);
			}

			// Token: 0x0601A1CE RID: 106958 RVA: 0x0060DE18 File Offset: 0x0060C018
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ShopItemPurchasedAnalyticsEvent.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShopItemPurchasedAnalyticsEvent.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601A1CF RID: 106959 RVA: 0x0060DE54 File Offset: 0x0060C054
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 369892, XrefRangeEnd = 369893, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _GetBody_b__11_0(KeyValuePair<string, Object> k)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(k));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShopItemPurchasedAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__11_0_Internal_String_KeyValuePair_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x0601A1D0 RID: 106960 RVA: 0x0060DEA4 File Offset: 0x0060C0A4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 369893, XrefRangeEnd = 369894, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Object _GetBody_b__11_1(KeyValuePair<string, Object> v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(v));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShopItemPurchasedAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__11_1_Internal_Object_KeyValuePair_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}

			// Token: 0x0601A1D1 RID: 106961 RVA: 0x000D9D07 File Offset: 0x000D7F07
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x1700849E RID: 33950
			// (get) Token: 0x0601A1D2 RID: 106962 RVA: 0x0060DEFC File Offset: 0x0060C0FC
			// (set) Token: 0x0601A1D3 RID: 106963 RVA: 0x000D9D10 File Offset: 0x000D7F10
			public unsafe static ShopItemPurchasedAnalyticsEvent.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ShopItemPurchasedAnalyticsEvent.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ShopItemPurchasedAnalyticsEvent.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ShopItemPurchasedAnalyticsEvent.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700849F RID: 33951
			// (get) Token: 0x0601A1D4 RID: 106964 RVA: 0x0060DF24 File Offset: 0x0060C124
			// (set) Token: 0x0601A1D5 RID: 106965 RVA: 0x000D9D22 File Offset: 0x000D7F22
			public unsafe static Func<KeyValuePair<string, Object>, string> __9__11_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ShopItemPurchasedAnalyticsEvent.__c.NativeFieldInfoPtr___9__11_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<string, Object>, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ShopItemPurchasedAnalyticsEvent.__c.NativeFieldInfoPtr___9__11_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170084A0 RID: 33952
			// (get) Token: 0x0601A1D6 RID: 106966 RVA: 0x0060DF4C File Offset: 0x0060C14C
			// (set) Token: 0x0601A1D7 RID: 106967 RVA: 0x000D9D34 File Offset: 0x000D7F34
			public unsafe static Func<KeyValuePair<string, Object>, Object> __9__11_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ShopItemPurchasedAnalyticsEvent.__c.NativeFieldInfoPtr___9__11_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<string, Object>, Object>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ShopItemPurchasedAnalyticsEvent.__c.NativeFieldInfoPtr___9__11_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04010D60 RID: 68960
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04010D61 RID: 68961
			private static readonly IntPtr NativeFieldInfoPtr___9__11_0;

			// Token: 0x04010D62 RID: 68962
			private static readonly IntPtr NativeFieldInfoPtr___9__11_1;

			// Token: 0x04010D63 RID: 68963
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04010D64 RID: 68964
			private static readonly IntPtr NativeMethodInfoPtr__GetBody_b__11_0_Internal_String_KeyValuePair_2_String_Object_0;

			// Token: 0x04010D65 RID: 68965
			private static readonly IntPtr NativeMethodInfoPtr__GetBody_b__11_1_Internal_Object_KeyValuePair_2_String_Object_0;
		}
	}
}
