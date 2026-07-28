using BepInEx;
using GorillaLocomotion;
using Morphine_Menu.Core.Attributes;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR;

namespace Morphine_Menu.Core.Modules.Settings;

[Mod("WASD Fly", "Settings", "WASD keys to fly", false, 13, ModType.Toggle, true)]
internal class WASDFlyModule : MonoBehaviour
{
	private static float baseSpeed = 10f;

	private static Vector3 lastPosition = Vector3.zero;

	private static float initialYaw = -1f;

	private static float initialPitch = -1f;

	private static float mouseOriginX;

	private static float mouseOriginY;

	public static float FlySpeed
	{
		get => baseSpeed * GTPlayer.Instance.scale;
		set => baseSpeed = value;
	}

	private void Update()
	{
		if (!XRSettings.isDeviceActive)
		{
			ProcessDesktopFlight();
		}
	}

	private static void ProcessDesktopFlight()
	{
		bool forward = UnityInput.Current.GetKey(KeyCode.W);
		bool left = UnityInput.Current.GetKey(KeyCode.A);
		bool backward = UnityInput.Current.GetKey(KeyCode.S);
		bool right = UnityInput.Current.GetKey(KeyCode.D);
		bool up = UnityInput.Current.GetKey(KeyCode.Space);
		bool down = UnityInput.Current.GetKey(KeyCode.LeftControl);

		if (forward || left || backward || right || up || down)
		{
			GorillaTagger.Instance.rigidbody.linearVelocity = Vector3.zero;
		}

		if (Mouse.current.rightButton.isPressed)
		{
			Transform parent = GorillaTagger.Instance.rightHandTransform.parent;
			Vector3 eulerAngles = parent.rotation.eulerAngles;
			if (initialYaw < 0f)
			{
				initialYaw = eulerAngles.y;
				mouseOriginX = Mouse.current.position.value.x / Screen.width;
			}
			if (initialPitch < 0f)
			{
				initialPitch = eulerAngles.x;
				mouseOriginY = Mouse.current.position.value.y / Screen.height;
			}

			float pitch = initialPitch -
				(Mouse.current.position.value.y / Screen.height - mouseOriginY) * 360f * 1.33f;
			if (pitch > 180f)
			{
				pitch -= 360f;
			}
			pitch = Mathf.Clamp(pitch, -90f, 90f);

			float yaw = initialYaw +
				(Mouse.current.position.value.x / Screen.width - mouseOriginX) * 360f * 1.33f;
			parent.rotation = Quaternion.Euler(pitch, yaw, eulerAngles.z);
		}
		else
		{
			initialYaw = -1f;
			initialPitch = -1f;
		}

		float speed = FlySpeed;
		if (UnityInput.Current.GetKey(KeyCode.LeftShift))
		{
			speed *= 2f;
		}

		Transform playerTransform = GorillaTagger.Instance.rigidbody.transform;
		Transform handParent = GorillaTagger.Instance.rightHandTransform.parent;
		if (forward)
		{
			playerTransform.position += handParent.forward * (Time.deltaTime * speed);
		}
		if (backward)
		{
			playerTransform.position -= handParent.forward * (Time.deltaTime * speed);
		}
		if (left)
		{
			playerTransform.position -= handParent.right * (Time.deltaTime * speed);
		}
		if (right)
		{
			playerTransform.position += handParent.right * (Time.deltaTime * speed);
		}
		if (up)
		{
			playerTransform.position += new Vector3(0f, Time.deltaTime * speed, 0f);
		}
		if (down)
		{
			playerTransform.position -= new Vector3(0f, Time.deltaTime * speed, 0f);
		}

		VRRig.LocalRig.head.rigTarget.transform.rotation =
			GorillaTagger.Instance.headCollider.transform.rotation;

		bool moving = forward || left || backward || right || up || down;
		if (!moving && lastPosition != Vector3.zero)
		{
			playerTransform.position = lastPosition;
		}
		else
		{
			lastPosition = playerTransform.position;
		}
	}
}
