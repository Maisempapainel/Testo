using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace Il2CppMonomiPark.Modifiables
{
	// Token: 0x02000324 RID: 804
	[Serializable]
	public class ModifiableValue<T, TM> : Object where TM : Modifier<T>
	{
		// Token: 0x06004655 RID: 18005 RVA: 0x001C1158 File Offset: 0x001BF358
		// Note: this type is marked as 'beforefieldinit'.
		static ModifiableValue()
		{
			Il2CppClassPointerStore<ModifiableValue<T, TM>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.Modifiables", "ModifiableValue`2"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)),
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TM>.NativeClassPtr))
			})).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ModifiableValue<T, TM>>.NativeClassPtr);
			ModifiableValue<T, TM>.NativeFieldInfoPtr_BaseValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ModifiableValue<T, TM>>.NativeClassPtr, "BaseValue");
			ModifiableValue<T, TM>.NativeFieldInfoPtr_OnValueChanged = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ModifiableValue<T, TM>>.NativeClassPtr, "OnValueChanged");
			ModifiableValue<T, TM>.NativeFieldInfoPtr_IsValueCached = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ModifiableValue<T, TM>>.NativeClassPtr, "IsValueCached");
			ModifiableValue<T, TM>.NativeFieldInfoPtr_CachedValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ModifiableValue<T, TM>>.NativeClassPtr, "CachedValue");
			ModifiableValue<T, TM>.NativeFieldInfoPtr_Modifiers = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ModifiableValue<T, TM>>.NativeClassPtr, "Modifiers");
			ModifiableValue<T, TM>.NativeMethodInfoPtr__ctor_Protected_Void_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ModifiableValue<T, TM>>.NativeClassPtr, 100673280);
			ModifiableValue<T, TM>.NativeMethodInfoPtr_op_Implicit_Public_Static_T_ModifiableValue_2_T_TM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ModifiableValue<T, TM>>.NativeClassPtr, 100673281);
			ModifiableValue<T, TM>.NativeMethodInfoPtr_get_Value_Public_get_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ModifiableValue<T, TM>>.NativeClassPtr, 100673282);
			ModifiableValue<T, TM>.NativeMethodInfoPtr_SetBase_Public_Void_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ModifiableValue<T, TM>>.NativeClassPtr, 100673283);
			ModifiableValue<T, TM>.NativeMethodInfoPtr_add_OnValueChanged_Protected_add_Void_OnValueChangedDelegate_T_TM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ModifiableValue<T, TM>>.NativeClassPtr, 100673284);
			ModifiableValue<T, TM>.NativeMethodInfoPtr_remove_OnValueChanged_Protected_rem_Void_OnValueChangedDelegate_T_TM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ModifiableValue<T, TM>>.NativeClassPtr, 100673285);
			ModifiableValue<T, TM>.NativeMethodInfoPtr_Cache_Protected_Void_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ModifiableValue<T, TM>>.NativeClassPtr, 100673286);
			ModifiableValue<T, TM>.NativeMethodInfoPtr_Uncache_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ModifiableValue<T, TM>>.NativeClassPtr, 100673287);
			ModifiableValue<T, TM>.NativeMethodInfoPtr_Subscribe_Public_Void_OnValueChangedDelegate_T_TM_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ModifiableValue<T, TM>>.NativeClassPtr, 100673288);
			ModifiableValue<T, TM>.NativeMethodInfoPtr_Unsubscribe_Public_Void_OnValueChangedDelegate_T_TM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ModifiableValue<T, TM>>.NativeClassPtr, 100673289);
			ModifiableValue<T, TM>.NativeMethodInfoPtr_Reevaluate_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ModifiableValue<T, TM>>.NativeClassPtr, 100673290);
			ModifiableValue<T, TM>.NativeMethodInfoPtr_AddModifier_Public_LinkedListNode_1_TM_TM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ModifiableValue<T, TM>>.NativeClassPtr, 100673291);
			ModifiableValue<T, TM>.NativeMethodInfoPtr_AddModifier_Private_LinkedListNode_1_TM_TM_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ModifiableValue<T, TM>>.NativeClassPtr, 100673292);
			ModifiableValue<T, TM>.NativeMethodInfoPtr_RemoveModifier_Public_Void_LinkedListNode_1_TM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ModifiableValue<T, TM>>.NativeClassPtr, 100673293);
			ModifiableValue<T, TM>.NativeMethodInfoPtr_RemoveModifier_Private_Void_LinkedListNode_1_TM_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ModifiableValue<T, TM>>.NativeClassPtr, 100673294);
			ModifiableValue<T, TM>.NativeMethodInfoPtr_BatchModifiers_Public_List_1_LinkedListNode_1_TM_IEnumerable_1_TM_List_1_LinkedListNode_1_TM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ModifiableValue<T, TM>>.NativeClassPtr, 100673295);
			ModifiableValue<T, TM>.NativeMethodInfoPtr_BatchRemoveModifiers_Public_Void_List_1_LinkedListNode_1_TM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ModifiableValue<T, TM>>.NativeClassPtr, 100673296);
			ModifiableValue<T, TM>.NativeMethodInfoPtr_BatchAddModifiers_Public_List_1_LinkedListNode_1_TM_IEnumerable_1_TM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ModifiableValue<T, TM>>.NativeClassPtr, 100673297);
			ModifiableValue<T, TM>.NativeMethodInfoPtr_GetModifierList_Protected_LinkedList_1_TM_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ModifiableValue<T, TM>>.NativeClassPtr, 100673298);
			ModifiableValue<T, TM>.NativeMethodInfoPtr__BatchModifiers_b__21_0_Private_LinkedListNode_1_TM_TM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ModifiableValue<T, TM>>.NativeClassPtr, 100673299);
			ModifiableValue<T, TM>.NativeMethodInfoPtr__BatchModifiers_b__21_1_Private_Void_LinkedListNode_1_TM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ModifiableValue<T, TM>>.NativeClassPtr, 100673300);
		}

		// Token: 0x06004656 RID: 18006 RVA: 0x001C13E0 File Offset: 0x001BF5E0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 118988, RefRangeEnd = 118989, XrefRangeStart = 118944, XrefRangeEnd = 118988, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ModifiableValue(T initialValue) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ModifiableValue<T, TM>>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			IntPtr* ptr2 = ptr;
			T ptr4;
			if (!typeof(T).IsValueType)
			{
				T t = initialValue;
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
				ptr4 = ref initialValue;
			}
			*ptr2 = ref ptr4;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ModifiableValue<T, TM>.NativeMethodInfoPtr__ctor_Protected_Void_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004657 RID: 18007 RVA: 0x001C1478 File Offset: 0x001BF678
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 118989, XrefRangeEnd = 118999, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static implicit operator T(ModifiableValue<T, TM> v)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(v);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ModifiableValue<T, TM>.NativeMethodInfoPtr_op_Implicit_Public_Static_T_ModifiableValue_2_T_TM_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
		}

		// Token: 0x1700162E RID: 5678
		// (get) Token: 0x06004658 RID: 18008 RVA: 0x001C14B8 File Offset: 0x001BF6B8
		public unsafe T Value
		{
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 119032, RefRangeEnd = 119037, XrefRangeStart = 118999, XrefRangeEnd = 119032, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ModifiableValue<T, TM>.NativeMethodInfoPtr_get_Value_Public_get_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
			}
		}

		// Token: 0x06004659 RID: 18009 RVA: 0x001C14F4 File Offset: 0x001BF6F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 119037, XrefRangeEnd = 119049, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetBase(T newBase)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			IntPtr* ptr2 = ptr;
			T ptr4;
			if (!typeof(T).IsValueType)
			{
				T t = newBase;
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
				ptr4 = ref newBase;
			}
			*ptr2 = ref ptr4;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ModifiableValue<T, TM>.NativeMethodInfoPtr_SetBase_Public_Void_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600465A RID: 18010 RVA: 0x001C1584 File Offset: 0x001BF784
		[CallerCount(83)]
		[CachedScanResults(RefRangeStart = 118349, RefRangeEnd = 118432, XrefRangeStart = 118349, XrefRangeEnd = 118432, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_OnValueChanged(ModifiableValue<T, TM>.OnValueChangedDelegate value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ModifiableValue<T, TM>.NativeMethodInfoPtr_add_OnValueChanged_Protected_add_Void_OnValueChangedDelegate_T_TM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600465B RID: 18011 RVA: 0x001C15C8 File Offset: 0x001BF7C8
		[CallerCount(79)]
		[CachedScanResults(RefRangeStart = 118437, RefRangeEnd = 118516, XrefRangeStart = 118437, XrefRangeEnd = 118516, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_OnValueChanged(ModifiableValue<T, TM>.OnValueChangedDelegate value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ModifiableValue<T, TM>.NativeMethodInfoPtr_remove_OnValueChanged_Protected_rem_Void_OnValueChangedDelegate_T_TM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600465C RID: 18012 RVA: 0x001C160C File Offset: 0x001BF80C
		[CallerCount(0)]
		public unsafe void Cache(T cachingValue)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			IntPtr* ptr2 = ptr;
			T ptr4;
			if (!typeof(T).IsValueType)
			{
				T t = cachingValue;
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
				ptr4 = ref cachingValue;
			}
			*ptr2 = ref ptr4;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ModifiableValue<T, TM>.NativeMethodInfoPtr_Cache_Protected_Void_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600465D RID: 18013 RVA: 0x001C169C File Offset: 0x001BF89C
		[CallerCount(0)]
		public unsafe void Uncache()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ModifiableValue<T, TM>.NativeMethodInfoPtr_Uncache_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600465E RID: 18014 RVA: 0x001C16D0 File Offset: 0x001BF8D0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 119049, XrefRangeEnd = 119056, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Subscribe(ModifiableValue<T, TM>.OnValueChangedDelegate callback, bool sendInitialEvent = false)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(callback);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sendInitialEvent;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ModifiableValue<T, TM>.NativeMethodInfoPtr_Subscribe_Public_Void_OnValueChangedDelegate_T_TM_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600465F RID: 18015 RVA: 0x001C1720 File Offset: 0x001BF920
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 119056, XrefRangeEnd = 119061, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Unsubscribe(ModifiableValue<T, TM>.OnValueChangedDelegate callback)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(callback);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ModifiableValue<T, TM>.NativeMethodInfoPtr_Unsubscribe_Public_Void_OnValueChangedDelegate_T_TM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004660 RID: 18016 RVA: 0x001C1764 File Offset: 0x001BF964
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 119061, XrefRangeEnd = 119077, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Reevaluate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ModifiableValue<T, TM>.NativeMethodInfoPtr_Reevaluate_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004661 RID: 18017 RVA: 0x001C1798 File Offset: 0x001BF998
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 119077, XrefRangeEnd = 119080, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe LinkedListNode<TM> AddModifier(TM modifier)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			IntPtr* ptr2 = ptr;
			TM ptr4;
			if (!typeof(TM).IsValueType)
			{
				TM tm = modifier;
				if (!(tm is string))
				{
					ref TM ptr3 = ptr4 = IL2CPP.Il2CppObjectBaseToPtr(tm as Il2CppObjectBase);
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
					ptr4 = IL2CPP.ManagedStringToIl2Cpp(tm as string);
				}
			}
			else
			{
				ptr4 = ref modifier;
			}
			*ptr2 = ref ptr4;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ModifiableValue<T, TM>.NativeMethodInfoPtr_AddModifier_Public_LinkedListNode_1_TM_TM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<LinkedListNode<TM>>(intPtr3) : null;
		}

		// Token: 0x06004662 RID: 18018 RVA: 0x001C1834 File Offset: 0x001BFA34
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 119080, XrefRangeEnd = 119083, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe LinkedListNode<TM> AddModifier(TM modifier, bool evaluate)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			IntPtr* ptr2 = ptr;
			TM ptr4;
			if (!typeof(TM).IsValueType)
			{
				TM tm = modifier;
				if (!(tm is string))
				{
					ref TM ptr3 = ptr4 = IL2CPP.Il2CppObjectBaseToPtr(tm as Il2CppObjectBase);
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
					ptr4 = IL2CPP.ManagedStringToIl2Cpp(tm as string);
				}
			}
			else
			{
				ptr4 = ref modifier;
			}
			*ptr2 = ref ptr4;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref evaluate;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ModifiableValue<T, TM>.NativeMethodInfoPtr_AddModifier_Private_LinkedListNode_1_TM_TM_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<LinkedListNode<TM>>(intPtr3) : null;
		}

		// Token: 0x06004663 RID: 18019 RVA: 0x001C18E0 File Offset: 0x001BFAE0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 119083, XrefRangeEnd = 119086, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RemoveModifier(LinkedListNode<TM> node)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ModifiableValue<T, TM>.NativeMethodInfoPtr_RemoveModifier_Public_Void_LinkedListNode_1_TM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004664 RID: 18020 RVA: 0x001C1924 File Offset: 0x001BFB24
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 119086, XrefRangeEnd = 119089, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RemoveModifier(LinkedListNode<TM> node, bool evaluate)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref evaluate;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ModifiableValue<T, TM>.NativeMethodInfoPtr_RemoveModifier_Private_Void_LinkedListNode_1_TM_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004665 RID: 18021 RVA: 0x001C1974 File Offset: 0x001BFB74
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 119089, XrefRangeEnd = 119103, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe List<LinkedListNode<TM>> BatchModifiers(IEnumerable<TM> modifiersToAdd, List<LinkedListNode<TM>> nodesToRemove)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(modifiersToAdd);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(nodesToRemove);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ModifiableValue<T, TM>.NativeMethodInfoPtr_BatchModifiers_Public_List_1_LinkedListNode_1_TM_IEnumerable_1_TM_List_1_LinkedListNode_1_TM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<LinkedListNode<TM>>>(intPtr3) : null;
		}

		// Token: 0x06004666 RID: 18022 RVA: 0x001C19D8 File Offset: 0x001BFBD8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 119103, XrefRangeEnd = 119105, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void BatchRemoveModifiers(List<LinkedListNode<TM>> nodesToRemove)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(nodesToRemove);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ModifiableValue<T, TM>.NativeMethodInfoPtr_BatchRemoveModifiers_Public_Void_List_1_LinkedListNode_1_TM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004667 RID: 18023 RVA: 0x001C1A1C File Offset: 0x001BFC1C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 119105, XrefRangeEnd = 119115, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe List<LinkedListNode<TM>> BatchAddModifiers(IEnumerable<TM> modifiersToAdd)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(modifiersToAdd);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ModifiableValue<T, TM>.NativeMethodInfoPtr_BatchAddModifiers_Public_List_1_LinkedListNode_1_TM_IEnumerable_1_TM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<LinkedListNode<TM>>>(intPtr3) : null;
		}

		// Token: 0x06004668 RID: 18024 RVA: 0x001C1A6C File Offset: 0x001BFC6C
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 119150, RefRangeEnd = 119156, XrefRangeStart = 119115, XrefRangeEnd = 119150, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe LinkedList<TM> GetModifierList(int order, int operation)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref order;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref operation;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ModifiableValue<T, TM>.NativeMethodInfoPtr_GetModifierList_Protected_LinkedList_1_TM_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<LinkedList<TM>>(intPtr3) : null;
		}

		// Token: 0x06004669 RID: 18025 RVA: 0x001C1AC8 File Offset: 0x001BFCC8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 119156, XrefRangeEnd = 119158, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe LinkedListNode<TM> _BatchModifiers_b__21_0(TM modifier)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			IntPtr* ptr2 = ptr;
			TM ptr4;
			if (!typeof(TM).IsValueType)
			{
				TM tm = modifier;
				if (!(tm is string))
				{
					ref TM ptr3 = ptr4 = IL2CPP.Il2CppObjectBaseToPtr(tm as Il2CppObjectBase);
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
					ptr4 = IL2CPP.ManagedStringToIl2Cpp(tm as string);
				}
			}
			else
			{
				ptr4 = ref modifier;
			}
			*ptr2 = ref ptr4;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ModifiableValue<T, TM>.NativeMethodInfoPtr__BatchModifiers_b__21_0_Private_LinkedListNode_1_TM_TM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<LinkedListNode<TM>>(intPtr3) : null;
		}

		// Token: 0x0600466A RID: 18026 RVA: 0x001C1B64 File Offset: 0x001BFD64
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 119158, XrefRangeEnd = 119160, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void _BatchModifiers_b__21_1(LinkedListNode<TM> node)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ModifiableValue<T, TM>.NativeMethodInfoPtr__BatchModifiers_b__21_1_Private_Void_LinkedListNode_1_TM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600466B RID: 18027 RVA: 0x00025D74 File Offset: 0x00023F74
		public ModifiableValue(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17001629 RID: 5673
		// (get) Token: 0x0600466C RID: 18028 RVA: 0x001C1BA8 File Offset: 0x001BFDA8
		// (set) Token: 0x0600466D RID: 18029 RVA: 0x001C1BD0 File Offset: 0x001BFDD0
		public unsafe T BaseValue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ModifiableValue<T, TM>.NativeFieldInfoPtr_BaseValue);
				return IL2CPP.PointerToValueGeneric<T>(intPtr, true, false);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr intPtr2 = intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ModifiableValue<T, TM>.NativeFieldInfoPtr_BaseValue);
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

		// Token: 0x1700162A RID: 5674
		// (get) Token: 0x0600466E RID: 18030 RVA: 0x001C1C78 File Offset: 0x001BFE78
		// (set) Token: 0x0600466F RID: 18031 RVA: 0x00025D7D File Offset: 0x00023F7D
		public unsafe ModifiableValue<T, TM>.OnValueChangedDelegate OnValueChanged
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ModifiableValue<T, TM>.NativeFieldInfoPtr_OnValueChanged);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ModifiableValue<T, TM>.OnValueChangedDelegate>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ModifiableValue<T, TM>.NativeFieldInfoPtr_OnValueChanged), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700162B RID: 5675
		// (get) Token: 0x06004670 RID: 18032 RVA: 0x001C1CA8 File Offset: 0x001BFEA8
		// (set) Token: 0x06004671 RID: 18033 RVA: 0x00025D9C File Offset: 0x00023F9C
		public unsafe bool IsValueCached
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ModifiableValue<T, TM>.NativeFieldInfoPtr_IsValueCached);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ModifiableValue<T, TM>.NativeFieldInfoPtr_IsValueCached)) = value;
			}
		}

		// Token: 0x1700162C RID: 5676
		// (get) Token: 0x06004672 RID: 18034 RVA: 0x001C1CD0 File Offset: 0x001BFED0
		// (set) Token: 0x06004673 RID: 18035 RVA: 0x001C1CF8 File Offset: 0x001BFEF8
		public unsafe T CachedValue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ModifiableValue<T, TM>.NativeFieldInfoPtr_CachedValue);
				return IL2CPP.PointerToValueGeneric<T>(intPtr, true, false);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr intPtr2 = intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ModifiableValue<T, TM>.NativeFieldInfoPtr_CachedValue);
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

		// Token: 0x1700162D RID: 5677
		// (get) Token: 0x06004674 RID: 18036 RVA: 0x001C1DA0 File Offset: 0x001BFFA0
		// (set) Token: 0x06004675 RID: 18037 RVA: 0x00025DB7 File Offset: 0x00023FB7
		public unsafe SortedList<int, SortedList<int, LinkedList<TM>>> Modifiers
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ModifiableValue<T, TM>.NativeFieldInfoPtr_Modifiers);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SortedList<int, SortedList<int, LinkedList<TM>>>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ModifiableValue<T, TM>.NativeFieldInfoPtr_Modifiers), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04002EFF RID: 12031
		private static readonly IntPtr NativeFieldInfoPtr_BaseValue;

		// Token: 0x04002F00 RID: 12032
		private static readonly IntPtr NativeFieldInfoPtr_OnValueChanged;

		// Token: 0x04002F01 RID: 12033
		private static readonly IntPtr NativeFieldInfoPtr_IsValueCached;

		// Token: 0x04002F02 RID: 12034
		private static readonly IntPtr NativeFieldInfoPtr_CachedValue;

		// Token: 0x04002F03 RID: 12035
		private static readonly IntPtr NativeFieldInfoPtr_Modifiers;

		// Token: 0x04002F04 RID: 12036
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_T_0;

		// Token: 0x04002F05 RID: 12037
		private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_T_ModifiableValue_2_T_TM_0;

		// Token: 0x04002F06 RID: 12038
		private static readonly IntPtr NativeMethodInfoPtr_get_Value_Public_get_T_0;

		// Token: 0x04002F07 RID: 12039
		private static readonly IntPtr NativeMethodInfoPtr_SetBase_Public_Void_T_0;

		// Token: 0x04002F08 RID: 12040
		private static readonly IntPtr NativeMethodInfoPtr_add_OnValueChanged_Protected_add_Void_OnValueChangedDelegate_T_TM_0;

		// Token: 0x04002F09 RID: 12041
		private static readonly IntPtr NativeMethodInfoPtr_remove_OnValueChanged_Protected_rem_Void_OnValueChangedDelegate_T_TM_0;

		// Token: 0x04002F0A RID: 12042
		private static readonly IntPtr NativeMethodInfoPtr_Cache_Protected_Void_T_0;

		// Token: 0x04002F0B RID: 12043
		private static readonly IntPtr NativeMethodInfoPtr_Uncache_Protected_Void_0;

		// Token: 0x04002F0C RID: 12044
		private static readonly IntPtr NativeMethodInfoPtr_Subscribe_Public_Void_OnValueChangedDelegate_T_TM_Boolean_0;

		// Token: 0x04002F0D RID: 12045
		private static readonly IntPtr NativeMethodInfoPtr_Unsubscribe_Public_Void_OnValueChangedDelegate_T_TM_0;

		// Token: 0x04002F0E RID: 12046
		private static readonly IntPtr NativeMethodInfoPtr_Reevaluate_Protected_Void_0;

		// Token: 0x04002F0F RID: 12047
		private static readonly IntPtr NativeMethodInfoPtr_AddModifier_Public_LinkedListNode_1_TM_TM_0;

		// Token: 0x04002F10 RID: 12048
		private static readonly IntPtr NativeMethodInfoPtr_AddModifier_Private_LinkedListNode_1_TM_TM_Boolean_0;

		// Token: 0x04002F11 RID: 12049
		private static readonly IntPtr NativeMethodInfoPtr_RemoveModifier_Public_Void_LinkedListNode_1_TM_0;

		// Token: 0x04002F12 RID: 12050
		private static readonly IntPtr NativeMethodInfoPtr_RemoveModifier_Private_Void_LinkedListNode_1_TM_Boolean_0;

		// Token: 0x04002F13 RID: 12051
		private static readonly IntPtr NativeMethodInfoPtr_BatchModifiers_Public_List_1_LinkedListNode_1_TM_IEnumerable_1_TM_List_1_LinkedListNode_1_TM_0;

		// Token: 0x04002F14 RID: 12052
		private static readonly IntPtr NativeMethodInfoPtr_BatchRemoveModifiers_Public_Void_List_1_LinkedListNode_1_TM_0;

		// Token: 0x04002F15 RID: 12053
		private static readonly IntPtr NativeMethodInfoPtr_BatchAddModifiers_Public_List_1_LinkedListNode_1_TM_IEnumerable_1_TM_0;

		// Token: 0x04002F16 RID: 12054
		private static readonly IntPtr NativeMethodInfoPtr_GetModifierList_Protected_LinkedList_1_TM_Int32_Int32_0;

		// Token: 0x04002F17 RID: 12055
		private static readonly IntPtr NativeMethodInfoPtr__BatchModifiers_b__21_0_Private_LinkedListNode_1_TM_TM_0;

		// Token: 0x04002F18 RID: 12056
		private static readonly IntPtr NativeMethodInfoPtr__BatchModifiers_b__21_1_Private_Void_LinkedListNode_1_TM_0;

		// Token: 0x020012F4 RID: 4852
		public sealed class OnValueChangedDelegate : MulticastDelegate
		{
			// Token: 0x06016140 RID: 90432 RVA: 0x0054B9DC File Offset: 0x00549BDC
			// Note: this type is marked as 'beforefieldinit'.
			static OnValueChangedDelegate()
			{
				Il2CppClassPointerStore<ModifiableValue<T, TM>.OnValueChangedDelegate>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ModifiableValue<T, TM>>.NativeClassPtr, "OnValueChangedDelegate"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[]
				{
					Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)),
					Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TM>.NativeClassPtr))
				})).TypeHandle.value);
				ModifiableValue<T, TM>.OnValueChangedDelegate.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ModifiableValue<T, TM>.OnValueChangedDelegate>.NativeClassPtr, 100673301);
				ModifiableValue<T, TM>.OnValueChangedDelegate.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_T_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ModifiableValue<T, TM>.OnValueChangedDelegate>.NativeClassPtr, 100673302);
				ModifiableValue<T, TM>.OnValueChangedDelegate.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_T_T_AsyncCallback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ModifiableValue<T, TM>.OnValueChangedDelegate>.NativeClassPtr, 100673303);
				ModifiableValue<T, TM>.OnValueChangedDelegate.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ModifiableValue<T, TM>.OnValueChangedDelegate>.NativeClassPtr, 100673304);
			}

			// Token: 0x06016141 RID: 90433 RVA: 0x0054BA9C File Offset: 0x00549C9C
			[CallerCount(47)]
			[CachedScanResults(RefRangeStart = 118892, RefRangeEnd = 118939, XrefRangeStart = 118889, XrefRangeEnd = 118892, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe OnValueChangedDelegate(Object @object, IntPtr method) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ModifiableValue<T, TM>.OnValueChangedDelegate>.NativeClassPtr))
			{
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ModifiableValue<T, TM>.OnValueChangedDelegate.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06016142 RID: 90434 RVA: 0x0054BAF8 File Offset: 0x00549CF8
			[CallerCount(0)]
			public unsafe void Invoke(T oldValue, T newValue)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				IntPtr* ptr2 = ptr;
				T ptr4;
				if (!typeof(T).IsValueType)
				{
					T t = oldValue;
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
					ptr4 = ref oldValue;
				}
				*ptr2 = ref ptr4;
				IntPtr* ptr5 = ptr + checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr);
				T ptr7;
				if (!typeof(T).IsValueType)
				{
					T t2 = newValue;
					if (!(t2 is string))
					{
						ref T ptr6 = ptr7 = IL2CPP.Il2CppObjectBaseToPtr(t2 as Il2CppObjectBase);
						if (ref ptr6 != null)
						{
							ptr7 = ref ptr6;
							if (IL2CPP.il2cpp_class_is_valuetype(IL2CPP.il2cpp_object_get_class(ref ptr6)))
							{
								ptr7 = IL2CPP.il2cpp_object_unbox(ref ptr6);
							}
						}
					}
					else
					{
						ptr7 = IL2CPP.ManagedStringToIl2Cpp(t2 as string);
					}
				}
				else
				{
					ptr7 = ref newValue;
				}
				*ptr5 = ref ptr7;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ModifiableValue<T, TM>.OnValueChangedDelegate.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_T_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06016143 RID: 90435 RVA: 0x0054BBE4 File Offset: 0x00549DE4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 118939, XrefRangeEnd = 118944, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IAsyncResult BeginInvoke(T oldValue, T newValue, AsyncCallback callback, Object @object)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr))];
				IntPtr* ptr2 = ptr;
				T ptr4;
				if (!typeof(T).IsValueType)
				{
					T t = oldValue;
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
					ptr4 = ref oldValue;
				}
				*ptr2 = ref ptr4;
				IntPtr* ptr5 = ptr + checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr);
				T ptr7;
				if (!typeof(T).IsValueType)
				{
					T t2 = newValue;
					if (!(t2 is string))
					{
						ref T ptr6 = ptr7 = IL2CPP.Il2CppObjectBaseToPtr(t2 as Il2CppObjectBase);
						if (ref ptr6 != null)
						{
							ptr7 = ref ptr6;
							if (IL2CPP.il2cpp_class_is_valuetype(IL2CPP.il2cpp_object_get_class(ref ptr6)))
							{
								ptr7 = IL2CPP.il2cpp_object_unbox(ref ptr6);
							}
						}
					}
					else
					{
						ptr7 = IL2CPP.ManagedStringToIl2Cpp(t2 as string);
					}
				}
				else
				{
					ptr7 = ref newValue;
				}
				*ptr5 = ref ptr7;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(@object);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ModifiableValue<T, TM>.OnValueChangedDelegate.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_T_T_AsyncCallback_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAsyncResult>(intPtr3) : null;
			}

			// Token: 0x06016144 RID: 90436 RVA: 0x0054BD04 File Offset: 0x00549F04
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 7977, RefRangeEnd = 7982, XrefRangeStart = 7977, XrefRangeEnd = 7982, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void EndInvoke(IAsyncResult result)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(result);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ModifiableValue<T, TM>.OnValueChangedDelegate.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06016145 RID: 90437 RVA: 0x000BBC20 File Offset: 0x000B9E20
			public OnValueChangedDelegate(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x06016146 RID: 90438 RVA: 0x000BBC29 File Offset: 0x000B9E29
			public static implicit operator ModifiableValue<T, TM>.OnValueChangedDelegate(Action<T, T> A_0)
			{
				return DelegateSupport.ConvertDelegate<ModifiableValue<T, TM>.OnValueChangedDelegate>(A_0);
			}

			// Token: 0x06016147 RID: 90439 RVA: 0x000BBC31 File Offset: 0x000B9E31
			public static ModifiableValue<T, TM>.OnValueChangedDelegate operator +(ModifiableValue<T, TM>.OnValueChangedDelegate A_0, ModifiableValue<T, TM>.OnValueChangedDelegate A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<ModifiableValue<T, TM>.OnValueChangedDelegate>();
			}

			// Token: 0x06016148 RID: 90440 RVA: 0x000BBC3F File Offset: 0x000B9E3F
			public static ModifiableValue<T, TM>.OnValueChangedDelegate operator -(ModifiableValue<T, TM>.OnValueChangedDelegate A_0, ModifiableValue<T, TM>.OnValueChangedDelegate A_1)
			{
				Delegate result;
				Delegate @delegate = result = Delegate.Remove(A_0, A_1);
				if (@delegate != null)
				{
					result = @delegate.Cast<ModifiableValue<T, TM>.OnValueChangedDelegate>();
				}
				return result;
			}

			// Token: 0x0400E600 RID: 58880
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x0400E601 RID: 58881
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_T_T_0;

			// Token: 0x0400E602 RID: 58882
			private static readonly IntPtr NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_T_T_AsyncCallback_Object_0;

			// Token: 0x0400E603 RID: 58883
			private static readonly IntPtr NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0;
		}

		// Token: 0x020012F5 RID: 4853
		[ObfuscatedName("MonomiPark.Modifiables.ModifiableValue`2+<>c")]
		[Serializable]
		public sealed class __c : Object
		{
			// Token: 0x06016149 RID: 90441 RVA: 0x0054BD48 File Offset: 0x00549F48
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<ModifiableValue<T, TM>.__c>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ModifiableValue<T, TM>>.NativeClassPtr, "<>c"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[]
				{
					Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)),
					Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TM>.NativeClassPtr))
				})).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ModifiableValue<T, TM>.__c>.NativeClassPtr);
				ModifiableValue<T, TM>.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ModifiableValue<T, TM>.__c>.NativeClassPtr, "<>9");
				ModifiableValue<T, TM>.__c.NativeFieldInfoPtr___9__1_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ModifiableValue<T, TM>.__c>.NativeClassPtr, "<>9__1_0");
				ModifiableValue<T, TM>.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ModifiableValue<T, TM>.__c>.NativeClassPtr, 100673306);
				ModifiableValue<T, TM>.__c.NativeMethodInfoPtr___ctor_b__1_0_Internal_Void_T_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ModifiableValue<T, TM>.__c>.NativeClassPtr, 100673307);
			}

			// Token: 0x0601614A RID: 90442 RVA: 0x0054BE10 File Offset: 0x0054A010
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ModifiableValue<T, TM>.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ModifiableValue<T, TM>.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601614B RID: 90443 RVA: 0x0054BE4C File Offset: 0x0054A04C
			[CallerCount(19222)]
			[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void __ctor_b__1_0(T <p0>, T <p1>)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				IntPtr* ptr2 = ptr;
				T ptr4;
				if (!typeof(T).IsValueType)
				{
					T t = <p0>;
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
					ptr4 = ref <p0>;
				}
				*ptr2 = ref ptr4;
				IntPtr* ptr5 = ptr + checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr);
				T ptr7;
				if (!typeof(T).IsValueType)
				{
					T t2 = <p1>;
					if (!(t2 is string))
					{
						ref T ptr6 = ptr7 = IL2CPP.Il2CppObjectBaseToPtr(t2 as Il2CppObjectBase);
						if (ref ptr6 != null)
						{
							ptr7 = ref ptr6;
							if (IL2CPP.il2cpp_class_is_valuetype(IL2CPP.il2cpp_object_get_class(ref ptr6)))
							{
								ptr7 = IL2CPP.il2cpp_object_unbox(ref ptr6);
							}
						}
					}
					else
					{
						ptr7 = IL2CPP.ManagedStringToIl2Cpp(t2 as string);
					}
				}
				else
				{
					ptr7 = ref <p1>;
				}
				*ptr5 = ref ptr7;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ModifiableValue<T, TM>.__c.NativeMethodInfoPtr___ctor_b__1_0_Internal_Void_T_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601614C RID: 90444 RVA: 0x000BBC50 File Offset: 0x000B9E50
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x170072B7 RID: 29367
			// (get) Token: 0x0601614D RID: 90445 RVA: 0x0054BF38 File Offset: 0x0054A138
			// (set) Token: 0x0601614E RID: 90446 RVA: 0x000BBC59 File Offset: 0x000B9E59
			public unsafe static ModifiableValue<T, TM>.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ModifiableValue<T, TM>.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ModifiableValue<T, TM>.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ModifiableValue<T, TM>.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170072B8 RID: 29368
			// (get) Token: 0x0601614F RID: 90447 RVA: 0x0054BF60 File Offset: 0x0054A160
			// (set) Token: 0x06016150 RID: 90448 RVA: 0x000BBC6B File Offset: 0x000B9E6B
			public unsafe static ModifiableValue<T, TM>.OnValueChangedDelegate __9__1_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ModifiableValue<T, TM>.__c.NativeFieldInfoPtr___9__1_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ModifiableValue<T, TM>.OnValueChangedDelegate>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ModifiableValue<T, TM>.__c.NativeFieldInfoPtr___9__1_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400E604 RID: 58884
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x0400E605 RID: 58885
			private static readonly IntPtr NativeFieldInfoPtr___9__1_0;

			// Token: 0x0400E606 RID: 58886
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400E607 RID: 58887
			private static readonly IntPtr NativeMethodInfoPtr___ctor_b__1_0_Internal_Void_T_T_0;
		}
	}
}
