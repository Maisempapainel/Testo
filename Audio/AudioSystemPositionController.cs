using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.Audio
{
	// Token: 0x02000D9C RID: 3484
	public class AudioSystemPositionController : MonoBehaviour
	{
		// Token: 0x06011EC1 RID: 73409 RVA: 0x00483238 File Offset: 0x00481438
		// Note: this type is marked as 'beforefieldinit'.
		static AudioSystemPositionController()
		{
			Il2CppClassPointerStore<AudioSystemPositionController>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Audio", "AudioSystemPositionController");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AudioSystemPositionController>.NativeClassPtr);
			AudioSystemPositionController.NativeFieldInfoPtr__cameraCache = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioSystemPositionController>.NativeClassPtr, "_cameraCache");
			AudioSystemPositionController.NativeMethodInfoPtr_Update_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioSystemPositionController>.NativeClassPtr, 100698637);
			AudioSystemPositionController.NativeMethodInfoPtr_UpdateAudioSystemTransform_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioSystemPositionController>.NativeClassPtr, 100698638);
			AudioSystemPositionController.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioSystemPositionController>.NativeClassPtr, 100698639);
		}

		// Token: 0x06011EC2 RID: 73410 RVA: 0x004832B8 File Offset: 0x004814B8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 358573, RefRangeEnd = 358574, XrefRangeStart = 358558, XrefRangeEnd = 358573, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Update()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioSystemPositionController.NativeMethodInfoPtr_Update_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011EC3 RID: 73411 RVA: 0x004832EC File Offset: 0x004814EC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 358573, RefRangeEnd = 358574, XrefRangeStart = 358573, XrefRangeEnd = 358574, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateAudioSystemTransform()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioSystemPositionController.NativeMethodInfoPtr_UpdateAudioSystemTransform_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011EC4 RID: 73412 RVA: 0x00483320 File Offset: 0x00481520
		[CallerCount(391)]
		[CachedScanResults(RefRangeStart = 1566, RefRangeEnd = 1957, XrefRangeStart = 1566, XrefRangeEnd = 1957, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AudioSystemPositionController() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AudioSystemPositionController>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioSystemPositionController.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011EC5 RID: 73413 RVA: 0x00098FD2 File Offset: 0x000971D2
		public AudioSystemPositionController(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17005C55 RID: 23637
		// (get) Token: 0x06011EC6 RID: 73414 RVA: 0x0048335C File Offset: 0x0048155C
		// (set) Token: 0x06011EC7 RID: 73415 RVA: 0x00098FDB File Offset: 0x000971DB
		public unsafe Camera _cameraCache
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioSystemPositionController.NativeFieldInfoPtr__cameraCache);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Camera>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioSystemPositionController.NativeFieldInfoPtr__cameraCache), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400BA5D RID: 47709
		private static readonly IntPtr NativeFieldInfoPtr__cameraCache;

		// Token: 0x0400BA5E RID: 47710
		private static readonly IntPtr NativeMethodInfoPtr_Update_Private_Void_0;

		// Token: 0x0400BA5F RID: 47711
		private static readonly IntPtr NativeMethodInfoPtr_UpdateAudioSystemTransform_Public_Void_0;

		// Token: 0x0400BA60 RID: 47712
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
