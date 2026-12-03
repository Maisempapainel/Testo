using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.Modifiables;
using Il2CppMonomiPark.SlimeRancher.Util;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace Il2CppMonomiPark.UnitPropertySystem
{
	// Token: 0x02000309 RID: 777
	public class StatusEffectDefinition : ScriptableObjectWithGuid
	{
		// Token: 0x06004583 RID: 17795 RVA: 0x001BE7B4 File Offset: 0x001BC9B4
		// Note: this type is marked as 'beforefieldinit'.
		static StatusEffectDefinition()
		{
			Il2CppClassPointerStore<StatusEffectDefinition>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.UnitPropertySystem", "StatusEffectDefinition");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StatusEffectDefinition>.NativeClassPtr);
			StatusEffectDefinition.NativeFieldInfoPtr_Modifiers = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StatusEffectDefinition>.NativeClassPtr, "Modifiers");
			StatusEffectDefinition.NativeFieldInfoPtr_ActivationFX = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StatusEffectDefinition>.NativeClassPtr, "ActivationFX");
			StatusEffectDefinition.NativeFieldInfoPtr_SustainedFX = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StatusEffectDefinition>.NativeClassPtr, "SustainedFX");
			StatusEffectDefinition.NativeFieldInfoPtr_ExpirationFX = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StatusEffectDefinition>.NativeClassPtr, "ExpirationFX");
			StatusEffectDefinition.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StatusEffectDefinition>.NativeClassPtr, 100673187);
		}

		// Token: 0x06004584 RID: 17796 RVA: 0x001BE848 File Offset: 0x001BCA48
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 117732, XrefRangeEnd = 117740, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StatusEffectDefinition() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StatusEffectDefinition>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StatusEffectDefinition.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004585 RID: 17797 RVA: 0x00025634 File Offset: 0x00023834
		public StatusEffectDefinition(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x170015FD RID: 5629
		// (get) Token: 0x06004586 RID: 17798 RVA: 0x001BE884 File Offset: 0x001BCA84
		// (set) Token: 0x06004587 RID: 17799 RVA: 0x0002563D File Offset: 0x0002383D
		public unsafe List<FloatModifier> Modifiers
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StatusEffectDefinition.NativeFieldInfoPtr_Modifiers);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<FloatModifier>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StatusEffectDefinition.NativeFieldInfoPtr_Modifiers), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170015FE RID: 5630
		// (get) Token: 0x06004588 RID: 17800 RVA: 0x001BE8B4 File Offset: 0x001BCAB4
		// (set) Token: 0x06004589 RID: 17801 RVA: 0x0002565C File Offset: 0x0002385C
		public unsafe GameObject ActivationFX
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StatusEffectDefinition.NativeFieldInfoPtr_ActivationFX);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StatusEffectDefinition.NativeFieldInfoPtr_ActivationFX), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170015FF RID: 5631
		// (get) Token: 0x0600458A RID: 17802 RVA: 0x001BE8E4 File Offset: 0x001BCAE4
		// (set) Token: 0x0600458B RID: 17803 RVA: 0x0002567B File Offset: 0x0002387B
		public unsafe GameObject SustainedFX
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StatusEffectDefinition.NativeFieldInfoPtr_SustainedFX);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StatusEffectDefinition.NativeFieldInfoPtr_SustainedFX), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001600 RID: 5632
		// (get) Token: 0x0600458C RID: 17804 RVA: 0x001BE914 File Offset: 0x001BCB14
		// (set) Token: 0x0600458D RID: 17805 RVA: 0x0002569A File Offset: 0x0002389A
		public unsafe GameObject ExpirationFX
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StatusEffectDefinition.NativeFieldInfoPtr_ExpirationFX);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StatusEffectDefinition.NativeFieldInfoPtr_ExpirationFX), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04002E85 RID: 11909
		private static readonly IntPtr NativeFieldInfoPtr_Modifiers;

		// Token: 0x04002E86 RID: 11910
		private static readonly IntPtr NativeFieldInfoPtr_ActivationFX;

		// Token: 0x04002E87 RID: 11911
		private static readonly IntPtr NativeFieldInfoPtr_SustainedFX;

		// Token: 0x04002E88 RID: 11912
		private static readonly IntPtr NativeFieldInfoPtr_ExpirationFX;

		// Token: 0x04002E89 RID: 11913
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
