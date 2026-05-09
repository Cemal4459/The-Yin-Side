using UnityEngine;
using UnityEngine.UI;

public class RoomUIManager : MonoBehaviour
{
    public static RoomUIManager Instance;

    public Button[] roomButtons;

    private void Awake()
    {
        Instance = this;
    }

    public void RefreshButtons()
    {
        for (int i = 0; i < roomButtons.Length; i++)
        {
            Room room = RoomManager.Instance.rooms[i];

            roomButtons[i].interactable = room.isUnlocked;
        }
    }
}