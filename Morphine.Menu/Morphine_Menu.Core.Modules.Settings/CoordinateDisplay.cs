using Morphine_Menu.Core.Attributes;
using Morphine_Menu.Core.Utilities;
using UnityEngine;

namespace Morphine_Menu.Core.Modules.Settings;

[Mod("Coordinates", "Settings", "Shows XYZ position on screen.", false, 20, ModType.Toggle, false)]
internal class CoordinateDisplay : MonoBehaviour
{
	private float float_0;

	private void Update()
	{
		if (!(Time.time >= float_0 + 1f))
		{
			return;
		}
		float_0 = Time.time;
		try
		{
			Vector3 position = ((Component)GorillaTagger.Instance).transform.position;
			Vector3 vector = position;
			object arg = vector.x;
			vector = position;
			object arg2 = vector.y;
			vector = position;
			NotificationManager.Show($"X:{arg:F1} Y:{arg2:F1} Z:{vector.z:F1}", 1.2f);
		}
		catch
		{
		}
	}
}
