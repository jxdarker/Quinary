using Sirenix.OdinInspector;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;

public class PortalMazeRoom : KeySpawnableRoom
{
    public PortalFacility BeginPortal;
    public PortalFacility EndPortal;
    public List<GameObject> Rooms;
    public SlotLootTable table;
    public BoundsInt bounds;
    public GameObject TreasureInstance;

    [SerializeField]
    void Start()
    {
        List<Room> Roomz = new();
        Door DoorStart = new(-1);
        Door DoorEnd = new(-2);
        List<int> WaitForPairing = new();

        for (int i = 0; i < 9; i++)
        {
            Room room = new();
            room.Doors = new();
            for (int j = 0; j < 4; j++)
            {
                room.Doors.Add(new(i * 4 + j));
            }
            Roomz.Add(room);
        }

        for (int i = 0; i < 36; i++)
        {
            WaitForPairing.Add(i);
        }

        LinkAnswer(DoorStart, DoorEnd, Roomz, WaitForPairing);
        LinkOther(Roomz, WaitForPairing);

        GetPortalFromDoor(DoorStart).ToPortalFacility = GetPortalFromDoor(DoorStart.ToDoor);
        GetPortalFromDoor(DoorEnd).ToPortalFacility = GetPortalFromDoor(DoorEnd.ToDoor);

        for (int i = 0; i < 9; i++)
        {
            Room room = Roomz[i];
            for (int j = 0; j < 4; j++)
            {
                Door door = room.Doors[j];
                GetPortalFromDoor(door).ToPortalFacility = GetPortalFromDoor(door.ToDoor);
            }
        }

        var bounds2 = bounds;
        bounds2.RotateAndShiftBounds(transform.position.RoundToInt(), AngleUtilities.RoundToNearest90(transform.rotation.QuatToRotZ()));
        GenerateTreasure(bounds2);

        PortalFacility GetPortalFromDoor(Door door)
        {
            if (door == DoorStart) return BeginPortal;
            else if (door == DoorEnd) return EndPortal;
            else return Rooms[door.DoorIndex / 4].transform.GetChild(door.DoorIndex % 4).GetComponent<PortalFacility>();
        }
    }
    void LinkAnswer(Door DoorStart, Door DoorEnd, List<Room> Rooms, List<int> WaitForPairing)
    {
        List<Door> randomDoors = new();

        randomDoors.Add(DoorStart);

        //先選出四個房間加入至randomRooms
        List<int> numbers9 = new List<int>();
        for (int i = 0; i < 9; i++)
        {
            numbers9.Add(i);
        }

        List<int> randomRooms = RandomUtilities.GetRandomCombination(numbers9, 4);

        //在各randomRooms中挑選兩個門加入randomDoors
        for (int i = 0; i < 4; i++) //一個房間重複一次
        {
            List<int> numbers4 = new List<int>();
            for (int j = 0; j < 4; j++)
            {
                numbers4.Add(j);
            }

            List<int> randomIndexes = RandomUtilities.GetRandomCombination(numbers4, 2);

            for (int j = 0; j < 2; j++)
            {
                randomDoors.Add(Rooms[randomRooms[i]].Doors[numbers4[randomIndexes[j]]]);
                WaitForPairing.Remove(randomRooms[i] * 4 + numbers4[randomIndexes[j]]);
            }
        }

        randomDoors.Add(DoorEnd);

        for (int i = 0; i < 5; i++)
        {
            SetDoor(randomDoors[i * 2], randomDoors[i * 2 + 1]);
        }

    }
    void LinkOther(List<Room> Rooms, List<int> WaitForPairing)
    {
        for (int i = 0; i < 14; i++)
        {
            var rand1 = GetRandomNumberThenRemove(WaitForPairing);
            var rand2 = GetRandomNumberThenRemove(WaitForPairing);
            SetDoor(Rooms[rand1 / 4].Doors[rand1 % 4], Rooms[rand2 / 4].Doors[rand2 % 4]);
        }

        int GetRandomNumberThenRemove(List<int> WaitForPairing)
        {
            var num = Random.Range(0, WaitForPairing.Count);
            var i = WaitForPairing[num];
            WaitForPairing.RemoveAt(num);
            return i;
        }
    }
    private void SetDoor(Door doora, Door doorb)
    {
        doora.ToDoor = doorb;
        doorb.ToDoor = doora;
    }
    private struct Room
    {
        public List<Door> Doors;
    }
    private class Door
    {
        public int DoorIndex;
        public Door ToDoor;
        public Door(int DoorIndex)
        {
            this.DoorIndex = DoorIndex;
        }
    }

    void GenerateTreasure(BoundsInt bounds)
    {
        var treasure = table.SpawnSingleLoot();

        int x = Random.Range(bounds.xMin, bounds.xMax);
        int y = Random.Range(bounds.yMin, bounds.yMax);
        Vector3Int newPos = new(x, y, 0);

        TreasureInstance = ItemFacility.CreateGameObject(treasure, newPos + new Vector3(0.5f, 0.5f, 0), transform);

        spawnables.Add(TreasureInstance.GetComponent<ItemFacility>());
    }

    void OnDrawGizmosSelected()
    {
        var bounds2 = new BoundsInt();
        bounds2.SetMinMax(new Vector3Int(bounds.xMin, bounds.yMin, 0), new Vector3Int(bounds.xMax, bounds.yMax, 1));
        bounds2.RotateAndShiftBounds(transform.position.RoundToInt(), AngleUtilities.RoundToNearest90(transform.rotation.QuatToRotZ()));

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireCube(bounds.center, bounds.size);
    }
}
