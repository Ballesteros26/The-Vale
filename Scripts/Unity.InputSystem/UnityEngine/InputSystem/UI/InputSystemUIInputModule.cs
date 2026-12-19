using System;
using System.Collections.Generic;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.Controls;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.InputSystem.Utilities;
using UnityEngine.Serialization;

namespace UnityEngine.InputSystem.UI;

[HelpURL("https://docs.unity3d.com/Packages/com.unity.inputsystem@1.1/manual/UISupport.html#inputsystemuiinputmodule-component")]
public class InputSystemUIInputModule : BaseInputModule
{
	private struct InputActionReferenceState
	{
		public int refCount;

		public bool enabledByInputModule;
	}

	private const float kClickSpeed = 0.3f;

	[FormerlySerializedAs("m_RepeatDelay")]
	[Tooltip("The Initial delay (in seconds) between an initial move action and a repeated move action.")]
	[SerializeField]
	private float m_MoveRepeatDelay = 0.5f;

	[FormerlySerializedAs("m_RepeatRate")]
	[Tooltip("The speed (in seconds) that the move action repeats itself once repeating (max 1 per frame).")]
	[SerializeField]
	private float m_MoveRepeatRate = 0.1f;

	[Tooltip("Scales the Eventsystem.DragThreshold, for tracked devices, to make selection easier.")]
	private float m_TrackedDeviceDragThresholdMultiplier = 2f;

	[Tooltip("Transform representing the real world origin for tracking devices. When using the XR Interaction Toolkit, this should be pointing to the XR Rig's Transform.")]
	[SerializeField]
	private Transform m_XRTrackingOrigin;

	private bool m_IgnoreFocus;

	internal const float kPixelPerLine = 20f;

	[SerializeField]
	[HideInInspector]
	private InputActionAsset m_ActionsAsset;

	[SerializeField]
	[HideInInspector]
	private InputActionReference m_PointAction;

	[SerializeField]
	[HideInInspector]
	private InputActionReference m_MoveAction;

	[SerializeField]
	[HideInInspector]
	private InputActionReference m_SubmitAction;

	[SerializeField]
	[HideInInspector]
	private InputActionReference m_CancelAction;

	[SerializeField]
	[HideInInspector]
	private InputActionReference m_LeftClickAction;

	[SerializeField]
	[HideInInspector]
	private InputActionReference m_MiddleClickAction;

	[SerializeField]
	[HideInInspector]
	private InputActionReference m_RightClickAction;

	[SerializeField]
	[HideInInspector]
	private InputActionReference m_ScrollWheelAction;

	[SerializeField]
	[HideInInspector]
	private InputActionReference m_TrackedDevicePositionAction;

	[SerializeField]
	[HideInInspector]
	private InputActionReference m_TrackedDeviceOrientationAction;

	[SerializeField]
	private bool m_DeselectOnBackgroundClick = true;

	[SerializeField]
	private UIPointerBehavior m_PointerBehavior;

	private static Dictionary<string, InputActionReferenceState> s_InputActionReferenceCounts = new Dictionary<string, InputActionReferenceState>();

	private bool m_ActionsHooked;

	private bool m_NeedToPurgeStalePointers;

	private Action<InputAction.CallbackContext> m_OnPointDelegate;

	private Action<InputAction.CallbackContext> m_OnMoveDelegate;

	private Action<InputAction.CallbackContext> m_OnLeftClickDelegate;

	private Action<InputAction.CallbackContext> m_OnRightClickDelegate;

	private Action<InputAction.CallbackContext> m_OnMiddleClickDelegate;

	private Action<InputAction.CallbackContext> m_OnScrollWheelDelegate;

	private Action<InputAction.CallbackContext> m_OnTrackedDevicePositionDelegate;

	private Action<InputAction.CallbackContext> m_OnTrackedDeviceOrientationDelegate;

	private Action<object> m_OnControlsChangedDelegate;

	private int m_CurrentPointerId = -1;

	private int m_CurrentPointerIndex = -1;

	internal UIPointerType m_CurrentPointerType;

	internal InlinedArray<int> m_PointerIds;

	internal InlinedArray<InputControl> m_PointerTouchControls;

	internal InlinedArray<PointerModel> m_PointerStates;

	private NavigationModel m_NavigationState;

	public bool deselectOnBackgroundClick
	{
		get
		{
			return m_DeselectOnBackgroundClick;
		}
		set
		{
			m_DeselectOnBackgroundClick = value;
		}
	}

	public UIPointerBehavior pointerBehavior
	{
		get
		{
			return m_PointerBehavior;
		}
		set
		{
			m_PointerBehavior = value;
		}
	}

	public float moveRepeatDelay
	{
		get
		{
			return m_MoveRepeatDelay;
		}
		set
		{
			m_MoveRepeatDelay = value;
		}
	}

	public float moveRepeatRate
	{
		get
		{
			return m_MoveRepeatRate;
		}
		set
		{
			m_MoveRepeatRate = value;
		}
	}

	internal bool ignoreFocus
	{
		get
		{
			return m_IgnoreFocus;
		}
		set
		{
			m_IgnoreFocus = value;
		}
	}

	[Obsolete("'repeatRate' has been obsoleted; use 'moveRepeatRate' instead. (UnityUpgradable) -> moveRepeatRate", false)]
	public float repeatRate
	{
		get
		{
			return moveRepeatRate;
		}
		set
		{
			moveRepeatRate = value;
		}
	}

	[Obsolete("'repeatDelay' has been obsoleted; use 'moveRepeatDelay' instead. (UnityUpgradable) -> moveRepeatDelay", false)]
	public float repeatDelay
	{
		get
		{
			return moveRepeatDelay;
		}
		set
		{
			moveRepeatDelay = value;
		}
	}

	public Transform xrTrackingOrigin
	{
		get
		{
			return m_XRTrackingOrigin;
		}
		set
		{
			m_XRTrackingOrigin = value;
		}
	}

