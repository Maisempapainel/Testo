using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.Web;
using Il2CppSystem;
using Il2CppSystem.Collections;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.Analytics.Gamesight
{
	// Token: 0x02000DC6 RID: 3526
	public static class GamesightEventSender : Il2CppSystem.Object
	{
		// Token: 0x060121D7 RID: 74199 RVA: 0x0048E57C File Offset: 0x0048C77C
		// Note: this type is marked as 'beforefieldinit'.
		static GamesightEventSender()
		{
			Il2CppClassPointerStore<GamesightEventSender>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Analytics.Gamesight", "GamesightEventSender");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GamesightEventSender>.NativeClassPtr);
			GamesightEventSender.NativeFieldInfoPtr_URL = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GamesightEventSender>.NativeClassPtr, "URL");
			GamesightEventSender.NativeFieldInfoPtr_AUTH_TOKEN = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GamesightEventSender>.NativeClassPtr, "AUTH_TOKEN");
			GamesightEventSender.NativeFieldInfoPtr_HASH_SALT = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GamesightEventSender>.NativeClassPtr, "HASH_SALT");
			GamesightEventSender.NativeFieldInfoPtr_LOG_PREFIX = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GamesightEventSender>.NativeClassPtr, "LOG_PREFIX");
			GamesightEventSender.NativeFieldInfoPtr_MAX_ATTEMPTS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GamesightEventSender>.NativeClassPtr, "MAX_ATTEMPTS");
			GamesightEventSender.NativeFieldInfoPtr_SECONDS_BETWEEN_ATTEMPTS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GamesightEventSender>.NativeClassPtr, "SECONDS_BETWEEN_ATTEMPTS");
			GamesightEventSender.NativeFieldInfoPtr_WAIT_BETWEEN_ATTEMPTS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GamesightEventSender>.NativeClassPtr, "WAIT_BETWEEN_ATTEMPTS");
			GamesightEventSender.NativeMethodInfoPtr_SendGameLaunchPostRequest_Public_Static_Coroutine_GameObject_String_Boolean_IWebRequestProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GamesightEventSender>.NativeClassPtr, 100699102);
			GamesightEventSender.NativeMethodInfoPtr_GetPlatform_Private_Static_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GamesightEventSender>.NativeClassPtr, 100699103);
			GamesightEventSender.NativeMethodInfoPtr_SendGameLaunchPostRequestCoroutine_Private_Static_IEnumerator_String_Boolean_IWebRequestProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GamesightEventSender>.NativeClassPtr, 100699104);
			GamesightEventSender.NativeMethodInfoPtr_CheckResult_Private_Static_Boolean_IWebRequest_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GamesightEventSender>.NativeClassPtr, 100699105);
			GamesightEventSender.NativeMethodInfoPtr_HashText_Private_Static_String_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GamesightEventSender>.NativeClassPtr, 100699106);
			GamesightEventSender.NativeMethodInfoPtr_Log_Private_Static_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GamesightEventSender>.NativeClassPtr, 100699107);
			GamesightEventSender.NativeMethodInfoPtr_LogWarning_Private_Static_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GamesightEventSender>.NativeClassPtr, 100699108);
			GamesightEventSender.NativeMethodInfoPtr_LogError_Private_Static_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GamesightEventSender>.NativeClassPtr, 100699109);
		}

		// Token: 0x060121D8 RID: 74200 RVA: 0x0048E6D8 File Offset: 0x0048C8D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 363551, XrefRangeEnd = 363576, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Coroutine SendGameLaunchPostRequest(GameObject coroutineParent, string userId, bool logEvent = false, IWebRequestProvider webRequestProvider = null)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(coroutineParent);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(userId);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref logEvent;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(webRequestProvider);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GamesightEventSender.NativeMethodInfoPtr_SendGameLaunchPostRequest_Public_Static_Coroutine_GameObject_String_Boolean_IWebRequestProvider_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Coroutine>(intPtr3) : null;
		}

		// Token: 0x060121D9 RID: 74201 RVA: 0x0048E750 File Offset: 0x0048C950
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 363576, XrefRangeEnd = 363590, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetPlatform()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GamesightEventSender.NativeMethodInfoPtr_GetPlatform_Private_Static_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060121DA RID: 74202 RVA: 0x0048E77C File Offset: 0x0048C97C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 363590, XrefRangeEnd = 363596, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IEnumerator SendGameLaunchPostRequestCoroutine(string userId, bool logEvent, IWebRequestProvider webRequestProvider)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(userId);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref logEvent;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(webRequestProvider);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GamesightEventSender.NativeMethodInfoPtr_SendGameLaunchPostRequestCoroutine_Private_Static_IEnumerator_String_Boolean_IWebRequestProvider_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x060121DB RID: 74203 RVA: 0x0048E7E0 File Offset: 0x0048C9E0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 363627, RefRangeEnd = 363628, XrefRangeStart = 363596, XrefRangeEnd = 363627, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool CheckResult(IWebRequest request)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(request);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GamesightEventSender.NativeMethodInfoPtr_CheckResult_Private_Static_Boolean_IWebRequest_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060121DC RID: 74204 RVA: 0x0048E824 File Offset: 0x0048CA24
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 363628, XrefRangeEnd = 363641, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string HashText(string text, string salt)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(text);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(salt);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GamesightEventSender.NativeMethodInfoPtr_HashText_Private_Static_String_String_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060121DD RID: 74205 RVA: 0x0048E874 File Offset: 0x0048CA74
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 363648, RefRangeEnd = 363651, XrefRangeStart = 363641, XrefRangeEnd = 363648, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Log(string message)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(message);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GamesightEventSender.NativeMethodInfoPtr_Log_Private_Static_Void_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060121DE RID: 74206 RVA: 0x0048E8AC File Offset: 0x0048CAAC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 363658, RefRangeEnd = 363659, XrefRangeStart = 363651, XrefRangeEnd = 363658, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void LogWarning(string message)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(message);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GamesightEventSender.NativeMethodInfoPtr_LogWarning_Private_Static_Void_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060121DF RID: 74207 RVA: 0x0048E8E4 File Offset: 0x0048CAE4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 363659, XrefRangeEnd = 363666, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void LogError(string message)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(message);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GamesightEventSender.NativeMethodInfoPtr_LogError_Private_Static_Void_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060121E0 RID: 74208 RVA: 0x0009A586 File Offset: 0x00098786
		public GamesightEventSender(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17005D5A RID: 23898
		// (get) Token: 0x060121E1 RID: 74209 RVA: 0x0048E91C File Offset: 0x0048CB1C
		// (set) Token: 0x060121E2 RID: 74210 RVA: 0x0009A58F File Offset: 0x0009878F
		public unsafe static string URL
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(GamesightEventSender.NativeFieldInfoPtr_URL, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(GamesightEventSender.NativeFieldInfoPtr_URL, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17005D5B RID: 23899
		// (get) Token: 0x060121E3 RID: 74211 RVA: 0x0048E93C File Offset: 0x0048CB3C
		// (set) Token: 0x060121E4 RID: 74212 RVA: 0x0009A5A1 File Offset: 0x000987A1
		public unsafe static string AUTH_TOKEN
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(GamesightEventSender.NativeFieldInfoPtr_AUTH_TOKEN, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(GamesightEventSender.NativeFieldInfoPtr_AUTH_TOKEN, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17005D5C RID: 23900
		// (get) Token: 0x060121E5 RID: 74213 RVA: 0x0048E95C File Offset: 0x0048CB5C
		// (set) Token: 0x060121E6 RID: 74214 RVA: 0x0009A5B3 File Offset: 0x000987B3
		public unsafe static string HASH_SALT
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(GamesightEventSender.NativeFieldInfoPtr_HASH_SALT, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(GamesightEventSender.NativeFieldInfoPtr_HASH_SALT, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17005D5D RID: 23901
		// (get) Token: 0x060121E7 RID: 74215 RVA: 0x0048E97C File Offset: 0x0048CB7C
		// (set) Token: 0x060121E8 RID: 74216 RVA: 0x0009A5C5 File Offset: 0x000987C5
		public unsafe static string LOG_PREFIX
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(GamesightEventSender.NativeFieldInfoPtr_LOG_PREFIX, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(GamesightEventSender.NativeFieldInfoPtr_LOG_PREFIX, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17005D5E RID: 23902
		// (get) Token: 0x060121E9 RID: 74217 RVA: 0x0048E99C File Offset: 0x0048CB9C
		// (set) Token: 0x060121EA RID: 74218 RVA: 0x0009A5D7 File Offset: 0x000987D7
		public unsafe static int MAX_ATTEMPTS
		{
			get
			{
				int result;
				IL2CPP.il2cpp_field_static_get_value(GamesightEventSender.NativeFieldInfoPtr_MAX_ATTEMPTS, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(GamesightEventSender.NativeFieldInfoPtr_MAX_ATTEMPTS, (void*)(&value));
			}
		}

		// Token: 0x17005D5F RID: 23903
		// (get) Token: 0x060121EB RID: 74219 RVA: 0x0048E9B8 File Offset: 0x0048CBB8
		// (set) Token: 0x060121EC RID: 74220 RVA: 0x0009A5E5 File Offset: 0x000987E5
		public unsafe static float SECONDS_BETWEEN_ATTEMPTS
		{
			get
			{
				float result;
				IL2CPP.il2cpp_field_static_get_value(GamesightEventSender.NativeFieldInfoPtr_SECONDS_BETWEEN_ATTEMPTS, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(GamesightEventSender.NativeFieldInfoPtr_SECONDS_BETWEEN_ATTEMPTS, (void*)(&value));
			}
		}

		// Token: 0x17005D60 RID: 23904
		// (get) Token: 0x060121ED RID: 74221 RVA: 0x0048E9D4 File Offset: 0x0048CBD4
		// (set) Token: 0x060121EE RID: 74222 RVA: 0x0009A5F3 File Offset: 0x000987F3
		public unsafe static WaitForSecondsRealtime WAIT_BETWEEN_ATTEMPTS
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(GamesightEventSender.NativeFieldInfoPtr_WAIT_BETWEEN_ATTEMPTS, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<WaitForSecondsRealtime>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(GamesightEventSender.NativeFieldInfoPtr_WAIT_BETWEEN_ATTEMPTS, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400BC8A RID: 48266
		private static readonly IntPtr NativeFieldInfoPtr_URL;

		// Token: 0x0400BC8B RID: 48267
		private static readonly IntPtr NativeFieldInfoPtr_AUTH_TOKEN;

		// Token: 0x0400BC8C RID: 48268
		private static readonly IntPtr NativeFieldInfoPtr_HASH_SALT;

		// Token: 0x0400BC8D RID: 48269
		private static readonly IntPtr NativeFieldInfoPtr_LOG_PREFIX;

		// Token: 0x0400BC8E RID: 48270
		private static readonly IntPtr NativeFieldInfoPtr_MAX_ATTEMPTS;

		// Token: 0x0400BC8F RID: 48271
		private static readonly IntPtr NativeFieldInfoPtr_SECONDS_BETWEEN_ATTEMPTS;

		// Token: 0x0400BC90 RID: 48272
		private static readonly IntPtr NativeFieldInfoPtr_WAIT_BETWEEN_ATTEMPTS;

		// Token: 0x0400BC91 RID: 48273
		private static readonly IntPtr NativeMethodInfoPtr_SendGameLaunchPostRequest_Public_Static_Coroutine_GameObject_String_Boolean_IWebRequestProvider_0;

		// Token: 0x0400BC92 RID: 48274
		private static readonly IntPtr NativeMethodInfoPtr_GetPlatform_Private_Static_String_0;

		// Token: 0x0400BC93 RID: 48275
		private static readonly IntPtr NativeMethodInfoPtr_SendGameLaunchPostRequestCoroutine_Private_Static_IEnumerator_String_Boolean_IWebRequestProvider_0;

		// Token: 0x0400BC94 RID: 48276
		private static readonly IntPtr NativeMethodInfoPtr_CheckResult_Private_Static_Boolean_IWebRequest_0;

		// Token: 0x0400BC95 RID: 48277
		private static readonly IntPtr NativeMethodInfoPtr_HashText_Private_Static_String_String_String_0;

		// Token: 0x0400BC96 RID: 48278
		private static readonly IntPtr NativeMethodInfoPtr_Log_Private_Static_Void_String_0;

		// Token: 0x0400BC97 RID: 48279
		private static readonly IntPtr NativeMethodInfoPtr_LogWarning_Private_Static_Void_String_0;

		// Token: 0x0400BC98 RID: 48280
		private static readonly IntPtr NativeMethodInfoPtr_LogError_Private_Static_Void_String_0;

		// Token: 0x02001906 RID: 6406
		[ObfuscatedName("MonomiPark.SlimeRancher.Analytics.Gamesight.GamesightEventSender+<SendGameLaunchPostRequestCoroutine>d__9")]
		public sealed class _SendGameLaunchPostRequestCoroutine_d__9 : Il2CppSystem.Object
		{
			// Token: 0x06019FB8 RID: 106424 RVA: 0x00607CE0 File Offset: 0x00605EE0
			// Note: this type is marked as 'beforefieldinit'.
			static _SendGameLaunchPostRequestCoroutine_d__9()
			{
				Il2CppClassPointerStore<GamesightEventSender._SendGameLaunchPostRequestCoroutine_d__9>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<GamesightEventSender>.NativeClassPtr, "<SendGameLaunchPostRequestCoroutine>d__9");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GamesightEventSender._SendGameLaunchPostRequestCoroutine_d__9>.NativeClassPtr);
				GamesightEventSender._SendGameLaunchPostRequestCoroutine_d__9.NativeFieldInfoPtr___1__state = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GamesightEventSender._SendGameLaunchPostRequestCoroutine_d__9>.NativeClassPtr, "<>1__state");
				GamesightEventSender._SendGameLaunchPostRequestCoroutine_d__9.NativeFieldInfoPtr___2__current = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GamesightEventSender._SendGameLaunchPostRequestCoroutine_d__9>.NativeClassPtr, "<>2__current");
				GamesightEventSender._SendGameLaunchPostRequestCoroutine_d__9.NativeFieldInfoPtr_userId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GamesightEventSender._SendGameLaunchPostRequestCoroutine_d__9>.NativeClassPtr, "userId");
				GamesightEventSender._SendGameLaunchPostRequestCoroutine_d__9.NativeFieldInfoPtr_logEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GamesightEventSender._SendGameLaunchPostRequestCoroutine_d__9>.NativeClassPtr, "logEvent");
				GamesightEventSender._SendGameLaunchPostRequestCoroutine_d__9.NativeFieldInfoPtr_webRequestProvider = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GamesightEventSender._SendGameLaunchPostRequestCoroutine_d__9>.NativeClassPtr, "webRequestProvider");
				GamesightEventSender._SendGameLaunchPostRequestCoroutine_d__9.NativeFieldInfoPtr__jsonBytes_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GamesightEventSender._SendGameLaunchPostRequestCoroutine_d__9>.NativeClassPtr, "<jsonBytes>5__2");
				GamesightEventSender._SendGameLaunchPostRequestCoroutine_d__9.NativeFieldInfoPtr__shouldAttempt_5__3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GamesightEventSender._SendGameLaunchPostRequestCoroutine_d__9>.NativeClassPtr, "<shouldAttempt>5__3");
				GamesightEventSender._SendGameLaunchPostRequestCoroutine_d__9.NativeFieldInfoPtr__attempt_5__4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GamesightEventSender._SendGameLaunchPostRequestCoroutine_d__9>.NativeClassPtr, "<attempt>5__4");
				GamesightEventSender._SendGameLaunchPostRequestCoroutine_d__9.NativeFieldInfoPtr__request_5__5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GamesightEventSender._SendGameLaunchPostRequestCoroutine_d__9>.NativeClassPtr, "<request>5__5");
				GamesightEventSender._SendGameLaunchPostRequestCoroutine_d__9.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GamesightEventSender._SendGameLaunchPostRequestCoroutine_d__9>.NativeClassPtr, 100699111);
				GamesightEventSender._SendGameLaunchPostRequestCoroutine_d__9.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GamesightEventSender._SendGameLaunchPostRequestCoroutine_d__9>.NativeClassPtr, 100699112);
				GamesightEventSender._SendGameLaunchPostRequestCoroutine_d__9.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GamesightEventSender._SendGameLaunchPostRequestCoroutine_d__9>.NativeClassPtr, 100699113);
				GamesightEventSender._SendGameLaunchPostRequestCoroutine_d__9.NativeMethodInfoPtr___m__Finally1_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GamesightEventSender._SendGameLaunchPostRequestCoroutine_d__9>.NativeClassPtr, 100699114);
				GamesightEventSender._SendGameLaunchPostRequestCoroutine_d__9.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GamesightEventSender._SendGameLaunchPostRequestCoroutine_d__9>.NativeClassPtr, 100699115);
				GamesightEventSender._SendGameLaunchPostRequestCoroutine_d__9.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GamesightEventSender._SendGameLaunchPostRequestCoroutine_d__9>.NativeClassPtr, 100699116);
				GamesightEventSender._SendGameLaunchPostRequestCoroutine_d__9.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GamesightEventSender._SendGameLaunchPostRequestCoroutine_d__9>.NativeClassPtr, 100699117);
			}

			// Token: 0x06019FB9 RID: 106425 RVA: 0x00607E4C File Offset: 0x0060604C
			[CallerCount(42)]
			[CachedScanResults(RefRangeStart = 8867, RefRangeEnd = 8909, XrefRangeStart = 8867, XrefRangeEnd = 8909, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe _SendGameLaunchPostRequestCoroutine_d__9(int <>1__state) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GamesightEventSender._SendGameLaunchPostRequestCoroutine_d__9>.NativeClassPtr))
			{
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref <>1__state;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GamesightEventSender._SendGameLaunchPostRequestCoroutine_d__9.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019FBA RID: 106426 RVA: 0x00607E94 File Offset: 0x00606094
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 363372, XrefRangeEnd = 363377, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_IDisposable_Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GamesightEventSender._SendGameLaunchPostRequestCoroutine_d__9.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019FBB RID: 106427 RVA: 0x00607EC8 File Offset: 0x006060C8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 363377, XrefRangeEnd = 363543, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GamesightEventSender._SendGameLaunchPostRequestCoroutine_d__9.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06019FBC RID: 106428 RVA: 0x00607F04 File Offset: 0x00606104
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 363543, XrefRangeEnd = 363546, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void __m__Finally1()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GamesightEventSender._SendGameLaunchPostRequestCoroutine_d__9.NativeMethodInfoPtr___m__Finally1_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x17008412 RID: 33810
			// (get) Token: 0x06019FBD RID: 106429 RVA: 0x00607F38 File Offset: 0x00606138
			public unsafe Il2CppSystem.Object Current
			{
				[CallerCount(20)]
				[CachedScanResults(RefRangeStart = 60, RefRangeEnd = 80, XrefRangeStart = 60, XrefRangeEnd = 80, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GamesightEventSender._SendGameLaunchPostRequestCoroutine_d__9.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppSystem.Object>(intPtr3) : null;
				}
			}

			// Token: 0x06019FBE RID: 106430 RVA: 0x00607F78 File Offset: 0x00606178
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 363546, XrefRangeEnd = 363551, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Collections_IEnumerator_Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GamesightEventSender._SendGameLaunchPostRequestCoroutine_d__9.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x17008413 RID: 33811
			// (get) Token: 0x06019FBF RID: 106431 RVA: 0x00607FAC File Offset: 0x006061AC
			public unsafe Il2CppSystem.Object Current
			{
				[CallerCount(20)]
				[CachedScanResults(RefRangeStart = 60, RefRangeEnd = 80, XrefRangeStart = 60, XrefRangeEnd = 80, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GamesightEventSender._SendGameLaunchPostRequestCoroutine_d__9.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppSystem.Object>(intPtr3) : null;
				}
			}

			// Token: 0x06019FC0 RID: 106432 RVA: 0x000D90A5 File Offset: 0x000D72A5
			public _SendGameLaunchPostRequestCoroutine_d__9(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17008409 RID: 33801
			// (get) Token: 0x06019FC1 RID: 106433 RVA: 0x00607FEC File Offset: 0x006061EC
			// (set) Token: 0x06019FC2 RID: 106434 RVA: 0x000D90AE File Offset: 0x000D72AE
			public unsafe int __1__state
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GamesightEventSender._SendGameLaunchPostRequestCoroutine_d__9.NativeFieldInfoPtr___1__state);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GamesightEventSender._SendGameLaunchPostRequestCoroutine_d__9.NativeFieldInfoPtr___1__state)) = value;
				}
			}

			// Token: 0x1700840A RID: 33802
			// (get) Token: 0x06019FC3 RID: 106435 RVA: 0x00608014 File Offset: 0x00606214
			// (set) Token: 0x06019FC4 RID: 106436 RVA: 0x000D90C9 File Offset: 0x000D72C9
			public unsafe Il2CppSystem.Object __2__current
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GamesightEventSender._SendGameLaunchPostRequestCoroutine_d__9.NativeFieldInfoPtr___2__current);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppSystem.Object>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GamesightEventSender._SendGameLaunchPostRequestCoroutine_d__9.NativeFieldInfoPtr___2__current), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700840B RID: 33803
			// (get) Token: 0x06019FC5 RID: 106437 RVA: 0x00608044 File Offset: 0x00606244
			// (set) Token: 0x06019FC6 RID: 106438 RVA: 0x000D90E8 File Offset: 0x000D72E8
			public unsafe string userId
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GamesightEventSender._SendGameLaunchPostRequestCoroutine_d__9.NativeFieldInfoPtr_userId);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GamesightEventSender._SendGameLaunchPostRequestCoroutine_d__9.NativeFieldInfoPtr_userId), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x1700840C RID: 33804
			// (get) Token: 0x06019FC7 RID: 106439 RVA: 0x0060806C File Offset: 0x0060626C
			// (set) Token: 0x06019FC8 RID: 106440 RVA: 0x000D9107 File Offset: 0x000D7307
			public unsafe bool logEvent
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GamesightEventSender._SendGameLaunchPostRequestCoroutine_d__9.NativeFieldInfoPtr_logEvent);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GamesightEventSender._SendGameLaunchPostRequestCoroutine_d__9.NativeFieldInfoPtr_logEvent)) = value;
				}
			}

			// Token: 0x1700840D RID: 33805
			// (get) Token: 0x06019FC9 RID: 106441 RVA: 0x00608094 File Offset: 0x00606294
			// (set) Token: 0x06019FCA RID: 106442 RVA: 0x000D9122 File Offset: 0x000D7322
			public unsafe IWebRequestProvider webRequestProvider
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GamesightEventSender._SendGameLaunchPostRequestCoroutine_d__9.NativeFieldInfoPtr_webRequestProvider);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IWebRequestProvider>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GamesightEventSender._SendGameLaunchPostRequestCoroutine_d__9.NativeFieldInfoPtr_webRequestProvider), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700840E RID: 33806
			// (get) Token: 0x06019FCB RID: 106443 RVA: 0x006080C4 File Offset: 0x006062C4
			// (set) Token: 0x06019FCC RID: 106444 RVA: 0x000D9141 File Offset: 0x000D7341
			public unsafe Il2CppStructArray<byte> _jsonBytes_5__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GamesightEventSender._SendGameLaunchPostRequestCoroutine_d__9.NativeFieldInfoPtr__jsonBytes_5__2);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GamesightEventSender._SendGameLaunchPostRequestCoroutine_d__9.NativeFieldInfoPtr__jsonBytes_5__2), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700840F RID: 33807
			// (get) Token: 0x06019FCD RID: 106445 RVA: 0x006080F4 File Offset: 0x006062F4
			// (set) Token: 0x06019FCE RID: 106446 RVA: 0x000D9160 File Offset: 0x000D7360
			public unsafe bool _shouldAttempt_5__3
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GamesightEventSender._SendGameLaunchPostRequestCoroutine_d__9.NativeFieldInfoPtr__shouldAttempt_5__3);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GamesightEventSender._SendGameLaunchPostRequestCoroutine_d__9.NativeFieldInfoPtr__shouldAttempt_5__3)) = value;
				}
			}

			// Token: 0x17008410 RID: 33808
			// (get) Token: 0x06019FCF RID: 106447 RVA: 0x0060811C File Offset: 0x0060631C
			// (set) Token: 0x06019FD0 RID: 106448 RVA: 0x000D917B File Offset: 0x000D737B
			public unsafe int _attempt_5__4
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GamesightEventSender._SendGameLaunchPostRequestCoroutine_d__9.NativeFieldInfoPtr__attempt_5__4);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GamesightEventSender._SendGameLaunchPostRequestCoroutine_d__9.NativeFieldInfoPtr__attempt_5__4)) = value;
				}
			}

			// Token: 0x17008411 RID: 33809
			// (get) Token: 0x06019FD1 RID: 106449 RVA: 0x00608144 File Offset: 0x00606344
			// (set) Token: 0x06019FD2 RID: 106450 RVA: 0x000D9196 File Offset: 0x000D7396
			public unsafe IWebRequest _request_5__5
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GamesightEventSender._SendGameLaunchPostRequestCoroutine_d__9.NativeFieldInfoPtr__request_5__5);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IWebRequest>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GamesightEventSender._SendGameLaunchPostRequestCoroutine_d__9.NativeFieldInfoPtr__request_5__5), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04010C33 RID: 68659
			private static readonly IntPtr NativeFieldInfoPtr___1__state;

			// Token: 0x04010C34 RID: 68660
			private static readonly IntPtr NativeFieldInfoPtr___2__current;

			// Token: 0x04010C35 RID: 68661
			private static readonly IntPtr NativeFieldInfoPtr_userId;

			// Token: 0x04010C36 RID: 68662
			private static readonly IntPtr NativeFieldInfoPtr_logEvent;

			// Token: 0x04010C37 RID: 68663
			private static readonly IntPtr NativeFieldInfoPtr_webRequestProvider;

			// Token: 0x04010C38 RID: 68664
			private static readonly IntPtr NativeFieldInfoPtr__jsonBytes_5__2;

			// Token: 0x04010C39 RID: 68665
			private static readonly IntPtr NativeFieldInfoPtr__shouldAttempt_5__3;

			// Token: 0x04010C3A RID: 68666
			private static readonly IntPtr NativeFieldInfoPtr__attempt_5__4;

			// Token: 0x04010C3B RID: 68667
			private static readonly IntPtr NativeFieldInfoPtr__request_5__5;

			// Token: 0x04010C3C RID: 68668
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x04010C3D RID: 68669
			private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

			// Token: 0x04010C3E RID: 68670
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

			// Token: 0x04010C3F RID: 68671
			private static readonly IntPtr NativeMethodInfoPtr___m__Finally1_Private_Void_0;

			// Token: 0x04010C40 RID: 68672
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0;

			// Token: 0x04010C41 RID: 68673
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

			// Token: 0x04010C42 RID: 68674
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;
		}
	}
}
