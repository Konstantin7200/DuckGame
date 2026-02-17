using System.Collections.Generic;
using UnityEngine;

public class GameGeneration : MonoBehaviour
{
    public GameObject[] prefabs;
    public List<GameObject> activeSegments=new List<GameObject>();
    public float SpawnZ = 0;
    public const float prefabLength = 10;
    public float currentSegment = 0;
    public Transform duck;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        for(int i = 0; i < 10; i++)
        {
            Spawn();
        }
    }

    // Update is called once per frame
    void Update()
    {
        if(duck.position.z>currentSegment+prefabLength)
        {
            GameObject removedSegment = activeSegments[0];
            activeSegments.RemoveAt(0);
            Destroy(removedSegment);
            Spawn();
            currentSegment += prefabLength;
        }
    }
    void Spawn()
    {
        GameObject pickedPrefab = prefabs[Random.Range(0, prefabs.Length)];
        pickedPrefab = Instantiate(pickedPrefab, new Vector3(0, 0, SpawnZ), Quaternion.identity);
        activeSegments.Add(pickedPrefab);
        SpawnZ += prefabLength;
    }
}
