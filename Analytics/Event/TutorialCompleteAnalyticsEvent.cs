using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.Analytics.Event
{
	// Token: 0x02000E0F RID: 3599
	public class TutorialCompleteAnalyticsEvent : Il2CppSystem.Object
	{
		// Token: 0x0601258B RID: 75147 RVA: 0x0049A8D0 File Offset: 0x00498AD0
		// Note: this type is marked as 'beforefieldinit'.
		static TutorialCompleteAnalyticsEvent()
		{
			Il2CppClassPointerStore<TutorialCompleteAnalyticsEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Analytics.Event", "TutorialCompleteAnalyticsEvent");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TutorialCompleteAnalyticsEvent>.NativeClassPtr);
			TutorialCompleteAnalyticsEvent.NativeFieldInfoPtr__name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TutorialCompleteAnalyticsEvent>.NativeClassPtr, "_name");
			TutorialCompleteAnalyticsEvent.NativeFieldInfoPtr__playerPosition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TutorialCompleteAnalyticsEvent>.NativeClassPtr, "_playerPosition");
			TutorialCompleteAnalyticsEvent.NativeFieldInfoPtr__sceneAnalyticsEventData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TutorialCompleteAnalyticsEvent>.NativeClassPtr, "_sceneAnalyticsEventData");
			TutorialCompleteAnalyticsEvent.NativeFieldInfoPtr__playerLocationAnalyticsEventData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TutorialCompleteAnalyticsEvent>.NativeClassPtr, "_playerLocationAnalyticsEventData");
			TutorialCompleteAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TutorialCompleteAnalyticsEvent>.NativeClassPtr, 100699585);
			TutorialCompleteAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_String_Vector3_SceneAnalyticsEventData_PlayerLocationAnalyticsEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TutorialCompleteAnalyticsEvent>.NativeClassPtr, 100699586);
			TutorialCompleteAnalyticsEvent.NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TutorialCompleteAnalyticsEvent>.NativeClassPtr, 100699587);
			TutorialCompleteAnalyticsEvent.NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TutorialCompleteAnalyticsEvent>.NativeClassPtr, 100699588);
		}

		// Token: 0x0601258C RID: 75148 RVA: 0x0049A9A0 File Offset: 0x00498BA0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 370390, RefRangeEnd = 370392, XrefRangeStart = 370350, XrefRangeEnd = 370390, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TutorialCompleteAnalyticsEvent(string tutorialName) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TutorialCompleteAnalyticsEvent>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(tutorialName);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TutorialCompleteAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601258D RID: 75149 RVA: 0x0049A9EC File Offset: 0x00498BEC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 370392, XrefRangeEnd = 370416, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TutorialCompleteAnalyticsEvent(string name, Vector3 playerPosition, SceneAnalyticsEventData sceneAnalyticsEventData, PlayerLocationAnalyticsEventData playerLocationAnalyticsEventData) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TutorialCompleteAnalyticsEvent>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref playerPosition;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sceneAnalyticsEventData);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(playerLocationAnalyticsEventData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TutorialCompleteAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_String_Vector3_SceneAnalyticsEventData_PlayerLocationAnalyticsEventData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601258E RID: 75150 RVA: 0x0049AA6C File Offset: 0x00498C6C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 370416, XrefRangeEnd = 370418, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual string GetName()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TutorialCompleteAnalyticsEvent.NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0601258F RID: 75151 RVA: 0x0049AAA4 File Offset: 0x00498CA4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 370418, XrefRangeEnd = 370471, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Dictionary<string, Il2CppSystem.Object> GetBody()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TutorialCompleteAnalyticsEvent.NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Dictionary<string, Il2CppSystem.Object>>(intPtr3) : null;
		}

		// Token: 0x06012590 RID: 75152 RVA: 0x0009C77C File Offset: 0x0009A97C
		public TutorialCompleteAnalyticsEvent(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17005E62 RID: 24162
		// (get) Token: 0x06012591 RID: 75153 RVA: 0x0049AAE4 File Offset: 0x00498CE4
		// (set) Token: 0x06012592 RID: 75154 RVA: 0x0009C785 File Offset: 0x0009A985
		public unsafe AnalyticsEventField<string> _name
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TutorialCompleteAnalyticsEvent.NativeFieldInfoPtr__name);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TutorialCompleteAnalyticsEvent.NativeFieldInfoPtr__name), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005E63 RID: 24163
		// (get) Token: 0x06012593 RID: 75155 RVA: 0x0049AB14 File Offset: 0x00498D14
		// (set) Token: 0x06012594 RID: 75156 RVA: 0x0009C7A4 File Offset: 0x0009A9A4
		public unsafe AnalyticsEventField<string> _playerPosition
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TutorialCompleteAnalyticsEvent.NativeFieldInfoPtr__playerPosition);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TutorialCompleteAnalyticsEvent.NativeFieldInfoPtr__playerPosition), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005E64 RID: 24164
		// (get) Token: 0x06012595 RID: 75157 RVA: 0x0049AB44 File Offset: 0x00498D44
		// (set) Token: 0x06012596 RID: 75158 RVA: 0x0009C7C3 File Offset: 0x0009A9C3
		public unsafe SceneAnalyticsEventData _sceneAnalyticsEventData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TutorialCompleteAnalyticsEvent.NativeFieldInfoPtr__sceneAnalyticsEventData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SceneAnalyticsEventData>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TutorialCompleteAnalyticsEvent.NativeFieldInfoPtr__sceneAnalyticsEventData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005E65 RID: 24165
		// (get) Token: 0x06012597 RID: 75159 RVA: 0x0049AB74 File Offset: 0x00498D74
		// (set) Token: 0x06012598 RID: 75160 RVA: 0x0009C7E2 File Offset: 0x0009A9E2
		public unsafe PlayerLocationAnalyticsEventData _playerLocationAnalyticsEventData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TutorialCompleteAnalyticsEvent.NativeFieldInfoPtr__playerLocationAnalyticsEventData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PlayerLocationAnalyticsEventData>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TutorialCompleteAnalyticsEvent.NativeFieldInfoPtr__playerLocationAnalyticsEventData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400BEAA RID: 48810
		private static readonly IntPtr NativeFieldInfoPtr__name;

		// Token: 0x0400BEAB RID: 48811
		private static readonly IntPtr NativeFieldInfoPtr__playerPosition;

		// Token: 0x0400BEAC RID: 48812
		private static readonly IntPtr NativeFieldInfoPtr__sceneAnalyticsEventData;

		// Token: 0x0400BEAD RID: 48813
		private static readonly IntPtr NativeFieldInfoPtr__playerLocationAnalyticsEventData;

		// Token: 0x0400BEAE RID: 48814
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

		// Token: 0x0400BEAF RID: 48815
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_Vector3_SceneAnalyticsEventData_PlayerLocationAnalyticsEventData_0;

		// Token: 0x0400BEB0 RID: 48816
		private static readonly IntPtr NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0;

		// Token: 0x0400BEB1 RID: 48817
		private static readonly IntPtr NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0;

		// Token: 0x02001939 RID: 6457
		[ObfuscatedName("MonomiPark.SlimeRancher.Analytics.Event.TutorialCompleteAnalyticsEvent+<>c")]
		[Serializable]
		public sealed class __c : Il2CppSystem.Object
		{
			// Token: 0x0601A1EE RID: 106990 RVA: 0x0060E374 File Offset: 0x0060C574
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<TutorialCompleteAnalyticsEvent.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TutorialCompleteAnalyticsEvent>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TutorialCompleteAnalyticsEvent.__c>.NativeClassPtr);
				TutorialCompleteAnalyticsEvent.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TutorialCompleteAnalyticsEvent.__c>.NativeClassPtr, "<>9");
				TutorialCompleteAnalyticsEvent.__c.NativeFieldInfoPtr___9__7_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TutorialCompleteAnalyticsEvent.__c>.NativeClassPtr, "<>9__7_0");
				TutorialCompleteAnalyticsEvent.__c.NativeFieldInfoPtr___9__7_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TutorialCompleteAnalyticsEvent.__c>.NativeClassPtr, "<>9__7_1");
				TutorialCompleteAnalyticsEvent.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TutorialCompleteAnalyticsEvent.__c>.NativeClassPtr, 100699590);
				TutorialCompleteAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__7_0_Internal_String_KeyValuePair_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TutorialCompleteAnalyticsEvent.__c>.NativeClassPtr, 100699591);
				TutorialCompleteAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__7_1_Internal_Object_KeyValuePair_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TutorialCompleteAnalyticsEvent.__c>.NativeClassPtr, 100699592);
			}

			// Token: 0x0601A1EF RID: 106991 RVA: 0x0060E418 File Offset: 0x0060C618
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TutorialCompleteAnalyticsEvent.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TutorialCompleteAnalyticsEvent.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601A1F0 RID: 106992 RVA: 0x0060E454 File Offset: 0x0060C654
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 370348, XrefRangeEnd = 370349, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _GetBody_b__7_0(KeyValuePair<string, Il2CppSystem.Object> k)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(k));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TutorialCompleteAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__7_0_Internal_String_KeyValuePair_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x0601A1F1 RID: 106993 RVA: 0x0060E4A4 File Offset: 0x0060C6A4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 370349, XrefRangeEnd = 370350, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Il2CppSystem.Object _GetBody_b__7_1(KeyValuePair<string, Il2CppSystem.Object> v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(v));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TutorialCompleteAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__7_1_Internal_Object_KeyValuePair_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppSystem.Object>(intPtr3) : null;
			}

			// Token: 0x0601A1F2 RID: 106994 RVA: 0x000D9DC4 File Offset: 0x000D7FC4
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x170084A7 RID: 33959
			// (get) Token: 0x0601A1F3 RID: 106995 RVA: 0x0060E4FC File Offset: 0x0060C6FC
			// (set) Token: 0x0601A1F4 RID: 106996 RVA: 0x000D9DCD File Offset: 0x000D7FCD
			public unsafe static TutorialCompleteAnalyticsEvent.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(TutorialCompleteAnalyticsEvent.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TutorialCompleteAnalyticsEvent.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(TutorialCompleteAnalyticsEvent.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170084A8 RID: 33960
			// (get) Token: 0x0601A1F5 RID: 106997 RVA: 0x0060E524 File Offset: 0x0060C724
			// (set) Token: 0x0601A1F6 RID: 106998 RVA: 0x000D9DDF File Offset: 0x000D7FDF
			public unsafe static Func<KeyValuePair<string, Il2CppSystem.Object>, string> __9__7_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(TutorialCompleteAnalyticsEvent.__c.NativeFieldInfoPtr___9__7_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<string, Il2CppSystem.Object>, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(TutorialCompleteAnalyticsEvent.__c.NativeFieldInfoPtr___9__7_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170084A9 RID: 33961
			// (get) Token: 0x0601A1F7 RID: 106999 RVA: 0x0060E54C File Offset: 0x0060C74C
			// (set) Token: 0x0601A1F8 RID: 107000 RVA: 0x000D9DF1 File Offset: 0x000D7FF1
			public unsafe static Func<KeyValuePair<string, Il2CppSystem.Object>, Il2CppSystem.Object> __9__7_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(TutorialCompleteAnalyticsEvent.__c.NativeFieldInfoPtr___9__7_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<string, Il2CppSystem.Object>, Il2CppSystem.Object>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(TutorialCompleteAnalyticsEvent.__c.NativeFieldInfoPtr___9__7_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04010D72 RID: 68978
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04010D73 RID: 68979
			private static readonly IntPtr NativeFieldInfoPtr___9__7_0;

			// Token: 0x04010D74 RID: 68980
			private static readonly IntPtr NativeFieldInfoPtr___9__7_1;

			// Token: 0x04010D75 RID: 68981
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04010D76 RID: 68982
			private static readonly IntPtr NativeMethodInfoPtr__GetBody_b__7_0_Internal_String_KeyValuePair_2_String_Object_0;

			// Token: 0x04010D77 RID: 68983
			private static readonly IntPtr NativeMethodInfoPtr__GetBody_b__7_1_Internal_Object_KeyValuePair_2_String_Object_0;
		}
	}
}
