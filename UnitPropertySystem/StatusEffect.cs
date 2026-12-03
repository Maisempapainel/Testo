using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.Modifiables;
using Il2CppMonomiPark.SlimeRancher.DataModel;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace Il2CppMonomiPark.UnitPropertySystem
{
	// Token: 0x02000308 RID: 776
	public class StatusEffect : Il2CppSystem.Object
	{
		// Token: 0x06004562 RID: 17762 RVA: 0x001BDFA4 File Offset: 0x001BC1A4
		// Note: this type is marked as 'beforefieldinit'.
		static StatusEffect()
		{
			Il2CppClassPointerStore<StatusEffect>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.UnitPropertySystem", "StatusEffect");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StatusEffect>.NativeClassPtr);
			StatusEffect.NativeFieldInfoPtr__definition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StatusEffect>.NativeClassPtr, "_definition");
			StatusEffect.NativeFieldInfoPtr__actorModel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StatusEffect>.NativeClassPtr, "_actorModel");
			StatusEffect.NativeFieldInfoPtr__appliedModifiers = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StatusEffect>.NativeClassPtr, "_appliedModifiers");
			StatusEffect.NativeFieldInfoPtr__sustainedFXObject = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StatusEffect>.NativeClassPtr, "_sustainedFXObject");
			StatusEffect.NativeFieldInfoPtr__expirationTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StatusEffect>.NativeClassPtr, "_expirationTime");
			StatusEffect.NativeFieldInfoPtr__expired = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StatusEffect>.NativeClassPtr, "_expired");
			StatusEffect.NativeMethodInfoPtr__ctor_Public_Void_StatusEffectDefinition_ActorModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StatusEffect>.NativeClassPtr, 100673168);
			StatusEffect.NativeMethodInfoPtr_get_Expired_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StatusEffect>.NativeClassPtr, 100673169);
			StatusEffect.NativeMethodInfoPtr_get_ExpirationTime_Public_get_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StatusEffect>.NativeClassPtr, 100673170);
			StatusEffect.NativeMethodInfoPtr_Apply_Public_Void_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StatusEffect>.NativeClassPtr, 100673171);
			StatusEffect.NativeMethodInfoPtr_Reload_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StatusEffect>.NativeClassPtr, 100673172);
			StatusEffect.NativeMethodInfoPtr_UpdateExpirationTime_Public_Void_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StatusEffect>.NativeClassPtr, 100673173);
			StatusEffect.NativeMethodInfoPtr_UpdateToTime_Public_Void_Double_Boolean_byref_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StatusEffect>.NativeClassPtr, 100673174);
			StatusEffect.NativeMethodInfoPtr_Expire_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StatusEffect>.NativeClassPtr, 100673175);
			StatusEffect.NativeMethodInfoPtr_OnGameobjectCreated_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StatusEffect>.NativeClassPtr, 100673176);
			StatusEffect.NativeMethodInfoPtr_OnGameobjectDestroyed_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StatusEffect>.NativeClassPtr, 100673177);
			StatusEffect.NativeMethodInfoPtr_OnStart_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StatusEffect>.NativeClassPtr, 100673178);
			StatusEffect.NativeMethodInfoPtr_OnRemoved_Protected_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StatusEffect>.NativeClassPtr, 100673179);
			StatusEffect.NativeMethodInfoPtr_ApplyModifiers_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StatusEffect>.NativeClassPtr, 100673180);
			StatusEffect.NativeMethodInfoPtr_ApplyStartFX_Protected_Void_Transform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StatusEffect>.NativeClassPtr, 100673181);
			StatusEffect.NativeMethodInfoPtr_ApplySustainedFX_Protected_Void_Transform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StatusEffect>.NativeClassPtr, 100673182);
			StatusEffect.NativeMethodInfoPtr_ApplyExpirationFX_Protected_Void_Transform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StatusEffect>.NativeClassPtr, 100673183);
			StatusEffect.NativeMethodInfoPtr_RemoveSustainedFX_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StatusEffect>.NativeClassPtr, 100673184);
			StatusEffect.NativeMethodInfoPtr_Push_Public_Void_StatusEffectDefinition_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StatusEffect>.NativeClassPtr, 100673185);
			StatusEffect.NativeMethodInfoPtr_Pull_Public_Void_byref_StatusEffectDefinition_byref_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StatusEffect>.NativeClassPtr, 100673186);
		}

		// Token: 0x06004563 RID: 17763 RVA: 0x001BE1C8 File Offset: 0x001BC3C8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 117594, RefRangeEnd = 117595, XrefRangeStart = 117584, XrefRangeEnd = 117594, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StatusEffect(StatusEffectDefinition definition, ActorModel actorModel) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StatusEffect>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(definition);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(actorModel);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StatusEffect.NativeMethodInfoPtr__ctor_Public_Void_StatusEffectDefinition_ActorModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170015FB RID: 5627
		// (get) Token: 0x06004564 RID: 17764 RVA: 0x001BE228 File Offset: 0x001BC428
		public unsafe bool Expired
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StatusEffect.NativeMethodInfoPtr_get_Expired_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170015FC RID: 5628
		// (get) Token: 0x06004565 RID: 17765 RVA: 0x001BE264 File Offset: 0x001BC464
		public unsafe double ExpirationTime
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StatusEffect.NativeMethodInfoPtr_get_ExpirationTime_Public_get_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06004566 RID: 17766 RVA: 0x001BE2A0 File Offset: 0x001BC4A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 117595, XrefRangeEnd = 117607, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Apply(double expirationTime)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref expirationTime;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StatusEffect.NativeMethodInfoPtr_Apply_Public_Void_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004567 RID: 17767 RVA: 0x001BE2E0 File Offset: 0x001BC4E0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 117608, RefRangeEnd = 117609, XrefRangeStart = 117607, XrefRangeEnd = 117608, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Reload()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StatusEffect.NativeMethodInfoPtr_Reload_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004568 RID: 17768 RVA: 0x001BE314 File Offset: 0x001BC514
		[CallerCount(0)]
		public unsafe void UpdateExpirationTime(double expirationTime)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref expirationTime;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StatusEffect.NativeMethodInfoPtr_UpdateExpirationTime_Public_Void_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004569 RID: 17769 RVA: 0x001BE354 File Offset: 0x001BC554
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 117610, RefRangeEnd = 117611, XrefRangeStart = 117609, XrefRangeEnd = 117610, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateToTime(double time, bool isCurrentTime, out bool remove)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref time;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isCurrentTime;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &remove;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StatusEffect.NativeMethodInfoPtr_UpdateToTime_Public_Void_Double_Boolean_byref_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600456A RID: 17770 RVA: 0x001BE3B0 File Offset: 0x001BC5B0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 117612, RefRangeEnd = 117613, XrefRangeStart = 117611, XrefRangeEnd = 117612, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Expire()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StatusEffect.NativeMethodInfoPtr_Expire_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600456B RID: 17771 RVA: 0x001BE3E4 File Offset: 0x001BC5E4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 117615, RefRangeEnd = 117616, XrefRangeStart = 117613, XrefRangeEnd = 117615, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnGameobjectCreated()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StatusEffect.NativeMethodInfoPtr_OnGameobjectCreated_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600456C RID: 17772 RVA: 0x001BE418 File Offset: 0x001BC618
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 31957, RefRangeEnd = 31958, XrefRangeStart = 31957, XrefRangeEnd = 31958, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnGameobjectDestroyed()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StatusEffect.NativeMethodInfoPtr_OnGameobjectDestroyed_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600456D RID: 17773 RVA: 0x001BE44C File Offset: 0x001BC64C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 117616, XrefRangeEnd = 117628, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnStart()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StatusEffect.NativeMethodInfoPtr_OnStart_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600456E RID: 17774 RVA: 0x001BE480 File Offset: 0x001BC680
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 117663, RefRangeEnd = 117665, XrefRangeStart = 117628, XrefRangeEnd = 117663, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnRemoved(bool skipExpirationFX = false)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref skipExpirationFX;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StatusEffect.NativeMethodInfoPtr_OnRemoved_Protected_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600456F RID: 17775 RVA: 0x001BE4C0 File Offset: 0x001BC6C0
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 117692, RefRangeEnd = 117695, XrefRangeStart = 117665, XrefRangeEnd = 117692, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ApplyModifiers()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StatusEffect.NativeMethodInfoPtr_ApplyModifiers_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004570 RID: 17776 RVA: 0x001BE4F4 File Offset: 0x001BC6F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 117695, XrefRangeEnd = 117701, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ApplyStartFX(Transform transform)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(transform);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StatusEffect.NativeMethodInfoPtr_ApplyStartFX_Protected_Void_Transform_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004571 RID: 17777 RVA: 0x001BE538 File Offset: 0x001BC738
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 117711, RefRangeEnd = 117714, XrefRangeStart = 117701, XrefRangeEnd = 117711, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ApplySustainedFX(Transform transform)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(transform);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StatusEffect.NativeMethodInfoPtr_ApplySustainedFX_Protected_Void_Transform_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004572 RID: 17778 RVA: 0x001BE57C File Offset: 0x001BC77C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 117714, XrefRangeEnd = 117720, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ApplyExpirationFX(Transform transform)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(transform);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StatusEffect.NativeMethodInfoPtr_ApplyExpirationFX_Protected_Void_Transform_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004573 RID: 17779 RVA: 0x001BE5C0 File Offset: 0x001BC7C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 117720, XrefRangeEnd = 117728, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RemoveSustainedFX()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StatusEffect.NativeMethodInfoPtr_RemoveSustainedFX_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004574 RID: 17780 RVA: 0x001BE5F4 File Offset: 0x001BC7F4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 117729, RefRangeEnd = 117730, XrefRangeStart = 117728, XrefRangeEnd = 117729, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Push(StatusEffectDefinition definition, double expirationTime)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(definition);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref expirationTime;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StatusEffect.NativeMethodInfoPtr_Push_Public_Void_StatusEffectDefinition_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004575 RID: 17781 RVA: 0x001BE644 File Offset: 0x001BC844
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 117731, RefRangeEnd = 117732, XrefRangeStart = 117730, XrefRangeEnd = 117731, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Pull(out StatusEffectDefinition definition, out double expirationTime)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			ref IntPtr ptr2 = ref *ptr;
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &expirationTime;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(StatusEffect.NativeMethodInfoPtr_Pull_Public_Void_byref_StatusEffectDefinition_byref_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			definition = ((intPtr4 == 0) ? null : new StatusEffectDefinition(intPtr4));
		}

		// Token: 0x06004576 RID: 17782 RVA: 0x00025579 File Offset: 0x00023779
		public StatusEffect(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x170015F5 RID: 5621
		// (get) Token: 0x06004577 RID: 17783 RVA: 0x001BE6A4 File Offset: 0x001BC8A4
		// (set) Token: 0x06004578 RID: 17784 RVA: 0x00025582 File Offset: 0x00023782
		public unsafe StatusEffectDefinition _definition
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StatusEffect.NativeFieldInfoPtr__definition);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<StatusEffectDefinition>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StatusEffect.NativeFieldInfoPtr__definition), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170015F6 RID: 5622
		// (get) Token: 0x06004579 RID: 17785 RVA: 0x001BE6D4 File Offset: 0x001BC8D4
		// (set) Token: 0x0600457A RID: 17786 RVA: 0x000255A1 File Offset: 0x000237A1
		public unsafe ActorModel _actorModel
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StatusEffect.NativeFieldInfoPtr__actorModel);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ActorModel>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StatusEffect.NativeFieldInfoPtr__actorModel), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170015F7 RID: 5623
		// (get) Token: 0x0600457B RID: 17787 RVA: 0x001BE704 File Offset: 0x001BC904
		// (set) Token: 0x0600457C RID: 17788 RVA: 0x000255C0 File Offset: 0x000237C0
		public unsafe List<ValueTuple<ModifiableFloat, LinkedListNode<FloatModifier>>> _appliedModifiers
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StatusEffect.NativeFieldInfoPtr__appliedModifiers);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<ValueTuple<ModifiableFloat, LinkedListNode<FloatModifier>>>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StatusEffect.NativeFieldInfoPtr__appliedModifiers), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170015F8 RID: 5624
		// (get) Token: 0x0600457D RID: 17789 RVA: 0x001BE734 File Offset: 0x001BC934
		// (set) Token: 0x0600457E RID: 17790 RVA: 0x000255DF File Offset: 0x000237DF
		public unsafe GameObject _sustainedFXObject
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StatusEffect.NativeFieldInfoPtr__sustainedFXObject);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StatusEffect.NativeFieldInfoPtr__sustainedFXObject), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170015F9 RID: 5625
		// (get) Token: 0x0600457F RID: 17791 RVA: 0x001BE764 File Offset: 0x001BC964
		// (set) Token: 0x06004580 RID: 17792 RVA: 0x000255FE File Offset: 0x000237FE
		public unsafe double _expirationTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StatusEffect.NativeFieldInfoPtr__expirationTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StatusEffect.NativeFieldInfoPtr__expirationTime)) = value;
			}
		}

		// Token: 0x170015FA RID: 5626
		// (get) Token: 0x06004581 RID: 17793 RVA: 0x001BE78C File Offset: 0x001BC98C
		// (set) Token: 0x06004582 RID: 17794 RVA: 0x00025619 File Offset: 0x00023819
		public unsafe bool _expired
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StatusEffect.NativeFieldInfoPtr__expired);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StatusEffect.NativeFieldInfoPtr__expired)) = value;
			}
		}

		// Token: 0x04002E6C RID: 11884
		private static readonly IntPtr NativeFieldInfoPtr__definition;

		// Token: 0x04002E6D RID: 11885
		private static readonly IntPtr NativeFieldInfoPtr__actorModel;

		// Token: 0x04002E6E RID: 11886
		private static readonly IntPtr NativeFieldInfoPtr__appliedModifiers;

		// Token: 0x04002E6F RID: 11887
		private static readonly IntPtr NativeFieldInfoPtr__sustainedFXObject;

		// Token: 0x04002E70 RID: 11888
		private static readonly IntPtr NativeFieldInfoPtr__expirationTime;

		// Token: 0x04002E71 RID: 11889
		private static readonly IntPtr NativeFieldInfoPtr__expired;

		// Token: 0x04002E72 RID: 11890
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_StatusEffectDefinition_ActorModel_0;

		// Token: 0x04002E73 RID: 11891
		private static readonly IntPtr NativeMethodInfoPtr_get_Expired_Public_get_Boolean_0;

		// Token: 0x04002E74 RID: 11892
		private static readonly IntPtr NativeMethodInfoPtr_get_ExpirationTime_Public_get_Double_0;

		// Token: 0x04002E75 RID: 11893
		private static readonly IntPtr NativeMethodInfoPtr_Apply_Public_Void_Double_0;

		// Token: 0x04002E76 RID: 11894
		private static readonly IntPtr NativeMethodInfoPtr_Reload_Public_Void_0;

		// Token: 0x04002E77 RID: 11895
		private static readonly IntPtr NativeMethodInfoPtr_UpdateExpirationTime_Public_Void_Double_0;

		// Token: 0x04002E78 RID: 11896
		private static readonly IntPtr NativeMethodInfoPtr_UpdateToTime_Public_Void_Double_Boolean_byref_Boolean_0;

		// Token: 0x04002E79 RID: 11897
		private static readonly IntPtr NativeMethodInfoPtr_Expire_Public_Void_0;

		// Token: 0x04002E7A RID: 11898
		private static readonly IntPtr NativeMethodInfoPtr_OnGameobjectCreated_Public_Void_0;

		// Token: 0x04002E7B RID: 11899
		private static readonly IntPtr NativeMethodInfoPtr_OnGameobjectDestroyed_Public_Void_0;

		// Token: 0x04002E7C RID: 11900
		private static readonly IntPtr NativeMethodInfoPtr_OnStart_Protected_Void_0;

		// Token: 0x04002E7D RID: 11901
		private static readonly IntPtr NativeMethodInfoPtr_OnRemoved_Protected_Void_Boolean_0;

		// Token: 0x04002E7E RID: 11902
		private static readonly IntPtr NativeMethodInfoPtr_ApplyModifiers_Protected_Void_0;

		// Token: 0x04002E7F RID: 11903
		private static readonly IntPtr NativeMethodInfoPtr_ApplyStartFX_Protected_Void_Transform_0;

		// Token: 0x04002E80 RID: 11904
		private static readonly IntPtr NativeMethodInfoPtr_ApplySustainedFX_Protected_Void_Transform_0;

		// Token: 0x04002E81 RID: 11905
		private static readonly IntPtr NativeMethodInfoPtr_ApplyExpirationFX_Protected_Void_Transform_0;

		// Token: 0x04002E82 RID: 11906
		private static readonly IntPtr NativeMethodInfoPtr_RemoveSustainedFX_Protected_Void_0;

		// Token: 0x04002E83 RID: 11907
		private static readonly IntPtr NativeMethodInfoPtr_Push_Public_Void_StatusEffectDefinition_Double_0;

		// Token: 0x04002E84 RID: 11908
		private static readonly IntPtr NativeMethodInfoPtr_Pull_Public_Void_byref_StatusEffectDefinition_byref_Double_0;
	}
}
