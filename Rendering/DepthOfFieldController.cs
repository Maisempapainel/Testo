using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.ScriptedValue;
using Il2CppMonomiPark.SlimeRancher.Rendering;
using UnityEngine.Rendering.HighDefinition;

namespace Il2CppMonomiPark.Rendering
{
	// Token: 0x02000318 RID: 792
	public class DepthOfFieldController : PostProcVolumeWithQualityController<DepthOfField>
	{
		// Token: 0x060045F0 RID: 17904 RVA: 0x001BFE34 File Offset: 0x001BE034
		// Note: this type is marked as 'beforefieldinit'.
		static DepthOfFieldController()
		{
			Il2CppClassPointerStore<DepthOfFieldController>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.Rendering", "DepthOfFieldController");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DepthOfFieldController>.NativeClassPtr);
			DepthOfFieldController.NativeFieldInfoPtr__dofNearStart = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DepthOfFieldController>.NativeClassPtr, "_dofNearStart");
			DepthOfFieldController.NativeFieldInfoPtr__dofNearEnd = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DepthOfFieldController>.NativeClassPtr, "_dofNearEnd");
			DepthOfFieldController.NativeFieldInfoPtr__dofFarStart = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DepthOfFieldController>.NativeClassPtr, "_dofFarStart");
			DepthOfFieldController.NativeFieldInfoPtr__dofFarEnd = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DepthOfFieldController>.NativeClassPtr, "_dofFarEnd");
			DepthOfFieldController.NativeMethodInfoPtr_Start_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DepthOfFieldController>.NativeClassPtr, 100673246);
			DepthOfFieldController.NativeMethodInfoPtr_UpdateDepthOfField_Private_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DepthOfFieldController>.NativeClassPtr, 100673247);
			DepthOfFieldController.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DepthOfFieldController>.NativeClassPtr, 100673248);
		}

		// Token: 0x060045F1 RID: 17905 RVA: 0x001BFEF0 File Offset: 0x001BE0F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 118680, XrefRangeEnd = 118716, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Start()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DepthOfFieldController.NativeMethodInfoPtr_Start_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060045F2 RID: 17906 RVA: 0x001BFF24 File Offset: 0x001BE124
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 118716, XrefRangeEnd = 118725, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateDepthOfField(float updated = 0f)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref updated;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DepthOfFieldController.NativeMethodInfoPtr_UpdateDepthOfField_Private_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060045F3 RID: 17907 RVA: 0x001BFF64 File Offset: 0x001BE164
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 118725, XrefRangeEnd = 118728, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DepthOfFieldController() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DepthOfFieldController>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DepthOfFieldController.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060045F4 RID: 17908 RVA: 0x00025A0B File Offset: 0x00023C0B
		public DepthOfFieldController(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17001613 RID: 5651
		// (get) Token: 0x060045F5 RID: 17909 RVA: 0x001BFFA0 File Offset: 0x001BE1A0
		// (set) Token: 0x060045F6 RID: 17910 RVA: 0x00025A14 File Offset: 0x00023C14
		public unsafe ScriptedFloat _dofNearStart
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DepthOfFieldController.NativeFieldInfoPtr__dofNearStart);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ScriptedFloat>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DepthOfFieldController.NativeFieldInfoPtr__dofNearStart), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001614 RID: 5652
		// (get) Token: 0x060045F7 RID: 17911 RVA: 0x001BFFD0 File Offset: 0x001BE1D0
		// (set) Token: 0x060045F8 RID: 17912 RVA: 0x00025A33 File Offset: 0x00023C33
		public unsafe ScriptedFloat _dofNearEnd
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DepthOfFieldController.NativeFieldInfoPtr__dofNearEnd);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ScriptedFloat>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DepthOfFieldController.NativeFieldInfoPtr__dofNearEnd), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001615 RID: 5653
		// (get) Token: 0x060045F9 RID: 17913 RVA: 0x001C0000 File Offset: 0x001BE200
		// (set) Token: 0x060045FA RID: 17914 RVA: 0x00025A52 File Offset: 0x00023C52
		public unsafe ScriptedFloat _dofFarStart
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DepthOfFieldController.NativeFieldInfoPtr__dofFarStart);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ScriptedFloat>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DepthOfFieldController.NativeFieldInfoPtr__dofFarStart), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001616 RID: 5654
		// (get) Token: 0x060045FB RID: 17915 RVA: 0x001C0030 File Offset: 0x001BE230
		// (set) Token: 0x060045FC RID: 17916 RVA: 0x00025A71 File Offset: 0x00023C71
		public unsafe ScriptedFloat _dofFarEnd
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DepthOfFieldController.NativeFieldInfoPtr__dofFarEnd);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ScriptedFloat>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DepthOfFieldController.NativeFieldInfoPtr__dofFarEnd), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04002EC8 RID: 11976
		private static readonly IntPtr NativeFieldInfoPtr__dofNearStart;

		// Token: 0x04002EC9 RID: 11977
		private static readonly IntPtr NativeFieldInfoPtr__dofNearEnd;

		// Token: 0x04002ECA RID: 11978
		private static readonly IntPtr NativeFieldInfoPtr__dofFarStart;

		// Token: 0x04002ECB RID: 11979
		private static readonly IntPtr NativeFieldInfoPtr__dofFarEnd;

		// Token: 0x04002ECC RID: 11980
		private static readonly IntPtr NativeMethodInfoPtr_Start_Private_Void_0;

		// Token: 0x04002ECD RID: 11981
		private static readonly IntPtr NativeMethodInfoPtr_UpdateDepthOfField_Private_Void_Single_0;

		// Token: 0x04002ECE RID: 11982
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
