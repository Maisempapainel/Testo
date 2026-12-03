using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem;

namespace Il2CppMonomiPark.CharacterController.Audio
{
	// Token: 0x0200031F RID: 799
	public class IAudioCueInstanceProvider<TAudioCueInstanceType, TAudioCueType> : Il2CppObjectBase
	{
		// Token: 0x0600463D RID: 17981 RVA: 0x001C0B98 File Offset: 0x001BED98
		// Note: this type is marked as 'beforefieldinit'.
		static IAudioCueInstanceProvider()
		{
			Il2CppClassPointerStore<IAudioCueInstanceProvider<TAudioCueInstanceType, TAudioCueType>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.CharacterController.Audio", "IAudioCueInstanceProvider`2"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TAudioCueInstanceType>.NativeClassPtr)),
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TAudioCueType>.NativeClassPtr))
			})).TypeHandle.value);
			IAudioCueInstanceProvider<TAudioCueInstanceType, TAudioCueType>.NativeMethodInfoPtr_Play_Public_Abstract_Virtual_New_TAudioCueInstanceType_TAudioCueType_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IAudioCueInstanceProvider<TAudioCueInstanceType, TAudioCueType>>.NativeClassPtr, 100673270);
			IAudioCueInstanceProvider<TAudioCueInstanceType, TAudioCueType>.NativeMethodInfoPtr_Play_Public_Abstract_Virtual_New_TAudioCueInstanceType_TAudioCueType_Single_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IAudioCueInstanceProvider<TAudioCueInstanceType, TAudioCueType>>.NativeClassPtr, 100673271);
		}

		// Token: 0x0600463E RID: 17982 RVA: 0x001C0C34 File Offset: 0x001BEE34
		[CallerCount(0)]
		public unsafe virtual TAudioCueInstanceType Play(TAudioCueType cue, bool loop = false)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			IntPtr* ptr2 = ptr;
			TAudioCueType ptr4;
			if (!typeof(TAudioCueType).IsValueType)
			{
				TAudioCueType taudioCueType = cue;
				if (!(taudioCueType is string))
				{
					ref TAudioCueType ptr3 = ptr4 = IL2CPP.Il2CppObjectBaseToPtr(taudioCueType as Il2CppObjectBase);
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
					ptr4 = IL2CPP.ManagedStringToIl2Cpp(taudioCueType as string);
				}
			}
			else
			{
				ptr4 = ref cue;
			}
			*ptr2 = ref ptr4;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref loop;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IAudioCueInstanceProvider<TAudioCueInstanceType, TAudioCueType>.NativeMethodInfoPtr_Play_Public_Abstract_Virtual_New_TAudioCueInstanceType_TAudioCueType_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<TAudioCueInstanceType>(intPtr, false, true);
		}

		// Token: 0x0600463F RID: 17983 RVA: 0x001C0CE4 File Offset: 0x001BEEE4
		[CallerCount(0)]
		public unsafe virtual TAudioCueInstanceType Play(TAudioCueType cue, float volumeScalar, bool loop = false)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			IntPtr* ptr2 = ptr;
			TAudioCueType ptr4;
			if (!typeof(TAudioCueType).IsValueType)
			{
				TAudioCueType taudioCueType = cue;
				if (!(taudioCueType is string))
				{
					ref TAudioCueType ptr3 = ptr4 = IL2CPP.Il2CppObjectBaseToPtr(taudioCueType as Il2CppObjectBase);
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
					ptr4 = IL2CPP.ManagedStringToIl2Cpp(taudioCueType as string);
				}
			}
			else
			{
				ptr4 = ref cue;
			}
			*ptr2 = ref ptr4;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref volumeScalar;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref loop;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IAudioCueInstanceProvider<TAudioCueInstanceType, TAudioCueType>.NativeMethodInfoPtr_Play_Public_Abstract_Virtual_New_TAudioCueInstanceType_TAudioCueType_Single_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<TAudioCueInstanceType>(intPtr, false, true);
		}

		// Token: 0x06004640 RID: 17984 RVA: 0x00025C9F File Offset: 0x00023E9F
		public IAudioCueInstanceProvider(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x04002EF3 RID: 12019
		private static readonly IntPtr NativeMethodInfoPtr_Play_Public_Abstract_Virtual_New_TAudioCueInstanceType_TAudioCueType_Boolean_0;

		// Token: 0x04002EF4 RID: 12020
		private static readonly IntPtr NativeMethodInfoPtr_Play_Public_Abstract_Virtual_New_TAudioCueInstanceType_TAudioCueType_Single_Boolean_0;
	}
}
