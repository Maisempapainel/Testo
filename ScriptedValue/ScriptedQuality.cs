using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppMonomiPark.ScriptedValue
{
	// Token: 0x02000312 RID: 786
	public class ScriptedQuality : ScriptedValue<QualityLevel>
	{
		// Token: 0x060045BE RID: 17854 RVA: 0x001BF35C File Offset: 0x001BD55C
		// Note: this type is marked as 'beforefieldinit'.
		static ScriptedQuality()
		{
			Il2CppClassPointerStore<ScriptedQuality>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.ScriptedValue", "ScriptedQuality");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ScriptedQuality>.NativeClassPtr);
			ScriptedQuality.NativeMethodInfoPtr_SetValueFromInt_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptedQuality>.NativeClassPtr, 100673222);
			ScriptedQuality.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptedQuality>.NativeClassPtr, 100673223);
		}

		// Token: 0x060045BF RID: 17855 RVA: 0x001BF3B4 File Offset: 0x001BD5B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 118338, XrefRangeEnd = 118341, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetValueFromInt(int quality)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref quality;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptedQuality.NativeMethodInfoPtr_SetValueFromInt_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060045C0 RID: 17856 RVA: 0x001BF3F4 File Offset: 0x001BD5F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 118341, XrefRangeEnd = 118344, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ScriptedQuality() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ScriptedQuality>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptedQuality.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060045C1 RID: 17857 RVA: 0x00025892 File Offset: 0x00023A92
		public ScriptedQuality(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x04002EAB RID: 11947
		private static readonly IntPtr NativeMethodInfoPtr_SetValueFromInt_Public_Void_Int32_0;

		// Token: 0x04002EAC RID: 11948
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
