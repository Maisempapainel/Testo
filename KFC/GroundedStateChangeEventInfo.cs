using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace Il2CppMonomiPark.KFC
{
	// Token: 0x0200032E RID: 814
	public class GroundedStateChangeEventInfo : Object
	{
		// Token: 0x06004731 RID: 18225 RVA: 0x001C4A40 File Offset: 0x001C2C40
		// Note: this type is marked as 'beforefieldinit'.
		static GroundedStateChangeEventInfo()
		{
			Il2CppClassPointerStore<GroundedStateChangeEventInfo>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.KFC", "GroundedStateChangeEventInfo");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GroundedStateChangeEventInfo>.NativeClassPtr);
			GroundedStateChangeEventInfo.NativeFieldInfoPtr__Grounded_k__BackingField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GroundedStateChangeEventInfo>.NativeClassPtr, "<Grounded>k__BackingField");
			GroundedStateChangeEventInfo.NativeFieldInfoPtr__GroundStable_k__BackingField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GroundedStateChangeEventInfo>.NativeClassPtr, "<GroundStable>k__BackingField");
			GroundedStateChangeEventInfo.NativeFieldInfoPtr__WasGroundStableLastFrame_k__BackingField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GroundedStateChangeEventInfo>.NativeClassPtr, "<WasGroundStableLastFrame>k__BackingField");
			GroundedStateChangeEventInfo.NativeFieldInfoPtr__MaxHeight_k__BackingField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GroundedStateChangeEventInfo>.NativeClassPtr, "<MaxHeight>k__BackingField");
			GroundedStateChangeEventInfo.NativeMethodInfoPtr_get_Grounded_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GroundedStateChangeEventInfo>.NativeClassPtr, 100673397);
			GroundedStateChangeEventInfo.NativeMethodInfoPtr_set_Grounded_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GroundedStateChangeEventInfo>.NativeClassPtr, 100673398);
			GroundedStateChangeEventInfo.NativeMethodInfoPtr_get_GroundStable_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GroundedStateChangeEventInfo>.NativeClassPtr, 100673399);
			GroundedStateChangeEventInfo.NativeMethodInfoPtr_set_GroundStable_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GroundedStateChangeEventInfo>.NativeClassPtr, 100673400);
			GroundedStateChangeEventInfo.NativeMethodInfoPtr_get_WasGroundStableLastFrame_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GroundedStateChangeEventInfo>.NativeClassPtr, 100673401);
			GroundedStateChangeEventInfo.NativeMethodInfoPtr_set_WasGroundStableLastFrame_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GroundedStateChangeEventInfo>.NativeClassPtr, 100673402);
			GroundedStateChangeEventInfo.NativeMethodInfoPtr_get_MaxHeight_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GroundedStateChangeEventInfo>.NativeClassPtr, 100673403);
			GroundedStateChangeEventInfo.NativeMethodInfoPtr_set_MaxHeight_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GroundedStateChangeEventInfo>.NativeClassPtr, 100673404);
			GroundedStateChangeEventInfo.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GroundedStateChangeEventInfo>.NativeClassPtr, 100673405);
		}

		// Token: 0x17001681 RID: 5761
		// (get) Token: 0x06004732 RID: 18226 RVA: 0x001C4B74 File Offset: 0x001C2D74
		// (set) Token: 0x06004733 RID: 18227 RVA: 0x001C4BB0 File Offset: 0x001C2DB0
		public unsafe bool Grounded
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GroundedStateChangeEventInfo.NativeMethodInfoPtr_get_Grounded_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 117561, RefRangeEnd = 117562, XrefRangeStart = 117561, XrefRangeEnd = 117562, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GroundedStateChangeEventInfo.NativeMethodInfoPtr_set_Grounded_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17001682 RID: 5762
		// (get) Token: 0x06004734 RID: 18228 RVA: 0x001C4BF0 File Offset: 0x001C2DF0
		// (set) Token: 0x06004735 RID: 18229 RVA: 0x001C4C2C File Offset: 0x001C2E2C
		public unsafe bool GroundStable
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GroundedStateChangeEventInfo.NativeMethodInfoPtr_get_GroundStable_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GroundedStateChangeEventInfo.NativeMethodInfoPtr_set_GroundStable_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17001683 RID: 5763
		// (get) Token: 0x06004736 RID: 18230 RVA: 0x001C4C6C File Offset: 0x001C2E6C
		// (set) Token: 0x06004737 RID: 18231 RVA: 0x001C4CA8 File Offset: 0x001C2EA8
		public unsafe bool WasGroundStableLastFrame
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GroundedStateChangeEventInfo.NativeMethodInfoPtr_get_WasGroundStableLastFrame_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 119325, RefRangeEnd = 119326, XrefRangeStart = 119325, XrefRangeEnd = 119325, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GroundedStateChangeEventInfo.NativeMethodInfoPtr_set_WasGroundStableLastFrame_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17001684 RID: 5764
		// (get) Token: 0x06004738 RID: 18232 RVA: 0x001C4CE8 File Offset: 0x001C2EE8
		// (set) Token: 0x06004739 RID: 18233 RVA: 0x001C4D24 File Offset: 0x001C2F24
		public unsafe float MaxHeight
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GroundedStateChangeEventInfo.NativeMethodInfoPtr_get_MaxHeight_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 119326, RefRangeEnd = 119329, XrefRangeStart = 119326, XrefRangeEnd = 119326, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GroundedStateChangeEventInfo.NativeMethodInfoPtr_set_MaxHeight_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600473A RID: 18234 RVA: 0x001C4D64 File Offset: 0x001C2F64
		[CallerCount(3616)]
		[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GroundedStateChangeEventInfo() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GroundedStateChangeEventInfo>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GroundedStateChangeEventInfo.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600473B RID: 18235 RVA: 0x0002626D File Offset: 0x0002446D
		public GroundedStateChangeEventInfo(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x1700167D RID: 5757
		// (get) Token: 0x0600473C RID: 18236 RVA: 0x001C4DA0 File Offset: 0x001C2FA0
		// (set) Token: 0x0600473D RID: 18237 RVA: 0x00026276 File Offset: 0x00024476
		public unsafe bool _Grounded_k__BackingField
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GroundedStateChangeEventInfo.NativeFieldInfoPtr__Grounded_k__BackingField);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GroundedStateChangeEventInfo.NativeFieldInfoPtr__Grounded_k__BackingField)) = value;
			}
		}

		// Token: 0x1700167E RID: 5758
		// (get) Token: 0x0600473E RID: 18238 RVA: 0x001C4DC8 File Offset: 0x001C2FC8
		// (set) Token: 0x0600473F RID: 18239 RVA: 0x00026291 File Offset: 0x00024491
		public unsafe bool _GroundStable_k__BackingField
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GroundedStateChangeEventInfo.NativeFieldInfoPtr__GroundStable_k__BackingField);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GroundedStateChangeEventInfo.NativeFieldInfoPtr__GroundStable_k__BackingField)) = value;
			}
		}

		// Token: 0x1700167F RID: 5759
		// (get) Token: 0x06004740 RID: 18240 RVA: 0x001C4DF0 File Offset: 0x001C2FF0
		// (set) Token: 0x06004741 RID: 18241 RVA: 0x000262AC File Offset: 0x000244AC
		public unsafe bool _WasGroundStableLastFrame_k__BackingField
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GroundedStateChangeEventInfo.NativeFieldInfoPtr__WasGroundStableLastFrame_k__BackingField);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GroundedStateChangeEventInfo.NativeFieldInfoPtr__WasGroundStableLastFrame_k__BackingField)) = value;
			}
		}

		// Token: 0x17001680 RID: 5760
		// (get) Token: 0x06004742 RID: 18242 RVA: 0x001C4E18 File Offset: 0x001C3018
		// (set) Token: 0x06004743 RID: 18243 RVA: 0x000262C7 File Offset: 0x000244C7
		public unsafe float _MaxHeight_k__BackingField
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GroundedStateChangeEventInfo.NativeFieldInfoPtr__MaxHeight_k__BackingField);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GroundedStateChangeEventInfo.NativeFieldInfoPtr__MaxHeight_k__BackingField)) = value;
			}
		}

		// Token: 0x04002F9A RID: 12186
		private static readonly IntPtr NativeFieldInfoPtr__Grounded_k__BackingField;

		// Token: 0x04002F9B RID: 12187
		private static readonly IntPtr NativeFieldInfoPtr__GroundStable_k__BackingField;

		// Token: 0x04002F9C RID: 12188
		private static readonly IntPtr NativeFieldInfoPtr__WasGroundStableLastFrame_k__BackingField;

		// Token: 0x04002F9D RID: 12189
		private static readonly IntPtr NativeFieldInfoPtr__MaxHeight_k__BackingField;

		// Token: 0x04002F9E RID: 12190
		private static readonly IntPtr NativeMethodInfoPtr_get_Grounded_Public_get_Boolean_0;

		// Token: 0x04002F9F RID: 12191
		private static readonly IntPtr NativeMethodInfoPtr_set_Grounded_Public_set_Void_Boolean_0;

		// Token: 0x04002FA0 RID: 12192
		private static readonly IntPtr NativeMethodInfoPtr_get_GroundStable_Public_get_Boolean_0;

		// Token: 0x04002FA1 RID: 12193
		private static readonly IntPtr NativeMethodInfoPtr_set_GroundStable_Public_set_Void_Boolean_0;

		// Token: 0x04002FA2 RID: 12194
		private static readonly IntPtr NativeMethodInfoPtr_get_WasGroundStableLastFrame_Public_get_Boolean_0;

		// Token: 0x04002FA3 RID: 12195
		private static readonly IntPtr NativeMethodInfoPtr_set_WasGroundStableLastFrame_Public_set_Void_Boolean_0;

		// Token: 0x04002FA4 RID: 12196
		private static readonly IntPtr NativeMethodInfoPtr_get_MaxHeight_Public_get_Single_0;

		// Token: 0x04002FA5 RID: 12197
		private static readonly IntPtr NativeMethodInfoPtr_set_MaxHeight_Public_set_Void_Single_0;

		// Token: 0x04002FA6 RID: 12198
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
