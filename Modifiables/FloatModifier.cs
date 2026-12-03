using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppMonomiPark.Modifiables
{
	// Token: 0x02000321 RID: 801
	[Serializable]
	public class FloatModifier : Modifier<float>
	{
		// Token: 0x06004648 RID: 17992 RVA: 0x001C0F20 File Offset: 0x001BF120
		// Note: this type is marked as 'beforefieldinit'.
		static FloatModifier()
		{
			Il2CppClassPointerStore<FloatModifier>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.Modifiables", "FloatModifier");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FloatModifier>.NativeClassPtr);
			FloatModifier.NativeFieldInfoPtr__operation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FloatModifier>.NativeClassPtr, "_operation");
			FloatModifier.NativeMethodInfoPtr__ctor_Public_Void_Operation_Single_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FloatModifier>.NativeClassPtr, 100673275);
			FloatModifier.NativeMethodInfoPtr_GetSerializedOperator_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FloatModifier>.NativeClassPtr, 100673276);
			FloatModifier.NativeMethodInfoPtr_Apply_Public_Virtual_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FloatModifier>.NativeClassPtr, 100673277);
		}

		// Token: 0x06004649 RID: 17993 RVA: 0x001C0FA0 File Offset: 0x001BF1A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 118877, XrefRangeEnd = 118880, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe FloatModifier(FloatModifier.Operation operation, float value, int order = 0) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FloatModifier>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref operation;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref order;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FloatModifier.NativeMethodInfoPtr__ctor_Public_Void_Operation_Single_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600464A RID: 17994 RVA: 0x001C1004 File Offset: 0x001BF204
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 73994, RefRangeEnd = 73995, XrefRangeStart = 73994, XrefRangeEnd = 73995, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetSerializedOperator()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), FloatModifier.NativeMethodInfoPtr_GetSerializedOperator_Public_Virtual_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600464B RID: 17995 RVA: 0x001C104C File Offset: 0x001BF24C
		[CallerCount(0)]
		public unsafe override float Apply(float input)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref input;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), FloatModifier.NativeMethodInfoPtr_Apply_Public_Virtual_Single_Single_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600464C RID: 17996 RVA: 0x00025CCC File Offset: 0x00023ECC
		public FloatModifier(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17001628 RID: 5672
		// (get) Token: 0x0600464D RID: 17997 RVA: 0x001C10A0 File Offset: 0x001BF2A0
		// (set) Token: 0x0600464E RID: 17998 RVA: 0x00025CD5 File Offset: 0x00023ED5
		public unsafe FloatModifier.Operation _operation
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FloatModifier.NativeFieldInfoPtr__operation);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FloatModifier.NativeFieldInfoPtr__operation)) = value;
			}
		}

		// Token: 0x04002EF9 RID: 12025
		private static readonly IntPtr NativeFieldInfoPtr__operation;

		// Token: 0x04002EFA RID: 12026
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Operation_Single_Int32_0;

		// Token: 0x04002EFB RID: 12027
		private static readonly IntPtr NativeMethodInfoPtr_GetSerializedOperator_Public_Virtual_Int32_0;

		// Token: 0x04002EFC RID: 12028
		private static readonly IntPtr NativeMethodInfoPtr_Apply_Public_Virtual_Single_Single_0;

		// Token: 0x020012F3 RID: 4851
		[OriginalName("Assembly-CSharp.dll", "", "Operation")]
		public enum Operation
		{
			// Token: 0x0400E5FD RID: 58877
			EXPONENT = 1,
			// Token: 0x0400E5FE RID: 58878
			MULTIPLY,
			// Token: 0x0400E5FF RID: 58879
			ADD
		}
	}
}
