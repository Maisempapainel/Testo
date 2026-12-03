using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using UnityEngine;

namespace Il2CppMonomiPark.ScriptedValue
{
	// Token: 0x02000315 RID: 789
	public class ScriptedVector3 : ScriptedValue<Vector3>
	{
		// Token: 0x060045D9 RID: 17881 RVA: 0x00025920 File Offset: 0x00023B20
		// Note: this type is marked as 'beforefieldinit'.
		static ScriptedVector3()
		{
			Il2CppClassPointerStore<ScriptedVector3>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.ScriptedValue", "ScriptedVector3");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ScriptedVector3>.NativeClassPtr);
			ScriptedVector3.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptedVector3>.NativeClassPtr, 100673239);
		}

		// Token: 0x060045DA RID: 17882 RVA: 0x001BFA84 File Offset: 0x001BDC84
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 118635, XrefRangeEnd = 118638, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ScriptedVector3() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ScriptedVector3>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptedVector3.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060045DB RID: 17883 RVA: 0x00025959 File Offset: 0x00023B59
		public ScriptedVector3(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x04002EBC RID: 11964
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
