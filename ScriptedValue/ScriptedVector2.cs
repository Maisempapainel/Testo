using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using UnityEngine;

namespace Il2CppMonomiPark.ScriptedValue
{
	// Token: 0x02000314 RID: 788
	public class ScriptedVector2 : ScriptedValue<Vector2>
	{
		// Token: 0x060045D6 RID: 17878 RVA: 0x000258DE File Offset: 0x00023ADE
		// Note: this type is marked as 'beforefieldinit'.
		static ScriptedVector2()
		{
			Il2CppClassPointerStore<ScriptedVector2>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.ScriptedValue", "ScriptedVector2");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ScriptedVector2>.NativeClassPtr);
			ScriptedVector2.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptedVector2>.NativeClassPtr, 100673238);
		}

		// Token: 0x060045D7 RID: 17879 RVA: 0x001BFA48 File Offset: 0x001BDC48
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 118632, XrefRangeEnd = 118635, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ScriptedVector2() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ScriptedVector2>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptedVector2.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060045D8 RID: 17880 RVA: 0x00025917 File Offset: 0x00023B17
		public ScriptedVector2(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x04002EBB RID: 11963
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
