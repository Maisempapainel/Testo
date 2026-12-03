using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.ScriptedValue;
using Il2CppMonomiPark.SlimeRancher.VFX.Weather;
using Il2CppMonomiPark.SlimeRancher.World.SDF;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.Audio
{
	// Token: 0x02000D99 RID: 3481
	public class AudioGroupManager : MonoBehaviour
	{
		// Token: 0x06011E76 RID: 73334 RVA: 0x004823E8 File Offset: 0x004805E8
		// Note: this type is marked as 'beforefieldinit'.
		static AudioGroupManager()
		{
			Il2CppClassPointerStore<AudioGroupManager>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Audio", "AudioGroupManager");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AudioGroupManager>.NativeClassPtr);
			AudioGroupManager.NativeFieldInfoPtr_scriptedFloatIntensity = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioGroupManager>.NativeClassPtr, "scriptedFloatIntensity");
			AudioGroupManager.NativeFieldInfoPtr_WeatherAreaMask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioGroupManager>.NativeClassPtr, "WeatherAreaMask");
			AudioGroupManager.NativeFieldInfoPtr_WeatherMaskOutsideBlendDistance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioGroupManager>.NativeClassPtr, "WeatherMaskOutsideBlendDistance");
			AudioGroupManager.NativeFieldInfoPtr__zoneSDF = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioGroupManager>.NativeClassPtr, "_zoneSDF");
			AudioGroupManager.NativeFieldInfoPtr__extraSDF = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioGroupManager>.NativeClassPtr, "_extraSDF");
			AudioGroupManager.NativeFieldInfoPtr_zoneOffsetSDF = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioGroupManager>.NativeClassPtr, "zoneOffsetSDF");
			AudioGroupManager.NativeFieldInfoPtr_extraOffsetSDF = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioGroupManager>.NativeClassPtr, "extraOffsetSDF");
			AudioGroupManager.NativeFieldInfoPtr_normalGroup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioGroupManager>.NativeClassPtr, "normalGroup");
			AudioGroupManager.NativeFieldInfoPtr_caveGroup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioGroupManager>.NativeClassPtr, "caveGroup");
			AudioGroupManager.NativeFieldInfoPtr_weatherAudioGroups = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioGroupManager>.NativeClassPtr, "weatherAudioGroups");
			AudioGroupManager.NativeFieldInfoPtr_intensity = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioGroupManager>.NativeClassPtr, "intensity");
			AudioGroupManager.NativeFieldInfoPtr_position = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioGroupManager>.NativeClassPtr, "position");
			AudioGroupManager.NativeFieldInfoPtr_activeGroup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioGroupManager>.NativeClassPtr, "activeGroup");
			AudioGroupManager.NativeMethodInfoPtr_OnEnable_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioGroupManager>.NativeClassPtr, 100698610);
			AudioGroupManager.NativeMethodInfoPtr_OnDisable_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioGroupManager>.NativeClassPtr, 100698611);
			AudioGroupManager.NativeMethodInfoPtr_Debug_Protected_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioGroupManager>.NativeClassPtr, 100698612);
			AudioGroupManager.NativeMethodInfoPtr_GetPlayerPosition_Private_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioGroupManager>.NativeClassPtr, 100698613);
			AudioGroupManager.NativeMethodInfoPtr_GetIntensity_Private_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioGroupManager>.NativeClassPtr, 100698614);
			AudioGroupManager.NativeMethodInfoPtr_StopActiveGroup_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioGroupManager>.NativeClassPtr, 100698615);
			AudioGroupManager.NativeMethodInfoPtr_UpdateGroup_Protected_Void_byref_WeatherAudioGroup_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioGroupManager>.NativeClassPtr, 100698616);
			AudioGroupManager.NativeMethodInfoPtr_AddWeatherAudioGroups_Protected_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioGroupManager>.NativeClassPtr, 100698617);
			AudioGroupManager.NativeMethodInfoPtr_UpdateWeatherAudioGroups_Protected_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioGroupManager>.NativeClassPtr, 100698618);
			AudioGroupManager.NativeMethodInfoPtr_Update_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioGroupManager>.NativeClassPtr, 100698619);
			AudioGroupManager.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioGroupManager>.NativeClassPtr, 100698620);
		}

		// Token: 0x06011E77 RID: 73335 RVA: 0x004825F8 File Offset: 0x004807F8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 358141, XrefRangeEnd = 358148, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnEnable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioGroupManager.NativeMethodInfoPtr_OnEnable_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011E78 RID: 73336 RVA: 0x0048262C File Offset: 0x0048082C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 358148, XrefRangeEnd = 358163, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDisable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioGroupManager.NativeMethodInfoPtr_OnDisable_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011E79 RID: 73337 RVA: 0x00482660 File Offset: 0x00480860
		[CallerCount(19222)]
		[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Debug(string str)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(str);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioGroupManager.NativeMethodInfoPtr_Debug_Protected_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011E7A RID: 73338 RVA: 0x004826A4 File Offset: 0x004808A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 358163, XrefRangeEnd = 358168, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Vector3 GetPlayerPosition()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioGroupManager.NativeMethodInfoPtr_GetPlayerPosition_Private_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06011E7B RID: 73339 RVA: 0x004826E0 File Offset: 0x004808E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 358168, XrefRangeEnd = 358171, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float GetIntensity()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioGroupManager.NativeMethodInfoPtr_GetIntensity_Private_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06011E7C RID: 73340 RVA: 0x0048271C File Offset: 0x0048091C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 358171, XrefRangeEnd = 358172, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void StopActiveGroup()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioGroupManager.NativeMethodInfoPtr_StopActiveGroup_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011E7D RID: 73341 RVA: 0x00482750 File Offset: 0x00480950
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 358177, RefRangeEnd = 358180, XrefRangeStart = 358172, XrefRangeEnd = 358177, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateGroup(ref WeatherAudioGroup newActiveGroup, float intensity)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			ref IntPtr ptr2 = ref *ptr;
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtr(newActiveGroup);
			ptr2 = &intPtr;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref intensity;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(AudioGroupManager.NativeMethodInfoPtr_UpdateGroup_Protected_Void_byref_WeatherAudioGroup_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			newActiveGroup = ((intPtr4 == 0) ? null : new WeatherAudioGroup(intPtr4));
		}

		// Token: 0x06011E7E RID: 73342 RVA: 0x004827B8 File Offset: 0x004809B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 358180, XrefRangeEnd = 358190, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void AddWeatherAudioGroups()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), AudioGroupManager.NativeMethodInfoPtr_AddWeatherAudioGroups_Protected_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011E7F RID: 73343 RVA: 0x004827F4 File Offset: 0x004809F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 358190, XrefRangeEnd = 358195, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void UpdateWeatherAudioGroups()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), AudioGroupManager.NativeMethodInfoPtr_UpdateWeatherAudioGroups_Protected_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011E80 RID: 73344 RVA: 0x00482830 File Offset: 0x00480A30
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 358195, XrefRangeEnd = 358211, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Update()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioGroupManager.NativeMethodInfoPtr_Update_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011E81 RID: 73345 RVA: 0x00482864 File Offset: 0x00480A64
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 358211, XrefRangeEnd = 358212, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AudioGroupManager() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AudioGroupManager>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioGroupManager.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011E82 RID: 73346 RVA: 0x00098D5D File Offset: 0x00096F5D
		public AudioGroupManager(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17005C40 RID: 23616
		// (get) Token: 0x06011E83 RID: 73347 RVA: 0x004828A0 File Offset: 0x00480AA0
		// (set) Token: 0x06011E84 RID: 73348 RVA: 0x00098D66 File Offset: 0x00096F66
		public unsafe ScriptedFloat scriptedFloatIntensity
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioGroupManager.NativeFieldInfoPtr_scriptedFloatIntensity);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ScriptedFloat>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioGroupManager.NativeFieldInfoPtr_scriptedFloatIntensity), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005C41 RID: 23617
		// (get) Token: 0x06011E85 RID: 73349 RVA: 0x004828D0 File Offset: 0x00480AD0
		// (set) Token: 0x06011E86 RID: 73350 RVA: 0x00098D85 File Offset: 0x00096F85
		public unsafe WeatherVFXControl.Weather WeatherAreaMask
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioGroupManager.NativeFieldInfoPtr_WeatherAreaMask);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioGroupManager.NativeFieldInfoPtr_WeatherAreaMask)) = value;
			}
		}

		// Token: 0x17005C42 RID: 23618
		// (get) Token: 0x06011E87 RID: 73351 RVA: 0x004828F8 File Offset: 0x00480AF8
		// (set) Token: 0x06011E88 RID: 73352 RVA: 0x00098DA0 File Offset: 0x00096FA0
		public unsafe float WeatherMaskOutsideBlendDistance
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioGroupManager.NativeFieldInfoPtr_WeatherMaskOutsideBlendDistance);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioGroupManager.NativeFieldInfoPtr_WeatherMaskOutsideBlendDistance)) = value;
			}
		}

		// Token: 0x17005C43 RID: 23619
		// (get) Token: 0x06011E89 RID: 73353 RVA: 0x00482920 File Offset: 0x00480B20
		// (set) Token: 0x06011E8A RID: 73354 RVA: 0x00098DBB File Offset: 0x00096FBB
		public unsafe ZoneSDF _zoneSDF
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioGroupManager.NativeFieldInfoPtr__zoneSDF);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ZoneSDF>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioGroupManager.NativeFieldInfoPtr__zoneSDF), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005C44 RID: 23620
		// (get) Token: 0x06011E8B RID: 73355 RVA: 0x00482950 File Offset: 0x00480B50
		// (set) Token: 0x06011E8C RID: 73356 RVA: 0x00098DDA File Offset: 0x00096FDA
		public unsafe ZoneSDF _extraSDF
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioGroupManager.NativeFieldInfoPtr__extraSDF);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ZoneSDF>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioGroupManager.NativeFieldInfoPtr__extraSDF), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005C45 RID: 23621
		// (get) Token: 0x06011E8D RID: 73357 RVA: 0x00482980 File Offset: 0x00480B80
		// (set) Token: 0x06011E8E RID: 73358 RVA: 0x00098DF9 File Offset: 0x00096FF9
		public unsafe float zoneOffsetSDF
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioGroupManager.NativeFieldInfoPtr_zoneOffsetSDF);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioGroupManager.NativeFieldInfoPtr_zoneOffsetSDF)) = value;
			}
		}

		// Token: 0x17005C46 RID: 23622
		// (get) Token: 0x06011E8F RID: 73359 RVA: 0x004829A8 File Offset: 0x00480BA8
		// (set) Token: 0x06011E90 RID: 73360 RVA: 0x00098E14 File Offset: 0x00097014
		public unsafe float extraOffsetSDF
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioGroupManager.NativeFieldInfoPtr_extraOffsetSDF);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioGroupManager.NativeFieldInfoPtr_extraOffsetSDF)) = value;
			}
		}

		// Token: 0x17005C47 RID: 23623
		// (get) Token: 0x06011E91 RID: 73361 RVA: 0x004829D0 File Offset: 0x00480BD0
		// (set) Token: 0x06011E92 RID: 73362 RVA: 0x00098E2F File Offset: 0x0009702F
		public unsafe WeatherAudioGroup normalGroup
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioGroupManager.NativeFieldInfoPtr_normalGroup);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<WeatherAudioGroup>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioGroupManager.NativeFieldInfoPtr_normalGroup), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005C48 RID: 23624
		// (get) Token: 0x06011E93 RID: 73363 RVA: 0x00482A00 File Offset: 0x00480C00
		// (set) Token: 0x06011E94 RID: 73364 RVA: 0x00098E4E File Offset: 0x0009704E
		public unsafe WeatherAudioGroup caveGroup
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioGroupManager.NativeFieldInfoPtr_caveGroup);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<WeatherAudioGroup>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioGroupManager.NativeFieldInfoPtr_caveGroup), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005C49 RID: 23625
		// (get) Token: 0x06011E95 RID: 73365 RVA: 0x00482A30 File Offset: 0x00480C30
		// (set) Token: 0x06011E96 RID: 73366 RVA: 0x00098E6D File Offset: 0x0009706D
		public unsafe List<WeatherAudioGroup> weatherAudioGroups
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioGroupManager.NativeFieldInfoPtr_weatherAudioGroups);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<WeatherAudioGroup>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioGroupManager.NativeFieldInfoPtr_weatherAudioGroups), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005C4A RID: 23626
		// (get) Token: 0x06011E97 RID: 73367 RVA: 0x00482A60 File Offset: 0x00480C60
		// (set) Token: 0x06011E98 RID: 73368 RVA: 0x00098E8C File Offset: 0x0009708C
		public unsafe float intensity
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioGroupManager.NativeFieldInfoPtr_intensity);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioGroupManager.NativeFieldInfoPtr_intensity)) = value;
			}
		}

		// Token: 0x17005C4B RID: 23627
		// (get) Token: 0x06011E99 RID: 73369 RVA: 0x00482A88 File Offset: 0x00480C88
		// (set) Token: 0x06011E9A RID: 73370 RVA: 0x00098EA7 File Offset: 0x000970A7
		public unsafe Vector3 position
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioGroupManager.NativeFieldInfoPtr_position);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioGroupManager.NativeFieldInfoPtr_position)) = value;
			}
		}

		// Token: 0x17005C4C RID: 23628
		// (get) Token: 0x06011E9B RID: 73371 RVA: 0x00482AB0 File Offset: 0x00480CB0
		// (set) Token: 0x06011E9C RID: 73372 RVA: 0x00098EC2 File Offset: 0x000970C2
		public unsafe WeatherAudioGroup activeGroup
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioGroupManager.NativeFieldInfoPtr_activeGroup);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<WeatherAudioGroup>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioGroupManager.NativeFieldInfoPtr_activeGroup), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400BA2D RID: 47661
		private static readonly IntPtr NativeFieldInfoPtr_scriptedFloatIntensity;

		// Token: 0x0400BA2E RID: 47662
		private static readonly IntPtr NativeFieldInfoPtr_WeatherAreaMask;

		// Token: 0x0400BA2F RID: 47663
		private static readonly IntPtr NativeFieldInfoPtr_WeatherMaskOutsideBlendDistance;

		// Token: 0x0400BA30 RID: 47664
		private static readonly IntPtr NativeFieldInfoPtr__zoneSDF;

		// Token: 0x0400BA31 RID: 47665
		private static readonly IntPtr NativeFieldInfoPtr__extraSDF;

		// Token: 0x0400BA32 RID: 47666
		private static readonly IntPtr NativeFieldInfoPtr_zoneOffsetSDF;

		// Token: 0x0400BA33 RID: 47667
		private static readonly IntPtr NativeFieldInfoPtr_extraOffsetSDF;

		// Token: 0x0400BA34 RID: 47668
		private static readonly IntPtr NativeFieldInfoPtr_normalGroup;

		// Token: 0x0400BA35 RID: 47669
		private static readonly IntPtr NativeFieldInfoPtr_caveGroup;

		// Token: 0x0400BA36 RID: 47670
		private static readonly IntPtr NativeFieldInfoPtr_weatherAudioGroups;

		// Token: 0x0400BA37 RID: 47671
		private static readonly IntPtr NativeFieldInfoPtr_intensity;

		// Token: 0x0400BA38 RID: 47672
		private static readonly IntPtr NativeFieldInfoPtr_position;

		// Token: 0x0400BA39 RID: 47673
		private static readonly IntPtr NativeFieldInfoPtr_activeGroup;

		// Token: 0x0400BA3A RID: 47674
		private static readonly IntPtr NativeMethodInfoPtr_OnEnable_Private_Void_0;

		// Token: 0x0400BA3B RID: 47675
		private static readonly IntPtr NativeMethodInfoPtr_OnDisable_Private_Void_0;

		// Token: 0x0400BA3C RID: 47676
		private static readonly IntPtr NativeMethodInfoPtr_Debug_Protected_Void_String_0;

		// Token: 0x0400BA3D RID: 47677
		private static readonly IntPtr NativeMethodInfoPtr_GetPlayerPosition_Private_Vector3_0;

		// Token: 0x0400BA3E RID: 47678
		private static readonly IntPtr NativeMethodInfoPtr_GetIntensity_Private_Single_0;

		// Token: 0x0400BA3F RID: 47679
		private static readonly IntPtr NativeMethodInfoPtr_StopActiveGroup_Private_Void_0;

		// Token: 0x0400BA40 RID: 47680
		private static readonly IntPtr NativeMethodInfoPtr_UpdateGroup_Protected_Void_byref_WeatherAudioGroup_Single_0;

		// Token: 0x0400BA41 RID: 47681
		private static readonly IntPtr NativeMethodInfoPtr_AddWeatherAudioGroups_Protected_Virtual_New_Void_0;

		// Token: 0x0400BA42 RID: 47682
		private static readonly IntPtr NativeMethodInfoPtr_UpdateWeatherAudioGroups_Protected_Virtual_New_Void_0;

		// Token: 0x0400BA43 RID: 47683
		private static readonly IntPtr NativeMethodInfoPtr_Update_Private_Void_0;

		// Token: 0x0400BA44 RID: 47684
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
