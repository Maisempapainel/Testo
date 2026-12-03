using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace Il2CppMonomiPark.UnitPropertySystem
{
	// Token: 0x02000304 RID: 772
	public class PropertySet : ScriptableObject
	{
		// Token: 0x06004538 RID: 17720 RVA: 0x001BD804 File Offset: 0x001BBA04
		// Note: this type is marked as 'beforefieldinit'.
		static PropertySet()
		{
			Il2CppClassPointerStore<PropertySet>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.UnitPropertySystem", "PropertySet");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PropertySet>.NativeClassPtr);
			PropertySet.NativeFieldInfoPtr_Properties = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PropertySet>.NativeClassPtr, "Properties");
			PropertySet.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PropertySet>.NativeClassPtr, 100673154);
		}

		// Token: 0x06004539 RID: 17721 RVA: 0x001BD85C File Offset: 0x001BBA5C
		[CallerCount(96)]
		[CachedScanResults(RefRangeStart = 6817, RefRangeEnd = 6913, XrefRangeStart = 6817, XrefRangeEnd = 6913, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PropertySet() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PropertySet>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PropertySet.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600453A RID: 17722 RVA: 0x000253F2 File Offset: 0x000235F2
		public PropertySet(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x170015E5 RID: 5605
		// (get) Token: 0x0600453B RID: 17723 RVA: 0x001BD898 File Offset: 0x001BBA98
		// (set) Token: 0x0600453C RID: 17724 RVA: 0x000253FB File Offset: 0x000235FB
		public unsafe List<PropertyDefinition> Properties
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PropertySet.NativeFieldInfoPtr_Properties);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<PropertyDefinition>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PropertySet.NativeFieldInfoPtr_Properties), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04002E54 RID: 11860
		private static readonly IntPtr NativeFieldInfoPtr_Properties;

		// Token: 0x04002E55 RID: 11861
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
