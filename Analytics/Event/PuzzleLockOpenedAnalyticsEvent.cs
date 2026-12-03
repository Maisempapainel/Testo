using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.Analytics.Event
{
	// Token: 0x02000DFD RID: 3581
	public class PuzzleLockOpenedAnalyticsEvent : Il2CppSystem.Object
	{
		// Token: 0x06012485 RID: 74885 RVA: 0x00497510 File Offset: 0x00495710
		// Note: this type is marked as 'beforefieldinit'.
		static PuzzleLockOpenedAnalyticsEvent()
		{
			Il2CppClassPointerStore<PuzzleLockOpenedAnalyticsEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Analytics.Event", "PuzzleLockOpenedAnalyticsEvent");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PuzzleLockOpenedAnalyticsEvent>.NativeClassPtr);
			PuzzleLockOpenedAnalyticsEvent.NativeFieldInfoPtr__id = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PuzzleLockOpenedAnalyticsEvent>.NativeClassPtr, "_id");
			PuzzleLockOpenedAnalyticsEvent.NativeFieldInfoPtr__lockPosition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PuzzleLockOpenedAnalyticsEvent>.NativeClassPtr, "_lockPosition");
			PuzzleLockOpenedAnalyticsEvent.NativeFieldInfoPtr__lockTag = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PuzzleLockOpenedAnalyticsEvent>.NativeClassPtr, "_lockTag");
			PuzzleLockOpenedAnalyticsEvent.NativeFieldInfoPtr__sceneAnalyticsEventData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PuzzleLockOpenedAnalyticsEvent>.NativeClassPtr, "_sceneAnalyticsEventData");
			PuzzleLockOpenedAnalyticsEvent.NativeFieldInfoPtr__playerLocationAnalyticsEventData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PuzzleLockOpenedAnalyticsEvent>.NativeClassPtr, "_playerLocationAnalyticsEventData");
			PuzzleLockOpenedAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_String_Vector3_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PuzzleLockOpenedAnalyticsEvent>.NativeClassPtr, 100699487);
			PuzzleLockOpenedAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_String_Vector3_String_SceneAnalyticsEventData_PlayerLocationAnalyticsEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PuzzleLockOpenedAnalyticsEvent>.NativeClassPtr, 100699488);
			PuzzleLockOpenedAnalyticsEvent.NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PuzzleLockOpenedAnalyticsEvent>.NativeClassPtr, 100699489);
			PuzzleLockOpenedAnalyticsEvent.NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PuzzleLockOpenedAnalyticsEvent>.NativeClassPtr, 100699490);
		}

		// Token: 0x06012486 RID: 74886 RVA: 0x004975F4 File Offset: 0x004957F4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 368557, RefRangeEnd = 368558, XrefRangeStart = 368520, XrefRangeEnd = 368557, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PuzzleLockOpenedAnalyticsEvent(string lockId, Vector3 podPosition, string lockTag) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PuzzleLockOpenedAnalyticsEvent>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(lockId);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref podPosition;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(lockTag);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PuzzleLockOpenedAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_String_Vector3_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06012487 RID: 74887 RVA: 0x00497660 File Offset: 0x00495860
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 368558, XrefRangeEnd = 368590, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PuzzleLockOpenedAnalyticsEvent(string lockId, Vector3 podPosition, string lockTag, SceneAnalyticsEventData sceneAnalyticsEventData, PlayerLocationAnalyticsEventData playerLocationAnalyticsEventData) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PuzzleLockOpenedAnalyticsEvent>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(lockId);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref podPosition;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(lockTag);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sceneAnalyticsEventData);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(playerLocationAnalyticsEventData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PuzzleLockOpenedAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_String_Vector3_String_SceneAnalyticsEventData_PlayerLocationAnalyticsEventData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06012488 RID: 74888 RVA: 0x004976F4 File Offset: 0x004958F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 368590, XrefRangeEnd = 368592, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual string GetName()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PuzzleLockOpenedAnalyticsEvent.NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06012489 RID: 74889 RVA: 0x0049772C File Offset: 0x0049592C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 368592, XrefRangeEnd = 368649, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Dictionary<string, Il2CppSystem.Object> GetBody()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PuzzleLockOpenedAnalyticsEvent.NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Dictionary<string, Il2CppSystem.Object>>(intPtr3) : null;
		}

		// Token: 0x0601248A RID: 74890 RVA: 0x0009BD63 File Offset: 0x00099F63
		public PuzzleLockOpenedAnalyticsEvent(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17005E13 RID: 24083
		// (get) Token: 0x0601248B RID: 74891 RVA: 0x0049776C File Offset: 0x0049596C
		// (set) Token: 0x0601248C RID: 74892 RVA: 0x0009BD6C File Offset: 0x00099F6C
		public unsafe AnalyticsEventField<string> _id
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PuzzleLockOpenedAnalyticsEvent.NativeFieldInfoPtr__id);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PuzzleLockOpenedAnalyticsEvent.NativeFieldInfoPtr__id), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005E14 RID: 24084
		// (get) Token: 0x0601248D RID: 74893 RVA: 0x0049779C File Offset: 0x0049599C
		// (set) Token: 0x0601248E RID: 74894 RVA: 0x0009BD8B File Offset: 0x00099F8B
		public unsafe AnalyticsEventField<string> _lockPosition
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PuzzleLockOpenedAnalyticsEvent.NativeFieldInfoPtr__lockPosition);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PuzzleLockOpenedAnalyticsEvent.NativeFieldInfoPtr__lockPosition), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005E15 RID: 24085
		// (get) Token: 0x0601248F RID: 74895 RVA: 0x004977CC File Offset: 0x004959CC
		// (set) Token: 0x06012490 RID: 74896 RVA: 0x0009BDAA File Offset: 0x00099FAA
		public unsafe AnalyticsEventField<string> _lockTag
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PuzzleLockOpenedAnalyticsEvent.NativeFieldInfoPtr__lockTag);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PuzzleLockOpenedAnalyticsEvent.NativeFieldInfoPtr__lockTag), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005E16 RID: 24086
		// (get) Token: 0x06012491 RID: 74897 RVA: 0x004977FC File Offset: 0x004959FC
		// (set) Token: 0x06012492 RID: 74898 RVA: 0x0009BDC9 File Offset: 0x00099FC9
		public unsafe SceneAnalyticsEventData _sceneAnalyticsEventData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PuzzleLockOpenedAnalyticsEvent.NativeFieldInfoPtr__sceneAnalyticsEventData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SceneAnalyticsEventData>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PuzzleLockOpenedAnalyticsEvent.NativeFieldInfoPtr__sceneAnalyticsEventData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005E17 RID: 24087
		// (get) Token: 0x06012493 RID: 74899 RVA: 0x0049782C File Offset: 0x00495A2C
		// (set) Token: 0x06012494 RID: 74900 RVA: 0x0009BDE8 File Offset: 0x00099FE8
		public unsafe PlayerLocationAnalyticsEventData _playerLocationAnalyticsEventData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PuzzleLockOpenedAnalyticsEvent.NativeFieldInfoPtr__playerLocationAnalyticsEventData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PlayerLocationAnalyticsEventData>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PuzzleLockOpenedAnalyticsEvent.NativeFieldInfoPtr__playerLocationAnalyticsEventData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400BE17 RID: 48663
		private static readonly IntPtr NativeFieldInfoPtr__id;

		// Token: 0x0400BE18 RID: 48664
		private static readonly IntPtr NativeFieldInfoPtr__lockPosition;

		// Token: 0x0400BE19 RID: 48665
		private static readonly IntPtr NativeFieldInfoPtr__lockTag;

		// Token: 0x0400BE1A RID: 48666
		private static readonly IntPtr NativeFieldInfoPtr__sceneAnalyticsEventData;

		// Token: 0x0400BE1B RID: 48667
		private static readonly IntPtr NativeFieldInfoPtr__playerLocationAnalyticsEventData;

		// Token: 0x0400BE1C RID: 48668
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_Vector3_String_0;

		// Token: 0x0400BE1D RID: 48669
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_Vector3_String_SceneAnalyticsEventData_PlayerLocationAnalyticsEventData_0;

		// Token: 0x0400BE1E RID: 48670
		private static readonly IntPtr NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0;

		// Token: 0x0400BE1F RID: 48671
		private static readonly IntPtr NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0;

		// Token: 0x02001932 RID: 6450
		[ObfuscatedName("MonomiPark.SlimeRancher.Analytics.Event.PuzzleLockOpenedAnalyticsEvent+<>c")]
		[Serializable]
		public sealed class __c : Il2CppSystem.Object
		{
			// Token: 0x0601A1A1 RID: 106913 RVA: 0x0060D574 File Offset: 0x0060B774
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<PuzzleLockOpenedAnalyticsEvent.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<PuzzleLockOpenedAnalyticsEvent>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PuzzleLockOpenedAnalyticsEvent.__c>.NativeClassPtr);
				PuzzleLockOpenedAnalyticsEvent.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PuzzleLockOpenedAnalyticsEvent.__c>.NativeClassPtr, "<>9");
				PuzzleLockOpenedAnalyticsEvent.__c.NativeFieldInfoPtr___9__8_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PuzzleLockOpenedAnalyticsEvent.__c>.NativeClassPtr, "<>9__8_0");
				PuzzleLockOpenedAnalyticsEvent.__c.NativeFieldInfoPtr___9__8_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PuzzleLockOpenedAnalyticsEvent.__c>.NativeClassPtr, "<>9__8_1");
				PuzzleLockOpenedAnalyticsEvent.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PuzzleLockOpenedAnalyticsEvent.__c>.NativeClassPtr, 100699492);
				PuzzleLockOpenedAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__8_0_Internal_String_KeyValuePair_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PuzzleLockOpenedAnalyticsEvent.__c>.NativeClassPtr, 100699493);
				PuzzleLockOpenedAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__8_1_Internal_Object_KeyValuePair_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PuzzleLockOpenedAnalyticsEvent.__c>.NativeClassPtr, 100699494);
			}

			// Token: 0x0601A1A2 RID: 106914 RVA: 0x0060D618 File Offset: 0x0060B818
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PuzzleLockOpenedAnalyticsEvent.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PuzzleLockOpenedAnalyticsEvent.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601A1A3 RID: 106915 RVA: 0x0060D654 File Offset: 0x0060B854
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 368518, XrefRangeEnd = 368519, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _GetBody_b__8_0(KeyValuePair<string, Il2CppSystem.Object> k)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(k));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PuzzleLockOpenedAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__8_0_Internal_String_KeyValuePair_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x0601A1A4 RID: 106916 RVA: 0x0060D6A4 File Offset: 0x0060B8A4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 368519, XrefRangeEnd = 368520, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Il2CppSystem.Object _GetBody_b__8_1(KeyValuePair<string, Il2CppSystem.Object> v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(v));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PuzzleLockOpenedAnalyticsEvent.__c.NativeMethodInfoPtr__GetBody_b__8_1_Internal_Object_KeyValuePair_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppSystem.Object>(intPtr3) : null;
			}

			// Token: 0x0601A1A5 RID: 106917 RVA: 0x000D9C0B File Offset: 0x000D7E0B
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17008492 RID: 33938
			// (get) Token: 0x0601A1A6 RID: 106918 RVA: 0x0060D6FC File Offset: 0x0060B8FC
			// (set) Token: 0x0601A1A7 RID: 106919 RVA: 0x000D9C14 File Offset: 0x000D7E14
			public unsafe static PuzzleLockOpenedAnalyticsEvent.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PuzzleLockOpenedAnalyticsEvent.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<PuzzleLockOpenedAnalyticsEvent.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PuzzleLockOpenedAnalyticsEvent.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17008493 RID: 33939
			// (get) Token: 0x0601A1A8 RID: 106920 RVA: 0x0060D724 File Offset: 0x0060B924
			// (set) Token: 0x0601A1A9 RID: 106921 RVA: 0x000D9C26 File Offset: 0x000D7E26
			public unsafe static Func<KeyValuePair<string, Il2CppSystem.Object>, string> __9__8_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PuzzleLockOpenedAnalyticsEvent.__c.NativeFieldInfoPtr___9__8_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<string, Il2CppSystem.Object>, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PuzzleLockOpenedAnalyticsEvent.__c.NativeFieldInfoPtr___9__8_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17008494 RID: 33940
			// (get) Token: 0x0601A1AA RID: 106922 RVA: 0x0060D74C File Offset: 0x0060B94C
			// (set) Token: 0x0601A1AB RID: 106923 RVA: 0x000D9C38 File Offset: 0x000D7E38
			public unsafe static Func<KeyValuePair<string, Il2CppSystem.Object>, Il2CppSystem.Object> __9__8_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PuzzleLockOpenedAnalyticsEvent.__c.NativeFieldInfoPtr___9__8_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<string, Il2CppSystem.Object>, Il2CppSystem.Object>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PuzzleLockOpenedAnalyticsEvent.__c.NativeFieldInfoPtr___9__8_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04010D48 RID: 68936
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04010D49 RID: 68937
			private static readonly IntPtr NativeFieldInfoPtr___9__8_0;

			// Token: 0x04010D4A RID: 68938
			private static readonly IntPtr NativeFieldInfoPtr___9__8_1;

			// Token: 0x04010D4B RID: 68939
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04010D4C RID: 68940
			private static readonly IntPtr NativeMethodInfoPtr__GetBody_b__8_0_Internal_String_KeyValuePair_2_String_Object_0;

			// Token: 0x04010D4D RID: 68941
			private static readonly IntPtr NativeMethodInfoPtr__GetBody_b__8_1_Internal_Object_KeyValuePair_2_String_Object_0;
		}
	}
}
