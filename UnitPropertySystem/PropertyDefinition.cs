using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using UnityEngine;

namespace Il2CppMonomiPark.UnitPropertySystem
{
	// Token: 0x02000303 RID: 771
	public class PropertyDefinition : ScriptableObject
	{
		// Token: 0x06004533 RID: 17715 RVA: 0x001BD748 File Offset: 0x001BB948
		// Note: this type is marked as 'beforefieldinit'.
		static PropertyDefinition()
		{
			Il2CppClassPointerStore<PropertyDefinition>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.UnitPropertySystem", "PropertyDefinition");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PropertyDefinition>.NativeClassPtr);
			PropertyDefinition.NativeFieldInfoPtr_DefaultValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PropertyDefinition>.NativeClassPtr, "DefaultValue");
			PropertyDefinition.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PropertyDefinition>.NativeClassPtr, 100673153);
		}

		// Token: 0x06004534 RID: 17716 RVA: 0x001BD7A0 File Offset: 0x001BB9A0
		[CallerCount(96)]
		[CachedScanResults(RefRangeStart = 6817, RefRangeEnd = 6913, XrefRangeStart = 6817, XrefRangeEnd = 6913, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PropertyDefinition() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PropertyDefinition>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PropertyDefinition.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004535 RID: 17717 RVA: 0x000253CE File Offset: 0x000235CE
		public PropertyDefinition(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x170015E4 RID: 5604
		// (get) Token: 0x06004536 RID: 17718 RVA: 0x001BD7DC File Offset: 0x001BB9DC
		// (set) Token: 0x06004537 RID: 17719 RVA: 0x000253D7 File Offset: 0x000235D7
		public unsafe float DefaultValue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PropertyDefinition.NativeFieldInfoPtr_DefaultValue);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PropertyDefinition.NativeFieldInfoPtr_DefaultValue)) = value;
			}
		}

		// Token: 0x04002E52 RID: 11858
		private static readonly IntPtr NativeFieldInfoPtr_DefaultValue;

		// Token: 0x04002E53 RID: 11859
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x020012EB RID: 4843
		[Serializable]
		public sealed class PropertyDefaultOverride : ValueType
		{
			// Token: 0x0601610D RID: 90381 RVA: 0x0054B070 File Offset: 0x00549270
			// Note: this type is marked as 'beforefieldinit'.
			static PropertyDefaultOverride()
			{
				Il2CppClassPointerStore<PropertyDefinition.PropertyDefaultOverride>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<PropertyDefinition>.NativeClassPtr, "PropertyDefaultOverride");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PropertyDefinition.PropertyDefaultOverride>.NativeClassPtr);
				PropertyDefinition.PropertyDefaultOverride.NativeFieldInfoPtr_Definition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PropertyDefinition.PropertyDefaultOverride>.NativeClassPtr, "Definition");
				PropertyDefinition.PropertyDefaultOverride.NativeFieldInfoPtr_Value = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PropertyDefinition.PropertyDefaultOverride>.NativeClassPtr, "Value");
			}

			// Token: 0x0601610E RID: 90382 RVA: 0x000BBA9D File Offset: 0x000B9C9D
			public PropertyDefaultOverride(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x0601610F RID: 90383 RVA: 0x000BBAA6 File Offset: 0x000B9CA6
			public PropertyDefaultOverride() : base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PropertyDefinition.PropertyDefaultOverride>.NativeClassPtr))
			{
			}

			// Token: 0x170072B0 RID: 29360
			// (get) Token: 0x06016110 RID: 90384 RVA: 0x0054B0C4 File Offset: 0x005492C4
			// (set) Token: 0x06016111 RID: 90385 RVA: 0x000BBAB8 File Offset: 0x000B9CB8
			public unsafe PropertyDefinition Definition
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PropertyDefinition.PropertyDefaultOverride.NativeFieldInfoPtr_Definition);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<PropertyDefinition>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PropertyDefinition.PropertyDefaultOverride.NativeFieldInfoPtr_Definition), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170072B1 RID: 29361
			// (get) Token: 0x06016112 RID: 90386 RVA: 0x0054B0F4 File Offset: 0x005492F4
			// (set) Token: 0x06016113 RID: 90387 RVA: 0x000BBAD7 File Offset: 0x000B9CD7
			public unsafe float Value
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PropertyDefinition.PropertyDefaultOverride.NativeFieldInfoPtr_Value);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PropertyDefinition.PropertyDefaultOverride.NativeFieldInfoPtr_Value)) = value;
				}
			}

			// Token: 0x0400E5DF RID: 58847
			private static readonly IntPtr NativeFieldInfoPtr_Definition;

			// Token: 0x0400E5E0 RID: 58848
			private static readonly IntPtr NativeFieldInfoPtr_Value;
		}
	}
}