	public float trackedDeviceDragThresholdMultiplier
	{
		get
		{
			return m_TrackedDeviceDragThresholdMultiplier;
		}
		set
		{
			m_TrackedDeviceDragThresholdMultiplier = value;
		}
	}

	public InputActionReference point
	{
		get
		{
			return m_PointAction;
		}
		set
		{
			SwapAction(ref m_PointAction, value, m_ActionsHooked, m_OnPointDelegate);
		}
	}

	public InputActionReference scrollWheel
	{
		get
		{
			return m_ScrollWheelAction;
		}
		set
		{
			SwapAction(ref m_ScrollWheelAction, value, m_ActionsHooked, m_OnScrollWheelDelegate);
		}
	}

	public InputActionReference leftClick
	{
		get
		{
			return m_LeftClickAction;
		}
		set
		{
			SwapAction(ref m_LeftClickAction, value, m_ActionsHooked, m_OnLeftClickDelegate);
		}
	}

	public InputActionReference middleClick
	{
		get
		{
			return m_MiddleClickAction;
		}
		set
		{
			SwapAction(ref m_MiddleClickAction, value, m_ActionsHooked, m_OnMiddleClickDelegate);
		}
	}

	public InputActionReference rightClick
	{
		get
		{
			return m_RightClickAction;
		}
		set
		{
			SwapAction(ref m_RightClickAction, value, m_ActionsHooked, m_OnRightClickDelegate);
		}
	}

	public InputActionReference move
	{
		get
		{
			return m_MoveAction;
		}
		set
		{
			SwapAction(ref m_MoveAction, value, m_ActionsHooked, m_OnMoveDelegate);
		}
	}

	public InputActionReference submit
	{
		get
		{
			return m_SubmitAction;
		}
		set
		{
			SwapAction(ref m_SubmitAction, value, m_ActionsHooked, null);
		}
	}

	public InputActionReference cancel
	{
		get
		{
			return m_CancelAction;
		}
		set
		{
			SwapAction(ref m_CancelAction, value, m_ActionsHooked, null);
		}
	}

	public InputActionReference trackedDeviceOrientation
	{
		get
		{
			return m_TrackedDeviceOrientationAction;
		}
		set
		{
			SwapAction(ref m_TrackedDeviceOrientationAction, value, m_ActionsHooked, m_OnTrackedDeviceOrientationDelegate);
		}
	}

	public InputActionReference trackedDevicePosition
	{
		get
		{
			return m_TrackedDevicePositionAction;
		}
		set
		{
			SwapAction(ref m_TrackedDevicePositionAction, value, m_ActionsHooked, m_OnTrackedDevicePositionDelegate);
		}
	}

	[Obsolete("'trackedDeviceSelect' has been obsoleted; use 'leftClick' instead.", true)]
	public InputActionReference trackedDeviceSelect
	{
		get
		{
			throw new InvalidOperationException();
		}
		set
		{
			throw new InvalidOperationException();
		}
	}

	public InputActionAsset actionsAsset
	{
		get
		{
			return m_ActionsAsset;
		}
		set
		{
			if (value != m_ActionsAsset)
			{
				bool num = IsAnyActionEnabled();
				DisableAllActions();
				m_ActionsAsset = value;
				point = UpdateReferenceForNewAsset(point);
				move = UpdateReferenceForNewAsset(move);
				leftClick = UpdateReferenceForNewAsset(leftClick);
				rightClick = UpdateReferenceForNewAsset(rightClick);
				middleClick = UpdateReferenceForNewAsset(middleClick);
				scrollWheel = UpdateReferenceForNewAsset(scrollWheel);
				submit = UpdateReferenceForNewAsset(submit);
				cancel = UpdateReferenceForNewAsset(cancel);
				if (num)
				{
					EnableAllActions();
				}
			}
		}
	}

	public override void ActivateModule()
	{
		base.ActivateModule();
		GameObject gameObject = base.eventSystem.currentSelectedGameObject;
		if (gameObject == null)
		{
			gameObject = base.eventSystem.firstSelectedGameObject;
		}
		base.eventSystem.SetSelectedGameObject(gameObject, GetBaseEventData());
	}

	public override bool IsPointerOverGameObject(int pointerOrTouchId)
	{
		int num = -1;
		if (pointerOrTouchId < 0)
		{
			if (m_CurrentPointerId != -1)
			{
				num = m_CurrentPointerIndex;
			}
			else if (m_PointerStates.length > 0)
			{
				num = 0;
			}
		}
		else
		{
			num = GetPointerStateIndexFor(pointerOrTouchId);
		}
		if (num == -1)
		{
			return false;
		}
		return m_PointerStates[num].eventData.pointerEnter != null;
	}

	public RaycastResult GetLastRaycastResult(int pointerOrTouchId)
	{
		int pointerStateIndexFor = GetPointerStateIndexFor(pointerOrTouchId);
		if (pointerStateIndexFor == -1)
		{
			return default;
		}
		return m_PointerStates[pointerStateIndexFor].eventData.pointerCurrentRaycast;
	}

	private RaycastResult PerformRaycast(ExtendedPointerEventData eventData)
	{
		if (eventData == null)
		{
			throw new ArgumentNullException("eventData");
		}
		if (eventData.pointerType == UIPointerType.Tracked && TrackedDeviceRaycaster.s_Instances.length > 0)
		{
			for (int i = 0; i < TrackedDeviceRaycaster.s_Instances.length; i++)
			{
				TrackedDeviceRaycaster trackedDeviceRaycaster = TrackedDeviceRaycaster.s_Instances[i];
				m_RaycastResultCache.Clear();
				trackedDeviceRaycaster.PerformRaycast(eventData, m_RaycastResultCache);
				if (m_RaycastResultCache.Count > 0)
				{
					RaycastResult result = m_RaycastResultCache[0];
					m_RaycastResultCache.Clear();
					return result;
				}
			}
			return default;
		}
		base.eventSystem.RaycastAll(eventData, m_RaycastResultCache);
		RaycastResult result2 = BaseInputModule.FindFirstRaycast(m_RaycastResultCache);
		m_RaycastResultCache.Clear();
		return result2;
	}

