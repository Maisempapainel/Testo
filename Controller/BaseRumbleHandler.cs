using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace Il2CppMonomiPark.Controller
{
	// Token: 0x02000341 RID: 833
	public class BaseRumbleHandler : MonoBehaviour
	{
		// Token: 0x06004951 RID: 18769 RVA: 0x001CC014 File Offset: 0x001CA214
		// Note: this type is marked as 'beforefieldinit'.
		static BaseRumbleHandler()
		{
			Il2CppClassPointerStore<BaseRumbleHandler>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.Controller", "BaseRumbleHandler");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BaseRumbleHandler>.NativeClassPtr);
			BaseRumbleHandler.NativeFieldInfoPtr_rumbleEnabled = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseRumbleHandler>.NativeClassPtr, "rumbleEnabled");
			BaseRumbleHandler.NativeFieldInfoPtr_rumbles = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseRumbleHandler>.NativeClassPtr, "rumbles");
			BaseRumbleHandler.NativeFieldInfoPtr_aggregateRumblePower = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseRumbleHandler>.NativeClassPtr, "aggregateRumblePower");
			BaseRumbleHandler.NativeFieldInfoPtr_toRemove = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseRumbleHandler>.NativeClassPtr, "toRemove");
			BaseRumbleHandler.NativeMethodInfoPtr_AddRumble_Public_Virtual_Final_New_Void_Rumble_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseRumbleHandler>.NativeClassPtr, 100673643);
			BaseRumbleHandler.NativeMethodInfoPtr_Awake_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseRumbleHandler>.NativeClassPtr, 100673644);
			BaseRumbleHandler.NativeMethodInfoPtr_Update_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseRumbleHandler>.NativeClassPtr, 100673645);
			BaseRumbleHandler.NativeMethodInfoPtr_AggregateRumbles_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseRumbleHandler>.NativeClassPtr, 100673646);
			BaseRumbleHandler.NativeMethodInfoPtr_ApplyRumble_Private_Void_Rumble_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseRumbleHandler>.NativeClassPtr, 100673647);
			BaseRumbleHandler.NativeMethodInfoPtr_CleanupRumbles_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseRumbleHandler>.NativeClassPtr, 100673648);
			BaseRumbleHandler.NativeMethodInfoPtr_ApplyRumblePower_Protected_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseRumbleHandler>.NativeClassPtr, 100673649);
			BaseRumbleHandler.NativeMethodInfoPtr_EnableRumble_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseRumbleHandler>.NativeClassPtr, 100673650);
			BaseRumbleHandler.NativeMethodInfoPtr_DisableRumble_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseRumbleHandler>.NativeClassPtr, 100673651);
			BaseRumbleHandler.NativeMethodInfoPtr_IsRumbleEnabled_Public_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseRumbleHandler>.NativeClassPtr, 100673652);
			BaseRumbleHandler.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseRumbleHandler>.NativeClassPtr, 100673653);
		}

		// Token: 0x06004952 RID: 18770 RVA: 0x001CC170 File Offset: 0x001CA370
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 120666, XrefRangeEnd = 120675, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void AddRumble(Rumble rumble)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(rumble);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseRumbleHandler.NativeMethodInfoPtr_AddRumble_Public_Virtual_Final_New_Void_Rumble_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004953 RID: 18771 RVA: 0x001CC1B4 File Offset: 0x001CA3B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 120675, XrefRangeEnd = 120703, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Awake()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseRumbleHandler.NativeMethodInfoPtr_Awake_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004954 RID: 18772 RVA: 0x001CC1E8 File Offset: 0x001CA3E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 120703, XrefRangeEnd = 120705, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Update()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseRumbleHandler.NativeMethodInfoPtr_Update_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004955 RID: 18773 RVA: 0x001CC21C File Offset: 0x001CA41C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 120744, RefRangeEnd = 120745, XrefRangeStart = 120705, XrefRangeEnd = 120744, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AggregateRumbles()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseRumbleHandler.NativeMethodInfoPtr_AggregateRumbles_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004956 RID: 18774 RVA: 0x001CC250 File Offset: 0x001CA450
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 120755, RefRangeEnd = 120756, XrefRangeStart = 120745, XrefRangeEnd = 120755, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ApplyRumble(Rumble rumble)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(rumble);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseRumbleHandler.NativeMethodInfoPtr_ApplyRumble_Private_Void_Rumble_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004957 RID: 18775 RVA: 0x001CC294 File Offset: 0x001CA494
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 120778, RefRangeEnd = 120779, XrefRangeStart = 120756, XrefRangeEnd = 120778, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CleanupRumbles()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseRumbleHandler.NativeMethodInfoPtr_CleanupRumbles_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004958 RID: 18776 RVA: 0x001CC2C8 File Offset: 0x001CA4C8
		[CallerCount(0)]
		public unsafe virtual void ApplyRumblePower()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseRumbleHandler.NativeMethodInfoPtr_ApplyRumblePower_Protected_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004959 RID: 18777 RVA: 0x001CC304 File Offset: 0x001CA504
		[CallerCount(0)]
		public unsafe virtual void EnableRumble()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseRumbleHandler.NativeMethodInfoPtr_EnableRumble_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600495A RID: 18778 RVA: 0x001CC338 File Offset: 0x001CA538
		[CallerCount(0)]
		public unsafe virtual void DisableRumble()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseRumbleHandler.NativeMethodInfoPtr_DisableRumble_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600495B RID: 18779 RVA: 0x001CC36C File Offset: 0x001CA56C
		[CallerCount(0)]
		public unsafe virtual bool IsRumbleEnabled()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseRumbleHandler.NativeMethodInfoPtr_IsRumbleEnabled_Public_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600495C RID: 18780 RVA: 0x001CC3A8 File Offset: 0x001CA5A8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 120779, XrefRangeEnd = 120806, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe BaseRumbleHandler() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BaseRumbleHandler>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseRumbleHandler.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600495D RID: 18781 RVA: 0x0002724F File Offset: 0x0002544F
		public BaseRumbleHandler(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17001763 RID: 5987
		// (get) Token: 0x0600495E RID: 18782 RVA: 0x001CC3E4 File Offset: 0x001CA5E4
		// (set) Token: 0x0600495F RID: 18783 RVA: 0x00027258 File Offset: 0x00025458
		public unsafe bool rumbleEnabled
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseRumbleHandler.NativeFieldInfoPtr_rumbleEnabled);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseRumbleHandler.NativeFieldInfoPtr_rumbleEnabled)) = value;
			}
		}

		// Token: 0x17001764 RID: 5988
		// (get) Token: 0x06004960 RID: 18784 RVA: 0x001CC40C File Offset: 0x001CA60C
		// (set) Token: 0x06004961 RID: 18785 RVA: 0x00027273 File Offset: 0x00025473
		public unsafe Dictionary<Rumble.Motor, List<Rumble>> rumbles
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseRumbleHandler.NativeFieldInfoPtr_rumbles);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<Rumble.Motor, List<Rumble>>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseRumbleHandler.NativeFieldInfoPtr_rumbles), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001765 RID: 5989
		// (get) Token: 0x06004962 RID: 18786 RVA: 0x001CC43C File Offset: 0x001CA63C
		// (set) Token: 0x06004963 RID: 18787 RVA: 0x00027292 File Offset: 0x00025492
		public unsafe Dictionary<Rumble.Motor, int> aggregateRumblePower
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseRumbleHandler.NativeFieldInfoPtr_aggregateRumblePower);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<Rumble.Motor, int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseRumbleHandler.NativeFieldInfoPtr_aggregateRumblePower), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001766 RID: 5990
		// (get) Token: 0x06004964 RID: 18788 RVA: 0x001CC46C File Offset: 0x001CA66C
		// (set) Token: 0x06004965 RID: 18789 RVA: 0x000272B1 File Offset: 0x000254B1
		public unsafe List<Rumble> toRemove
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseRumbleHandler.NativeFieldInfoPtr_toRemove);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<Rumble>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseRumbleHandler.NativeFieldInfoPtr_toRemove), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04003110 RID: 12560
		private static readonly IntPtr NativeFieldInfoPtr_rumbleEnabled;

		// Token: 0x04003111 RID: 12561
		private static readonly IntPtr NativeFieldInfoPtr_rumbles;

		// Token: 0x04003112 RID: 12562
		private static readonly IntPtr NativeFieldInfoPtr_aggregateRumblePower;

		// Token: 0x04003113 RID: 12563
		private static readonly IntPtr NativeFieldInfoPtr_toRemove;

		// Token: 0x04003114 RID: 12564
		private static readonly IntPtr NativeMethodInfoPtr_AddRumble_Public_Virtual_Final_New_Void_Rumble_0;

		// Token: 0x04003115 RID: 12565
		private static readonly IntPtr NativeMethodInfoPtr_Awake_Private_Void_0;

		// Token: 0x04003116 RID: 12566
		private static readonly IntPtr NativeMethodInfoPtr_Update_Private_Void_0;

		// Token: 0x04003117 RID: 12567
		private static readonly IntPtr NativeMethodInfoPtr_AggregateRumbles_Private_Void_0;

		// Token: 0x04003118 RID: 12568
		private static readonly IntPtr NativeMethodInfoPtr_ApplyRumble_Private_Void_Rumble_0;

		// Token: 0x04003119 RID: 12569
		private static readonly IntPtr NativeMethodInfoPtr_CleanupRumbles_Private_Void_0;

		// Token: 0x0400311A RID: 12570
		private static readonly IntPtr NativeMethodInfoPtr_ApplyRumblePower_Protected_Abstract_Virtual_New_Void_0;

		// Token: 0x0400311B RID: 12571
		private static readonly IntPtr NativeMethodInfoPtr_EnableRumble_Public_Virtual_Final_New_Void_0;

		// Token: 0x0400311C RID: 12572
		private static readonly IntPtr NativeMethodInfoPtr_DisableRumble_Public_Virtual_Final_New_Void_0;

		// Token: 0x0400311D RID: 12573
		private static readonly IntPtr NativeMethodInfoPtr_IsRumbleEnabled_Public_Virtual_Final_New_Boolean_0;

		// Token: 0x0400311E RID: 12574
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;
	}
}
