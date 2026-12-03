using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.Analytics.Event
{
	// Token: 0x02000DF0 RID: 3568
	public class PlayerDeathAnalyticsEvent : Il2CppSystem.Object
	{
		// Token: 0x060123D6 RID: 74710 RVA: 0x00495074 File Offset: 0x00493274
		// Note: this type is marked as 'beforefieldinit'.
		static PlayerDeathAnalyticsEvent()
		{
			Il2CppClassPointerStore<PlayerDeathAnalyticsEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Analytics.Event", "PlayerDeathAnalyticsEvent");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PlayerDeathAnalyticsEvent>.NativeClassPtr);
			PlayerDeathAnalyticsEvent.NativeFieldInfoPtr__damageType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerDeathAnalyticsEvent>.NativeClassPtr, "_damageType");
			PlayerDeathAnalyticsEvent.NativeFieldInfoPtr__damageObject = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerDeathAnalyticsEvent>.NativeClassPtr, "_damageObject");
			PlayerDeathAnalyticsEvent.NativeFieldInfoPtr__hasInventory = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerDeathAnalyticsEvent>.NativeClassPtr, "_hasInventory");
			PlayerDeathAnalyticsEvent.NativeFieldInfoPtr__playerPosition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerDeathAnalyticsEvent>.NativeClassPtr, "_playerPosition");
			PlayerDeathAnalyticsEvent.NativeFieldInfoPtr__sceneAnalyticsEventData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerDeathAnalyticsEvent>.NativeClassPtr, "_sceneAnalyticsEventData");
			PlayerDeathAnalyticsEvent.NativeFieldInfoPtr__playerLocationAnalyticsEventData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerDeathAnalyticsEvent>.NativeClassPtr, "_playerLocationAnalyticsEventData");
			PlayerDeathAnalyticsEvent.NativeFieldInfoPtr__weatherAnalyticsEventData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerDeathAnalyticsEvent>.NativeClassPtr, "_weatherAnalyticsEventData");
			PlayerDeathAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_String_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerDeathAnalyticsEvent>.NativeClassPtr, 100699390);
			PlayerDeathAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_String_String_Boolean_Vector3_SceneAnalyticsEventData_PlayerLocationAnalyticsEventData_WeatherAnalyticsEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerDeathAnalyticsEvent>.NativeClassPtr, 100699391);
			PlayerDeathAnalyticsEvent.NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerDeathAnalyticsEvent>.NativeClassPtr, 100699392);
			PlayerDeathAnalyticsEvent.NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerDeathAnalyticsEvent>.NativeClassPtr, 100699393);
		}

		// Token: 0x060123D7 RID: 74711 RVA: 0x00495180 File Offset: 0x00493380
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 367211, RefRangeEnd = 367213, XrefRangeStart = 367148, XrefRangeEnd = 367211, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PlayerDeathAnalyticsEvent(string damageType, string damageObject, bool hasInventory) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PlayerDeathAnalyticsEvent>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(damageType);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(damageObject);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref hasInventory;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerDeathAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_String_String_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060123D8 RID: 74712 RVA: 0x004951EC File Offset: 0x004933EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 367213, XrefRangeEnd = 367256, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PlayerDeathAnalyticsEvent(string damageType, string damageObject, bool hasInventory, Vector3 playerPosition, SceneAnalyticsEventData sceneAnalyticsEventData, PlayerLocationAnalyticsEventData playerLocationAnalyticsEventData, WeatherAnalyticsEventData weatherAnalyticsEventData) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PlayerDeathAnalyticsEvent>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(damageType);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(damageObject);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref hasInventory;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref playerPosition;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sceneAnalyticsEventData);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(playerLocationAnalyticsEventData);
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weatherAnalyticsEventData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerDeathAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_String_String_Boolean_Vector3_SceneAnalyticsEventData_PlayerLocationAnalyticsEventData_WeatherAnalyticsEventData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060123D9 RID: 74713 RVA: 0x004952A0 File Offset: 0x004934A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 367256, XrefRangeEnd = 367258, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual string GetName()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerDeathAnalyticsEvent.NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060123DA RID: 74714 RVA: 0x004952D8 File Offset: 0x004934D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 367258, XrefRangeEnd = 367322, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Dictionary<string, Il2CppSystem.Object> GetBody()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerDeathAnalyticsEvent.NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Dictionary<string, Il2CppSystem.Object>>(intPtr3) : null;
		}

		// Token: 0x060123DB RID: 74715 RVA: 0x0009B71E File Offset: 0x0009991E
		public PlayerDeathAnalyticsEvent(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17005DE3 RID: 24035
		// (get) Token: 0x060123DC RID: 74716 RVA: 0x00495318 File Offset: 0x00493518
		// (set) Token: 0x060123DD RID: 74717 RVA: 0x0009B727 File Offset: 0x00099927
		public unsafe AnalyticsEventField<string> _damageType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerDeathAnalyticsEvent.NativeFieldInfoPtr__damageType);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerDeathAnalyticsEvent.NativeFieldInfoPtr__damageType), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005DE4 RID: 24036
		// (get) Token: 0x060123DE RID: 74718 RVA: 0x00495348 File Offset: 0x00493548
		// (set) Token: 0x060123DF RID: 74719 RVA: 0x0009B746 File Offset: 0x00099946
		public unsafe AnalyticsEventField<string> _damageObject
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerDeathAnalyticsEvent.NativeFieldInfoPtr__damageObject);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerDeathAnalyticsEvent.NativeFieldInfoPtr__damageObject), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005DE5 RID: 24037
		// (get) Token: 0x060123E0 RID: 74720 RVA: 0x00495378 File Offset: 0x00493578
		// (set) Token: 0x060123E1 RID: 74721 RVA: 0x0009B765 File Offset: 0x00099965
		public unsafe AnalyticsEventField<bool> _hasInventory
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerDeathAnalyticsEvent.NativeFieldInfoPtr__hasInventory);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<bool>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerDeathAnalyticsEvent.NativeFieldInfoPtr__hasInventory), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005DE6 RID: 24038
		// (get) Token: 0x060123E2 RID: 74722 RVA: 0x004953A8 File Offset: 0x004935A8
		// (set) Token: 0x060123E3 RID: 74723 RVA: 0x0009B784 File Offset: 0x00099984
		public unsafe AnalyticsEventField<string> _playerPosition
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerDeathAnalyticsEvent.NativeFieldInfoPtr__playerPosition);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerDeathAnalyticsEvent.NativeFieldInfoPtr__playerPosition), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005DE7 RID: 24039
		// (get) Token: 0x060123E4 RID: 74724 RVA: 0x004953D8 File Offset: 0x004935D8
		// (set) Token: 0x060123E5 RID: 74725 RVA: 0x0009B7A3 File Offset: 0x000999A3
		public unsafe SceneAnalyticsEventData _sceneAnalyticsEventData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerDeathAnalyticsEvent.NativeFieldInfoPtr__sceneAnalyticsEventData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SceneAnalyticsEventData>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerDeathAnalyticsEvent.NativeFieldInfoPtr__sceneAnalyticsEventData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005DE8 RID: 24040
		// (get) Token: 0x060123E6 RID: 74726 RVA: 0x00495408 File Offset: 0x00493608
		// (set) Token: 0x060123E7 RID: 74727 RVA: 0x0009B7C2 File Offset: 0x000999C2
		public unsafe PlayerLocationAnalyticsEventData _playerLocationAnalyticsEventData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerDeathAnalyticsEvent.NativeFieldInfoPtr__playerLocationAnalyticsEventData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PlayerLocationAnalyticsEventData>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerDeathAnalyticsEvent.NativeFieldInfoPtr__playerLocationAnalyticsEventData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005DE9 RID: 24041
		// (get) Token: 0x060123E8 RID: 74728 RVA: 0x00495438 File Offset: 0x00493638
		// (set) Token: 0x060123E9 RID: 74729 RVA: 0x0009B7E1 File Offset: 0x000999E1
		public unsafe WeatherAnalyticsEventData _weatherAnalyticsEventData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerDeathAnalyticsEvent.NativeFieldInfoPtr__weatherAnalyticsEventData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<WeatherAnalyticsEventData>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerDeathAnalyticsEvent.NativeFieldInfoPtr__weatherAnalyticsEventData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400BDB2 RID: 48562
		private static readonly IntPtr NativeFieldInfoPtr__damageType;

		// Token: 0x0400BDB3 RID: 48563
		private static readonly IntPtr NativeFieldInfoPtr__damageObject;

		// Token: 0x0400BDB4 RID: 48564
		private static readonly IntPtr NativeFieldInfoPtr__hasInventory;

		// Token: 0x0400BDB5 RID: 48565
		private static readonly IntPtr NativeFieldInfoPtr__playerPosition;

		// Token: 0x0400BDB6 RID: 48566
		private static readonly IntPtr NativeFieldInfoPtr__sceneAnalyticsEventData;

		// Token: 0x0400BDB7 RID: 48567
		private static readonly IntPtr NativeFieldInfoPtr__playerLocationAnalyticsEventData;

		// Token: 0x0400BDB8 RID: 48568
		private static readonly IntPtr NativeFieldInfoPtr__weatherAnalyticsEventData;

		// Token: 0x0400BDB9 RID: 48569
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_String_Boolean_0;

		// Token: 0x0400BDBA RID: 48570
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_String_Boolean_Vector3_SceneAnalyticsEventData_PlayerLocationAnalyticsEventData_WeatherAnalyticsEventData_0;

		// Token: 0x0400BDBB RID: 48571
		private static readonly IntPtr NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0;

		// Token: 0x0400BDBC RID: 48572
		private static readonly IntPtr NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0;

		// Token: 0x02001927 RID: 6439
		[ObfuscatedName("MonomiPark.SlimeRancher.Analytics.Event.PlayerDeathAnalyticsEvent+<>c")]
		[Serializable]
		public sealed class __c : Il2CppSystem.Object
		{
			// Token: 0x0601A128 RID: 106792 RVA: 0x0060BF74 File Offset: 0x0060A174
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<PlayerDeathAnalyticsEvent.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<PlayerDeathAnalyticsEvent>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PlayerDeathAnalyticsEvent.__c>.NativeClassPtr);
				PlayerDeathAnalyticsEvent.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerDeathAnalyticsEvent.__c>.NativeClassPtr, "<>9");
				PlayerDeathAnalyticsEvent.__c.NativeFieldInfoPtr___9__10_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerDeathAnalyticsEvent.__c>.NativeClassPtr, "<>9__10_0");
				PlayerDeathAnalyticsEvent.__c.NativeFieldInfoPtr___9__10_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerDeathAnalyticsEvent.__c>.NativeClassPtr, "<>9__10_1");
				PlayerDeathAnalyticsEvent.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerDeathAnalyticsEvent.__c>.NativeClassPtr, 100699395);
				PlayerDeathAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__10_0_Internal_String_KeyValuePair_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerDeathAnalyticsEvent.__c>.NativeClassPtr, 100699396);
				PlayerDeathAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__10_1_Internal_Object_KeyValuePair_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerDeathAnalyticsEvent.__c>.NativeClassPtr, 100699397);
			}

			// Token: 0x0601A129 RID: 106793 RVA: 0x0060C018 File Offset: 0x0060A218
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PlayerDeathAnalyticsEvent.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerDeathAnalyticsEvent.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601A12A RID: 106794 RVA: 0x0060C054 File Offset: 0x0060A254
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 367146, XrefRangeEnd = 367147, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _GetBody_b__10_0(KeyValuePair<string, Il2CppSystem.Object> k)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(k));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerDeathAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__10_0_Internal_String_KeyValuePair_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x0601A12B RID: 106795 RVA: 0x0060C0A4 File Offset: 0x0060A2A4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 367147, XrefRangeEnd = 367148, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Il2CppSystem.Object _GetBody_b__10_1(KeyValuePair<string, Il2CppSystem.Object> v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(v));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerDeathAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__10_1_Internal_Object_KeyValuePair_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppSystem.Object>(intPtr3) : null;
			}

			// Token: 0x0601A12C RID: 106796 RVA: 0x000D9956 File Offset: 0x000D7B56
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17008471 RID: 33905
			// (get) Token: 0x0601A12D RID: 106797 RVA: 0x0060C0FC File Offset: 0x0060A2FC
			// (set) Token: 0x0601A12E RID: 106798 RVA: 0x000D995F File Offset: 0x000D7B5F
			public unsafe static PlayerDeathAnalyticsEvent.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerDeathAnalyticsEvent.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<PlayerDeathAnalyticsEvent.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerDeathAnalyticsEvent.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17008472 RID: 33906
			// (get) Token: 0x0601A12F RID: 106799 RVA: 0x0060C124 File Offset: 0x0060A324
			// (set) Token: 0x0601A130 RID: 106800 RVA: 0x000D9971 File Offset: 0x000D7B71
			public unsafe static Func<KeyValuePair<string, Il2CppSystem.Object>, string> __9__10_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerDeathAnalyticsEvent.__c.NativeFieldInfoPtr___9__10_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<string, Il2CppSystem.Object>, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerDeathAnalyticsEvent.__c.NativeFieldInfoPtr___9__10_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17008473 RID: 33907
			// (get) Token: 0x0601A131 RID: 106801 RVA: 0x0060C14C File Offset: 0x0060A34C
			// (set) Token: 0x0601A132 RID: 106802 RVA: 0x000D9983 File Offset: 0x000D7B83
			public unsafe static Func<KeyValuePair<string, Il2CppSystem.Object>, Il2CppSystem.Object> __9__10_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerDeathAnalyticsEvent.__c.NativeFieldInfoPtr___9__10_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<string, Il2CppSystem.Object>, Il2CppSystem.Object>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerDeathAnalyticsEvent.__c.NativeFieldInfoPtr___9__10_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04010D06 RID: 68870
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04010D07 RID: 68871
			private static readonly IntPtr NativeFieldInfoPtr___9__10_0;

			// Token: 0x04010D08 RID: 68872
			private static readonly IntPtr NativeFieldInfoPtr___9__10_1;

			// Token: 0x04010D09 RID: 68873
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04010D0A RID: 68874
			private static readonly IntPtr NativeMethodInfoPtr__GetBody_b__10_0_Internal_String_KeyValuePair_2_String_Object_0;

			// Token: 0x04010D0B RID: 68875
			private static readonly IntPtr NativeMethodInfoPtr__GetBody_b__10_1_Internal_Object_KeyValuePair_2_String_Object_0;
		}
	}
}
