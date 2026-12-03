using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.Modifiables;
using Il2CppSystem;

namespace Il2CppMonomiPark.UnitPropertySystem
{
	// Token: 0x02000302 RID: 770
	public class NullableProperty<T> : Object
	{
		// Token: 0x06004526 RID: 17702 RVA: 0x001BD254 File Offset: 0x001BB454
		// Note: this type is marked as 'beforefieldinit'.
		static NullableProperty()
		{
			Il2CppClassPointerStore<NullableProperty<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.UnitPropertySystem", "NullableProperty`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr))
			})).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NullableProperty<T>>.NativeClassPtr);
			NullableProperty<T>.NativeFieldInfoPtr_DefaultValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NullableProperty<T>>.NativeClassPtr, "DefaultValue");
			NullableProperty<T>.NativeFieldInfoPtr_Property = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NullableProperty<T>>.NativeClassPtr, "Property");
			NullableProperty<T>.NativeMethodInfoPtr_op_Implicit_Public_Static_T_NullableProperty_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NullableProperty<T>>.NativeClassPtr, 100673146);
			NullableProperty<T>.NativeMethodInfoPtr_get_Value_Public_get_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NullableProperty<T>>.NativeClassPtr, 100673147);
			NullableProperty<T>.NativeMethodInfoPtr_GetValue_Protected_Abstract_Virtual_New_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NullableProperty<T>>.NativeClassPtr, 100673148);
			NullableProperty<T>.NativeMethodInfoPtr__ctor_Protected_Void_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NullableProperty<T>>.NativeClassPtr, 100673149);
			NullableProperty<T>.NativeMethodInfoPtr__ctor_Protected_Void_T_ModifiableFloat_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NullableProperty<T>>.NativeClassPtr, 100673150);
			NullableProperty<T>.NativeMethodInfoPtr_SetProperty_Public_Void_ModifiableFloat_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NullableProperty<T>>.NativeClassPtr, 100673151);
			NullableProperty<T>.NativeMethodInfoPtr_SetDefault_Public_Void_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NullableProperty<T>>.NativeClassPtr, 100673152);
		}

		// Token: 0x06004527 RID: 17703 RVA: 0x001BD374 File Offset: 0x001BB574
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 117499, RefRangeEnd = 117504, XrefRangeStart = 117492, XrefRangeEnd = 117499, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static implicit operator T(NullableProperty<T> v)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(v);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NullableProperty<T>.NativeMethodInfoPtr_op_Implicit_Public_Static_T_NullableProperty_1_T_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
		}

		// Token: 0x170015E3 RID: 5603
		// (get) Token: 0x06004528 RID: 17704 RVA: 0x001BD3B4 File Offset: 0x001BB5B4
		public unsafe T Value
		{
			[CallerCount(9)]
			[CachedScanResults(RefRangeStart = 117506, RefRangeEnd = 117515, XrefRangeStart = 117504, XrefRangeEnd = 117506, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NullableProperty<T>.NativeMethodInfoPtr_get_Value_Public_get_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
			}
		}

		// Token: 0x06004529 RID: 17705 RVA: 0x001BD3F0 File Offset: 0x001BB5F0
		[CallerCount(0)]
		public unsafe virtual T GetValue()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), NullableProperty<T>.NativeMethodInfoPtr_GetValue_Protected_Abstract_Virtual_New_T_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
		}

		// Token: 0x0600452A RID: 17706 RVA: 0x001BD434 File Offset: 0x001BB634
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 117516, RefRangeEnd = 117522, XrefRangeStart = 117515, XrefRangeEnd = 117516, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe NullableProperty(T defaultValue) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NullableProperty<T>>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			IntPtr* ptr2 = ptr;
			T ptr4;
			if (!typeof(T).IsValueType)
			{
				T t = defaultValue;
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
				ptr4 = ref defaultValue;
			}
			*ptr2 = ref ptr4;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NullableProperty<T>.NativeMethodInfoPtr__ctor_Protected_Void_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600452B RID: 17707 RVA: 0x001BD4CC File Offset: 0x001BB6CC
		[CallerCount(30)]
		[CachedScanResults(RefRangeStart = 117531, RefRangeEnd = 117561, XrefRangeStart = 117522, XrefRangeEnd = 117531, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe NullableProperty(T defaultValue, ModifiableFloat property) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NullableProperty<T>>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			IntPtr* ptr2 = ptr;
			T ptr4;
			if (!typeof(T).IsValueType)
			{
				T t = defaultValue;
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
				ptr4 = ref defaultValue;
			}
			*ptr2 = ref ptr4;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(property);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NullableProperty<T>.NativeMethodInfoPtr__ctor_Protected_Void_T_ModifiableFloat_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600452C RID: 17708 RVA: 0x001BD574 File Offset: 0x001BB774
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 112187, RefRangeEnd = 112198, XrefRangeStart = 112187, XrefRangeEnd = 112198, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetProperty(ModifiableFloat property)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(property);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NullableProperty<T>.NativeMethodInfoPtr_SetProperty_Public_Void_ModifiableFloat_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600452D RID: 17709 RVA: 0x001BD5B8 File Offset: 0x001BB7B8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 117561, RefRangeEnd = 117562, XrefRangeStart = 117561, XrefRangeEnd = 117561, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetDefault(T value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			IntPtr* ptr2 = ptr;
			T ptr4;
			if (!typeof(T).IsValueType)
			{
				T t = value;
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
				ptr4 = ref value;
			}
			*ptr2 = ref ptr4;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NullableProperty<T>.NativeMethodInfoPtr_SetDefault_Public_Void_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600452E RID: 17710 RVA: 0x000253A6 File Offset: 0x000235A6
		public NullableProperty(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x170015E1 RID: 5601
		// (get) Token: 0x0600452F RID: 17711 RVA: 0x001BD648 File Offset: 0x001BB848
		// (set) Token: 0x06004530 RID: 17712 RVA: 0x001BD670 File Offset: 0x001BB870
		public unsafe T DefaultValue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NullableProperty<T>.NativeFieldInfoPtr_DefaultValue);
				return IL2CPP.PointerToValueGeneric<T>(intPtr, true, false);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr intPtr2 = intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NullableProperty<T>.NativeFieldInfoPtr_DefaultValue);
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

		// Token: 0x170015E2 RID: 5602
		// (get) Token: 0x06004531 RID: 17713 RVA: 0x001BD718 File Offset: 0x001BB918
		// (set) Token: 0x06004532 RID: 17714 RVA: 0x000253AF File Offset: 0x000235AF
		public unsafe ModifiableFloat Property
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NullableProperty<T>.NativeFieldInfoPtr_Property);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ModifiableFloat>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NullableProperty<T>.NativeFieldInfoPtr_Property), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04002E49 RID: 11849
		private static readonly IntPtr NativeFieldInfoPtr_DefaultValue;

		// Token: 0x04002E4A RID: 11850
		private static readonly IntPtr NativeFieldInfoPtr_Property;

		// Token: 0x04002E4B RID: 11851
		private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_T_NullableProperty_1_T_0;

		// Token: 0x04002E4C RID: 11852
		private static readonly IntPtr NativeMethodInfoPtr_get_Value_Public_get_T_0;

		// Token: 0x04002E4D RID: 11853
		private static readonly IntPtr NativeMethodInfoPtr_GetValue_Protected_Abstract_Virtual_New_T_0;

		// Token: 0x04002E4E RID: 11854
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_T_0;

		// Token: 0x04002E4F RID: 11855
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_T_ModifiableFloat_0;

		// Token: 0x04002E50 RID: 11856
		private static readonly IntPtr NativeMethodInfoPtr_SetProperty_Public_Void_ModifiableFloat_0;

		// Token: 0x04002E51 RID: 11857
		private static readonly IntPtr NativeMethodInfoPtr_SetDefault_Public_Void_T_0;
	}
}
