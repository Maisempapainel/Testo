using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace Il2CppMonomiPark.SlimeRancher.Analytics.Event
{
	// Token: 0x02000DDB RID: 3547
	public class FabricateUpgradeAnalyticsEvent : Object
	{
		// Token: 0x060122FC RID: 74492 RVA: 0x004922F0 File Offset: 0x004904F0
		// Note: this type is marked as 'beforefieldinit'.
		static FabricateUpgradeAnalyticsEvent()
		{
			Il2CppClassPointerStore<FabricateUpgradeAnalyticsEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Analytics.Event", "FabricateUpgradeAnalyticsEvent");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FabricateUpgradeAnalyticsEvent>.NativeClassPtr);
			FabricateUpgradeAnalyticsEvent.NativeFieldInfoPtr__name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FabricateUpgradeAnalyticsEvent>.NativeClassPtr, "_name");
			FabricateUpgradeAnalyticsEvent.NativeFieldInfoPtr__rank = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FabricateUpgradeAnalyticsEvent>.NativeClassPtr, "_rank");
			FabricateUpgradeAnalyticsEvent.NativeFieldInfoPtr__spendId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FabricateUpgradeAnalyticsEvent>.NativeClassPtr, "_spendId");
			FabricateUpgradeAnalyticsEvent.NativeFieldInfoPtr__sceneAnalyticsEventData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FabricateUpgradeAnalyticsEvent>.NativeClassPtr, "_sceneAnalyticsEventData");
			FabricateUpgradeAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_String_Int32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FabricateUpgradeAnalyticsEvent>.NativeClassPtr, 100699273);
			FabricateUpgradeAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_String_Int32_String_SceneAnalyticsEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FabricateUpgradeAnalyticsEvent>.NativeClassPtr, 100699274);
			FabricateUpgradeAnalyticsEvent.NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FabricateUpgradeAnalyticsEvent>.NativeClassPtr, 100699275);
			FabricateUpgradeAnalyticsEvent.NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FabricateUpgradeAnalyticsEvent>.NativeClassPtr, 100699276);
		}

		// Token: 0x060122FD RID: 74493 RVA: 0x004923C0 File Offset: 0x004905C0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 365787, RefRangeEnd = 365788, XrefRangeStart = 365754, XrefRangeEnd = 365787, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe FabricateUpgradeAnalyticsEvent(string name, int rank, string spendId) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FabricateUpgradeAnalyticsEvent>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rank;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(spendId);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FabricateUpgradeAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_String_Int32_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060122FE RID: 74494 RVA: 0x0049242C File Offset: 0x0049062C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 365788, XrefRangeEnd = 365820, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe FabricateUpgradeAnalyticsEvent(string name, int rank, string spendId, SceneAnalyticsEventData sceneAnalyticsEventData) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FabricateUpgradeAnalyticsEvent>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rank;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(spendId);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sceneAnalyticsEventData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FabricateUpgradeAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_String_Int32_String_SceneAnalyticsEventData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060122FF RID: 74495 RVA: 0x004924AC File Offset: 0x004906AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 365820, XrefRangeEnd = 365822, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual string GetName()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FabricateUpgradeAnalyticsEvent.NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06012300 RID: 74496 RVA: 0x004924E4 File Offset: 0x004906E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 365822, XrefRangeEnd = 365876, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Dictionary<string, Object> GetBody()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FabricateUpgradeAnalyticsEvent.NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Dictionary<string, Object>>(intPtr3) : null;
		}

		// Token: 0x06012301 RID: 74497 RVA: 0x0009AFE4 File Offset: 0x000991E4
		public FabricateUpgradeAnalyticsEvent(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17005DAD RID: 23981
		// (get) Token: 0x06012302 RID: 74498 RVA: 0x00492524 File Offset: 0x00490724
		// (set) Token: 0x06012303 RID: 74499 RVA: 0x0009AFED File Offset: 0x000991ED
		public unsafe AnalyticsEventField<string> _name
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FabricateUpgradeAnalyticsEvent.NativeFieldInfoPtr__name);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FabricateUpgradeAnalyticsEvent.NativeFieldInfoPtr__name), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005DAE RID: 23982
		// (get) Token: 0x06012304 RID: 74500 RVA: 0x00492554 File Offset: 0x00490754
		// (set) Token: 0x06012305 RID: 74501 RVA: 0x0009B00C File Offset: 0x0009920C
		public unsafe AnalyticsEventField<int> _rank
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FabricateUpgradeAnalyticsEvent.NativeFieldInfoPtr__rank);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FabricateUpgradeAnalyticsEvent.NativeFieldInfoPtr__rank), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005DAF RID: 23983
		// (get) Token: 0x06012306 RID: 74502 RVA: 0x00492584 File Offset: 0x00490784
		// (set) Token: 0x06012307 RID: 74503 RVA: 0x0009B02B File Offset: 0x0009922B
		public unsafe AnalyticsEventField<string> _spendId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FabricateUpgradeAnalyticsEvent.NativeFieldInfoPtr__spendId);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FabricateUpgradeAnalyticsEvent.NativeFieldInfoPtr__spendId), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005DB0 RID: 23984
		// (get) Token: 0x06012308 RID: 74504 RVA: 0x004925B4 File Offset: 0x004907B4
		// (set) Token: 0x06012309 RID: 74505 RVA: 0x0009B04A File Offset: 0x0009924A
		public unsafe SceneAnalyticsEventData _sceneAnalyticsEventData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FabricateUpgradeAnalyticsEvent.NativeFieldInfoPtr__sceneAnalyticsEventData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SceneAnalyticsEventData>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FabricateUpgradeAnalyticsEvent.NativeFieldInfoPtr__sceneAnalyticsEventData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400BD38 RID: 48440
		private static readonly IntPtr NativeFieldInfoPtr__name;

		// Token: 0x0400BD39 RID: 48441
		private static readonly IntPtr NativeFieldInfoPtr__rank;

		// Token: 0x0400BD3A RID: 48442
		private static readonly IntPtr NativeFieldInfoPtr__spendId;

		// Token: 0x0400BD3B RID: 48443
		private static readonly IntPtr NativeFieldInfoPtr__sceneAnalyticsEventData;

		// Token: 0x0400BD3C RID: 48444
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_Int32_String_0;

		// Token: 0x0400BD3D RID: 48445
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_Int32_String_SceneAnalyticsEventData_0;

		// Token: 0x0400BD3E RID: 48446
		private static readonly IntPtr NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0;

		// Token: 0x0400BD3F RID: 48447
		private static readonly IntPtr NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0;

		// Token: 0x0200191A RID: 6426
		[ObfuscatedName("MonomiPark.SlimeRancher.Analytics.Event.FabricateUpgradeAnalyticsEvent+<>c")]
		[Serializable]
		public sealed class __c : Object
		{
			// Token: 0x0601A0A4 RID: 106660 RVA: 0x0060A774 File Offset: 0x00608974
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<FabricateUpgradeAnalyticsEvent.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<FabricateUpgradeAnalyticsEvent>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FabricateUpgradeAnalyticsEvent.__c>.NativeClassPtr);
				FabricateUpgradeAnalyticsEvent.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FabricateUpgradeAnalyticsEvent.__c>.NativeClassPtr, "<>9");
				FabricateUpgradeAnalyticsEvent.__c.NativeFieldInfoPtr___9__7_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FabricateUpgradeAnalyticsEvent.__c>.NativeClassPtr, "<>9__7_0");
				FabricateUpgradeAnalyticsEvent.__c.NativeFieldInfoPtr___9__7_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FabricateUpgradeAnalyticsEvent.__c>.NativeClassPtr, "<>9__7_1");
				FabricateUpgradeAnalyticsEvent.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FabricateUpgradeAnalyticsEvent.__c>.NativeClassPtr, 100699278);
				FabricateUpgradeAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__7_0_Internal_String_KeyValuePair_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FabricateUpgradeAnalyticsEvent.__c>.NativeClassPtr, 100699279);
				FabricateUpgradeAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__7_1_Internal_Object_KeyValuePair_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FabricateUpgradeAnalyticsEvent.__c>.NativeClassPtr, 100699280);
			}

			// Token: 0x0601A0A5 RID: 106661 RVA: 0x0060A818 File Offset: 0x00608A18
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FabricateUpgradeAnalyticsEvent.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FabricateUpgradeAnalyticsEvent.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601A0A6 RID: 106662 RVA: 0x0060A854 File Offset: 0x00608A54
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 365752, XrefRangeEnd = 365753, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _GetBody_b__7_0(KeyValuePair<string, Object> k)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(k));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FabricateUpgradeAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__7_0_Internal_String_KeyValuePair_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x0601A0A7 RID: 106663 RVA: 0x0060A8A4 File Offset: 0x00608AA4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 365753, XrefRangeEnd = 365754, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Object _GetBody_b__7_1(KeyValuePair<string, Object> v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(v));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FabricateUpgradeAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__7_1_Internal_Object_KeyValuePair_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}

			// Token: 0x0601A0A8 RID: 106664 RVA: 0x000D9662 File Offset: 0x000D7862
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x1700844D RID: 33869
			// (get) Token: 0x0601A0A9 RID: 106665 RVA: 0x0060A8FC File Offset: 0x00608AFC
			// (set) Token: 0x0601A0AA RID: 106666 RVA: 0x000D966B File Offset: 0x000D786B
			public unsafe static FabricateUpgradeAnalyticsEvent.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(FabricateUpgradeAnalyticsEvent.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<FabricateUpgradeAnalyticsEvent.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(FabricateUpgradeAnalyticsEvent.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700844E RID: 33870
			// (get) Token: 0x0601A0AB RID: 106667 RVA: 0x0060A924 File Offset: 0x00608B24
			// (set) Token: 0x0601A0AC RID: 106668 RVA: 0x000D967D File Offset: 0x000D787D
			public unsafe static Func<KeyValuePair<string, Object>, string> __9__7_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(FabricateUpgradeAnalyticsEvent.__c.NativeFieldInfoPtr___9__7_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<string, Object>, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(FabricateUpgradeAnalyticsEvent.__c.NativeFieldInfoPtr___9__7_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700844F RID: 33871
			// (get) Token: 0x0601A0AD RID: 106669 RVA: 0x0060A94C File Offset: 0x00608B4C
			// (set) Token: 0x0601A0AE RID: 106670 RVA: 0x000D968F File Offset: 0x000D788F
			public unsafe static Func<KeyValuePair<string, Object>, Object> __9__7_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(FabricateUpgradeAnalyticsEvent.__c.NativeFieldInfoPtr___9__7_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<string, Object>, Object>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(FabricateUpgradeAnalyticsEvent.__c.NativeFieldInfoPtr___9__7_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04010CB5 RID: 68789
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04010CB6 RID: 68790
			private static readonly IntPtr NativeFieldInfoPtr___9__7_0;

			// Token: 0x04010CB7 RID: 68791
			private static readonly IntPtr NativeFieldInfoPtr___9__7_1;

			// Token: 0x04010CB8 RID: 68792
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04010CB9 RID: 68793
			private static readonly IntPtr NativeMethodInfoPtr__GetBody_b__7_0_Internal_String_KeyValuePair_2_String_Object_0;

			// Token: 0x04010CBA RID: 68794
			private static readonly IntPtr NativeMethodInfoPtr__GetBody_b__7_1_Internal_Object_KeyValuePair_2_String_Object_0;
		}
	}
}