	private void ProcessPointer(ref PointerModel state)
	{
		ExtendedPointerEventData eventData = state.eventData;
		UIPointerType pointerType = eventData.pointerType;
		if (pointerType == UIPointerType.MouseOrPen && Cursor.lockState == CursorLockMode.Locked)
		{
			eventData.position = new Vector2(-1f, -1f);
			eventData.delta = default;
		}
		else if (pointerType == UIPointerType.Tracked)
		{
			Vector3 position = state.worldPosition;
			Quaternion quaternion = state.worldOrientation;
			if (m_XRTrackingOrigin != null)
			{
				position = m_XRTrackingOrigin.TransformPoint(position);
				quaternion = m_XRTrackingOrigin.rotation * quaternion;
			}
			eventData.trackedDeviceOrientation = quaternion;
			eventData.trackedDevicePosition = position;
		}
		else
		{
			eventData.delta = state.screenPosition - eventData.position;
			eventData.position = state.screenPosition;
		}
		eventData.Reset();
		eventData.pointerCurrentRaycast = PerformRaycast(eventData);
		if (pointerType == UIPointerType.Tracked && eventData.pointerCurrentRaycast.isValid)
		{
			Vector2 screenPosition = eventData.pointerCurrentRaycast.screenPosition;
			eventData.delta = screenPosition - eventData.position;
			eventData.position = eventData.pointerCurrentRaycast.screenPosition;
		}
		eventData.button = PointerEventData.InputButton.Left;
		state.leftButton.CopyPressStateTo(eventData);
		ProcessPointerMovement(ref state, eventData);
		if (state.changedThisFrame || (!(xrTrackingOrigin == null) && state.pointerType == UIPointerType.Tracked))
		{
			ProcessPointerButton(ref state.leftButton, eventData);
			ProcessPointerButtonDrag(ref state.leftButton, eventData);
			ProcessPointerScroll(ref state, eventData);
			eventData.button = PointerEventData.InputButton.Right;
			state.rightButton.CopyPressStateTo(eventData);
			ProcessPointerButton(ref state.rightButton, eventData);
			ProcessPointerButtonDrag(ref state.rightButton, eventData);
			eventData.button = PointerEventData.InputButton.Middle;
			state.middleButton.CopyPressStateTo(eventData);
			ProcessPointerButton(ref state.middleButton, eventData);
			ProcessPointerButtonDrag(ref state.middleButton, eventData);
			state.OnFrameFinished();
		}
	}

	private bool PointerShouldIgnoreTransform(Transform t)
	{
		if (base.eventSystem is MultiplayerEventSystem multiplayerEventSystem && multiplayerEventSystem.playerRoot != null && !t.IsChildOf(multiplayerEventSystem.playerRoot.transform))
		{
			return true;
		}
		return false;
	}

	private void ProcessPointerMovement(ref PointerModel pointer, ExtendedPointerEventData eventData)
	{
		GameObject currentPointerTarget = (((eventData.pointerType == UIPointerType.Touch && pointer.leftButton.wasReleasedThisFrame) || (eventData.pointerType == UIPointerType.MouseOrPen && Cursor.lockState == CursorLockMode.Locked)) ? null : eventData.pointerCurrentRaycast.gameObject);
		ProcessPointerMovement(eventData, currentPointerTarget);
	}

	private void ProcessPointerMovement(ExtendedPointerEventData eventData, GameObject currentPointerTarget)
	{
		if (currentPointerTarget == null || eventData.pointerEnter == null)
		{
			for (int i = 0; i < eventData.hovered.Count; i++)
			{
				ExecuteEvents.Execute(eventData.hovered[i], eventData, ExecuteEvents.pointerExitHandler);
			}
			eventData.hovered.Clear();
			if (currentPointerTarget == null)
			{
				eventData.pointerEnter = null;
				return;
			}
		}
		if (eventData.pointerEnter == currentPointerTarget && (bool)currentPointerTarget)
		{
			return;
		}
		Transform transform = BaseInputModule.FindCommonRoot(eventData.pointerEnter, currentPointerTarget)?.transform;
		if (eventData.pointerEnter != null)
		{
			Transform parent = eventData.pointerEnter.transform;
			while (parent != null && parent != transform)
			{
				ExecuteEvents.Execute(parent.gameObject, eventData, ExecuteEvents.pointerExitHandler);
				eventData.hovered.Remove(parent.gameObject);
				parent = parent.parent;
			}
		}
		eventData.pointerEnter = currentPointerTarget;
		if (currentPointerTarget != null)
		{
			Transform parent2 = currentPointerTarget.transform;
			while (parent2 != null && parent2 != transform && !PointerShouldIgnoreTransform(parent2))
			{
				ExecuteEvents.Execute(parent2.gameObject, eventData, ExecuteEvents.pointerEnterHandler);
				eventData.hovered.Add(parent2.gameObject);
				parent2 = parent2.parent;
			}
		}
	}

