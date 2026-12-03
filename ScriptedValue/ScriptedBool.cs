using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppMonomiPark.ScriptedValue
{
	// Token: 0x0200030E RID: 782
	public class ScriptedBool : ScriptedValue<bool>
	{
		// Token: 0x060045B5 RID: 17845 RVA: 0x000257CC File Offset: 0x000239CC
		// Note: this type is marked as 'beforefieldinit'.
		static ScriptedBool()
		{
			Il2CppClassPointerStore<ScriptedBool>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.ScriptedValue", "ScriptedBool");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ScriptedBool>.NativeClassPtr);
			ScriptedBool.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptedBool>.NativeClassPtr, 100673219);
		}

		// Token: 0x060045B6 RID: 17846 RVA: 0x001BF2A8 File Offset: 0x001BD4A8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 118329, XrefRangeEnd = 118332, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ScriptedBool() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ScriptedBool>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptedBool.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060045B7 RID: 17847 RVA: 0x00025805 File Offset: 0x00023A05
		public ScriptedBool(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x04002EA3 RID: 11939
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
