using System;
using System.Collections.Generic;
using BepInEx;
using HarmonyLib;
using Morphine_Menu.Core.Utilities;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR;

namespace Morphine_Menu.Core.Input;

public sealed class InputManager
{
	private static InputManager _instance;

	private UnityEngine.XR.InputDevice? _leftDevice;

	private UnityEngine.XR.InputDevice? _rightDevice;

	private readonly Dictionary<LogicalInput, KeyCode> _buttonBindings = new Dictionary<LogicalInput, KeyCode>
	{
		{
			LogicalInput.LeftGrip,
			KeyCode.Mouse0
		},
		{
			LogicalInput.RightGrip,
			KeyCode.Mouse1
		},
		{
			LogicalInput.LeftTrigger,
			KeyCode.Q
		},
		{
			LogicalInput.RightTrigger,
			KeyCode.E
		},
		{
			LogicalInput.LeftPrimaryButton,
			KeyCode.F
		},
		{
			LogicalInput.RightSecondaryButton,
			KeyCode.G
		}
	};

	private readonly Dictionary<LogicalInput, (KeyCode up, KeyCode down, KeyCode left, KeyCode right)> _axisBindings = new Dictionary<LogicalInput, (KeyCode, KeyCode, KeyCode, KeyCode)>
	{
		{
			LogicalInput.LeftStick,
			(KeyCode.W, KeyCode.S, KeyCode.A, KeyCode.D)
		},
		{
			LogicalInput.RightStick,
			(KeyCode.UpArrow, KeyCode.DownArrow, KeyCode.LeftArrow, KeyCode.RightArrow)
		}
	};

	public bool VR
	{
		get
		{
			ref UnityEngine.XR.InputDevice? reference = ref _leftDevice;
			if (!reference.HasValue || !reference.GetValueOrDefault().isValid)
			{
				return _rightDevice?.isValid ?? false;
			}
			return true;
		}
	}

