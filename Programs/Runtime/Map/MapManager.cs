using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;
using TExtended;
using MoreMountains.Tools;
using DunGen;
using System.Linq;
using UnityEngine.SceneManagement;
using Destructible2D;
using FunkyCode;
using FunkyCode.SpriteExtension;
using System;
using Map;
using CharlieMadeAThing.NeatoTags.Core;
using UnityEditor;

public partial class MapManager : MonoBehaviour
{
    public static MapManager Instance;
    public Tilemap wall;
    public Tilemap floor;
    public Tilemap gas;
    public Tilemap covering;
    public Tilemap fire;

    public TileBase FireTile;

    public QuinaryRuntimeDungeon runtimeDungeon; //分在不同gameobject 不然coroutine會被停掉
    private float _spawnCounter;

    public List<Vector2Int> TrapTiles;

    public DungeonSeries Series;
    public ref DungeonSaveData SaveData => ref GameManager.Instance.SaveData;
    public MapSwitchData MapSwitchData;
    public Transform Root => runtimeDungeon.Root.transform;
    private static string CurrentSaveLocationName => GameManager.GetCurrentSaveLocationName();

    public event Action BeforeGeneration;
    public event Action AfterGeneration;
    public event Action<MapSwitchData> BeforeSwitchLevel;
    public event Action<MapSwitchData> AfterSwitchLevel;

    public bool StopMapGeneration;

    [Header("Tilemap 參考")]
    public TileBase defaultFloorTile;
    public TileBase destructibleTile;    // Tile1 - 可破壞
    public TileBase indestructibleTile;  // Tile2 - 不可破壞

