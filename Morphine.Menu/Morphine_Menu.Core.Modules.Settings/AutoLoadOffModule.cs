using Morphine_Menu.Core.Attributes;
using Morphine_Menu.Core.Utilities;
using Morphine_Menu.Interface;
using UnityEngine;

namespace Morphine_Menu.Core.Modules.Settings;

[Mod("Auto Load: Off", "Settings", "Save and load mods on startup", false, 11, ModType.Action, false)]
internal class AutoLoadOffModule : MonoBehaviour
{
	private void OnEnable()
	{
		ModConfiguration.ToggleAutoLoad();
		object obj = (ModConfiguration.AutoLoadEnabled ? "On" : "Off");
		BundleManager.SetAutoLoadLabel("Auto Load: " + (string)obj);
	}
}
