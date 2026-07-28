using GorillaLocomotion;
using Morphine_Menu.Core.Attributes;
using Morphine_Menu.Core.Utilities;
using UnityEngine;
using UnityEngine.XR;

namespace Morphine_Menu.Core.Modules.Movement;

[Mod("Checkpoint", "Movement", "Trigger to save position, grip to load.", false, 7, ModType.Toggle, false)]
internal class CheckpointSave : MonoBehaviour
{
	private Vector3 vector3_0;

	private bool bool_0;

	private bool bool_1 = true;

	private bool bool_2 = true;

	private void Update()
	{
		float rightControllerIndexFloat = ControllerInputPoller.instance.rightControllerIndexFloat;
		float num = ControllerInputPoller.GripFloat(XRNode.RightHand);
		if (!(rightControllerIndexFloat <= 0.5f) && bool_1)
		{
			bool_1 = false;
			vector3_0 = GTPlayer.Instance.transform.position;
			bool_0 = true;
			NotificationManager.Show("Checkpoint saved");
		}
		else if (!(rightControllerIndexFloat >= 0.3f))
		{
			bool_1 = true;
			int num2 = (((!(num <= 0.5f)) ? 1 : 0) + -1) * -1 * 3 + 8;
			int num3 = num2;
			if (num3 == 8)
			{
				goto IL_01d4;
			}
			goto IL_022f;
		}
		if (!(num <= 0.5f))
		{
			goto IL_01d4;
		}
		goto IL_022f;
		IL_022f:
		if (!(num >= 0.3f))
		{
			bool_2 = true;
		}
		return;
		IL_01d4:
		if (!bool_2 || !bool_0)
		{
			goto IL_022f;
		}
		bool_2 = false;
		GameUtilities.TeleportLocalPlayer(vector3_0);
		NotificationManager.Show("Teleported to checkpoint");
	}
}
