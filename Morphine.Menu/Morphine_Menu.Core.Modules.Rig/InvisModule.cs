using Morphine_Menu.Core.Attributes;
using Morphine_Menu.Core.Modules.Settings;
using Morphine_Menu.Core.Utilities;
using Morphine_Menu_Mat;
using UnityEngine;
using UnityEngine.XR;

namespace Morphine_Menu.Core.Modules.Rig;

[Mod("Invis", "Rig", "Right secondary to go invisible.", false, 2, ModType.Toggle, false)]
internal class InvisModule : MonoBehaviour
{
	private static bool invisActive;

	private bool isInvisible;

	private bool secondaryButtonLatch;

	private Vector3 originalRigPosition;

	private GameObject rightHandIndicator;

	private GameObject leftHandIndicator;

	private float activationTime;

	private bool desktopMode;

	private float rainbowHue;

	public static bool InvisActive
	{
		get => invisActive;
		private set => invisActive = value;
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

	private void OnDisable()
	{
		RestoreRig();
	}

	private void OnDestroy()
	{
		RestoreRig();
	}

	private void Update()
	{
		if (!desktopMode)
		{
			bool secondaryPressed = ControllerInputPoller.instance.rightControllerSecondaryButton;
			if (!secondaryPressed)
			{
				secondaryButtonLatch = false;
			}
			else if (!secondaryButtonLatch)
			{
				secondaryButtonLatch = true;
				isInvisible = !isInvisible;
				if (isInvisible)
				{
					originalRigPosition = GorillaTagger.Instance.offlineVRRig.transform.position;
					activationTime = Time.time;
				}
			}
		}

		InvisActive = isInvisible;
		if (!isInvisible)
		{
			RestoreRigPosition();
			return;
		}

		bool activationWindow = Time.time < activationTime + 1f;
		if (activationWindow)
		{
			MatBridge.SetSerializationRateFor(1000);
		}

		GorillaTagger.Instance.offlineVRRig.enabled = false;
		GorillaTagger.Instance.offlineVRRig.transform.position = originalRigPosition - new Vector3(0f, 10f, 0f);

		if (GhostModule.IsActive)
		{
			GhostModule.ClearHandIndicators();
		}

		UpdateHandIndicators();
		if (activationWindow)
		{
			GameUtilities.FlushOutgoingCommands();
		}
	}

	private void OnEnable()
	{
		desktopMode = !XRSettings.isDeviceActive;
		if (desktopMode)
		{
			isInvisible = true;
			originalRigPosition = GorillaTagger.Instance.offlineVRRig.transform.position;
			activationTime = Time.time;
		}
	}

	private void RestoreRig()
	{
		isInvisible = false;
		InvisActive = false;
		RestoreRigPosition();
	}

	private void RestoreRigPosition()
	{
		DestroyHandIndicators();

		GorillaTagger tagger = GorillaTagger.Instance;
		VRRig rig = tagger != null ? tagger.offlineVRRig : null;
		if (rig != null)
		{
			if (originalRigPosition != Vector3.zero)
			{
				rig.transform.position = originalRigPosition;
			}
			if (!GhostModule.IsActive)
			{
				rig.enabled = true;
			}
		}

		originalRigPosition = Vector3.zero;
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
}
