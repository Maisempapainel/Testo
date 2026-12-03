using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine;

namespace Il2CppMonomiPark.UnitPropertySystem
{
	// Token: 0x02000307 RID: 775
	public class ResourceUpdateDefinition : ScriptableObject
	{
		// Token: 0x06004553 RID: 17747 RVA: 0x001BDCBC File Offset: 0x001BBEBC
		// Note: this type is marked as 'beforefieldinit'.
		static ResourceUpdateDefinition()
		{
			Il2CppClassPointerStore<ResourceUpdateDefinition>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.UnitPropertySystem", "ResourceUpdateDefinition");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ResourceUpdateDefinition>.NativeClassPtr);
			ResourceUpdateDefinition.NativeFieldInfoPtr__updateType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceUpdateDefinition>.NativeClassPtr, "_updateType");
			ResourceUpdateDefinition.NativeFieldInfoPtr__startDelay = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceUpdateDefinition>.NativeClassPtr, "_startDelay");
			ResourceUpdateDefinition.NativeFieldInfoPtr__interval = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceUpdateDefinition>.NativeClassPtr, "_interval");
			ResourceUpdateDefinition.NativeFieldInfoPtr__amountPerInterval = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceUpdateDefinition>.NativeClassPtr, "_amountPerInterval");
			ResourceUpdateDefinition.NativeMethodInfoPtr_get_UpdateType_Public_get_ResourceUpdateType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceUpdateDefinition>.NativeClassPtr, 100673163);
			ResourceUpdateDefinition.NativeMethodInfoPtr_GetStartDelay_Public_Single_UnitPropertyTracker_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceUpdateDefinition>.NativeClassPtr, 100673164);
			ResourceUpdateDefinition.NativeMethodInfoPtr_get_Interval_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceUpdateDefinition>.NativeClassPtr, 100673165);
			ResourceUpdateDefinition.NativeMethodInfoPtr_GetAmountPerInterval_Public_Single_UnitPropertyTracker_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceUpdateDefinition>.NativeClassPtr, 100673166);
			ResourceUpdateDefinition.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceUpdateDefinition>.NativeClassPtr, 100673167);
		}

		// Token: 0x170015F3 RID: 5619
		// (get) Token: 0x06004554 RID: 17748 RVA: 0x001BDDA0 File Offset: 0x001BBFA0
		public unsafe ResourceUpdateDefinition.ResourceUpdateType UpdateType
		{
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 269, RefRangeEnd = 276, XrefRangeStart = 269, XrefRangeEnd = 276, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceUpdateDefinition.NativeMethodInfoPtr_get_UpdateType_Public_get_ResourceUpdateType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06004555 RID: 17749 RVA: 0x001BDDDC File Offset: 0x001BBFDC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 117573, XrefRangeEnd = 117578, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float GetStartDelay(UnitPropertyTracker propertyTracker)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(propertyTracker);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceUpdateDefinition.NativeMethodInfoPtr_GetStartDelay_Public_Single_UnitPropertyTracker_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x170015F4 RID: 5620
		// (get) Token: 0x06004556 RID: 17750 RVA: 0x001BDE2C File Offset: 0x001BC02C
		public unsafe float Interval
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 29080, RefRangeEnd = 29081, XrefRangeStart = 29080, XrefRangeEnd = 29081, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceUpdateDefinition.NativeMethodInfoPtr_get_Interval_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06004557 RID: 17751 RVA: 0x001BDE68 File Offset: 0x001BC068
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 117578, XrefRangeEnd = 117583, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float GetAmountPerInterval(UnitPropertyTracker propertyTracker)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(propertyTracker);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceUpdateDefinition.NativeMethodInfoPtr_GetAmountPerInterval_Public_Single_UnitPropertyTracker_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004558 RID: 17752 RVA: 0x001BDEB8 File Offset: 0x001BC0B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 117583, XrefRangeEnd = 117584, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ResourceUpdateDefinition() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ResourceUpdateDefinition>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceUpdateDefinition.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004559 RID: 17753 RVA: 0x000254FC File Offset: 0x000236FC
		public ResourceUpdateDefinition(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x170015EF RID: 5615
		// (get) Token: 0x0600455A RID: 17754 RVA: 0x001BDEF4 File Offset: 0x001BC0F4
		// (set) Token: 0x0600455B RID: 17755 RVA: 0x00025505 File Offset: 0x00023705
		public unsafe ResourceUpdateDefinition.ResourceUpdateType _updateType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceUpdateDefinition.NativeFieldInfoPtr__updateType);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceUpdateDefinition.NativeFieldInfoPtr__updateType)) = value;
			}
		}

		// Token: 0x170015F0 RID: 5616
		// (get) Token: 0x0600455C RID: 17756 RVA: 0x001BDF1C File Offset: 0x001BC11C
		// (set) Token: 0x0600455D RID: 17757 RVA: 0x00025520 File Offset: 0x00023720
		public unsafe PropertyDefinition _startDelay
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceUpdateDefinition.NativeFieldInfoPtr__startDelay);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PropertyDefinition>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceUpdateDefinition.NativeFieldInfoPtr__startDelay), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170015F1 RID: 5617
		// (get) Token: 0x0600455E RID: 17758 RVA: 0x001BDF4C File Offset: 0x001BC14C
		// (set) Token: 0x0600455F RID: 17759 RVA: 0x0002553F File Offset: 0x0002373F
		public unsafe float _interval
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceUpdateDefinition.NativeFieldInfoPtr__interval);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceUpdateDefinition.NativeFieldInfoPtr__interval)) = value;
			}
		}

		// Token: 0x170015F2 RID: 5618
		// (get) Token: 0x06004560 RID: 17760 RVA: 0x001BDF74 File Offset: 0x001BC174
		// (set) Token: 0x06004561 RID: 17761 RVA: 0x0002555A File Offset: 0x0002375A
		public unsafe PropertyDefinition _amountPerInterval
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceUpdateDefinition.NativeFieldInfoPtr__amountPerInterval);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PropertyDefinition>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceUpdateDefinition.NativeFieldInfoPtr__amountPerInterval), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04002E63 RID: 11875
		private static readonly IntPtr NativeFieldInfoPtr__updateType;

		// Token: 0x04002E64 RID: 11876
		private static readonly IntPtr NativeFieldInfoPtr__startDelay;

		// Token: 0x04002E65 RID: 11877
		private static readonly IntPtr NativeFieldInfoPtr__interval;

		// Token: 0x04002E66 RID: 11878
		private static readonly IntPtr NativeFieldInfoPtr__amountPerInterval;

		// Token: 0x04002E67 RID: 11879
		private static readonly IntPtr NativeMethodInfoPtr_get_UpdateType_Public_get_ResourceUpdateType_0;

		// Token: 0x04002E68 RID: 11880
		private static readonly IntPtr NativeMethodInfoPtr_GetStartDelay_Public_Single_UnitPropertyTracker_0;

		// Token: 0x04002E69 RID: 11881
		private static readonly IntPtr NativeMethodInfoPtr_get_Interval_Public_get_Single_0;

		// Token: 0x04002E6A RID: 11882
		private static readonly IntPtr NativeMethodInfoPtr_GetAmountPerInterval_Public_Single_UnitPropertyTracker_0;

		// Token: 0x04002E6B RID: 11883
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x020012EC RID: 4844
		[OriginalName("Assembly-CSharp.dll", "", "ResourceUpdateType")]
		public enum ResourceUpdateType
		{
			// Token: 0x0400E5E2 RID: 58850
			DECREASE,
			// Token: 0x0400E5E3 RID: 58851
			INCREASE
		}
	}
}
