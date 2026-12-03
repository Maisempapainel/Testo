using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace Il2CppMonomiPark.SlimeRancher.Analytics.Event
{
	// Token: 0x02000E04 RID: 3588
	public class SceneAnalyticsEventData : Object
	{
		// Token: 0x060124EB RID: 74987 RVA: 0x00498A3C File Offset: 0x00496C3C
		// Note: this type is marked as 'beforefieldinit'.
		static SceneAnalyticsEventData()
		{
			Il2CppClassPointerStore<SceneAnalyticsEventData>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Analytics.Event", "SceneAnalyticsEventData");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SceneAnalyticsEventData>.NativeClassPtr);
			SceneAnalyticsEventData.NativeFieldInfoPtr__sr2SceneSessionId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneAnalyticsEventData>.NativeClassPtr, "_sr2SceneSessionId");
			SceneAnalyticsEventData.NativeFieldInfoPtr__gameId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneAnalyticsEventData>.NativeClassPtr, "_gameId");
			SceneAnalyticsEventData.NativeFieldInfoPtr__timeWorldTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneAnalyticsEventData>.NativeClassPtr, "_timeWorldTime");
			SceneAnalyticsEventData.NativeFieldInfoPtr__timeWorldTimePlayed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneAnalyticsEventData>.NativeClassPtr, "_timeWorldTimePlayed");
			SceneAnalyticsEventData.NativeMethodInfoPtr__ctor_Private_Void_String_Int32_Int32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneAnalyticsEventData>.NativeClassPtr, 100699531);
			SceneAnalyticsEventData.NativeMethodInfoPtr_CreateFromContexts_Public_Static_SceneAnalyticsEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneAnalyticsEventData>.NativeClassPtr, 100699532);
			SceneAnalyticsEventData.NativeMethodInfoPtr_GetBody_Public_Dictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneAnalyticsEventData>.NativeClassPtr, 100699533);
		}

		// Token: 0x060124EC RID: 74988 RVA: 0x00498AF8 File Offset: 0x00496CF8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 369368, RefRangeEnd = 369369, XrefRangeStart = 369330, XrefRangeEnd = 369368, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SceneAnalyticsEventData(string gameId, int timeWorldTime, int timeWorldTimePlayed, string sr2SceneSessionId) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SceneAnalyticsEventData>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(gameId);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref timeWorldTime;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref timeWorldTimePlayed;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(sr2SceneSessionId);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneAnalyticsEventData.NativeMethodInfoPtr__ctor_Private_Void_String_Int32_Int32_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060124ED RID: 74989 RVA: 0x00498B74 File Offset: 0x00496D74
		[CallerCount(70)]
		[CachedScanResults(RefRangeStart = 369394, RefRangeEnd = 369464, XrefRangeStart = 369369, XrefRangeEnd = 369394, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SceneAnalyticsEventData CreateFromContexts()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneAnalyticsEventData.NativeMethodInfoPtr_CreateFromContexts_Public_Static_SceneAnalyticsEventData_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<SceneAnalyticsEventData>(intPtr3) : null;
		}

		// Token: 0x060124EE RID: 74990 RVA: 0x00498BA8 File Offset: 0x00496DA8
		[CallerCount(62)]
		[CachedScanResults(RefRangeStart = 369486, RefRangeEnd = 369548, XrefRangeStart = 369464, XrefRangeEnd = 369486, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Dictionary<string, Object> GetBody()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneAnalyticsEventData.NativeMethodInfoPtr_GetBody_Public_Dictionary_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Dictionary<string, Object>>(intPtr3) : null;
		}

		// Token: 0x060124EF RID: 74991 RVA: 0x0009C144 File Offset: 0x0009A344
		public SceneAnalyticsEventData(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17005E31 RID: 24113
		// (get) Token: 0x060124F0 RID: 74992 RVA: 0x00498BE8 File Offset: 0x00496DE8
		// (set) Token: 0x060124F1 RID: 74993 RVA: 0x0009C14D File Offset: 0x0009A34D
		public unsafe AnalyticsEventField<string> _sr2SceneSessionId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneAnalyticsEventData.NativeFieldInfoPtr__sr2SceneSessionId);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneAnalyticsEventData.NativeFieldInfoPtr__sr2SceneSessionId), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005E32 RID: 24114
		// (get) Token: 0x060124F2 RID: 74994 RVA: 0x00498C18 File Offset: 0x00496E18
		// (set) Token: 0x060124F3 RID: 74995 RVA: 0x0009C16C File Offset: 0x0009A36C
		public unsafe AnalyticsEventField<string> _gameId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneAnalyticsEventData.NativeFieldInfoPtr__gameId);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneAnalyticsEventData.NativeFieldInfoPtr__gameId), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005E33 RID: 24115
		// (get) Token: 0x060124F4 RID: 74996 RVA: 0x00498C48 File Offset: 0x00496E48
		// (set) Token: 0x060124F5 RID: 74997 RVA: 0x0009C18B File Offset: 0x0009A38B
		public unsafe AnalyticsEventField<int> _timeWorldTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneAnalyticsEventData.NativeFieldInfoPtr__timeWorldTime);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneAnalyticsEventData.NativeFieldInfoPtr__timeWorldTime), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005E34 RID: 24116
		// (get) Token: 0x060124F6 RID: 74998 RVA: 0x00498C78 File Offset: 0x00496E78
		// (set) Token: 0x060124F7 RID: 74999 RVA: 0x0009C1AA File Offset: 0x0009A3AA
		public unsafe AnalyticsEventField<int> _timeWorldTimePlayed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneAnalyticsEventData.NativeFieldInfoPtr__timeWorldTimePlayed);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneAnalyticsEventData.NativeFieldInfoPtr__timeWorldTimePlayed), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400BE51 RID: 48721
		private static readonly IntPtr NativeFieldInfoPtr__sr2SceneSessionId;

		// Token: 0x0400BE52 RID: 48722
		private static readonly IntPtr NativeFieldInfoPtr__gameId;

		// Token: 0x0400BE53 RID: 48723
		private static readonly IntPtr NativeFieldInfoPtr__timeWorldTime;

		// Token: 0x0400BE54 RID: 48724
		private static readonly IntPtr NativeFieldInfoPtr__timeWorldTimePlayed;

		// Token: 0x0400BE55 RID: 48725
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_String_Int32_Int32_String_0;

		// Token: 0x0400BE56 RID: 48726
		private static readonly IntPtr NativeMethodInfoPtr_CreateFromContexts_Public_Static_SceneAnalyticsEventData_0;

		// Token: 0x0400BE57 RID: 48727
		private static readonly IntPtr NativeMethodInfoPtr_GetBody_Public_Dictionary_2_String_Object_0;
	}
}