	private void ProcessPointerButton(ref PointerModel.ButtonState button, PointerEventData eventData)
	{
		GameObject gameObject = eventData.pointerCurrentRaycast.gameObject;
		if (gameObject != null && PointerShouldIgnoreTransform(gameObject.transform))
		{
			return;
		}
		if (button.wasPressedThisFrame)
		{
			button.pressTime = InputRuntime.s_Instance.unscaledGameTime;
			eventData.delta = Vector2.zero;
			eventData.dragging = false;
			eventData.pressPosition = eventData.position;
			eventData.pointerPressRaycast = eventData.pointerCurrentRaycast;
			eventData.eligibleForClick = true;
			eventData.useDragThreshold = true;
			GameObject eventHandler = ExecuteEvents.GetEventHandler<ISelectHandler>(gameObject);
			if (eventHandler != base.eventSystem.currentSelectedGameObject && (eventHandler != null || m_DeselectOnBackgroundClick))
			{
				base.eventSystem.SetSelectedGameObject(null, eventData);
			}
			GameObject gameObject2 = ExecuteEvents.ExecuteHierarchy(gameObject, eventData, ExecuteEvents.pointerDownHandler);
			if (gameObject2 == null)
			{
				gameObject2 = ExecuteEvents.GetEventHandler<IPointerClickHandler>(gameObject);
			}
			button.clickedOnSameGameObject = gameObject2 == eventData.lastPress && button.pressTime - eventData.clickTime <= 0.3f;
			if (eventData.clickCount > 0 && !button.clickedOnSameGameObject)
			{
				eventData.clickCount = 0;
				eventData.clickTime = 0f;
			}
			eventData.pointerPress = gameObject2;
			eventData.rawPointerPress = gameObject;
			eventData.pointerDrag = ExecuteEvents.GetEventHandler<IDragHandler>(gameObject);
			if (eventData.pointerDrag != null)
			{
				ExecuteEvents.Execute(eventData.pointerDrag, eventData, ExecuteEvents.initializePotentialDrag);
			}
		}
		if (button.wasReleasedThisFrame)
		{
			GameObject eventHandler2 = ExecuteEvents.GetEventHandler<IPointerClickHandler>(gameObject);
			int num;
			if (eventData.pointerPress == eventHandler2)
			{
				num = (eventData.eligibleForClick ? 1 : 0);
				if (num != 0)
				{
					if (button.clickedOnSameGameObject)
					{
						int clickCount = eventData.clickCount + 1;
						eventData.clickCount = clickCount;
					}
					else
					{
						eventData.clickCount = 1;
					}
					eventData.clickTime = InputRuntime.s_Instance.unscaledGameTime;
				}
			}
			else
			{
				num = 0;
			}
			ExecuteEvents.Execute(eventData.pointerPress, eventData, ExecuteEvents.pointerUpHandler);
			if (num != 0)
			{
				ExecuteEvents.Execute(eventData.pointerPress, eventData, ExecuteEvents.pointerClickHandler);
			}
			else if (eventData.dragging && eventData.pointerDrag != null)
			{
				ExecuteEvents.ExecuteHierarchy(gameObject, eventData, ExecuteEvents.dropHandler);
			}
			eventData.eligibleForClick = false;
			eventData.pointerPress = null;
			eventData.rawPointerPress = null;
			if (eventData.dragging && eventData.pointerDrag != null)
			{
				ExecuteEvents.Execute(eventData.pointerDrag, eventData, ExecuteEvents.endDragHandler);
			}
			eventData.dragging = false;
			eventData.pointerDrag = null;
		}
		button.CopyPressStateFrom(eventData);
	}

	private void ProcessPointerButtonDrag(ref PointerModel.ButtonState button, ExtendedPointerEventData eventData)
	{
		if (!eventData.IsPointerMoving() || (eventData.pointerType == UIPointerType.MouseOrPen && Cursor.lockState == CursorLockMode.Locked) || eventData.pointerDrag == null)
		{
			return;
		}
		if (!eventData.dragging && (!eventData.useDragThreshold || (double)(eventData.pressPosition - eventData.position).sqrMagnitude >= (double)base.eventSystem.pixelDragThreshold * (double)base.eventSystem.pixelDragThreshold * (double)((eventData.pointerType == UIPointerType.Tracked) ? m_TrackedDeviceDragThresholdMultiplier : 1f)))
		{
			ExecuteEvents.Execute(eventData.pointerDrag, eventData, ExecuteEvents.beginDragHandler);
			eventData.dragging = true;
		}
		if (eventData.dragging)
		{
			if (eventData.pointerPress != eventData.pointerDrag)
			{
				ExecuteEvents.Execute(eventData.pointerPress, eventData, ExecuteEvents.pointerUpHandler);
				eventData.eligibleForClick = false;
				eventData.pointerPress = null;
				eventData.rawPointerPress = null;
			}
			ExecuteEvents.Execute(eventData.pointerDrag, eventData, ExecuteEvents.dragHandler);
			button.CopyPressStateFrom(eventData);
		}
	}

	private static void ProcessPointerScroll(ref PointerModel pointer, PointerEventData eventData)
	{
		Vector2 scrollDelta = pointer.scrollDelta;
		if (!Mathf.Approximately(scrollDelta.sqrMagnitude, 0f))
		{
			eventData.scrollDelta = scrollDelta;
			ExecuteEvents.ExecuteHierarchy(ExecuteEvents.GetEventHandler<IScrollHandler>(eventData.pointerEnter), eventData, ExecuteEvents.scrollHandler);
		}
	}

