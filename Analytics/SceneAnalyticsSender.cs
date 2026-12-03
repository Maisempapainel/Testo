using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.DataModel;
using Il2CppMonomiPark.SlimeRancher.Player;
using Il2CppMonomiPark.SlimeRancher.World;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.Analytics
{
	// Token: 0x02000DC5 RID: 3525
	public class SceneAnalyticsSender : MonoBehaviour
	{
		// Token: 0x060121B9 RID: 74169 RVA: 0x0048DE38 File Offset: 0x0048C038
		// Note: this type is marked as 'beforefieldinit'.
		static SceneAnalyticsSender()
		{
			Il2CppClassPointerStore<SceneAnalyticsSender>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Analytics", "SceneAnalyticsSender");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SceneAnalyticsSender>.NativeClassPtr);
			SceneAnalyticsSender.NativeFieldInfoPtr__analyticsDirector = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneAnalyticsSender>.NativeClassPtr, "_analyticsDirector");
			SceneAnalyticsSender.NativeFieldInfoPtr__sr2SceneSessionId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneAnalyticsSender>.NativeClassPtr, "_sr2SceneSessionId");
			SceneAnalyticsSender.NativeFieldInfoPtr__playerZoneTracker = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneAnalyticsSender>.NativeClassPtr, "_playerZoneTracker");
			SceneAnalyticsSender.NativeFieldInfoPtr__performanceTracker = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneAnalyticsSender>.NativeClassPtr, "_performanceTracker");
			SceneAnalyticsSender.NativeMethodInfoPtr_Awake_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneAnalyticsSender>.NativeClassPtr, 100699069);
			SceneAnalyticsSender.NativeMethodInfoPtr_Update_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneAnalyticsSender>.NativeClassPtr, 100699070);
			SceneAnalyticsSender.NativeMethodInfoPtr_OnDestroy_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneAnalyticsSender>.NativeClassPtr, 100699071);
			SceneAnalyticsSender.NativeMethodInfoPtr_EnsureSceneSessionId_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneAnalyticsSender>.NativeClassPtr, 100699072);
			SceneAnalyticsSender.NativeMethodInfoPtr_GetSceneSessionId_Public_Guid_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneAnalyticsSender>.NativeClassPtr, 100699073);
			SceneAnalyticsSender.NativeMethodInfoPtr_OnSceneContextSessionStarted_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneAnalyticsSender>.NativeClassPtr, 100699074);
			SceneAnalyticsSender.NativeMethodInfoPtr_OnSceneContextSessionEnded_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneAnalyticsSender>.NativeClassPtr, 100699075);
			SceneAnalyticsSender.NativeMethodInfoPtr_SendPlotsOwnedEvent_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneAnalyticsSender>.NativeClassPtr, 100699076);
			SceneAnalyticsSender.NativeMethodInfoPtr_SendSiloStoredEvent_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneAnalyticsSender>.NativeClassPtr, 100699077);
			SceneAnalyticsSender.NativeMethodInfoPtr_SendSceneSessionStartEvent_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneAnalyticsSender>.NativeClassPtr, 100699078);
			SceneAnalyticsSender.NativeMethodInfoPtr_SendSceneSessionEndEvent_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneAnalyticsSender>.NativeClassPtr, 100699079);
			SceneAnalyticsSender.NativeMethodInfoPtr_SendDifficultySettingsEvent_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneAnalyticsSender>.NativeClassPtr, 100699080);
			SceneAnalyticsSender.NativeMethodInfoPtr_OnPlayerUpdated_Private_Void_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneAnalyticsSender>.NativeClassPtr, 100699081);
			SceneAnalyticsSender.NativeMethodInfoPtr_OnZoneEntered_Public_Void_ZoneDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneAnalyticsSender>.NativeClassPtr, 100699082);
			SceneAnalyticsSender.NativeMethodInfoPtr_SendPerformanceTrackerEventAndReset_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneAnalyticsSender>.NativeClassPtr, 100699083);
			SceneAnalyticsSender.NativeMethodInfoPtr_SendZoneEnteredEvent_Private_Void_ZoneDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneAnalyticsSender>.NativeClassPtr, 100699084);
			SceneAnalyticsSender.NativeMethodInfoPtr_SendPlayerSettingsEvent_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneAnalyticsSender>.NativeClassPtr, 100699085);
			SceneAnalyticsSender.NativeMethodInfoPtr_SendGadgetInWorldEvents_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneAnalyticsSender>.NativeClassPtr, 100699086);
			SceneAnalyticsSender.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneAnalyticsSender>.NativeClassPtr, 100699087);
			SceneAnalyticsSender.NativeMethodInfoPtr_Method_Internal_Static_Void_IEnumerable_1_AmmoModel_String_byref___c__DisplayClass12_0_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneAnalyticsSender>.NativeClassPtr, 100699088);
		}

		// Token: 0x060121BA RID: 74170 RVA: 0x0048E048 File Offset: 0x0048C248
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 362697, XrefRangeEnd = 362736, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Awake()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneAnalyticsSender.NativeMethodInfoPtr_Awake_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060121BB RID: 74171 RVA: 0x0048E07C File Offset: 0x0048C27C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 362736, XrefRangeEnd = 362737, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Update()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneAnalyticsSender.NativeMethodInfoPtr_Update_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060121BC RID: 74172 RVA: 0x0048E0B0 File Offset: 0x0048C2B0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 362737, XrefRangeEnd = 362778, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDestroy()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneAnalyticsSender.NativeMethodInfoPtr_OnDestroy_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060121BD RID: 74173 RVA: 0x0048E0E4 File Offset: 0x0048C2E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 362778, XrefRangeEnd = 362782, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EnsureSceneSessionId()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneAnalyticsSender.NativeMethodInfoPtr_EnsureSceneSessionId_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060121BE RID: 74174 RVA: 0x0048E118 File Offset: 0x0048C318
		[CallerCount(0)]
		public unsafe Guid GetSceneSessionId()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneAnalyticsSender.NativeMethodInfoPtr_GetSceneSessionId_Public_Guid_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060121BF RID: 74175 RVA: 0x0048E154 File Offset: 0x0048C354
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 362782, XrefRangeEnd = 362788, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnSceneContextSessionStarted()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneAnalyticsSender.NativeMethodInfoPtr_OnSceneContextSessionStarted_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060121C0 RID: 74176 RVA: 0x0048E188 File Offset: 0x0048C388
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 362788, XrefRangeEnd = 362796, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnSceneContextSessionEnded()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneAnalyticsSender.NativeMethodInfoPtr_OnSceneContextSessionEnded_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060121C1 RID: 74177 RVA: 0x0048E1BC File Offset: 0x0048C3BC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 362922, RefRangeEnd = 362923, XrefRangeStart = 362796, XrefRangeEnd = 362922, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SendPlotsOwnedEvent()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneAnalyticsSender.NativeMethodInfoPtr_SendPlotsOwnedEvent_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060121C2 RID: 74178 RVA: 0x0048E1F0 File Offset: 0x0048C3F0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 363069, RefRangeEnd = 363070, XrefRangeStart = 362923, XrefRangeEnd = 363069, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SendSiloStoredEvent()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneAnalyticsSender.NativeMethodInfoPtr_SendSiloStoredEvent_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060121C3 RID: 74179 RVA: 0x0048E224 File Offset: 0x0048C424
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 363081, RefRangeEnd = 363082, XrefRangeStart = 363070, XrefRangeEnd = 363081, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SendSceneSessionStartEvent()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneAnalyticsSender.NativeMethodInfoPtr_SendSceneSessionStartEvent_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060121C4 RID: 74180 RVA: 0x0048E258 File Offset: 0x0048C458
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 363093, RefRangeEnd = 363094, XrefRangeStart = 363082, XrefRangeEnd = 363093, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SendSceneSessionEndEvent()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneAnalyticsSender.NativeMethodInfoPtr_SendSceneSessionEndEvent_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060121C5 RID: 74181 RVA: 0x0048E28C File Offset: 0x0048C48C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 363142, RefRangeEnd = 363143, XrefRangeStart = 363094, XrefRangeEnd = 363142, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SendDifficultySettingsEvent()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneAnalyticsSender.NativeMethodInfoPtr_SendDifficultySettingsEvent_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060121C6 RID: 74182 RVA: 0x0048E2C0 File Offset: 0x0048C4C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 363143, XrefRangeEnd = 363164, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnPlayerUpdated(GameObject player)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(player);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneAnalyticsSender.NativeMethodInfoPtr_OnPlayerUpdated_Private_Void_GameObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060121C7 RID: 74183 RVA: 0x0048E304 File Offset: 0x0048C504
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 363164, XrefRangeEnd = 363165, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnZoneEntered(ZoneDefinition zone)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(zone);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneAnalyticsSender.NativeMethodInfoPtr_OnZoneEntered_Public_Void_ZoneDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060121C8 RID: 74184 RVA: 0x0048E348 File Offset: 0x0048C548
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 363165, XrefRangeEnd = 363167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SendPerformanceTrackerEventAndReset()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneAnalyticsSender.NativeMethodInfoPtr_SendPerformanceTrackerEventAndReset_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060121C9 RID: 74185 RVA: 0x0048E37C File Offset: 0x0048C57C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 363179, RefRangeEnd = 363180, XrefRangeStart = 363167, XrefRangeEnd = 363179, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SendZoneEnteredEvent(ZoneDefinition zone)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(zone);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneAnalyticsSender.NativeMethodInfoPtr_SendZoneEnteredEvent_Private_Void_ZoneDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060121CA RID: 74186 RVA: 0x0048E3C0 File Offset: 0x0048C5C0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 363251, RefRangeEnd = 363252, XrefRangeStart = 363180, XrefRangeEnd = 363251, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SendPlayerSettingsEvent()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneAnalyticsSender.NativeMethodInfoPtr_SendPlayerSettingsEvent_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060121CB RID: 74187 RVA: 0x0048E3F4 File Offset: 0x0048C5F4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 363299, RefRangeEnd = 363300, XrefRangeStart = 363252, XrefRangeEnd = 363299, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SendGadgetInWorldEvents()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneAnalyticsSender.NativeMethodInfoPtr_SendGadgetInWorldEvents_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060121CC RID: 74188 RVA: 0x0048E428 File Offset: 0x0048C628
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 363300, XrefRangeEnd = 363302, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SceneAnalyticsSender() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SceneAnalyticsSender>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneAnalyticsSender.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060121CD RID: 74189 RVA: 0x0048E464 File Offset: 0x0048C664
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 363369, RefRangeEnd = 363372, XrefRangeStart = 363302, XrefRangeEnd = 363369, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Method_Internal_Static_Void_IEnumerable_1_AmmoModel_String_byref___c__DisplayClass12_0_0(IEnumerable<AmmoModel> enumerable, string storageType, ref SceneAnalyticsSender.__c__DisplayClass12_0 A_2)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(enumerable);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(storageType);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(A_2));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneAnalyticsSender.NativeMethodInfoPtr_Method_Internal_Static_Void_IEnumerable_1_AmmoModel_String_byref___c__DisplayClass12_0_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060121CE RID: 74190 RVA: 0x0009A505 File Offset: 0x00098705
		public SceneAnalyticsSender(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17005D56 RID: 23894
		// (get) Token: 0x060121CF RID: 74191 RVA: 0x0048E4C4 File Offset: 0x0048C6C4
		// (set) Token: 0x060121D0 RID: 74192 RVA: 0x0009A50E File Offset: 0x0009870E
		public unsafe AnalyticsDirector _analyticsDirector
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneAnalyticsSender.NativeFieldInfoPtr__analyticsDirector);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsDirector>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneAnalyticsSender.NativeFieldInfoPtr__analyticsDirector), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005D57 RID: 23895
		// (get) Token: 0x060121D1 RID: 74193 RVA: 0x0048E4F4 File Offset: 0x0048C6F4
		// (set) Token: 0x060121D2 RID: 74194 RVA: 0x0009A52D File Offset: 0x0009872D
		public unsafe Guid _sr2SceneSessionId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneAnalyticsSender.NativeFieldInfoPtr__sr2SceneSessionId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneAnalyticsSender.NativeFieldInfoPtr__sr2SceneSessionId)) = value;
			}
		}

		// Token: 0x17005D58 RID: 23896
		// (get) Token: 0x060121D3 RID: 74195 RVA: 0x0048E51C File Offset: 0x0048C71C
		// (set) Token: 0x060121D4 RID: 74196 RVA: 0x0009A548 File Offset: 0x00098748
		public unsafe PlayerZoneTracker _playerZoneTracker
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneAnalyticsSender.NativeFieldInfoPtr__playerZoneTracker);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PlayerZoneTracker>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneAnalyticsSender.NativeFieldInfoPtr__playerZoneTracker), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005D59 RID: 23897
		// (get) Token: 0x060121D5 RID: 74197 RVA: 0x0048E54C File Offset: 0x0048C74C
		// (set) Token: 0x060121D6 RID: 74198 RVA: 0x0009A567 File Offset: 0x00098767
		public unsafe PerformanceTracker _performanceTracker
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneAnalyticsSender.NativeFieldInfoPtr__performanceTracker);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PerformanceTracker>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneAnalyticsSender.NativeFieldInfoPtr__performanceTracker), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400BC72 RID: 48242
		private static readonly IntPtr NativeFieldInfoPtr__analyticsDirector;

		// Token: 0x0400BC73 RID: 48243
		private static readonly IntPtr NativeFieldInfoPtr__sr2SceneSessionId;

		// Token: 0x0400BC74 RID: 48244
		private static readonly IntPtr NativeFieldInfoPtr__playerZoneTracker;

		// Token: 0x0400BC75 RID: 48245
		private static readonly IntPtr NativeFieldInfoPtr__performanceTracker;

		// Token: 0x0400BC76 RID: 48246
		private static readonly IntPtr NativeMethodInfoPtr_Awake_Private_Void_0;

		// Token: 0x0400BC77 RID: 48247
		private static readonly IntPtr NativeMethodInfoPtr_Update_Private_Void_0;

		// Token: 0x0400BC78 RID: 48248
		private static readonly IntPtr NativeMethodInfoPtr_OnDestroy_Private_Void_0;

		// Token: 0x0400BC79 RID: 48249
		private static readonly IntPtr NativeMethodInfoPtr_EnsureSceneSessionId_Private_Void_0;

		// Token: 0x0400BC7A RID: 48250
		private static readonly IntPtr NativeMethodInfoPtr_GetSceneSessionId_Public_Guid_0;

		// Token: 0x0400BC7B RID: 48251
		private static readonly IntPtr NativeMethodInfoPtr_OnSceneContextSessionStarted_Private_Void_0;

		// Token: 0x0400BC7C RID: 48252
		private static readonly IntPtr NativeMethodInfoPtr_OnSceneContextSessionEnded_Private_Void_0;

		// Token: 0x0400BC7D RID: 48253
		private static readonly IntPtr NativeMethodInfoPtr_SendPlotsOwnedEvent_Private_Void_0;

		// Token: 0x0400BC7E RID: 48254
		private static readonly IntPtr NativeMethodInfoPtr_SendSiloStoredEvent_Private_Void_0;

		// Token: 0x0400BC7F RID: 48255
		private static readonly IntPtr NativeMethodInfoPtr_SendSceneSessionStartEvent_Private_Void_0;

		// Token: 0x0400BC80 RID: 48256
		private static readonly IntPtr NativeMethodInfoPtr_SendSceneSessionEndEvent_Private_Void_0;

		// Token: 0x0400BC81 RID: 48257
		private static readonly IntPtr NativeMethodInfoPtr_SendDifficultySettingsEvent_Private_Void_0;

		// Token: 0x0400BC82 RID: 48258
		private static readonly IntPtr NativeMethodInfoPtr_OnPlayerUpdated_Private_Void_GameObject_0;

		// Token: 0x0400BC83 RID: 48259
		private static readonly IntPtr NativeMethodInfoPtr_OnZoneEntered_Public_Void_ZoneDefinition_0;

		// Token: 0x0400BC84 RID: 48260
		private static readonly IntPtr NativeMethodInfoPtr_SendPerformanceTrackerEventAndReset_Private_Void_0;

		// Token: 0x0400BC85 RID: 48261
		private static readonly IntPtr NativeMethodInfoPtr_SendZoneEnteredEvent_Private_Void_ZoneDefinition_0;

		// Token: 0x0400BC86 RID: 48262
		private static readonly IntPtr NativeMethodInfoPtr_SendPlayerSettingsEvent_Private_Void_0;

		// Token: 0x0400BC87 RID: 48263
		private static readonly IntPtr NativeMethodInfoPtr_SendGadgetInWorldEvents_Private_Void_0;

		// Token: 0x0400BC88 RID: 48264
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0400BC89 RID: 48265
		private static readonly IntPtr NativeMethodInfoPtr_Method_Internal_Static_Void_IEnumerable_1_AmmoModel_String_byref___c__DisplayClass12_0_0;

		// Token: 0x02001904 RID: 6404
		[ObfuscatedName("MonomiPark.SlimeRancher.Analytics.SceneAnalyticsSender+<>c")]
		[Serializable]
		public sealed class __c : Il2CppSystem.Object
		{
			// Token: 0x06019F8D RID: 106381 RVA: 0x00607508 File Offset: 0x00605708
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<SceneAnalyticsSender.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<SceneAnalyticsSender>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SceneAnalyticsSender.__c>.NativeClassPtr);
				SceneAnalyticsSender.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneAnalyticsSender.__c>.NativeClassPtr, "<>9");
				SceneAnalyticsSender.__c.NativeFieldInfoPtr___9__11_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneAnalyticsSender.__c>.NativeClassPtr, "<>9__11_0");
				SceneAnalyticsSender.__c.NativeFieldInfoPtr___9__11_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneAnalyticsSender.__c>.NativeClassPtr, "<>9__11_1");
				SceneAnalyticsSender.__c.NativeFieldInfoPtr___9__11_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneAnalyticsSender.__c>.NativeClassPtr, "<>9__11_2");
				SceneAnalyticsSender.__c.NativeFieldInfoPtr___9__11_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneAnalyticsSender.__c>.NativeClassPtr, "<>9__11_3");
				SceneAnalyticsSender.__c.NativeFieldInfoPtr___9__11_4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneAnalyticsSender.__c>.NativeClassPtr, "<>9__11_4");
				SceneAnalyticsSender.__c.NativeFieldInfoPtr___9__11_5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneAnalyticsSender.__c>.NativeClassPtr, "<>9__11_5");
				SceneAnalyticsSender.__c.NativeFieldInfoPtr___9__11_6 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneAnalyticsSender.__c>.NativeClassPtr, "<>9__11_6");
				SceneAnalyticsSender.__c.NativeFieldInfoPtr___9__12_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneAnalyticsSender.__c>.NativeClassPtr, "<>9__12_2");
				SceneAnalyticsSender.__c.NativeFieldInfoPtr___9__12_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneAnalyticsSender.__c>.NativeClassPtr, "<>9__12_3");
				SceneAnalyticsSender.__c.NativeFieldInfoPtr___9__12_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneAnalyticsSender.__c>.NativeClassPtr, "<>9__12_1");
				SceneAnalyticsSender.__c.NativeFieldInfoPtr___9__20_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneAnalyticsSender.__c>.NativeClassPtr, "<>9__20_0");
				SceneAnalyticsSender.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneAnalyticsSender.__c>.NativeClassPtr, 100699090);
				SceneAnalyticsSender.__c.NativeMethodInfoPtr__SendPlotsOwnedEvent_b__11_0_Internal_LandPlotModel_KeyValuePair_2_String_LandPlotModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneAnalyticsSender.__c>.NativeClassPtr, 100699091);
				SceneAnalyticsSender.__c.NativeMethodInfoPtr__SendPlotsOwnedEvent_b__11_1_Internal_Boolean_LandPlotModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneAnalyticsSender.__c>.NativeClassPtr, 100699092);
				SceneAnalyticsSender.__c.NativeMethodInfoPtr__SendPlotsOwnedEvent_b__11_2_Internal_Boolean_LandPlotModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneAnalyticsSender.__c>.NativeClassPtr, 100699093);
				SceneAnalyticsSender.__c.NativeMethodInfoPtr__SendPlotsOwnedEvent_b__11_3_Internal_Boolean_LandPlotModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneAnalyticsSender.__c>.NativeClassPtr, 100699094);
				SceneAnalyticsSender.__c.NativeMethodInfoPtr__SendPlotsOwnedEvent_b__11_4_Internal_Boolean_LandPlotModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneAnalyticsSender.__c>.NativeClassPtr, 100699095);
				SceneAnalyticsSender.__c.NativeMethodInfoPtr__SendPlotsOwnedEvent_b__11_5_Internal_Boolean_LandPlotModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneAnalyticsSender.__c>.NativeClassPtr, 100699096);
				SceneAnalyticsSender.__c.NativeMethodInfoPtr__SendPlotsOwnedEvent_b__11_6_Internal_Boolean_LandPlotModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneAnalyticsSender.__c>.NativeClassPtr, 100699097);
				SceneAnalyticsSender.__c.NativeMethodInfoPtr__SendSiloStoredEvent_b__12_2_Internal_Boolean_AmmoSlot_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneAnalyticsSender.__c>.NativeClassPtr, 100699098);
				SceneAnalyticsSender.__c.NativeMethodInfoPtr__SendSiloStoredEvent_b__12_3_Internal_AmmoModel_KeyValuePair_2_String_AmmoModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneAnalyticsSender.__c>.NativeClassPtr, 100699099);
				SceneAnalyticsSender.__c.NativeMethodInfoPtr__SendSiloStoredEvent_b__12_1_Internal_AmmoModel_WarpDepotModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneAnalyticsSender.__c>.NativeClassPtr, 100699100);
				SceneAnalyticsSender.__c.NativeMethodInfoPtr__SendPlayerSettingsEvent_b__20_0_Internal_Boolean_OptionsItemModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneAnalyticsSender.__c>.NativeClassPtr, 100699101);
			}

			// Token: 0x06019F8E RID: 106382 RVA: 0x00607714 File Offset: 0x00605914
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SceneAnalyticsSender.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneAnalyticsSender.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019F8F RID: 106383 RVA: 0x00607750 File Offset: 0x00605950
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 362689, XrefRangeEnd = 362690, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe LandPlotModel _SendPlotsOwnedEvent_b__11_0(KeyValuePair<string, LandPlotModel> keyValuePair)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(keyValuePair));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneAnalyticsSender.__c.NativeMethodInfoPtr__SendPlotsOwnedEvent_b__11_0_Internal_LandPlotModel_KeyValuePair_2_String_LandPlotModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<LandPlotModel>(intPtr3) : null;
			}

			// Token: 0x06019F90 RID: 106384 RVA: 0x006077A8 File Offset: 0x006059A8
			[CallerCount(0)]
			public unsafe bool _SendPlotsOwnedEvent_b__11_1(LandPlotModel p)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(p);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneAnalyticsSender.__c.NativeMethodInfoPtr__SendPlotsOwnedEvent_b__11_1_Internal_Boolean_LandPlotModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06019F91 RID: 106385 RVA: 0x006077F8 File Offset: 0x006059F8
			[CallerCount(0)]
			public unsafe bool _SendPlotsOwnedEvent_b__11_2(LandPlotModel p)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(p);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneAnalyticsSender.__c.NativeMethodInfoPtr__SendPlotsOwnedEvent_b__11_2_Internal_Boolean_LandPlotModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06019F92 RID: 106386 RVA: 0x00607848 File Offset: 0x00605A48
			[CallerCount(0)]
			public unsafe bool _SendPlotsOwnedEvent_b__11_3(LandPlotModel p)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(p);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneAnalyticsSender.__c.NativeMethodInfoPtr__SendPlotsOwnedEvent_b__11_3_Internal_Boolean_LandPlotModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06019F93 RID: 106387 RVA: 0x00607898 File Offset: 0x00605A98
			[CallerCount(0)]
			public unsafe bool _SendPlotsOwnedEvent_b__11_4(LandPlotModel p)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(p);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneAnalyticsSender.__c.NativeMethodInfoPtr__SendPlotsOwnedEvent_b__11_4_Internal_Boolean_LandPlotModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06019F94 RID: 106388 RVA: 0x006078E8 File Offset: 0x00605AE8
			[CallerCount(0)]
			public unsafe bool _SendPlotsOwnedEvent_b__11_5(LandPlotModel p)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(p);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneAnalyticsSender.__c.NativeMethodInfoPtr__SendPlotsOwnedEvent_b__11_5_Internal_Boolean_LandPlotModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06019F95 RID: 106389 RVA: 0x00607938 File Offset: 0x00605B38
			[CallerCount(0)]
			public unsafe bool _SendPlotsOwnedEvent_b__11_6(LandPlotModel p)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(p);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneAnalyticsSender.__c.NativeMethodInfoPtr__SendPlotsOwnedEvent_b__11_6_Internal_Boolean_LandPlotModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06019F96 RID: 106390 RVA: 0x00607988 File Offset: 0x00605B88
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 362690, XrefRangeEnd = 362695, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _SendSiloStoredEvent_b__12_2(AmmoSlot s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneAnalyticsSender.__c.NativeMethodInfoPtr__SendSiloStoredEvent_b__12_2_Internal_Boolean_AmmoSlot_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06019F97 RID: 106391 RVA: 0x006079D8 File Offset: 0x00605BD8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 362695, XrefRangeEnd = 362696, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe AmmoModel _SendSiloStoredEvent_b__12_3(KeyValuePair<string, AmmoModel> pair)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(pair));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneAnalyticsSender.__c.NativeMethodInfoPtr__SendSiloStoredEvent_b__12_3_Internal_AmmoModel_KeyValuePair_2_String_AmmoModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<AmmoModel>(intPtr3) : null;
			}

			// Token: 0x06019F98 RID: 106392 RVA: 0x00607A30 File Offset: 0x00605C30
			[CallerCount(0)]
			public unsafe AmmoModel _SendSiloStoredEvent_b__12_1(WarpDepotModel w)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneAnalyticsSender.__c.NativeMethodInfoPtr__SendSiloStoredEvent_b__12_1_Internal_AmmoModel_WarpDepotModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<AmmoModel>(intPtr3) : null;
			}

			// Token: 0x06019F99 RID: 106393 RVA: 0x00607A80 File Offset: 0x00605C80
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 362696, XrefRangeEnd = 362697, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _SendPlayerSettingsEvent_b__20_0(OptionsItemModel o)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(o);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneAnalyticsSender.__c.NativeMethodInfoPtr__SendPlayerSettingsEvent_b__20_0_Internal_Boolean_OptionsItemModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06019F9A RID: 106394 RVA: 0x000D8F56 File Offset: 0x000D7156
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x170083FC RID: 33788
			// (get) Token: 0x06019F9B RID: 106395 RVA: 0x00607AD0 File Offset: 0x00605CD0
			// (set) Token: 0x06019F9C RID: 106396 RVA: 0x000D8F5F File Offset: 0x000D715F
			public unsafe static SceneAnalyticsSender.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(SceneAnalyticsSender.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<SceneAnalyticsSender.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(SceneAnalyticsSender.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170083FD RID: 33789
			// (get) Token: 0x06019F9D RID: 106397 RVA: 0x00607AF8 File Offset: 0x00605CF8
			// (set) Token: 0x06019F9E RID: 106398 RVA: 0x000D8F71 File Offset: 0x000D7171
			public unsafe static Func<KeyValuePair<string, LandPlotModel>, LandPlotModel> __9__11_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(SceneAnalyticsSender.__c.NativeFieldInfoPtr___9__11_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<string, LandPlotModel>, LandPlotModel>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(SceneAnalyticsSender.__c.NativeFieldInfoPtr___9__11_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170083FE RID: 33790
			// (get) Token: 0x06019F9F RID: 106399 RVA: 0x00607B20 File Offset: 0x00605D20
			// (set) Token: 0x06019FA0 RID: 106400 RVA: 0x000D8F83 File Offset: 0x000D7183
			public unsafe static Func<LandPlotModel, bool> __9__11_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(SceneAnalyticsSender.__c.NativeFieldInfoPtr___9__11_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<LandPlotModel, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(SceneAnalyticsSender.__c.NativeFieldInfoPtr___9__11_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170083FF RID: 33791
			// (get) Token: 0x06019FA1 RID: 106401 RVA: 0x00607B48 File Offset: 0x00605D48
			// (set) Token: 0x06019FA2 RID: 106402 RVA: 0x000D8F95 File Offset: 0x000D7195
			public unsafe static Func<LandPlotModel, bool> __9__11_2
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(SceneAnalyticsSender.__c.NativeFieldInfoPtr___9__11_2, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<LandPlotModel, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(SceneAnalyticsSender.__c.NativeFieldInfoPtr___9__11_2, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17008400 RID: 33792
			// (get) Token: 0x06019FA3 RID: 106403 RVA: 0x00607B70 File Offset: 0x00605D70
			// (set) Token: 0x06019FA4 RID: 106404 RVA: 0x000D8FA7 File Offset: 0x000D71A7
			public unsafe static Func<LandPlotModel, bool> __9__11_3
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(SceneAnalyticsSender.__c.NativeFieldInfoPtr___9__11_3, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<LandPlotModel, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(SceneAnalyticsSender.__c.NativeFieldInfoPtr___9__11_3, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17008401 RID: 33793
			// (get) Token: 0x06019FA5 RID: 106405 RVA: 0x00607B98 File Offset: 0x00605D98
			// (set) Token: 0x06019FA6 RID: 106406 RVA: 0x000D8FB9 File Offset: 0x000D71B9
			public unsafe static Func<LandPlotModel, bool> __9__11_4
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(SceneAnalyticsSender.__c.NativeFieldInfoPtr___9__11_4, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<LandPlotModel, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(SceneAnalyticsSender.__c.NativeFieldInfoPtr___9__11_4, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17008402 RID: 33794
			// (get) Token: 0x06019FA7 RID: 106407 RVA: 0x00607BC0 File Offset: 0x00605DC0
			// (set) Token: 0x06019FA8 RID: 106408 RVA: 0x000D8FCB File Offset: 0x000D71CB
			public unsafe static Func<LandPlotModel, bool> __9__11_5
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(SceneAnalyticsSender.__c.NativeFieldInfoPtr___9__11_5, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<LandPlotModel, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(SceneAnalyticsSender.__c.NativeFieldInfoPtr___9__11_5, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17008403 RID: 33795
			// (get) Token: 0x06019FA9 RID: 106409 RVA: 0x00607BE8 File Offset: 0x00605DE8
			// (set) Token: 0x06019FAA RID: 106410 RVA: 0x000D8FDD File Offset: 0x000D71DD
			public unsafe static Func<LandPlotModel, bool> __9__11_6
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(SceneAnalyticsSender.__c.NativeFieldInfoPtr___9__11_6, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<LandPlotModel, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(SceneAnalyticsSender.__c.NativeFieldInfoPtr___9__11_6, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17008404 RID: 33796
			// (get) Token: 0x06019FAB RID: 106411 RVA: 0x00607C10 File Offset: 0x00605E10
			// (set) Token: 0x06019FAC RID: 106412 RVA: 0x000D8FEF File Offset: 0x000D71EF
			public unsafe static Func<AmmoSlot, bool> __9__12_2
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(SceneAnalyticsSender.__c.NativeFieldInfoPtr___9__12_2, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<AmmoSlot, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(SceneAnalyticsSender.__c.NativeFieldInfoPtr___9__12_2, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17008405 RID: 33797
			// (get) Token: 0x06019FAD RID: 106413 RVA: 0x00607C38 File Offset: 0x00605E38
			// (set) Token: 0x06019FAE RID: 106414 RVA: 0x000D9001 File Offset: 0x000D7201
			public unsafe static Func<KeyValuePair<string, AmmoModel>, AmmoModel> __9__12_3
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(SceneAnalyticsSender.__c.NativeFieldInfoPtr___9__12_3, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<string, AmmoModel>, AmmoModel>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(SceneAnalyticsSender.__c.NativeFieldInfoPtr___9__12_3, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17008406 RID: 33798
			// (get) Token: 0x06019FAF RID: 106415 RVA: 0x00607C60 File Offset: 0x00605E60
			// (set) Token: 0x06019FB0 RID: 106416 RVA: 0x000D9013 File Offset: 0x000D7213
			public unsafe static Func<WarpDepotModel, AmmoModel> __9__12_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(SceneAnalyticsSender.__c.NativeFieldInfoPtr___9__12_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<WarpDepotModel, AmmoModel>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(SceneAnalyticsSender.__c.NativeFieldInfoPtr___9__12_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17008407 RID: 33799
			// (get) Token: 0x06019FB1 RID: 106417 RVA: 0x00607C88 File Offset: 0x00605E88
			// (set) Token: 0x06019FB2 RID: 106418 RVA: 0x000D9025 File Offset: 0x000D7225
			public unsafe static Func<OptionsItemModel, bool> __9__20_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(SceneAnalyticsSender.__c.NativeFieldInfoPtr___9__20_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<OptionsItemModel, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(SceneAnalyticsSender.__c.NativeFieldInfoPtr___9__20_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04010C1A RID: 68634
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04010C1B RID: 68635
			private static readonly IntPtr NativeFieldInfoPtr___9__11_0;

			// Token: 0x04010C1C RID: 68636
			private static readonly IntPtr NativeFieldInfoPtr___9__11_1;

			// Token: 0x04010C1D RID: 68637
			private static readonly IntPtr NativeFieldInfoPtr___9__11_2;

			// Token: 0x04010C1E RID: 68638
			private static readonly IntPtr NativeFieldInfoPtr___9__11_3;

			// Token: 0x04010C1F RID: 68639
			private static readonly IntPtr NativeFieldInfoPtr___9__11_4;

			// Token: 0x04010C20 RID: 68640
			private static readonly IntPtr NativeFieldInfoPtr___9__11_5;

			// Token: 0x04010C21 RID: 68641
			private static readonly IntPtr NativeFieldInfoPtr___9__11_6;

			// Token: 0x04010C22 RID: 68642
			private static readonly IntPtr NativeFieldInfoPtr___9__12_2;

			// Token: 0x04010C23 RID: 68643
			private static readonly IntPtr NativeFieldInfoPtr___9__12_3;

			// Token: 0x04010C24 RID: 68644
			private static readonly IntPtr NativeFieldInfoPtr___9__12_1;

			// Token: 0x04010C25 RID: 68645
			private static readonly IntPtr NativeFieldInfoPtr___9__20_0;

			// Token: 0x04010C26 RID: 68646
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04010C27 RID: 68647
			private static readonly IntPtr NativeMethodInfoPtr__SendPlotsOwnedEvent_b__11_0_Internal_LandPlotModel_KeyValuePair_2_String_LandPlotModel_0;

			// Token: 0x04010C28 RID: 68648
			private static readonly IntPtr NativeMethodInfoPtr__SendPlotsOwnedEvent_b__11_1_Internal_Boolean_LandPlotModel_0;

			// Token: 0x04010C29 RID: 68649
			private static readonly IntPtr NativeMethodInfoPtr__SendPlotsOwnedEvent_b__11_2_Internal_Boolean_LandPlotModel_0;

			// Token: 0x04010C2A RID: 68650
			private static readonly IntPtr NativeMethodInfoPtr__SendPlotsOwnedEvent_b__11_3_Internal_Boolean_LandPlotModel_0;

			// Token: 0x04010C2B RID: 68651
			private static readonly IntPtr NativeMethodInfoPtr__SendPlotsOwnedEvent_b__11_4_Internal_Boolean_LandPlotModel_0;

			// Token: 0x04010C2C RID: 68652
			private static readonly IntPtr NativeMethodInfoPtr__SendPlotsOwnedEvent_b__11_5_Internal_Boolean_LandPlotModel_0;

			// Token: 0x04010C2D RID: 68653
			private static readonly IntPtr NativeMethodInfoPtr__SendPlotsOwnedEvent_b__11_6_Internal_Boolean_LandPlotModel_0;

			// Token: 0x04010C2E RID: 68654
			private static readonly IntPtr NativeMethodInfoPtr__SendSiloStoredEvent_b__12_2_Internal_Boolean_AmmoSlot_0;

			// Token: 0x04010C2F RID: 68655
			private static readonly IntPtr NativeMethodInfoPtr__SendSiloStoredEvent_b__12_3_Internal_AmmoModel_KeyValuePair_2_String_AmmoModel_0;

			// Token: 0x04010C30 RID: 68656
			private static readonly IntPtr NativeMethodInfoPtr__SendSiloStoredEvent_b__12_1_Internal_AmmoModel_WarpDepotModel_0;

			// Token: 0x04010C31 RID: 68657
			private static readonly IntPtr NativeMethodInfoPtr__SendPlayerSettingsEvent_b__20_0_Internal_Boolean_OptionsItemModel_0;
		}

		// Token: 0x02001905 RID: 6405
		[ObfuscatedName("MonomiPark.SlimeRancher.Analytics.SceneAnalyticsSender+<>c__DisplayClass12_0")]
		public sealed class __c__DisplayClass12_0 : ValueType
		{
			// Token: 0x06019FB3 RID: 106419 RVA: 0x000D9037 File Offset: 0x000D7237
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass12_0()
			{
				Il2CppClassPointerStore<SceneAnalyticsSender.__c__DisplayClass12_0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<SceneAnalyticsSender>.NativeClassPtr, "<>c__DisplayClass12_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SceneAnalyticsSender.__c__DisplayClass12_0>.NativeClassPtr);
				SceneAnalyticsSender.__c__DisplayClass12_0.NativeFieldInfoPtr_storedCounts = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneAnalyticsSender.__c__DisplayClass12_0>.NativeClassPtr, "storedCounts");
			}

			// Token: 0x06019FB4 RID: 106420 RVA: 0x000D906B File Offset: 0x000D726B
			public __c__DisplayClass12_0(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x06019FB5 RID: 106421 RVA: 0x000D9074 File Offset: 0x000D7274
			public __c__DisplayClass12_0() : base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SceneAnalyticsSender.__c__DisplayClass12_0>.NativeClassPtr))
			{
			}

			// Token: 0x17008408 RID: 33800
			// (get) Token: 0x06019FB6 RID: 106422 RVA: 0x00607CB0 File Offset: 0x00605EB0
			// (set) Token: 0x06019FB7 RID: 106423 RVA: 0x000D9086 File Offset: 0x000D7286
			public unsafe Dictionary<Tuple<string, string>, int> storedCounts
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneAnalyticsSender.__c__DisplayClass12_0.NativeFieldInfoPtr_storedCounts);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<Tuple<string, string>, int>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneAnalyticsSender.__c__DisplayClass12_0.NativeFieldInfoPtr_storedCounts), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04010C32 RID: 68658
			private static readonly IntPtr NativeFieldInfoPtr_storedCounts;
		}
	}
}
