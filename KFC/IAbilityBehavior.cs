using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine;

namespace Il2CppMonomiPark.KFC
{
	// Token: 0x02000328 RID: 808
	public class IAbilityBehavior : Il2CppObjectBase
	{
		// Token: 0x060046D3 RID: 18131 RVA: 0x001C3584 File Offset: 0x001C1784
		// Note: this type is marked as 'beforefieldinit'.
		static IAbilityBehavior()
		{
			Il2CppClassPointerStore<IAbilityBehavior>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.KFC", "IAbilityBehavior");
			IAbilityBehavior.NativeMethodInfoPtr_get_IsActive_Public_Abstract_Virtual_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IAbilityBehavior>.NativeClassPtr, 100673353);
			IAbilityBehavior.NativeMethodInfoPtr_get_IsConcurrent_Public_Abstract_Virtual_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IAbilityBehavior>.NativeClassPtr, 100673354);
			IAbilityBehavior.NativeMethodInfoPtr_get_PriorityIndex_Public_Abstract_Virtual_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IAbilityBehavior>.NativeClassPtr, 100673355);
			IAbilityBehavior.NativeMethodInfoPtr_set_PriorityIndex_Public_Abstract_Virtual_New_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IAbilityBehavior>.NativeClassPtr, 100673356);
			IAbilityBehavior.NativeMethodInfoPtr_get_StopsOnTeleport_Public_Abstract_Virtual_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IAbilityBehavior>.NativeClassPtr, 100673357);
			IAbilityBehavior.NativeMethodInfoPtr_get_MovementAndLookOverride_Public_Abstract_Virtual_New_get_CharacterMovementAndLookType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IAbilityBehavior>.NativeClassPtr, 100673358);
			IAbilityBehavior.NativeMethodInfoPtr_Init_Public_Abstract_Virtual_New_Void_KFCCharacterController_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IAbilityBehavior>.NativeClassPtr, 100673359);
			IAbilityBehavior.NativeMethodInfoPtr_OnEnable_Public_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IAbilityBehavior>.NativeClassPtr, 100673360);
			IAbilityBehavior.NativeMethodInfoPtr_OnDisable_Public_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IAbilityBehavior>.NativeClassPtr, 100673361);
			IAbilityBehavior.NativeMethodInfoPtr_CanStart_Public_Abstract_Virtual_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IAbilityBehavior>.NativeClassPtr, 100673362);
			IAbilityBehavior.NativeMethodInfoPtr_ShouldStop_Public_Abstract_Virtual_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IAbilityBehavior>.NativeClassPtr, 100673363);
			IAbilityBehavior.NativeMethodInfoPtr_Start_Public_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IAbilityBehavior>.NativeClassPtr, 100673364);
			IAbilityBehavior.NativeMethodInfoPtr_Stop_Public_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IAbilityBehavior>.NativeClassPtr, 100673365);
			IAbilityBehavior.NativeMethodInfoPtr_Update_Public_Abstract_Virtual_New_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IAbilityBehavior>.NativeClassPtr, 100673366);
			IAbilityBehavior.NativeMethodInfoPtr_UpdateVelocity_Public_Abstract_Virtual_New_Void_byref_Vector3_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IAbilityBehavior>.NativeClassPtr, 100673367);
			IAbilityBehavior.NativeMethodInfoPtr_LateUpdate_Public_Abstract_Virtual_New_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IAbilityBehavior>.NativeClassPtr, 100673368);
		}

		// Token: 0x17001650 RID: 5712
		// (get) Token: 0x060046D4 RID: 18132 RVA: 0x001C36EC File Offset: 0x001C18EC
		public unsafe virtual bool IsActive
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IAbilityBehavior.NativeMethodInfoPtr_get_IsActive_Public_Abstract_Virtual_New_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17001651 RID: 5713
		// (get) Token: 0x060046D5 RID: 18133 RVA: 0x001C3734 File Offset: 0x001C1934
		public unsafe virtual bool IsConcurrent
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IAbilityBehavior.NativeMethodInfoPtr_get_IsConcurrent_Public_Abstract_Virtual_New_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17001652 RID: 5714
		// (get) Token: 0x060046D6 RID: 18134 RVA: 0x001C377C File Offset: 0x001C197C
		// (set) Token: 0x060046D7 RID: 18135 RVA: 0x001C37C4 File Offset: 0x001C19C4
		public unsafe virtual int PriorityIndex
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IAbilityBehavior.NativeMethodInfoPtr_get_PriorityIndex_Public_Abstract_Virtual_New_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IAbilityBehavior.NativeMethodInfoPtr_set_PriorityIndex_Public_Abstract_Virtual_New_set_Void_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17001653 RID: 5715
		// (get) Token: 0x060046D8 RID: 18136 RVA: 0x001C3810 File Offset: 0x001C1A10
		public unsafe virtual bool StopsOnTeleport
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IAbilityBehavior.NativeMethodInfoPtr_get_StopsOnTeleport_Public_Abstract_Virtual_New_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17001654 RID: 5716
		// (get) Token: 0x060046D9 RID: 18137 RVA: 0x001C3858 File Offset: 0x001C1A58
		public unsafe virtual CharacterMovementAndLookType MovementAndLookOverride
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IAbilityBehavior.NativeMethodInfoPtr_get_MovementAndLookOverride_Public_Abstract_Virtual_New_get_CharacterMovementAndLookType_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<CharacterMovementAndLookType>(intPtr3) : null;
			}
		}

		// Token: 0x060046DA RID: 18138 RVA: 0x001C38A4 File Offset: 0x001C1AA4
		[CallerCount(0)]
		public unsafe virtual void Init(KFCCharacterController controller)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(controller);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IAbilityBehavior.NativeMethodInfoPtr_Init_Public_Abstract_Virtual_New_Void_KFCCharacterController_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060046DB RID: 18139 RVA: 0x001C38F4 File Offset: 0x001C1AF4
		[CallerCount(0)]
		public unsafe virtual void OnEnable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IAbilityBehavior.NativeMethodInfoPtr_OnEnable_Public_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060046DC RID: 18140 RVA: 0x001C3930 File Offset: 0x001C1B30
		[CallerCount(0)]
		public unsafe virtual void OnDisable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IAbilityBehavior.NativeMethodInfoPtr_OnDisable_Public_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060046DD RID: 18141 RVA: 0x001C396C File Offset: 0x001C1B6C
		[CallerCount(0)]
		public unsafe virtual bool CanStart()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IAbilityBehavior.NativeMethodInfoPtr_CanStart_Public_Abstract_Virtual_New_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060046DE RID: 18142 RVA: 0x001C39B4 File Offset: 0x001C1BB4
		[CallerCount(0)]
		public unsafe virtual bool ShouldStop()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IAbilityBehavior.NativeMethodInfoPtr_ShouldStop_Public_Abstract_Virtual_New_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060046DF RID: 18143 RVA: 0x001C39FC File Offset: 0x001C1BFC
		[CallerCount(0)]
		public unsafe virtual void Start()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IAbilityBehavior.NativeMethodInfoPtr_Start_Public_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060046E0 RID: 18144 RVA: 0x001C3A38 File Offset: 0x001C1C38
		[CallerCount(0)]
		public unsafe virtual void Stop()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IAbilityBehavior.NativeMethodInfoPtr_Stop_Public_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060046E1 RID: 18145 RVA: 0x001C3A74 File Offset: 0x001C1C74
		[CallerCount(0)]
		public unsafe virtual void Update(float deltaTime)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref deltaTime;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IAbilityBehavior.NativeMethodInfoPtr_Update_Public_Abstract_Virtual_New_Void_Single_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060046E2 RID: 18146 RVA: 0x001C3AC0 File Offset: 0x001C1CC0
		[CallerCount(0)]
		public unsafe virtual void UpdateVelocity(ref Vector3 currentVelocity, float deltaTime)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = &currentVelocity;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref deltaTime;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IAbilityBehavior.NativeMethodInfoPtr_UpdateVelocity_Public_Abstract_Virtual_New_Void_byref_Vector3_Single_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060046E3 RID: 18147 RVA: 0x001C3B18 File Offset: 0x001C1D18
		[CallerCount(0)]
		public unsafe virtual void LateUpdate(float deltaTime)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref deltaTime;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IAbilityBehavior.NativeMethodInfoPtr_LateUpdate_Public_Abstract_Virtual_New_Void_Single_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060046E4 RID: 18148 RVA: 0x00026026 File Offset: 0x00024226
		public IAbilityBehavior(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x04002F5B RID: 12123
		private static readonly IntPtr NativeMethodInfoPtr_get_IsActive_Public_Abstract_Virtual_New_get_Boolean_0;

		// Token: 0x04002F5C RID: 12124
		private static readonly IntPtr NativeMethodInfoPtr_get_IsConcurrent_Public_Abstract_Virtual_New_get_Boolean_0;

		// Token: 0x04002F5D RID: 12125
		private static readonly IntPtr NativeMethodInfoPtr_get_PriorityIndex_Public_Abstract_Virtual_New_get_Int32_0;

		// Token: 0x04002F5E RID: 12126
		private static readonly IntPtr NativeMethodInfoPtr_set_PriorityIndex_Public_Abstract_Virtual_New_set_Void_Int32_0;

		// Token: 0x04002F5F RID: 12127
		private static readonly IntPtr NativeMethodInfoPtr_get_StopsOnTeleport_Public_Abstract_Virtual_New_get_Boolean_0;

		// Token: 0x04002F60 RID: 12128
		private static readonly IntPtr NativeMethodInfoPtr_get_MovementAndLookOverride_Public_Abstract_Virtual_New_get_CharacterMovementAndLookType_0;

		// Token: 0x04002F61 RID: 12129
		private static readonly IntPtr NativeMethodInfoPtr_Init_Public_Abstract_Virtual_New_Void_KFCCharacterController_0;

		// Token: 0x04002F62 RID: 12130
		private static readonly IntPtr NativeMethodInfoPtr_OnEnable_Public_Abstract_Virtual_New_Void_0;

		// Token: 0x04002F63 RID: 12131
		private static readonly IntPtr NativeMethodInfoPtr_OnDisable_Public_Abstract_Virtual_New_Void_0;

		// Token: 0x04002F64 RID: 12132
		private static readonly IntPtr NativeMethodInfoPtr_CanStart_Public_Abstract_Virtual_New_Boolean_0;

		// Token: 0x04002F65 RID: 12133
		private static readonly IntPtr NativeMethodInfoPtr_ShouldStop_Public_Abstract_Virtual_New_Boolean_0;

		// Token: 0x04002F66 RID: 12134
		private static readonly IntPtr NativeMethodInfoPtr_Start_Public_Abstract_Virtual_New_Void_0;

		// Token: 0x04002F67 RID: 12135
		private static readonly IntPtr NativeMethodInfoPtr_Stop_Public_Abstract_Virtual_New_Void_0;

		// Token: 0x04002F68 RID: 12136
		private static readonly IntPtr NativeMethodInfoPtr_Update_Public_Abstract_Virtual_New_Void_Single_0;

		// Token: 0x04002F69 RID: 12137
		private static readonly IntPtr NativeMethodInfoPtr_UpdateVelocity_Public_Abstract_Virtual_New_Void_byref_Vector3_Single_0;

		// Token: 0x04002F6A RID: 12138
		private static readonly IntPtr NativeMethodInfoPtr_LateUpdate_Public_Abstract_Virtual_New_Void_Single_0;
	}
}