	internal void ProcessNavigation(ref NavigationModel navigationState)
	{
		bool flag = false;
		if (base.eventSystem.currentSelectedGameObject != null)
		{
			BaseEventData baseEventData = GetBaseEventData();
			ExecuteEvents.Execute(base.eventSystem.currentSelectedGameObject, baseEventData, ExecuteEvents.updateSelectedHandler);
			flag = baseEventData.used;
		}
		if (!base.eventSystem.sendNavigationEvents)
		{
			return;
		}
		Vector2 vector = navigationState.move;
		if (!flag && (!Mathf.Approximately(vector.x, 0f) || !Mathf.Approximately(vector.y, 0f)))
		{
			float unscaledGameTime = InputRuntime.s_Instance.unscaledGameTime;
			Vector2 moveVector = navigationState.move;
			MoveDirection moveDirection = MoveDirection.None;
			if (moveVector.sqrMagnitude > 0f)
			{
				moveDirection = ((!(Mathf.Abs(moveVector.x) > Mathf.Abs(moveVector.y))) ? ((moveVector.y > 0f) ? MoveDirection.Up : MoveDirection.Down) : ((moveVector.x > 0f) ? MoveDirection.Right : MoveDirection.Left));
			}
			if (moveDirection != m_NavigationState.lastMoveDirection)
			{
				m_NavigationState.consecutiveMoveCount = 0;
			}
			if (moveDirection != MoveDirection.None)
			{
				bool flag2 = true;
				if (m_NavigationState.consecutiveMoveCount != 0)
				{
					flag2 = ((m_NavigationState.consecutiveMoveCount <= 1) ? (unscaledGameTime > m_NavigationState.lastMoveTime + moveRepeatDelay) : (unscaledGameTime > m_NavigationState.lastMoveTime + moveRepeatRate));
				}
				if (flag2)
				{
					AxisEventData axisEventData = m_NavigationState.eventData;
					if (axisEventData == null)
					{
						axisEventData = new ExtendedAxisEventData(base.eventSystem);
						m_NavigationState.eventData = axisEventData;
					}
					axisEventData.Reset();
					axisEventData.moveVector = moveVector;
					axisEventData.moveDir = moveDirection;
					ExecuteEvents.Execute(base.eventSystem.currentSelectedGameObject, axisEventData, ExecuteEvents.moveHandler);
					flag = axisEventData.used;
					m_NavigationState.consecutiveMoveCount++;
					m_NavigationState.lastMoveTime = unscaledGameTime;
					m_NavigationState.lastMoveDirection = moveDirection;
				}
			}
			else
			{
				m_NavigationState.consecutiveMoveCount = 0;
			}
		}
		else
		{
			m_NavigationState.consecutiveMoveCount = 0;
		}
		if (!flag && base.eventSystem.currentSelectedGameObject != null)
		{
			InputAction inputAction = m_SubmitAction?.action;
			InputAction inputAction2 = m_CancelAction?.action;
			BaseEventData baseEventData2 = GetBaseEventData();
			if (inputAction2 != null && inputAction2.WasReleasedThisFrame())
			{
				ExecuteEvents.Execute(base.eventSystem.currentSelectedGameObject, baseEventData2, ExecuteEvents.cancelHandler);
			}
			if (!baseEventData2.used && inputAction != null && inputAction.WasReleasedThisFrame())
			{
				ExecuteEvents.Execute(base.eventSystem.currentSelectedGameObject, baseEventData2, ExecuteEvents.submitHandler);
			}
		}
	}

	private void SwapAction(ref InputActionReference property, InputActionReference newValue, bool actionsHooked, Action<InputAction.CallbackContext> actionCallback)
	{
		if (!(property == newValue) && (!(property != null) || !(newValue != null) || property.action != newValue.action))
		{
			if ((property != null && actionCallback != null) & actionsHooked)
			{
				property.action.performed -= actionCallback;
				property.action.canceled -= actionCallback;
			}
			bool flag = property?.action == null;
			bool flag2 = property?.action != null && property.action.enabled;
			DisableInputAction(property);
			property = newValue;
			if ((newValue?.action != null && actionCallback != null) & actionsHooked)
			{
				property.action.performed += actionCallback;
				property.action.canceled += actionCallback;
			}
			if (base.isActiveAndEnabled && newValue?.action != null && (flag2 | flag))
			{
				EnableInputAction(property);
			}
		}
	}

	public void AssignDefaultActions()
	{
		DefaultInputActions defaultInputActions = new DefaultInputActions();
		actionsAsset = defaultInputActions.asset;
		cancel = InputActionReference.Create(defaultInputActions.UI.Cancel);
		submit = InputActionReference.Create(defaultInputActions.UI.Submit);
		move = InputActionReference.Create(defaultInputActions.UI.Navigate);
		leftClick = InputActionReference.Create(defaultInputActions.UI.Click);
		rightClick = InputActionReference.Create(defaultInputActions.UI.RightClick);
		middleClick = InputActionReference.Create(defaultInputActions.UI.MiddleClick);
		point = InputActionReference.Create(defaultInputActions.UI.Point);
		scrollWheel = InputActionReference.Create(defaultInputActions.UI.ScrollWheel);
		defaultInputActions.Enable();
	}

	protected override void Awake()
	{
		base.Awake();
		m_NavigationState.Reset();
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		UnhookActions();
	}

	protected override void OnEnable()
	{
		base.OnEnable();
		if (m_OnControlsChangedDelegate == null)
		{
			m_OnControlsChangedDelegate = OnControlsChanged;
		}
		InputActionState.s_OnActionControlsChanged.AppendWithCapacity(m_OnControlsChangedDelegate);
		HookActions();
		EnableAllActions();
	}

	protected override void OnDisable()
	{
		base.OnDisable();
		int num = InputActionState.s_OnActionControlsChanged.IndexOfReference(m_OnControlsChangedDelegate);
		if (num != -1)
		{
			InputActionState.s_OnActionControlsChanged.RemoveAtWithCapacity(num);
		}
		DisableAllActions();
		UnhookActions();
	}

	private bool IsAnyActionEnabled()
	{
		if ((m_PointAction?.action?.enabled ?? true) && (m_LeftClickAction?.action?.enabled ?? true) && (m_RightClickAction?.action?.enabled ?? true) && (m_MiddleClickAction?.action?.enabled ?? true) && (m_MoveAction?.action?.enabled ?? true) && (m_SubmitAction?.action?.enabled ?? true) && (m_CancelAction?.action?.enabled ?? true) && (m_ScrollWheelAction?.action?.enabled ?? true) && (m_TrackedDeviceOrientationAction?.action?.enabled ?? true))
		{
			return m_TrackedDevicePositionAction?.action?.enabled ?? true;
		}
		return false;
	}

	private void EnableAllActions()
	{
		EnableInputAction(m_PointAction);
		EnableInputAction(m_LeftClickAction);
		EnableInputAction(m_RightClickAction);
		EnableInputAction(m_MiddleClickAction);
		EnableInputAction(m_MoveAction);
		EnableInputAction(m_SubmitAction);
		EnableInputAction(m_CancelAction);
		EnableInputAction(m_ScrollWheelAction);
		EnableInputAction(m_TrackedDeviceOrientationAction);
		EnableInputAction(m_TrackedDevicePositionAction);
	}

