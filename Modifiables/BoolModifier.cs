using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppMonomiPark.Modifiables
{
	// Token: 0x02000320 RID: 800
	[Serializable]
	public class BoolModifier : Modifier<bool>
	{
		// Token: 0x06004641 RID: 17985 RVA: 0x001C0DA0 File Offset: 0x001BEFA0
		// Note: this type is marked as 'beforefieldinit'.
		static BoolModifier()
		{
			Il2CppClassPointerStore<BoolModifier>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.Modifiables", "BoolModifier");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BoolModifier>.NativeClassPtr);
			BoolModifier.NativeFieldInfoPtr__operation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BoolModifier>.NativeClassPtr, "_operation");
			BoolModifier.NativeMethodInfoPtr_GetSerializedOperator_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BoolModifier>.NativeClassPtr, 100673272);
			BoolModifier.NativeMethodInfoPtr_Apply_Public_Virtual_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BoolModifier>.NativeClassPtr, 100673273);
			BoolModifier.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BoolModifier>.NativeClassPtr, 100673274);
		}

		// Token: 0x06004642 RID: 17986 RVA: 0x001C0E20 File Offset: 0x001BF020
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 73994, RefRangeEnd = 73995, XrefRangeStart = 73994, XrefRangeEnd = 73995, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetSerializedOperator()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BoolModifier.NativeMethodInfoPtr_GetSerializedOperator_Public_Virtual_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004643 RID: 17987 RVA: 0x001C0E68 File Offset: 0x001BF068
		[CallerCount(0)]
		public unsafe override bool Apply(bool input)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref input;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BoolModifier.NativeMethodInfoPtr_Apply_Public_Virtual_Boolean_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004644 RID: 17988 RVA: 0x001C0EBC File Offset: 0x001BF0BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 118874, XrefRangeEnd = 118877, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe BoolModifier() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BoolModifier>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BoolModifier.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004645 RID: 17989 RVA: 0x00025CA8 File Offset: 0x00023EA8
		public BoolModifier(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17001627 RID: 5671
		// (get) Token: 0x06004646 RID: 17990 RVA: 0x001C0EF8 File Offset: 0x001BF0F8
		// (set) Token: 0x06004647 RID: 17991 RVA: 0x00025CB1 File Offset: 0x00023EB1
		public unsafe BoolModifier.Operation _operation
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BoolModifier.NativeFieldInfoPtr__operation);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BoolModifier.NativeFieldInfoPtr__operation)) = value;
			}
		}

		// Token: 0x04002EF5 RID: 12021
		private static readonly IntPtr NativeFieldInfoPtr__operation;

		// Token: 0x04002EF6 RID: 12022
		private static readonly IntPtr NativeMethodInfoPtr_GetSerializedOperator_Public_Virtual_Int32_0;

		// Token: 0x04002EF7 RID: 12023
		private static readonly IntPtr NativeMethodInfoPtr_Apply_Public_Virtual_Boolean_Boolean_0;

		// Token: 0x04002EF8 RID: 12024
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x020012F2 RID: 4850
		[OriginalName("Assembly-CSharp.dll", "", "Operation")]
		public enum Operation
		{
			// Token: 0x0400E5F9 RID: 58873
			AND = 11,
			// Token: 0x0400E5FA RID: 58874
			OR,
			// Token: 0x0400E5FB RID: 58875
			XOR
		}
	}
}
