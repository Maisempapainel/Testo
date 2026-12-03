using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace Il2CppMonomiPark.KFC
{
	// Token: 0x0200032F RID: 815
	public class IGroundedStateProvider : Il2CppObjectBase
	{
		// Token: 0x06004744 RID: 18244 RVA: 0x001C4E40 File Offset: 0x001C3040
		// Note: this type is marked as 'beforefieldinit'.
		static IGroundedStateProvider()
		{
			Il2CppClassPointerStore<IGroundedStateProvider>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.KFC", "IGroundedStateProvider");
			IGroundedStateProvider.NativeMethodInfoPtr_add_OnGroundedStateChanged_Public_Abstract_Virtual_New_add_Void_GroundedStateChangeHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IGroundedStateProvider>.NativeClassPtr, 100673406);
			IGroundedStateProvider.NativeMethodInfoPtr_remove_OnGroundedStateChanged_Public_Abstract_Virtual_New_rem_Void_GroundedStateChangeHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IGroundedStateProvider>.NativeClassPtr, 100673407);
			IGroundedStateProvider.NativeMethodInfoPtr_get_IsGrounded_Public_Abstract_Virtual_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IGroundedStateProvider>.NativeClassPtr, 100673408);
		}

		// Token: 0x06004745 RID: 18245 RVA: 0x001C4EA4 File Offset: 0x001C30A4
		[CallerCount(0)]
		public unsafe virtual void add_OnGroundedStateChanged(IGroundedStateProvider.GroundedStateChangeHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IGroundedStateProvider.NativeMethodInfoPtr_add_OnGroundedStateChanged_Public_Abstract_Virtual_New_add_Void_GroundedStateChangeHandler_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004746 RID: 18246 RVA: 0x001C4EF4 File Offset: 0x001C30F4
		[CallerCount(0)]
		public unsafe virtual void remove_OnGroundedStateChanged(IGroundedStateProvider.GroundedStateChangeHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IGroundedStateProvider.NativeMethodInfoPtr_remove_OnGroundedStateChanged_Public_Abstract_Virtual_New_rem_Void_GroundedStateChangeHandler_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17001685 RID: 5765
		// (get) Token: 0x06004747 RID: 18247 RVA: 0x001C4F44 File Offset: 0x001C3144
		public unsafe virtual bool IsGrounded
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IGroundedStateProvider.NativeMethodInfoPtr_get_IsGrounded_Public_Abstract_Virtual_New_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06004748 RID: 18248 RVA: 0x000262E2 File Offset: 0x000244E2
		public IGroundedStateProvider(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x04002FA7 RID: 12199
		private static readonly IntPtr NativeMethodInfoPtr_add_OnGroundedStateChanged_Public_Abstract_Virtual_New_add_Void_GroundedStateChangeHandler_0;

		// Token: 0x04002FA8 RID: 12200
		private static readonly IntPtr NativeMethodInfoPtr_remove_OnGroundedStateChanged_Public_Abstract_Virtual_New_rem_Void_GroundedStateChangeHandler_0;

		// Token: 0x04002FA9 RID: 12201
		private static readonly IntPtr NativeMethodInfoPtr_get_IsGrounded_Public_Abstract_Virtual_New_get_Boolean_0;

		// Token: 0x020012F6 RID: 4854
		public sealed class GroundedStateChangeHandler : MulticastDelegate
		{
			// Token: 0x06016151 RID: 90449 RVA: 0x0054BF88 File Offset: 0x0054A188
			// Note: this type is marked as 'beforefieldinit'.
			static GroundedStateChangeHandler()
			{
				Il2CppClassPointerStore<IGroundedStateProvider.GroundedStateChangeHandler>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<IGroundedStateProvider>.NativeClassPtr, "GroundedStateChangeHandler");
				IGroundedStateProvider.GroundedStateChangeHandler.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IGroundedStateProvider.GroundedStateChangeHandler>.NativeClassPtr, 100673409);
				IGroundedStateProvider.GroundedStateChangeHandler.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_GroundedStateChangeEventInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IGroundedStateProvider.GroundedStateChangeHandler>.NativeClassPtr, 100673410);
				IGroundedStateProvider.GroundedStateChangeHandler.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_GroundedStateChangeEventInfo_AsyncCallback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IGroundedStateProvider.GroundedStateChangeHandler>.NativeClassPtr, 100673411);
				IGroundedStateProvider.GroundedStateChangeHandler.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IGroundedStateProvider.GroundedStateChangeHandler>.NativeClassPtr, 100673412);
			}

			// Token: 0x06016152 RID: 90450 RVA: 0x0054BFFC File Offset: 0x0054A1FC
			[CallerCount(280)]
			[CachedScanResults(RefRangeStart = 47076, RefRangeEnd = 47356, XrefRangeStart = 47076, XrefRangeEnd = 47356, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe GroundedStateChangeHandler(Object @object, IntPtr method) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<IGroundedStateProvider.GroundedStateChangeHandler>.NativeClassPtr))
			{
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IGroundedStateProvider.GroundedStateChangeHandler.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06016153 RID: 90451 RVA: 0x0054C058 File Offset: 0x0054A258
			[CallerCount(0)]
			public unsafe void Invoke(GroundedStateChangeEventInfo eventInfo)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(eventInfo);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IGroundedStateProvider.GroundedStateChangeHandler.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_GroundedStateChangeEventInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06016154 RID: 90452 RVA: 0x0054C09C File Offset: 0x0054A29C
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 7969, RefRangeEnd = 7976, XrefRangeStart = 7969, XrefRangeEnd = 7976, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IAsyncResult BeginInvoke(GroundedStateChangeEventInfo eventInfo, AsyncCallback callback, Object @object)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(eventInfo);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(@object);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IGroundedStateProvider.GroundedStateChangeHandler.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_GroundedStateChangeEventInfo_AsyncCallback_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAsyncResult>(intPtr3) : null;
			}

			// Token: 0x06016155 RID: 90453 RVA: 0x0054C110 File Offset: 0x0054A310
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 7977, RefRangeEnd = 7982, XrefRangeStart = 7977, XrefRangeEnd = 7982, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void EndInvoke(IAsyncResult result)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(result);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IGroundedStateProvider.GroundedStateChangeHandler.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06016156 RID: 90454 RVA: 0x000BBC7D File Offset: 0x000B9E7D
			public GroundedStateChangeHandler(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x06016157 RID: 90455 RVA: 0x000BBC86 File Offset: 0x000B9E86
			public static implicit operator IGroundedStateProvider.GroundedStateChangeHandler(Action<GroundedStateChangeEventInfo> A_0)
			{
				return DelegateSupport.ConvertDelegate<IGroundedStateProvider.GroundedStateChangeHandler>(A_0);
			}

			// Token: 0x06016158 RID: 90456 RVA: 0x000BBC8E File Offset: 0x000B9E8E
			public static IGroundedStateProvider.GroundedStateChangeHandler operator +(IGroundedStateProvider.GroundedStateChangeHandler A_0, IGroundedStateProvider.GroundedStateChangeHandler A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<IGroundedStateProvider.GroundedStateChangeHandler>();
			}

			// Token: 0x06016159 RID: 90457 RVA: 0x000BBC9C File Offset: 0x000B9E9C
			public static IGroundedStateProvider.GroundedStateChangeHandler operator -(IGroundedStateProvider.GroundedStateChangeHandler A_0, IGroundedStateProvider.GroundedStateChangeHandler A_1)
			{
				Delegate result;
				Delegate @delegate = result = Delegate.Remove(A_0, A_1);
				if (@delegate != null)
				{
					result = @delegate.Cast<IGroundedStateProvider.GroundedStateChangeHandler>();
				}
				return result;
			}

			// Token: 0x0400E608 RID: 58888
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x0400E609 RID: 58889
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_GroundedStateChangeEventInfo_0;

			// Token: 0x0400E60A RID: 58890
			private static readonly IntPtr NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_GroundedStateChangeEventInfo_AsyncCallback_Object_0;

			// Token: 0x0400E60B RID: 58891
			private static readonly IntPtr NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0;
		}
	}
}
