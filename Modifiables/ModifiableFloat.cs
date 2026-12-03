using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppMonomiPark.Modifiables
{
	// Token: 0x02000323 RID: 803
	public class ModifiableFloat : ModifiableValue<float, FloatModifier>
	{
		// Token: 0x06004652 RID: 18002 RVA: 0x00025D32 File Offset: 0x00023F32
		// Note: this type is marked as 'beforefieldinit'.
		static ModifiableFloat()
		{
			Il2CppClassPointerStore<ModifiableFloat>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.Modifiables", "ModifiableFloat");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ModifiableFloat>.NativeClassPtr);
			ModifiableFloat.NativeMethodInfoPtr__ctor_Public_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ModifiableFloat>.NativeClassPtr, 100673279);
		}

		// Token: 0x06004653 RID: 18003 RVA: 0x001C1110 File Offset: 0x001BF310
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 118886, RefRangeEnd = 118889, XrefRangeStart = 118883, XrefRangeEnd = 118886, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ModifiableFloat(float initialValue) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ModifiableFloat>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref initialValue;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ModifiableFloat.NativeMethodInfoPtr__ctor_Public_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004654 RID: 18004 RVA: 0x00025D6B File Offset: 0x00023F6B
		public ModifiableFloat(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x04002EFE RID: 12030
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Single_0;
	}
}
