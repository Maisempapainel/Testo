using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace Il2CppMonomiPark.SlimeRancher.Analytics.Event
{
	// Token: 0x02000E07 RID: 3591
	public class SessionDeviceInfoAnalyticsEvent : Object
	{
		// Token: 0x06012508 RID: 75016 RVA: 0x00499030 File Offset: 0x00497230
		// Note: this type is marked as 'beforefieldinit'.
		static SessionDeviceInfoAnalyticsEvent()
		{
			Il2CppClassPointerStore<SessionDeviceInfoAnalyticsEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Analytics.Event", "SessionDeviceInfoAnalyticsEvent");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SessionDeviceInfoAnalyticsEvent>.NativeClassPtr);
			SessionDeviceInfoAnalyticsEvent.NativeFieldInfoPtr__graphicsMultiThreaded = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SessionDeviceInfoAnalyticsEvent>.NativeClassPtr, "_graphicsMultiThreaded");
			SessionDeviceInfoAnalyticsEvent.NativeFieldInfoPtr__graphicsType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SessionDeviceInfoAnalyticsEvent>.NativeClassPtr, "_graphicsType");
			SessionDeviceInfoAnalyticsEvent.NativeFieldInfoPtr__targetFrameRate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SessionDeviceInfoAnalyticsEvent>.NativeClassPtr, "_targetFrameRate");
			SessionDeviceInfoAnalyticsEvent.NativeFieldInfoPtr__deviceModel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SessionDeviceInfoAnalyticsEvent>.NativeClassPtr, "_deviceModel");
			SessionDeviceInfoAnalyticsEvent.NativeFieldInfoPtr__deviceType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SessionDeviceInfoAnalyticsEvent>.NativeClassPtr, "_deviceType");
			SessionDeviceInfoAnalyticsEvent.NativeFieldInfoPtr__operatingSystem = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SessionDeviceInfoAnalyticsEvent>.NativeClassPtr, "_operatingSystem");
			SessionDeviceInfoAnalyticsEvent.NativeFieldInfoPtr__graphicsDeviceId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SessionDeviceInfoAnalyticsEvent>.NativeClassPtr, "_graphicsDeviceId");
			SessionDeviceInfoAnalyticsEvent.NativeFieldInfoPtr__graphicsDeviceName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SessionDeviceInfoAnalyticsEvent>.NativeClassPtr, "_graphicsDeviceName");
			SessionDeviceInfoAnalyticsEvent.NativeFieldInfoPtr__graphicsMemorySize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SessionDeviceInfoAnalyticsEvent>.NativeClassPtr, "_graphicsMemorySize");
			SessionDeviceInfoAnalyticsEvent.NativeFieldInfoPtr__graphicsShaderLevel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SessionDeviceInfoAnalyticsEvent>.NativeClassPtr, "_graphicsShaderLevel");
			SessionDeviceInfoAnalyticsEvent.NativeFieldInfoPtr__systemMemorySize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SessionDeviceInfoAnalyticsEvent>.NativeClassPtr, "_systemMemorySize");
			SessionDeviceInfoAnalyticsEvent.NativeFieldInfoPtr__processorCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SessionDeviceInfoAnalyticsEvent>.NativeClassPtr, "_processorCount");
			SessionDeviceInfoAnalyticsEvent.NativeFieldInfoPtr__processorFrequency = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SessionDeviceInfoAnalyticsEvent>.NativeClassPtr, "_processorFrequency");
			SessionDeviceInfoAnalyticsEvent.NativeFieldInfoPtr__processorType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SessionDeviceInfoAnalyticsEvent>.NativeClassPtr, "_processorType");
			SessionDeviceInfoAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SessionDeviceInfoAnalyticsEvent>.NativeClassPtr, 100699542);
			SessionDeviceInfoAnalyticsEvent.NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SessionDeviceInfoAnalyticsEvent>.NativeClassPtr, 100699543);
			SessionDeviceInfoAnalyticsEvent.NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SessionDeviceInfoAnalyticsEvent>.NativeClassPtr, 100699544);
		}

		// Token: 0x06012509 RID: 75017 RVA: 0x004991B4 File Offset: 0x004973B4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 369689, RefRangeEnd = 369690, XrefRangeStart = 369552, XrefRangeEnd = 369689, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SessionDeviceInfoAnalyticsEvent() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SessionDeviceInfoAnalyticsEvent>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SessionDeviceInfoAnalyticsEvent.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601250A RID: 75018 RVA: 0x004991F0 File Offset: 0x004973F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 369690, XrefRangeEnd = 369692, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual string GetName()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SessionDeviceInfoAnalyticsEvent.NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0601250B RID: 75019 RVA: 0x00499228 File Offset: 0x00497428
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 369692, XrefRangeEnd = 369754, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Dictionary<string, Object> GetBody()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SessionDeviceInfoAnalyticsEvent.NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Dictionary<string, Object>>(intPtr3) : null;
		}

		// Token: 0x0601250C RID: 75020 RVA: 0x0009C219 File Offset: 0x0009A419
		public SessionDeviceInfoAnalyticsEvent(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17005E37 RID: 24119
		// (get) Token: 0x0601250D RID: 75021 RVA: 0x00499268 File Offset: 0x00497468
		// (set) Token: 0x0601250E RID: 75022 RVA: 0x0009C222 File Offset: 0x0009A422
		public unsafe AnalyticsEventField<bool> _graphicsMultiThreaded
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SessionDeviceInfoAnalyticsEvent.NativeFieldInfoPtr__graphicsMultiThreaded);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<bool>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SessionDeviceInfoAnalyticsEvent.NativeFieldInfoPtr__graphicsMultiThreaded), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005E38 RID: 24120
		// (get) Token: 0x0601250F RID: 75023 RVA: 0x00499298 File Offset: 0x00497498
		// (set) Token: 0x06012510 RID: 75024 RVA: 0x0009C241 File Offset: 0x0009A441
		public unsafe AnalyticsEventField<string> _graphicsType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SessionDeviceInfoAnalyticsEvent.NativeFieldInfoPtr__graphicsType);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SessionDeviceInfoAnalyticsEvent.NativeFieldInfoPtr__graphicsType), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005E39 RID: 24121
		// (get) Token: 0x06012511 RID: 75025 RVA: 0x004992C8 File Offset: 0x004974C8
		// (set) Token: 0x06012512 RID: 75026 RVA: 0x0009C260 File Offset: 0x0009A460
		public unsafe AnalyticsEventField<int> _targetFrameRate
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SessionDeviceInfoAnalyticsEvent.NativeFieldInfoPtr__targetFrameRate);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SessionDeviceInfoAnalyticsEvent.NativeFieldInfoPtr__targetFrameRate), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005E3A RID: 24122
		// (get) Token: 0x06012513 RID: 75027 RVA: 0x004992F8 File Offset: 0x004974F8
		// (set) Token: 0x06012514 RID: 75028 RVA: 0x0009C27F File Offset: 0x0009A47F
		public unsafe AnalyticsEventField<string> _deviceModel
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SessionDeviceInfoAnalyticsEvent.NativeFieldInfoPtr__deviceModel);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SessionDeviceInfoAnalyticsEvent.NativeFieldInfoPtr__deviceModel), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005E3B RID: 24123
		// (get) Token: 0x06012515 RID: 75029 RVA: 0x00499328 File Offset: 0x00497528
		// (set) Token: 0x06012516 RID: 75030 RVA: 0x0009C29E File Offset: 0x0009A49E
		public unsafe AnalyticsEventField<string> _deviceType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SessionDeviceInfoAnalyticsEvent.NativeFieldInfoPtr__deviceType);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SessionDeviceInfoAnalyticsEvent.NativeFieldInfoPtr__deviceType), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005E3C RID: 24124
		// (get) Token: 0x06012517 RID: 75031 RVA: 0x00499358 File Offset: 0x00497558
		// (set) Token: 0x06012518 RID: 75032 RVA: 0x0009C2BD File Offset: 0x0009A4BD
		public unsafe AnalyticsEventField<string> _operatingSystem
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SessionDeviceInfoAnalyticsEvent.NativeFieldInfoPtr__operatingSystem);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SessionDeviceInfoAnalyticsEvent.NativeFieldInfoPtr__operatingSystem), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005E3D RID: 24125
		// (get) Token: 0x06012519 RID: 75033 RVA: 0x00499388 File Offset: 0x00497588
		// (set) Token: 0x0601251A RID: 75034 RVA: 0x0009C2DC File Offset: 0x0009A4DC
		public unsafe AnalyticsEventField<int> _graphicsDeviceId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SessionDeviceInfoAnalyticsEvent.NativeFieldInfoPtr__graphicsDeviceId);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SessionDeviceInfoAnalyticsEvent.NativeFieldInfoPtr__graphicsDeviceId), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005E3E RID: 24126
		// (get) Token: 0x0601251B RID: 75035 RVA: 0x004993B8 File Offset: 0x004975B8
		// (set) Token: 0x0601251C RID: 75036 RVA: 0x0009C2FB File Offset: 0x0009A4FB
		public unsafe AnalyticsEventField<string> _graphicsDeviceName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SessionDeviceInfoAnalyticsEvent.NativeFieldInfoPtr__graphicsDeviceName);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SessionDeviceInfoAnalyticsEvent.NativeFieldInfoPtr__graphicsDeviceName), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005E3F RID: 24127
		// (get) Token: 0x0601251D RID: 75037 RVA: 0x004993E8 File Offset: 0x004975E8
		// (set) Token: 0x0601251E RID: 75038 RVA: 0x0009C31A File Offset: 0x0009A51A
		public unsafe AnalyticsEventField<int> _graphicsMemorySize
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SessionDeviceInfoAnalyticsEvent.NativeFieldInfoPtr__graphicsMemorySize);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SessionDeviceInfoAnalyticsEvent.NativeFieldInfoPtr__graphicsMemorySize), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005E40 RID: 24128
		// (get) Token: 0x0601251F RID: 75039 RVA: 0x00499418 File Offset: 0x00497618
		// (set) Token: 0x06012520 RID: 75040 RVA: 0x0009C339 File Offset: 0x0009A539
		public unsafe AnalyticsEventField<int> _graphicsShaderLevel
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SessionDeviceInfoAnalyticsEvent.NativeFieldInfoPtr__graphicsShaderLevel);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SessionDeviceInfoAnalyticsEvent.NativeFieldInfoPtr__graphicsShaderLevel), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005E41 RID: 24129
		// (get) Token: 0x06012521 RID: 75041 RVA: 0x00499448 File Offset: 0x00497648
		// (set) Token: 0x06012522 RID: 75042 RVA: 0x0009C358 File Offset: 0x0009A558
		public unsafe AnalyticsEventField<int> _systemMemorySize
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SessionDeviceInfoAnalyticsEvent.NativeFieldInfoPtr__systemMemorySize);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SessionDeviceInfoAnalyticsEvent.NativeFieldInfoPtr__systemMemorySize), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005E42 RID: 24130
		// (get) Token: 0x06012523 RID: 75043 RVA: 0x00499478 File Offset: 0x00497678
		// (set) Token: 0x06012524 RID: 75044 RVA: 0x0009C377 File Offset: 0x0009A577
		public unsafe AnalyticsEventField<int> _processorCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SessionDeviceInfoAnalyticsEvent.NativeFieldInfoPtr__processorCount);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SessionDeviceInfoAnalyticsEvent.NativeFieldInfoPtr__processorCount), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005E43 RID: 24131
		// (get) Token: 0x06012525 RID: 75045 RVA: 0x004994A8 File Offset: 0x004976A8
		// (set) Token: 0x06012526 RID: 75046 RVA: 0x0009C396 File Offset: 0x0009A596
		public unsafe AnalyticsEventField<int> _processorFrequency
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SessionDeviceInfoAnalyticsEvent.NativeFieldInfoPtr__processorFrequency);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SessionDeviceInfoAnalyticsEvent.NativeFieldInfoPtr__processorFrequency), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005E44 RID: 24132
		// (get) Token: 0x06012527 RID: 75047 RVA: 0x004994D8 File Offset: 0x004976D8
		// (set) Token: 0x06012528 RID: 75048 RVA: 0x0009C3B5 File Offset: 0x0009A5B5
		public unsafe AnalyticsEventField<string> _processorType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SessionDeviceInfoAnalyticsEvent.NativeFieldInfoPtr__processorType);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsEventField<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SessionDeviceInfoAnalyticsEvent.NativeFieldInfoPtr__processorType), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400BE62 RID: 48738
		private static readonly IntPtr NativeFieldInfoPtr__graphicsMultiThreaded;

		// Token: 0x0400BE63 RID: 48739
		private static readonly IntPtr NativeFieldInfoPtr__graphicsType;

		// Token: 0x0400BE64 RID: 48740
		private static readonly IntPtr NativeFieldInfoPtr__targetFrameRate;

		// Token: 0x0400BE65 RID: 48741
		private static readonly IntPtr NativeFieldInfoPtr__deviceModel;

		// Token: 0x0400BE66 RID: 48742
		private static readonly IntPtr NativeFieldInfoPtr__deviceType;

		// Token: 0x0400BE67 RID: 48743
		private static readonly IntPtr NativeFieldInfoPtr__operatingSystem;

		// Token: 0x0400BE68 RID: 48744
		private static readonly IntPtr NativeFieldInfoPtr__graphicsDeviceId;

		// Token: 0x0400BE69 RID: 48745
		private static readonly IntPtr NativeFieldInfoPtr__graphicsDeviceName;

		// Token: 0x0400BE6A RID: 48746
		private static readonly IntPtr NativeFieldInfoPtr__graphicsMemorySize;

		// Token: 0x0400BE6B RID: 48747
		private static readonly IntPtr NativeFieldInfoPtr__graphicsShaderLevel;

		// Token: 0x0400BE6C RID: 48748
		private static readonly IntPtr NativeFieldInfoPtr__systemMemorySize;

		// Token: 0x0400BE6D RID: 48749
		private static readonly IntPtr NativeFieldInfoPtr__processorCount;

		// Token: 0x0400BE6E RID: 48750
		private static readonly IntPtr NativeFieldInfoPtr__processorFrequency;

		// Token: 0x0400BE6F RID: 48751
		private static readonly IntPtr NativeFieldInfoPtr__processorType;

		// Token: 0x0400BE70 RID: 48752
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0400BE71 RID: 48753
		private static readonly IntPtr NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0;

		// Token: 0x0400BE72 RID: 48754
		private static readonly IntPtr NativeMethodInfoPtr_GetBody_Public_Virtual_Final_New_Dictionary_2_String_Object_0;
	}
}
