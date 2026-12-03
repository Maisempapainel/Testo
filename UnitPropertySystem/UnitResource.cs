using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace Il2CppMonomiPark.UnitPropertySystem
{
	// Token: 0x0200030C RID: 780
	public class UnitResource : Object
	{
		// Token: 0x0600459E RID: 17822 RVA: 0x001BED50 File Offset: 0x001BCF50
		// Note: this type is marked as 'beforefieldinit'.
		static UnitResource()
		{
			Il2CppClassPointerStore<UnitResource>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.UnitPropertySystem", "UnitResource");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UnitResource>.NativeClassPtr);
			UnitResource.NativeFieldInfoPtr__unitResourceValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnitResource>.NativeClassPtr, "_unitResourceValue");
			UnitResource.NativeFieldInfoPtr_OnValueChanged = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnitResource>.NativeClassPtr, "OnValueChanged");
			UnitResource.NativeMethodInfoPtr_get_Value_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnitResource>.NativeClassPtr, 100673200);
			UnitResource.NativeMethodInfoPtr_set_Value_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnitResource>.NativeClassPtr, 100673201);
			UnitResource.NativeMethodInfoPtr_add_OnValueChanged_Public_add_Void_OnValueChangedDelegate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnitResource>.NativeClassPtr, 100673202);
			UnitResource.NativeMethodInfoPtr_remove_OnValueChanged_Public_rem_Void_OnValueChangedDelegate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnitResource>.NativeClassPtr, 100673203);
			UnitResource.NativeMethodInfoPtr__ctor_Public_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnitResource>.NativeClassPtr, 100673204);
		}

		// Token: 0x17001605 RID: 5637
		// (get) Token: 0x0600459F RID: 17823 RVA: 0x001BEE0C File Offset: 0x001BD00C
		// (set) Token: 0x060045A0 RID: 17824 RVA: 0x001BEE48 File Offset: 0x001BD048
		public unsafe float Value
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnitResource.NativeMethodInfoPtr_get_Value_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 118168, RefRangeEnd = 118175, XrefRangeStart = 118168, XrefRangeEnd = 118168, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnitResource.NativeMethodInfoPtr_set_Value_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060045A1 RID: 17825 RVA: 0x001BEE88 File Offset: 0x001BD088
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 118179, RefRangeEnd = 118180, XrefRangeStart = 118175, XrefRangeEnd = 118179, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_OnValueChanged(UnitResource.OnValueChangedDelegate value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnitResource.NativeMethodInfoPtr_add_OnValueChanged_Public_add_Void_OnValueChangedDelegate_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060045A2 RID: 17826 RVA: 0x001BEECC File Offset: 0x001BD0CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 118180, XrefRangeEnd = 118184, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_OnValueChanged(UnitResource.OnValueChangedDelegate value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnitResource.NativeMethodInfoPtr_remove_OnValueChanged_Public_rem_Void_OnValueChangedDelegate_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060045A3 RID: 17827 RVA: 0x001BEF10 File Offset: 0x001BD110
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 118184, XrefRangeEnd = 118203, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UnitResource(float value) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UnitResource>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnitResource.NativeMethodInfoPtr__ctor_Public_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060045A4 RID: 17828 RVA: 0x00025742 File Offset: 0x00023942
		public UnitResource(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17001603 RID: 5635
		// (get) Token: 0x060045A5 RID: 17829 RVA: 0x001BEF58 File Offset: 0x001BD158
		// (set) Token: 0x060045A6 RID: 17830 RVA: 0x0002574B File Offset: 0x0002394B
		public unsafe float _unitResourceValue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnitResource.NativeFieldInfoPtr__unitResourceValue);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnitResource.NativeFieldInfoPtr__unitResourceValue)) = value;
			}
		}

		// Token: 0x17001604 RID: 5636
		// (get) Token: 0x060045A7 RID: 17831 RVA: 0x001BEF80 File Offset: 0x001BD180
		// (set) Token: 0x060045A8 RID: 17832 RVA: 0x00025766 File Offset: 0x00023966
		public unsafe UnitResource.OnValueChangedDelegate OnValueChanged
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnitResource.NativeFieldInfoPtr_OnValueChanged);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnitResource.OnValueChangedDelegate>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnitResource.NativeFieldInfoPtr_OnValueChanged), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04002E94 RID: 11924
		private static readonly IntPtr NativeFieldInfoPtr__unitResourceValue;

		// Token: 0x04002E95 RID: 11925
		private static readonly IntPtr NativeFieldInfoPtr_OnValueChanged;

		// Token: 0x04002E96 RID: 11926
		private static readonly IntPtr NativeMethodInfoPtr_get_Value_Public_get_Single_0;

		// Token: 0x04002E97 RID: 11927
		private static readonly IntPtr NativeMethodInfoPtr_set_Value_Public_set_Void_Single_0;

		// Token: 0x04002E98 RID: 11928
		private static readonly IntPtr NativeMethodInfoPtr_add_OnValueChanged_Public_add_Void_OnValueChangedDelegate_0;

		// Token: 0x04002E99 RID: 11929
		private static readonly IntPtr NativeMethodInfoPtr_remove_OnValueChanged_Public_rem_Void_OnValueChangedDelegate_0;

		// Token: 0x04002E9A RID: 11930
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Single_0;

		// Token: 0x020012EE RID: 4846
		public sealed class OnValueChangedDelegate : MulticastDelegate
		{
			// Token: 0x0601611D RID: 90397 RVA: 0x0054B2E8 File Offset: 0x005494E8
			// Note: this type is marked as 'beforefieldinit'.
			static OnValueChangedDelegate()
			{
				Il2CppClassPointerStore<UnitResource.OnValueChangedDelegate>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<UnitResource>.NativeClassPtr, "OnValueChangedDelegate");
				UnitResource.OnValueChangedDelegate.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnitResource.OnValueChangedDelegate>.NativeClassPtr, 100673205);
				UnitResource.OnValueChangedDelegate.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnitResource.OnValueChangedDelegate>.NativeClassPtr, 100673206);
				UnitResource.OnValueChangedDelegate.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_Single_AsyncCallback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnitResource.OnValueChangedDelegate>.NativeClassPtr, 100673207);
				UnitResource.OnValueChangedDelegate.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnitResource.OnValueChangedDelegate>.NativeClassPtr, 100673208);
			}

			// Token: 0x0601611E RID: 90398 RVA: 0x0054B35C File Offset: 0x0054955C
			[CallerCount(234)]
			[CachedScanResults(RefRangeStart = 117931, RefRangeEnd = 118165, XrefRangeStart = 117928, XrefRangeEnd = 117931, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe OnValueChangedDelegate(Object @object, IntPtr method) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UnitResource.OnValueChangedDelegate>.NativeClassPtr))
			{
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnitResource.OnValueChangedDelegate.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601611F RID: 90399 RVA: 0x0054B3B8 File Offset: 0x005495B8
			[CallerCount(0)]
			public unsafe void Invoke(float value)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnitResource.OnValueChangedDelegate.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06016120 RID: 90400 RVA: 0x0054B3F8 File Offset: 0x005495F8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 118165, XrefRangeEnd = 118168, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IAsyncResult BeginInvoke(float value, AsyncCallback callback, Object @object)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref value;
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(@object);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnitResource.OnValueChangedDelegate.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_Single_AsyncCallback_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAsyncResult>(intPtr3) : null;
			}

			// Token: 0x06016121 RID: 90401 RVA: 0x0054B468 File Offset: 0x00549668
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 7977, RefRangeEnd = 7982, XrefRangeStart = 7977, XrefRangeEnd = 7982, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void EndInvoke(IAsyncResult result)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(result);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnitResource.OnValueChangedDelegate.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06016122 RID: 90402 RVA: 0x000BBB22 File Offset: 0x000B9D22
			public OnValueChangedDelegate(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x06016123 RID: 90403 RVA: 0x000BBB2B File Offset: 0x000B9D2B
			public static implicit operator UnitResource.OnValueChangedDelegate(Action<float> A_0)
			{
				return DelegateSupport.ConvertDelegate<UnitResource.OnValueChangedDelegate>(A_0);
			}

			// Token: 0x06016124 RID: 90404 RVA: 0x000BBB33 File Offset: 0x000B9D33
			public static UnitResource.OnValueChangedDelegate operator +(UnitResource.OnValueChangedDelegate A_0, UnitResource.OnValueChangedDelegate A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<UnitResource.OnValueChangedDelegate>();
			}

			// Token: 0x06016125 RID: 90405 RVA: 0x000BBB41 File Offset: 0x000B9D41
			public static UnitResource.OnValueChangedDelegate operator -(UnitResource.OnValueChangedDelegate A_0, UnitResource.OnValueChangedDelegate A_1)
			{
				Delegate result;
				Delegate @delegate = result = Delegate.Remove(A_0, A_1);
				if (@delegate != null)
				{
					result = @delegate.Cast<UnitResource.OnValueChangedDelegate>();
				}
				return result;
			}

			// Token: 0x0400E5E8 RID: 58856
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x0400E5E9 RID: 58857
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Single_0;

			// Token: 0x0400E5EA RID: 58858
			private static readonly IntPtr NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_Single_AsyncCallback_Object_0;

			// Token: 0x0400E5EB RID: 58859
			private static readonly IntPtr NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0;
		}

		// Token: 0x020012EF RID: 4847
		[ObfuscatedName("MonomiPark.UnitPropertySystem.UnitResource+<>c")]
		[Serializable]
		public sealed class __c : Object
		{
			// Token: 0x06016126 RID: 90406 RVA: 0x0054B4AC File Offset: 0x005496AC
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<UnitResource.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<UnitResource>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UnitResource.__c>.NativeClassPtr);
				UnitResource.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnitResource.__c>.NativeClassPtr, "<>9");
				UnitResource.__c.NativeFieldInfoPtr___9__8_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnitResource.__c>.NativeClassPtr, "<>9__8_0");
				UnitResource.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnitResource.__c>.NativeClassPtr, 100673210);
				UnitResource.__c.NativeMethodInfoPtr___ctor_b__8_0_Internal_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnitResource.__c>.NativeClassPtr, 100673211);
			}

			// Token: 0x06016127 RID: 90407 RVA: 0x0054B528 File Offset: 0x00549728
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UnitResource.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnitResource.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06016128 RID: 90408 RVA: 0x0054B564 File Offset: 0x00549764
			[CallerCount(19222)]
			[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void __ctor_b__8_0(float <p0>)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref <p0>;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnitResource.__c.NativeMethodInfoPtr___ctor_b__8_0_Internal_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06016129 RID: 90409 RVA: 0x000BBB52 File Offset: 0x000B9D52
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x170072B2 RID: 29362
			// (get) Token: 0x0601612A RID: 90410 RVA: 0x0054B5A4 File Offset: 0x005497A4
			// (set) Token: 0x0601612B RID: 90411 RVA: 0x000BBB5B File Offset: 0x000B9D5B
			public unsafe static UnitResource.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(UnitResource.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnitResource.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(UnitResource.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170072B3 RID: 29363
			// (get) Token: 0x0601612C RID: 90412 RVA: 0x0054B5CC File Offset: 0x005497CC
			// (set) Token: 0x0601612D RID: 90413 RVA: 0x000BBB6D File Offset: 0x000B9D6D
			public unsafe static UnitResource.OnValueChangedDelegate __9__8_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(UnitResource.__c.NativeFieldInfoPtr___9__8_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnitResource.OnValueChangedDelegate>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(UnitResource.__c.NativeFieldInfoPtr___9__8_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400E5EC RID: 58860
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x0400E5ED RID: 58861
			private static readonly IntPtr NativeFieldInfoPtr___9__8_0;

			// Token: 0x0400E5EE RID: 58862
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400E5EF RID: 58863
			private static readonly IntPtr NativeMethodInfoPtr___ctor_b__8_0_Internal_Void_Single_0;
		}
	}
}
