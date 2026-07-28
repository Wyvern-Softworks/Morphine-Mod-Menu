using Morphine_Menu.Core.Attributes;
using Photon.Pun;
using UnityEngine;

namespace Morphine_Menu.Core.Modules.Overpowered;

[Mod("Silent Snowball", "Overpowered", "Makes your projectiles invisible. [MOUNTAINS]", false, 42, ModType.Toggle, false)]
internal class SilentSnowball : MonoBehaviour
{
	private static bool bool_0;

	public static bool IsEnabled
	{
		get
		{
			return bool_0;
		}
		private set
		{
			bool_0 = value;
		}
	}

	private void OnEnable()
	{
		bool_0 = true;
	}

	private void Update()
	{
		if (!PhotonNetwork.InRoom)
		{
			return;
		}
		SnowballMaker[] array = new SnowballMaker[2]
		{
			SnowballMaker.leftHandInstance,
			SnowballMaker.rightHandInstance
		};
		foreach (SnowballMaker snowballMaker in array)
		{
			Object obj = snowballMaker;
			if (obj == null)
			{
				continue;
			}
			SnowballThrowable[] snowballs = snowballMaker.snowballs;
			foreach (SnowballThrowable snowballThrowable in snowballs)
			{
				obj = snowballThrowable;
				if (!(obj == null))
				{
					Renderer componentInChildren = ((Component)snowballThrowable).GetComponentInChildren<Renderer>();
					obj = componentInChildren;
					if (obj != null && componentInChildren.enabled)
					{
						componentInChildren.enabled = false;
					}
				}
			}
		}
	}

	private void OnDisable()
	{
		bool_0 = false;
		method_0();
	}

	private void OnDestroy()
	{
		bool_0 = false;
		method_0();
	}

	private void method_0()
	{
		SnowballMaker[] array = new SnowballMaker[2]
		{
			SnowballMaker.leftHandInstance,
			SnowballMaker.rightHandInstance
		};
		foreach (SnowballMaker snowballMaker in array)
		{
			Object obj = snowballMaker;
			if (obj == null)
			{
				continue;
			}
			SnowballThrowable[] snowballs = snowballMaker.snowballs;
			foreach (SnowballThrowable snowballThrowable in snowballs)
			{
				obj = snowballThrowable;
				if (!(obj == null))
				{
					Renderer componentInChildren = ((Component)snowballThrowable).GetComponentInChildren<Renderer>();
					obj = componentInChildren;
					if (obj != null)
					{
						componentInChildren.enabled = true;
					}
				}
			}
		}
	}
}
