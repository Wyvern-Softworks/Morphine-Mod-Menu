using Morphine_Menu.Core.Attributes;
using Morphine_Menu.Core.Utilities;
using Morphine_Menu.Interface;
using UnityEngine;

namespace Morphine_Menu.Core.Modules.Settings;

[Mod("Menu Hand: Right", "Settings", "Toggle menu between left and right hand.", false, 16, ModType.Action, false)]
internal class MenuHandRightModule : MonoBehaviour
{
	public static bool bool_0;

	private void OnEnable()
	{
		bool_0 = !bool_0;
		BundleManager.SetMenuHandLabel("Menu Hand: " + (bool_0 ? "Left" : "Right"));
		Main.HideVrMenu();
		ModConfiguration.SaveIfEnabled();
		Object.Destroy(this);
	}
}
