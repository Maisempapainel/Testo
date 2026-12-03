using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppMonomiPark.Modifiables;

namespace Il2CppMonomiPark.UnitPropertySystem
{
	// Token: 0x02000301 RID: 769
	public class NullableFloatProperty : NullableProperty<float>
	{
		// Token: 0x06004521 RID: 17697 RVA: 0x001BD0FC File Offset: 0x001BB2FC
		// Note: this type is marked as 'beforefieldinit'.
		static NullableFloatProperty()
		{
			Il2CppClassPointerStore<NullableFloatProperty>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.UnitPropertySystem", "NullableFloatProperty");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NullableFloatProperty>.NativeClassPtr);
			NullableFloatProperty.NativeMethodInfoPtr__ctor_Public_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NullableFloatProperty>.NativeClassPtr, 100673143);
			NullableFloatProperty.NativeMethodInfoPtr__ctor_Public_Void_Single_ModifiableFloat_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NullableFloatProperty>.NativeClassPtr, 100673144);
			NullableFloatProperty.NativeMethodInfoPtr_GetValue_Protected_Virtual_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NullableFloatProperty>.NativeClassPtr, 100673145);
		}

		// Token: 0x06004522 RID: 17698 RVA: 0x001BD168 File Offset: 0x001BB368
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 117481, RefRangeEnd = 117486, XrefRangeStart = 117478, XrefRangeEnd = 117481, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe NullableFloatProperty(float defaultValue) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NullableFloatProperty>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref defaultValue;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NullableFloatProperty.NativeMethodInfoPtr__ctor_Public_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004523 RID: 17699 RVA: 0x001BD1B0 File Offset: 0x001BB3B0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 117486, XrefRangeEnd = 117489, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe NullableFloatProperty(float defaultValue, ModifiableFloat property) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NullableFloatProperty>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref defaultValue;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(property);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NullableFloatProperty.NativeMethodInfoPtr__ctor_Public_Void_Single_ModifiableFloat_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004524 RID: 17700 RVA: 0x001BD20C File Offset: 0x001BB40C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 117489, XrefRangeEnd = 117492, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override float GetValue()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), NullableFloatProperty.NativeMethodInfoPtr_GetValue_Protected_Virtual_Single_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004525 RID: 17701 RVA: 0x0002539D File Offset: 0x0002359D
		public NullableFloatProperty(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x04002E46 RID: 11846
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Single_0;

		// Token: 0x04002E47 RID: 11847
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Single_ModifiableFloat_0;

		// Token: 0x04002E48 RID: 11848
		private static readonly IntPtr NativeMethodInfoPtr_GetValue_Protected_Virtual_Single_0;
	}
}
