using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppMonomiPark.Modifiables
{
	// Token: 0x02000322 RID: 802
	public class ModifiableBoolean : ModifiableValue<bool, BoolModifier>
	{
		// Token: 0x0600464F RID: 17999 RVA: 0x00025CF0 File Offset: 0x00023EF0
		// Note: this type is marked as 'beforefieldinit'.
		static ModifiableBoolean()
		{
			Il2CppClassPointerStore<ModifiableBoolean>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.Modifiables", "ModifiableBoolean");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ModifiableBoolean>.NativeClassPtr);
			ModifiableBoolean.NativeMethodInfoPtr__ctor_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ModifiableBoolean>.NativeClassPtr, 100673278);
		}

		// Token: 0x06004650 RID: 18000 RVA: 0x001C10C8 File Offset: 0x001BF2C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 118880, XrefRangeEnd = 118883, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ModifiableBoolean(bool initialValue) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ModifiableBoolean>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref initialValue;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ModifiableBoolean.NativeMethodInfoPtr__ctor_Public_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004651 RID: 18001 RVA: 0x00025D29 File Offset: 0x00023F29
		public ModifiableBoolean(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x04002EFD RID: 12029
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Boolean_0;
	}
}
