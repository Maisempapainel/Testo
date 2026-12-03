using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using UnityEngine.Rendering.HighDefinition;

namespace Il2CppMonomiPark.Rendering.HighDefinition
{
	// Token: 0x0200031D RID: 797
	public class BasicSky : SkySettings
	{
		// Token: 0x06004620 RID: 17952 RVA: 0x001C06B4 File Offset: 0x001BE8B4
		// Note: this type is marked as 'beforefieldinit'.
		static BasicSky()
		{
			Il2CppClassPointerStore<BasicSky>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.Rendering.HighDefinition", "BasicSky");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BasicSky>.NativeClassPtr);
			BasicSky.NativeFieldInfoPtr_MainMaterial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BasicSky>.NativeClassPtr, "MainMaterial");
			BasicSky.NativeFieldInfoPtr__hashCode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BasicSky>.NativeClassPtr, "_hashCode");
			BasicSky.NativeFieldInfoPtr__hashCodeCached = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BasicSky>.NativeClassPtr, "_hashCodeCached");
			BasicSky.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BasicSky>.NativeClassPtr, 100673262);
			BasicSky.NativeMethodInfoPtr_GetSkyRendererType_Public_Virtual_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BasicSky>.NativeClassPtr, 100673263);
			BasicSky.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BasicSky>.NativeClassPtr, 100673264);
		}

		// Token: 0x06004621 RID: 17953 RVA: 0x001C075C File Offset: 0x001BE95C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 118815, XrefRangeEnd = 118816, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BasicSky.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004622 RID: 17954 RVA: 0x001C07A4 File Offset: 0x001BE9A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 118816, XrefRangeEnd = 118821, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Type GetSkyRendererType()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BasicSky.NativeMethodInfoPtr_GetSkyRendererType_Public_Virtual_Type_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
		}

		// Token: 0x06004623 RID: 17955 RVA: 0x001C07F0 File Offset: 0x001BE9F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 118821, XrefRangeEnd = 118832, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe BasicSky() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BasicSky>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BasicSky.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004624 RID: 17956 RVA: 0x00025BBE File Offset: 0x00023DBE
		public BasicSky(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x1700161E RID: 5662
		// (get) Token: 0x06004625 RID: 17957 RVA: 0x001C082C File Offset: 0x001BEA2C
		// (set) Token: 0x06004626 RID: 17958 RVA: 0x00025BC7 File Offset: 0x00023DC7
		public unsafe MaterialParameter MainMaterial
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BasicSky.NativeFieldInfoPtr_MainMaterial);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MaterialParameter>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BasicSky.NativeFieldInfoPtr_MainMaterial), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700161F RID: 5663
		// (get) Token: 0x06004627 RID: 17959 RVA: 0x001C085C File Offset: 0x001BEA5C
		// (set) Token: 0x06004628 RID: 17960 RVA: 0x00025BE6 File Offset: 0x00023DE6
		public unsafe int _hashCode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BasicSky.NativeFieldInfoPtr__hashCode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BasicSky.NativeFieldInfoPtr__hashCode)) = value;
			}
		}

		// Token: 0x17001620 RID: 5664
		// (get) Token: 0x06004629 RID: 17961 RVA: 0x001C0884 File Offset: 0x001BEA84
		// (set) Token: 0x0600462A RID: 17962 RVA: 0x00025C01 File Offset: 0x00023E01
		public unsafe bool _hashCodeCached
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BasicSky.NativeFieldInfoPtr__hashCodeCached);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BasicSky.NativeFieldInfoPtr__hashCodeCached)) = value;
			}
		}

		// Token: 0x04002EE3 RID: 12003
		private static readonly IntPtr NativeFieldInfoPtr_MainMaterial;

		// Token: 0x04002EE4 RID: 12004
		private static readonly IntPtr NativeFieldInfoPtr__hashCode;

		// Token: 0x04002EE5 RID: 12005
		private static readonly IntPtr NativeFieldInfoPtr__hashCodeCached;

		// Token: 0x04002EE6 RID: 12006
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x04002EE7 RID: 12007
		private static readonly IntPtr NativeMethodInfoPtr_GetSkyRendererType_Public_Virtual_Type_0;

		// Token: 0x04002EE8 RID: 12008
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
