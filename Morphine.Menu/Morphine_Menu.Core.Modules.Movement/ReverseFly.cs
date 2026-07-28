using Morphine_Menu.Core.Attributes;
using Morphine_Menu.Core.Utilities;
using UnityEngine;

namespace Morphine_Menu.Core.Modules.Movement;

[Mod("Reverse Fly", "Movement", "Hold left secondary to fly backward.", false, 12, ModType.Toggle, false)]
internal class ReverseFly : MonoBehaviour
{
	private Rigidbody rigidbody_0;

	private void OnDestroy()
	{
		if (rigidbody_0 != null)
		{
			rigidbody_0.useGravity = true;
		}
	}

	private void OnDisable()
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
			if (ControllerInputPoller.instance.leftControllerSecondaryButton)
			{
				Vector3 vector = -GameUtilities.GetHeadForward();
				Vector3 vector2 = vector;
				rigidbody_0.linearVelocity = vector2 * 15f;
				rigidbody_0.useGravity = false;
			}
			else
			{
				rigidbody_0.useGravity = true;
			}
		}
	}

	private void Start()
	{
		rigidbody_0 = GameUtilities.GetLocalPlayerRigidbody();
	}
}
