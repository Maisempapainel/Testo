using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace Il2CppMonomiPark.SlimeRancher.Analytics.Event
{
	// Token: 0x02000DFB RID: 3579
	public class ProjectorConversationAnalyticsEvent : Object
	{
		// Token: 0x0601246F RID: 74863 RVA: 0x00497060 File Offset: 0x00495260
		// Note: this type is marked as 'beforefieldinit'.
		static ProjectorConversationAnalyticsEvent()
		{
			Il2CppClassPointerStore<ProjectorConversationAnalyticsEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Analytics.Event", "ProjectorConversationAnalyticsEvent");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ProjectorConversationAnalyticsEvent>.NativeClassPtr);
			ProjectorConversationAnalyticsEvent.NativeFieldInfoPtr__rancherName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProjectorConversationAnalyticsEvent>.NativeClassPtr, "_rancherName");
			ProjectorConversationAnalyticsEvent.NativeFieldInfoPtr__convoName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProjectorConversationAnalyticsEvent>.NativeClassPtr, "_convoName");
			ProjectorConversationAnalyticsEvent.NativeFieldInfoPtr__sceneAnalyticsEventData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProjectorConversationAnalyticsEvent>.NativeClassPtr, "_sceneAnalyticsEventData");
			ProjectorConversationAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProjectorConversationAnalyticsEvent>.NativeClassPtr, 100699471);
			ProjectorConversationAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_String_String_SceneAnalyticsEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProjectorConversationAnalyticsEvent>.NativeClassPtr, 100699472);
			ProjectorConversationAnalyticsEvent.NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProjectorConversationAnalyticsEvent>.NativeClassPtr, 100699473);
			ProjectorConversationAnalyticsEvent.NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProjectorConversationAnalyticsEvent>.NativeClassPtr, 100699474);
		}

		// Token: 0x06012470 RID: 74864 RVA: 0x0049711C File Offset: 0x0049531C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 368391, RefRangeEnd = 368392, XrefRangeStart = 368368, XrefRangeEnd = 368391, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ProjectorConversationAnalyticsEvent(string rancherName, string convoName) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ProjectorConversationAnalyticsEvent>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(rancherName);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(convoName);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProjectorConversationAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06012471 RID: 74865 RVA: 0x0049717C File Offset: 0x0049537C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 368392, XrefRangeEnd = 368414, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ProjectorConversationAnalyticsEvent(string rancherName, string convoName, SceneAnalyticsEventData sceneAnalyticsEventData) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ProjectorConversationAnalyticsEvent>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(rancherName);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(convoName);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sceneAnalyticsEventData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProjectorConversationAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_String_String_SceneAnalyticsEventData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06012472 RID: 74866 RVA: 0x004971EC File Offset: 0x004953EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 368414, XrefRangeEnd = 368416, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual string GetName()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProjectorConversationAnalyticsEvent.NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06012473 RID: 74867 RVA: 0x00497224 File Offset: 0x00495424
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 368416, XrefRangeEnd = 368466, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Dictionary<string, Object> GetBody()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProjectorConversationAnalyticsEvent.NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Dictionary<string, Object>>(intPtr3) : null;
		}

		// Token: 0x06012474 RID: 74868 RVA: 0x0009BCB6 File Offset: 0x00099EB6
		public ProjectorConversationAnalyticsEvent(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17005E0E RID: 24078
		// (get) Token: 0x06012475 RID: 74869 RVA: 0x00497264 File Offset: 0x00495464
		// (set) Token: 0x06012476 RID: 74870 RVA: 0x0009BCBF File Offset: 0x00099EBF
		public unsafe AnalyticsEventField<string> _rancherName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProjectorConversationAnalyticsEvent.NativeFieldInfoPtr__rancherName);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProjectorConversationAnalyticsEvent.NativeFieldInfoPtr__rancherName), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005E0F RID: 24079
		// (get) Token: 0x06012477 RID: 74871 RVA: 0x00497294 File Offset: 0x00495494
		// (set) Token: 0x06012478 RID: 74872 RVA: 0x0009BCDE File Offset: 0x00099EDE
		public unsafe AnalyticsEventField<string> _convoName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProjectorConversationAnalyticsEvent.NativeFieldInfoPtr__convoName);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProjectorConversationAnalyticsEvent.NativeFieldInfoPtr__convoName), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005E10 RID: 24080
		// (get) Token: 0x06012479 RID: 74873 RVA: 0x004972C4 File Offset: 0x004954C4
		// (set) Token: 0x0601247A RID: 74874 RVA: 0x0009BCFD File Offset: 0x00099EFD
		public unsafe SceneAnalyticsEventData _sceneAnalyticsEventData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProjectorConversationAnalyticsEvent.NativeFieldInfoPtr__sceneAnalyticsEventData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SceneAnalyticsEventData>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProjectorConversationAnalyticsEvent.NativeFieldInfoPtr__sceneAnalyticsEventData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400BE0A RID: 48650
		private static readonly IntPtr NativeFieldInfoPtr__rancherName;

		// Token: 0x0400BE0B RID: 48651
		private static readonly IntPtr NativeFieldInfoPtr__convoName;

		// Token: 0x0400BE0C RID: 48652
		private static readonly IntPtr NativeFieldInfoPtr__sceneAnalyticsEventData;

		// Token: 0x0400BE0D RID: 48653
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_String_0;

		// Token: 0x0400BE0E RID: 48654
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_String_SceneAnalyticsEventData_0;

		// Token: 0x0400BE0F RID: 48655
		private static readonly IntPtr NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0;

		// Token: 0x0400BE10 RID: 48656
		private static readonly IntPtr NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0;

		// Token: 0x02001930 RID: 6448
		[ObfuscatedName("MonomiPark.SlimeRancher.Analytics.Event.ProjectorConversationAnalyticsEvent+<>c")]
		[Serializable]
		public sealed class __c : Object
		{
			// Token: 0x0601A18B RID: 106891 RVA: 0x0060D174 File Offset: 0x0060B374
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<ProjectorConversationAnalyticsEvent.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ProjectorConversationAnalyticsEvent>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ProjectorConversationAnalyticsEvent.__c>.NativeClassPtr);
				ProjectorConversationAnalyticsEvent.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProjectorConversationAnalyticsEvent.__c>.NativeClassPtr, "<>9");
				ProjectorConversationAnalyticsEvent.__c.NativeFieldInfoPtr___9__6_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProjectorConversationAnalyticsEvent.__c>.NativeClassPtr, "<>9__6_0");
				ProjectorConversationAnalyticsEvent.__c.NativeFieldInfoPtr___9__6_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProjectorConversationAnalyticsEvent.__c>.NativeClassPtr, "<>9__6_1");
				ProjectorConversationAnalyticsEvent.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProjectorConversationAnalyticsEvent.__c>.NativeClassPtr, 100699476);
				ProjectorConversationAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__6_0_Internal_String_KeyValuePair_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProjectorConversationAnalyticsEvent.__c>.NativeClassPtr, 100699477);
				ProjectorConversationAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__6_1_Internal_Object_KeyValuePair_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProjectorConversationAnalyticsEvent.__c>.NativeClassPtr, 100699478);
			}

			// Token: 0x0601A18C RID: 106892 RVA: 0x0060D218 File Offset: 0x0060B418
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ProjectorConversationAnalyticsEvent.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProjectorConversationAnalyticsEvent.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601A18D RID: 106893 RVA: 0x0060D254 File Offset: 0x0060B454
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 368366, XrefRangeEnd = 368367, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _GetBody_b__6_0(KeyValuePair<string, Object> k)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(k));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProjectorConversationAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__6_0_Internal_String_KeyValuePair_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x0601A18E RID: 106894 RVA: 0x0060D2A4 File Offset: 0x0060B4A4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 368367, XrefRangeEnd = 368368, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Object _GetBody_b__6_1(KeyValuePair<string, Object> v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(v));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProjectorConversationAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__6_1_Internal_Object_KeyValuePair_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}

			// Token: 0x0601A18F RID: 106895 RVA: 0x000D9B8D File Offset: 0x000D7D8D
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x1700848C RID: 33932
			// (get) Token: 0x0601A190 RID: 106896 RVA: 0x0060D2FC File Offset: 0x0060B4FC
			// (set) Token: 0x0601A191 RID: 106897 RVA: 0x000D9B96 File Offset: 0x000D7D96
			public unsafe static ProjectorConversationAnalyticsEvent.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ProjectorConversationAnalyticsEvent.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ProjectorConversationAnalyticsEvent.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ProjectorConversationAnalyticsEvent.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700848D RID: 33933
			// (get) Token: 0x0601A192 RID: 106898 RVA: 0x0060D324 File Offset: 0x0060B524
			// (set) Token: 0x0601A193 RID: 106899 RVA: 0x000D9BA8 File Offset: 0x000D7DA8
			public unsafe static Func<KeyValuePair<string, Object>, string> __9__6_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ProjectorConversationAnalyticsEvent.__c.NativeFieldInfoPtr___9__6_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<string, Object>, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ProjectorConversationAnalyticsEvent.__c.NativeFieldInfoPtr___9__6_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700848E RID: 33934
			// (get) Token: 0x0601A194 RID: 106900 RVA: 0x0060D34C File Offset: 0x0060B54C
			// (set) Token: 0x0601A195 RID: 106901 RVA: 0x000D9BBA File Offset: 0x000D7DBA
			public unsafe static Func<KeyValuePair<string, Object>, Object> __9__6_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ProjectorConversationAnalyticsEvent.__c.NativeFieldInfoPtr___9__6_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<string, Object>, Object>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ProjectorConversationAnalyticsEvent.__c.NativeFieldInfoPtr___9__6_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04010D3C RID: 68924
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04010D3D RID: 68925
			private static readonly IntPtr NativeFieldInfoPtr___9__6_0;

			// Token: 0x04010D3E RID: 68926
			private static readonly IntPtr NativeFieldInfoPtr___9__6_1;

			// Token: 0x04010D3F RID: 68927
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04010D40 RID: 68928
			private static readonly IntPtr NativeMethodInfoPtr__GetBody_b__6_0_Internal_String_KeyValuePair_2_String_Object_0;

			// Token: 0x04010D41 RID: 68929
			private static readonly IntPtr NativeMethodInfoPtr__GetBody_b__6_1_Internal_Object_KeyValuePair_2_String_Object_0;
		}
	}
}