	private void DisableAllActions()
	{
		DisableInputAction(m_PointAction);
		DisableInputAction(m_LeftClickAction);
		DisableInputAction(m_RightClickAction);
		DisableInputAction(m_MiddleClickAction);
		DisableInputAction(m_MoveAction);
		DisableInputAction(m_SubmitAction);
		DisableInputAction(m_CancelAction);
		DisableInputAction(m_ScrollWheelAction);
		DisableInputAction(m_TrackedDeviceOrientationAction);
		DisableInputAction(m_TrackedDevicePositionAction);
	}

	private void EnableInputAction(InputActionReference inputActionReference)
	{
		if (!(inputActionReference == null) && inputActionReference.m_ActionId != null && inputActionReference.action != null)
		{
			if (s_InputActionReferenceCounts.TryGetValue(inputActionReference.m_ActionId, out var value))
			{
				value.refCount++;
				s_InputActionReferenceCounts[inputActionReference.m_ActionId] = value;
			}
			else
			{
				value = new InputActionReferenceState
				{
					refCount = 1,
					enabledByInputModule = !inputActionReference.action.enabled
				};
				s_InputActionReferenceCounts.Add(inputActionReference.m_ActionId, value);
			}
			inputActionReference.action.Enable();
		}
	}

	private void DisableInputAction(InputActionReference inputActionReference)
	{
		if (s_InputActionReferenceCounts.TryGetValue(inputActionReference?.m_ActionId ?? string.Empty, out var value))
		{
			if (value.refCount - 1 == 0 && value.enabledByInputModule)
			{
				inputActionReference?.action?.Disable();
			}
			value.refCount--;
			s_InputActionReferenceCounts[inputActionReference.m_ActionId] = value;
		}
	}

	private int GetPointerStateIndexFor(int pointerOrTouchId)
	{
		if (pointerOrTouchId == m_CurrentPointerId)
		{
			return m_CurrentPointerIndex;
		}
		for (int i = 0; i < m_PointerIds.length; i++)
		{
			if (m_PointerIds[i] == pointerOrTouchId)
			{
				return i;
			}
		}
		for (int j = 0; j < m_PointerStates.length; j++)
		{
			ExtendedPointerEventData eventData = m_PointerStates[j].eventData;
			if (eventData.touchId == pointerOrTouchId || (eventData.touchId != 0 && eventData.device.deviceId == pointerOrTouchId))
			{
				return j;
			}
		}
		return -1;
	}

	private ref PointerModel GetPointerStateForIndex(int index)
	{
		if (index == 0)
		{
			return ref m_PointerStates.firstValue;
		}
		return ref m_PointerStates.additionalValues[index - 1];
	}

	private ref PointerModel GetPointerStateFor(ref InputAction.CallbackContext context)
	{
		int pointerStateIndexFor = GetPointerStateIndexFor(context.control);
		return ref GetPointerStateForIndex(pointerStateIndexFor);
	}

	private int GetPointerStateIndexFor(InputControl control)
	{
		InputDevice device = control.device;
		InputControl parent = control.parent;
		int num = m_PointerTouchControls.IndexOfReference(parent);
		if (num != -1)
		{
			m_CurrentPointerId = m_PointerIds[num];
			m_CurrentPointerIndex = num;
			m_CurrentPointerType = UIPointerType.Touch;
			return num;
		}
		int num2 = device.deviceId;
		int num3 = 0;
		if (parent is TouchControl touchControl)
		{
			num3 = touchControl.touchId.ReadValue();
		}
		else if (parent is Touchscreen touchscreen)
		{
			num3 = touchscreen.primaryTouch.touchId.ReadValue();
		}
		if (num3 != 0)
		{
			num2 = ExtendedPointerEventData.MakePointerIdForTouch(num2, num3);
		}
		if (m_CurrentPointerId == num2)
		{
			return m_CurrentPointerIndex;
		}
		if (num3 == 0)
		{
			for (int i = 0; i < m_PointerIds.length; i++)
			{
				if (m_PointerIds[i] == num2)
				{
					m_CurrentPointerId = num2;
					m_CurrentPointerIndex = i;
					m_CurrentPointerType = m_PointerStates[i].pointerType;
					return i;
				}
			}
		}
		UIPointerType uIPointerType = UIPointerType.None;
		if (num3 != 0)
		{
			uIPointerType = UIPointerType.Touch;
		}
		else if (HaveControlForDevice(device, point))
		{
			uIPointerType = UIPointerType.MouseOrPen;
		}
		else if (HaveControlForDevice(device, trackedDevicePosition))
		{
			uIPointerType = UIPointerType.Tracked;
		}
		if (m_PointerBehavior == UIPointerBehavior.SingleMouseOrPenButMultiTouchAndTrack)
		{
			switch (uIPointerType)
			{
			case UIPointerType.MouseOrPen:
			{
				for (int k = 0; k < m_PointerStates.length; k++)
				{
					if (m_PointerStates[k].pointerType != UIPointerType.MouseOrPen)
					{
						SendPointerExitEventsAndRemovePointer(k);
						k--;
					}
				}
				break;
			}
			default:
			{
				for (int j = 0; j < m_PointerStates.length; j++)
				{
					if (m_PointerStates[j].pointerType == UIPointerType.MouseOrPen)
					{
						SendPointerExitEventsAndRemovePointer(j);
						j--;
					}
				}
				break;
			}
			case UIPointerType.None:
				break;
			}
		}
		if ((m_PointerBehavior == UIPointerBehavior.SingleUnifiedPointer && uIPointerType != UIPointerType.None) || (m_PointerBehavior == UIPointerBehavior.SingleMouseOrPenButMultiTouchAndTrack && uIPointerType == UIPointerType.MouseOrPen))
		{
			if (m_CurrentPointerIndex == -1)
			{
				m_CurrentPointerIndex = AllocatePointer(num2, num3, uIPointerType, control, device, (num3 != 0) ? parent : null);
			}
			else
			{
				ExtendedPointerEventData eventData = GetPointerStateForIndex(m_CurrentPointerIndex).eventData;
				eventData.control = control;
				eventData.device = device;
				eventData.pointerType = uIPointerType;
				eventData.pointerId = num2;
				eventData.touchId = num3;
				eventData.trackedDeviceOrientation = default;
				eventData.trackedDevicePosition = default;
			}
			m_CurrentPointerId = num2;
			m_CurrentPointerType = uIPointerType;
			return m_CurrentPointerIndex;
		}
		int num4 = -1;
		if (uIPointerType != UIPointerType.None)
		{
			num4 = AllocatePointer(num2, num3, uIPointerType, control, device, (num3 != 0) ? parent : null);
		}
		else
		{
			if (m_CurrentPointerId != -1)
			{
				return m_CurrentPointerIndex;
			}
			ReadOnlyArray<InputControl>? readOnlyArray = point?.action?.controls;
			InputDevice inputDevice = ((readOnlyArray.HasValue && readOnlyArray.Value.Count > 0) ? readOnlyArray.Value[0].device : null);
			if (inputDevice != null && !(inputDevice is Touchscreen))
			{
				num4 = AllocatePointer(inputDevice.deviceId, 0, UIPointerType.MouseOrPen, readOnlyArray.Value[0], inputDevice);
			}
			else
			{
				ReadOnlyArray<InputControl>? readOnlyArray2 = trackedDevicePosition?.action?.controls;
				InputDevice inputDevice2 = ((readOnlyArray2.HasValue && readOnlyArray2.Value.Count > 0) ? readOnlyArray2.Value[0].device : null);
				num4 = ((inputDevice2 == null) ? AllocatePointer(num2, 0, UIPointerType.None, control, device) : AllocatePointer(inputDevice2.deviceId, 0, UIPointerType.Tracked, readOnlyArray2.Value[0], inputDevice2));
			}
		}
		m_CurrentPointerId = num2;
		m_CurrentPointerIndex = num4;
		m_CurrentPointerType = uIPointerType;
		return num4;
	}

