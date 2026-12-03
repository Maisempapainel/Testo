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
	// Token: 0x02000317 RID: 791
	public class BrightnessController : MonoBehaviour
	{
		// Token: 0x060045E2 RID: 17890 RVA: 0x001BFBC8 File Offset: 0x001BDDC8
		// Note: this type is marked as 'beforefieldinit'.
		static BrightnessController()
		{
			Il2CppClassPointerStore<BrightnessController>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.Rendering", "BrightnessController");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BrightnessController>.NativeClassPtr);
			BrightnessController.NativeFieldInfoPtr_RenderingVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BrightnessController>.NativeClassPtr, "RenderingVolume");
			BrightnessController.NativeFieldInfoPtr__brightness = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BrightnessController>.NativeClassPtr, "_brightness");
			BrightnessController.NativeFieldInfoPtr__liftGammaGain = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BrightnessController>.NativeClassPtr, "_liftGammaGain");
			BrightnessController.NativeFieldInfoPtr__brightnessFactor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BrightnessController>.NativeClassPtr, "_brightnessFactor");
			BrightnessController.NativeMethodInfoPtr_OnEnable_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BrightnessController>.NativeClassPtr, 100673242);
			BrightnessController.NativeMethodInfoPtr_UpdateBrightness_Private_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BrightnessController>.NativeClassPtr, 100673243);
			BrightnessController.NativeMethodInfoPtr_OnDisable_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BrightnessController>.NativeClassPtr, 100673244);
			BrightnessController.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BrightnessController>.NativeClassPtr, 100673245);
		}

		// Token: 0x060045E3 RID: 17891 RVA: 0x001BFC98 File Offset: 0x001BDE98
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 118643, XrefRangeEnd = 118662, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnEnable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BrightnessController.NativeMethodInfoPtr_OnEnable_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060045E4 RID: 17892 RVA: 0x001BFCCC File Offset: 0x001BDECC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 118662, XrefRangeEnd = 118669, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateBrightness(float brightnessVal)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref brightnessVal;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BrightnessController.NativeMethodInfoPtr_UpdateBrightness_Private_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060045E5 RID: 17893 RVA: 0x001BFD0C File Offset: 0x001BDF0C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 118669, XrefRangeEnd = 118679, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDisable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BrightnessController.NativeMethodInfoPtr_OnDisable_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060045E6 RID: 17894 RVA: 0x001BFD40 File Offset: 0x001BDF40
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 118679, XrefRangeEnd = 118680, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe BrightnessController() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BrightnessController>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BrightnessController.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060045E7 RID: 17895 RVA: 0x0002598A File Offset: 0x00023B8A
		public BrightnessController(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x1700160F RID: 5647
		// (get) Token: 0x060045E8 RID: 17896 RVA: 0x001BFD7C File Offset: 0x001BDF7C
		// (set) Token: 0x060045E9 RID: 17897 RVA: 0x00025993 File Offset: 0x00023B93
		public unsafe Volume RenderingVolume
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BrightnessController.NativeFieldInfoPtr_RenderingVolume);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Volume>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BrightnessController.NativeFieldInfoPtr_RenderingVolume), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001610 RID: 5648
		// (get) Token: 0x060045EA RID: 17898 RVA: 0x001BFDAC File Offset: 0x001BDFAC
		// (set) Token: 0x060045EB RID: 17899 RVA: 0x000259B2 File Offset: 0x00023BB2
		public unsafe ScriptedFloat _brightness
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BrightnessController.NativeFieldInfoPtr__brightness);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ScriptedFloat>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BrightnessController.NativeFieldInfoPtr__brightness), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001611 RID: 5649
		// (get) Token: 0x060045EC RID: 17900 RVA: 0x001BFDDC File Offset: 0x001BDFDC
		// (set) Token: 0x060045ED RID: 17901 RVA: 0x000259D1 File Offset: 0x00023BD1
		public unsafe LiftGammaGain _liftGammaGain
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BrightnessController.NativeFieldInfoPtr__liftGammaGain);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LiftGammaGain>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BrightnessController.NativeFieldInfoPtr__liftGammaGain), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001612 RID: 5650
		// (get) Token: 0x060045EE RID: 17902 RVA: 0x001BFE0C File Offset: 0x001BE00C
		// (set) Token: 0x060045EF RID: 17903 RVA: 0x000259F0 File Offset: 0x00023BF0
		public unsafe float _brightnessFactor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BrightnessController.NativeFieldInfoPtr__brightnessFactor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BrightnessController.NativeFieldInfoPtr__brightnessFactor)) = value;
			}
		}

		// Token: 0x04002EC0 RID: 11968
		private static readonly IntPtr NativeFieldInfoPtr_RenderingVolume;

		// Token: 0x04002EC1 RID: 11969
		private static readonly IntPtr NativeFieldInfoPtr__brightness;

		// Token: 0x04002EC2 RID: 11970
		private static readonly IntPtr NativeFieldInfoPtr__liftGammaGain;

		// Token: 0x04002EC3 RID: 11971
		private static readonly IntPtr NativeFieldInfoPtr__brightnessFactor;

		// Token: 0x04002EC4 RID: 11972
		private static readonly IntPtr NativeMethodInfoPtr_OnEnable_Private_Void_0;

		// Token: 0x04002EC5 RID: 11973
		private static readonly IntPtr NativeMethodInfoPtr_UpdateBrightness_Private_Void_Single_0;

		// Token: 0x04002EC6 RID: 11974
		private static readonly IntPtr NativeMethodInfoPtr_OnDisable_Private_Void_0;

		// Token: 0x04002EC7 RID: 11975
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
