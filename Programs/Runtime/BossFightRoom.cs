using System.Collections.Generic;
using UnityEngine;
using System.Linq;
public class BossFightRoom : MonoBehaviour
{
    public List<GameObject> Staris;
    public List<Transform> BossSpawnPoint;
    public bool Spawned;
    public void Start()
    {
        if (!Spawned)
        {
            var bossprefab = RandomUtilities.GetRandom(MapManager.Instance.Series.Bosses, out int index, GameManager.Instance.SaveData.BossList);

            var boss = Instantiate(bossprefab);
            boss.transform.position = RandomUtilities.GetRandom(BossSpawnPoint).position;
            boss.GetComponent<HealthEntity>().OnDead += EnableStairs;
            boss.GetComponent<DropEntity>().LootTable = MapManager.Instance.Series.BossLoots[GameManager.Instance.SaveData.BossList.Count()];

            GameManager.Instance.SaveData.BossList = GameManager.Instance.SaveData.BossList.Append(index).ToArray();
        }
    }
    public void EnableStairs()
    {
        foreach (var stairs in Staris)
        {
            stairs.SetActive(true);
        }
    }
}
