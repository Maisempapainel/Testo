using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace Il2CppMonomiPark.UnitPropertySystem
{
	// Token: 0x0200030D RID: 781
	public class UnitResourceTracker : Object
	{
		// Token: 0x060045A9 RID: 17833 RVA: 0x001BEFB0 File Offset: 0x001BD1B0
		// Note: this type is marked as 'beforefieldinit'.
		static UnitResourceTracker()
		{
			Il2CppClassPointerStore<UnitResourceTracker>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.UnitPropertySystem", "UnitResourceTracker");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UnitResourceTracker>.NativeClassPtr);
			UnitResourceTracker.NativeFieldInfoPtr__resourceDictionary = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnitResourceTracker>.NativeClassPtr, "_resourceDictionary");
			UnitResourceTracker.NativeFieldInfoPtr__propertyTracker = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnitResourceTracker>.NativeClassPtr, "_propertyTracker");
			UnitResourceTracker.NativeMethodInfoPtr__ctor_Public_Void_UnitPropertyTracker_ResourceDefinitionSet_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnitResourceTracker>.NativeClassPtr, 100673212);
			UnitResourceTracker.NativeMethodInfoPtr_GetResourceValue_Public_UnitResource_ResourceDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnitResourceTracker>.NativeClassPtr, 100673213);
			UnitResourceTracker.NativeMethodInfoPtr_SetResourceUpdateEnabled_Public_Void_ResourceDefinition_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnitResourceTracker>.NativeClassPtr, 100673214);
			UnitResourceTracker.NativeMethodInfoPtr_IsResourceUpdateEnabled_Public_Boolean_ResourceDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnitResourceTracker>.NativeClassPtr, 100673215);
			UnitResourceTracker.NativeMethodInfoPtr_Update_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnitResourceTracker>.NativeClassPtr, 100673216);
			UnitResourceTracker.NativeMethodInfoPtr_UpdateResource_Private_Void_ResourceDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnitResourceTracker>.NativeClassPtr, 100673217);
		}

		// Token: 0x060045AA RID: 17834 RVA: 0x001BF080 File Offset: 0x001BD280
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 118261, RefRangeEnd = 118262, XrefRangeStart = 118228, XrefRangeEnd = 118261, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UnitResourceTracker(UnitPropertyTracker unitPropertyTracker, ResourceDefinitionSet resources) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UnitResourceTracker>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(unitPropertyTracker);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(resources);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnitResourceTracker.NativeMethodInfoPtr__ctor_Public_Void_UnitPropertyTracker_ResourceDefinitionSet_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060045AB RID: 17835 RVA: 0x001BF0E0 File Offset: 0x001BD2E0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 118265, RefRangeEnd = 118267, XrefRangeStart = 118262, XrefRangeEnd = 118265, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UnitResource GetResourceValue(ResourceDefinition definition)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(definition);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnitResourceTracker.NativeMethodInfoPtr_GetResourceValue_Public_UnitResource_ResourceDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<UnitResource>(intPtr3) : null;
		}

		// Token: 0x060045AC RID: 17836 RVA: 0x001BF130 File Offset: 0x001BD330
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 118270, RefRangeEnd = 118273, XrefRangeStart = 118267, XrefRangeEnd = 118270, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetResourceUpdateEnabled(ResourceDefinition definition, bool enabled)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(definition);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref enabled;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnitResourceTracker.NativeMethodInfoPtr_SetResourceUpdateEnabled_Public_Void_ResourceDefinition_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060045AD RID: 17837 RVA: 0x001BF180 File Offset: 0x001BD380
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 118276, RefRangeEnd = 118277, XrefRangeStart = 118273, XrefRangeEnd = 118276, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsResourceUpdateEnabled(ResourceDefinition definition)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(definition);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnitResourceTracker.NativeMethodInfoPtr_IsResourceUpdateEnabled_Public_Boolean_ResourceDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060045AE RID: 17838 RVA: 0x001BF1D0 File Offset: 0x001BD3D0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 118295, RefRangeEnd = 118296, XrefRangeStart = 118277, XrefRangeEnd = 118295, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Update()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnitResourceTracker.NativeMethodInfoPtr_Update_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060045AF RID: 17839 RVA: 0x001BF204 File Offset: 0x001BD404
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 118328, RefRangeEnd = 118329, XrefRangeStart = 118296, XrefRangeEnd = 118328, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateResource(ResourceDefinition resource)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(resource);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnitResourceTracker.NativeMethodInfoPtr_UpdateResource_Private_Void_ResourceDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060045B0 RID: 17840 RVA: 0x00025785 File Offset: 0x00023985
		public UnitResourceTracker(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17001606 RID: 5638
		// (get) Token: 0x060045B1 RID: 17841 RVA: 0x001BF248 File Offset: 0x001BD448
		// (set) Token: 0x060045B2 RID: 17842 RVA: 0x0002578E File Offset: 0x0002398E
		public unsafe Dictionary<ResourceDefinition, UnitResourceTracker.ResourceData> _resourceDictionary
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnitResourceTracker.NativeFieldInfoPtr__resourceDictionary);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<ResourceDefinition, UnitResourceTracker.ResourceData>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnitResourceTracker.NativeFieldInfoPtr__resourceDictionary), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001607 RID: 5639
		// (get) Token: 0x060045B3 RID: 17843 RVA: 0x001BF278 File Offset: 0x001BD478
		// (set) Token: 0x060045B4 RID: 17844 RVA: 0x000257AD File Offset: 0x000239AD
		public unsafe UnitPropertyTracker _propertyTracker
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnitResourceTracker.NativeFieldInfoPtr__propertyTracker);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnitPropertyTracker>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnitResourceTracker.NativeFieldInfoPtr__propertyTracker), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04002E9B RID: 11931
		private static readonly IntPtr NativeFieldInfoPtr__resourceDictionary;

		// Token: 0x04002E9C RID: 11932
		private static readonly IntPtr NativeFieldInfoPtr__propertyTracker;

		// Token: 0x04002E9D RID: 11933
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_UnitPropertyTracker_ResourceDefinitionSet_0;

		// Token: 0x04002E9E RID: 11934
		private static readonly IntPtr NativeMethodInfoPtr_GetResourceValue_Public_UnitResource_ResourceDefinition_0;

		// Token: 0x04002E9F RID: 11935
		private static readonly IntPtr NativeMethodInfoPtr_SetResourceUpdateEnabled_Public_Void_ResourceDefinition_Boolean_0;

		// Token: 0x04002EA0 RID: 11936
		private static readonly IntPtr NativeMethodInfoPtr_IsResourceUpdateEnabled_Public_Boolean_ResourceDefinition_0;

		// Token: 0x04002EA1 RID: 11937
		private static readonly IntPtr NativeMethodInfoPtr_Update_Public_Void_0;

		// Token: 0x04002EA2 RID: 11938
		private static readonly IntPtr NativeMethodInfoPtr_UpdateResource_Private_Void_ResourceDefinition_0;

		// Token: 0x020012F0 RID: 4848
		public class ResourceData : Object
		{
			// Token: 0x0601612E RID: 90414 RVA: 0x0054B5F4 File Offset: 0x005497F4
			// Note: this type is marked as 'beforefieldinit'.
			static ResourceData()
			{
				Il2CppClassPointerStore<UnitResourceTracker.ResourceData>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<UnitResourceTracker>.NativeClassPtr, "ResourceData");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UnitResourceTracker.ResourceData>.NativeClassPtr);
				UnitResourceTracker.ResourceData.NativeFieldInfoPtr_Resource = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnitResourceTracker.ResourceData>.NativeClassPtr, "Resource");
				UnitResourceTracker.ResourceData.NativeFieldInfoPtr_Timer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnitResourceTracker.ResourceData>.NativeClassPtr, "Timer");
				UnitResourceTracker.ResourceData.NativeFieldInfoPtr_UpdateEnabled = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnitResourceTracker.ResourceData>.NativeClassPtr, "UpdateEnabled");
				UnitResourceTracker.ResourceData.NativeMethodInfoPtr__ctor_Public_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnitResourceTracker.ResourceData>.NativeClassPtr, 100673218);
			}

			// Token: 0x0601612F RID: 90415 RVA: 0x0054B670 File Offset: 0x00549870
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 118227, RefRangeEnd = 118228, XrefRangeStart = 118203, XrefRangeEnd = 118227, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ResourceData(float defaultValue) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UnitResourceTracker.ResourceData>.NativeClassPtr))
			{
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref defaultValue;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnitResourceTracker.ResourceData.NativeMethodInfoPtr__ctor_Public_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06016130 RID: 90416 RVA: 0x000BBB7F File Offset: 0x000B9D7F
			public ResourceData(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x170072B4 RID: 29364
			// (get) Token: 0x06016131 RID: 90417 RVA: 0x0054B6B8 File Offset: 0x005498B8
			// (set) Token: 0x06016132 RID: 90418 RVA: 0x000BBB88 File Offset: 0x000B9D88
			public unsafe UnitResource Resource
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnitResourceTracker.ResourceData.NativeFieldInfoPtr_Resource);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnitResource>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnitResourceTracker.ResourceData.NativeFieldInfoPtr_Resource), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170072B5 RID: 29365
			// (get) Token: 0x06016133 RID: 90419 RVA: 0x0054B6E8 File Offset: 0x005498E8
			// (set) Token: 0x06016134 RID: 90420 RVA: 0x000BBBA7 File Offset: 0x000B9DA7
			public Nullable<double> Timer
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnitResourceTracker.ResourceData.NativeFieldInfoPtr_Timer);
					return new Nullable<double>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Nullable<double>>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnitResourceTracker.ResourceData.NativeFieldInfoPtr_Timer), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Nullable<double>>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x170072B6 RID: 29366
			// (get) Token: 0x06016135 RID: 90421 RVA: 0x0054B718 File Offset: 0x00549918
			// (set) Token: 0x06016136 RID: 90422 RVA: 0x000BBBD5 File Offset: 0x000B9DD5
			public unsafe bool UpdateEnabled
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnitResourceTracker.ResourceData.NativeFieldInfoPtr_UpdateEnabled);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnitResourceTracker.ResourceData.NativeFieldInfoPtr_UpdateEnabled)) = value;
				}
			}

			// Token: 0x0400E5F0 RID: 58864
			private static readonly IntPtr NativeFieldInfoPtr_Resource;

			// Token: 0x0400E5F1 RID: 58865
			private static readonly IntPtr NativeFieldInfoPtr_Timer;

			// Token: 0x0400E5F2 RID: 58866
			private static readonly IntPtr NativeFieldInfoPtr_UpdateEnabled;

			// Token: 0x0400E5F3 RID: 58867
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Single_0;
		}
	}
}
