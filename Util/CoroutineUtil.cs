using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections;

namespace Il2CppMonomiPark.Util
{
	// Token: 0x020002FE RID: 766
	public static class CoroutineUtil : Object
	{
		// Token: 0x06004513 RID: 17683 RVA: 0x00025349 File Offset: 0x00023549
		// Note: this type is marked as 'beforefieldinit'.
		static CoroutineUtil()
		{
			Il2CppClassPointerStore<CoroutineUtil>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.Util", "CoroutineUtil");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CoroutineUtil>.NativeClassPtr);
			CoroutineUtil.NativeMethodInfoPtr_InvokeInNFrames_Public_Static_IEnumerator_Int32_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoroutineUtil>.NativeClassPtr, 100673129);
		}

		// Token: 0x06004514 RID: 17684 RVA: 0x001BCD64 File Offset: 0x001BAF64
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 117464, XrefRangeEnd = 117469, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IEnumerator InvokeInNFrames(int n, Action callback)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref n;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoroutineUtil.NativeMethodInfoPtr_InvokeInNFrames_Public_Static_IEnumerator_Int32_Action_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x06004515 RID: 17685 RVA: 0x00025382 File Offset: 0x00023582
		public CoroutineUtil(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x04002E3E RID: 11838
		private static readonly IntPtr NativeMethodInfoPtr_InvokeInNFrames_Public_Static_IEnumerator_Int32_Action_0;

		// Token: 0x020012EA RID: 4842
		[ObfuscatedName("MonomiPark.Util.CoroutineUtil+<InvokeInNFrames>d__0")]
		public sealed class _InvokeInNFrames_d__0 : Object
		{
			// Token: 0x060160FB RID: 90363 RVA: 0x0054AD24 File Offset: 0x00548F24
			// Note: this type is marked as 'beforefieldinit'.
			static _InvokeInNFrames_d__0()
			{
				Il2CppClassPointerStore<CoroutineUtil._InvokeInNFrames_d__0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<CoroutineUtil>.NativeClassPtr, "<InvokeInNFrames>d__0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CoroutineUtil._InvokeInNFrames_d__0>.NativeClassPtr);
				CoroutineUtil._InvokeInNFrames_d__0.NativeFieldInfoPtr___1__state = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CoroutineUtil._InvokeInNFrames_d__0>.NativeClassPtr, "<>1__state");
				CoroutineUtil._InvokeInNFrames_d__0.NativeFieldInfoPtr___2__current = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CoroutineUtil._InvokeInNFrames_d__0>.NativeClassPtr, "<>2__current");
				CoroutineUtil._InvokeInNFrames_d__0.NativeFieldInfoPtr_n = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CoroutineUtil._InvokeInNFrames_d__0>.NativeClassPtr, "n");
				CoroutineUtil._InvokeInNFrames_d__0.NativeFieldInfoPtr_callback = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CoroutineUtil._InvokeInNFrames_d__0>.NativeClassPtr, "callback");
				CoroutineUtil._InvokeInNFrames_d__0.NativeFieldInfoPtr__i_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CoroutineUtil._InvokeInNFrames_d__0>.NativeClassPtr, "<i>5__2");
				CoroutineUtil._InvokeInNFrames_d__0.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoroutineUtil._InvokeInNFrames_d__0>.NativeClassPtr, 100673130);
				CoroutineUtil._InvokeInNFrames_d__0.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoroutineUtil._InvokeInNFrames_d__0>.NativeClassPtr, 100673131);
				CoroutineUtil._InvokeInNFrames_d__0.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoroutineUtil._InvokeInNFrames_d__0>.NativeClassPtr, 100673132);
				CoroutineUtil._InvokeInNFrames_d__0.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoroutineUtil._InvokeInNFrames_d__0>.NativeClassPtr, 100673133);
				CoroutineUtil._InvokeInNFrames_d__0.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoroutineUtil._InvokeInNFrames_d__0>.NativeClassPtr, 100673134);
				CoroutineUtil._InvokeInNFrames_d__0.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoroutineUtil._InvokeInNFrames_d__0>.NativeClassPtr, 100673135);
			}

			// Token: 0x060160FC RID: 90364 RVA: 0x0054AE2C File Offset: 0x0054902C
			[CallerCount(42)]
			[CachedScanResults(RefRangeStart = 8867, RefRangeEnd = 8909, XrefRangeStart = 8867, XrefRangeEnd = 8909, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe _InvokeInNFrames_d__0(int <>1__state) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CoroutineUtil._InvokeInNFrames_d__0>.NativeClassPtr))
			{
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref <>1__state;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoroutineUtil._InvokeInNFrames_d__0.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060160FD RID: 90365 RVA: 0x0054AE74 File Offset: 0x00549074
			[CallerCount(19222)]
			[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_IDisposable_Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoroutineUtil._InvokeInNFrames_d__0.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060160FE RID: 90366 RVA: 0x0054AEA8 File Offset: 0x005490A8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 117453, XrefRangeEnd = 117459, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoroutineUtil._InvokeInNFrames_d__0.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x170072AE RID: 29358
			// (get) Token: 0x060160FF RID: 90367 RVA: 0x0054AEE4 File Offset: 0x005490E4
			public unsafe Object Current
			{
				[CallerCount(20)]
				[CachedScanResults(RefRangeStart = 60, RefRangeEnd = 80, XrefRangeStart = 60, XrefRangeEnd = 80, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoroutineUtil._InvokeInNFrames_d__0.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}

			// Token: 0x06016100 RID: 90368 RVA: 0x0054AF24 File Offset: 0x00549124
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 117459, XrefRangeEnd = 117464, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Collections_IEnumerator_Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoroutineUtil._InvokeInNFrames_d__0.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x170072AF RID: 29359
			// (get) Token: 0x06016101 RID: 90369 RVA: 0x0054AF58 File Offset: 0x00549158
			public unsafe Object Current
			{
				[CallerCount(20)]
				[CachedScanResults(RefRangeStart = 60, RefRangeEnd = 80, XrefRangeStart = 60, XrefRangeEnd = 80, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoroutineUtil._InvokeInNFrames_d__0.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}

			// Token: 0x06016102 RID: 90370 RVA: 0x000BBA05 File Offset: 0x000B9C05
			public _InvokeInNFrames_d__0(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x170072A9 RID: 29353
			// (get) Token: 0x06016103 RID: 90371 RVA: 0x0054AF98 File Offset: 0x00549198
			// (set) Token: 0x06016104 RID: 90372 RVA: 0x000BBA0E File Offset: 0x000B9C0E
			public unsafe int __1__state
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CoroutineUtil._InvokeInNFrames_d__0.NativeFieldInfoPtr___1__state);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CoroutineUtil._InvokeInNFrames_d__0.NativeFieldInfoPtr___1__state)) = value;
				}
			}

			// Token: 0x170072AA RID: 29354
			// (get) Token: 0x06016105 RID: 90373 RVA: 0x0054AFC0 File Offset: 0x005491C0
			// (set) Token: 0x06016106 RID: 90374 RVA: 0x000BBA29 File Offset: 0x000B9C29
			public unsafe Object __2__current
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CoroutineUtil._InvokeInNFrames_d__0.NativeFieldInfoPtr___2__current);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CoroutineUtil._InvokeInNFrames_d__0.NativeFieldInfoPtr___2__current), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170072AB RID: 29355
			// (get) Token: 0x06016107 RID: 90375 RVA: 0x0054AFF0 File Offset: 0x005491F0
			// (set) Token: 0x06016108 RID: 90376 RVA: 0x000BBA48 File Offset: 0x000B9C48
			public unsafe int n
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CoroutineUtil._InvokeInNFrames_d__0.NativeFieldInfoPtr_n);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CoroutineUtil._InvokeInNFrames_d__0.NativeFieldInfoPtr_n)) = value;
				}
			}

			// Token: 0x170072AC RID: 29356
			// (get) Token: 0x06016109 RID: 90377 RVA: 0x0054B018 File Offset: 0x00549218
			// (set) Token: 0x0601610A RID: 90378 RVA: 0x000BBA63 File Offset: 0x000B9C63
			public unsafe Action callback
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CoroutineUtil._InvokeInNFrames_d__0.NativeFieldInfoPtr_callback);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CoroutineUtil._InvokeInNFrames_d__0.NativeFieldInfoPtr_callback), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170072AD RID: 29357
			// (get) Token: 0x0601610B RID: 90379 RVA: 0x0054B048 File Offset: 0x00549248
			// (set) Token: 0x0601610C RID: 90380 RVA: 0x000BBA82 File Offset: 0x000B9C82
			public unsafe int _i_5__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CoroutineUtil._InvokeInNFrames_d__0.NativeFieldInfoPtr__i_5__2);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CoroutineUtil._InvokeInNFrames_d__0.NativeFieldInfoPtr__i_5__2)) = value;
				}
			}

			// Token: 0x0400E5D4 RID: 58836
			private static readonly IntPtr NativeFieldInfoPtr___1__state;

			// Token: 0x0400E5D5 RID: 58837
			private static readonly IntPtr NativeFieldInfoPtr___2__current;

			// Token: 0x0400E5D6 RID: 58838
			private static readonly IntPtr NativeFieldInfoPtr_n;

			// Token: 0x0400E5D7 RID: 58839
			private static readonly IntPtr NativeFieldInfoPtr_callback;

			// Token: 0x0400E5D8 RID: 58840
			private static readonly IntPtr NativeFieldInfoPtr__i_5__2;

			// Token: 0x0400E5D9 RID: 58841
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x0400E5DA RID: 58842
			private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

			// Token: 0x0400E5DB RID: 58843
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

			// Token: 0x0400E5DC RID: 58844
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0;

			// Token: 0x0400E5DD RID: 58845
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

			// Token: 0x0400E5DE RID: 58846
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;
		}
	}
}
