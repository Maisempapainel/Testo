using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppMonomiPark.UnitPropertySystem
{
	// Token: 0x02000306 RID: 774
	public class ResourceDefinitionSet : ListAsset<ResourceDefinition>
	{
		// Token: 0x06004550 RID: 17744 RVA: 0x000254BA File Offset: 0x000236BA
		// Note: this type is marked as 'beforefieldinit'.
		static ResourceDefinitionSet()
		{
			Il2CppClassPointerStore<ResourceDefinitionSet>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.UnitPropertySystem", "ResourceDefinitionSet");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ResourceDefinitionSet>.NativeClassPtr);
			ResourceDefinitionSet.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceDefinitionSet>.NativeClassPtr, 100673162);
		}

		// Token: 0x06004551 RID: 17745 RVA: 0x001BDC80 File Offset: 0x001BBE80
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 117570, XrefRangeEnd = 117573, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ResourceDefinitionSet() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ResourceDefinitionSet>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceDefinitionSet.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004552 RID: 17746 RVA: 0x000254F3 File Offset: 0x000236F3
		public ResourceDefinitionSet(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x04002E62 RID: 11874
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
