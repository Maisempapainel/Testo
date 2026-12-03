using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.ScriptedValue;
using Il2CppMonomiPark.SlimeRancher.Economy;
using Il2CppPlayFab;
using Il2CppPlayFab.ClientModels;
using Il2CppSystem;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.Analytics
{
	// Token: 0x02000DC0 RID: 3520
	public class AnalyticsDirector : MonoBehaviour
	{
		// Token: 0x06012175 RID: 74101 RVA: 0x0048CFD4 File Offset: 0x0048B1D4
		// Note: this type is marked as 'beforefieldinit'.
		static AnalyticsDirector()
		{
			Il2CppClassPointerStore<AnalyticsDirector>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Analytics", "AnalyticsDirector");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AnalyticsDirector>.NativeClassPtr);
			AnalyticsDirector.NativeFieldInfoPtr_TITLE_ID_PROD = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsDirector>.NativeClassPtr, "TITLE_ID_PROD");
			AnalyticsDirector.NativeFieldInfoPtr_TITLE_ID_DEV = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsDirector>.NativeClassPtr, "TITLE_ID_DEV");
			AnalyticsDirector.NativeFieldInfoPtr__analyticsTurnOffSwitch = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsDirector>.NativeClassPtr, "_analyticsTurnOffSwitch");
			AnalyticsDirector.NativeFieldInfoPtr__analyticsCollectionEnabled = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsDirector>.NativeClassPtr, "_analyticsCollectionEnabled");
			AnalyticsDirector.NativeFieldInfoPtr__debugEventBehavior = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsDirector>.NativeClassPtr, "_debugEventBehavior");
			AnalyticsDirector.NativeFieldInfoPtr__sr2AnalyticsId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsDirector>.NativeClassPtr, "_sr2AnalyticsId");
			AnalyticsDirector.NativeFieldInfoPtr__sr2SessionId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsDirector>.NativeClassPtr, "_sr2SessionId");
			AnalyticsDirector.NativeFieldInfoPtr__playFabId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsDirector>.NativeClassPtr, "_playFabId");
			AnalyticsDirector.NativeFieldInfoPtr__isPlayFabLoggedIn = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsDirector>.NativeClassPtr, "_isPlayFabLoggedIn");
			AnalyticsDirector.NativeFieldInfoPtr__isSetup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsDirector>.NativeClassPtr, "_isSetup");
			AnalyticsDirector.NativeFieldInfoPtr__eventBehavior = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsDirector>.NativeClassPtr, "_eventBehavior");
			AnalyticsDirector.NativeFieldInfoPtr_IsDevMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsDirector>.NativeClassPtr, "IsDevMode");
			AnalyticsDirector.NativeFieldInfoPtr__analyticsId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsDirector>.NativeClassPtr, "_analyticsId");
			AnalyticsDirector.NativeMethodInfoPtr_Awake_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnalyticsDirector>.NativeClassPtr, 100699036);
			AnalyticsDirector.NativeMethodInfoPtr_OnDestroy_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnalyticsDirector>.NativeClassPtr, 100699037);
			AnalyticsDirector.NativeMethodInfoPtr_Init_Private_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnalyticsDirector>.NativeClassPtr, 100699038);
			AnalyticsDirector.NativeMethodInfoPtr_SetupAnalytics_Private_Void_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnalyticsDirector>.NativeClassPtr, 100699039);
			AnalyticsDirector.NativeMethodInfoPtr_IsAnalyticsEnabled_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnalyticsDirector>.NativeClassPtr, 100699040);
			AnalyticsDirector.NativeMethodInfoPtr_AnalyticsCollectionEnabledOnOnValueChanged_Private_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnalyticsDirector>.NativeClassPtr, 100699041);
			AnalyticsDirector.NativeMethodInfoPtr_EnsureSessionId_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnalyticsDirector>.NativeClassPtr, 100699042);
			AnalyticsDirector.NativeMethodInfoPtr_PlayFabLogin_Public_Void_String_Guid_Action_1_LoginResult_Action_1_PlayFabError_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnalyticsDirector>.NativeClassPtr, 100699043);
			AnalyticsDirector.NativeMethodInfoPtr_SendSessionMetadataEvent_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnalyticsDirector>.NativeClassPtr, 100699044);
			AnalyticsDirector.NativeMethodInfoPtr_SendSessionDeviceInfoEvent_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnalyticsDirector>.NativeClassPtr, 100699045);
			AnalyticsDirector.NativeMethodInfoPtr_SendSessionStartEvent_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnalyticsDirector>.NativeClassPtr, 100699046);
			AnalyticsDirector.NativeMethodInfoPtr_SendEvent_Public_Void_IAnalyticsEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnalyticsDirector>.NativeClassPtr, 100699047);
			AnalyticsDirector.NativeMethodInfoPtr_OnPlayFabLoginSuccess_Private_Void_LoginResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnalyticsDirector>.NativeClassPtr, 100699048);
			AnalyticsDirector.NativeMethodInfoPtr_GetPlayFabId_Public_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnalyticsDirector>.NativeClassPtr, 100699049);
			AnalyticsDirector.NativeMethodInfoPtr_OnApplicationQuit_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnalyticsDirector>.NativeClassPtr, 100699050);
			AnalyticsDirector.NativeMethodInfoPtr_CreateAndSendPlayerSpentAnalyticsEvents_Public_Static_Void_byref_String_PurchaseCost_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnalyticsDirector>.NativeClassPtr, 100699051);
			AnalyticsDirector.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnalyticsDirector>.NativeClassPtr, 100699052);
		}

		// Token: 0x06012176 RID: 74102 RVA: 0x0048D25C File Offset: 0x0048B45C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 362000, XrefRangeEnd = 362016, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Awake()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnalyticsDirector.NativeMethodInfoPtr_Awake_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06012177 RID: 74103 RVA: 0x0048D290 File Offset: 0x0048B490
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 362016, XrefRangeEnd = 362044, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDestroy()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnalyticsDirector.NativeMethodInfoPtr_OnDestroy_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06012178 RID: 74104 RVA: 0x0048D2C4 File Offset: 0x0048B4C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 362044, XrefRangeEnd = 362073, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Init(string analyticsId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(analyticsId);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnalyticsDirector.NativeMethodInfoPtr_Init_Private_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06012179 RID: 74105 RVA: 0x0048D308 File Offset: 0x0048B508
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 362101, RefRangeEnd = 362103, XrefRangeStart = 362073, XrefRangeEnd = 362101, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetupAnalytics(bool isDevMode = false, bool forceSetup = false)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref isDevMode;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref forceSetup;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnalyticsDirector.NativeMethodInfoPtr_SetupAnalytics_Private_Void_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601217A RID: 74106 RVA: 0x0048D354 File Offset: 0x0048B554
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 362103, XrefRangeEnd = 362108, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsAnalyticsEnabled()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnalyticsDirector.NativeMethodInfoPtr_IsAnalyticsEnabled_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0601217B RID: 74107 RVA: 0x0048D390 File Offset: 0x0048B590
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 362108, XrefRangeEnd = 362122, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AnalyticsCollectionEnabledOnOnValueChanged(bool value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnalyticsDirector.NativeMethodInfoPtr_AnalyticsCollectionEnabledOnOnValueChanged_Private_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601217C RID: 74108 RVA: 0x0048D3D0 File Offset: 0x0048B5D0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 362122, XrefRangeEnd = 362126, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EnsureSessionId()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnalyticsDirector.NativeMethodInfoPtr_EnsureSessionId_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601217D RID: 74109 RVA: 0x0048D404 File Offset: 0x0048B604
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 362186, RefRangeEnd = 362187, XrefRangeStart = 362126, XrefRangeEnd = 362186, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PlayFabLogin(string customId, Guid sessionId, Action<LoginResult> onSuccess, Action<PlayFabError> onFailed)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(customId);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sessionId;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(onSuccess);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(onFailed);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnalyticsDirector.NativeMethodInfoPtr_PlayFabLogin_Public_Void_String_Guid_Action_1_LoginResult_Action_1_PlayFabError_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601217E RID: 74110 RVA: 0x0048D47C File Offset: 0x0048B67C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 362207, RefRangeEnd = 362208, XrefRangeStart = 362187, XrefRangeEnd = 362207, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SendSessionMetadataEvent()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnalyticsDirector.NativeMethodInfoPtr_SendSessionMetadataEvent_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601217F RID: 74111 RVA: 0x0048D4B0 File Offset: 0x0048B6B0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 362217, RefRangeEnd = 362218, XrefRangeStart = 362208, XrefRangeEnd = 362217, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SendSessionDeviceInfoEvent()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnalyticsDirector.NativeMethodInfoPtr_SendSessionDeviceInfoEvent_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06012180 RID: 74112 RVA: 0x0048D4E4 File Offset: 0x0048B6E4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 362227, RefRangeEnd = 362228, XrefRangeStart = 362218, XrefRangeEnd = 362227, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SendSessionStartEvent()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnalyticsDirector.NativeMethodInfoPtr_SendSessionStartEvent_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06012181 RID: 74113 RVA: 0x0048D518 File Offset: 0x0048B718
		[CallerCount(91)]
		[CachedScanResults(RefRangeStart = 362381, RefRangeEnd = 362472, XrefRangeStart = 362228, XrefRangeEnd = 362381, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SendEvent(IAnalyticsEvent analyticsEvent)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(analyticsEvent);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnalyticsDirector.NativeMethodInfoPtr_SendEvent_Public_Void_IAnalyticsEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06012182 RID: 74114 RVA: 0x0048D55C File Offset: 0x0048B75C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 362472, XrefRangeEnd = 362499, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnPlayFabLoginSuccess(LoginResult result)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(result);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnalyticsDirector.NativeMethodInfoPtr_OnPlayFabLoginSuccess_Private_Void_LoginResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06012183 RID: 74115 RVA: 0x0048D5A0 File Offset: 0x0048B7A0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 362499, RefRangeEnd = 362500, XrefRangeStart = 362499, XrefRangeEnd = 362499, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string GetPlayFabId()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnalyticsDirector.NativeMethodInfoPtr_GetPlayFabId_Public_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06012184 RID: 74116 RVA: 0x0048D5D8 File Offset: 0x0048B7D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 362500, XrefRangeEnd = 362505, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnApplicationQuit()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnalyticsDirector.NativeMethodInfoPtr_OnApplicationQuit_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06012185 RID: 74117 RVA: 0x0048D60C File Offset: 0x0048B80C
		[CallerCount(12)]
		[CachedScanResults(RefRangeStart = 362591, RefRangeEnd = 362603, XrefRangeStart = 362505, XrefRangeEnd = 362591, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void CreateAndSendPlayerSpentAnalyticsEvents(out string spendId, PurchaseCost cost)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			ref IntPtr ptr2 = ref *ptr;
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cost));
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(AnalyticsDirector.NativeMethodInfoPtr_CreateAndSendPlayerSpentAnalyticsEvents_Public_Static_Void_byref_String_PurchaseCost_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			spendId = IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06012186 RID: 74118 RVA: 0x0048D660 File Offset: 0x0048B860
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 362603, XrefRangeEnd = 362605, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AnalyticsDirector() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AnalyticsDirector>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnalyticsDirector.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06012187 RID: 74119 RVA: 0x0009A312 File Offset: 0x00098512
		public AnalyticsDirector(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17005D42 RID: 23874
		// (get) Token: 0x06012188 RID: 74120 RVA: 0x0048D69C File Offset: 0x0048B89C
		// (set) Token: 0x06012189 RID: 74121 RVA: 0x0009A31B File Offset: 0x0009851B
		public unsafe static string TITLE_ID_PROD
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(AnalyticsDirector.NativeFieldInfoPtr_TITLE_ID_PROD, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(AnalyticsDirector.NativeFieldInfoPtr_TITLE_ID_PROD, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17005D43 RID: 23875
		// (get) Token: 0x0601218A RID: 74122 RVA: 0x0048D6BC File Offset: 0x0048B8BC
		// (set) Token: 0x0601218B RID: 74123 RVA: 0x0009A32D File Offset: 0x0009852D
		public unsafe static string TITLE_ID_DEV
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(AnalyticsDirector.NativeFieldInfoPtr_TITLE_ID_DEV, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(AnalyticsDirector.NativeFieldInfoPtr_TITLE_ID_DEV, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17005D44 RID: 23876
		// (get) Token: 0x0601218C RID: 74124 RVA: 0x0048D6DC File Offset: 0x0048B8DC
		// (set) Token: 0x0601218D RID: 74125 RVA: 0x0009A33F File Offset: 0x0009853F
		public unsafe ScriptedBool _analyticsTurnOffSwitch
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnalyticsDirector.NativeFieldInfoPtr__analyticsTurnOffSwitch);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ScriptedBool>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnalyticsDirector.NativeFieldInfoPtr__analyticsTurnOffSwitch), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005D45 RID: 23877
		// (get) Token: 0x0601218E RID: 74126 RVA: 0x0048D70C File Offset: 0x0048B90C
		// (set) Token: 0x0601218F RID: 74127 RVA: 0x0009A35E File Offset: 0x0009855E
		public unsafe ScriptedBool _analyticsCollectionEnabled
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnalyticsDirector.NativeFieldInfoPtr__analyticsCollectionEnabled);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ScriptedBool>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnalyticsDirector.NativeFieldInfoPtr__analyticsCollectionEnabled), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005D46 RID: 23878
		// (get) Token: 0x06012190 RID: 74128 RVA: 0x0048D73C File Offset: 0x0048B93C
		// (set) Token: 0x06012191 RID: 74129 RVA: 0x0009A37D File Offset: 0x0009857D
		public unsafe AnalyticsDirector.EventBehavior _debugEventBehavior
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnalyticsDirector.NativeFieldInfoPtr__debugEventBehavior);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnalyticsDirector.NativeFieldInfoPtr__debugEventBehavior)) = value;
			}
		}

		// Token: 0x17005D47 RID: 23879
		// (get) Token: 0x06012192 RID: 74130 RVA: 0x0048D764 File Offset: 0x0048B964
		// (set) Token: 0x06012193 RID: 74131 RVA: 0x0009A398 File Offset: 0x00098598
		public unsafe string _sr2AnalyticsId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnalyticsDirector.NativeFieldInfoPtr__sr2AnalyticsId);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnalyticsDirector.NativeFieldInfoPtr__sr2AnalyticsId), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17005D48 RID: 23880
		// (get) Token: 0x06012194 RID: 74132 RVA: 0x0048D78C File Offset: 0x0048B98C
		// (set) Token: 0x06012195 RID: 74133 RVA: 0x0009A3B7 File Offset: 0x000985B7
		public unsafe Guid _sr2SessionId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnalyticsDirector.NativeFieldInfoPtr__sr2SessionId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnalyticsDirector.NativeFieldInfoPtr__sr2SessionId)) = value;
			}
		}

		// Token: 0x17005D49 RID: 23881
		// (get) Token: 0x06012196 RID: 74134 RVA: 0x0048D7B4 File Offset: 0x0048B9B4
		// (set) Token: 0x06012197 RID: 74135 RVA: 0x0009A3D2 File Offset: 0x000985D2
		public unsafe string _playFabId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnalyticsDirector.NativeFieldInfoPtr__playFabId);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnalyticsDirector.NativeFieldInfoPtr__playFabId), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17005D4A RID: 23882
		// (get) Token: 0x06012198 RID: 74136 RVA: 0x0048D7DC File Offset: 0x0048B9DC
		// (set) Token: 0x06012199 RID: 74137 RVA: 0x0009A3F1 File Offset: 0x000985F1
		public unsafe bool _isPlayFabLoggedIn
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnalyticsDirector.NativeFieldInfoPtr__isPlayFabLoggedIn);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnalyticsDirector.NativeFieldInfoPtr__isPlayFabLoggedIn)) = value;
			}
		}

		// Token: 0x17005D4B RID: 23883
		// (get) Token: 0x0601219A RID: 74138 RVA: 0x0048D804 File Offset: 0x0048BA04
		// (set) Token: 0x0601219B RID: 74139 RVA: 0x0009A40C File Offset: 0x0009860C
		public unsafe bool _isSetup
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnalyticsDirector.NativeFieldInfoPtr__isSetup);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnalyticsDirector.NativeFieldInfoPtr__isSetup)) = value;
			}
		}

		// Token: 0x17005D4C RID: 23884
		// (get) Token: 0x0601219C RID: 74140 RVA: 0x0048D82C File Offset: 0x0048BA2C
		// (set) Token: 0x0601219D RID: 74141 RVA: 0x0009A427 File Offset: 0x00098627
		public unsafe AnalyticsDirector.EventBehavior _eventBehavior
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnalyticsDirector.NativeFieldInfoPtr__eventBehavior);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnalyticsDirector.NativeFieldInfoPtr__eventBehavior)) = value;
			}
		}

		// Token: 0x17005D4D RID: 23885
		// (get) Token: 0x0601219E RID: 74142 RVA: 0x0048D854 File Offset: 0x0048BA54
		// (set) Token: 0x0601219F RID: 74143 RVA: 0x0009A442 File Offset: 0x00098642
		public unsafe bool IsDevMode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnalyticsDirector.NativeFieldInfoPtr_IsDevMode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnalyticsDirector.NativeFieldInfoPtr_IsDevMode)) = value;
			}
		}

		// Token: 0x17005D4E RID: 23886
		// (get) Token: 0x060121A0 RID: 74144 RVA: 0x0048D87C File Offset: 0x0048BA7C
		// (set) Token: 0x060121A1 RID: 74145 RVA: 0x0009A45D File Offset: 0x0009865D
		public unsafe string _analyticsId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnalyticsDirector.NativeFieldInfoPtr__analyticsId);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnalyticsDirector.NativeFieldInfoPtr__analyticsId), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x0400BC48 RID: 48200
		private static readonly IntPtr NativeFieldInfoPtr_TITLE_ID_PROD;

		// Token: 0x0400BC49 RID: 48201
		private static readonly IntPtr NativeFieldInfoPtr_TITLE_ID_DEV;

		// Token: 0x0400BC4A RID: 48202
		private static readonly IntPtr NativeFieldInfoPtr__analyticsTurnOffSwitch;

		// Token: 0x0400BC4B RID: 48203
		private static readonly IntPtr NativeFieldInfoPtr__analyticsCollectionEnabled;

		// Token: 0x0400BC4C RID: 48204
		private static readonly IntPtr NativeFieldInfoPtr__debugEventBehavior;

		// Token: 0x0400BC4D RID: 48205
		private static readonly IntPtr NativeFieldInfoPtr__sr2AnalyticsId;

		// Token: 0x0400BC4E RID: 48206
		private static readonly IntPtr NativeFieldInfoPtr__sr2SessionId;

		// Token: 0x0400BC4F RID: 48207
		private static readonly IntPtr NativeFieldInfoPtr__playFabId;

		// Token: 0x0400BC50 RID: 48208
		private static readonly IntPtr NativeFieldInfoPtr__isPlayFabLoggedIn;

		// Token: 0x0400BC51 RID: 48209
		private static readonly IntPtr NativeFieldInfoPtr__isSetup;

		// Token: 0x0400BC52 RID: 48210
		private static readonly IntPtr NativeFieldInfoPtr__eventBehavior;

		// Token: 0x0400BC53 RID: 48211
		private static readonly IntPtr NativeFieldInfoPtr_IsDevMode;

		// Token: 0x0400BC54 RID: 48212
		private static readonly IntPtr NativeFieldInfoPtr__analyticsId;

		// Token: 0x0400BC55 RID: 48213
		private static readonly IntPtr NativeMethodInfoPtr_Awake_Public_Void_0;

		// Token: 0x0400BC56 RID: 48214
		private static readonly IntPtr NativeMethodInfoPtr_OnDestroy_Private_Void_0;

		// Token: 0x0400BC57 RID: 48215
		private static readonly IntPtr NativeMethodInfoPtr_Init_Private_Void_String_0;

		// Token: 0x0400BC58 RID: 48216
		private static readonly IntPtr NativeMethodInfoPtr_SetupAnalytics_Private_Void_Boolean_Boolean_0;

		// Token: 0x0400BC59 RID: 48217
		private static readonly IntPtr NativeMethodInfoPtr_IsAnalyticsEnabled_Private_Boolean_0;

		// Token: 0x0400BC5A RID: 48218
		private static readonly IntPtr NativeMethodInfoPtr_AnalyticsCollectionEnabledOnOnValueChanged_Private_Void_Boolean_0;

		// Token: 0x0400BC5B RID: 48219
		private static readonly IntPtr NativeMethodInfoPtr_EnsureSessionId_Private_Void_0;

		// Token: 0x0400BC5C RID: 48220
		private static readonly IntPtr NativeMethodInfoPtr_PlayFabLogin_Public_Void_String_Guid_Action_1_LoginResult_Action_1_PlayFabError_0;

		// Token: 0x0400BC5D RID: 48221
		private static readonly IntPtr NativeMethodInfoPtr_SendSessionMetadataEvent_Private_Void_0;

		// Token: 0x0400BC5E RID: 48222
		private static readonly IntPtr NativeMethodInfoPtr_SendSessionDeviceInfoEvent_Private_Void_0;

		// Token: 0x0400BC5F RID: 48223
		private static readonly IntPtr NativeMethodInfoPtr_SendSessionStartEvent_Private_Void_0;

		// Token: 0x0400BC60 RID: 48224
		private static readonly IntPtr NativeMethodInfoPtr_SendEvent_Public_Void_IAnalyticsEvent_0;

		// Token: 0x0400BC61 RID: 48225
		private static readonly IntPtr NativeMethodInfoPtr_OnPlayFabLoginSuccess_Private_Void_LoginResult_0;

		// Token: 0x0400BC62 RID: 48226
		private static readonly IntPtr NativeMethodInfoPtr_GetPlayFabId_Public_String_0;

		// Token: 0x0400BC63 RID: 48227
		private static readonly IntPtr NativeMethodInfoPtr_OnApplicationQuit_Public_Void_0;

		// Token: 0x0400BC64 RID: 48228
		private static readonly IntPtr NativeMethodInfoPtr_CreateAndSendPlayerSpentAnalyticsEvents_Public_Static_Void_byref_String_PurchaseCost_0;

		// Token: 0x0400BC65 RID: 48229
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x02001901 RID: 6401
		[OriginalName("Assembly-CSharp.dll", "", "EventBehavior")]
		public enum EventBehavior
		{
			// Token: 0x04010C0B RID: 68619
			ONLY_SEND,
			// Token: 0x04010C0C RID: 68620
			ONLY_LOG,
			// Token: 0x04010C0D RID: 68621
			LOG_AND_SEND,
			// Token: 0x04010C0E RID: 68622
			DO_NOTHING
		}

		// Token: 0x02001902 RID: 6402
		[ObfuscatedName("MonomiPark.SlimeRancher.Analytics.AnalyticsDirector+<>c")]
		[Serializable]
		public sealed class __c : Il2CppSystem.Object
		{
			// Token: 0x06019F78 RID: 106360 RVA: 0x00607188 File Offset: 0x00605388
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<AnalyticsDirector.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<AnalyticsDirector>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AnalyticsDirector.__c>.NativeClassPtr);
				AnalyticsDirector.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsDirector.__c>.NativeClassPtr, "<>9");
				AnalyticsDirector.__c.NativeFieldInfoPtr___9__25_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsDirector.__c>.NativeClassPtr, "<>9__25_0");
				AnalyticsDirector.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnalyticsDirector.__c>.NativeClassPtr, 100699054);
				AnalyticsDirector.__c.NativeMethodInfoPtr__SendEvent_b__25_0_Internal_Void_PlayFabError_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnalyticsDirector.__c>.NativeClassPtr, 100699055);
			}

			// Token: 0x06019F79 RID: 106361 RVA: 0x00607204 File Offset: 0x00605404
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AnalyticsDirector.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnalyticsDirector.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019F7A RID: 106362 RVA: 0x00607240 File Offset: 0x00605440
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 361983, XrefRangeEnd = 361988, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _SendEvent_b__25_0(PlayFabError err)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(err);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnalyticsDirector.__c.NativeMethodInfoPtr__SendEvent_b__25_0_Internal_Void_PlayFabError_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019F7B RID: 106363 RVA: 0x000D8EA4 File Offset: 0x000D70A4
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x170083F6 RID: 33782
			// (get) Token: 0x06019F7C RID: 106364 RVA: 0x00607284 File Offset: 0x00605484
			// (set) Token: 0x06019F7D RID: 106365 RVA: 0x000D8EAD File Offset: 0x000D70AD
			public unsafe static AnalyticsDirector.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(AnalyticsDirector.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsDirector.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(AnalyticsDirector.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170083F7 RID: 33783
			// (get) Token: 0x06019F7E RID: 106366 RVA: 0x006072AC File Offset: 0x006054AC
			// (set) Token: 0x06019F7F RID: 106367 RVA: 0x000D8EBF File Offset: 0x000D70BF
			public unsafe static Action<PlayFabError> __9__25_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(AnalyticsDirector.__c.NativeFieldInfoPtr___9__25_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<PlayFabError>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(AnalyticsDirector.__c.NativeFieldInfoPtr___9__25_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04010C0F RID: 68623
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04010C10 RID: 68624
			private static readonly IntPtr NativeFieldInfoPtr___9__25_0;

			// Token: 0x04010C11 RID: 68625
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04010C12 RID: 68626
			private static readonly IntPtr NativeMethodInfoPtr__SendEvent_b__25_0_Internal_Void_PlayFabError_0;
		}

		// Token: 0x02001903 RID: 6403
		[ObfuscatedName("MonomiPark.SlimeRancher.Analytics.AnalyticsDirector+<>c__DisplayClass21_0")]
		public sealed class __c__DisplayClass21_0 : Il2CppSystem.Object
		{
			// Token: 0x06019F80 RID: 106368 RVA: 0x006072D4 File Offset: 0x006054D4
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass21_0()
			{
				Il2CppClassPointerStore<AnalyticsDirector.__c__DisplayClass21_0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<AnalyticsDirector>.NativeClassPtr, "<>c__DisplayClass21_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AnalyticsDirector.__c__DisplayClass21_0>.NativeClassPtr);
				AnalyticsDirector.__c__DisplayClass21_0.NativeFieldInfoPtr___4__this = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsDirector.__c__DisplayClass21_0>.NativeClassPtr, "<>4__this");
				AnalyticsDirector.__c__DisplayClass21_0.NativeFieldInfoPtr_customId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsDirector.__c__DisplayClass21_0>.NativeClassPtr, "customId");
				AnalyticsDirector.__c__DisplayClass21_0.NativeFieldInfoPtr_onSuccess = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsDirector.__c__DisplayClass21_0>.NativeClassPtr, "onSuccess");
				AnalyticsDirector.__c__DisplayClass21_0.NativeFieldInfoPtr_onFailed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsDirector.__c__DisplayClass21_0>.NativeClassPtr, "onFailed");
				AnalyticsDirector.__c__DisplayClass21_0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnalyticsDirector.__c__DisplayClass21_0>.NativeClassPtr, 100699056);
				AnalyticsDirector.__c__DisplayClass21_0.NativeMethodInfoPtr__PlayFabLogin_b__0_Internal_Void_LoginResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnalyticsDirector.__c__DisplayClass21_0>.NativeClassPtr, 100699057);
				AnalyticsDirector.__c__DisplayClass21_0.NativeMethodInfoPtr__PlayFabLogin_b__1_Internal_Void_PlayFabError_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnalyticsDirector.__c__DisplayClass21_0>.NativeClassPtr, 100699058);
			}

			// Token: 0x06019F81 RID: 106369 RVA: 0x0060738C File Offset: 0x0060558C
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass21_0() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AnalyticsDirector.__c__DisplayClass21_0>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnalyticsDirector.__c__DisplayClass21_0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019F82 RID: 106370 RVA: 0x006073C8 File Offset: 0x006055C8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 361988, XrefRangeEnd = 361989, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _PlayFabLogin_b__0(LoginResult result)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(result);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnalyticsDirector.__c__DisplayClass21_0.NativeMethodInfoPtr__PlayFabLogin_b__0_Internal_Void_LoginResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019F83 RID: 106371 RVA: 0x0060740C File Offset: 0x0060560C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 361989, XrefRangeEnd = 362000, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _PlayFabLogin_b__1(PlayFabError error)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(error);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnalyticsDirector.__c__DisplayClass21_0.NativeMethodInfoPtr__PlayFabLogin_b__1_Internal_Void_PlayFabError_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019F84 RID: 106372 RVA: 0x000D8ED1 File Offset: 0x000D70D1
			public __c__DisplayClass21_0(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x170083F8 RID: 33784
			// (get) Token: 0x06019F85 RID: 106373 RVA: 0x00607450 File Offset: 0x00605650
			// (set) Token: 0x06019F86 RID: 106374 RVA: 0x000D8EDA File Offset: 0x000D70DA
			public unsafe AnalyticsDirector __4__this
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnalyticsDirector.__c__DisplayClass21_0.NativeFieldInfoPtr___4__this);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsDirector>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnalyticsDirector.__c__DisplayClass21_0.NativeFieldInfoPtr___4__this), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170083F9 RID: 33785
			// (get) Token: 0x06019F87 RID: 106375 RVA: 0x00607480 File Offset: 0x00605680
			// (set) Token: 0x06019F88 RID: 106376 RVA: 0x000D8EF9 File Offset: 0x000D70F9
			public unsafe string customId
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnalyticsDirector.__c__DisplayClass21_0.NativeFieldInfoPtr_customId);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnalyticsDirector.__c__DisplayClass21_0.NativeFieldInfoPtr_customId), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x170083FA RID: 33786
			// (get) Token: 0x06019F89 RID: 106377 RVA: 0x006074A8 File Offset: 0x006056A8
			// (set) Token: 0x06019F8A RID: 106378 RVA: 0x000D8F18 File Offset: 0x000D7118
			public unsafe Action<LoginResult> onSuccess
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnalyticsDirector.__c__DisplayClass21_0.NativeFieldInfoPtr_onSuccess);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<LoginResult>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnalyticsDirector.__c__DisplayClass21_0.NativeFieldInfoPtr_onSuccess), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170083FB RID: 33787
			// (get) Token: 0x06019F8B RID: 106379 RVA: 0x006074D8 File Offset: 0x006056D8
			// (set) Token: 0x06019F8C RID: 106380 RVA: 0x000D8F37 File Offset: 0x000D7137
			public unsafe Action<PlayFabError> onFailed
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnalyticsDirector.__c__DisplayClass21_0.NativeFieldInfoPtr_onFailed);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<PlayFabError>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnalyticsDirector.__c__DisplayClass21_0.NativeFieldInfoPtr_onFailed), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04010C13 RID: 68627
			private static readonly IntPtr NativeFieldInfoPtr___4__this;

			// Token: 0x04010C14 RID: 68628
			private static readonly IntPtr NativeFieldInfoPtr_customId;

			// Token: 0x04010C15 RID: 68629
			private static readonly IntPtr NativeFieldInfoPtr_onSuccess;

			// Token: 0x04010C16 RID: 68630
			private static readonly IntPtr NativeFieldInfoPtr_onFailed;

			// Token: 0x04010C17 RID: 68631
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04010C18 RID: 68632
			private static readonly IntPtr NativeMethodInfoPtr__PlayFabLogin_b__0_Internal_Void_LoginResult_0;

			// Token: 0x04010C19 RID: 68633
			private static readonly IntPtr NativeMethodInfoPtr__PlayFabLogin_b__1_Internal_Void_PlayFabError_0;
		}
	}
}
