using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppMonomiPark.UnitPropertySystem
{
	// Token: 0x0200030A RID: 778
	public class StatusEffectList : ListAsset<StatusEffectDefinition>
	{
		// Token: 0x0600458E RID: 17806 RVA: 0x000256B9 File Offset: 0x000238B9
		// Note: this type is marked as 'beforefieldinit'.
		static StatusEffectList()
		{
			Il2CppClassPointerStore<StatusEffectList>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.UnitPropertySystem", "StatusEffectList");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StatusEffectList>.NativeClassPtr);
			StatusEffectList.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StatusEffectList>.NativeClassPtr, 100673188);
		}

		// Token: 0x0600458F RID: 17807 RVA: 0x001BE944 File Offset: 0x001BCB44
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 117740, XrefRangeEnd = 117743, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StatusEffectList() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StatusEffectList>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StatusEffectList.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004590 RID: 17808 RVA: 0x000256F2 File Offset: 0x000238F2
		public StatusEffectList(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x04002E8A RID: 11914
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
