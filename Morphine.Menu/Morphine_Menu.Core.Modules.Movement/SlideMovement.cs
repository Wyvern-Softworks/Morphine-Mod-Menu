using GorillaLocomotion;
using Morphine_Menu.Core.Attributes;
using Morphine_Menu.Core.Utilities;
using UnityEngine;

namespace Morphine_Menu.Core.Modules.Movement;

[Mod("Slide", "Movement", "Slide on any surface.", false, 11, ModType.Toggle, false)]
internal class SlideMovement : MonoBehaviour
{
	private Rigidbody rigidbody_0;

	private void Start()
	{
		rigidbody_0 = GameUtilities.GetLocalPlayerRigidbody();
	}

	private void Update()
	{
		if (rigidbody_0 == null)
		{
			return;
		}
		Collider collider = GTPlayer.Instance.bodyCollider;
		if (!(collider.attachedRigidbody.linearVelocity.y <= -0.1f))
		{
			collider = GTPlayer.Instance.bodyCollider;
			if (!(collider.attachedRigidbody.linearVelocity.y >= 0.1f))
			{
				Vector3 vector = GameUtilities.GetHeadForward();
				vector.y = 0f;
				vector.Normalize();
				rigidbody_0.linearVelocity = vector * 5f + new Vector3(0f, rigidbody_0.linearVelocity.y, 0f);
			}
		}
	}
}
