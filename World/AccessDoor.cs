using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.DataModel;
using Il2CppMonomiPark.SlimeRancher.Event;
using Il2CppSystem;
using Il2CppSystem.Collections;
using UnityEngine;

namespace Il2CppMonomiPark.World
{
	// Token: 0x020002FD RID: 765
	public class AccessDoor : IdHandler
	{
		// Token: 0x060044ED RID: 17645 RVA: 0x001BC5F8 File Offset: 0x001BA7F8
		// Note: this type is marked as 'beforefieldinit'.
		static AccessDoor()
		{
			Il2CppClassPointerStore<AccessDoor>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.World", "AccessDoor");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AccessDoor>.NativeClassPtr);
			AccessDoor.NativeFieldInfoPtr_LinkedDoors = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AccessDoor>.NativeClassPtr, "LinkedDoors");
			AccessDoor.NativeFieldInfoPtr_OpenCue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AccessDoor>.NativeClassPtr, "OpenCue");
			AccessDoor.NativeFieldInfoPtr_OpenCueDelay = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AccessDoor>.NativeClassPtr, "OpenCueDelay");
			AccessDoor.NativeFieldInfoPtr_OnUnlockedEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AccessDoor>.NativeClassPtr, "OnUnlockedEvent");
			AccessDoor.NativeFieldInfoPtr_ExternalAnimators = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AccessDoor>.NativeClassPtr, "ExternalAnimators");
			AccessDoor.NativeFieldInfoPtr_DeactivateOnImmediateOpen = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AccessDoor>.NativeClassPtr, "DeactivateOnImmediateOpen");
			AccessDoor.NativeFieldInfoPtr__animOpenId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AccessDoor>.NativeClassPtr, "_animOpenId");
			AccessDoor.NativeFieldInfoPtr__animOpenImmediateId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AccessDoor>.NativeClassPtr, "_animOpenImmediateId");
			AccessDoor.NativeFieldInfoPtr__model = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AccessDoor>.NativeClassPtr, "_model");
			AccessDoor.NativeFieldInfoPtr__updateRequest = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AccessDoor>.NativeClassPtr, "_updateRequest");
			AccessDoor.NativeFieldInfoPtr__updateRequestImmediate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AccessDoor>.NativeClassPtr, "_updateRequestImmediate");
			AccessDoor.NativeMethodInfoPtr_Awake_Public_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AccessDoor>.NativeClassPtr, 100673102);
			AccessDoor.NativeMethodInfoPtr_OnDestroy_Public_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AccessDoor>.NativeClassPtr, 100673103);
			AccessDoor.NativeMethodInfoPtr_OnEnable_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AccessDoor>.NativeClassPtr, 100673104);
			AccessDoor.NativeMethodInfoPtr_InitModel_Public_Virtual_Final_New_Void_AccessDoorModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AccessDoor>.NativeClassPtr, 100673105);
			AccessDoor.NativeMethodInfoPtr_SetModel_Public_Virtual_Final_New_Void_AccessDoorModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AccessDoor>.NativeClassPtr, 100673106);
			AccessDoor.NativeMethodInfoPtr_get_CurrState_Public_get_State_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AccessDoor>.NativeClassPtr, 100673107);
			AccessDoor.NativeMethodInfoPtr_set_CurrState_Public_set_Void_State_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AccessDoor>.NativeClassPtr, 100673108);
			AccessDoor.NativeMethodInfoPtr_DelayedPlayCue_Public_IEnumerator_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AccessDoor>.NativeClassPtr, 100673109);
			AccessDoor.NativeMethodInfoPtr_ForceUpdate_Private_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AccessDoor>.NativeClassPtr, 100673110);
			AccessDoor.NativeMethodInfoPtr_Update_Public_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AccessDoor>.NativeClassPtr, 100673111);
			AccessDoor.NativeMethodInfoPtr_ForceUpdateBarrierController_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AccessDoor>.NativeClassPtr, 100673112);
			AccessDoor.NativeMethodInfoPtr_ForceUpdateAnimator_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AccessDoor>.NativeClassPtr, 100673113);
			AccessDoor.NativeMethodInfoPtr_IdPrefix_Protected_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AccessDoor>.NativeClassPtr, 100673114);
			AccessDoor.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AccessDoor>.NativeClassPtr, 100673115);
		}

		// Token: 0x060044EE RID: 17646 RVA: 0x001BC81C File Offset: 0x001BAA1C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 117321, XrefRangeEnd = 117347, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Awake()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), AccessDoor.NativeMethodInfoPtr_Awake_Public_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060044EF RID: 17647 RVA: 0x001BC858 File Offset: 0x001BAA58
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 117347, XrefRangeEnd = 117357, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnDestroy()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), AccessDoor.NativeMethodInfoPtr_OnDestroy_Public_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060044F0 RID: 17648 RVA: 0x001BC894 File Offset: 0x001BAA94
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 117357, XrefRangeEnd = 117358, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnEnable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AccessDoor.NativeMethodInfoPtr_OnEnable_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060044F1 RID: 17649 RVA: 0x001BC8C8 File Offset: 0x001BAAC8
		[CallerCount(19222)]
		[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void InitModel(AccessDoorModel model)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(model);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AccessDoor.NativeMethodInfoPtr_InitModel_Public_Virtual_Final_New_Void_AccessDoorModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060044F2 RID: 17650 RVA: 0x001BC90C File Offset: 0x001BAB0C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 117358, XrefRangeEnd = 117360, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void SetModel(AccessDoorModel model)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(model);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AccessDoor.NativeMethodInfoPtr_SetModel_Public_Virtual_Final_New_Void_AccessDoorModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170015E0 RID: 5600
		// (get) Token: 0x060044F3 RID: 17651 RVA: 0x001BC950 File Offset: 0x001BAB50
		// (set) Token: 0x060044F4 RID: 17652 RVA: 0x001BC98C File Offset: 0x001BAB8C
		public unsafe AccessDoor.State CurrState
		{
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 117360, RefRangeEnd = 117365, XrefRangeStart = 117360, XrefRangeEnd = 117360, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AccessDoor.NativeMethodInfoPtr_get_CurrState_Public_get_State_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 117377, RefRangeEnd = 117383, XrefRangeStart = 117365, XrefRangeEnd = 117377, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AccessDoor.NativeMethodInfoPtr_set_CurrState_Public_set_Void_State_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060044F5 RID: 17653 RVA: 0x001BC9CC File Offset: 0x001BABCC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 117383, XrefRangeEnd = 117388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerator DelayedPlayCue(float delay)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref delay;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AccessDoor.NativeMethodInfoPtr_DelayedPlayCue_Public_IEnumerator_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x060044F6 RID: 17654 RVA: 0x001BCA18 File Offset: 0x001BAC18
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 117397, RefRangeEnd = 117400, XrefRangeStart = 117388, XrefRangeEnd = 117397, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ForceUpdate(bool immediate)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref immediate;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AccessDoor.NativeMethodInfoPtr_ForceUpdate_Private_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060044F7 RID: 17655 RVA: 0x001BCA58 File Offset: 0x001BAC58
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 117400, XrefRangeEnd = 117416, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Update()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), AccessDoor.NativeMethodInfoPtr_Update_Public_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060044F8 RID: 17656 RVA: 0x001BCA94 File Offset: 0x001BAC94
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 117433, RefRangeEnd = 117435, XrefRangeStart = 117416, XrefRangeEnd = 117433, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ForceUpdateBarrierController()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AccessDoor.NativeMethodInfoPtr_ForceUpdateBarrierController_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060044F9 RID: 17657 RVA: 0x001BCAC8 File Offset: 0x001BACC8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 117435, XrefRangeEnd = 117450, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ForceUpdateAnimator()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AccessDoor.NativeMethodInfoPtr_ForceUpdateAnimator_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060044FA RID: 17658 RVA: 0x001BCAFC File Offset: 0x001BACFC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 117450, XrefRangeEnd = 117452, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string IdPrefix()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), AccessDoor.NativeMethodInfoPtr_IdPrefix_Protected_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060044FB RID: 17659 RVA: 0x001BCB40 File Offset: 0x001BAD40
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 117452, XrefRangeEnd = 117453, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AccessDoor() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AccessDoor>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AccessDoor.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060044FC RID: 17660 RVA: 0x000251FF File Offset: 0x000233FF
		public AccessDoor(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x170015D5 RID: 5589
		// (get) Token: 0x060044FD RID: 17661 RVA: 0x001BCB7C File Offset: 0x001BAD7C
		// (set) Token: 0x060044FE RID: 17662 RVA: 0x00025208 File Offset: 0x00023408
		public unsafe Il2CppReferenceArray<AccessDoor> LinkedDoors
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AccessDoor.NativeFieldInfoPtr_LinkedDoors);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<AccessDoor>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AccessDoor.NativeFieldInfoPtr_LinkedDoors), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170015D6 RID: 5590
		// (get) Token: 0x060044FF RID: 17663 RVA: 0x001BCBAC File Offset: 0x001BADAC
		// (set) Token: 0x06004500 RID: 17664 RVA: 0x00025227 File Offset: 0x00023427
		public unsafe SECTR_AudioCue OpenCue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AccessDoor.NativeFieldInfoPtr_OpenCue);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SECTR_AudioCue>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AccessDoor.NativeFieldInfoPtr_OpenCue), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170015D7 RID: 5591
		// (get) Token: 0x06004501 RID: 17665 RVA: 0x001BCBDC File Offset: 0x001BADDC
		// (set) Token: 0x06004502 RID: 17666 RVA: 0x00025246 File Offset: 0x00023446
		public unsafe float OpenCueDelay
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AccessDoor.NativeFieldInfoPtr_OpenCueDelay);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AccessDoor.NativeFieldInfoPtr_OpenCueDelay)) = value;
			}
		}

		// Token: 0x170015D8 RID: 5592
		// (get) Token: 0x06004503 RID: 17667 RVA: 0x001BCC04 File Offset: 0x001BAE04
		// (set) Token: 0x06004504 RID: 17668 RVA: 0x00025261 File Offset: 0x00023461
		public unsafe StaticGameEvent OnUnlockedEvent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AccessDoor.NativeFieldInfoPtr_OnUnlockedEvent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<StaticGameEvent>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AccessDoor.NativeFieldInfoPtr_OnUnlockedEvent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170015D9 RID: 5593
		// (get) Token: 0x06004505 RID: 17669 RVA: 0x001BCC34 File Offset: 0x001BAE34
		// (set) Token: 0x06004506 RID: 17670 RVA: 0x00025280 File Offset: 0x00023480
		public unsafe Il2CppReferenceArray<Animator> ExternalAnimators
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AccessDoor.NativeFieldInfoPtr_ExternalAnimators);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Animator>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AccessDoor.NativeFieldInfoPtr_ExternalAnimators), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170015DA RID: 5594
		// (get) Token: 0x06004507 RID: 17671 RVA: 0x001BCC64 File Offset: 0x001BAE64
		// (set) Token: 0x06004508 RID: 17672 RVA: 0x0002529F File Offset: 0x0002349F
		public unsafe Il2CppReferenceArray<GameObject> DeactivateOnImmediateOpen
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AccessDoor.NativeFieldInfoPtr_DeactivateOnImmediateOpen);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<GameObject>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AccessDoor.NativeFieldInfoPtr_DeactivateOnImmediateOpen), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170015DB RID: 5595
		// (get) Token: 0x06004509 RID: 17673 RVA: 0x001BCC94 File Offset: 0x001BAE94
		// (set) Token: 0x0600450A RID: 17674 RVA: 0x000252BE File Offset: 0x000234BE
		public unsafe int _animOpenId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AccessDoor.NativeFieldInfoPtr__animOpenId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AccessDoor.NativeFieldInfoPtr__animOpenId)) = value;
			}
		}

		// Token: 0x170015DC RID: 5596
		// (get) Token: 0x0600450B RID: 17675 RVA: 0x001BCCBC File Offset: 0x001BAEBC
		// (set) Token: 0x0600450C RID: 17676 RVA: 0x000252D9 File Offset: 0x000234D9
		public unsafe int _animOpenImmediateId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AccessDoor.NativeFieldInfoPtr__animOpenImmediateId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AccessDoor.NativeFieldInfoPtr__animOpenImmediateId)) = value;
			}
		}

		// Token: 0x170015DD RID: 5597
		// (get) Token: 0x0600450D RID: 17677 RVA: 0x001BCCE4 File Offset: 0x001BAEE4
		// (set) Token: 0x0600450E RID: 17678 RVA: 0x000252F4 File Offset: 0x000234F4
		public unsafe AccessDoorModel _model
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AccessDoor.NativeFieldInfoPtr__model);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AccessDoorModel>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AccessDoor.NativeFieldInfoPtr__model), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170015DE RID: 5598
		// (get) Token: 0x0600450F RID: 17679 RVA: 0x001BCD14 File Offset: 0x001BAF14
		// (set) Token: 0x06004510 RID: 17680 RVA: 0x00025313 File Offset: 0x00023513
		public unsafe bool _updateRequest
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AccessDoor.NativeFieldInfoPtr__updateRequest);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AccessDoor.NativeFieldInfoPtr__updateRequest)) = value;
			}
		}

		// Token: 0x170015DF RID: 5599
		// (get) Token: 0x06004511 RID: 17681 RVA: 0x001BCD3C File Offset: 0x001BAF3C
		// (set) Token: 0x06004512 RID: 17682 RVA: 0x0002532E File Offset: 0x0002352E
		public unsafe bool _updateRequestImmediate
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AccessDoor.NativeFieldInfoPtr__updateRequestImmediate);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AccessDoor.NativeFieldInfoPtr__updateRequestImmediate)) = value;
			}
		}

		// Token: 0x04002E25 RID: 11813
		private static readonly IntPtr NativeFieldInfoPtr_LinkedDoors;

		// Token: 0x04002E26 RID: 11814
		private static readonly IntPtr NativeFieldInfoPtr_OpenCue;

		// Token: 0x04002E27 RID: 11815
		private static readonly IntPtr NativeFieldInfoPtr_OpenCueDelay;

		// Token: 0x04002E28 RID: 11816
		private static readonly IntPtr NativeFieldInfoPtr_OnUnlockedEvent;

		// Token: 0x04002E29 RID: 11817
		private static readonly IntPtr NativeFieldInfoPtr_ExternalAnimators;

		// Token: 0x04002E2A RID: 11818
		private static readonly IntPtr NativeFieldInfoPtr_DeactivateOnImmediateOpen;

		// Token: 0x04002E2B RID: 11819
		private static readonly IntPtr NativeFieldInfoPtr__animOpenId;

		// Token: 0x04002E2C RID: 11820
		private static readonly IntPtr NativeFieldInfoPtr__animOpenImmediateId;

		// Token: 0x04002E2D RID: 11821
		private static readonly IntPtr NativeFieldInfoPtr__model;

		// Token: 0x04002E2E RID: 11822
		private static readonly IntPtr NativeFieldInfoPtr__updateRequest;

		// Token: 0x04002E2F RID: 11823
		private static readonly IntPtr NativeFieldInfoPtr__updateRequestImmediate;

		// Token: 0x04002E30 RID: 11824
		private static readonly IntPtr NativeMethodInfoPtr_Awake_Public_Virtual_New_Void_0;

		// Token: 0x04002E31 RID: 11825
		private static readonly IntPtr NativeMethodInfoPtr_OnDestroy_Public_Virtual_New_Void_0;

		// Token: 0x04002E32 RID: 11826
		private static readonly IntPtr NativeMethodInfoPtr_OnEnable_Public_Void_0;

		// Token: 0x04002E33 RID: 11827
		private static readonly IntPtr NativeMethodInfoPtr_InitModel_Public_Virtual_Final_New_Void_AccessDoorModel_0;

		// Token: 0x04002E34 RID: 11828
		private static readonly IntPtr NativeMethodInfoPtr_SetModel_Public_Virtual_Final_New_Void_AccessDoorModel_0;

		// Token: 0x04002E35 RID: 11829
		private static readonly IntPtr NativeMethodInfoPtr_get_CurrState_Public_get_State_0;

		// Token: 0x04002E36 RID: 11830
		private static readonly IntPtr NativeMethodInfoPtr_set_CurrState_Public_set_Void_State_0;

		// Token: 0x04002E37 RID: 11831
		private static readonly IntPtr NativeMethodInfoPtr_DelayedPlayCue_Public_IEnumerator_Single_0;

		// Token: 0x04002E38 RID: 11832
		private static readonly IntPtr NativeMethodInfoPtr_ForceUpdate_Private_Void_Boolean_0;

		// Token: 0x04002E39 RID: 11833
		private static readonly IntPtr NativeMethodInfoPtr_Update_Public_Virtual_New_Void_0;

		// Token: 0x04002E3A RID: 11834
		private static readonly IntPtr NativeMethodInfoPtr_ForceUpdateBarrierController_Private_Void_0;

		// Token: 0x04002E3B RID: 11835
		private static readonly IntPtr NativeMethodInfoPtr_ForceUpdateAnimator_Private_Void_0;

		// Token: 0x04002E3C RID: 11836
		private static readonly IntPtr NativeMethodInfoPtr_IdPrefix_Protected_Virtual_String_0;

		// Token: 0x04002E3D RID: 11837
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x020012E7 RID: 4839
		[OriginalName("Assembly-CSharp.dll", "", "State")]
		public enum State
		{
			// Token: 0x0400E5BD RID: 58813
			LOCKED,
			// Token: 0x0400E5BE RID: 58814
			OPEN,
			// Token: 0x0400E5BF RID: 58815
			CLOSED
		}

		// Token: 0x020012E8 RID: 4840
		public class DoorAnimatorUpdater : MonoBehaviour
		{
			// Token: 0x060160DC RID: 90332 RVA: 0x0054A71C File Offset: 0x0054891C
			// Note: this type is marked as 'beforefieldinit'.
			static DoorAnimatorUpdater()
			{
				Il2CppClassPointerStore<AccessDoor.DoorAnimatorUpdater>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<AccessDoor>.NativeClassPtr, "DoorAnimatorUpdater");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AccessDoor.DoorAnimatorUpdater>.NativeClassPtr);
				AccessDoor.DoorAnimatorUpdater.NativeFieldInfoPtr__door = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AccessDoor.DoorAnimatorUpdater>.NativeClassPtr, "_door");
				AccessDoor.DoorAnimatorUpdater.NativeFieldInfoPtr__animOpenId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AccessDoor.DoorAnimatorUpdater>.NativeClassPtr, "_animOpenId");
				AccessDoor.DoorAnimatorUpdater.NativeFieldInfoPtr__updateRequest = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AccessDoor.DoorAnimatorUpdater>.NativeClassPtr, "_updateRequest");
				AccessDoor.DoorAnimatorUpdater.NativeMethodInfoPtr_Init_Public_Void_AccessDoor_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AccessDoor.DoorAnimatorUpdater>.NativeClassPtr, 100673116);
				AccessDoor.DoorAnimatorUpdater.NativeMethodInfoPtr_OnEnable_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AccessDoor.DoorAnimatorUpdater>.NativeClassPtr, 100673117);
				AccessDoor.DoorAnimatorUpdater.NativeMethodInfoPtr_Update_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AccessDoor.DoorAnimatorUpdater>.NativeClassPtr, 100673118);
				AccessDoor.DoorAnimatorUpdater.NativeMethodInfoPtr_ForceUpdate_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AccessDoor.DoorAnimatorUpdater>.NativeClassPtr, 100673119);
				AccessDoor.DoorAnimatorUpdater.NativeMethodInfoPtr_ForceUpdateBarrierController_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AccessDoor.DoorAnimatorUpdater>.NativeClassPtr, 100673120);
				AccessDoor.DoorAnimatorUpdater.NativeMethodInfoPtr_ForceUpdateAnimator_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AccessDoor.DoorAnimatorUpdater>.NativeClassPtr, 100673121);
				AccessDoor.DoorAnimatorUpdater.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AccessDoor.DoorAnimatorUpdater>.NativeClassPtr, 100673122);
			}

			// Token: 0x060160DD RID: 90333 RVA: 0x0054A810 File Offset: 0x00548A10
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 117255, XrefRangeEnd = 117260, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Init(AccessDoor door)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(door);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AccessDoor.DoorAnimatorUpdater.NativeMethodInfoPtr_Init_Public_Void_AccessDoor_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060160DE RID: 90334 RVA: 0x0054A854 File Offset: 0x00548A54
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 117260, XrefRangeEnd = 117261, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void OnEnable()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AccessDoor.DoorAnimatorUpdater.NativeMethodInfoPtr_OnEnable_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060160DF RID: 90335 RVA: 0x0054A888 File Offset: 0x00548A88
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 117261, XrefRangeEnd = 117276, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Update()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AccessDoor.DoorAnimatorUpdater.NativeMethodInfoPtr_Update_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060160E0 RID: 90336 RVA: 0x0054A8BC File Offset: 0x00548ABC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void ForceUpdate()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AccessDoor.DoorAnimatorUpdater.NativeMethodInfoPtr_ForceUpdate_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060160E1 RID: 90337 RVA: 0x0054A8F0 File Offset: 0x00548AF0
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 117290, RefRangeEnd = 117296, XrefRangeStart = 117276, XrefRangeEnd = 117290, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void ForceUpdateBarrierController()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AccessDoor.DoorAnimatorUpdater.NativeMethodInfoPtr_ForceUpdateBarrierController_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060160E2 RID: 90338 RVA: 0x0054A924 File Offset: 0x00548B24
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 117296, XrefRangeEnd = 117310, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void ForceUpdateAnimator()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AccessDoor.DoorAnimatorUpdater.NativeMethodInfoPtr_ForceUpdateAnimator_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060160E3 RID: 90339 RVA: 0x0054A958 File Offset: 0x00548B58
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 117310, XrefRangeEnd = 117311, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe DoorAnimatorUpdater() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AccessDoor.DoorAnimatorUpdater>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AccessDoor.DoorAnimatorUpdater.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060160E4 RID: 90340 RVA: 0x000BB92A File Offset: 0x000B9B2A
			public DoorAnimatorUpdater(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x170072A0 RID: 29344
			// (get) Token: 0x060160E5 RID: 90341 RVA: 0x0054A994 File Offset: 0x00548B94
			// (set) Token: 0x060160E6 RID: 90342 RVA: 0x000BB933 File Offset: 0x000B9B33
			public unsafe AccessDoor _door
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AccessDoor.DoorAnimatorUpdater.NativeFieldInfoPtr__door);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<AccessDoor>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AccessDoor.DoorAnimatorUpdater.NativeFieldInfoPtr__door), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170072A1 RID: 29345
			// (get) Token: 0x060160E7 RID: 90343 RVA: 0x0054A9C4 File Offset: 0x00548BC4
			// (set) Token: 0x060160E8 RID: 90344 RVA: 0x000BB952 File Offset: 0x000B9B52
			public unsafe int _animOpenId
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AccessDoor.DoorAnimatorUpdater.NativeFieldInfoPtr__animOpenId);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AccessDoor.DoorAnimatorUpdater.NativeFieldInfoPtr__animOpenId)) = value;
				}
			}

			// Token: 0x170072A2 RID: 29346
			// (get) Token: 0x060160E9 RID: 90345 RVA: 0x0054A9EC File Offset: 0x00548BEC
			// (set) Token: 0x060160EA RID: 90346 RVA: 0x000BB96D File Offset: 0x000B9B6D
			public unsafe bool _updateRequest
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AccessDoor.DoorAnimatorUpdater.NativeFieldInfoPtr__updateRequest);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AccessDoor.DoorAnimatorUpdater.NativeFieldInfoPtr__updateRequest)) = value;
				}
			}

			// Token: 0x0400E5C0 RID: 58816
			private static readonly IntPtr NativeFieldInfoPtr__door;

			// Token: 0x0400E5C1 RID: 58817
			private static readonly IntPtr NativeFieldInfoPtr__animOpenId;

			// Token: 0x0400E5C2 RID: 58818
			private static readonly IntPtr NativeFieldInfoPtr__updateRequest;

			// Token: 0x0400E5C3 RID: 58819
			private static readonly IntPtr NativeMethodInfoPtr_Init_Public_Void_AccessDoor_0;

			// Token: 0x0400E5C4 RID: 58820
			private static readonly IntPtr NativeMethodInfoPtr_OnEnable_Public_Void_0;

			// Token: 0x0400E5C5 RID: 58821
			private static readonly IntPtr NativeMethodInfoPtr_Update_Public_Void_0;

			// Token: 0x0400E5C6 RID: 58822
			private static readonly IntPtr NativeMethodInfoPtr_ForceUpdate_Public_Void_0;

			// Token: 0x0400E5C7 RID: 58823
			private static readonly IntPtr NativeMethodInfoPtr_ForceUpdateBarrierController_Private_Void_0;

			// Token: 0x0400E5C8 RID: 58824
			private static readonly IntPtr NativeMethodInfoPtr_ForceUpdateAnimator_Private_Void_0;

			// Token: 0x0400E5C9 RID: 58825
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x020012E9 RID: 4841
		[ObfuscatedName("MonomiPark.World.AccessDoor+<DelayedPlayCue>d__21")]
		public sealed class _DelayedPlayCue_d__21 : Il2CppSystem.Object
		{
			// Token: 0x060160EB RID: 90347 RVA: 0x0054AA14 File Offset: 0x00548C14
			// Note: this type is marked as 'beforefieldinit'.
			static _DelayedPlayCue_d__21()
			{
				Il2CppClassPointerStore<AccessDoor._DelayedPlayCue_d__21>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<AccessDoor>.NativeClassPtr, "<DelayedPlayCue>d__21");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AccessDoor._DelayedPlayCue_d__21>.NativeClassPtr);
				AccessDoor._DelayedPlayCue_d__21.NativeFieldInfoPtr___1__state = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AccessDoor._DelayedPlayCue_d__21>.NativeClassPtr, "<>1__state");
				AccessDoor._DelayedPlayCue_d__21.NativeFieldInfoPtr___2__current = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AccessDoor._DelayedPlayCue_d__21>.NativeClassPtr, "<>2__current");
				AccessDoor._DelayedPlayCue_d__21.NativeFieldInfoPtr_delay = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AccessDoor._DelayedPlayCue_d__21>.NativeClassPtr, "delay");
				AccessDoor._DelayedPlayCue_d__21.NativeFieldInfoPtr___4__this = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AccessDoor._DelayedPlayCue_d__21>.NativeClassPtr, "<>4__this");
				AccessDoor._DelayedPlayCue_d__21.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AccessDoor._DelayedPlayCue_d__21>.NativeClassPtr, 100673123);
				AccessDoor._DelayedPlayCue_d__21.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AccessDoor._DelayedPlayCue_d__21>.NativeClassPtr, 100673124);
				AccessDoor._DelayedPlayCue_d__21.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AccessDoor._DelayedPlayCue_d__21>.NativeClassPtr, 100673125);
				AccessDoor._DelayedPlayCue_d__21.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AccessDoor._DelayedPlayCue_d__21>.NativeClassPtr, 100673126);
				AccessDoor._DelayedPlayCue_d__21.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AccessDoor._DelayedPlayCue_d__21>.NativeClassPtr, 100673127);
				AccessDoor._DelayedPlayCue_d__21.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AccessDoor._DelayedPlayCue_d__21>.NativeClassPtr, 100673128);
			}

			// Token: 0x060160EC RID: 90348 RVA: 0x0054AB08 File Offset: 0x00548D08
			[CallerCount(42)]
			[CachedScanResults(RefRangeStart = 8867, RefRangeEnd = 8909, XrefRangeStart = 8867, XrefRangeEnd = 8909, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe _DelayedPlayCue_d__21(int <>1__state) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AccessDoor._DelayedPlayCue_d__21>.NativeClassPtr))
			{
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref <>1__state;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AccessDoor._DelayedPlayCue_d__21.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060160ED RID: 90349 RVA: 0x0054AB50 File Offset: 0x00548D50
			[CallerCount(19222)]
			[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_IDisposable_Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AccessDoor._DelayedPlayCue_d__21.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060160EE RID: 90350 RVA: 0x0054AB84 File Offset: 0x00548D84
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 117311, XrefRangeEnd = 117316, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AccessDoor._DelayedPlayCue_d__21.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x170072A7 RID: 29351
			// (get) Token: 0x060160EF RID: 90351 RVA: 0x0054ABC0 File Offset: 0x00548DC0
			public unsafe Il2CppSystem.Object Current
			{
				[CallerCount(20)]
				[CachedScanResults(RefRangeStart = 60, RefRangeEnd = 80, XrefRangeStart = 60, XrefRangeEnd = 80, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AccessDoor._DelayedPlayCue_d__21.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppSystem.Object>(intPtr3) : null;
				}
			}

			// Token: 0x060160F0 RID: 90352 RVA: 0x0054AC00 File Offset: 0x00548E00
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 117316, XrefRangeEnd = 117321, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Collections_IEnumerator_Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AccessDoor._DelayedPlayCue_d__21.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x170072A8 RID: 29352
			// (get) Token: 0x060160F1 RID: 90353 RVA: 0x0054AC34 File Offset: 0x00548E34
			public unsafe Il2CppSystem.Object Current
			{
				[CallerCount(20)]
				[CachedScanResults(RefRangeStart = 60, RefRangeEnd = 80, XrefRangeStart = 60, XrefRangeEnd = 80, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AccessDoor._DelayedPlayCue_d__21.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppSystem.Object>(intPtr3) : null;
				}
			}

			// Token: 0x060160F2 RID: 90354 RVA: 0x000BB988 File Offset: 0x000B9B88
			public _DelayedPlayCue_d__21(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x170072A3 RID: 29347
			// (get) Token: 0x060160F3 RID: 90355 RVA: 0x0054AC74 File Offset: 0x00548E74
			// (set) Token: 0x060160F4 RID: 90356 RVA: 0x000BB991 File Offset: 0x000B9B91
			public unsafe int __1__state
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AccessDoor._DelayedPlayCue_d__21.NativeFieldInfoPtr___1__state);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AccessDoor._DelayedPlayCue_d__21.NativeFieldInfoPtr___1__state)) = value;
				}
			}

			// Token: 0x170072A4 RID: 29348
			// (get) Token: 0x060160F5 RID: 90357 RVA: 0x0054AC9C File Offset: 0x00548E9C
			// (set) Token: 0x060160F6 RID: 90358 RVA: 0x000BB9AC File Offset: 0x000B9BAC
			public unsafe Il2CppSystem.Object __2__current
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AccessDoor._DelayedPlayCue_d__21.NativeFieldInfoPtr___2__current);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppSystem.Object>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AccessDoor._DelayedPlayCue_d__21.NativeFieldInfoPtr___2__current), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170072A5 RID: 29349
			// (get) Token: 0x060160F7 RID: 90359 RVA: 0x0054ACCC File Offset: 0x00548ECC
			// (set) Token: 0x060160F8 RID: 90360 RVA: 0x000BB9CB File Offset: 0x000B9BCB
			public unsafe float delay
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AccessDoor._DelayedPlayCue_d__21.NativeFieldInfoPtr_delay);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AccessDoor._DelayedPlayCue_d__21.NativeFieldInfoPtr_delay)) = value;
				}
			}

			// Token: 0x170072A6 RID: 29350
			// (get) Token: 0x060160F9 RID: 90361 RVA: 0x0054ACF4 File Offset: 0x00548EF4
			// (set) Token: 0x060160FA RID: 90362 RVA: 0x000BB9E6 File Offset: 0x000B9BE6
			public unsafe AccessDoor __4__this
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AccessDoor._DelayedPlayCue_d__21.NativeFieldInfoPtr___4__this);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<AccessDoor>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AccessDoor._DelayedPlayCue_d__21.NativeFieldInfoPtr___4__this), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400E5CA RID: 58826
			private static readonly IntPtr NativeFieldInfoPtr___1__state;

			// Token: 0x0400E5CB RID: 58827
			private static readonly IntPtr NativeFieldInfoPtr___2__current;

			// Token: 0x0400E5CC RID: 58828
			private static readonly IntPtr NativeFieldInfoPtr_delay;

			// Token: 0x0400E5CD RID: 58829
			private static readonly IntPtr NativeFieldInfoPtr___4__this;

			// Token: 0x0400E5CE RID: 58830
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x0400E5CF RID: 58831
			private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

			// Token: 0x0400E5D0 RID: 58832
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

			// Token: 0x0400E5D1 RID: 58833
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0;

			// Token: 0x0400E5D2 RID: 58834
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

			// Token: 0x0400E5D3 RID: 58835
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;
		}
	}
}
