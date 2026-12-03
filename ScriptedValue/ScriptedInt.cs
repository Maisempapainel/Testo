using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppMonomiPark.ScriptedValue
{
	// Token: 0x02000310 RID: 784
	public class ScriptedInt : ScriptedValue<int>
	{
		// Token: 0x060045BB RID: 17851 RVA: 0x00025850 File Offset: 0x00023A50
		// Note: this type is marked as 'beforefieldinit'.
		static ScriptedInt()
		{
			Il2CppClassPointerStore<ScriptedInt>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.ScriptedValue", "ScriptedInt");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ScriptedInt>.NativeClassPtr);
			ScriptedInt.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptedInt>.NativeClassPtr, 100673221);
		}

		// Token: 0x060045BC RID: 17852 RVA: 0x001BF320 File Offset: 0x001BD520
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 118335, XrefRangeEnd = 118338, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ScriptedInt() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ScriptedInt>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptedInt.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060045BD RID: 17853 RVA: 0x00025889 File Offset: 0x00023A89
		public ScriptedInt(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x04002EA5 RID: 11941
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
