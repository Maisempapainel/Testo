using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace Il2CppMonomiPark.SlimeRancher.Audio
{
	// Token: 0x02000D9D RID: 3485
	public static class AudioUtil : Object
	{
		// Token: 0x06011EC8 RID: 73416 RVA: 0x0048338C File Offset: 0x0048158C
		// Note: this type is marked as 'beforefieldinit'.
		static AudioUtil()
		{
			Il2CppClassPointerStore<AudioUtil>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Audio", "AudioUtil");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AudioUtil>.NativeClassPtr);
			AudioUtil.NativeMethodInfoPtr_PlayCue_Public_Static_SECTR_AudioCueInstance_SECTR_AudioCue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioUtil>.NativeClassPtr, 100698640);
			AudioUtil.NativeMethodInfoPtr_PlayErrorCue_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioUtil>.NativeClassPtr, 100698641);
			AudioUtil.NativeMethodInfoPtr_PlayClickCue_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioUtil>.NativeClassPtr, 100698642);
		}

		// Token: 0x06011EC9 RID: 73417 RVA: 0x004833F8 File Offset: 0x004815F8
		[CallerCount(104)]
		[CachedScanResults(RefRangeStart = 358578, RefRangeEnd = 358682, XrefRangeStart = 358574, XrefRangeEnd = 358578, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SECTR_AudioCueInstance PlayCue(SECTR_AudioCue cue)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(cue);
			IntPtr intPtr;
			IntPtr pointer = IL2CPP.il2cpp_runtime_invoke(AudioUtil.NativeMethodInfoPtr_PlayCue_Public_Static_SECTR_AudioCueInstance_SECTR_AudioCue_0, 0, (void**)ptr, ref intPtr);
			Il2CppException.RaiseExceptionIfNecessary(intPtr);
			return new SECTR_AudioCueInstance(pointer);
		}

		// Token: 0x06011ECA RID: 73418 RVA: 0x00483434 File Offset: 0x00481634
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 358686, RefRangeEnd = 358688, XrefRangeStart = 358682, XrefRangeEnd = 358686, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void PlayErrorCue()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioUtil.NativeMethodInfoPtr_PlayErrorCue_Public_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011ECB RID: 73419 RVA: 0x0048345C File Offset: 0x0048165C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 358688, XrefRangeEnd = 358692, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void PlayClickCue()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioUtil.NativeMethodInfoPtr_PlayClickCue_Public_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011ECC RID: 73420 RVA: 0x00098FFA File Offset: 0x000971FA
		public AudioUtil(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x0400BA61 RID: 47713
		private static readonly IntPtr NativeMethodInfoPtr_PlayCue_Public_Static_SECTR_AudioCueInstance_SECTR_AudioCue_0;

		// Token: 0x0400BA62 RID: 47714
		private static readonly IntPtr NativeMethodInfoPtr_PlayErrorCue_Public_Static_Void_0;

		// Token: 0x0400BA63 RID: 47715
		private static readonly IntPtr NativeMethodInfoPtr_PlayClickCue_Public_Static_Void_0;
	}
}