	private int AllocatePointer(int pointerId, int touchId, UIPointerType pointerType, InputControl control, InputDevice device, InputControl touchControl = null)
	{
		ExtendedPointerEventData extendedPointerEventData = null;
		if (m_PointerStates.Capacity > m_PointerStates.length)
		{
			extendedPointerEventData = ((m_PointerStates.length != 0) ? m_PointerStates.additionalValues[m_PointerStates.length - 1].eventData : m_PointerStates.firstValue.eventData);
		}
		if (extendedPointerEventData == null)
		{
			extendedPointerEventData = new ExtendedPointerEventData(base.eventSystem);
		}
		extendedPointerEventData.pointerId = pointerId;
		extendedPointerEventData.touchId = touchId;
		extendedPointerEventData.pointerType = pointerType;
		extendedPointerEventData.control = control;
		extendedPointerEventData.device = device;
		m_PointerIds.AppendWithCapacity(pointerId);
		m_PointerTouchControls.AppendWithCapacity(touchControl);
		return m_PointerStates.AppendWithCapacity(new PointerModel(extendedPointerEventData));
	}

	private void SendPointerExitEventsAndRemovePointer(int index)
	{
		ExtendedPointerEventData eventData = m_PointerStates[index].eventData;
		if (eventData.pointerEnter != null)
		{
			ProcessPointerMovement(eventData, null);
		}
		RemovePointerAtIndex(index);
	}

	private void RemovePointerAtIndex(int index)
	{
		if (m_PointerStates[index].eventData.pointerEnter != null)
		{
			Debug.Log("Foo");
		}
		ExtendedPointerEventData eventData = m_PointerStates[index].eventData;
		m_PointerIds.RemoveAtByMovingTailWithCapacity(index);
		m_PointerTouchControls.RemoveAtByMovingTailWithCapacity(index);
		m_PointerStates.RemoveAtByMovingTailWithCapacity(index);
		if (index == m_CurrentPointerIndex)
		{
			m_CurrentPointerId = -1;
			m_CurrentPointerIndex = -1;
		}
		eventData.hovered.Clear();
		eventData.device = null;
		eventData.pointerCurrentRaycast = default;
		eventData.pointerPressRaycast = default;
		eventData.pointerPress = null;
		eventData.pointerPress = null;
		eventData.pointerDrag = null;
		eventData.pointerEnter = null;
		eventData.rawPointerPress = null;
		if (m_PointerStates.length == 0)
		{
			m_PointerStates.firstValue.eventData = eventData;
		}
		else
		{
			m_PointerStates.additionalValues[m_PointerStates.length - 1].eventData = eventData;
		}
	}

	private void PurgeStalePointers()
	{
		for (int i = 0; i < m_PointerStates.length; i++)
		{
			InputDevice device = GetPointerStateForIndex(i).eventData.device;
			if (!device.added || (!HaveControlForDevice(device, point) && !HaveControlForDevice(device, trackedDevicePosition) && !HaveControlForDevice(device, trackedDeviceOrientation)))
			{
				SendPointerExitEventsAndRemovePointer(i);
				i--;
			}
		}
		m_NeedToPurgeStalePointers = false;
	}

	private static bool HaveControlForDevice(InputDevice device, InputActionReference actionReference)
	{
		InputAction inputAction = actionReference?.action;
		if (inputAction == null)
		{
			return false;
		}
		ReadOnlyArray<InputControl> controls = inputAction.controls;
		for (int i = 0; i < controls.Count; i++)
		{
			if (controls[i].device == device)
			{
				return true;
			}
		}
		return false;
	}

	private void OnPoint(InputAction.CallbackContext context)
	{
		if (!CheckForRemovedDevice(ref context))
		{
			GetPointerStateFor(ref context).screenPosition = context.ReadValue<Vector2>();
		}
	}

	private void OnLeftClick(InputAction.CallbackContext context)
	{
		if (!CheckForRemovedDevice(ref context))
		{
			ref PointerModel pointerStateFor = ref GetPointerStateFor(ref context);
			pointerStateFor.leftButton.isPressed = context.ReadValueAsButton();
			pointerStateFor.changedThisFrame = true;
		}
	}

