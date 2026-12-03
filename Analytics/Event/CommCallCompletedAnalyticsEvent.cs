using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace Il2CppMonomiPark.SlimeRancher.Analytics.Event
{
	// Token: 0x02000DC9 RID: 3529
	public class CommCallCompletedAnalyticsEvent : Object
	{
		// Token: 0x06012205 RID: 74245 RVA: 0x0048EEA4 File Offset: 0x0048D0A4
		// Note: this type is marked as 'beforefieldinit'.
		static CommCallCompletedAnalyticsEvent()
		{
			Il2CppClassPointerStore<CommCallCompletedAnalyticsEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Analytics.Event", "CommCallCompletedAnalyticsEvent");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CommCallCompletedAnalyticsEvent>.NativeClassPtr);
			CommCallCompletedAnalyticsEvent.NativeFieldInfoPtr__rancherName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CommCallCompletedAnalyticsEvent>.NativeClassPtr, "_rancherName");
			CommCallCompletedAnalyticsEvent.NativeFieldInfoPtr__convoName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CommCallCompletedAnalyticsEvent>.NativeClassPtr, "_convoName");
			CommCallCompletedAnalyticsEvent.NativeFieldInfoPtr__sceneAnalyticsEventData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CommCallCompletedAnalyticsEvent>.NativeClassPtr, "_sceneAnalyticsEventData");
			CommCallCompletedAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommCallCompletedAnalyticsEvent>.NativeClassPtr, 100699134);
			CommCallCompletedAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_String_String_SceneAnalyticsEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommCallCompletedAnalyticsEvent>.NativeClassPtr, 100699135);
			CommCallCompletedAnalyticsEvent.NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommCallCompletedAnalyticsEvent>.NativeClassPtr, 100699136);
			CommCallCompletedAnalyticsEvent.NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommCallCompletedAnalyticsEvent>.NativeClassPtr, 100699137);
		}

		// Token: 0x06012206 RID: 74246 RVA: 0x0048EF60 File Offset: 0x0048D160
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 363871, RefRangeEnd = 363872, XrefRangeStart = 363848, XrefRangeEnd = 363871, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CommCallCompletedAnalyticsEvent(string rancherName, string convoName) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CommCallCompletedAnalyticsEvent>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(rancherName);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(convoName);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommCallCompletedAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06012207 RID: 74247 RVA: 0x0048EFC0 File Offset: 0x0048D1C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 363872, XrefRangeEnd = 363894, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CommCallCompletedAnalyticsEvent(string rancherName, string convoName, SceneAnalyticsEventData sceneAnalyticsEventData) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CommCallCompletedAnalyticsEvent>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(rancherName);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(convoName);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sceneAnalyticsEventData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommCallCompletedAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_String_String_SceneAnalyticsEventData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06012208 RID: 74248 RVA: 0x0048F030 File Offset: 0x0048D230
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 363894, XrefRangeEnd = 363896, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual string GetName()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommCallCompletedAnalyticsEvent.NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06012209 RID: 74249 RVA: 0x0048F068 File Offset: 0x0048D268
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 363896, XrefRangeEnd = 363946, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Dictionary<string, Object> GetBody()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommCallCompletedAnalyticsEvent.NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Dictionary<string, Object>>(intPtr3) : null;
		}

		// Token: 0x0601220A RID: 74250 RVA: 0x0009A6B2 File Offset: 0x000988B2
		public CommCallCompletedAnalyticsEvent(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17005D66 RID: 23910
		// (get) Token: 0x0601220B RID: 74251 RVA: 0x0048F0A8 File Offset: 0x0048D2A8
		// (set) Token: 0x0601220C RID: 74252 RVA: 0x0009A6BB File Offset: 0x000988BB
		public unsafe AnalyticsEventField<string> _rancherName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CommCallCompletedAnalyticsEvent.NativeFieldInfoPtr__rancherName);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CommCallCompletedAnalyticsEvent.NativeFieldInfoPtr__rancherName), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005D67 RID: 23911
		// (get) Token: 0x0601220D RID: 74253 RVA: 0x0048F0D8 File Offset: 0x0048D2D8
		// (set) Token: 0x0601220E RID: 74254 RVA: 0x0009A6DA File Offset: 0x000988DA
		public unsafe AnalyticsEventField<string> _convoName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CommCallCompletedAnalyticsEvent.NativeFieldInfoPtr__convoName);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CommCallCompletedAnalyticsEvent.NativeFieldInfoPtr__convoName), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005D68 RID: 23912
		// (get) Token: 0x0601220F RID: 74255 RVA: 0x0048F108 File Offset: 0x0048D308
		// (set) Token: 0x06012210 RID: 74256 RVA: 0x0009A6F9 File Offset: 0x000988F9
		public unsafe SceneAnalyticsEventData _sceneAnalyticsEventData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CommCallCompletedAnalyticsEvent.NativeFieldInfoPtr__sceneAnalyticsEventData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SceneAnalyticsEventData>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CommCallCompletedAnalyticsEvent.NativeFieldInfoPtr__sceneAnalyticsEventData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400BCA6 RID: 48294
		private static readonly IntPtr NativeFieldInfoPtr__rancherName;

		// Token: 0x0400BCA7 RID: 48295
		private static readonly IntPtr NativeFieldInfoPtr__convoName;

		// Token: 0x0400BCA8 RID: 48296
		private static readonly IntPtr NativeFieldInfoPtr__sceneAnalyticsEventData;

		// Token: 0x0400BCA9 RID: 48297
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_String_0;

		// Token: 0x0400BCAA RID: 48298
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_String_SceneAnalyticsEventData_0;

		// Token: 0x0400BCAB RID: 48299
		private static readonly IntPtr NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0;

		// Token: 0x0400BCAC RID: 48300
		private static readonly IntPtr NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0;

		// Token: 0x02001909 RID: 6409
		[ObfuscatedName("MonomiPark.SlimeRancher.Analytics.Event.CommCallCompletedAnalyticsEvent+<>c")]
		[Serializable]
		public sealed class __c : Object
		{
			// Token: 0x06019FE9 RID: 106473 RVA: 0x00608574 File Offset: 0x00606774
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<CommCallCompletedAnalyticsEvent.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<CommCallCompletedAnalyticsEvent>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CommCallCompletedAnalyticsEvent.__c>.NativeClassPtr);
				CommCallCompletedAnalyticsEvent.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CommCallCompletedAnalyticsEvent.__c>.NativeClassPtr, "<>9");
				CommCallCompletedAnalyticsEvent.__c.NativeFieldInfoPtr___9__6_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CommCallCompletedAnalyticsEvent.__c>.NativeClassPtr, "<>9__6_0");
				CommCallCompletedAnalyticsEvent.__c.NativeFieldInfoPtr___9__6_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CommCallCompletedAnalyticsEvent.__c>.NativeClassPtr, "<>9__6_1");
				CommCallCompletedAnalyticsEvent.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommCallCompletedAnalyticsEvent.__c>.NativeClassPtr, 100699139);
				CommCallCompletedAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__6_0_Internal_String_KeyValuePair_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommCallCompletedAnalyticsEvent.__c>.NativeClassPtr, 100699140);
				CommCallCompletedAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__6_1_Internal_Object_KeyValuePair_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommCallCompletedAnalyticsEvent.__c>.NativeClassPtr, 100699141);
			}

			// Token: 0x06019FEA RID: 106474 RVA: 0x00608618 File Offset: 0x00606818
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CommCallCompletedAnalyticsEvent.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommCallCompletedAnalyticsEvent.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019FEB RID: 106475 RVA: 0x00608654 File Offset: 0x00606854
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 363846, XrefRangeEnd = 363847, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _GetBody_b__6_0(KeyValuePair<string, Object> k)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(k));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommCallCompletedAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__6_0_Internal_String_KeyValuePair_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x06019FEC RID: 106476 RVA: 0x006086A4 File Offset: 0x006068A4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 363847, XrefRangeEnd = 363848, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Object _GetBody_b__6_1(KeyValuePair<string, Object> v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(v));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommCallCompletedAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__6_1_Internal_Object_KeyValuePair_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}

			// Token: 0x06019FED RID: 106477 RVA: 0x000D9233 File Offset: 0x000D7433
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x1700841A RID: 33818
			// (get) Token: 0x06019FEE RID: 106478 RVA: 0x006086FC File Offset: 0x006068FC
			// (set) Token: 0x06019FEF RID: 106479 RVA: 0x000D923C File Offset: 0x000D743C
			public unsafe static CommCallCompletedAnalyticsEvent.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(CommCallCompletedAnalyticsEvent.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CommCallCompletedAnalyticsEvent.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(CommCallCompletedAnalyticsEvent.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700841B RID: 33819
			// (get) Token: 0x06019FF0 RID: 106480 RVA: 0x00608724 File Offset: 0x00606924
			// (set) Token: 0x06019FF1 RID: 106481 RVA: 0x000D924E File Offset: 0x000D744E
			public unsafe static Func<KeyValuePair<string, Object>, string> __9__6_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(CommCallCompletedAnalyticsEvent.__c.NativeFieldInfoPtr___9__6_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<string, Object>, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(CommCallCompletedAnalyticsEvent.__c.NativeFieldInfoPtr___9__6_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700841C RID: 33820
			// (get) Token: 0x06019FF2 RID: 106482 RVA: 0x0060874C File Offset: 0x0060694C
			// (set) Token: 0x06019FF3 RID: 106483 RVA: 0x000D9260 File Offset: 0x000D7460
			public unsafe static Func<KeyValuePair<string, Object>, Object> __9__6_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(CommCallCompletedAnalyticsEvent.__c.NativeFieldInfoPtr___9__6_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<string, Object>, Object>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(CommCallCompletedAnalyticsEvent.__c.NativeFieldInfoPtr___9__6_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04010C4F RID: 68687
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04010C50 RID: 68688
			private static readonly IntPtr NativeFieldInfoPtr___9__6_0;

			// Token: 0x04010C51 RID: 68689
			private static readonly IntPtr NativeFieldInfoPtr___9__6_1;

			// Token: 0x04010C52 RID: 68690
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04010C53 RID: 68691
			private static readonly IntPtr NativeMethodInfoPtr__GetBody_b__6_0_Internal_String_KeyValuePair_2_String_Object_0;

			// Token: 0x04010C54 RID: 68692
			private static readonly IntPtr NativeMethodInfoPtr__GetBody_b__6_1_Internal_Object_KeyValuePair_2_String_Object_0;
		}
	}
}
