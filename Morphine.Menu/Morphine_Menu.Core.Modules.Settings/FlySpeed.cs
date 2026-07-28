using Morphine_Menu.Core.Attributes;
using Morphine_Menu.Core.Utilities;
using Morphine_Menu.Interface;
using UnityEngine;

namespace Morphine_Menu.Core.Modules.Settings;

[Mod("Fly Speed: 15", "Settings", "Click to cycle fly speed.", false, 18, ModType.Action, false)]
internal class FlySpeed : MonoBehaviour
{
	public static float float_0 = 15f;

	private void OnEnable()
	{
		float_0 += 2.5f;
		if (!(float_0 <= 50f))
		{
			float_0 = 5f;
		}
		BundleManager.SetFlySpeedLabel($"Fly Speed: {float_0:F0}");
		ModConfiguration.SaveIfEnabled();
		Object.Destroy(this);
	}
}
