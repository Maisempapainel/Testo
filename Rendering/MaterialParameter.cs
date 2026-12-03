using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using UnityEngine;
using UnityEngine.Rendering;

namespace Il2CppMonomiPark.Rendering
{
	// Token: 0x0200031C RID: 796
	[Serializable]
	public class MaterialParameter : VolumeParameter<Material>
	{
		// Token: 0x0600461D RID: 17949 RVA: 0x00025B7C File Offset: 0x00023D7C
		// Note: this type is marked as 'beforefieldinit'.
		static MaterialParameter()
		{
			Il2CppClassPointerStore<MaterialParameter>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.Rendering", "MaterialParameter");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MaterialParameter>.NativeClassPtr);
			MaterialParameter.NativeMethodInfoPtr__ctor_Public_Void_Material_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MaterialParameter>.NativeClassPtr, 100673261);
		}

		// Token: 0x0600461E RID: 17950 RVA: 0x001C0658 File Offset: 0x001BE858
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 118812, XrefRangeEnd = 118815, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MaterialParameter(Material value, bool overrideState = false) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MaterialParameter>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref overrideState;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MaterialParameter.NativeMethodInfoPtr__ctor_Public_Void_Material_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600461F RID: 17951 RVA: 0x00025BB5 File Offset: 0x00023DB5
		public MaterialParameter(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x04002EE2 RID: 12002
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Material_Boolean_0;
	}
}
