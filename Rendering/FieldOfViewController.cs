using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.ScriptedValue;
using Il2CppMonomiPark.SlimeRancher.Player;
using UnityEngine;

namespace Il2CppMonomiPark.Rendering
{
	// Token: 0x02000319 RID: 793
	public class FieldOfViewController : MonoBehaviour
	{
		// Token: 0x060045FD RID: 17917 RVA: 0x001C0060 File Offset: 0x001BE260
		// Note: this type is marked as 'beforefieldinit'.
		static FieldOfViewController()
		{
			Il2CppClassPointerStore<FieldOfViewController>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.Rendering", "FieldOfViewController");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FieldOfViewController>.NativeClassPtr);
			FieldOfViewController.NativeFieldInfoPtr__fieldOfView = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FieldOfViewController>.NativeClassPtr, "_fieldOfView");
			FieldOfViewController.NativeFieldInfoPtr__cam = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FieldOfViewController>.NativeClassPtr, "_cam");
			FieldOfViewController.NativeMethodInfoPtr_Awake_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FieldOfViewController>.NativeClassPtr, 100673249);
			FieldOfViewController.NativeMethodInfoPtr_OnEnable_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FieldOfViewController>.NativeClassPtr, 100673250);
			FieldOfViewController.NativeMethodInfoPtr_UpdateFieldOfView_Private_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FieldOfViewController>.NativeClassPtr, 100673251);
			FieldOfViewController.NativeMethodInfoPtr_OnDisable_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FieldOfViewController>.NativeClassPtr, 100673252);
			FieldOfViewController.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FieldOfViewController>.NativeClassPtr, 100673253);
		}

		// Token: 0x060045FE RID: 17918 RVA: 0x001C011C File Offset: 0x001BE31C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 118728, XrefRangeEnd = 118735, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Awake()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FieldOfViewController.NativeMethodInfoPtr_Awake_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060045FF RID: 17919 RVA: 0x001C0150 File Offset: 0x001BE350
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 118735, XrefRangeEnd = 118751, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnEnable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FieldOfViewController.NativeMethodInfoPtr_OnEnable_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004600 RID: 17920 RVA: 0x001C0184 File Offset: 0x001BE384
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 118751, XrefRangeEnd = 118755, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateFieldOfView(float fov)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref fov;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FieldOfViewController.NativeMethodInfoPtr_UpdateFieldOfView_Private_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004601 RID: 17921 RVA: 0x001C01C4 File Offset: 0x001BE3C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 118755, XrefRangeEnd = 118765, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDisable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FieldOfViewController.NativeMethodInfoPtr_OnDisable_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004602 RID: 17922 RVA: 0x001C01F8 File Offset: 0x001BE3F8
		[CallerCount(391)]
		[CachedScanResults(RefRangeStart = 1566, RefRangeEnd = 1957, XrefRangeStart = 1566, XrefRangeEnd = 1957, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe FieldOfViewController() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FieldOfViewController>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FieldOfViewController.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004603 RID: 17923 RVA: 0x00025A90 File Offset: 0x00023C90
		public FieldOfViewController(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17001617 RID: 5655
		// (get) Token: 0x06004604 RID: 17924 RVA: 0x001C0234 File Offset: 0x001BE434
		// (set) Token: 0x06004605 RID: 17925 RVA: 0x00025A99 File Offset: 0x00023C99
		public unsafe ScriptedFloat _fieldOfView
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FieldOfViewController.NativeFieldInfoPtr__fieldOfView);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ScriptedFloat>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FieldOfViewController.NativeFieldInfoPtr__fieldOfView), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001618 RID: 5656
		// (get) Token: 0x06004606 RID: 17926 RVA: 0x001C0264 File Offset: 0x001BE464
		// (set) Token: 0x06004607 RID: 17927 RVA: 0x00025AB8 File Offset: 0x00023CB8
		public unsafe IPlayerCameraController _cam
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FieldOfViewController.NativeFieldInfoPtr__cam);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IPlayerCameraController>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FieldOfViewController.NativeFieldInfoPtr__cam), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04002ECF RID: 11983
		private static readonly IntPtr NativeFieldInfoPtr__fieldOfView;

		// Token: 0x04002ED0 RID: 11984
		private static readonly IntPtr NativeFieldInfoPtr__cam;

		// Token: 0x04002ED1 RID: 11985
		private static readonly IntPtr NativeMethodInfoPtr_Awake_Private_Void_0;

		// Token: 0x04002ED2 RID: 11986
		private static readonly IntPtr NativeMethodInfoPtr_OnEnable_Private_Void_0;

		// Token: 0x04002ED3 RID: 11987
		private static readonly IntPtr NativeMethodInfoPtr_UpdateFieldOfView_Private_Void_Single_0;

		// Token: 0x04002ED4 RID: 11988
		private static readonly IntPtr NativeMethodInfoPtr_OnDisable_Private_Void_0;

		// Token: 0x04002ED5 RID: 11989
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
