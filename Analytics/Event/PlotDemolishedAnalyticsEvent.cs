using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace Il2CppMonomiPark.SlimeRancher.Analytics.Event
{
	// Token: 0x02000DF6 RID: 3574
	public class PlotDemolishedAnalyticsEvent : Object
	{
		// Token: 0x06012425 RID: 74789 RVA: 0x00496120 File Offset: 0x00494320
		// Note: this type is marked as 'beforefieldinit'.
		static PlotDemolishedAnalyticsEvent()
		{
			Il2CppClassPointerStore<PlotDemolishedAnalyticsEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Analytics.Event", "PlotDemolishedAnalyticsEvent");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PlotDemolishedAnalyticsEvent>.NativeClassPtr);
			PlotDemolishedAnalyticsEvent.NativeFieldInfoPtr__spendId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlotDemolishedAnalyticsEvent>.NativeClassPtr, "_spendId");
			PlotDemolishedAnalyticsEvent.NativeFieldInfoPtr__sceneAnalyticsEventData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlotDemolishedAnalyticsEvent>.NativeClassPtr, "_sceneAnalyticsEventData");
			PlotDemolishedAnalyticsEvent.NativeFieldInfoPtr__playerLocationAnalyticsEventData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlotDemolishedAnalyticsEvent>.NativeClassPtr, "_playerLocationAnalyticsEventData");
			PlotDemolishedAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlotDemolishedAnalyticsEvent>.NativeClassPtr, 100699431);
			PlotDemolishedAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_String_SceneAnalyticsEventData_PlayerLocationAnalyticsEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlotDemolishedAnalyticsEvent>.NativeClassPtr, 100699432);
			PlotDemolishedAnalyticsEvent.NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlotDemolishedAnalyticsEvent>.NativeClassPtr, 100699433);
			PlotDemolishedAnalyticsEvent.NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlotDemolishedAnalyticsEvent>.NativeClassPtr, 100699434);
		}

		// Token: 0x06012426 RID: 74790 RVA: 0x004961DC File Offset: 0x004943DC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 367845, RefRangeEnd = 367847, XrefRangeStart = 367825, XrefRangeEnd = 367845, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PlotDemolishedAnalyticsEvent(string spendId) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PlotDemolishedAnalyticsEvent>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(spendId);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlotDemolishedAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06012427 RID: 74791 RVA: 0x00496228 File Offset: 0x00494428
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 367847, XrefRangeEnd = 367862, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PlotDemolishedAnalyticsEvent(string spendId, SceneAnalyticsEventData sceneAnalyticsEventData, PlayerLocationAnalyticsEventData playerLocationAnalyticsEventData) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PlotDemolishedAnalyticsEvent>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(spendId);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sceneAnalyticsEventData);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(playerLocationAnalyticsEventData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlotDemolishedAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_String_SceneAnalyticsEventData_PlayerLocationAnalyticsEventData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06012428 RID: 74792 RVA: 0x00496298 File Offset: 0x00494498
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 367862, XrefRangeEnd = 367864, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual string GetName()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlotDemolishedAnalyticsEvent.NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06012429 RID: 74793 RVA: 0x004962D0 File Offset: 0x004944D0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 367864, XrefRangeEnd = 367913, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Dictionary<string, Object> GetBody()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlotDemolishedAnalyticsEvent.NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Dictionary<string, Object>>(intPtr3) : null;
		}

		// Token: 0x0601242A RID: 74794 RVA: 0x0009B9DF File Offset: 0x00099BDF
		public PlotDemolishedAnalyticsEvent(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17005DF8 RID: 24056
		// (get) Token: 0x0601242B RID: 74795 RVA: 0x00496310 File Offset: 0x00494510
		// (set) Token: 0x0601242C RID: 74796 RVA: 0x0009B9E8 File Offset: 0x00099BE8
		public unsafe AnalyticsEventField<string> _spendId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlotDemolishedAnalyticsEvent.NativeFieldInfoPtr__spendId);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlotDemolishedAnalyticsEvent.NativeFieldInfoPtr__spendId), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005DF9 RID: 24057
		// (get) Token: 0x0601242D RID: 74797 RVA: 0x00496340 File Offset: 0x00494540
		// (set) Token: 0x0601242E RID: 74798 RVA: 0x0009BA07 File Offset: 0x00099C07
		public unsafe SceneAnalyticsEventData _sceneAnalyticsEventData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlotDemolishedAnalyticsEvent.NativeFieldInfoPtr__sceneAnalyticsEventData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SceneAnalyticsEventData>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlotDemolishedAnalyticsEvent.NativeFieldInfoPtr__sceneAnalyticsEventData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005DFA RID: 24058
		// (get) Token: 0x0601242F RID: 74799 RVA: 0x00496370 File Offset: 0x00494570
		// (set) Token: 0x06012430 RID: 74800 RVA: 0x0009BA26 File Offset: 0x00099C26
		public unsafe PlayerLocationAnalyticsEventData _playerLocationAnalyticsEventData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlotDemolishedAnalyticsEvent.NativeFieldInfoPtr__playerLocationAnalyticsEventData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PlayerLocationAnalyticsEventData>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlotDemolishedAnalyticsEvent.NativeFieldInfoPtr__playerLocationAnalyticsEventData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400BDE0 RID: 48608
		private static readonly IntPtr NativeFieldInfoPtr__spendId;

		// Token: 0x0400BDE1 RID: 48609
		private static readonly IntPtr NativeFieldInfoPtr__sceneAnalyticsEventData;

		// Token: 0x0400BDE2 RID: 48610
		private static readonly IntPtr NativeFieldInfoPtr__playerLocationAnalyticsEventData;

		// Token: 0x0400BDE3 RID: 48611
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

		// Token: 0x0400BDE4 RID: 48612
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_SceneAnalyticsEventData_PlayerLocationAnalyticsEventData_0;

		// Token: 0x0400BDE5 RID: 48613
		private static readonly IntPtr NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0;

		// Token: 0x0400BDE6 RID: 48614
		private static readonly IntPtr NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0;

		// Token: 0x0200192B RID: 6443
		[ObfuscatedName("MonomiPark.SlimeRancher.Analytics.Event.PlotDemolishedAnalyticsEvent+<>c")]
		[Serializable]
		public sealed class __c : Object
		{
			// Token: 0x0601A154 RID: 106836 RVA: 0x0060C774 File Offset: 0x0060A974
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<PlotDemolishedAnalyticsEvent.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<PlotDemolishedAnalyticsEvent>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PlotDemolishedAnalyticsEvent.__c>.NativeClassPtr);
				PlotDemolishedAnalyticsEvent.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlotDemolishedAnalyticsEvent.__c>.NativeClassPtr, "<>9");
				PlotDemolishedAnalyticsEvent.__c.NativeFieldInfoPtr___9__6_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlotDemolishedAnalyticsEvent.__c>.NativeClassPtr, "<>9__6_0");
				PlotDemolishedAnalyticsEvent.__c.NativeFieldInfoPtr___9__6_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlotDemolishedAnalyticsEvent.__c>.NativeClassPtr, "<>9__6_1");
				PlotDemolishedAnalyticsEvent.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlotDemolishedAnalyticsEvent.__c>.NativeClassPtr, 100699436);
				PlotDemolishedAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__6_0_Internal_String_KeyValuePair_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlotDemolishedAnalyticsEvent.__c>.NativeClassPtr, 100699437);
				PlotDemolishedAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__6_1_Internal_Object_KeyValuePair_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlotDemolishedAnalyticsEvent.__c>.NativeClassPtr, 100699438);
			}

			// Token: 0x0601A155 RID: 106837 RVA: 0x0060C818 File Offset: 0x0060AA18
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PlotDemolishedAnalyticsEvent.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlotDemolishedAnalyticsEvent.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601A156 RID: 106838 RVA: 0x0060C854 File Offset: 0x0060AA54
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 367823, XrefRangeEnd = 367824, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _GetBody_b__6_0(KeyValuePair<string, Object> k)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(k));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlotDemolishedAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__6_0_Internal_String_KeyValuePair_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x0601A157 RID: 106839 RVA: 0x0060C8A4 File Offset: 0x0060AAA4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 367824, XrefRangeEnd = 367825, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Object _GetBody_b__6_1(KeyValuePair<string, Object> v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(v));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlotDemolishedAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__6_1_Internal_Object_KeyValuePair_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}

			// Token: 0x0601A158 RID: 106840 RVA: 0x000D9A52 File Offset: 0x000D7C52
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x1700847D RID: 33917
			// (get) Token: 0x0601A159 RID: 106841 RVA: 0x0060C8FC File Offset: 0x0060AAFC
			// (set) Token: 0x0601A15A RID: 106842 RVA: 0x000D9A5B File Offset: 0x000D7C5B
			public unsafe static PlotDemolishedAnalyticsEvent.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlotDemolishedAnalyticsEvent.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<PlotDemolishedAnalyticsEvent.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlotDemolishedAnalyticsEvent.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700847E RID: 33918
			// (get) Token: 0x0601A15B RID: 106843 RVA: 0x0060C924 File Offset: 0x0060AB24
			// (set) Token: 0x0601A15C RID: 106844 RVA: 0x000D9A6D File Offset: 0x000D7C6D
			public unsafe static Func<KeyValuePair<string, Object>, string> __9__6_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlotDemolishedAnalyticsEvent.__c.NativeFieldInfoPtr___9__6_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<string, Object>, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlotDemolishedAnalyticsEvent.__c.NativeFieldInfoPtr___9__6_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700847F RID: 33919
			// (get) Token: 0x0601A15D RID: 106845 RVA: 0x0060C94C File Offset: 0x0060AB4C
			// (set) Token: 0x0601A15E RID: 106846 RVA: 0x000D9A7F File Offset: 0x000D7C7F
			public unsafe static Func<KeyValuePair<string, Object>, Object> __9__6_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlotDemolishedAnalyticsEvent.__c.NativeFieldInfoPtr___9__6_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<string, Object>, Object>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlotDemolishedAnalyticsEvent.__c.NativeFieldInfoPtr___9__6_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04010D1E RID: 68894
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04010D1F RID: 68895
			private static readonly IntPtr NativeFieldInfoPtr___9__6_0;

			// Token: 0x04010D20 RID: 68896
			private static readonly IntPtr NativeFieldInfoPtr___9__6_1;

			// Token: 0x04010D21 RID: 68897
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04010D22 RID: 68898
			private static readonly IntPtr NativeMethodInfoPtr__GetBody_b__6_0_Internal_String_KeyValuePair_2_String_Object_0;

			// Token: 0x04010D23 RID: 68899
			private static readonly IntPtr NativeMethodInfoPtr__GetBody_b__6_1_Internal_Object_KeyValuePair_2_String_Object_0;
		}
	}
}
