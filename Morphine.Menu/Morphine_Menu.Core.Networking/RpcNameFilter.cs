namespace Morphine_Menu.Core.Networking;

public static class RpcNameFilter
{
	public static bool IsGameEntityRpc(string string_0)
	{
		switch (string_0)
		{
		default:
			return string_0 == "DeserializeZoneData";
		case "SendTableDataRPC":
		case "RequestZoneStateRPC":
		case "CreateItemRPC":
		case "CreateItemsRPC":
		case "DestroyItemRPC":
		case "JoinWithItemsRPC":
		case "PlayerLeftZoneRPC":
		case "GrabEntityRPC":
		case "ThrowEntityRPC":
		case "SnapEntityRPC":
		case "AttachEntityRPC":
		case "ApplyStateRPC":
		case "RequestHitRPC":
		case "ApplyHitRPC":
		case "RequestStateRPC":
		case "RequestGrabEntityRPC":
		case "RequestThrowEntityRPC":
		case "RequestSnapEntityRPC":
		case "RequestAttachEntityRPC":
		case "SetOwnershipFromMasterClient":
		case "OwnershipRequested":
		case "OwnershipRequestDenied":
		case "TransferOwnership":
		case "OnZoneInit":
		case "OnZoneCreate":
		case "OnZoneClear":
		case "RequestSetGameStateRPC":
		case "InitTimersMasterRPC":
		case "TriggerUpdateFortuneRPC":
		case "PassCheckpoint_RPC":
		case "ResolveTableData":
		case "UpdateTableNetworkState":
		case "ValidateMigratedGameEntity":
		case "SerializeZoneData":
			return true;
		}
	}

	public static bool IsPartyRpc(string string_0)
	{
		if (!(string_0 == "JoinWithItemsRPC"))
		{
			return string_0 == "RequestPartyGameMode";
		}
		return true;
	}
}
