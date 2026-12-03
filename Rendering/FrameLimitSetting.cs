using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using UnityEngine;

namespace Il2CppMonomiPark.Rendering
{
	// Token: 0x0200031A RID: 794
	public class FrameLimitSetting : MonoBehaviour
	{
		// Token: 0x06004608 RID: 17928 RVA: 0x001C0294 File Offset: 0x001BE494
		// Note: this type is marked as 'beforefieldinit'.
		static FrameLimitSetting()
		{
			Il2CppClassPointerStore<FrameLimitSetting>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.Rendering", "FrameLimitSetting");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FrameLimitSetting>.NativeClassPtr);
			FrameLimitSetting.NativeFieldInfoPtr__framerate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FrameLimitSetting>.NativeClassPtr, "_framerate");
			FrameLimitSetting.NativeMethodInfoPtr_Awake_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FrameLimitSetting>.NativeClassPtr, 100673254);
			FrameLimitSetting.NativeMethodInfoPtr_SetFramerate_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FrameLimitSetting>.NativeClassPtr, 100673255);
			FrameLimitSetting.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FrameLimitSetting>.NativeClassPtr, 100673256);
		}

		// Token: 0x06004609 RID: 17929 RVA: 0x001C0314 File Offset: 0x001BE514
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 118765, XrefRangeEnd = 118770, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Awake()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FrameLimitSetting.NativeMethodInfoPtr_Awake_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600460A RID: 17930 RVA: 0x001C0348 File Offset: 0x001BE548
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 118770, XrefRangeEnd = 118775, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetFramerate(int targetFramerate)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref targetFramerate;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FrameLimitSetting.NativeMethodInfoPtr_SetFramerate_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600460B RID: 17931 RVA: 0x001C0388 File Offset: 0x001BE588
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 118775, XrefRangeEnd = 118776, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe FrameLimitSetting() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FrameLimitSetting>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FrameLimitSetting.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600460C RID: 17932 RVA: 0x00025AD7 File Offset: 0x00023CD7
		public FrameLimitSetting(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17001619 RID: 5657
		// (get) Token: 0x0600460D RID: 17933 RVA: 0x001C03C4 File Offset: 0x001BE5C4
		// (set) Token: 0x0600460E RID: 17934 RVA: 0x00025AE0 File Offset: 0x00023CE0
		public unsafe int _framerate
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FrameLimitSetting.NativeFieldInfoPtr__framerate);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FrameLimitSetting.NativeFieldInfoPtr__framerate)) = value;
			}
		}

		// Token: 0x04002ED6 RID: 11990
		private static readonly IntPtr NativeFieldInfoPtr__framerate;

		// Token: 0x04002ED7 RID: 11991
		private static readonly IntPtr NativeMethodInfoPtr_Awake_Private_Void_0;

		// Token: 0x04002ED8 RID: 11992
		private static readonly IntPtr NativeMethodInfoPtr_SetFramerate_Public_Void_Int32_0;

		// Token: 0x04002ED9 RID: 11993
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
