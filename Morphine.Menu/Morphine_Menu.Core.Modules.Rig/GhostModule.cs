using Morphine_Menu.Core.Attributes;
using Morphine_Menu.Core.Modules.Settings;
using UnityEngine;
using UnityEngine.XR;

namespace Morphine_Menu.Core.Modules.Rig;

[Mod("Ghost", "Rig", "Left secondary to freeze rig.", false, 1, ModType.Toggle, false)]
internal class GhostModule : MonoBehaviour
{
	private static GhostModule currentInstance;

	private static bool isActive;

	private bool isFrozen;

	private bool secondaryButtonLatch;

	private GameObject rightHandIndicator;

	private GameObject leftHandIndicator;

	private bool desktopMode;

	private float rainbowHue;

	public static bool IsActive
	{
		get => isActive;
		private set => isActive = value;
	}

	private Color GetIndicatorColor()
	{
		if (ThemeOriginalModule.GetCurrentThemeName() == "Rainbow")
		{
			rainbowHue += Time.deltaTime * 0.2f;
			if (rainbowHue > 1f)
			{
				rainbowHue = 0f;
			}
			return Color.HSVToRGB(rainbowHue, 0.8f, 1f);
		}
		return GetCurrentColor();
	}

	private void Update()
	{
		if (!desktopMode)
		{
			bool secondaryPressed = ControllerInputPoller.instance.leftControllerSecondaryButton;
			if (!secondaryPressed)
			{
				secondaryButtonLatch = false;
			}
			else if (!secondaryButtonLatch)
			{
				secondaryButtonLatch = true;
				isFrozen = !isFrozen;
			}
		}

		IsActive = isFrozen;
		if (isFrozen)
		{
			GorillaTagger.Instance.offlineVRRig.enabled = false;
			if (InvisModule.InvisActive)
			{
				DestroyHandIndicators();
			}
			else
			{
				UpdateHandIndicators();
			}
			return;
		}

		DestroyHandIndicators();
		if (!GorillaTagger.Instance.offlineVRRig.enabled && !InvisModule.InvisActive)
		{
			GorillaTagger.Instance.offlineVRRig.enabled = true;
		}
	}

	private void DestroyHandIndicators()
	{
		if (rightHandIndicator != null)
		{
			Object.DestroyImmediate(rightHandIndicator);
			rightHandIndicator = null;
		}

		if (leftHandIndicator != null)
		{
			Object.DestroyImmediate(leftHandIndicator);
			leftHandIndicator = null;
		}
	}

	public static Color GetCurrentColor()
	{
		if (ThemeOriginalModule.GetCurrentThemeName() == "Rainbow")
		{
			return Color.white;
		}
		Color[] array = new Color[11]
		{
			new Color(0.033f, 0.033f, 0.034f, 1f),
			new Color(0.1f, 0.1f, 0.1f, 1f),
			new Color(0.5f, 0.08f, 0.08f, 1f),
			new Color(0.08f, 0.15f, 0.5f, 1f),
			new Color(0.08f, 0.35f, 0.08f, 1f),
			new Color(0.35f, 0.08f, 0.5f, 1f),
			new Color(0.5f, 0.25f, 0f, 1f),
			new Color(0f, 0.35f, 0.45f, 1f),
			new Color(0.5f, 0.15f, 0.35f, 1f),
			new Color(0.5f, 0.4f, 0f, 1f),
			new Color(0.7f, 0.7f, 0.7f, 1f)
		};
		int num = Mathf.Clamp(ThemeOriginalModule.CurrentIndex, 0, array.Length - 1);
		return array[num];
	}

	internal static void ClearHandIndicators()
	{
		if (currentInstance != null)
		{
			currentInstance.DestroyHandIndicators();
		}
	}

	private void UpdateHandIndicators()
	{
		Color color = GetIndicatorColor();
		if (rightHandIndicator == null)
		{
			rightHandIndicator = GameObject.CreatePrimitive(PrimitiveType.Sphere);
			rightHandIndicator.transform.localScale = Vector3.one * 0.1f;
			Object.Destroy(rightHandIndicator.GetComponent<Collider>());
		}
		rightHandIndicator.transform.position = GorillaTagger.Instance.rightHandTransform.position;
		rightHandIndicator.GetComponent<Renderer>().material.color = color;

		if (leftHandIndicator == null)
		{
			leftHandIndicator = GameObject.CreatePrimitive(PrimitiveType.Sphere);
			leftHandIndicator.transform.localScale = Vector3.one * 0.1f;
			Object.Destroy(leftHandIndicator.GetComponent<Collider>());
		}
		leftHandIndicator.transform.position = GorillaTagger.Instance.leftHandTransform.position;
		leftHandIndicator.GetComponent<Renderer>().material.color = color;
	}

	private void OnDestroy()
	{
		RestoreRig();
	}

	private void OnDisable()
	{
		RestoreRig();
	}

	private void OnEnable()
	{
		currentInstance = this;
		desktopMode = !XRSettings.isDeviceActive;
		if (desktopMode)
		{
			isFrozen = true;
		}
	}

	private void RestoreRig()
	{
		isFrozen = false;
		IsActive = false;

		GorillaTagger tagger = GorillaTagger.Instance;
		VRRig rig = tagger != null ? tagger.offlineVRRig : null;
		if (rig != null && !InvisModule.InvisActive)
		{
			rig.enabled = true;
		}

		DestroyHandIndicators();
	}
}
