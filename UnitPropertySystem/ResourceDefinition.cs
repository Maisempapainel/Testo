using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine;

namespace Il2CppMonomiPark.UnitPropertySystem
{
	// Token: 0x02000305 RID: 773
	public class ResourceDefinition : ScriptableObject
	{
		// Token: 0x0600453D RID: 17725 RVA: 0x001BD8C8 File Offset: 0x001BBAC8
		// Note: this type is marked as 'beforefieldinit'.
		static ResourceDefinition()
		{
			Il2CppClassPointerStore<ResourceDefinition>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.UnitPropertySystem", "ResourceDefinition");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ResourceDefinition>.NativeClassPtr);
			ResourceDefinition.NativeFieldInfoPtr__minValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceDefinition>.NativeClassPtr, "_minValue");
			ResourceDefinition.NativeFieldInfoPtr__maxValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceDefinition>.NativeClassPtr, "_maxValue");
			ResourceDefinition.NativeFieldInfoPtr__defaultValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceDefinition>.NativeClassPtr, "_defaultValue");
			ResourceDefinition.NativeFieldInfoPtr__defaultUpdateDefinition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceDefinition>.NativeClassPtr, "_defaultUpdateDefinition");
			ResourceDefinition.NativeFieldInfoPtr__activeUpdateDefinition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceDefinition>.NativeClassPtr, "_activeUpdateDefinition");
			ResourceDefinition.NativeMethodInfoPtr_get_MinValue_Public_get_PropertyDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceDefinition>.NativeClassPtr, 100673155);
			ResourceDefinition.NativeMethodInfoPtr_get_MaxValue_Public_get_PropertyDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceDefinition>.NativeClassPtr, 100673156);
			ResourceDefinition.NativeMethodInfoPtr_get_DefaultValue_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceDefinition>.NativeClassPtr, 100673157);
			ResourceDefinition.NativeMethodInfoPtr_get_ActiveUpdateDefinition_Public_get_ResourceUpdateDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceDefinition>.NativeClassPtr, 100673158);
			ResourceDefinition.NativeMethodInfoPtr_ChangeUpdateDefinition_Public_Void_ResourceUpdateDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceDefinition>.NativeClassPtr, 100673159);
			ResourceDefinition.NativeMethodInfoPtr_SetUpdateDefinitionToDefault_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceDefinition>.NativeClassPtr, 100673160);
			ResourceDefinition.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceDefinition>.NativeClassPtr, 100673161);
		}

		// Token: 0x170015EB RID: 5611
		// (get) Token: 0x0600453E RID: 17726 RVA: 0x001BD9E8 File Offset: 0x001BBBE8
		public unsafe PropertyDefinition MinValue
		{
			[CallerCount(20)]
			[CachedScanResults(RefRangeStart = 60, RefRangeEnd = 80, XrefRangeStart = 60, XrefRangeEnd = 80, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceDefinition.NativeMethodInfoPtr_get_MinValue_Public_get_PropertyDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<PropertyDefinition>(intPtr3) : null;
			}
		}

		// Token: 0x170015EC RID: 5612
		// (get) Token: 0x0600453F RID: 17727 RVA: 0x001BDA28 File Offset: 0x001BBC28
		public unsafe PropertyDefinition MaxValue
		{
			[CallerCount(731)]
			[CachedScanResults(RefRangeStart = 276, RefRangeEnd = 1007, XrefRangeStart = 276, XrefRangeEnd = 1007, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceDefinition.NativeMethodInfoPtr_get_MaxValue_Public_get_PropertyDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<PropertyDefinition>(intPtr3) : null;
			}
		}

		// Token: 0x170015ED RID: 5613
		// (get) Token: 0x06004540 RID: 17728 RVA: 0x001BDA68 File Offset: 0x001BBC68
		public unsafe float DefaultValue
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 29080, RefRangeEnd = 29081, XrefRangeStart = 29080, XrefRangeEnd = 29081, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceDefinition.NativeMethodInfoPtr_get_DefaultValue_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170015EE RID: 5614
		// (get) Token: 0x06004541 RID: 17729 RVA: 0x001BDAA4 File Offset: 0x001BBCA4
		public unsafe ResourceUpdateDefinition ActiveUpdateDefinition
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 117567, RefRangeEnd = 117569, XrefRangeStart = 117562, XrefRangeEnd = 117567, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceDefinition.NativeMethodInfoPtr_get_ActiveUpdateDefinition_Public_get_ResourceUpdateDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ResourceUpdateDefinition>(intPtr3) : null;
			}
		}

		// Token: 0x06004542 RID: 17730 RVA: 0x001BDAE4 File Offset: 0x001BBCE4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ChangeUpdateDefinition(ResourceUpdateDefinition updateDef)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(updateDef);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceDefinition.NativeMethodInfoPtr_ChangeUpdateDefinition_Public_Void_ResourceUpdateDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004543 RID: 17731 RVA: 0x001BDB28 File Offset: 0x001BBD28
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 117569, XrefRangeEnd = 117570, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetUpdateDefinitionToDefault()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceDefinition.NativeMethodInfoPtr_SetUpdateDefinitionToDefault_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004544 RID: 17732 RVA: 0x001BDB5C File Offset: 0x001BBD5C
		[CallerCount(96)]
		[CachedScanResults(RefRangeStart = 6817, RefRangeEnd = 6913, XrefRangeStart = 6817, XrefRangeEnd = 6913, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ResourceDefinition() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ResourceDefinition>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceDefinition.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004545 RID: 17733 RVA: 0x0002541A File Offset: 0x0002361A
		public ResourceDefinition(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x170015E6 RID: 5606
		// (get) Token: 0x06004546 RID: 17734 RVA: 0x001BDB98 File Offset: 0x001BBD98
		// (set) Token: 0x06004547 RID: 17735 RVA: 0x00025423 File Offset: 0x00023623
		public unsafe PropertyDefinition _minValue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceDefinition.NativeFieldInfoPtr__minValue);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PropertyDefinition>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceDefinition.NativeFieldInfoPtr__minValue), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170015E7 RID: 5607
		// (get) Token: 0x06004548 RID: 17736 RVA: 0x001BDBC8 File Offset: 0x001BBDC8
		// (set) Token: 0x06004549 RID: 17737 RVA: 0x00025442 File Offset: 0x00023642
		public unsafe PropertyDefinition _maxValue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceDefinition.NativeFieldInfoPtr__maxValue);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PropertyDefinition>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceDefinition.NativeFieldInfoPtr__maxValue), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170015E8 RID: 5608
		// (get) Token: 0x0600454A RID: 17738 RVA: 0x001BDBF8 File Offset: 0x001BBDF8
		// (set) Token: 0x0600454B RID: 17739 RVA: 0x00025461 File Offset: 0x00023661
		public unsafe float _defaultValue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceDefinition.NativeFieldInfoPtr__defaultValue);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceDefinition.NativeFieldInfoPtr__defaultValue)) = value;
			}
		}

		// Token: 0x170015E9 RID: 5609
		// (get) Token: 0x0600454C RID: 17740 RVA: 0x001BDC20 File Offset: 0x001BBE20
		// (set) Token: 0x0600454D RID: 17741 RVA: 0x0002547C File Offset: 0x0002367C
		public unsafe ResourceUpdateDefinition _defaultUpdateDefinition
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceDefinition.NativeFieldInfoPtr__defaultUpdateDefinition);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ResourceUpdateDefinition>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceDefinition.NativeFieldInfoPtr__defaultUpdateDefinition), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170015EA RID: 5610
		// (get) Token: 0x0600454E RID: 17742 RVA: 0x001BDC50 File Offset: 0x001BBE50
		// (set) Token: 0x0600454F RID: 17743 RVA: 0x0002549B File Offset: 0x0002369B
		public unsafe ResourceUpdateDefinition _activeUpdateDefinition
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceDefinition.NativeFieldInfoPtr__activeUpdateDefinition);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ResourceUpdateDefinition>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceDefinition.NativeFieldInfoPtr__activeUpdateDefinition), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04002E56 RID: 11862
		private static readonly IntPtr NativeFieldInfoPtr__minValue;

		// Token: 0x04002E57 RID: 11863
		private static readonly IntPtr NativeFieldInfoPtr__maxValue;

		// Token: 0x04002E58 RID: 11864
		private static readonly IntPtr NativeFieldInfoPtr__defaultValue;

		// Token: 0x04002E59 RID: 11865
		private static readonly IntPtr NativeFieldInfoPtr__defaultUpdateDefinition;

		// Token: 0x04002E5A RID: 11866
		private static readonly IntPtr NativeFieldInfoPtr__activeUpdateDefinition;

		// Token: 0x04002E5B RID: 11867
		private static readonly IntPtr NativeMethodInfoPtr_get_MinValue_Public_get_PropertyDefinition_0;

		// Token: 0x04002E5C RID: 11868
		private static readonly IntPtr NativeMethodInfoPtr_get_MaxValue_Public_get_PropertyDefinition_0;

		// Token: 0x04002E5D RID: 11869
		private static readonly IntPtr NativeMethodInfoPtr_get_DefaultValue_Public_get_Single_0;

		// Token: 0x04002E5E RID: 11870
		private static readonly IntPtr NativeMethodInfoPtr_get_ActiveUpdateDefinition_Public_get_ResourceUpdateDefinition_0;

		// Token: 0x04002E5F RID: 11871
		private static readonly IntPtr NativeMethodInfoPtr_ChangeUpdateDefinition_Public_Void_ResourceUpdateDefinition_0;

		// Token: 0x04002E60 RID: 11872
		private static readonly IntPtr NativeMethodInfoPtr_SetUpdateDefinitionToDefault_Public_Void_0;

		// Token: 0x04002E61 RID: 11873
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