    public void Start()
    {
        Instance = this;
        if (runtimeDungeon)
        {
            runtimeDungeon.Generator.OnGenerationStatusChanged += OnGenerationStatusChanged;
            Initialize();
            StartGotoFloor();
        }
        StartCoroutine(Ticking());
        wall.GetComponent<D2dWallRenderer>().OnModified += UpdateLight;
    }
    void OnDestroy()
    {
        if (runtimeDungeon) runtimeDungeon.Generator.OnGenerationStatusChanged -= OnGenerationStatusChanged;
    }
    private void OnGenerationStatusChanged(DungeonGenerator generator, GenerationStatus status)
    {
        Debug.Log(status);
        if (status == GenerationStatus.Complete)
        {
            StartCoroutine(OnGenerateLevelEnd());
        }
    }
    /*
     * 樓層相關
     */
    public void SwitchFloor(MapSwitchData MapSwitchData)
    {
        StartCoroutine(SwitchFloorC(MapSwitchData));
    }
    public IEnumerator SwitchFloorC(MapSwitchData MapSwitchData)
    {
        if (MapSwitchData.NextLevel < 0) yield break;
        this.MapSwitchData = MapSwitchData;

        BeforeSwitchLevel(MapSwitchData);

        SaveCurrentLevel();

        yield return null;

        UnloadLevel();
        SaveData.SwitchLevel(MapSwitchData.NextLevel);

        yield return null;
        Debug.Log("gotoFloor");
        StartGotoFloor();
    }
    public void Initialize()
    {
        if (ES3.KeyExists("DungeonData", CurrentSaveLocationName, GameManager.settings))
        {
            GameManager.Instance.SaveData = ES3.Load<DungeonSaveData>("DungeonData", CurrentSaveLocationName, GameManager.settings);
        }

        if (GameManager.Instance.SaveData.Character)
        {
            GameManager.Instance.Player = Instantiate(GameManager.Instance.SaveData.Character.Prefab);
        }
        ClientController.Instance.StartControl(GameManager.Instance.Player.GetComponent<ControllableEntity>());

        if (ES3.KeyExists("Player", CurrentSaveLocationName, GameManager.settings))
        {
            ES3.LoadInto("Player", CurrentSaveLocationName, GameManager.Instance.Player, GameManager.settings);
            Debug.Log("loadplayer");
        }
        GameManager.Instance.LoadPlayer();

        CameraController.Instance.Initialize(GameManager.Instance.Player.transform);
    }
    public void StartGotoFloor()
    {
        OnChangeLevelStart();

        if (ES3.KeyExists("Dungeon" + SaveData.CurrentLevel, CurrentSaveLocationName, GameManager.settings))
        {
            LoadLevel(SaveData.CurrentLevel);
            StartCoroutine(OnChangeLevelEnd());
        }
        else
        {
            if (StopMapGeneration) StartCoroutine(OnChangeLevelEnd());
            else GenerateLevel();
        }
    }
    public void UnloadLevel()
    {
        Debug.Log("unload");
        floor.ClearAllTiles();
        wall.ClearAllTiles();
        covering.ClearAllTiles();
        gas.ClearAllTiles();
        fire.ClearAllTiles();

        runtimeDungeon.Generator.CurrentDungeon.Clear();
        runtimeDungeon.Generator.Root.transform.MMDestroyAllChildren();
    }
    public void LoadLevel(int level)
    {
        var ddr = wall.GetComponent<D2dDestructibleRenderer>();
        Debug.Log("load1");
        floor.SetTilesBlock(ES3.Load<BoundsInt>("FloorBounds" + level, CurrentSaveLocationName, GameManager.settings), ES3.Load<TileBase[]>("FloorTiles" + level, CurrentSaveLocationName, GameManager.settings));
        Debug.Log("load2"); 
        wall.SetTilesBlock(ES3.Load<BoundsInt>("WallBounds" + level, CurrentSaveLocationName, GameManager.settings), ES3.Load<TileBase[]>("WallTiles" + level, CurrentSaveLocationName, GameManager.settings));
        ES3.LoadInto("WallDestructibleRenderer" + level, CurrentSaveLocationName, ddr, GameManager.settings);
        ddr.AlphaData = ES3.Load<Texture2D>("WallAlphaTex" + level, CurrentSaveLocationName, GameManager.settings).GetPixels32();
        Debug.Log("load3");
        ddr.NotifyRebuilt();

        ES3.LoadInto("Dungeon" + level, CurrentSaveLocationName, Root.gameObject, GameManager.settings);
        Debug.Log("load4");
    }
    public void GenerateLevel()
    {
        Debug.Log("generate");
        if (CurrentInfo.ShouldGenerateDungeon)
        {
            BoxFill(floor, defaultFloorTile, -250, -250, 249, 249);
            // 先填滿整個地圖為可破壞瓦片 (-250 to +249)
            BoxFill(wall, destructibleTile, -250, -250, 249, 249);

            // 然後覆蓋邊界為不可破壞瓦片
            // 上邊界
            BoxFill(wall, indestructibleTile, -250, 249, 249, 249);
            // 下邊界
            BoxFill(wall, indestructibleTile, -250, -250, 249, -250);
            // 左邊界
            BoxFill(wall, indestructibleTile, -250, -250, -250, 249);
            // 右邊界
            BoxFill(wall, indestructibleTile, 249, -250, 249, 249);
            Debug.Log("done");
            runtimeDungeon.Generator.DungeonFlow = CurrentInfo.DungeonFlow;
            runtimeDungeon.Generate();
        }
        else
        {
            Instantiate(CurrentInfo.Map, Root);
            StartCoroutine(OnGenerateLevelEnd());
        }
    }
    public void SaveCurrentLevel()
    {
        SaveLevel(SaveData.CurrentLevel);
    }
    public void SaveLevel(int level)
    {
        Debug.Log("save");
        var ddr = wall.GetComponent<D2dDestructibleRenderer>();
        ES3.Save("FloorBounds" + level, floor.cellBounds, CurrentSaveLocationName, GameManager.settings);
        ES3.Save("FloorTiles" + level, floor.GetTilesBlock(floor.cellBounds), CurrentSaveLocationName, GameManager.settings);
        ES3.Save("WallBounds" + level, wall.cellBounds, CurrentSaveLocationName, GameManager.settings);
        ES3.Save("WallTiles" + level, wall.GetTilesBlock(wall.cellBounds), CurrentSaveLocationName, GameManager.settings);
        ES3.Save("WallDestructibleRenderer" + SaveData.CurrentLevel, ddr, CurrentSaveLocationName, GameManager.settings);

        var t = new Texture2D(ddr.AlphaWidth, ddr.AlphaHeight);
        t.SetPixels32(ddr.AlphaData);

        ES3.Save<Texture2D>("WallAlphaTex" + SaveData.CurrentLevel, t, CurrentSaveLocationName, GameManager.settings);
        ES3.Save("Dungeon" + level, Root.gameObject, CurrentSaveLocationName, GameManager.settings);
    }


