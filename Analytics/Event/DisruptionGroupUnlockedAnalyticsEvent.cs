using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace Il2CppMonomiPark.SlimeRancher.Analytics.Event
{
	// Token: 0x02000DCD RID: 3533
	public class DisruptionGroupUnlockedAnalyticsEvent : Object
	{
		// Token: 0x0601223D RID: 74301 RVA: 0x0048FAEC File Offset: 0x0048DCEC
		// Note: this type is marked as 'beforefieldinit'.
		static DisruptionGroupUnlockedAnalyticsEvent()
		{
			Il2CppClassPointerStore<DisruptionGroupUnlockedAnalyticsEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Analytics.Event", "DisruptionGroupUnlockedAnalyticsEvent");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DisruptionGroupUnlockedAnalyticsEvent>.NativeClassPtr);
			DisruptionGroupUnlockedAnalyticsEvent.NativeFieldInfoPtr__disruptionGroup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DisruptionGroupUnlockedAnalyticsEvent>.NativeClassPtr, "_disruptionGroup");
			DisruptionGroupUnlockedAnalyticsEvent.NativeFieldInfoPtr__sceneAnalyticsEventData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DisruptionGroupUnlockedAnalyticsEvent>.NativeClassPtr, "_sceneAnalyticsEventData");
			DisruptionGroupUnlockedAnalyticsEvent.NativeFieldInfoPtr__playerLocationAnalyticsEventData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DisruptionGroupUnlockedAnalyticsEvent>.NativeClassPtr, "_playerLocationAnalyticsEventData");
			DisruptionGroupUnlockedAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DisruptionGroupUnlockedAnalyticsEvent>.NativeClassPtr, 100699168);
			DisruptionGroupUnlockedAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_String_SceneAnalyticsEventData_PlayerLocationAnalyticsEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DisruptionGroupUnlockedAnalyticsEvent>.NativeClassPtr, 100699169);
			DisruptionGroupUnlockedAnalyticsEvent.NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DisruptionGroupUnlockedAnalyticsEvent>.NativeClassPtr, 100699170);
			DisruptionGroupUnlockedAnalyticsEvent.NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DisruptionGroupUnlockedAnalyticsEvent>.NativeClassPtr, 100699171);
		}

		// Token: 0x0601223E RID: 74302 RVA: 0x0048FBA8 File Offset: 0x0048DDA8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 364292, RefRangeEnd = 364293, XrefRangeStart = 364272, XrefRangeEnd = 364292, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DisruptionGroupUnlockedAnalyticsEvent(string disruptionGroup) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DisruptionGroupUnlockedAnalyticsEvent>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(disruptionGroup);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DisruptionGroupUnlockedAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601223F RID: 74303 RVA: 0x0048FBF4 File Offset: 0x0048DDF4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 364293, XrefRangeEnd = 364308, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DisruptionGroupUnlockedAnalyticsEvent(string disruptionGroup, SceneAnalyticsEventData sceneAnalyticsEventData, PlayerLocationAnalyticsEventData playerLocationAnalyticsEventData) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DisruptionGroupUnlockedAnalyticsEvent>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(disruptionGroup);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sceneAnalyticsEventData);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(playerLocationAnalyticsEventData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DisruptionGroupUnlockedAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_String_SceneAnalyticsEventData_PlayerLocationAnalyticsEventData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06012240 RID: 74304 RVA: 0x0048FC64 File Offset: 0x0048DE64
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 364308, XrefRangeEnd = 364310, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual string GetName()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DisruptionGroupUnlockedAnalyticsEvent.NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06012241 RID: 74305 RVA: 0x0048FC9C File Offset: 0x0048DE9C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 364310, XrefRangeEnd = 364359, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Dictionary<string, Object> GetBody()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DisruptionGroupUnlockedAnalyticsEvent.NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Dictionary<string, Object>>(intPtr3) : null;
		}

		// Token: 0x06012242 RID: 74306 RVA: 0x0009A8A7 File Offset: 0x00098AA7
		public DisruptionGroupUnlockedAnalyticsEvent(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17005D75 RID: 23925
		// (get) Token: 0x06012243 RID: 74307 RVA: 0x0048FCDC File Offset: 0x0048DEDC
		// (set) Token: 0x06012244 RID: 74308 RVA: 0x0009A8B0 File Offset: 0x00098AB0
		public unsafe AnalyticsEventField<string> _disruptionGroup
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DisruptionGroupUnlockedAnalyticsEvent.NativeFieldInfoPtr__disruptionGroup);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DisruptionGroupUnlockedAnalyticsEvent.NativeFieldInfoPtr__disruptionGroup), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005D76 RID: 23926
		// (get) Token: 0x06012245 RID: 74309 RVA: 0x0048FD0C File Offset: 0x0048DF0C
		// (set) Token: 0x06012246 RID: 74310 RVA: 0x0009A8CF File Offset: 0x00098ACF
		public unsafe SceneAnalyticsEventData _sceneAnalyticsEventData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DisruptionGroupUnlockedAnalyticsEvent.NativeFieldInfoPtr__sceneAnalyticsEventData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SceneAnalyticsEventData>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DisruptionGroupUnlockedAnalyticsEvent.NativeFieldInfoPtr__sceneAnalyticsEventData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005D77 RID: 23927
		// (get) Token: 0x06012247 RID: 74311 RVA: 0x0048FD3C File Offset: 0x0048DF3C
		// (set) Token: 0x06012248 RID: 74312 RVA: 0x0009A8EE File Offset: 0x00098AEE
		public unsafe PlayerLocationAnalyticsEventData _playerLocationAnalyticsEventData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DisruptionGroupUnlockedAnalyticsEvent.NativeFieldInfoPtr__playerLocationAnalyticsEventData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PlayerLocationAnalyticsEventData>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DisruptionGroupUnlockedAnalyticsEvent.NativeFieldInfoPtr__playerLocationAnalyticsEventData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400BCC7 RID: 48327
		private static readonly IntPtr NativeFieldInfoPtr__disruptionGroup;

		// Token: 0x0400BCC8 RID: 48328
		private static readonly IntPtr NativeFieldInfoPtr__sceneAnalyticsEventData;

		// Token: 0x0400BCC9 RID: 48329
		private static readonly IntPtr NativeFieldInfoPtr__playerLocationAnalyticsEventData;

		// Token: 0x0400BCCA RID: 48330
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

		// Token: 0x0400BCCB RID: 48331
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_SceneAnalyticsEventData_PlayerLocationAnalyticsEventData_0;

		// Token: 0x0400BCCC RID: 48332
		private static readonly IntPtr NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0;

		// Token: 0x0400BCCD RID: 48333
		private static readonly IntPtr NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0;

		// Token: 0x0200190D RID: 6413
		[ObfuscatedName("MonomiPark.SlimeRancher.Analytics.Event.DisruptionGroupUnlockedAnalyticsEvent+<>c")]
		[Serializable]
		public sealed class __c : Object
		{
			// Token: 0x0601A015 RID: 106517 RVA: 0x00608D74 File Offset: 0x00606F74
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<DisruptionGroupUnlockedAnalyticsEvent.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DisruptionGroupUnlockedAnalyticsEvent>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DisruptionGroupUnlockedAnalyticsEvent.__c>.NativeClassPtr);
				DisruptionGroupUnlockedAnalyticsEvent.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DisruptionGroupUnlockedAnalyticsEvent.__c>.NativeClassPtr, "<>9");
				DisruptionGroupUnlockedAnalyticsEvent.__c.NativeFieldInfoPtr___9__6_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DisruptionGroupUnlockedAnalyticsEvent.__c>.NativeClassPtr, "<>9__6_0");
				DisruptionGroupUnlockedAnalyticsEvent.__c.NativeFieldInfoPtr___9__6_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DisruptionGroupUnlockedAnalyticsEvent.__c>.NativeClassPtr, "<>9__6_1");
				DisruptionGroupUnlockedAnalyticsEvent.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DisruptionGroupUnlockedAnalyticsEvent.__c>.NativeClassPtr, 100699173);
				DisruptionGroupUnlockedAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__6_0_Internal_String_KeyValuePair_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DisruptionGroupUnlockedAnalyticsEvent.__c>.NativeClassPtr, 100699174);
				DisruptionGroupUnlockedAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__6_1_Internal_Object_KeyValuePair_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DisruptionGroupUnlockedAnalyticsEvent.__c>.NativeClassPtr, 100699175);
			}

			// Token: 0x0601A016 RID: 106518 RVA: 0x00608E18 File Offset: 0x00607018
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DisruptionGroupUnlockedAnalyticsEvent.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DisruptionGroupUnlockedAnalyticsEvent.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601A017 RID: 106519 RVA: 0x00608E54 File Offset: 0x00607054
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 364270, XrefRangeEnd = 364271, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _GetBody_b__6_0(KeyValuePair<string, Object> k)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(k));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DisruptionGroupUnlockedAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__6_0_Internal_String_KeyValuePair_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x0601A018 RID: 106520 RVA: 0x00608EA4 File Offset: 0x006070A4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 364271, XrefRangeEnd = 364272, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Object _GetBody_b__6_1(KeyValuePair<string, Object> v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(v));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DisruptionGroupUnlockedAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__6_1_Internal_Object_KeyValuePair_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}

			// Token: 0x0601A019 RID: 106521 RVA: 0x000D932F File Offset: 0x000D752F
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17008426 RID: 33830
			// (get) Token: 0x0601A01A RID: 106522 RVA: 0x00608EFC File Offset: 0x006070FC
			// (set) Token: 0x0601A01B RID: 106523 RVA: 0x000D9338 File Offset: 0x000D7538
			public unsafe static DisruptionGroupUnlockedAnalyticsEvent.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(DisruptionGroupUnlockedAnalyticsEvent.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<DisruptionGroupUnlockedAnalyticsEvent.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DisruptionGroupUnlockedAnalyticsEvent.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17008427 RID: 33831
			// (get) Token: 0x0601A01C RID: 106524 RVA: 0x00608F24 File Offset: 0x00607124
			// (set) Token: 0x0601A01D RID: 106525 RVA: 0x000D934A File Offset: 0x000D754A
			public unsafe static Func<KeyValuePair<string, Object>, string> __9__6_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(DisruptionGroupUnlockedAnalyticsEvent.__c.NativeFieldInfoPtr___9__6_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<string, Object>, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DisruptionGroupUnlockedAnalyticsEvent.__c.NativeFieldInfoPtr___9__6_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17008428 RID: 33832
			// (get) Token: 0x0601A01E RID: 106526 RVA: 0x00608F4C File Offset: 0x0060714C
			// (set) Token: 0x0601A01F RID: 106527 RVA: 0x000D935C File Offset: 0x000D755C
			public unsafe static Func<KeyValuePair<string, Object>, Object> __9__6_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(DisruptionGroupUnlockedAnalyticsEvent.__c.NativeFieldInfoPtr___9__6_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<string, Object>, Object>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DisruptionGroupUnlockedAnalyticsEvent.__c.NativeFieldInfoPtr___9__6_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04010C67 RID: 68711
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04010C68 RID: 68712
			private static readonly IntPtr NativeFieldInfoPtr___9__6_0;

			// Token: 0x04010C69 RID: 68713
			private static readonly IntPtr NativeFieldInfoPtr___9__6_1;

			// Token: 0x04010C6A RID: 68714
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04010C6B RID: 68715
			private static readonly IntPtr NativeMethodInfoPtr__GetBody_b__6_0_Internal_String_KeyValuePair_2_String_Object_0;

			// Token: 0x04010C6C RID: 68716
			private static readonly IntPtr NativeMethodInfoPtr__GetBody_b__6_1_Internal_Object_KeyValuePair_2_String_Object_0;
		}
	}
}
