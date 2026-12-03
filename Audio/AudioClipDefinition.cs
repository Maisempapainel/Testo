using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.Audio.Caption;
using Il2CppMonomiPark.SlimeRancher.Validation;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.Audio
{
	// Token: 0x02000D98 RID: 3480
	public class AudioClipDefinition : ScriptableObject
	{
		// Token: 0x06011E6C RID: 73324 RVA: 0x004821E0 File Offset: 0x004803E0
		// Note: this type is marked as 'beforefieldinit'.
		static AudioClipDefinition()
		{
			Il2CppClassPointerStore<AudioClipDefinition>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Audio", "AudioClipDefinition");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AudioClipDefinition>.NativeClassPtr);
			AudioClipDefinition.NativeFieldInfoPtr__audioCue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioClipDefinition>.NativeClassPtr, "_audioCue");
			AudioClipDefinition.NativeFieldInfoPtr__caption = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioClipDefinition>.NativeClassPtr, "_caption");
			AudioClipDefinition.NativeMethodInfoPtr_get_AudioCue_Public_get_SECTR_AudioCue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioClipDefinition>.NativeClassPtr, 100698606);
			AudioClipDefinition.NativeMethodInfoPtr_get_Caption_Public_get_CaptionDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioClipDefinition>.NativeClassPtr, 100698607);
			AudioClipDefinition.NativeMethodInfoPtr_MonomiPark_SlimeRancher_Validation_IValidatable_Validate_Private_Virtual_Final_New_Void_IValidatableIssueReporter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioClipDefinition>.NativeClassPtr, 100698608);
			AudioClipDefinition.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioClipDefinition>.NativeClassPtr, 100698609);
		}

		// Token: 0x17005C3E RID: 23614
		// (get) Token: 0x06011E6D RID: 73325 RVA: 0x00482288 File Offset: 0x00480488
		public unsafe SECTR_AudioCue AudioCue
		{
			[CallerCount(20)]
			[CachedScanResults(RefRangeStart = 60, RefRangeEnd = 80, XrefRangeStart = 60, XrefRangeEnd = 80, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioClipDefinition.NativeMethodInfoPtr_get_AudioCue_Public_get_SECTR_AudioCue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SECTR_AudioCue>(intPtr3) : null;
			}
		}

		// Token: 0x17005C3F RID: 23615
		// (get) Token: 0x06011E6E RID: 73326 RVA: 0x004822C8 File Offset: 0x004804C8
		public unsafe CaptionDefinition Caption
		{
			[CallerCount(731)]
			[CachedScanResults(RefRangeStart = 276, RefRangeEnd = 1007, XrefRangeStart = 276, XrefRangeEnd = 1007, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioClipDefinition.NativeMethodInfoPtr_get_Caption_Public_get_CaptionDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<CaptionDefinition>(intPtr3) : null;
			}
		}

		// Token: 0x06011E6F RID: 73327 RVA: 0x00482308 File Offset: 0x00480508
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 358133, XrefRangeEnd = 358141, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void MonomiPark_SlimeRancher_Validation_IValidatable_Validate(IValidatableIssueReporter issues)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(issues);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioClipDefinition.NativeMethodInfoPtr_MonomiPark_SlimeRancher_Validation_IValidatable_Validate_Private_Virtual_Final_New_Void_IValidatableIssueReporter_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011E70 RID: 73328 RVA: 0x0048234C File Offset: 0x0048054C
		[CallerCount(96)]
		[CachedScanResults(RefRangeStart = 6817, RefRangeEnd = 6913, XrefRangeStart = 6817, XrefRangeEnd = 6913, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AudioClipDefinition() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AudioClipDefinition>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioClipDefinition.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011E71 RID: 73329 RVA: 0x00098D16 File Offset: 0x00096F16
		public AudioClipDefinition(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17005C3C RID: 23612
		// (get) Token: 0x06011E72 RID: 73330 RVA: 0x00482388 File Offset: 0x00480588
		// (set) Token: 0x06011E73 RID: 73331 RVA: 0x00098D1F File Offset: 0x00096F1F
		public unsafe SECTR_AudioCue _audioCue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioClipDefinition.NativeFieldInfoPtr__audioCue);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SECTR_AudioCue>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioClipDefinition.NativeFieldInfoPtr__audioCue), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005C3D RID: 23613
		// (get) Token: 0x06011E74 RID: 73332 RVA: 0x004823B8 File Offset: 0x004805B8
		// (set) Token: 0x06011E75 RID: 73333 RVA: 0x00098D3E File Offset: 0x00096F3E
		public unsafe CaptionDefinition _caption
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioClipDefinition.NativeFieldInfoPtr__caption);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CaptionDefinition>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioClipDefinition.NativeFieldInfoPtr__caption), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400BA27 RID: 47655
		private static readonly IntPtr NativeFieldInfoPtr__audioCue;

		// Token: 0x0400BA28 RID: 47656
		private static readonly IntPtr NativeFieldInfoPtr__caption;

		// Token: 0x0400BA29 RID: 47657
		private static readonly IntPtr NativeMethodInfoPtr_get_AudioCue_Public_get_SECTR_AudioCue_0;

		// Token: 0x0400BA2A RID: 47658
		private static readonly IntPtr NativeMethodInfoPtr_get_Caption_Public_get_CaptionDefinition_0;

		// Token: 0x0400BA2B RID: 47659
		private static readonly IntPtr NativeMethodInfoPtr_MonomiPark_SlimeRancher_Validation_IValidatable_Validate_Private_Virtual_Final_New_Void_IValidatableIssueReporter_0;

		// Token: 0x0400BA2C RID: 47660
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
