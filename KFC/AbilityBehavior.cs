using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.Input;
using Il2CppSystem;
using UnityEngine;

namespace Il2CppMonomiPark.KFC
{
	// Token: 0x02000326 RID: 806
	public class AbilityBehavior<T> : Il2CppSystem.Object where T : AbilityData
	{
		// Token: 0x06004681 RID: 18049 RVA: 0x001C2100 File Offset: 0x001C0300
		// Note: this type is marked as 'beforefieldinit'.
		static AbilityBehavior()
		{
			Il2CppClassPointerStore<AbilityBehavior<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.KFC", "AbilityBehavior`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr))
			})).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AbilityBehavior<T>>.NativeClassPtr);
			AbilityBehavior<T>.NativeFieldInfoPtr_AbilityData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AbilityBehavior<T>>.NativeClassPtr, "AbilityData");
			AbilityBehavior<T>.NativeFieldInfoPtr_StartAbilityEventReceived = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AbilityBehavior<T>>.NativeClassPtr, "StartAbilityEventReceived");
			AbilityBehavior<T>.NativeFieldInfoPtr_StopAbilityEventReceived = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AbilityBehavior<T>>.NativeClassPtr, "StopAbilityEventReceived");
			AbilityBehavior<T>.NativeFieldInfoPtr_AbilityStartedEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AbilityBehavior<T>>.NativeClassPtr, "AbilityStartedEvent");
			AbilityBehavior<T>.NativeFieldInfoPtr_AbilityStoppedEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AbilityBehavior<T>>.NativeClassPtr, "AbilityStoppedEvent");
			AbilityBehavior<T>.NativeFieldInfoPtr__IsActive_k__BackingField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AbilityBehavior<T>>.NativeClassPtr, "<IsActive>k__BackingField");
			AbilityBehavior<T>.NativeFieldInfoPtr__PriorityIndex_k__BackingField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AbilityBehavior<T>>.NativeClassPtr, "<PriorityIndex>k__BackingField");
			AbilityBehavior<T>.NativeFieldInfoPtr__MovementAndLookOverride_k__BackingField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AbilityBehavior<T>>.NativeClassPtr, "<MovementAndLookOverride>k__BackingField");
			AbilityBehavior<T>.NativeFieldInfoPtr_CharacterController = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AbilityBehavior<T>>.NativeClassPtr, "CharacterController");
			AbilityBehavior<T>.NativeFieldInfoPtr__activeStartInputEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AbilityBehavior<T>>.NativeClassPtr, "_activeStartInputEvent");
			AbilityBehavior<T>.NativeFieldInfoPtr__activeStopInputEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AbilityBehavior<T>>.NativeClassPtr, "_activeStopInputEvent");
			AbilityBehavior<T>.NativeMethodInfoPtr_add_AbilityStartedEvent_Public_add_Void_EventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AbilityBehavior<T>>.NativeClassPtr, 100673311);
			AbilityBehavior<T>.NativeMethodInfoPtr_remove_AbilityStartedEvent_Public_rem_Void_EventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AbilityBehavior<T>>.NativeClassPtr, 100673312);
			AbilityBehavior<T>.NativeMethodInfoPtr_add_AbilityStoppedEvent_Public_add_Void_EventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AbilityBehavior<T>>.NativeClassPtr, 100673313);
			AbilityBehavior<T>.NativeMethodInfoPtr_remove_AbilityStoppedEvent_Public_rem_Void_EventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AbilityBehavior<T>>.NativeClassPtr, 100673314);
			AbilityBehavior<T>.NativeMethodInfoPtr_get_IsActive_Public_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AbilityBehavior<T>>.NativeClassPtr, 100673315);
			AbilityBehavior<T>.NativeMethodInfoPtr_set_IsActive_Private_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AbilityBehavior<T>>.NativeClassPtr, 100673316);
			AbilityBehavior<T>.NativeMethodInfoPtr_get_IsConcurrent_Public_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AbilityBehavior<T>>.NativeClassPtr, 100673317);
			AbilityBehavior<T>.NativeMethodInfoPtr_get_PriorityIndex_Public_Virtual_Final_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AbilityBehavior<T>>.NativeClassPtr, 100673318);
			AbilityBehavior<T>.NativeMethodInfoPtr_set_PriorityIndex_Public_Virtual_Final_New_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AbilityBehavior<T>>.NativeClassPtr, 100673319);
			AbilityBehavior<T>.NativeMethodInfoPtr_get_StopsOnTeleport_Public_Virtual_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AbilityBehavior<T>>.NativeClassPtr, 100673320);
			AbilityBehavior<T>.NativeMethodInfoPtr_get_MovementAndLookOverride_Public_Virtual_Final_New_get_CharacterMovementAndLookType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AbilityBehavior<T>>.NativeClassPtr, 100673321);
			AbilityBehavior<T>.NativeMethodInfoPtr_set_MovementAndLookOverride_Private_set_Void_CharacterMovementAndLookType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AbilityBehavior<T>>.NativeClassPtr, 100673322);
			AbilityBehavior<T>.NativeMethodInfoPtr__ctor_Protected_Void_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AbilityBehavior<T>>.NativeClassPtr, 100673323);
			AbilityBehavior<T>.NativeMethodInfoPtr_Init_Public_Virtual_New_Void_KFCCharacterController_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AbilityBehavior<T>>.NativeClassPtr, 100673324);
			AbilityBehavior<T>.NativeMethodInfoPtr_OnEnable_Public_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AbilityBehavior<T>>.NativeClassPtr, 100673325);
			AbilityBehavior<T>.NativeMethodInfoPtr_OnDisable_Public_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AbilityBehavior<T>>.NativeClassPtr, 100673326);
			AbilityBehavior<T>.NativeMethodInfoPtr_CanStart_Public_Virtual_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AbilityBehavior<T>>.NativeClassPtr, 100673327);
			AbilityBehavior<T>.NativeMethodInfoPtr_ShouldStop_Public_Virtual_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AbilityBehavior<T>>.NativeClassPtr, 100673328);
			AbilityBehavior<T>.NativeMethodInfoPtr_Start_Public_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AbilityBehavior<T>>.NativeClassPtr, 100673329);
			AbilityBehavior<T>.NativeMethodInfoPtr_Stop_Public_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AbilityBehavior<T>>.NativeClassPtr, 100673330);
			AbilityBehavior<T>.NativeMethodInfoPtr_Update_Public_Virtual_New_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AbilityBehavior<T>>.NativeClassPtr, 100673331);
			AbilityBehavior<T>.NativeMethodInfoPtr_UpdateVelocity_Public_Virtual_New_Void_byref_Vector3_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AbilityBehavior<T>>.NativeClassPtr, 100673332);
			AbilityBehavior<T>.NativeMethodInfoPtr_LateUpdate_Public_Virtual_New_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AbilityBehavior<T>>.NativeClassPtr, 100673333);
			AbilityBehavior<T>.NativeMethodInfoPtr_StartInputEventPerformed_Protected_Virtual_New_Void_InputEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AbilityBehavior<T>>.NativeClassPtr, 100673334);
			AbilityBehavior<T>.NativeMethodInfoPtr_PerformStartInputManually_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AbilityBehavior<T>>.NativeClassPtr, 100673335);
			AbilityBehavior<T>.NativeMethodInfoPtr_PerformStopInputManually_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AbilityBehavior<T>>.NativeClassPtr, 100673336);
			AbilityBehavior<T>.NativeMethodInfoPtr_StopInputEventPerformed_Protected_Virtual_New_Void_InputEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AbilityBehavior<T>>.NativeClassPtr, 100673337);
			AbilityBehavior<T>.NativeMethodInfoPtr_StartInputEventCanceled_Protected_Virtual_New_Void_InputEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AbilityBehavior<T>>.NativeClassPtr, 100673338);
			AbilityBehavior<T>.NativeMethodInfoPtr_StopInputEventCanceled_Protected_Virtual_New_Void_InputEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AbilityBehavior<T>>.NativeClassPtr, 100673339);
			AbilityBehavior<T>.NativeMethodInfoPtr_RegisterInputEvents_Private_Void_InputEvent_InputEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AbilityBehavior<T>>.NativeClassPtr, 100673340);
			AbilityBehavior<T>.NativeMethodInfoPtr_UnregisterInputEvents_Private_Void_InputEvent_InputEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AbilityBehavior<T>>.NativeClassPtr, 100673341);
			AbilityBehavior<T>.NativeMethodInfoPtr_SetActiveInputEvents_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AbilityBehavior<T>>.NativeClassPtr, 100673342);
			AbilityBehavior<T>.NativeMethodInfoPtr_OnInputEventsChanged_Private_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AbilityBehavior<T>>.NativeClassPtr, 100673343);
		}

		// Token: 0x06004682 RID: 18050 RVA: 0x001C24DC File Offset: 0x001C06DC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 119164, RefRangeEnd = 119165, XrefRangeStart = 119160, XrefRangeEnd = 119164, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_AbilityStartedEvent(EventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AbilityBehavior<T>.NativeMethodInfoPtr_add_AbilityStartedEvent_Public_add_Void_EventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004683 RID: 18051 RVA: 0x001C2520 File Offset: 0x001C0720
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 119169, RefRangeEnd = 119170, XrefRangeStart = 119165, XrefRangeEnd = 119169, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_AbilityStartedEvent(EventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AbilityBehavior<T>.NativeMethodInfoPtr_remove_AbilityStartedEvent_Public_rem_Void_EventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004684 RID: 18052 RVA: 0x001C2564 File Offset: 0x001C0764
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 119174, RefRangeEnd = 119175, XrefRangeStart = 119170, XrefRangeEnd = 119174, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_AbilityStoppedEvent(EventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AbilityBehavior<T>.NativeMethodInfoPtr_add_AbilityStoppedEvent_Public_add_Void_EventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004685 RID: 18053 RVA: 0x001C25A8 File Offset: 0x001C07A8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 119179, RefRangeEnd = 119180, XrefRangeStart = 119175, XrefRangeEnd = 119179, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_AbilityStoppedEvent(EventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AbilityBehavior<T>.NativeMethodInfoPtr_remove_AbilityStoppedEvent_Public_rem_Void_EventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x1700163D RID: 5693
		// (get) Token: 0x06004686 RID: 18054 RVA: 0x001C25EC File Offset: 0x001C07EC
		// (set) Token: 0x06004687 RID: 18055 RVA: 0x001C2628 File Offset: 0x001C0828
		public unsafe virtual bool IsActive
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AbilityBehavior<T>.NativeMethodInfoPtr_get_IsActive_Public_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AbilityBehavior<T>.NativeMethodInfoPtr_set_IsActive_Private_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x1700163E RID: 5694
		// (get) Token: 0x06004688 RID: 18056 RVA: 0x001C2668 File Offset: 0x001C0868
		public unsafe virtual bool IsConcurrent
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AbilityBehavior<T>.NativeMethodInfoPtr_get_IsConcurrent_Public_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700163F RID: 5695
		// (get) Token: 0x06004689 RID: 18057 RVA: 0x001C26A4 File Offset: 0x001C08A4
		// (set) Token: 0x0600468A RID: 18058 RVA: 0x001C26E0 File Offset: 0x001C08E0
		public unsafe virtual int PriorityIndex
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 99565, RefRangeEnd = 99566, XrefRangeStart = 99565, XrefRangeEnd = 99566, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AbilityBehavior<T>.NativeMethodInfoPtr_get_PriorityIndex_Public_Virtual_Final_New_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AbilityBehavior<T>.NativeMethodInfoPtr_set_PriorityIndex_Public_Virtual_Final_New_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17001640 RID: 5696
		// (get) Token: 0x0600468B RID: 18059 RVA: 0x001C2720 File Offset: 0x001C0920
		public unsafe virtual bool StopsOnTeleport
		{
			[CallerCount(22)]
			[CachedScanResults(RefRangeStart = 6957, RefRangeEnd = 6979, XrefRangeStart = 6957, XrefRangeEnd = 6979, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), AbilityBehavior<T>.NativeMethodInfoPtr_get_StopsOnTeleport_Public_Virtual_New_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17001641 RID: 5697
		// (get) Token: 0x0600468C RID: 18060 RVA: 0x001C2768 File Offset: 0x001C0968
		// (set) Token: 0x0600468D RID: 18061 RVA: 0x001C27A8 File Offset: 0x001C09A8
		public unsafe virtual CharacterMovementAndLookType MovementAndLookOverride
		{
			[CallerCount(23)]
			[CachedScanResults(RefRangeStart = 46139, RefRangeEnd = 46162, XrefRangeStart = 46139, XrefRangeEnd = 46162, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AbilityBehavior<T>.NativeMethodInfoPtr_get_MovementAndLookOverride_Public_Virtual_Final_New_get_CharacterMovementAndLookType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<CharacterMovementAndLookType>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AbilityBehavior<T>.NativeMethodInfoPtr_set_MovementAndLookOverride_Private_set_Void_CharacterMovementAndLookType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600468E RID: 18062 RVA: 0x001C27EC File Offset: 0x001C09EC
		[CallerCount(445)]
		[CachedScanResults(RefRangeStart = 39416, RefRangeEnd = 39861, XrefRangeStart = 39416, XrefRangeEnd = 39861, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AbilityBehavior(T ability) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AbilityBehavior<T>>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			IntPtr* ptr2 = ptr;
			T ptr4;
			if (!typeof(T).IsValueType)
			{
				T t = ability;
				if (!(t is string))
				{
					ref T ptr3 = ptr4 = IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase);
					if (ref ptr3 != null)
					{
						ptr4 = ref ptr3;
						if (IL2CPP.il2cpp_class_is_valuetype(IL2CPP.il2cpp_object_get_class(ref ptr3)))
						{
							ptr4 = IL2CPP.il2cpp_object_unbox(ref ptr3);
						}
					}
				}
				else
				{
					ptr4 = IL2CPP.ManagedStringToIl2Cpp(t as string);
				}
			}
			else
			{
				ptr4 = ref ability;
			}
			*ptr2 = ref ptr4;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AbilityBehavior<T>.NativeMethodInfoPtr__ctor_Protected_Void_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600468F RID: 18063 RVA: 0x001C2884 File Offset: 0x001C0A84
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 119184, RefRangeEnd = 119185, XrefRangeStart = 119180, XrefRangeEnd = 119184, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Init(KFCCharacterController controller)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(controller);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), AbilityBehavior<T>.NativeMethodInfoPtr_Init_Public_Virtual_New_Void_KFCCharacterController_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004690 RID: 18064 RVA: 0x001C28D4 File Offset: 0x001C0AD4
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 119198, RefRangeEnd = 119201, XrefRangeStart = 119185, XrefRangeEnd = 119198, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnEnable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), AbilityBehavior<T>.NativeMethodInfoPtr_OnEnable_Public_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004691 RID: 18065 RVA: 0x001C2910 File Offset: 0x001C0B10
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 119214, RefRangeEnd = 119217, XrefRangeStart = 119201, XrefRangeEnd = 119214, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnDisable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), AbilityBehavior<T>.NativeMethodInfoPtr_OnDisable_Public_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004692 RID: 18066 RVA: 0x001C294C File Offset: 0x001C0B4C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 119217, RefRangeEnd = 119221, XrefRangeStart = 119217, XrefRangeEnd = 119217, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool CanStart()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), AbilityBehavior<T>.NativeMethodInfoPtr_CanStart_Public_Virtual_New_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004693 RID: 18067 RVA: 0x001C2994 File Offset: 0x001C0B94
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 119221, RefRangeEnd = 119223, XrefRangeStart = 119221, XrefRangeEnd = 119221, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool ShouldStop()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), AbilityBehavior<T>.NativeMethodInfoPtr_ShouldStop_Public_Virtual_New_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004694 RID: 18068 RVA: 0x001C29DC File Offset: 0x001C0BDC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 119223, RefRangeEnd = 119224, XrefRangeStart = 119223, XrefRangeEnd = 119223, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Start()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), AbilityBehavior<T>.NativeMethodInfoPtr_Start_Public_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004695 RID: 18069 RVA: 0x001C2A18 File Offset: 0x001C0C18
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 119224, RefRangeEnd = 119225, XrefRangeStart = 119224, XrefRangeEnd = 119224, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Stop()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), AbilityBehavior<T>.NativeMethodInfoPtr_Stop_Public_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004696 RID: 18070 RVA: 0x001C2A54 File Offset: 0x001C0C54
		[CallerCount(19222)]
		[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Update(float deltaTime)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref deltaTime;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), AbilityBehavior<T>.NativeMethodInfoPtr_Update_Public_Virtual_New_Void_Single_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004697 RID: 18071 RVA: 0x001C2AA0 File Offset: 0x001C0CA0
		[CallerCount(19222)]
		[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void UpdateVelocity(ref Vector3 currentVelocity, float deltaTime)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = &currentVelocity;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref deltaTime;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), AbilityBehavior<T>.NativeMethodInfoPtr_UpdateVelocity_Public_Virtual_New_Void_byref_Vector3_Single_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004698 RID: 18072 RVA: 0x001C2AF8 File Offset: 0x001C0CF8
		[CallerCount(19222)]
		[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void LateUpdate(float deltaTime)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref deltaTime;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), AbilityBehavior<T>.NativeMethodInfoPtr_LateUpdate_Public_Virtual_New_Void_Single_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004699 RID: 18073 RVA: 0x001C2B44 File Offset: 0x001C0D44
		[CallerCount(0)]
		public unsafe virtual void StartInputEventPerformed(InputEventData data)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref data;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), AbilityBehavior<T>.NativeMethodInfoPtr_StartInputEventPerformed_Protected_Virtual_New_Void_InputEventData_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600469A RID: 18074 RVA: 0x001C2B90 File Offset: 0x001C0D90
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 119225, XrefRangeEnd = 119227, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PerformStartInputManually()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AbilityBehavior<T>.NativeMethodInfoPtr_PerformStartInputManually_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600469B RID: 18075 RVA: 0x001C2BC4 File Offset: 0x001C0DC4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 119227, XrefRangeEnd = 119229, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PerformStopInputManually()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AbilityBehavior<T>.NativeMethodInfoPtr_PerformStopInputManually_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600469C RID: 18076 RVA: 0x001C2BF8 File Offset: 0x001C0DF8
		[CallerCount(0)]
		public unsafe virtual void StopInputEventPerformed(InputEventData data)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref data;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), AbilityBehavior<T>.NativeMethodInfoPtr_StopInputEventPerformed_Protected_Virtual_New_Void_InputEventData_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600469D RID: 18077 RVA: 0x001C2C44 File Offset: 0x001C0E44
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 119229, RefRangeEnd = 119230, XrefRangeStart = 119229, XrefRangeEnd = 119229, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void StartInputEventCanceled(InputEventData data)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref data;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), AbilityBehavior<T>.NativeMethodInfoPtr_StartInputEventCanceled_Protected_Virtual_New_Void_InputEventData_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600469E RID: 18078 RVA: 0x001C2C90 File Offset: 0x001C0E90
		[CallerCount(0)]
		public unsafe virtual void StopInputEventCanceled(InputEventData data)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref data;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), AbilityBehavior<T>.NativeMethodInfoPtr_StopInputEventCanceled_Protected_Virtual_New_Void_InputEventData_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600469F RID: 18079 RVA: 0x001C2CDC File Offset: 0x001C0EDC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 119261, RefRangeEnd = 119263, XrefRangeStart = 119230, XrefRangeEnd = 119261, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RegisterInputEvents(InputEvent startInput, InputEvent stopInput)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(startInput);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(stopInput);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AbilityBehavior<T>.NativeMethodInfoPtr_RegisterInputEvents_Private_Void_InputEvent_InputEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060046A0 RID: 18080 RVA: 0x001C2D30 File Offset: 0x001C0F30
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 119294, RefRangeEnd = 119296, XrefRangeStart = 119263, XrefRangeEnd = 119294, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UnregisterInputEvents(InputEvent startInput, InputEvent stopInput)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(startInput);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(stopInput);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AbilityBehavior<T>.NativeMethodInfoPtr_UnregisterInputEvents_Private_Void_InputEvent_InputEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060046A1 RID: 18081 RVA: 0x001C2D84 File Offset: 0x001C0F84
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 119296, XrefRangeEnd = 119308, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetActiveInputEvents()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AbilityBehavior<T>.NativeMethodInfoPtr_SetActiveInputEvents_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060046A2 RID: 18082 RVA: 0x001C2DB8 File Offset: 0x001C0FB8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 119308, XrefRangeEnd = 119311, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnInputEventsChanged(bool val)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref val;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AbilityBehavior<T>.NativeMethodInfoPtr_OnInputEventsChanged_Private_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060046A3 RID: 18083 RVA: 0x00025E19 File Offset: 0x00024019
		public AbilityBehavior(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17001632 RID: 5682
		// (get) Token: 0x060046A4 RID: 18084 RVA: 0x001C2DF8 File Offset: 0x001C0FF8
		// (set) Token: 0x060046A5 RID: 18085 RVA: 0x001C2E20 File Offset: 0x001C1020
		public unsafe T AbilityData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AbilityBehavior<T>.NativeFieldInfoPtr_AbilityData);
				return IL2CPP.PointerToValueGeneric<T>(intPtr, true, false);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr intPtr2 = intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AbilityBehavior<T>.NativeFieldInfoPtr_AbilityData);
				Type typeFromHandle = typeof(T);
				if (!typeFromHandle.IsValueType)
				{
					if (!string.Equals(typeFromHandle.FullName, "System.String"))
					{
						IntPtr intPtr4;
						IntPtr intPtr3 = intPtr4 = IL2CPP.Il2CppObjectBaseToPtr(value as Il2CppObjectBase);
						if (intPtr3 != 0)
						{
							intPtr4 = intPtr3;
							if (IL2CPP.il2cpp_class_is_valuetype(IL2CPP.il2cpp_object_get_class(intPtr3)))
							{
								IntPtr intPtr5 = intPtr3;
								cpblk(intPtr2, IL2CPP.il2cpp_object_unbox(intPtr3), IL2CPP.il2cpp_class_value_size(IL2CPP.il2cpp_object_get_class(intPtr5), (UIntPtr)0));
								return;
							}
						}
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr2, intPtr4);
					}
					else
					{
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr2, IL2CPP.ManagedStringToIl2Cpp(value as string));
					}
				}
				else
				{
					*intPtr2 = value;
				}
			}
		}

		// Token: 0x17001633 RID: 5683
		// (get) Token: 0x060046A6 RID: 18086 RVA: 0x001C2EC8 File Offset: 0x001C10C8
		// (set) Token: 0x060046A7 RID: 18087 RVA: 0x00025E22 File Offset: 0x00024022
		public unsafe bool StartAbilityEventReceived
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AbilityBehavior<T>.NativeFieldInfoPtr_StartAbilityEventReceived);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AbilityBehavior<T>.NativeFieldInfoPtr_StartAbilityEventReceived)) = value;
			}
		}

		// Token: 0x17001634 RID: 5684
		// (get) Token: 0x060046A8 RID: 18088 RVA: 0x001C2EF0 File Offset: 0x001C10F0
		// (set) Token: 0x060046A9 RID: 18089 RVA: 0x00025E3D File Offset: 0x0002403D
		public unsafe bool StopAbilityEventReceived
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AbilityBehavior<T>.NativeFieldInfoPtr_StopAbilityEventReceived);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AbilityBehavior<T>.NativeFieldInfoPtr_StopAbilityEventReceived)) = value;
			}
		}

		// Token: 0x17001635 RID: 5685
		// (get) Token: 0x060046AA RID: 18090 RVA: 0x001C2F18 File Offset: 0x001C1118
		// (set) Token: 0x060046AB RID: 18091 RVA: 0x00025E58 File Offset: 0x00024058
		public unsafe EventHandler AbilityStartedEvent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AbilityBehavior<T>.NativeFieldInfoPtr_AbilityStartedEvent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<EventHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AbilityBehavior<T>.NativeFieldInfoPtr_AbilityStartedEvent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001636 RID: 5686
		// (get) Token: 0x060046AC RID: 18092 RVA: 0x001C2F48 File Offset: 0x001C1148
		// (set) Token: 0x060046AD RID: 18093 RVA: 0x00025E77 File Offset: 0x00024077
		public unsafe EventHandler AbilityStoppedEvent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AbilityBehavior<T>.NativeFieldInfoPtr_AbilityStoppedEvent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<EventHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AbilityBehavior<T>.NativeFieldInfoPtr_AbilityStoppedEvent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001637 RID: 5687
		// (get) Token: 0x060046AE RID: 18094 RVA: 0x001C2F78 File Offset: 0x001C1178
		// (set) Token: 0x060046AF RID: 18095 RVA: 0x00025E96 File Offset: 0x00024096
		public unsafe bool _IsActive_k__BackingField
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AbilityBehavior<T>.NativeFieldInfoPtr__IsActive_k__BackingField);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AbilityBehavior<T>.NativeFieldInfoPtr__IsActive_k__BackingField)) = value;
			}
		}

		// Token: 0x17001638 RID: 5688
		// (get) Token: 0x060046B0 RID: 18096 RVA: 0x001C2FA0 File Offset: 0x001C11A0
		// (set) Token: 0x060046B1 RID: 18097 RVA: 0x00025EB1 File Offset: 0x000240B1
		public unsafe int _PriorityIndex_k__BackingField
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AbilityBehavior<T>.NativeFieldInfoPtr__PriorityIndex_k__BackingField);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AbilityBehavior<T>.NativeFieldInfoPtr__PriorityIndex_k__BackingField)) = value;
			}
		}

		// Token: 0x17001639 RID: 5689
		// (get) Token: 0x060046B2 RID: 18098 RVA: 0x001C2FC8 File Offset: 0x001C11C8
		// (set) Token: 0x060046B3 RID: 18099 RVA: 0x00025ECC File Offset: 0x000240CC
		public unsafe CharacterMovementAndLookType _MovementAndLookOverride_k__BackingField
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AbilityBehavior<T>.NativeFieldInfoPtr__MovementAndLookOverride_k__BackingField);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CharacterMovementAndLookType>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AbilityBehavior<T>.NativeFieldInfoPtr__MovementAndLookOverride_k__BackingField), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700163A RID: 5690
		// (get) Token: 0x060046B4 RID: 18100 RVA: 0x001C2FF8 File Offset: 0x001C11F8
		// (set) Token: 0x060046B5 RID: 18101 RVA: 0x00025EEB File Offset: 0x000240EB
		public unsafe KFCCharacterController CharacterController
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AbilityBehavior<T>.NativeFieldInfoPtr_CharacterController);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<KFCCharacterController>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AbilityBehavior<T>.NativeFieldInfoPtr_CharacterController), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700163B RID: 5691
		// (get) Token: 0x060046B6 RID: 18102 RVA: 0x001C3028 File Offset: 0x001C1228
		// (set) Token: 0x060046B7 RID: 18103 RVA: 0x00025F0A File Offset: 0x0002410A
		public unsafe InputEvent _activeStartInputEvent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AbilityBehavior<T>.NativeFieldInfoPtr__activeStartInputEvent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<InputEvent>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AbilityBehavior<T>.NativeFieldInfoPtr__activeStartInputEvent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700163C RID: 5692
		// (get) Token: 0x060046B8 RID: 18104 RVA: 0x001C3058 File Offset: 0x001C1258
		// (set) Token: 0x060046B9 RID: 18105 RVA: 0x00025F29 File Offset: 0x00024129
		public unsafe InputEvent _activeStopInputEvent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AbilityBehavior<T>.NativeFieldInfoPtr__activeStopInputEvent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<InputEvent>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AbilityBehavior<T>.NativeFieldInfoPtr__activeStopInputEvent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04002F1F RID: 12063
		private static readonly IntPtr NativeFieldInfoPtr_AbilityData;

		// Token: 0x04002F20 RID: 12064
		private static readonly IntPtr NativeFieldInfoPtr_StartAbilityEventReceived;

		// Token: 0x04002F21 RID: 12065
		private static readonly IntPtr NativeFieldInfoPtr_StopAbilityEventReceived;

		// Token: 0x04002F22 RID: 12066
		private static readonly IntPtr NativeFieldInfoPtr_AbilityStartedEvent;

		// Token: 0x04002F23 RID: 12067
		private static readonly IntPtr NativeFieldInfoPtr_AbilityStoppedEvent;

		// Token: 0x04002F24 RID: 12068
		private static readonly IntPtr NativeFieldInfoPtr__IsActive_k__BackingField;

		// Token: 0x04002F25 RID: 12069
		private static readonly IntPtr NativeFieldInfoPtr__PriorityIndex_k__BackingField;

		// Token: 0x04002F26 RID: 12070
		private static readonly IntPtr NativeFieldInfoPtr__MovementAndLookOverride_k__BackingField;

		// Token: 0x04002F27 RID: 12071
		private static readonly IntPtr NativeFieldInfoPtr_CharacterController;

		// Token: 0x04002F28 RID: 12072
		private static readonly IntPtr NativeFieldInfoPtr__activeStartInputEvent;

		// Token: 0x04002F29 RID: 12073
		private static readonly IntPtr NativeFieldInfoPtr__activeStopInputEvent;

		// Token: 0x04002F2A RID: 12074
		private static readonly IntPtr NativeMethodInfoPtr_add_AbilityStartedEvent_Public_add_Void_EventHandler_0;

		// Token: 0x04002F2B RID: 12075
		private static readonly IntPtr NativeMethodInfoPtr_remove_AbilityStartedEvent_Public_rem_Void_EventHandler_0;

		// Token: 0x04002F2C RID: 12076
		private static readonly IntPtr NativeMethodInfoPtr_add_AbilityStoppedEvent_Public_add_Void_EventHandler_0;

		// Token: 0x04002F2D RID: 12077
		private static readonly IntPtr NativeMethodInfoPtr_remove_AbilityStoppedEvent_Public_rem_Void_EventHandler_0;

		// Token: 0x04002F2E RID: 12078
		private static readonly IntPtr NativeMethodInfoPtr_get_IsActive_Public_Virtual_Final_New_get_Boolean_0;

		// Token: 0x04002F2F RID: 12079
		private static readonly IntPtr NativeMethodInfoPtr_set_IsActive_Private_set_Void_Boolean_0;

		// Token: 0x04002F30 RID: 12080
		private static readonly IntPtr NativeMethodInfoPtr_get_IsConcurrent_Public_Virtual_Final_New_get_Boolean_0;

		// Token: 0x04002F31 RID: 12081
		private static readonly IntPtr NativeMethodInfoPtr_get_PriorityIndex_Public_Virtual_Final_New_get_Int32_0;

		// Token: 0x04002F32 RID: 12082
		private static readonly IntPtr NativeMethodInfoPtr_set_PriorityIndex_Public_Virtual_Final_New_set_Void_Int32_0;

		// Token: 0x04002F33 RID: 12083
		private static readonly IntPtr NativeMethodInfoPtr_get_StopsOnTeleport_Public_Virtual_New_get_Boolean_0;

		// Token: 0x04002F34 RID: 12084
		private static readonly IntPtr NativeMethodInfoPtr_get_MovementAndLookOverride_Public_Virtual_Final_New_get_CharacterMovementAndLookType_0;

		// Token: 0x04002F35 RID: 12085
		private static readonly IntPtr NativeMethodInfoPtr_set_MovementAndLookOverride_Private_set_Void_CharacterMovementAndLookType_0;

		// Token: 0x04002F36 RID: 12086
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_T_0;

		// Token: 0x04002F37 RID: 12087
		private static readonly IntPtr NativeMethodInfoPtr_Init_Public_Virtual_New_Void_KFCCharacterController_0;

		// Token: 0x04002F38 RID: 12088
		private static readonly IntPtr NativeMethodInfoPtr_OnEnable_Public_Virtual_New_Void_0;

		// Token: 0x04002F39 RID: 12089
		private static readonly IntPtr NativeMethodInfoPtr_OnDisable_Public_Virtual_New_Void_0;

		// Token: 0x04002F3A RID: 12090
		private static readonly IntPtr NativeMethodInfoPtr_CanStart_Public_Virtual_New_Boolean_0;

		// Token: 0x04002F3B RID: 12091
		private static readonly IntPtr NativeMethodInfoPtr_ShouldStop_Public_Virtual_New_Boolean_0;

		// Token: 0x04002F3C RID: 12092
		private static readonly IntPtr NativeMethodInfoPtr_Start_Public_Virtual_New_Void_0;

		// Token: 0x04002F3D RID: 12093
		private static readonly IntPtr NativeMethodInfoPtr_Stop_Public_Virtual_New_Void_0;

		// Token: 0x04002F3E RID: 12094
		private static readonly IntPtr NativeMethodInfoPtr_Update_Public_Virtual_New_Void_Single_0;

		// Token: 0x04002F3F RID: 12095
		private static readonly IntPtr NativeMethodInfoPtr_UpdateVelocity_Public_Virtual_New_Void_byref_Vector3_Single_0;

		// Token: 0x04002F40 RID: 12096
		private static readonly IntPtr NativeMethodInfoPtr_LateUpdate_Public_Virtual_New_Void_Single_0;

		// Token: 0x04002F41 RID: 12097
		private static readonly IntPtr NativeMethodInfoPtr_StartInputEventPerformed_Protected_Virtual_New_Void_InputEventData_0;

		// Token: 0x04002F42 RID: 12098
		private static readonly IntPtr NativeMethodInfoPtr_PerformStartInputManually_Public_Void_0;

		// Token: 0x04002F43 RID: 12099
		private static readonly IntPtr NativeMethodInfoPtr_PerformStopInputManually_Public_Void_0;

		// Token: 0x04002F44 RID: 12100
		private static readonly IntPtr NativeMethodInfoPtr_StopInputEventPerformed_Protected_Virtual_New_Void_InputEventData_0;

		// Token: 0x04002F45 RID: 12101
		private static readonly IntPtr NativeMethodInfoPtr_StartInputEventCanceled_Protected_Virtual_New_Void_InputEventData_0;

		// Token: 0x04002F46 RID: 12102
		private static readonly IntPtr NativeMethodInfoPtr_StopInputEventCanceled_Protected_Virtual_New_Void_InputEventData_0;

		// Token: 0x04002F47 RID: 12103
		private static readonly IntPtr NativeMethodInfoPtr_RegisterInputEvents_Private_Void_InputEvent_InputEvent_0;

		// Token: 0x04002F48 RID: 12104
		private static readonly IntPtr NativeMethodInfoPtr_UnregisterInputEvents_Private_Void_InputEvent_InputEvent_0;

		// Token: 0x04002F49 RID: 12105
		private static readonly IntPtr NativeMethodInfoPtr_SetActiveInputEvents_Private_Void_0;

		// Token: 0x04002F4A RID: 12106
		private static readonly IntPtr NativeMethodInfoPtr_OnInputEventsChanged_Private_Void_Boolean_0;
	}
}
