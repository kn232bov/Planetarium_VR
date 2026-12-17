using System.Collections.Generic;
using System.IO;
using System.Linq;
using SQLite;
using UnityEngine;

public class DatabaseService : MonoBehaviour
{
    public static DatabaseService Instance { get; private set; }

    [Tooltip("Тест: імітує збій SQLite, щоб перевірити запасні дані")]
    public bool forceFallback;

    SQLiteConnection db;
    List<CelestialObject> fallback;

    void Awake()
    {
        Instance = this;
        var seed = SeedData.Create();
        try
        {
            if (forceFallback) throw new System.Exception("Forced fallback (test)");

            string path = Path.Combine(Application.persistentDataPath, "planetarium.db");
            db = new SQLiteConnection(path);
            db.DropTable<CelestialObject>();
            db.CreateTable<CelestialObject>();
            db.InsertAll(seed);
            Debug.Log("SQLite OK: " + path + " (" + db.Table<CelestialObject>().Count() + " rows)");
        }
        catch (System.Exception e)
        {
            Debug.LogError("SQLite failed, using fallback data: " + e.Message);
            db = null;
            fallback = seed;
        }
    }

    void OnDestroy()
    {
        if (db != null) db.Close();
    }

    public CelestialObject Get(string key)
    {
        if (db != null) return db.Find<CelestialObject>(key);
        return fallback.FirstOrDefault(o => o.Key == key);
    }

    public List<CelestialObject> GetAll()
    {
        var list = db != null ? db.Table<CelestialObject>().ToList() : fallback;
        return list.OrderBy(o => o.SortOrder).ToList();
    }
}