using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.ScriptedValue;
using Il2CppMonomiPark.SlimeRancher.SceneManagement;
using Il2CppMonomiPark.SlimeRancher.Script.UI.Pause;
using Il2CppSystem;

namespace Il2CppMonomiPark.SlimeRancher.Audio
{
	// Token: 0x02000D9B RID: 3483
	public class AudioSystemMuter : SRBehaviour
	{
		// Token: 0x06011EA5 RID: 73381 RVA: 0x00482C70 File Offset: 0x00480E70
		// Note: this type is marked as 'beforefieldinit'.
		static AudioSystemMuter()
		{
			Il2CppClassPointerStore<AudioSystemMuter>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Audio", "AudioSystemMuter");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AudioSystemMuter>.NativeClassPtr);
			AudioSystemMuter.NativeFieldInfoPtr__audioSystem = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioSystemMuter>.NativeClassPtr, "_audioSystem");
			AudioSystemMuter.NativeFieldInfoPtr__muteWhenPaused = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioSystemMuter>.NativeClassPtr, "_muteWhenPaused");
			AudioSystemMuter.NativeFieldInfoPtr__muteWhenNotInFocus = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioSystemMuter>.NativeClassPtr, "_muteWhenNotInFocus");
			AudioSystemMuter.NativeFieldInfoPtr__sceneLoader = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioSystemMuter>.NativeClassPtr, "_sceneLoader");
			AudioSystemMuter.NativeFieldInfoPtr__pauseMenuDirector = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioSystemMuter>.NativeClassPtr, "_pauseMenuDirector");
			AudioSystemMuter.NativeFieldInfoPtr__focused = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioSystemMuter>.NativeClassPtr, "_focused");
			AudioSystemMuter.NativeFieldInfoPtr__paused = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioSystemMuter>.NativeClassPtr, "_paused");
			AudioSystemMuter.NativeMethodInfoPtr_OnEnable_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioSystemMuter>.NativeClassPtr, 100698625);
			AudioSystemMuter.NativeMethodInfoPtr_OnDisable_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioSystemMuter>.NativeClassPtr, 100698626);
			AudioSystemMuter.NativeMethodInfoPtr_OnDestroy_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioSystemMuter>.NativeClassPtr, 100698627);
			AudioSystemMuter.NativeMethodInfoPtr_BeforeSceneGroupUnloadedDelegate_Private_Void_SceneGroup_Action_1_SceneLoadErrorData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioSystemMuter>.NativeClassPtr, 100698628);
			AudioSystemMuter.NativeMethodInfoPtr_OnPostSceneGroupLoadedDelegate_Private_Void_SceneGroup_Action_1_SceneLoadErrorData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioSystemMuter>.NativeClassPtr, 100698629);
			AudioSystemMuter.NativeMethodInfoPtr_SubscribeToPauseMenuDirector_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioSystemMuter>.NativeClassPtr, 100698630);
			AudioSystemMuter.NativeMethodInfoPtr_UnsubscribeFromPauseMenuDirector_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioSystemMuter>.NativeClassPtr, 100698631);
			AudioSystemMuter.NativeMethodInfoPtr_OnMuteSettingChanged_Private_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioSystemMuter>.NativeClassPtr, 100698632);
			AudioSystemMuter.NativeMethodInfoPtr_OnPauseChanged_Private_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioSystemMuter>.NativeClassPtr, 100698633);
			AudioSystemMuter.NativeMethodInfoPtr_OnFocusChanged_Private_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioSystemMuter>.NativeClassPtr, 100698634);
			AudioSystemMuter.NativeMethodInfoPtr_ApplyMute_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioSystemMuter>.NativeClassPtr, 100698635);
			AudioSystemMuter.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioSystemMuter>.NativeClassPtr, 100698636);
		}

		// Token: 0x06011EA6 RID: 73382 RVA: 0x00482E1C File Offset: 0x0048101C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 358390, XrefRangeEnd = 358443, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnEnable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioSystemMuter.NativeMethodInfoPtr_OnEnable_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011EA7 RID: 73383 RVA: 0x00482E50 File Offset: 0x00481050
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 358443, XrefRangeEnd = 358495, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDisable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioSystemMuter.NativeMethodInfoPtr_OnDisable_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011EA8 RID: 73384 RVA: 0x00482E84 File Offset: 0x00481084
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 358495, XrefRangeEnd = 358506, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDestroy()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioSystemMuter.NativeMethodInfoPtr_OnDestroy_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011EA9 RID: 73385 RVA: 0x00482EB8 File Offset: 0x004810B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 358506, XrefRangeEnd = 358507, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void BeforeSceneGroupUnloadedDelegate(SceneGroup sceneGroup, Action<SceneLoadErrorData> onFail)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(sceneGroup);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(onFail);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioSystemMuter.NativeMethodInfoPtr_BeforeSceneGroupUnloadedDelegate_Private_Void_SceneGroup_Action_1_SceneLoadErrorData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011EAA RID: 73386 RVA: 0x00482F0C File Offset: 0x0048110C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 358507, XrefRangeEnd = 358508, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnPostSceneGroupLoadedDelegate(SceneGroup sceneGroup, Action<SceneLoadErrorData> onFail)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(sceneGroup);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(onFail);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioSystemMuter.NativeMethodInfoPtr_OnPostSceneGroupLoadedDelegate_Private_Void_SceneGroup_Action_1_SceneLoadErrorData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011EAB RID: 73387 RVA: 0x00482F60 File Offset: 0x00481160
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 358515, RefRangeEnd = 358517, XrefRangeStart = 358508, XrefRangeEnd = 358515, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SubscribeToPauseMenuDirector()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioSystemMuter.NativeMethodInfoPtr_SubscribeToPauseMenuDirector_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011EAC RID: 73388 RVA: 0x00482F94 File Offset: 0x00481194
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 358533, RefRangeEnd = 358535, XrefRangeStart = 358517, XrefRangeEnd = 358533, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UnsubscribeFromPauseMenuDirector()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioSystemMuter.NativeMethodInfoPtr_UnsubscribeFromPauseMenuDirector_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011EAD RID: 73389 RVA: 0x00482FC8 File Offset: 0x004811C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 358535, XrefRangeEnd = 358536, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnMuteSettingChanged(bool value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioSystemMuter.NativeMethodInfoPtr_OnMuteSettingChanged_Private_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011EAE RID: 73390 RVA: 0x00483008 File Offset: 0x00481208
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 358536, XrefRangeEnd = 358537, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnPauseChanged(bool paused)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref paused;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioSystemMuter.NativeMethodInfoPtr_OnPauseChanged_Private_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011EAF RID: 73391 RVA: 0x00483048 File Offset: 0x00481248
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 358537, XrefRangeEnd = 358538, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnFocusChanged(bool focused)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref focused;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioSystemMuter.NativeMethodInfoPtr_OnFocusChanged_Private_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011EB0 RID: 73392 RVA: 0x00483088 File Offset: 0x00481288
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 358552, RefRangeEnd = 358558, XrefRangeStart = 358538, XrefRangeEnd = 358552, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ApplyMute()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioSystemMuter.NativeMethodInfoPtr_ApplyMute_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011EB1 RID: 73393 RVA: 0x004830BC File Offset: 0x004812BC
		[CallerCount(125)]
		[CachedScanResults(RefRangeStart = 40248, RefRangeEnd = 40373, XrefRangeStart = 40248, XrefRangeEnd = 40373, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AudioSystemMuter() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AudioSystemMuter>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioSystemMuter.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011EB2 RID: 73394 RVA: 0x00098EF8 File Offset: 0x000970F8
		public AudioSystemMuter(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17005C4E RID: 23630
		// (get) Token: 0x06011EB3 RID: 73395 RVA: 0x004830F8 File Offset: 0x004812F8
		// (set) Token: 0x06011EB4 RID: 73396 RVA: 0x00098F01 File Offset: 0x00097101
		public unsafe SECTR_AudioSystem _audioSystem
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioSystemMuter.NativeFieldInfoPtr__audioSystem);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SECTR_AudioSystem>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioSystemMuter.NativeFieldInfoPtr__audioSystem), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005C4F RID: 23631
		// (get) Token: 0x06011EB5 RID: 73397 RVA: 0x00483128 File Offset: 0x00481328
		// (set) Token: 0x06011EB6 RID: 73398 RVA: 0x00098F20 File Offset: 0x00097120
		public unsafe ScriptedBool _muteWhenPaused
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioSystemMuter.NativeFieldInfoPtr__muteWhenPaused);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ScriptedBool>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioSystemMuter.NativeFieldInfoPtr__muteWhenPaused), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005C50 RID: 23632
		// (get) Token: 0x06011EB7 RID: 73399 RVA: 0x00483158 File Offset: 0x00481358
		// (set) Token: 0x06011EB8 RID: 73400 RVA: 0x00098F3F File Offset: 0x0009713F
		public unsafe ScriptedBool _muteWhenNotInFocus
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioSystemMuter.NativeFieldInfoPtr__muteWhenNotInFocus);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ScriptedBool>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioSystemMuter.NativeFieldInfoPtr__muteWhenNotInFocus), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005C51 RID: 23633
		// (get) Token: 0x06011EB9 RID: 73401 RVA: 0x00483188 File Offset: 0x00481388
		// (set) Token: 0x06011EBA RID: 73402 RVA: 0x00098F5E File Offset: 0x0009715E
		public unsafe SceneLoader _sceneLoader
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioSystemMuter.NativeFieldInfoPtr__sceneLoader);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SceneLoader>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioSystemMuter.NativeFieldInfoPtr__sceneLoader), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005C52 RID: 23634
		// (get) Token: 0x06011EBB RID: 73403 RVA: 0x004831B8 File Offset: 0x004813B8
		// (set) Token: 0x06011EBC RID: 73404 RVA: 0x00098F7D File Offset: 0x0009717D
		public unsafe PauseMenuDirector _pauseMenuDirector
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioSystemMuter.NativeFieldInfoPtr__pauseMenuDirector);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PauseMenuDirector>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioSystemMuter.NativeFieldInfoPtr__pauseMenuDirector), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005C53 RID: 23635
		// (get) Token: 0x06011EBD RID: 73405 RVA: 0x004831E8 File Offset: 0x004813E8
		// (set) Token: 0x06011EBE RID: 73406 RVA: 0x00098F9C File Offset: 0x0009719C
		public unsafe bool _focused
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioSystemMuter.NativeFieldInfoPtr__focused);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioSystemMuter.NativeFieldInfoPtr__focused)) = value;
			}
		}

		// Token: 0x17005C54 RID: 23636
		// (get) Token: 0x06011EBF RID: 73407 RVA: 0x00483210 File Offset: 0x00481410
		// (set) Token: 0x06011EC0 RID: 73408 RVA: 0x00098FB7 File Offset: 0x000971B7
		public unsafe bool _paused
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioSystemMuter.NativeFieldInfoPtr__paused);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioSystemMuter.NativeFieldInfoPtr__paused)) = value;
			}
		}

		// Token: 0x0400BA4A RID: 47690
		private static readonly IntPtr NativeFieldInfoPtr__audioSystem;

		// Token: 0x0400BA4B RID: 47691
		private static readonly IntPtr NativeFieldInfoPtr__muteWhenPaused;

		// Token: 0x0400BA4C RID: 47692
		private static readonly IntPtr NativeFieldInfoPtr__muteWhenNotInFocus;

		// Token: 0x0400BA4D RID: 47693
		private static readonly IntPtr NativeFieldInfoPtr__sceneLoader;

		// Token: 0x0400BA4E RID: 47694
		private static readonly IntPtr NativeFieldInfoPtr__pauseMenuDirector;

		// Token: 0x0400BA4F RID: 47695
		private static readonly IntPtr NativeFieldInfoPtr__focused;

		// Token: 0x0400BA50 RID: 47696
		private static readonly IntPtr NativeFieldInfoPtr__paused;

		// Token: 0x0400BA51 RID: 47697
		private static readonly IntPtr NativeMethodInfoPtr_OnEnable_Private_Void_0;

		// Token: 0x0400BA52 RID: 47698
		private static readonly IntPtr NativeMethodInfoPtr_OnDisable_Private_Void_0;

		// Token: 0x0400BA53 RID: 47699
		private static readonly IntPtr NativeMethodInfoPtr_OnDestroy_Private_Void_0;

		// Token: 0x0400BA54 RID: 47700
		private static readonly IntPtr NativeMethodInfoPtr_BeforeSceneGroupUnloadedDelegate_Private_Void_SceneGroup_Action_1_SceneLoadErrorData_0;

		// Token: 0x0400BA55 RID: 47701
		private static readonly IntPtr NativeMethodInfoPtr_OnPostSceneGroupLoadedDelegate_Private_Void_SceneGroup_Action_1_SceneLoadErrorData_0;

		// Token: 0x0400BA56 RID: 47702
		private static readonly IntPtr NativeMethodInfoPtr_SubscribeToPauseMenuDirector_Private_Void_0;

		// Token: 0x0400BA57 RID: 47703
		private static readonly IntPtr NativeMethodInfoPtr_UnsubscribeFromPauseMenuDirector_Private_Void_0;

		// Token: 0x0400BA58 RID: 47704
		private static readonly IntPtr NativeMethodInfoPtr_OnMuteSettingChanged_Private_Void_Boolean_0;

		// Token: 0x0400BA59 RID: 47705
		private static readonly IntPtr NativeMethodInfoPtr_OnPauseChanged_Private_Void_Boolean_0;

		// Token: 0x0400BA5A RID: 47706
		private static readonly IntPtr NativeMethodInfoPtr_OnFocusChanged_Private_Void_Boolean_0;

		// Token: 0x0400BA5B RID: 47707
		private static readonly IntPtr NativeMethodInfoPtr_ApplyMute_Private_Void_0;

		// Token: 0x0400BA5C RID: 47708
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
