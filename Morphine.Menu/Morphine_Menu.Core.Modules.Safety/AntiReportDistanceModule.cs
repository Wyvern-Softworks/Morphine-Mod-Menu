using Morphine_Menu.Core.Attributes;
using Morphine_Menu.Interface;
using UnityEngine;
using UnityEngine.XR;

namespace Morphine_Menu.Core.Modules.Safety;

[Mod("Anti Report Distance", "Safety", "Triggers (VR) / Click (PC) to adjust.", false, 2, ModType.Toggle, false)]
internal class AntiReportDistanceModule : MonoBehaviour
{
	private float lastAdjustmentTime;

	private float displayedDistance;

	private void Update()
	{
		float rightTrigger = ControllerInputPoller.instance.rightControllerIndexFloat;
		float leftTrigger = ControllerInputPoller.instance.leftControllerIndexFloat;

		if (Time.time > lastAdjustmentTime + 0.01f)
		{
			if (rightTrigger > 0.5f)
			{
				lastAdjustmentTime = Time.time;
				AntiReportModule.float_0 = Mathf.Clamp(AntiReportModule.float_0 + 0.05f, 0.1f, 3f);
			}
			else if (leftTrigger > 0.5f)
			{
				lastAdjustmentTime = Time.time;
				AntiReportModule.float_0 = Mathf.Clamp(AntiReportModule.float_0 - 0.05f, 0.1f, 3f);
			}
		}

		if (Mathf.Abs(displayedDistance - AntiReportModule.float_0) > 0.01f)
		{
			displayedDistance = AntiReportModule.float_0;
			RefreshLabel();
		}
	}

	private void OnDisable()
	{
		RefreshLabel();
	}

	private void OnEnable()
	{
		if (!XRSettings.isDeviceActive)
		{
			AntiReportModule.float_0 += 0.1f;
			if (!(AntiReportModule.float_0 <= 3f))
			{
				AntiReportModule.float_0 = 0.1f;
			}
			AntiReportModule.float_0 = Mathf.Round(AntiReportModule.float_0 * 10f) / 10f;
			RefreshLabel();
			Object.Destroy(this);
		}
		else
		{
			displayedDistance = AntiReportModule.float_0;
			RefreshLabel();
		}
	}

	private static void RefreshLabel()
	{
		BundleManager.SetAntiReportDistanceLabel($"Anti Report Distance: {AntiReportModule.float_0:F1}");
	}
}
