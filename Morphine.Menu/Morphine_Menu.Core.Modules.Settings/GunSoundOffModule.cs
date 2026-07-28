using Morphine_Menu.Core.Attributes;
using Morphine_Menu.Core.Utilities;
using Morphine_Menu.Interface;
using UnityEngine;

namespace Morphine_Menu.Core.Modules.Settings;

[Mod("Gun Sound: Off", "Settings", "Toggle gun sound", false, 5, ModType.Action, false)]
internal class GunSoundOffModule : MonoBehaviour
{
	private static bool soundEnabled;

	public static bool SoundEnabled
	{
		get => soundEnabled;
		set => soundEnabled = value;
	}

	private void OnEnable()
	{
		soundEnabled = !soundEnabled;
		ApplyCurrentSetting();
	}

	public static void ApplyCurrentSetting()
	{
		GunUtilities.bool_4 = soundEnabled;
		BundleManager.SetGunSoundLabel("Gun Sound: " + (soundEnabled ? "On" : "Off"));
	}
}
