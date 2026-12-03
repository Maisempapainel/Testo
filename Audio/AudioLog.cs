using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace Il2CppMonomiPark.SlimeRancher.Audio
{
	// Token: 0x02000D9A RID: 3482
	public static class AudioLog : Object
	{
		// Token: 0x06011E9D RID: 73373 RVA: 0x00482AE0 File Offset: 0x00480CE0
		// Note: this type is marked as 'beforefieldinit'.
		static AudioLog()
		{
			Il2CppClassPointerStore<AudioLog>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Audio", "AudioLog");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AudioLog>.NativeClassPtr);
			AudioLog.NativeFieldInfoPtr_DebugLoggingEnabled = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioLog>.NativeClassPtr, "DebugLoggingEnabled");
			AudioLog.NativeMethodInfoPtr_DebugLog_Public_Static_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioLog>.NativeClassPtr, 100698621);
			AudioLog.NativeMethodInfoPtr_DebugLogWarning_Public_Static_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioLog>.NativeClassPtr, 100698622);
			AudioLog.NativeMethodInfoPtr_LogWarning_Public_Static_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioLog>.NativeClassPtr, 100698623);
			AudioLog.NativeMethodInfoPtr_LogError_Public_Static_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioLog>.NativeClassPtr, 100698624);
		}

		// Token: 0x06011E9E RID: 73374 RVA: 0x00482B74 File Offset: 0x00480D74
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 358212, XrefRangeEnd = 358213, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void DebugLog(string message)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(message);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioLog.NativeMethodInfoPtr_DebugLog_Public_Static_Void_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011E9F RID: 73375 RVA: 0x00482BAC File Offset: 0x00480DAC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 358213, XrefRangeEnd = 358214, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void DebugLogWarning(string message)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(message);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioLog.NativeMethodInfoPtr_DebugLogWarning_Public_Static_Void_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011EA0 RID: 73376 RVA: 0x00482BE4 File Offset: 0x00480DE4
		[CallerCount(42)]
		[CachedScanResults(RefRangeStart = 358222, RefRangeEnd = 358264, XrefRangeStart = 358214, XrefRangeEnd = 358222, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void LogWarning(string message)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(message);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioLog.NativeMethodInfoPtr_LogWarning_Public_Static_Void_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011EA1 RID: 73377 RVA: 0x00482C1C File Offset: 0x00480E1C
		[CallerCount(122)]
		[CachedScanResults(RefRangeStart = 358268, RefRangeEnd = 358390, XrefRangeStart = 358264, XrefRangeEnd = 358268, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void LogError(string message)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(message);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioLog.NativeMethodInfoPtr_LogError_Public_Static_Void_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011EA2 RID: 73378 RVA: 0x00098EE1 File Offset: 0x000970E1
		public AudioLog(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17005C4D RID: 23629
		// (get) Token: 0x06011EA3 RID: 73379 RVA: 0x00482C54 File Offset: 0x00480E54
		// (set) Token: 0x06011EA4 RID: 73380 RVA: 0x00098EEA File Offset: 0x000970EA
		public unsafe static bool DebugLoggingEnabled
		{
			get
			{
				bool result;
				IL2CPP.il2cpp_field_static_get_value(AudioLog.NativeFieldInfoPtr_DebugLoggingEnabled, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(AudioLog.NativeFieldInfoPtr_DebugLoggingEnabled, (void*)(&value));
			}
		}

		// Token: 0x0400BA45 RID: 47685
		private static readonly IntPtr NativeFieldInfoPtr_DebugLoggingEnabled;

		// Token: 0x0400BA46 RID: 47686
		private static readonly IntPtr NativeMethodInfoPtr_DebugLog_Public_Static_Void_String_0;

		// Token: 0x0400BA47 RID: 47687
		private static readonly IntPtr NativeMethodInfoPtr_DebugLogWarning_Public_Static_Void_String_0;

		// Token: 0x0400BA48 RID: 47688
		private static readonly IntPtr NativeMethodInfoPtr_LogWarning_Public_Static_Void_String_0;

		// Token: 0x0400BA49 RID: 47689
		private static readonly IntPtr NativeMethodInfoPtr_LogError_Public_Static_Void_String_0;
	}
}
