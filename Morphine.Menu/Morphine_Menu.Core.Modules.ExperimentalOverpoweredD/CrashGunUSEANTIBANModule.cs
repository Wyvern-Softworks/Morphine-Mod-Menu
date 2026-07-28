using System.Linq;
using Morphine_Menu.Core.Attributes;
using Morphine_Menu.Core.Patches;
using Morphine_Menu.Core.Utilities;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine;

namespace Morphine_Menu.Core.Modules.ExperimentalOverpoweredD;

[Mod("Crash Gun [USE ANTIBAN]", "Experimental Overpowered [D?]", "Crashes target.", false, 4, ModType.Toggle, false)]
internal class CrashGunUSEANTIBANModule : MonoBehaviour
{
	private Player player_0;

	private float float_0;

	private static int int_0;

	private void Update()
	{
		CrashGunUSEANTIBANModule crashGunUSEANTIBANModule;
		if (!PhotonNetwork.InRoom)
		{
			crashGunUSEANTIBANModule = this;
			crashGunUSEANTIBANModule.method_0();
			return;
		}
		try
		{
			if (!((RoomInfo)PhotonNetwork.CurrentRoom).CustomProperties["gameMode"].ToString().Contains("MODDED_") && !ValidGameModePatch.bool_0)
			{
				return;
			}
		}
		catch
		{
			if (!ValidGameModePatch.bool_0)
			{
				return;
			}
		}
		GunUtilities.GunResult gunResult = GunUtilities.ProcessGunInput("CrashGunDETECTED", bool_7: true, 0f, bool_8: true);
		GunUtilities.GunResult gunResult2 = gunResult;
		if (!gunResult2.IsActive)
		{
			return;
		}
		gunResult2 = gunResult;
		if (gunResult2.IsShooting)
		{
			gunResult2 = gunResult;
			if (gunResult2.Target != null)
			{
				float time = Time.time;
				crashGunUSEANTIBANModule = this;
				if (!(time <= crashGunUSEANTIBANModule.float_0 + 1f))
				{
					float time2 = Time.time;
					CrashGunUSEANTIBANModule crashGunUSEANTIBANModule2 = this;
					crashGunUSEANTIBANModule2.float_0 = time2;
					crashGunUSEANTIBANModule = this;
					Player player = crashGunUSEANTIBANModule.player_0;
					gunResult2 = gunResult;
					if (player == gunResult2.Target)
					{
						Player player2 = null;
						crashGunUSEANTIBANModule2 = this;
						crashGunUSEANTIBANModule2.player_0 = player2;
					}
					else
					{
						gunResult2 = gunResult;
						Player player2 = gunResult2.Target;
						crashGunUSEANTIBANModule2 = this;
						crashGunUSEANTIBANModule2.player_0 = player2;
					}
				}
			}
		}
		crashGunUSEANTIBANModule = this;
		if (crashGunUSEANTIBANModule.player_0 != null)
		{
			Player[] playerListOthers = PhotonNetwork.PlayerListOthers;
			crashGunUSEANTIBANModule = this;
			if (!Enumerable.Contains<Player>(value: crashGunUSEANTIBANModule.player_0, source: playerListOthers))
			{
				Player player2 = null;
				CrashGunUSEANTIBANModule crashGunUSEANTIBANModule2 = this;
				crashGunUSEANTIBANModule2.player_0 = player2;
			}
		}
		GameUtilities.BroadcastSplashEffect();
		crashGunUSEANTIBANModule = this;
		if (crashGunUSEANTIBANModule.player_0 != null)
		{
			if (int_0 < 4)
			{
				int_0++;
				crashGunUSEANTIBANModule = this;
				PhotonNetwork.SetMasterClient(crashGunUSEANTIBANModule.player_0);
				PhotonNetwork.SetMasterClient(PhotonNetwork.LocalPlayer);
			}
			else
			{
				int_0 = 0;
			}
		}
	}

	private void method_0()
	{
		player_0 = null;
		GunUtilities.ReleaseGun("CrashGunDETECTED");
	}

	private void OnDisable()
	{
		method_0();
	}

	private void OnDestroy()
	{
		method_0();
	}
}