	private void OnRightClick(InputAction.CallbackContext context)
	{
		if (!CheckForRemovedDevice(ref context))
		{
			ref PointerModel pointerStateFor = ref GetPointerStateFor(ref context);
			pointerStateFor.rightButton.isPressed = context.ReadValueAsButton();
			pointerStateFor.changedThisFrame = true;
		}
	}

	private void OnMiddleClick(InputAction.CallbackContext context)
	{
		if (!CheckForRemovedDevice(ref context))
		{
			ref PointerModel pointerStateFor = ref GetPointerStateFor(ref context);
			pointerStateFor.middleButton.isPressed = context.ReadValueAsButton();
			pointerStateFor.changedThisFrame = true;
		}
	}

	private bool CheckForRemovedDevice(ref InputAction.CallbackContext context)
	{
		if (context.canceled && !context.control.device.added)
		{
			m_NeedToPurgeStalePointers = true;
			return true;
		}
		return false;
	}

	private void OnScroll(InputAction.CallbackContext context)
	{
		GetPointerStateFor(ref context).scrollDelta = context.ReadValue<Vector2>() * 0.05f;
	}

	private void OnMove(InputAction.CallbackContext context)
	{
		m_NavigationState.move = context.ReadValue<Vector2>();
	}

	private void OnTrackedDeviceOrientation(InputAction.CallbackContext context)
	{
		GetPointerStateFor(ref context).worldOrientation = context.ReadValue<Quaternion>();
	}

	private void OnTrackedDevicePosition(InputAction.CallbackContext context)
	{
		GetPointerStateFor(ref context).worldPosition = context.ReadValue<Vector3>();
	}

	private void OnControlsChanged(object obj)
	{
		m_NeedToPurgeStalePointers = true;
	}

	public override void Process()
	{
		if (m_NeedToPurgeStalePointers)
		{
			PurgeStalePointers();
		}
		if (!base.eventSystem.isFocused && !m_IgnoreFocus)
		{
			for (int i = 0; i < m_PointerStates.length; i++)
			{
				m_PointerStates[i].OnFrameFinished();
			}
			return;
		}
		ProcessNavigation(ref m_NavigationState);
		for (int j = 0; j < m_PointerStates.length; j++)
		{
			ref PointerModel pointerStateForIndex = ref GetPointerStateForIndex(j);
			pointerStateForIndex.eventData.ReadDeviceState();
			pointerStateForIndex.CopyTouchOrPenStateFrom(pointerStateForIndex.eventData);
			ProcessPointer(ref pointerStateForIndex);
			if (pointerStateForIndex.pointerType == UIPointerType.Touch && !pointerStateForIndex.leftButton.isPressed)
			{
				RemovePointerAtIndex(j);
				j--;
			}
		}
	}

	private void HookActions()
	{
		if (!m_ActionsHooked)
		{
			if (m_OnPointDelegate == null)
			{
				m_OnPointDelegate = OnPoint;
			}
			if (m_OnLeftClickDelegate == null)
			{
				m_OnLeftClickDelegate = OnLeftClick;
			}
			if (m_OnRightClickDelegate == null)
			{
				m_OnRightClickDelegate = OnRightClick;
			}
			if (m_OnMiddleClickDelegate == null)
			{
				m_OnMiddleClickDelegate = OnMiddleClick;
			}
			if (m_OnScrollWheelDelegate == null)
			{
				m_OnScrollWheelDelegate = OnScroll;
			}
			if (m_OnMoveDelegate == null)
			{
				m_OnMoveDelegate = OnMove;
			}
			if (m_OnTrackedDeviceOrientationDelegate == null)
			{
				m_OnTrackedDeviceOrientationDelegate = OnTrackedDeviceOrientation;
			}
			if (m_OnTrackedDevicePositionDelegate == null)
			{
				m_OnTrackedDevicePositionDelegate = OnTrackedDevicePosition;
			}
			SetActionCallbacks(install: true);
		}
	}

	private void UnhookActions()
	{
		if (m_ActionsHooked)
		{
			SetActionCallbacks(install: false);
		}
	}

	private void SetActionCallbacks(bool install)
	{
		m_ActionsHooked = install;
		SetActionCallback(m_PointAction, m_OnPointDelegate, install);
		SetActionCallback(m_MoveAction, m_OnMoveDelegate, install);
		SetActionCallback(m_LeftClickAction, m_OnLeftClickDelegate, install);
		SetActionCallback(m_RightClickAction, m_OnRightClickDelegate, install);
		SetActionCallback(m_MiddleClickAction, m_OnMiddleClickDelegate, install);
		SetActionCallback(m_ScrollWheelAction, m_OnScrollWheelDelegate, install);
		SetActionCallback(m_TrackedDeviceOrientationAction, m_OnTrackedDeviceOrientationDelegate, install);
		SetActionCallback(m_TrackedDevicePositionAction, m_OnTrackedDevicePositionDelegate, install);
	}

	private static void SetActionCallback(InputActionReference actionReference, Action<InputAction.CallbackContext> callback, bool install)
	{
		if ((!install && callback == null) || actionReference == null)
		{
			return;
		}
		InputAction action = actionReference.action;
		if (action != null)
		{
			if (install)
			{
				action.performed += callback;
				action.canceled += callback;
			}
			else
			{
				action.performed -= callback;
				action.canceled -= callback;
			}
		}
	}

	private InputActionReference UpdateReferenceForNewAsset(InputActionReference actionReference)
	{
		InputAction inputAction = actionReference?.action;
		if (inputAction == null)
		{
			return null;
		}
		InputActionMap actionMap = inputAction.actionMap;
		InputActionMap inputActionMap = m_ActionsAsset.FindActionMap(actionMap.name);
		if (inputActionMap == null)
		{
			return null;
		}
		InputAction inputAction2 = inputActionMap.FindAction(inputAction.name);
		if (inputAction2 == null)
		{
			return null;
		}
		return InputActionReference.Create(inputAction2);
	}
}
