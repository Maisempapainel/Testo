using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine;
using UnityEngine.Rendering.HighDefinition;

namespace Il2CppMonomiPark.Rendering.HighDefinition
{
	// Token: 0x0200031E RID: 798
	public class BasicSkyRenderer : SkyRenderer
	{
		// Token: 0x0600462B RID: 17963 RVA: 0x001C08AC File Offset: 0x001BEAAC
		// Note: this type is marked as 'beforefieldinit'.
		static BasicSkyRenderer()
		{
			Il2CppClassPointerStore<BasicSkyRenderer>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.Rendering.HighDefinition", "BasicSkyRenderer");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BasicSkyRenderer>.NativeClassPtr);
			BasicSkyRenderer.NativeFieldInfoPtr_RENDER_PASS_ID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BasicSkyRenderer>.NativeClassPtr, "RENDER_PASS_ID");
			BasicSkyRenderer.NativeFieldInfoPtr_BAKING_PASS_ID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BasicSkyRenderer>.NativeClassPtr, "BAKING_PASS_ID");
			BasicSkyRenderer.NativeFieldInfoPtr__skyIntensityID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BasicSkyRenderer>.NativeClassPtr, "_skyIntensityID");
			BasicSkyRenderer.NativeFieldInfoPtr_MATERIAL_SHADER_NAME = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BasicSkyRenderer>.NativeClassPtr, "MATERIAL_SHADER_NAME");
			BasicSkyRenderer.NativeFieldInfoPtr__skyMaterial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BasicSkyRenderer>.NativeClassPtr, "_skyMaterial");
			BasicSkyRenderer.NativeFieldInfoPtr__propertyBlock = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BasicSkyRenderer>.NativeClassPtr, "_propertyBlock");
			BasicSkyRenderer.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BasicSkyRenderer>.NativeClassPtr, 100673265);
			BasicSkyRenderer.NativeMethodInfoPtr_Build_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BasicSkyRenderer>.NativeClassPtr, 100673266);
			BasicSkyRenderer.NativeMethodInfoPtr_Cleanup_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BasicSkyRenderer>.NativeClassPtr, 100673267);
			BasicSkyRenderer.NativeMethodInfoPtr_RenderSky_Public_Virtual_Void_BuiltinSkyParameters_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BasicSkyRenderer>.NativeClassPtr, 100673268);
		}

		// Token: 0x0600462C RID: 17964 RVA: 0x001C09A4 File Offset: 0x001BEBA4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 118832, XrefRangeEnd = 118838, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe BasicSkyRenderer() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BasicSkyRenderer>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BasicSkyRenderer.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600462D RID: 17965 RVA: 0x001C09E0 File Offset: 0x001BEBE0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 118838, XrefRangeEnd = 118845, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Build()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BasicSkyRenderer.NativeMethodInfoPtr_Build_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600462E RID: 17966 RVA: 0x001C0A1C File Offset: 0x001BEC1C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 118845, XrefRangeEnd = 118853, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Cleanup()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BasicSkyRenderer.NativeMethodInfoPtr_Cleanup_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600462F RID: 17967 RVA: 0x001C0A58 File Offset: 0x001BEC58
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 118853, XrefRangeEnd = 118874, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void RenderSky(BuiltinSkyParameters builtinParams, bool renderForCubemap, bool renderSunDisk)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(builtinParams);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref renderForCubemap;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref renderSunDisk;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BasicSkyRenderer.NativeMethodInfoPtr_RenderSky_Public_Virtual_Void_BuiltinSkyParameters_Boolean_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004630 RID: 17968 RVA: 0x00025C1C File Offset: 0x00023E1C
		public BasicSkyRenderer(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17001621 RID: 5665
		// (get) Token: 0x06004631 RID: 17969 RVA: 0x001C0AC4 File Offset: 0x001BECC4
		// (set) Token: 0x06004632 RID: 17970 RVA: 0x00025C25 File Offset: 0x00023E25
		public unsafe static int RENDER_PASS_ID
		{
			get
			{
				int result;
				IL2CPP.il2cpp_field_static_get_value(BasicSkyRenderer.NativeFieldInfoPtr_RENDER_PASS_ID, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BasicSkyRenderer.NativeFieldInfoPtr_RENDER_PASS_ID, (void*)(&value));
			}
		}

		// Token: 0x17001622 RID: 5666
		// (get) Token: 0x06004633 RID: 17971 RVA: 0x001C0AE0 File Offset: 0x001BECE0
		// (set) Token: 0x06004634 RID: 17972 RVA: 0x00025C33 File Offset: 0x00023E33
		public unsafe static int BAKING_PASS_ID
		{
			get
			{
				int result;
				IL2CPP.il2cpp_field_static_get_value(BasicSkyRenderer.NativeFieldInfoPtr_BAKING_PASS_ID, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BasicSkyRenderer.NativeFieldInfoPtr_BAKING_PASS_ID, (void*)(&value));
			}
		}

		// Token: 0x17001623 RID: 5667
		// (get) Token: 0x06004635 RID: 17973 RVA: 0x001C0AFC File Offset: 0x001BECFC
		// (set) Token: 0x06004636 RID: 17974 RVA: 0x00025C41 File Offset: 0x00023E41
		public unsafe static int _skyIntensityID
		{
			get
			{
				int result;
				IL2CPP.il2cpp_field_static_get_value(BasicSkyRenderer.NativeFieldInfoPtr__skyIntensityID, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BasicSkyRenderer.NativeFieldInfoPtr__skyIntensityID, (void*)(&value));
			}
		}

		// Token: 0x17001624 RID: 5668
		// (get) Token: 0x06004637 RID: 17975 RVA: 0x001C0B18 File Offset: 0x001BED18
		// (set) Token: 0x06004638 RID: 17976 RVA: 0x00025C4F File Offset: 0x00023E4F
		public unsafe static string MATERIAL_SHADER_NAME
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(BasicSkyRenderer.NativeFieldInfoPtr_MATERIAL_SHADER_NAME, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BasicSkyRenderer.NativeFieldInfoPtr_MATERIAL_SHADER_NAME, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17001625 RID: 5669
		// (get) Token: 0x06004639 RID: 17977 RVA: 0x001C0B38 File Offset: 0x001BED38
		// (set) Token: 0x0600463A RID: 17978 RVA: 0x00025C61 File Offset: 0x00023E61
		public unsafe Material _skyMaterial
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BasicSkyRenderer.NativeFieldInfoPtr__skyMaterial);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BasicSkyRenderer.NativeFieldInfoPtr__skyMaterial), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001626 RID: 5670
		// (get) Token: 0x0600463B RID: 17979 RVA: 0x001C0B68 File Offset: 0x001BED68
		// (set) Token: 0x0600463C RID: 17980 RVA: 0x00025C80 File Offset: 0x00023E80
		public unsafe MaterialPropertyBlock _propertyBlock
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BasicSkyRenderer.NativeFieldInfoPtr__propertyBlock);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MaterialPropertyBlock>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BasicSkyRenderer.NativeFieldInfoPtr__propertyBlock), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04002EE9 RID: 12009
		private static readonly IntPtr NativeFieldInfoPtr_RENDER_PASS_ID;

		// Token: 0x04002EEA RID: 12010
		private static readonly IntPtr NativeFieldInfoPtr_BAKING_PASS_ID;

		// Token: 0x04002EEB RID: 12011
		private static readonly IntPtr NativeFieldInfoPtr__skyIntensityID;

		// Token: 0x04002EEC RID: 12012
		private static readonly IntPtr NativeFieldInfoPtr_MATERIAL_SHADER_NAME;

		// Token: 0x04002EED RID: 12013
		private static readonly IntPtr NativeFieldInfoPtr__skyMaterial;

		// Token: 0x04002EEE RID: 12014
		private static readonly IntPtr NativeFieldInfoPtr__propertyBlock;

		// Token: 0x04002EEF RID: 12015
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04002EF0 RID: 12016
		private static readonly IntPtr NativeMethodInfoPtr_Build_Public_Virtual_Void_0;

		// Token: 0x04002EF1 RID: 12017
		private static readonly IntPtr NativeMethodInfoPtr_Cleanup_Public_Virtual_Void_0;

		// Token: 0x04002EF2 RID: 12018
		private static readonly IntPtr NativeMethodInfoPtr_RenderSky_Public_Virtual_Void_BuiltinSkyParameters_Boolean_Boolean_0;
	}
}