    public IEnumerator OnGenerateLevelEnd()
    {
        Debug.Log("generateend");

        if (GenerateEnemy)
        {
            for (int i = 0; i < CurrentInfo.InitialEnemyAmount; i++)
            {
                NaturalSpawnEntity(runtimeDungeon.Generator.CurrentDungeon.transform);
            }
        }
        if (GenerateTrap) PlaceTrap(runtimeDungeon.Generator.CurrentDungeon.transform);

        yield return null; //等一幀不然Wall和Floor還沒合併好, 房間還沒生成戰利品

        wall.GetComponent<D2dWallRenderer>().Rebuild();

        yield return OnChangeLevelEnd();
    }

    public void OnChangeLevelStart()
    {
        Physics2D.simulationMode = SimulationMode2D.Script; //關閉到直到生成好
        GameManager.Instance.Player.transform.Find("Revealer").gameObject.SetActive(false);
    }
    public IEnumerator OnChangeLevelEnd()
    {
        Debug.Log("changelevelend");

        AfterSwitchLevel?.Invoke(MapSwitchData);

        Debug.Log("end1");
        Physics2D.simulationMode = SimulationMode2D.FixedUpdate;
        GameManager.Instance.Player.transform.Find("Revealer").gameObject.SetActive(true);
        GameManager.Instance.SetMusic(Series.LevelInfos[SaveData.CurrentLevel].Music);

        yield return new WaitForEndOfFrame(); //等一幀不然不能rebuild

        Debug.Log("end2");
        wall.GetComponent<D2dPolygonCollider>().child.transform.MMDestroyAllChildren();
        Debug.Log("end3");

        yield return new WaitForEndOfFrame(); //等一幀不然不能rebuild

        wall.GetComponent<D2dPolygonCollider>().Rebuild();

        yield return new WaitForEndOfFrame(); //等一幀不然不能rebuild

        foreach (var cell in wall.GetComponent<D2dPolygonCollider>().cells)
        {
            foreach (var shape in cell.Shapes)
            {
                var lc = shape.Collider.GetComponent<LightCollider2D>();
                lc.Initialize();
            }
        }
        Light2D.ForceUpdateAll();

        AstarPath.active.Scan();
    }
    private static IEnumerable<Vector3Int> GetCoordinates(Bounds bound)
    {
        // 將minx和miny向下取整
        int minXInt = Mathf.FloorToInt(bound.min.x + 0.5f);
        int minYInt = Mathf.FloorToInt(bound.min.y + 0.5f);

        // 將maxx和maxy向上取整
        int maxXInt = Mathf.CeilToInt(bound.max.x + 0.5f);
        int maxYInt = Mathf.CeilToInt(bound.max.y + 0.5f);

        // 遍歷取整後的範圍內的所有座標
        for (int x = minXInt; x <= maxXInt; x++)
        {
            for (int y = minYInt; y <= maxYInt; y++)
            {
                yield return new Vector3Int(x, y, 0);
            }
        }
    }
    public string TextureToString(Texture2D texture)
    {
        byte[] textureData = texture.EncodeToPNG();  // 或使用 EncodeToJPG()
        return System.Convert.ToBase64String(textureData);
    }

    public Texture2D StringToTexture(string base64,int width, int height)
    {
        byte[] textureData = System.Convert.FromBase64String(base64);
        Texture2D texture = new Texture2D(width, height);
        texture.LoadImage(textureData);
        return texture;
    }
    public void BoxFill(Tilemap map, TileBase tile, int startx, int starty, int endx ,int endy)
    {
        //Determine directions on X and Y axis
        var xDir = startx < endx ? 1 : -1;
        var yDir = starty < endy ? 1 : -1;
        //How many tiles on each axis?
        int xCols = 1 + Mathf.Abs(startx - endx);
        int yCols = 1 + Mathf.Abs(starty - endy);
        //Start painting
        for (var x = 0; x < xCols; x++)
        {
            for (var y = 0; y < yCols; y++)
            {
                var tilePos = new Vector3Int(startx + x * xDir, starty + y * yDir, 0);
                map.SetTile(tilePos, tile);
            }
        }
    }

    //Small override, to allow for world position to be passed directly
    public void BoxFill(Tilemap map, TileBase tile, Vector3 start, Vector3 end)
    {
        BoxFill(map, tile, map.WorldToCell(start), map.WorldToCell(end));
    }
}