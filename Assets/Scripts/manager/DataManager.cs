public class DataManager {

    public static DataManager instance = new DataManager();



    public PlayerData playerData;

    public SCEnterRoomMsg roomMsg;


    public DataManager() { 
        playerData = new PlayerData();
    }


    public void SetPlayerName(string name) {
        playerData.username = name;
    }

    public void SetPlayerId(long id)
    {
        playerData.id = id;
    }

    public PlayerData GetPlayerData() { 
        return playerData;
    }


}