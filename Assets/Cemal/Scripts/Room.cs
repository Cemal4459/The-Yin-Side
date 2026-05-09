using UnityEngine;

public class Room : MonoBehaviour
{
    public int roomIndex;
    public Transform spawnPoint;

    [HideInInspector]
    public bool isUnlocked = false;
}