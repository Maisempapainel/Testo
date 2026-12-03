using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.Modifiables;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace Il2CppMonomiPark.UnitPropertySystem
{
	// Token: 0x0200030B RID: 779
	public class UnitPropertyTracker : Object
	{
		// Token: 0x06004591 RID: 17809 RVA: 0x001BE980 File Offset: 0x001BCB80
		// Note: this type is marked as 'beforefieldinit'.
		static UnitPropertyTracker()
		{
			Il2CppClassPointerStore<UnitPropertyTracker>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.UnitPropertySystem", "UnitPropertyTracker");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UnitPropertyTracker>.NativeClassPtr);
			UnitPropertyTracker.NativeFieldInfoPtr__vars = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnitPropertyTracker>.NativeClassPtr, "_vars");
			UnitPropertyTracker.NativeFieldInfoPtr__name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnitPropertyTracker>.NativeClassPtr, "_name");
			UnitPropertyTracker.NativeMethodInfoPtr__ctor_Public_Void_PropertySet_IEnumerable_1_PropertyDefaultOverride_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnitPropertyTracker>.NativeClassPtr, 100673189);
			UnitPropertyTracker.NativeMethodInfoPtr_GetProperty_Public_ModifiableFloat_PropertyDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnitPropertyTracker>.NativeClassPtr, 100673190);
			UnitPropertyTracker.NativeMethodInfoPtr_HasProperty_Public_Boolean_PropertyDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnitPropertyTracker>.NativeClassPtr, 100673191);
			UnitPropertyTracker.NativeMethodInfoPtr_TryGetProperty_Public_Boolean_PropertyDefinition_byref_ModifiableFloat_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnitPropertyTracker>.NativeClassPtr, 100673192);
			UnitPropertyTracker.NativeMethodInfoPtr_DoWithProperty_Public_Void_PropertyDefinition_DoWithPropertyDelegate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnitPropertyTracker>.NativeClassPtr, 100673193);
			UnitPropertyTracker.NativeMethodInfoPtr_GetBooleanPropertyValue_Public_NullableBoolProperty_PropertyDefinition_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnitPropertyTracker>.NativeClassPtr, 100673194);
			UnitPropertyTracker.NativeMethodInfoPtr_GetFloatPropertyValue_Public_NullableFloatProperty_PropertyDefinition_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnitPropertyTracker>.NativeClassPtr, 100673195);
		}

		// Token: 0x06004592 RID: 17810 RVA: 0x001BEA64 File Offset: 0x001BCC64
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 117812, RefRangeEnd = 117813, XrefRangeStart = 117743, XrefRangeEnd = 117812, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UnitPropertyTracker(PropertySet properties, IEnumerable<PropertyDefinition.PropertyDefaultOverride> defaults, string typeName) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UnitPropertyTracker>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(properties);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(defaults);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(typeName);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnitPropertyTracker.NativeMethodInfoPtr__ctor_Public_Void_PropertySet_IEnumerable_1_PropertyDefaultOverride_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004593 RID: 17811 RVA: 0x001BEAD4 File Offset: 0x001BCCD4
		[CallerCount(28)]
		[CachedScanResults(RefRangeStart = 117817, RefRangeEnd = 117845, XrefRangeStart = 117813, XrefRangeEnd = 117817, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ModifiableFloat GetProperty(PropertyDefinition definition)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(definition);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnitPropertyTracker.NativeMethodInfoPtr_GetProperty_Public_ModifiableFloat_PropertyDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ModifiableFloat>(intPtr3) : null;
		}

		// Token: 0x06004594 RID: 17812 RVA: 0x001BEB24 File Offset: 0x001BCD24
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 117850, RefRangeEnd = 117851, XrefRangeStart = 117845, XrefRangeEnd = 117850, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool HasProperty(PropertyDefinition definition)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(definition);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnitPropertyTracker.NativeMethodInfoPtr_HasProperty_Public_Boolean_PropertyDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004595 RID: 17813 RVA: 0x001BEB74 File Offset: 0x001BCD74
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 117851, XrefRangeEnd = 117856, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool TryGetProperty(PropertyDefinition definition, out ModifiableFloat result)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(definition);
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(UnitPropertyTracker.NativeMethodInfoPtr_TryGetProperty_Public_Boolean_PropertyDefinition_byref_ModifiableFloat_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			result = ((intPtr4 == 0) ? null : new ModifiableFloat(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x06004596 RID: 17814 RVA: 0x001BEBE4 File Offset: 0x001BCDE4
		[CallerCount(12)]
		[CachedScanResults(RefRangeStart = 117872, RefRangeEnd = 117884, XrefRangeStart = 117856, XrefRangeEnd = 117872, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DoWithProperty(PropertyDefinition definition, UnitPropertyTracker.DoWithPropertyDelegate callback)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(definition);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnitPropertyTracker.NativeMethodInfoPtr_DoWithProperty_Public_Void_PropertyDefinition_DoWithPropertyDelegate_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004597 RID: 17815 RVA: 0x001BEC38 File Offset: 0x001BCE38
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 117884, XrefRangeEnd = 117906, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe NullableBoolProperty GetBooleanPropertyValue(PropertyDefinition definition, bool defaultValue = false)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(definition);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref defaultValue;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnitPropertyTracker.NativeMethodInfoPtr_GetBooleanPropertyValue_Public_NullableBoolProperty_PropertyDefinition_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<NullableBoolProperty>(intPtr3) : null;
		}

		// Token: 0x06004598 RID: 17816 RVA: 0x001BEC98 File Offset: 0x001BCE98
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 117906, XrefRangeEnd = 117928, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe NullableFloatProperty GetFloatPropertyValue(PropertyDefinition definition, float defaultValue = 0f)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(definition);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref defaultValue;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnitPropertyTracker.NativeMethodInfoPtr_GetFloatPropertyValue_Public_NullableFloatProperty_PropertyDefinition_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<NullableFloatProperty>(intPtr3) : null;
		}

		// Token: 0x06004599 RID: 17817 RVA: 0x000256FB File Offset: 0x000238FB
		public UnitPropertyTracker(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17001601 RID: 5633
		// (get) Token: 0x0600459A RID: 17818 RVA: 0x001BECF8 File Offset: 0x001BCEF8
		// (set) Token: 0x0600459B RID: 17819 RVA: 0x00025704 File Offset: 0x00023904
		public unsafe Dictionary<int, ModifiableFloat> _vars
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnitPropertyTracker.NativeFieldInfoPtr__vars);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<int, ModifiableFloat>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnitPropertyTracker.NativeFieldInfoPtr__vars), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001602 RID: 5634
		// (get) Token: 0x0600459C RID: 17820 RVA: 0x001BED28 File Offset: 0x001BCF28
		// (set) Token: 0x0600459D RID: 17821 RVA: 0x00025723 File Offset: 0x00023923
		public unsafe string _name
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnitPropertyTracker.NativeFieldInfoPtr__name);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnitPropertyTracker.NativeFieldInfoPtr__name), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x04002E8B RID: 11915
		private static readonly IntPtr NativeFieldInfoPtr__vars;

		// Token: 0x04002E8C RID: 11916
		private static readonly IntPtr NativeFieldInfoPtr__name;

		// Token: 0x04002E8D RID: 11917
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_PropertySet_IEnumerable_1_PropertyDefaultOverride_String_0;

		// Token: 0x04002E8E RID: 11918
		private static readonly IntPtr NativeMethodInfoPtr_GetProperty_Public_ModifiableFloat_PropertyDefinition_0;

		// Token: 0x04002E8F RID: 11919
		private static readonly IntPtr NativeMethodInfoPtr_HasProperty_Public_Boolean_PropertyDefinition_0;

		// Token: 0x04002E90 RID: 11920
		private static readonly IntPtr NativeMethodInfoPtr_TryGetProperty_Public_Boolean_PropertyDefinition_byref_ModifiableFloat_0;

		// Token: 0x04002E91 RID: 11921
		private static readonly IntPtr NativeMethodInfoPtr_DoWithProperty_Public_Void_PropertyDefinition_DoWithPropertyDelegate_0;

		// Token: 0x04002E92 RID: 11922
		private static readonly IntPtr NativeMethodInfoPtr_GetBooleanPropertyValue_Public_NullableBoolProperty_PropertyDefinition_Boolean_0;

		// Token: 0x04002E93 RID: 11923
		private static readonly IntPtr NativeMethodInfoPtr_GetFloatPropertyValue_Public_NullableFloatProperty_PropertyDefinition_Single_0;

		// Token: 0x020012ED RID: 4845
		public sealed class DoWithPropertyDelegate : MulticastDelegate
		{
			// Token: 0x06016114 RID: 90388 RVA: 0x0054B11C File Offset: 0x0054931C
			// Note: this type is marked as 'beforefieldinit'.
			static DoWithPropertyDelegate()
			{
				Il2CppClassPointerStore<UnitPropertyTracker.DoWithPropertyDelegate>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<UnitPropertyTracker>.NativeClassPtr, "DoWithPropertyDelegate");
				UnitPropertyTracker.DoWithPropertyDelegate.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnitPropertyTracker.DoWithPropertyDelegate>.NativeClassPtr, 100673196);
				UnitPropertyTracker.DoWithPropertyDelegate.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_ModifiableFloat_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnitPropertyTracker.DoWithPropertyDelegate>.NativeClassPtr, 100673197);
				UnitPropertyTracker.DoWithPropertyDelegate.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_ModifiableFloat_AsyncCallback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnitPropertyTracker.DoWithPropertyDelegate>.NativeClassPtr, 100673198);
				UnitPropertyTracker.DoWithPropertyDelegate.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnitPropertyTracker.DoWithPropertyDelegate>.NativeClassPtr, 100673199);
			}

			// Token: 0x06016115 RID: 90389 RVA: 0x0054B190 File Offset: 0x00549390
			[CallerCount(280)]
			[CachedScanResults(RefRangeStart = 47076, RefRangeEnd = 47356, XrefRangeStart = 47076, XrefRangeEnd = 47356, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe DoWithPropertyDelegate(Object @object, IntPtr method) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UnitPropertyTracker.DoWithPropertyDelegate>.NativeClassPtr))
			{
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnitPropertyTracker.DoWithPropertyDelegate.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06016116 RID: 90390 RVA: 0x0054B1EC File Offset: 0x005493EC
			[CallerCount(0)]
			public unsafe void Invoke(ModifiableFloat runtimeProperty)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(runtimeProperty);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnitPropertyTracker.DoWithPropertyDelegate.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_ModifiableFloat_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06016117 RID: 90391 RVA: 0x0054B230 File Offset: 0x00549430
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 7969, RefRangeEnd = 7976, XrefRangeStart = 7969, XrefRangeEnd = 7976, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IAsyncResult BeginInvoke(ModifiableFloat runtimeProperty, AsyncCallback callback, Object @object)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(runtimeProperty);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(@object);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnitPropertyTracker.DoWithPropertyDelegate.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_ModifiableFloat_AsyncCallback_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAsyncResult>(intPtr3) : null;
			}

			// Token: 0x06016118 RID: 90392 RVA: 0x0054B2A4 File Offset: 0x005494A4
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 7977, RefRangeEnd = 7982, XrefRangeStart = 7977, XrefRangeEnd = 7982, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void EndInvoke(IAsyncResult result)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(result);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnitPropertyTracker.DoWithPropertyDelegate.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06016119 RID: 90393 RVA: 0x000BBAF2 File Offset: 0x000B9CF2
			public DoWithPropertyDelegate(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x0601611A RID: 90394 RVA: 0x000BBAFB File Offset: 0x000B9CFB
			public static implicit operator UnitPropertyTracker.DoWithPropertyDelegate(Action<ModifiableFloat> A_0)
			{
				return DelegateSupport.ConvertDelegate<UnitPropertyTracker.DoWithPropertyDelegate>(A_0);
			}

			// Token: 0x0601611B RID: 90395 RVA: 0x000BBB03 File Offset: 0x000B9D03
			public static UnitPropertyTracker.DoWithPropertyDelegate operator +(UnitPropertyTracker.DoWithPropertyDelegate A_0, UnitPropertyTracker.DoWithPropertyDelegate A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<UnitPropertyTracker.DoWithPropertyDelegate>();
			}

			// Token: 0x0601611C RID: 90396 RVA: 0x000BBB11 File Offset: 0x000B9D11
			public static UnitPropertyTracker.DoWithPropertyDelegate operator -(UnitPropertyTracker.DoWithPropertyDelegate A_0, UnitPropertyTracker.DoWithPropertyDelegate A_1)
			{
				Delegate result;
				Delegate @delegate = result = Delegate.Remove(A_0, A_1);
				if (@delegate != null)
				{
					result = @delegate.Cast<UnitPropertyTracker.DoWithPropertyDelegate>();
				}
				return result;
			}

			// Token: 0x0400E5E4 RID: 58852
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x0400E5E5 RID: 58853
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_ModifiableFloat_0;

			// Token: 0x0400E5E6 RID: 58854
			private static readonly IntPtr NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_ModifiableFloat_AsyncCallback_Object_0;

			// Token: 0x0400E5E7 RID: 58855
			private static readonly IntPtr NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0;
		}
	}
}