	public static InputManager Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new InputManager();
				_instance.Initialize();
			}
			return _instance;
		}
	}

	private void OnDeviceDisconnected(UnityEngine.XR.InputDevice inputDevice_0)
	{
		UnityEngine.XR.InputDevice inputDevice = inputDevice_0;
		object obj = inputDevice.characteristics;
		Enum flag = InputDeviceCharacteristics.Left;
		Enum obj2 = (Enum)obj;
		obj2.HasFlag(flag);
		object obj3 = inputDevice.characteristics;
		flag = InputDeviceCharacteristics.Right;
		obj2 = (Enum)obj3;
		obj2.HasFlag(flag);
	}

	private bool TryGetVector2(UnityEngine.XR.InputDevice? nullable_2, InputFeatureUsage<Vector2> inputFeatureUsage_0, out Vector2 vector2_0)
	{
		if (nullable_2.HasValue)
		{
			UnityEngine.XR.InputDevice valueOrDefault = nullable_2.GetValueOrDefault();
			UnityEngine.XR.InputDevice inputDevice = valueOrDefault;
			if (inputDevice.TryGetFeatureValue(inputFeatureUsage_0, out vector2_0))
			{
				if (!nullable_2.HasValue)
				{
					goto IL_008b;
				}
				goto IL_0092;
			}
		}
		vector2_0 = Vector2.zero;
		if (!nullable_2.HasValue)
		{
			goto IL_008b;
		}
		goto IL_0092;
		IL_0092:
		return nullable_2.GetValueOrDefault().isValid;
		IL_008b:
		return false;
	}

	private bool TryGetButton(UnityEngine.XR.InputDevice? nullable_2, InputFeatureUsage<bool> inputFeatureUsage_0, out bool bool_2)
	{
		if (nullable_2.HasValue)
		{
			UnityEngine.XR.InputDevice valueOrDefault = nullable_2.GetValueOrDefault();
			UnityEngine.XR.InputDevice inputDevice = valueOrDefault;
			if (inputDevice.TryGetFeatureValue(inputFeatureUsage_0, out bool_2))
			{
				if (!nullable_2.HasValue)
				{
					goto IL_00b5;
				}
				goto IL_00bc;
			}
		}
		bool_2 = false;
		if (!nullable_2.HasValue)
		{
			goto IL_00b5;
		}
		goto IL_00bc;
		IL_00b5:
		return false;
		IL_00bc:
		return nullable_2.GetValueOrDefault().isValid;
	}

	private void RefreshDevices()
	{
		XRNode node = XRNode.LeftHand;
		_leftDevice = InputDevices.GetDeviceAtXRNode(node);
		node = XRNode.RightHand;
		_rightDevice = InputDevices.GetDeviceAtXRNode(node);
	}

	private bool TryGetFloat(UnityEngine.XR.InputDevice? nullable_2, InputFeatureUsage<float> inputFeatureUsage_0, out float float_1)
	{
		if (nullable_2.HasValue)
		{
			UnityEngine.XR.InputDevice valueOrDefault = nullable_2.GetValueOrDefault();
			UnityEngine.XR.InputDevice inputDevice = valueOrDefault;
			if (inputDevice.TryGetFeatureValue(inputFeatureUsage_0, out float_1))
			{
				if (!nullable_2.HasValue)
				{
					goto IL_0087;
				}
				goto IL_008e;
			}
		}
		float_1 = 0f;
		if (!nullable_2.HasValue)
		{
			goto IL_0087;
		}
		goto IL_008e;
		IL_0087:
		return false;
		IL_008e:
		return nullable_2.GetValueOrDefault().isValid;
	}

	public float GetTrigger(LogicalInput logicalInput_0)
	{
		int num = (int)logicalInput_0;
		if (VR)
		{
			switch (num)
			{
			case 2:
			{
				UnityEngine.XR.InputDevice? inputDevice2 = _leftDevice;
				InputFeatureUsage<float> trigger2 = UnityEngine.XR.CommonUsages.trigger;
				float num3 = default(float);
				ref float float_ = ref num3;
				InputFeatureUsage<float> inputFeatureUsage_ = trigger2;
				UnityEngine.XR.InputDevice? nullable_ = inputDevice2;
				InputManager inputManager = this;
				return inputManager.TryGetFloat(nullable_, inputFeatureUsage_, out float_) ? num3 : 0f;
			}
			case 3:
			{
				UnityEngine.XR.InputDevice? inputDevice = _rightDevice;
				InputFeatureUsage<float> trigger = UnityEngine.XR.CommonUsages.trigger;
				float num2 = default(float);
				ref float float_ = ref num2;
				InputFeatureUsage<float> inputFeatureUsage_ = trigger;
				UnityEngine.XR.InputDevice? nullable_ = inputDevice;
				InputManager inputManager = this;
				return inputManager.TryGetFloat(nullable_, inputFeatureUsage_, out float_) ? num2 : 0f;
			}
			default:
				return 0f;
			}
		}
		if (!UnityInput.Current.GetKey(_buttonBindings[(LogicalInput)num]))
		{
			return 0f;
		}
		return 1f;
	}

	private bool GetDesktopButton(LogicalInput logicalInput_0)
	{
		int num = (int)logicalInput_0;
		Dictionary<LogicalInput, KeyCode> dictionary = _buttonBindings;
		LogicalInput logicalInput = (LogicalInput)num;
		int num2 = (int)GeneralExtensions.GetValueSafe<LogicalInput, KeyCode>(dictionary, logicalInput);
		if (num2 == 0)
		{
			return false;
		}
		switch (num)
		{
		case 6:
		case 7:
		{
			IInputSystem current2 = UnityInput.Current;
			KeyCode keyCode = (KeyCode)num2;
			IInputSystem val = current2;
			return val.GetKey(keyCode);
		}
		default:
		{
			IInputSystem current = UnityInput.Current;
			KeyCode keyCode = (KeyCode)num2;
			IInputSystem val = current;
			return val.GetKey(keyCode);
		}
		case 0:
		case 1:
			logicalInput = (LogicalInput)num;
			return GetMouseButton(logicalInput);
		}
	}

	private bool GetVrButton(LogicalInput logicalInput_0)
	{
		switch ((int)logicalInput_0)
		{
		case 0:
		{
			UnityEngine.XR.InputDevice? inputDevice4 = _leftDevice;
			InputFeatureUsage<bool> gripButton2 = UnityEngine.XR.CommonUsages.gripButton;
			bool flag4 = default(bool);
			ref bool bool_ = ref flag4;
			InputFeatureUsage<bool> inputFeatureUsage_ = gripButton2;
			UnityEngine.XR.InputDevice? nullable_ = inputDevice4;
			InputManager inputManager = this;
			return inputManager.TryGetButton(nullable_, inputFeatureUsage_, out bool_) && flag4;
		}
		case 1:
		{
			UnityEngine.XR.InputDevice? inputDevice3 = _rightDevice;
			InputFeatureUsage<bool> gripButton = UnityEngine.XR.CommonUsages.gripButton;
			bool flag3 = default(bool);
			ref bool bool_ = ref flag3;
			InputFeatureUsage<bool> inputFeatureUsage_ = gripButton;
			UnityEngine.XR.InputDevice? nullable_ = inputDevice3;
			InputManager inputManager = this;
			return inputManager.TryGetButton(nullable_, inputFeatureUsage_, out bool_) && flag3;
		}
		case 6:
		{
			UnityEngine.XR.InputDevice? inputDevice2 = _leftDevice;
			InputFeatureUsage<bool> primaryButton = UnityEngine.XR.CommonUsages.primaryButton;
			bool flag2 = default(bool);
			ref bool bool_ = ref flag2;
			InputFeatureUsage<bool> inputFeatureUsage_ = primaryButton;
			UnityEngine.XR.InputDevice? nullable_ = inputDevice2;
			InputManager inputManager = this;
			return inputManager.TryGetButton(nullable_, inputFeatureUsage_, out bool_) && flag2;
		}
		case 7:
		{
			UnityEngine.XR.InputDevice? inputDevice = _rightDevice;
			InputFeatureUsage<bool> secondaryButton = UnityEngine.XR.CommonUsages.secondaryButton;
			bool flag = default(bool);
			ref bool bool_ = ref flag;
			InputFeatureUsage<bool> inputFeatureUsage_ = secondaryButton;
			UnityEngine.XR.InputDevice? nullable_ = inputDevice;
			InputManager inputManager = this;
			return inputManager.TryGetButton(nullable_, inputFeatureUsage_, out bool_) && flag;
		}
		default:
			return false;
		}
	}

	private void OnDeviceConnected(UnityEngine.XR.InputDevice inputDevice_0)
	{
		UnityEngine.XR.InputDevice value = inputDevice_0;
		object obj = value.characteristics;
		Enum flag = InputDeviceCharacteristics.Left;
		Enum obj2 = (Enum)obj;
		if (obj2.HasFlag(flag))
		{
			_leftDevice = value;
		}
		object obj3 = value.characteristics;
		flag = InputDeviceCharacteristics.Right;
		obj2 = (Enum)obj3;
		if (obj2.HasFlag(flag))
		{
			_rightDevice = value;
		}
	}

	private InputManager()
	{
	}

	public Vector2 GetStick(LogicalInput logicalInput_0)
	{
		if (VR)
		{
			Vector2 result;
			switch (logicalInput_0)
			{
			case LogicalInput.LeftStick:
			{
				if (!TryGetVector2(_leftDevice, UnityEngine.XR.CommonUsages.primary2DAxis, out var vector2_2))
				{
					Vector2 zero = Vector2.zero;
					result = zero;
				}
				else
				{
					Vector2 vector2 = vector2_2;
					result = vector2;
				}
				break;
			}
			case LogicalInput.RightStick:
			{
				if (!TryGetVector2(_rightDevice, UnityEngine.XR.CommonUsages.primary2DAxis, out var vector2_))
				{
					result = Vector2.zero;
					break;
				}
				Vector2 vector = vector2_;
				result = vector;
				break;
			}
			default:
				return Vector2.zero;
			}
			return result;
		}
		(KeyCode up, KeyCode down, KeyCode left, KeyCode right) tuple = _axisBindings[logicalInput_0];
		KeyCode item = tuple.up;
		KeyCode item2 = tuple.down;
		KeyCode item3 = tuple.left;
		KeyCode item4 = tuple.right;
		KeyCode keyCode = item4;
		float y;
		if (!UnityInput.Current.GetKey(item3))
		{
			float x = 0f + (UnityInput.Current.GetKey(keyCode) ? 1f : 0f);
			y = ((!UnityInput.Current.GetKey(item2)) ? 0f : (-1f)) + ((!UnityInput.Current.GetKey(item)) ? 0f : 1f);
			return new Vector2(x, y);
		}
		float x2 = -1f + ((!UnityInput.Current.GetKey(keyCode)) ? 0f : 1f);
		y = ((!UnityInput.Current.GetKey(item2)) ? 0f : (-1f)) + ((!UnityInput.Current.GetKey(item)) ? 0f : 1f);
		return new Vector2(x2, y);
	}

	public void Initialize()
	{
		RefreshDevices();
		InputDevices.deviceConnected += OnDeviceConnected;
		InputDevices.deviceDisconnected += OnDeviceDisconnected;
	}

	private bool GetMouseButton(LogicalInput logicalInput_0)
	{
		return (int)logicalInput_0 switch
		{
			0 => Mouse.current.leftButton.isPressed, 
			1 => Mouse.current.rightButton.isPressed, 
			6 => Mouse.current.leftButton.isPressed, 
			7 => Mouse.current.rightButton.isPressed, 
			_ => false, 
		};
	}

	public bool IsPressed(LogicalInput logicalInput_0)
	{
		int num = (int)logicalInput_0;
		LogicalInput logicalInput_1;
		InputManager inputManager;
		if (!VR)
		{
			logicalInput_1 = (LogicalInput)num;
			inputManager = this;
			return inputManager.GetDesktopButton(logicalInput_1);
		}
		logicalInput_1 = (LogicalInput)num;
		inputManager = this;
		return inputManager.GetVrButton(logicalInput_1);
	}
}
