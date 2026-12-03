using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace Il2CppMonomiPark.SlimeRancher.Analytics
{
	// Token: 0x02000DC2 RID: 3522
	public static class AnalyticsUtility : Object
	{
		// Token: 0x060121AD RID: 74157 RVA: 0x0009A4A4 File Offset: 0x000986A4
		// Note: this type is marked as 'beforefieldinit'.
		static AnalyticsUtility()
		{
			Il2CppClassPointerStore<AnalyticsUtility>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Analytics", "AnalyticsUtility");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AnalyticsUtility>.NativeClassPtr);
			AnalyticsUtility.NativeMethodInfoPtr_AnalyticsEventFieldsToDict_Public_Static_Dictionary_2_String_Object_Il2CppReferenceArray_1_IAnalyticsEventField_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnalyticsUtility>.NativeClassPtr, 100699064);
		}

		// Token: 0x060121AE RID: 74158 RVA: 0x0048DC24 File Offset: 0x0048BE24
		[CallerCount(66)]
		[CachedScanResults(RefRangeStart = 362623, RefRangeEnd = 362689, XrefRangeStart = 362606, XrefRangeEnd = 362623, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Dictionary<string, Object> AnalyticsEventFieldsToDict([Optional] Il2CppReferenceArray<IAnalyticsEventField> fields)
		{
			if (fields == null)
			{
				fields = new Il2CppReferenceArray<IAnalyticsEventField>(0L);
			}
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(fields);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnalyticsUtility.NativeMethodInfoPtr_AnalyticsEventFieldsToDict_Public_Static_Dictionary_2_String_Object_Il2CppReferenceArray_1_IAnalyticsEventField_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Dictionary<string, Object>>(intPtr3) : null;
		}

		// Token: 0x060121AF RID: 74159 RVA: 0x0009A4DD File Offset: 0x000986DD
		public static Dictionary<string, Object> AnalyticsEventFieldsToDict(params IAnalyticsEventField[] fields)
		{
			return AnalyticsUtility.AnalyticsEventFieldsToDict(new Il2CppReferenceArray<IAnalyticsEventField>(fields));
		}

		// Token: 0x060121B0 RID: 74160 RVA: 0x0009A4EA File Offset: 0x000986EA
		public AnalyticsUtility(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x0400BC6D RID: 48237
		private static readonly IntPtr NativeMethodInfoPtr_AnalyticsEventFieldsToDict_Public_Static_Dictionary_2_String_Object_Il2CppReferenceArray_1_IAnalyticsEventField_0;
	}
}
