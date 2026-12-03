using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.Attributes
{
	// Token: 0x02000DB9 RID: 3513
	public class ShowCreateAssetButtonAttribute : PropertyAttribute
	{
		// Token: 0x0601211D RID: 74013 RVA: 0x0048BB3C File Offset: 0x00489D3C
		// Note: this type is marked as 'beforefieldinit'.
		static ShowCreateAssetButtonAttribute()
		{
			Il2CppClassPointerStore<ShowCreateAssetButtonAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Attributes", "ShowCreateAssetButtonAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ShowCreateAssetButtonAttribute>.NativeClassPtr);
			ShowCreateAssetButtonAttribute.NativeFieldInfoPtr__supportedTypes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShowCreateAssetButtonAttribute>.NativeClassPtr, "_supportedTypes");
			ShowCreateAssetButtonAttribute.NativeFieldInfoPtr__defaultToCurrentValueDirectory = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShowCreateAssetButtonAttribute>.NativeClassPtr, "_defaultToCurrentValueDirectory");
			ShowCreateAssetButtonAttribute.NativeMethodInfoPtr_get_SupportedTypes_Public_get_Il2CppReferenceArray_1_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShowCreateAssetButtonAttribute>.NativeClassPtr, 100698997);
			ShowCreateAssetButtonAttribute.NativeMethodInfoPtr_get_StartInCurrentValueFolder_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShowCreateAssetButtonAttribute>.NativeClassPtr, 100698998);
			ShowCreateAssetButtonAttribute.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShowCreateAssetButtonAttribute>.NativeClassPtr, 100698999);
			ShowCreateAssetButtonAttribute.NativeMethodInfoPtr__ctor_Public_Void_Boolean_Il2CppReferenceArray_1_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShowCreateAssetButtonAttribute>.NativeClassPtr, 100699000);
			ShowCreateAssetButtonAttribute.NativeMethodInfoPtr__ctor_Public_Void_Il2CppReferenceArray_1_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShowCreateAssetButtonAttribute>.NativeClassPtr, 100699001);
		}

		// Token: 0x17005D2E RID: 23854
		// (get) Token: 0x0601211E RID: 74014 RVA: 0x0048BBF8 File Offset: 0x00489DF8
		public unsafe Il2CppReferenceArray<Type> SupportedTypes
		{
			[CallerCount(20)]
			[CachedScanResults(RefRangeStart = 60, RefRangeEnd = 80, XrefRangeStart = 60, XrefRangeEnd = 80, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShowCreateAssetButtonAttribute.NativeMethodInfoPtr_get_SupportedTypes_Public_get_Il2CppReferenceArray_1_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Type>>(intPtr3) : null;
			}
		}

		// Token: 0x17005D2F RID: 23855
		// (get) Token: 0x0601211F RID: 74015 RVA: 0x0048BC38 File Offset: 0x00489E38
		public unsafe bool StartInCurrentValueFolder
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShowCreateAssetButtonAttribute.NativeMethodInfoPtr_get_StartInCurrentValueFolder_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06012120 RID: 74016 RVA: 0x0048BC74 File Offset: 0x00489E74
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 361868, XrefRangeEnd = 361873, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ShowCreateAssetButtonAttribute() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ShowCreateAssetButtonAttribute>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShowCreateAssetButtonAttribute.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06012121 RID: 74017 RVA: 0x0048BCB0 File Offset: 0x00489EB0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 361873, XrefRangeEnd = 361879, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ShowCreateAssetButtonAttribute(bool defaultToCurrentValueDirectory, [Optional] Il2CppReferenceArray<Type> supportedTypes)
		{
			if (supportedTypes == null)
			{
				supportedTypes = new Il2CppReferenceArray<Type>(0L);
			}
			this..ctor(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ShowCreateAssetButtonAttribute>.NativeClassPtr));
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref defaultToCurrentValueDirectory;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(supportedTypes);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShowCreateAssetButtonAttribute.NativeMethodInfoPtr__ctor_Public_Void_Boolean_Il2CppReferenceArray_1_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06012122 RID: 74018 RVA: 0x0048BD18 File Offset: 0x00489F18
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 361879, XrefRangeEnd = 361885, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ShowCreateAssetButtonAttribute([Optional] Il2CppReferenceArray<Type> supportedTypes)
		{
			if (supportedTypes == null)
			{
				supportedTypes = new Il2CppReferenceArray<Type>(0L);
			}
			this..ctor(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ShowCreateAssetButtonAttribute>.NativeClassPtr));
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(supportedTypes);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShowCreateAssetButtonAttribute.NativeMethodInfoPtr__ctor_Public_Void_Il2CppReferenceArray_1_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06012123 RID: 74019 RVA: 0x0009A090 File Offset: 0x00098290
		public ShowCreateAssetButtonAttribute(bool defaultToCurrentValueDirectory, params Type[] supportedTypes) : this(defaultToCurrentValueDirectory, new Il2CppReferenceArray<Type>(supportedTypes))
		{
		}

		// Token: 0x06012124 RID: 74020 RVA: 0x0009A09F File Offset: 0x0009829F
		public ShowCreateAssetButtonAttribute(params Type[] supportedTypes) : this(new Il2CppReferenceArray<Type>(supportedTypes))
		{
		}

		// Token: 0x06012125 RID: 74021 RVA: 0x0009A0AD File Offset: 0x000982AD
		public ShowCreateAssetButtonAttribute(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17005D2C RID: 23852
		// (get) Token: 0x06012126 RID: 74022 RVA: 0x0048BD70 File Offset: 0x00489F70
		// (set) Token: 0x06012127 RID: 74023 RVA: 0x0009A0B6 File Offset: 0x000982B6
		public unsafe Il2CppReferenceArray<Type> _supportedTypes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShowCreateAssetButtonAttribute.NativeFieldInfoPtr__supportedTypes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Type>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShowCreateAssetButtonAttribute.NativeFieldInfoPtr__supportedTypes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005D2D RID: 23853
		// (get) Token: 0x06012128 RID: 74024 RVA: 0x0048BDA0 File Offset: 0x00489FA0
		// (set) Token: 0x06012129 RID: 74025 RVA: 0x0009A0D5 File Offset: 0x000982D5
		public unsafe bool _defaultToCurrentValueDirectory
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShowCreateAssetButtonAttribute.NativeFieldInfoPtr__defaultToCurrentValueDirectory);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShowCreateAssetButtonAttribute.NativeFieldInfoPtr__defaultToCurrentValueDirectory)) = value;
			}
		}

		// Token: 0x0400BC06 RID: 48134
		private static readonly IntPtr NativeFieldInfoPtr__supportedTypes;

		// Token: 0x0400BC07 RID: 48135
		private static readonly IntPtr NativeFieldInfoPtr__defaultToCurrentValueDirectory;

		// Token: 0x0400BC08 RID: 48136
		private static readonly IntPtr NativeMethodInfoPtr_get_SupportedTypes_Public_get_Il2CppReferenceArray_1_Type_0;

		// Token: 0x0400BC09 RID: 48137
		private static readonly IntPtr NativeMethodInfoPtr_get_StartInCurrentValueFolder_Public_get_Boolean_0;

		// Token: 0x0400BC0A RID: 48138
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0400BC0B RID: 48139
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Boolean_Il2CppReferenceArray_1_Type_0;

		// Token: 0x0400BC0C RID: 48140
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Il2CppReferenceArray_1_Type_0;
	}
}
