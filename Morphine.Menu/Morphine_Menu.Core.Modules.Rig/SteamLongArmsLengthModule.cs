using Morphine_Menu.Core.Attributes;
using Morphine_Menu.Core.Utilities;
using Morphine_Menu.Interface;
using UnityEngine;
using UnityEngine.XR;

namespace Morphine_Menu.Core.Modules.Rig;

[Mod("Steam Long Arms Length", "Rig", "Triggers (VR) / Click (PC) to adjust.", false, 8, ModType.Toggle, false)]
internal class SteamLongArmsLengthModule : MonoBehaviour
{
	private float float_0;

	private float float_1;

	private void OnDisable()
	{
		BundleManager.SetArmLengthLabel($"Steam Long Arms Length: {SteamLongArmsModule.float_0:F2}");
		ModConfiguration.SaveIfEnabled();
	}

	private void OnEnable()
	{
		if (!XRSettings.isDeviceActive)
		{
			SteamLongArmsModule.float_0 += 0.25f;
			if (!(SteamLongArmsModule.float_0 <= 3f))
			{
				SteamLongArmsModule.float_0 = 0.5f;
			}
			BundleManager.SetArmLengthLabel($"Steam Long Arms Length: {SteamLongArmsModule.float_0:F2}");
			ModConfiguration.SaveIfEnabled();
			Object.Destroy(this);
		}
		else
		{
			float_1 = SteamLongArmsModule.float_0;
			BundleManager.SetArmLengthLabel($"Steam Long Arms Length: {SteamLongArmsModule.float_0:F2}");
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
				SteamLongArmsModule.float_0 = Mathf.Clamp(SteamLongArmsModule.float_0 + 0.02f, 0.5f, 3f);
			}
			else if (!(leftControllerIndexFloat <= 0.5f))
			{
				float_0 = Time.time;
				SteamLongArmsModule.float_0 = Mathf.Clamp(SteamLongArmsModule.float_0 - 0.02f, 0.5f, 3f);
				int num = (((!(Mathf.Abs(float_1 - SteamLongArmsModule.float_0) <= 0.01f)) ? 1 : 0) + -1) * -1 * 1 + 8;
				int num2 = num;
				if (num2 != 8)
				{
					return;
				}
				goto IL_01d2;
			}
		}
		if (Mathf.Abs(float_1 - SteamLongArmsModule.float_0) <= 0.01f)
		{
			return;
		}
		goto IL_01d2;
		IL_01d2:
		float_1 = SteamLongArmsModule.float_0;
		BundleManager.SetArmLengthLabel($"Steam Long Arms Length: {SteamLongArmsModule.float_0:F2}");
	}
}
