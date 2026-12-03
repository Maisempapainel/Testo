using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.ScriptedValue;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;

namespace Il2CppMonomiPark.Rendering
{
	// Token: 0x0200031B RID: 795
	public class GammaController : MonoBehaviour
	{
		// Token: 0x0600460F RID: 17935 RVA: 0x001C03EC File Offset: 0x001BE5EC
		// Note: this type is marked as 'beforefieldinit'.
		static GammaController()
		{
			Il2CppClassPointerStore<GammaController>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.Rendering", "GammaController");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GammaController>.NativeClassPtr);
			GammaController.NativeFieldInfoPtr_RenderingVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GammaController>.NativeClassPtr, "RenderingVolume");
			GammaController.NativeFieldInfoPtr__gamma = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GammaController>.NativeClassPtr, "_gamma");
			GammaController.NativeFieldInfoPtr__liftGammaGain = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GammaController>.NativeClassPtr, "_liftGammaGain");
			GammaController.NativeFieldInfoPtr__gammaFactor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GammaController>.NativeClassPtr, "_gammaFactor");
			GammaController.NativeMethodInfoPtr_OnEnable_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GammaController>.NativeClassPtr, 100673257);
			GammaController.NativeMethodInfoPtr_UpdateGamma_Private_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GammaController>.NativeClassPtr, 100673258);
			GammaController.NativeMethodInfoPtr_OnDisable_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GammaController>.NativeClassPtr, 100673259);
			GammaController.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GammaController>.NativeClassPtr, 100673260);
		}

		// Token: 0x06004610 RID: 17936 RVA: 0x001C04BC File Offset: 0x001BE6BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 118776, XrefRangeEnd = 118795, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnEnable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GammaController.NativeMethodInfoPtr_OnEnable_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004611 RID: 17937 RVA: 0x001C04F0 File Offset: 0x001BE6F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 118795, XrefRangeEnd = 118802, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateGamma(float gammaVal)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref gammaVal;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GammaController.NativeMethodInfoPtr_UpdateGamma_Private_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004612 RID: 17938 RVA: 0x001C0530 File Offset: 0x001BE730
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 118802, XrefRangeEnd = 118812, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDisable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GammaController.NativeMethodInfoPtr_OnDisable_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004613 RID: 17939 RVA: 0x001C0564 File Offset: 0x001BE764
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GammaController() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GammaController>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GammaController.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004614 RID: 17940 RVA: 0x00025AFB File Offset: 0x00023CFB
		public GammaController(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x1700161A RID: 5658
		// (get) Token: 0x06004615 RID: 17941 RVA: 0x001C05A0 File Offset: 0x001BE7A0
		// (set) Token: 0x06004616 RID: 17942 RVA: 0x00025B04 File Offset: 0x00023D04
		public unsafe Volume RenderingVolume
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GammaController.NativeFieldInfoPtr_RenderingVolume);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Volume>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GammaController.NativeFieldInfoPtr_RenderingVolume), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700161B RID: 5659
		// (get) Token: 0x06004617 RID: 17943 RVA: 0x001C05D0 File Offset: 0x001BE7D0
		// (set) Token: 0x06004618 RID: 17944 RVA: 0x00025B23 File Offset: 0x00023D23
		public unsafe ScriptedFloat _gamma
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GammaController.NativeFieldInfoPtr__gamma);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ScriptedFloat>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GammaController.NativeFieldInfoPtr__gamma), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700161C RID: 5660
		// (get) Token: 0x06004619 RID: 17945 RVA: 0x001C0600 File Offset: 0x001BE800
		// (set) Token: 0x0600461A RID: 17946 RVA: 0x00025B42 File Offset: 0x00023D42
		public unsafe LiftGammaGain _liftGammaGain
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GammaController.NativeFieldInfoPtr__liftGammaGain);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LiftGammaGain>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GammaController.NativeFieldInfoPtr__liftGammaGain), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700161D RID: 5661
		// (get) Token: 0x0600461B RID: 17947 RVA: 0x001C0630 File Offset: 0x001BE830
		// (set) Token: 0x0600461C RID: 17948 RVA: 0x00025B61 File Offset: 0x00023D61
		public unsafe float _gammaFactor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GammaController.NativeFieldInfoPtr__gammaFactor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GammaController.NativeFieldInfoPtr__gammaFactor)) = value;
			}
		}

		// Token: 0x04002EDA RID: 11994
		private static readonly IntPtr NativeFieldInfoPtr_RenderingVolume;

		// Token: 0x04002EDB RID: 11995
		private static readonly IntPtr NativeFieldInfoPtr__gamma;

		// Token: 0x04002EDC RID: 11996
		private static readonly IntPtr NativeFieldInfoPtr__liftGammaGain;

		// Token: 0x04002EDD RID: 11997
		private static readonly IntPtr NativeFieldInfoPtr__gammaFactor;

		// Token: 0x04002EDE RID: 11998
		private static readonly IntPtr NativeMethodInfoPtr_OnEnable_Private_Void_0;

		// Token: 0x04002EDF RID: 11999
		private static readonly IntPtr NativeMethodInfoPtr_UpdateGamma_Private_Void_Single_0;

		// Token: 0x04002EE0 RID: 12000
		private static readonly IntPtr NativeMethodInfoPtr_OnDisable_Private_Void_0;

		// Token: 0x04002EE1 RID: 12001
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
