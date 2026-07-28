using Morphine_Menu.Core.Attributes;
using Morphine_Menu.Core.Utilities;
using Morphine_Menu.Interface;
using UnityEngine;

namespace Morphine_Menu.Core.Modules.Settings;

[Mod("Speed Boost Power: 40", "Settings", "Click to cycle speed boost power.", false, 19, ModType.Action, false)]
internal class SpeedBoostAmount : MonoBehaviour
{
	public static float float_0 = 40f;

	private void OnEnable()
	{
		float_0 += 5f;
		if (!(float_0 <= 80f))
		{
			float_0 = 10f;
		}
		BundleManager.SetSpeedBoostLabel($"Speed Boost Power: {float_0:F0}");
		ModConfiguration.SaveIfEnabled();
		Object.Destroy(this);
	}
}
