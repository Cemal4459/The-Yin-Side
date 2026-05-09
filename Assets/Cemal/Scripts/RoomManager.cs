using UnityEngine;

public class RoomManager : MonoBehaviour
{
    public static RoomManager Instance;

    public Transform whitePlayer;
    public Transform blackPlayer;

    public Room[] rooms;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        if (rooms == null || rooms.Length == 0)
        {
            Debug.LogError("RoomManager: Rooms array boş! Inspector'dan Room_1 ve Room_2 ekle.");
            return;
        }

        foreach (Room room in rooms)
        {
            room.isUnlocked = false;
        }

        rooms[0].isUnlocked = true;

        if (RoomUIManager.Instance != null)
        {
            RoomUIManager.Instance.RefreshButtons();
        }
    }

    public void GoToRoom(Room targetRoom)
    {
        if (!targetRoom.isUnlocked)
        {
            Debug.Log("This room is locked!");
            return;
        }

        MoveToRoom(targetRoom);
    }

    public void UnlockAndGoToRoom(Room targetRoom)
    {
        targetRoom.isUnlocked = true;

        if (RoomUIManager.Instance != null)
        {
            RoomUIManager.Instance.RefreshButtons();
        }

        MoveToRoom(targetRoom);
    }

    private void MoveToRoom(Room targetRoom)
    {
        CameraRoomSystem.Instance.MoveToRoom(targetRoom.transform.position);

        Vector3 spawn = targetRoom.spawnPoint.position;

        whitePlayer.position = spawn + new Vector3(-0.5f, 0f, 0f);
        blackPlayer.position = spawn + new Vector3(0.5f, 0f, 0f);
    }
}