using System.Collections.Generic;
using GorillaNetworking;
using Morphine_Menu.Core.Attributes;
using Morphine_Menu.Core.Utilities;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Morphine_Menu.Core.Modules.Settings;

[Mod("Button Clicker", "Settings", "Click buttons with mouse", false, 12, ModType.Toggle, true)]
internal class ButtonClickerModule : MonoBehaviour
{
	private static Camera camera;

	private static float nextClickTime;

	private static readonly Dictionary<string, GameObject> cachedObjects = new Dictionary<string, GameObject>();

	private void Update()
	{
		ProcessDesktopClick();
	}

	private static GameObject FindCachedGameObject(string path)
	{
		if (cachedObjects.TryGetValue(path, out GameObject value))
		{
			return value;
		}

		GameObject gameObject = GameObject.Find(path);
		if (gameObject != null)
		{
			cachedObjects.Add(path, gameObject);
		}
		return gameObject;
	}

	private static void ProcessDesktopClick()
	{
		if (camera == null)
		{
			GameObject shoulderCamera = FindCachedGameObject("Shoulder Camera");
			if (shoulderCamera == null)
			{
				return;
			}
			camera = shoulderCamera.GetComponent<Camera>();
		}

		if (camera == null || Mouse.current == null || !Mouse.current.leftButton.isPressed)
		{
			return;
		}

		Ray ray = camera.ScreenPointToRay(Mouse.current.position.ReadValue());
		if (!Physics.Raycast(ray, out RaycastHit hit, 512f, GameUtilities.GetButtonRaycastLayerMask()) ||
			hit.collider == null ||
			Time.time <= nextClickTime)
		{
			return;
		}

		GameObject handObject = FindCachedGameObject(
			"Player Objects/Player VR Controller/GorillaPlayer/TurnParent/RightHandTriggerCollider");
		Collider handCollider = handObject?.GetComponent<Collider>();
		if (handCollider == null)
		{
			return;
		}

		foreach (Component component in hit.collider.GetComponents<Component>())
		{
			if (component is GorillaPressableButton pressableButton)
			{
				pressableButton.OnTriggerEnter(handCollider);
			}
			else if (component is GorillaPlayerLineButton playerLineButton)
			{
				playerLineButton.OnTriggerEnter(handCollider);
			}
			else if (component is GorillaKeyboardButton keyboardButton)
			{
				nextClickTime = Time.time + 0.1f;
				GameEvents.OnGorrillaKeyboardButtonPressedEvent.Invoke(keyboardButton.Binding);
			}
			else if (component.GetType().Name == "CustomKeyboardKey" && component is IClickable customKey)
			{
				nextClickTime = Time.time + 0.1f;
				customKey.Click(leftHand: false);
			}
		}
	}
}
