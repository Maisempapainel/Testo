using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppMonomiPark.Modifiables;

namespace Il2CppMonomiPark.UnitPropertySystem
{
	// Token: 0x02000300 RID: 768
	public class NullableBoolProperty : NullableProperty<bool>
	{
		// Token: 0x0600451C RID: 17692 RVA: 0x001BCFA4 File Offset: 0x001BB1A4
		// Note: this type is marked as 'beforefieldinit'.
		static NullableBoolProperty()
		{
			Il2CppClassPointerStore<NullableBoolProperty>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.UnitPropertySystem", "NullableBoolProperty");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NullableBoolProperty>.NativeClassPtr);
			NullableBoolProperty.NativeMethodInfoPtr__ctor_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NullableBoolProperty>.NativeClassPtr, 100673140);
			NullableBoolProperty.NativeMethodInfoPtr__ctor_Public_Void_Boolean_ModifiableFloat_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NullableBoolProperty>.NativeClassPtr, 100673141);
			NullableBoolProperty.NativeMethodInfoPtr_GetValue_Protected_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NullableBoolProperty>.NativeClassPtr, 100673142);
		}

		// Token: 0x0600451D RID: 17693 RVA: 0x001BD010 File Offset: 0x001BB210
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 117472, RefRangeEnd = 117474, XrefRangeStart = 117469, XrefRangeEnd = 117472, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe NullableBoolProperty(bool defaultValue) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NullableBoolProperty>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref defaultValue;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NullableBoolProperty.NativeMethodInfoPtr__ctor_Public_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600451E RID: 17694 RVA: 0x001BD058 File Offset: 0x001BB258
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 117474, XrefRangeEnd = 117477, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe NullableBoolProperty(bool defaultValue, ModifiableFloat property) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NullableBoolProperty>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref defaultValue;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(property);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NullableBoolProperty.NativeMethodInfoPtr__ctor_Public_Void_Boolean_ModifiableFloat_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600451F RID: 17695 RVA: 0x001BD0B4 File Offset: 0x001BB2B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 117477, XrefRangeEnd = 117478, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool GetValue()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), NullableBoolProperty.NativeMethodInfoPtr_GetValue_Protected_Virtual_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004520 RID: 17696 RVA: 0x00025394 File Offset: 0x00023594
		public NullableBoolProperty(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x04002E43 RID: 11843
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Boolean_0;

		// Token: 0x04002E44 RID: 11844
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Boolean_ModifiableFloat_0;

		// Token: 0x04002E45 RID: 11845
		private static readonly IntPtr NativeMethodInfoPtr_GetValue_Protected_Virtual_Boolean_0;
	}
}
