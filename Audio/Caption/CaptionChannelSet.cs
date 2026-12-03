using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppMonomiPark.SlimeRancher.Audio.Caption
{
	// Token: 0x02000DB6 RID: 3510
	public class CaptionChannelSet : ListAsset<CaptionChannel>
	{
		// Token: 0x060120FA RID: 73978 RVA: 0x00099F31 File Offset: 0x00098131
		// Note: this type is marked as 'beforefieldinit'.
		static CaptionChannelSet()
		{
			Il2CppClassPointerStore<CaptionChannelSet>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Audio.Caption", "CaptionChannelSet");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CaptionChannelSet>.NativeClassPtr);
			CaptionChannelSet.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptionChannelSet>.NativeClassPtr, 100698983);
		}

		// Token: 0x060120FB RID: 73979 RVA: 0x0048B4F8 File Offset: 0x004896F8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 361829, XrefRangeEnd = 361832, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CaptionChannelSet() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CaptionChannelSet>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptionChannelSet.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060120FC RID: 73980 RVA: 0x00099F6A File Offset: 0x0009816A
		public CaptionChannelSet(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x0400BBF2 RID: 48114
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
