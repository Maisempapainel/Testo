using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using UnityEngine;

namespace Il2CppMonomiPark.ScreenshotTool
{
	// Token: 0x02000316 RID: 790
	public class ScreenshotLocation : MonoBehaviour
	{
		// Token: 0x060045DC RID: 17884 RVA: 0x001BFAC0 File Offset: 0x001BDCC0
		// Note: this type is marked as 'beforefieldinit'.
		static ScreenshotLocation()
		{
			Il2CppClassPointerStore<ScreenshotLocation>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.ScreenshotTool", "ScreenshotLocation");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ScreenshotLocation>.NativeClassPtr);
			ScreenshotLocation.NativeFieldInfoPtr__filename = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScreenshotLocation>.NativeClassPtr, "_filename");
			ScreenshotLocation.NativeMethodInfoPtr_get_Filename_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScreenshotLocation>.NativeClassPtr, 100673240);
			ScreenshotLocation.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScreenshotLocation>.NativeClassPtr, 100673241);
		}

		// Token: 0x1700160E RID: 5646
		// (get) Token: 0x060045DD RID: 17885 RVA: 0x001BFB2C File Offset: 0x001BDD2C
		public unsafe string Filename
		{
			[CallerCount(731)]
			[CachedScanResults(RefRangeStart = 276, RefRangeEnd = 1007, XrefRangeStart = 276, XrefRangeEnd = 1007, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScreenshotLocation.NativeMethodInfoPtr_get_Filename_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060045DE RID: 17886 RVA: 0x001BFB64 File Offset: 0x001BDD64
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 118638, XrefRangeEnd = 118643, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ScreenshotLocation() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ScreenshotLocation>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScreenshotLocation.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060045DF RID: 17887 RVA: 0x00025962 File Offset: 0x00023B62
		public ScreenshotLocation(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x1700160D RID: 5645
		// (get) Token: 0x060045E0 RID: 17888 RVA: 0x001BFBA0 File Offset: 0x001BDDA0
		// (set) Token: 0x060045E1 RID: 17889 RVA: 0x0002596B File Offset: 0x00023B6B
		public unsafe string _filename
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScreenshotLocation.NativeFieldInfoPtr__filename);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScreenshotLocation.NativeFieldInfoPtr__filename), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x04002EBD RID: 11965
		private static readonly IntPtr NativeFieldInfoPtr__filename;

		// Token: 0x04002EBE RID: 11966
		private static readonly IntPtr NativeMethodInfoPtr_get_Filename_Public_get_String_0;

		// Token: 0x04002EBF RID: 11967
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
