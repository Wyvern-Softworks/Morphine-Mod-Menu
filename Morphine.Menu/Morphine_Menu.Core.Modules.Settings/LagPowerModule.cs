using Morphine_Menu.Core.Attributes;
using Morphine_Menu.Core.Utilities;
using Morphine_Menu.Interface;
using UnityEngine;
using UnityEngine.XR;

namespace Morphine_Menu.Core.Modules.Settings;

[Mod("Lag Power", "Settings", "Triggers (VR) / Click (PC) to adjust.", false, 14, ModType.Toggle, false)]
internal class LagPowerModule : MonoBehaviour
{
	public static int int_0 = 400;

	private float float_0;

	private int int_1;

	private void OnEnable()
	{
		if (!XRSettings.isDeviceActive)
		{
			int_0 += 100;
			if (int_0 > 1500)
			{
				int_0 = 100;
			}
			BundleManager.SetLagPowerLabel($"Lag Power: {int_0}");
			ModConfiguration.SaveIfEnabled();
			Object.Destroy(this);
		}
		else
		{
			int_1 = int_0;
			BundleManager.SetLagPowerLabel($"Lag Power: {int_0}");
		}
	}

	private void Update()
	{
		float rightControllerIndexFloat = ControllerInputPoller.instance.rightControllerIndexFloat;
		float leftControllerIndexFloat = ControllerInputPoller.instance.leftControllerIndexFloat;
		if (!(Time.time <= float_0 + 0.02f))
		{
			if (!(rightControllerIndexFloat <= 0.5f))
			{
				float_0 = Time.time;
				int_0 = Mathf.Clamp(int_0 + 10, 100, 1500);
			}
			else if (!(leftControllerIndexFloat <= 0.5f))
			{
				float_0 = Time.time;
				int_0 = Mathf.Clamp(int_0 - 10, 100, 1500);
				if (int_1 != int_0)
				{
					goto IL_0162;
				}
				return;
			}
		}
		if (int_1 == int_0)
		{
			return;
		}
		goto IL_0162;
		IL_0162:
		int_1 = int_0;
		BundleManager.SetLagPowerLabel($"Lag Power: {int_0}");
	}

	private void OnDisable()
	{
		BundleManager.SetLagPowerLabel($"Lag Power: {int_0}");
		ModConfiguration.SaveIfEnabled();
	}
}
