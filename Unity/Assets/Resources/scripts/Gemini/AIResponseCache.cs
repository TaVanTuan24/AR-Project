using System.Collections.Generic;
using UnityEngine;

public class AIResponseCache : MonoBehaviour
{
    public static AIResponseCache Instance;

    Dictionary<string, string> cache = new Dictionary<string, string>();

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public bool Has(string key)
    {
        return cache.ContainsKey(key);
    }

    public string Get(string key)
    {
        return cache[key];
    }

    public void Set(string key, string value)
    {
        if (!cache.ContainsKey(key))
        {
            cache.Add(key, value);
        }
    }
}
