using GorillaLocomotion;
using GorillaTag.Gravity;
using UnityEngine;

namespace Morphine_Menu.Core.Modules.Safety;

internal class AntiAprilFools : MonoBehaviour
{
	public static bool bool_0;

	private void OnEnable()
	{
		bool_0 = true;
		try
		{
			GTPlayer.Instance.SetNativeScale(null);
			GTPlayerTransform instance = GTPlayerTransform.Instance;
			Vector3 up = Vector3.up;
			((MonkeGravityController)instance).SetPersonalGravityDirection(up);
		}
		catch
		{
		}
	}

	private void Update()
	{
		try
		{
			if (GTPlayer.Instance.scale != 1f)
			{
				GTPlayer.Instance.SetNativeScale(null);
			}
			GTPlayerTransform instance = GTPlayerTransform.Instance;
			if (instance != null)
			{
				MonkeGravityController monkeGravityController = instance;
				if (monkeGravityController.PersonalGravityDirection != Vector3.up)
				{
					Vector3 up = Vector3.up;
					monkeGravityController = instance;
					monkeGravityController.SetPersonalGravityDirection(up);
				}
			}
		}
		catch
		{
		}
	}

	private void OnDisable()
	{
		bool_0 = false;
	}
}
