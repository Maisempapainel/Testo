using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace Il2CppMonomiPark.Controller
{
	// Token: 0x02000342 RID: 834
	public class EmptyRumbleHandler : Object
	{
		// Token: 0x06004966 RID: 18790 RVA: 0x001CC49C File Offset: 0x001CA69C
		// Note: this type is marked as 'beforefieldinit'.
		static EmptyRumbleHandler()
		{
			Il2CppClassPointerStore<EmptyRumbleHandler>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.Controller", "EmptyRumbleHandler");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EmptyRumbleHandler>.NativeClassPtr);
			EmptyRumbleHandler.NativeFieldInfoPtr_enabled = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EmptyRumbleHandler>.NativeClassPtr, "enabled");
			EmptyRumbleHandler.NativeMethodInfoPtr_AddRumble_Public_Virtual_Final_New_Void_Rumble_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EmptyRumbleHandler>.NativeClassPtr, 100673654);
			EmptyRumbleHandler.NativeMethodInfoPtr_DisableRumble_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EmptyRumbleHandler>.NativeClassPtr, 100673655);
			EmptyRumbleHandler.NativeMethodInfoPtr_EnableRumble_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EmptyRumbleHandler>.NativeClassPtr, 100673656);
			EmptyRumbleHandler.NativeMethodInfoPtr_IsRumbleEnabled_Public_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EmptyRumbleHandler>.NativeClassPtr, 100673657);
			EmptyRumbleHandler.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EmptyRumbleHandler>.NativeClassPtr, 100673658);
		}

		// Token: 0x06004967 RID: 18791 RVA: 0x001CC544 File Offset: 0x001CA744
		[CallerCount(19222)]
		[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void AddRumble(Rumble rumble)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(rumble);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EmptyRumbleHandler.NativeMethodInfoPtr_AddRumble_Public_Virtual_Final_New_Void_Rumble_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004968 RID: 18792 RVA: 0x001CC588 File Offset: 0x001CA788
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 120806, RefRangeEnd = 120810, XrefRangeStart = 120806, XrefRangeEnd = 120806, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void DisableRumble()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EmptyRumbleHandler.NativeMethodInfoPtr_DisableRumble_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004969 RID: 18793 RVA: 0x001CC5BC File Offset: 0x001CA7BC
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 120810, RefRangeEnd = 120814, XrefRangeStart = 120810, XrefRangeEnd = 120810, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void EnableRumble()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EmptyRumbleHandler.NativeMethodInfoPtr_EnableRumble_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600496A RID: 18794 RVA: 0x001CC5F0 File Offset: 0x001CA7F0
		[CallerCount(0)]
		public unsafe virtual bool IsRumbleEnabled()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EmptyRumbleHandler.NativeMethodInfoPtr_IsRumbleEnabled_Public_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600496B RID: 18795 RVA: 0x001CC62C File Offset: 0x001CA82C
		[CallerCount(3616)]
		[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe EmptyRumbleHandler() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EmptyRumbleHandler>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EmptyRumbleHandler.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600496C RID: 18796 RVA: 0x000272D0 File Offset: 0x000254D0
		public EmptyRumbleHandler(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17001767 RID: 5991
		// (get) Token: 0x0600496D RID: 18797 RVA: 0x001CC668 File Offset: 0x001CA868
		// (set) Token: 0x0600496E RID: 18798 RVA: 0x000272D9 File Offset: 0x000254D9
		public unsafe bool enabled
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EmptyRumbleHandler.NativeFieldInfoPtr_enabled);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EmptyRumbleHandler.NativeFieldInfoPtr_enabled)) = value;
			}
		}

		// Token: 0x0400311F RID: 12575
		private static readonly IntPtr NativeFieldInfoPtr_enabled;

		// Token: 0x04003120 RID: 12576
		private static readonly IntPtr NativeMethodInfoPtr_AddRumble_Public_Virtual_Final_New_Void_Rumble_0;

		// Token: 0x04003121 RID: 12577
		private static readonly IntPtr NativeMethodInfoPtr_DisableRumble_Public_Virtual_Final_New_Void_0;

		// Token: 0x04003122 RID: 12578
		private static readonly IntPtr NativeMethodInfoPtr_EnableRumble_Public_Virtual_Final_New_Void_0;

		// Token: 0x04003123 RID: 12579
		private static readonly IntPtr NativeMethodInfoPtr_IsRumbleEnabled_Public_Virtual_Final_New_Boolean_0;

		// Token: 0x04003124 RID: 12580
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
