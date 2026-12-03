using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.ScriptedValue;
using Il2CppSystem;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.Audio.Caption
{
	// Token: 0x02000DB5 RID: 3509
	public class CaptionChannel : ScriptableObject
	{
		// Token: 0x060120E7 RID: 73959 RVA: 0x0048B098 File Offset: 0x00489298
		// Note: this type is marked as 'beforefieldinit'.
		static CaptionChannel()
		{
			Il2CppClassPointerStore<CaptionChannel>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Audio.Caption", "CaptionChannel");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CaptionChannel>.NativeClassPtr);
			CaptionChannel.NativeFieldInfoPtr_OnCaptionTriggered = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptionChannel>.NativeClassPtr, "OnCaptionTriggered");
			CaptionChannel.NativeFieldInfoPtr_OnCaptionRemoved = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptionChannel>.NativeClassPtr, "OnCaptionRemoved");
			CaptionChannel.NativeFieldInfoPtr__priority = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptionChannel>.NativeClassPtr, "_priority");
			CaptionChannel.NativeFieldInfoPtr__isEnabled = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptionChannel>.NativeClassPtr, "_isEnabled");
			CaptionChannel.NativeMethodInfoPtr_add_OnCaptionTriggered_Public_add_Void_Action_1_CaptionInstance_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptionChannel>.NativeClassPtr, 100698968);
			CaptionChannel.NativeMethodInfoPtr_remove_OnCaptionTriggered_Public_rem_Void_Action_1_CaptionInstance_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptionChannel>.NativeClassPtr, 100698969);
			CaptionChannel.NativeMethodInfoPtr_add_OnCaptionRemoved_Public_add_Void_Action_1_CaptionInstance_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptionChannel>.NativeClassPtr, 100698970);
			CaptionChannel.NativeMethodInfoPtr_remove_OnCaptionRemoved_Public_rem_Void_Action_1_CaptionInstance_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptionChannel>.NativeClassPtr, 100698971);
			CaptionChannel.NativeMethodInfoPtr_get_Priority_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptionChannel>.NativeClassPtr, 100698972);
			CaptionChannel.NativeMethodInfoPtr_get_Enabled_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptionChannel>.NativeClassPtr, 100698973);
			CaptionChannel.NativeMethodInfoPtr_set_Enabled_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptionChannel>.NativeClassPtr, 100698974);
			CaptionChannel.NativeMethodInfoPtr_ShowCaption_Public_CaptionInstance_CaptionDefinition_Transform_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptionChannel>.NativeClassPtr, 100698975);
			CaptionChannel.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptionChannel>.NativeClassPtr, 100698976);
		}

		// Token: 0x060120E8 RID: 73960 RVA: 0x0048B1CC File Offset: 0x004893CC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 361723, RefRangeEnd = 361724, XrefRangeStart = 361718, XrefRangeEnd = 361723, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_OnCaptionTriggered(Action<CaptionInstance> value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptionChannel.NativeMethodInfoPtr_add_OnCaptionTriggered_Public_add_Void_Action_1_CaptionInstance_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060120E9 RID: 73961 RVA: 0x0048B210 File Offset: 0x00489410
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 361729, RefRangeEnd = 361730, XrefRangeStart = 361724, XrefRangeEnd = 361729, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_OnCaptionTriggered(Action<CaptionInstance> value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptionChannel.NativeMethodInfoPtr_remove_OnCaptionTriggered_Public_rem_Void_Action_1_CaptionInstance_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060120EA RID: 73962 RVA: 0x0048B254 File Offset: 0x00489454
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 361735, RefRangeEnd = 361736, XrefRangeStart = 361730, XrefRangeEnd = 361735, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_OnCaptionRemoved(Action<CaptionInstance> value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptionChannel.NativeMethodInfoPtr_add_OnCaptionRemoved_Public_add_Void_Action_1_CaptionInstance_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060120EB RID: 73963 RVA: 0x0048B298 File Offset: 0x00489498
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 361741, RefRangeEnd = 361742, XrefRangeStart = 361736, XrefRangeEnd = 361741, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_OnCaptionRemoved(Action<CaptionInstance> value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptionChannel.NativeMethodInfoPtr_remove_OnCaptionRemoved_Public_rem_Void_Action_1_CaptionInstance_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17005D1E RID: 23838
		// (get) Token: 0x060120EC RID: 73964 RVA: 0x0048B2DC File Offset: 0x004894DC
		public unsafe int Priority
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 29212, RefRangeEnd = 29213, XrefRangeStart = 29212, XrefRangeEnd = 29213, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptionChannel.NativeMethodInfoPtr_get_Priority_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17005D1F RID: 23839
		// (get) Token: 0x060120ED RID: 73965 RVA: 0x0048B318 File Offset: 0x00489518
		// (set) Token: 0x060120EE RID: 73966 RVA: 0x0048B354 File Offset: 0x00489554
		public unsafe bool Enabled
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 361742, XrefRangeEnd = 361746, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptionChannel.NativeMethodInfoPtr_get_Enabled_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 361746, XrefRangeEnd = 361750, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptionChannel.NativeMethodInfoPtr_set_Enabled_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060120EF RID: 73967 RVA: 0x0048B394 File Offset: 0x00489594
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 361796, RefRangeEnd = 361797, XrefRangeStart = 361750, XrefRangeEnd = 361796, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CaptionInstance ShowCaption(CaptionDefinition captionDefinition, Transform position, float duration)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(captionDefinition);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(position);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref duration;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptionChannel.NativeMethodInfoPtr_ShowCaption_Public_CaptionInstance_CaptionDefinition_Transform_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<CaptionInstance>(intPtr3) : null;
		}

		// Token: 0x060120F0 RID: 73968 RVA: 0x0048B404 File Offset: 0x00489604
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 361797, XrefRangeEnd = 361829, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CaptionChannel() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CaptionChannel>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptionChannel.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060120F1 RID: 73969 RVA: 0x00099EB0 File Offset: 0x000980B0
		public CaptionChannel(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17005D1A RID: 23834
		// (get) Token: 0x060120F2 RID: 73970 RVA: 0x0048B440 File Offset: 0x00489640
		// (set) Token: 0x060120F3 RID: 73971 RVA: 0x00099EB9 File Offset: 0x000980B9
		public unsafe Action<CaptionInstance> OnCaptionTriggered
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptionChannel.NativeFieldInfoPtr_OnCaptionTriggered);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<CaptionInstance>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptionChannel.NativeFieldInfoPtr_OnCaptionTriggered), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005D1B RID: 23835
		// (get) Token: 0x060120F4 RID: 73972 RVA: 0x0048B470 File Offset: 0x00489670
		// (set) Token: 0x060120F5 RID: 73973 RVA: 0x00099ED8 File Offset: 0x000980D8
		public unsafe Action<CaptionInstance> OnCaptionRemoved
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptionChannel.NativeFieldInfoPtr_OnCaptionRemoved);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<CaptionInstance>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptionChannel.NativeFieldInfoPtr_OnCaptionRemoved), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005D1C RID: 23836
		// (get) Token: 0x060120F6 RID: 73974 RVA: 0x0048B4A0 File Offset: 0x004896A0
		// (set) Token: 0x060120F7 RID: 73975 RVA: 0x00099EF7 File Offset: 0x000980F7
		public unsafe int _priority
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptionChannel.NativeFieldInfoPtr__priority);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptionChannel.NativeFieldInfoPtr__priority)) = value;
			}
		}

		// Token: 0x17005D1D RID: 23837
		// (get) Token: 0x060120F8 RID: 73976 RVA: 0x0048B4C8 File Offset: 0x004896C8
		// (set) Token: 0x060120F9 RID: 73977 RVA: 0x00099F12 File Offset: 0x00098112
		public unsafe ScriptedBool _isEnabled
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptionChannel.NativeFieldInfoPtr__isEnabled);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ScriptedBool>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptionChannel.NativeFieldInfoPtr__isEnabled), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400BBE5 RID: 48101
		private static readonly IntPtr NativeFieldInfoPtr_OnCaptionTriggered;

		// Token: 0x0400BBE6 RID: 48102
		private static readonly IntPtr NativeFieldInfoPtr_OnCaptionRemoved;

		// Token: 0x0400BBE7 RID: 48103
		private static readonly IntPtr NativeFieldInfoPtr__priority;

		// Token: 0x0400BBE8 RID: 48104
		private static readonly IntPtr NativeFieldInfoPtr__isEnabled;

		// Token: 0x0400BBE9 RID: 48105
		private static readonly IntPtr NativeMethodInfoPtr_add_OnCaptionTriggered_Public_add_Void_Action_1_CaptionInstance_0;

		// Token: 0x0400BBEA RID: 48106
		private static readonly IntPtr NativeMethodInfoPtr_remove_OnCaptionTriggered_Public_rem_Void_Action_1_CaptionInstance_0;

		// Token: 0x0400BBEB RID: 48107
		private static readonly IntPtr NativeMethodInfoPtr_add_OnCaptionRemoved_Public_add_Void_Action_1_CaptionInstance_0;

		// Token: 0x0400BBEC RID: 48108
		private static readonly IntPtr NativeMethodInfoPtr_remove_OnCaptionRemoved_Public_rem_Void_Action_1_CaptionInstance_0;

		// Token: 0x0400BBED RID: 48109
		private static readonly IntPtr NativeMethodInfoPtr_get_Priority_Public_get_Int32_0;

		// Token: 0x0400BBEE RID: 48110
		private static readonly IntPtr NativeMethodInfoPtr_get_Enabled_Public_get_Boolean_0;

		// Token: 0x0400BBEF RID: 48111
		private static readonly IntPtr NativeMethodInfoPtr_set_Enabled_Public_set_Void_Boolean_0;

		// Token: 0x0400BBF0 RID: 48112
		private static readonly IntPtr NativeMethodInfoPtr_ShowCaption_Public_CaptionInstance_CaptionDefinition_Transform_Single_0;

		// Token: 0x0400BBF1 RID: 48113
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x020018FC RID: 6396
		[ObfuscatedName("MonomiPark.SlimeRancher.Audio.Caption.CaptionChannel+<>c")]
		[Serializable]
		public sealed class __c : Il2CppSystem.Object
		{
			// Token: 0x06019F53 RID: 106323 RVA: 0x00606BCC File Offset: 0x00604DCC
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<CaptionChannel.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<CaptionChannel>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CaptionChannel.__c>.NativeClassPtr);
				CaptionChannel.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptionChannel.__c>.NativeClassPtr, "<>9");
				CaptionChannel.__c.NativeFieldInfoPtr___9__14_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptionChannel.__c>.NativeClassPtr, "<>9__14_0");
				CaptionChannel.__c.NativeFieldInfoPtr___9__14_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptionChannel.__c>.NativeClassPtr, "<>9__14_1");
				CaptionChannel.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptionChannel.__c>.NativeClassPtr, 100698978);
				CaptionChannel.__c.NativeMethodInfoPtr___ctor_b__14_0_Internal_Void_CaptionInstance_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptionChannel.__c>.NativeClassPtr, 100698979);
				CaptionChannel.__c.NativeMethodInfoPtr___ctor_b__14_1_Internal_Void_CaptionInstance_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptionChannel.__c>.NativeClassPtr, 100698980);
			}

			// Token: 0x06019F54 RID: 106324 RVA: 0x00606C70 File Offset: 0x00604E70
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CaptionChannel.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptionChannel.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019F55 RID: 106325 RVA: 0x00606CAC File Offset: 0x00604EAC
			[CallerCount(19222)]
			[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void __ctor_b__14_0(CaptionInstance <p0>)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(<p0>);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptionChannel.__c.NativeMethodInfoPtr___ctor_b__14_0_Internal_Void_CaptionInstance_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019F56 RID: 106326 RVA: 0x00606CF0 File Offset: 0x00604EF0
			[CallerCount(19222)]
			[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void __ctor_b__14_1(CaptionInstance <p0>)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(<p0>);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptionChannel.__c.NativeMethodInfoPtr___ctor_b__14_1_Internal_Void_CaptionInstance_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019F57 RID: 106327 RVA: 0x000D8D7E File Offset: 0x000D6F7E
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x170083ED RID: 33773
			// (get) Token: 0x06019F58 RID: 106328 RVA: 0x00606D34 File Offset: 0x00604F34
			// (set) Token: 0x06019F59 RID: 106329 RVA: 0x000D8D87 File Offset: 0x000D6F87
			public unsafe static CaptionChannel.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(CaptionChannel.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CaptionChannel.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(CaptionChannel.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170083EE RID: 33774
			// (get) Token: 0x06019F5A RID: 106330 RVA: 0x00606D5C File Offset: 0x00604F5C
			// (set) Token: 0x06019F5B RID: 106331 RVA: 0x000D8D99 File Offset: 0x000D6F99
			public unsafe static Action<CaptionInstance> __9__14_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(CaptionChannel.__c.NativeFieldInfoPtr___9__14_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<CaptionInstance>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(CaptionChannel.__c.NativeFieldInfoPtr___9__14_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170083EF RID: 33775
			// (get) Token: 0x06019F5C RID: 106332 RVA: 0x00606D84 File Offset: 0x00604F84
			// (set) Token: 0x06019F5D RID: 106333 RVA: 0x000D8DAB File Offset: 0x000D6FAB
			public unsafe static Action<CaptionInstance> __9__14_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(CaptionChannel.__c.NativeFieldInfoPtr___9__14_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<CaptionInstance>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(CaptionChannel.__c.NativeFieldInfoPtr___9__14_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04010BF6 RID: 68598
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04010BF7 RID: 68599
			private static readonly IntPtr NativeFieldInfoPtr___9__14_0;

			// Token: 0x04010BF8 RID: 68600
			private static readonly IntPtr NativeFieldInfoPtr___9__14_1;

			// Token: 0x04010BF9 RID: 68601
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04010BFA RID: 68602
			private static readonly IntPtr NativeMethodInfoPtr___ctor_b__14_0_Internal_Void_CaptionInstance_0;

			// Token: 0x04010BFB RID: 68603
			private static readonly IntPtr NativeMethodInfoPtr___ctor_b__14_1_Internal_Void_CaptionInstance_0;
		}

		// Token: 0x020018FD RID: 6397
		[ObfuscatedName("MonomiPark.SlimeRancher.Audio.Caption.CaptionChannel+<>c__DisplayClass13_0")]
		public sealed class __c__DisplayClass13_0 : Il2CppSystem.Object
		{
			// Token: 0x06019F5E RID: 106334 RVA: 0x00606DAC File Offset: 0x00604FAC
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass13_0()
			{
				Il2CppClassPointerStore<CaptionChannel.__c__DisplayClass13_0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<CaptionChannel>.NativeClassPtr, "<>c__DisplayClass13_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CaptionChannel.__c__DisplayClass13_0>.NativeClassPtr);
				CaptionChannel.__c__DisplayClass13_0.NativeFieldInfoPtr___4__this = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptionChannel.__c__DisplayClass13_0>.NativeClassPtr, "<>4__this");
				CaptionChannel.__c__DisplayClass13_0.NativeFieldInfoPtr_captionInstance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptionChannel.__c__DisplayClass13_0>.NativeClassPtr, "captionInstance");
				CaptionChannel.__c__DisplayClass13_0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptionChannel.__c__DisplayClass13_0>.NativeClassPtr, 100698981);
				CaptionChannel.__c__DisplayClass13_0.NativeMethodInfoPtr__ShowCaption_b__0_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptionChannel.__c__DisplayClass13_0>.NativeClassPtr, 100698982);
			}

			// Token: 0x06019F5F RID: 106335 RVA: 0x00606E28 File Offset: 0x00605028
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass13_0() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CaptionChannel.__c__DisplayClass13_0>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptionChannel.__c__DisplayClass13_0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019F60 RID: 106336 RVA: 0x00606E64 File Offset: 0x00605064
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 361717, XrefRangeEnd = 361718, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _ShowCaption_b__0()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptionChannel.__c__DisplayClass13_0.NativeMethodInfoPtr__ShowCaption_b__0_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019F61 RID: 106337 RVA: 0x000D8DBD File Offset: 0x000D6FBD
			public __c__DisplayClass13_0(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x170083F0 RID: 33776
			// (get) Token: 0x06019F62 RID: 106338 RVA: 0x00606E98 File Offset: 0x00605098
			// (set) Token: 0x06019F63 RID: 106339 RVA: 0x000D8DC6 File Offset: 0x000D6FC6
			public unsafe CaptionChannel __4__this
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptionChannel.__c__DisplayClass13_0.NativeFieldInfoPtr___4__this);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CaptionChannel>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptionChannel.__c__DisplayClass13_0.NativeFieldInfoPtr___4__this), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170083F1 RID: 33777
			// (get) Token: 0x06019F64 RID: 106340 RVA: 0x00606EC8 File Offset: 0x006050C8
			// (set) Token: 0x06019F65 RID: 106341 RVA: 0x000D8DE5 File Offset: 0x000D6FE5
			public unsafe CaptionInstance captionInstance
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptionChannel.__c__DisplayClass13_0.NativeFieldInfoPtr_captionInstance);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CaptionInstance>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptionChannel.__c__DisplayClass13_0.NativeFieldInfoPtr_captionInstance), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04010BFC RID: 68604
			private static readonly IntPtr NativeFieldInfoPtr___4__this;

			// Token: 0x04010BFD RID: 68605
			private static readonly IntPtr NativeFieldInfoPtr_captionInstance;

			// Token: 0x04010BFE RID: 68606
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04010BFF RID: 68607
			private static readonly IntPtr NativeMethodInfoPtr__ShowCaption_b__0_Internal_Void_0;
		}
	}
}
