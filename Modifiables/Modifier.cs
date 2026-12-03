using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.UnitPropertySystem;
using Il2CppSystem;

namespace Il2CppMonomiPark.Modifiables
{
	// Token: 0x02000325 RID: 805
	[Serializable]
	public class Modifier<T> : Object
	{
		// Token: 0x06004676 RID: 18038 RVA: 0x001C1DD0 File Offset: 0x001BFFD0
		// Note: this type is marked as 'beforefieldinit'.
		static Modifier()
		{
			Il2CppClassPointerStore<Modifier<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.Modifiables", "Modifier`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr))
			})).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Modifier<T>>.NativeClassPtr);
			Modifier<T>.NativeFieldInfoPtr_TargetProperty = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Modifier<T>>.NativeClassPtr, "TargetProperty");
			Modifier<T>.NativeFieldInfoPtr_Value = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Modifier<T>>.NativeClassPtr, "Value");
			Modifier<T>.NativeFieldInfoPtr_Order = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Modifier<T>>.NativeClassPtr, "Order");
			Modifier<T>.NativeMethodInfoPtr_GetSerializedOperator_Public_Abstract_Virtual_New_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Modifier<T>>.NativeClassPtr, 100673308);
			Modifier<T>.NativeMethodInfoPtr_Apply_Public_Abstract_Virtual_New_T_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Modifier<T>>.NativeClassPtr, 100673309);
			Modifier<T>.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Modifier<T>>.NativeClassPtr, 100673310);
		}

		// Token: 0x06004677 RID: 18039 RVA: 0x001C1EB4 File Offset: 0x001C00B4
		[CallerCount(0)]
		public unsafe virtual int GetSerializedOperator()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Modifier<T>.NativeMethodInfoPtr_GetSerializedOperator_Public_Abstract_Virtual_New_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004678 RID: 18040 RVA: 0x001C1EFC File Offset: 0x001C00FC
		[CallerCount(0)]
		public unsafe virtual T Apply(T input)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			IntPtr* ptr2 = ptr;
			T ptr4;
			if (!typeof(T).IsValueType)
			{
				T t = input;
				if (!(t is string))
				{
					ref T ptr3 = ptr4 = IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase);
					if (ref ptr3 != null)
					{
						ptr4 = ref ptr3;
						if (IL2CPP.il2cpp_class_is_valuetype(IL2CPP.il2cpp_object_get_class(ref ptr3)))
						{
							ptr4 = IL2CPP.il2cpp_object_unbox(ref ptr3);
						}
					}
				}
				else
				{
					ptr4 = IL2CPP.ManagedStringToIl2Cpp(t as string);
				}
			}
			else
			{
				ptr4 = ref input;
			}
			*ptr2 = ref ptr4;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Modifier<T>.NativeMethodInfoPtr_Apply_Public_Abstract_Virtual_New_T_T_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
		}

		// Token: 0x06004679 RID: 18041 RVA: 0x001C1F9C File Offset: 0x001C019C
		[CallerCount(3616)]
		[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Modifier() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Modifier<T>>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Modifier<T>.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600467A RID: 18042 RVA: 0x00025DD6 File Offset: 0x00023FD6
		public Modifier(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x1700162F RID: 5679
		// (get) Token: 0x0600467B RID: 18043 RVA: 0x001C1FD8 File Offset: 0x001C01D8
		// (set) Token: 0x0600467C RID: 18044 RVA: 0x00025DDF File Offset: 0x00023FDF
		public unsafe PropertyDefinition TargetProperty
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Modifier<T>.NativeFieldInfoPtr_TargetProperty);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PropertyDefinition>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Modifier<T>.NativeFieldInfoPtr_TargetProperty), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001630 RID: 5680
		// (get) Token: 0x0600467D RID: 18045 RVA: 0x001C2008 File Offset: 0x001C0208
		// (set) Token: 0x0600467E RID: 18046 RVA: 0x001C2030 File Offset: 0x001C0230
		public unsafe T Value
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Modifier<T>.NativeFieldInfoPtr_Value);
				return IL2CPP.PointerToValueGeneric<T>(intPtr, true, false);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr intPtr2 = intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Modifier<T>.NativeFieldInfoPtr_Value);
				Type typeFromHandle = typeof(T);
				if (!typeFromHandle.IsValueType)
				{
					if (!string.Equals(typeFromHandle.FullName, "System.String"))
					{
						IntPtr intPtr4;
						IntPtr intPtr3 = intPtr4 = IL2CPP.Il2CppObjectBaseToPtr(value as Il2CppObjectBase);
						if (intPtr3 != 0)
						{
							intPtr4 = intPtr3;
							if (IL2CPP.il2cpp_class_is_valuetype(IL2CPP.il2cpp_object_get_class(intPtr3)))
							{
								IntPtr intPtr5 = intPtr3;
								cpblk(intPtr2, IL2CPP.il2cpp_object_unbox(intPtr3), IL2CPP.il2cpp_class_value_size(IL2CPP.il2cpp_object_get_class(intPtr5), (UIntPtr)0));
								return;
							}
						}
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr2, intPtr4);
					}
					else
					{
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr2, IL2CPP.ManagedStringToIl2Cpp(value as string));
					}
				}
				else
				{
					*intPtr2 = value;
				}
			}
		}

		// Token: 0x17001631 RID: 5681
		// (get) Token: 0x0600467F RID: 18047 RVA: 0x001C20D8 File Offset: 0x001C02D8
		// (set) Token: 0x06004680 RID: 18048 RVA: 0x00025DFE File Offset: 0x00023FFE
		public unsafe int Order
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Modifier<T>.NativeFieldInfoPtr_Order);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Modifier<T>.NativeFieldInfoPtr_Order)) = value;
			}
		}

		// Token: 0x04002F19 RID: 12057
		private static readonly IntPtr NativeFieldInfoPtr_TargetProperty;

		// Token: 0x04002F1A RID: 12058
		private static readonly IntPtr NativeFieldInfoPtr_Value;

		// Token: 0x04002F1B RID: 12059
		private static readonly IntPtr NativeFieldInfoPtr_Order;

		// Token: 0x04002F1C RID: 12060
		private static readonly IntPtr NativeMethodInfoPtr_GetSerializedOperator_Public_Abstract_Virtual_New_Int32_0;

		// Token: 0x04002F1D RID: 12061
		private static readonly IntPtr NativeMethodInfoPtr_Apply_Public_Abstract_Virtual_New_T_T_0;

		// Token: 0x04002F1E RID: 12062
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;
	}
}
