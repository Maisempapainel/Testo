using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppMonomiPark.ScriptedValue
{
	// Token: 0x0200030F RID: 783
	public class ScriptedFloat : ScriptedValue<float>
	{
		// Token: 0x060045B8 RID: 17848 RVA: 0x0002580E File Offset: 0x00023A0E
		// Note: this type is marked as 'beforefieldinit'.
		static ScriptedFloat()
		{
			Il2CppClassPointerStore<ScriptedFloat>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.ScriptedValue", "ScriptedFloat");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ScriptedFloat>.NativeClassPtr);
			ScriptedFloat.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptedFloat>.NativeClassPtr, 100673220);
		}

		// Token: 0x060045B9 RID: 17849 RVA: 0x001BF2E4 File Offset: 0x001BD4E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 118332, XrefRangeEnd = 118335, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ScriptedFloat() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ScriptedFloat>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptedFloat.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060045BA RID: 17850 RVA: 0x00025847 File Offset: 0x00023A47
		public ScriptedFloat(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x04002EA4 RID: 11940
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
