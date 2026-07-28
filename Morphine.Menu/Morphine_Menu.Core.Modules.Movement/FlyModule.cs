using Morphine_Menu.Core.Attributes;
using Morphine_Menu.Core.Modules.Settings;
using Morphine_Menu.Core.Utilities;
using UnityEngine;

namespace Morphine_Menu.Core.Modules.Movement;

[Mod("Fly", "Movement", "Hold right secondary to fly.", false, 4, ModType.Toggle, false)]
internal class FlyModule : MonoBehaviour
{
	private Rigidbody rigidbody_0;

	private void OnDestroy()
	{
		if (rigidbody_0 != null)
		{
			rigidbody_0.useGravity = true;
		}
	}

	private void Update()
	{
		if (!(rigidbody_0 == null))
		{
			if (ControllerInputPoller.instance.rightControllerSecondaryButton)
			{
				Vector3 vector = GameUtilities.GetHeadForward();
				Vector3 vector2 = vector;
				rigidbody_0.linearVelocity = vector2 * FlySpeed.float_0;
				rigidbody_0.useGravity = false;
			}
			else
			{
				rigidbody_0.useGravity = true;
			}
		}
	}

	private void OnDisable()
	{
		if (rigidbody_0 != null)
		{
			rigidbody_0.useGravity = true;
		}
	}

	private void Start()
	{
		rigidbody_0 = GameUtilities.GetLocalPlayerRigidbody();
	}
}
