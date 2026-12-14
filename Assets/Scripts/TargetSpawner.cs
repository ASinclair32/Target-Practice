using UnityEngine;

public class TargetSpawner : MonoBehaviour
{
    private float startDelay = 2;
    private float spawnInterval = 1.5f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        InvokeRepeating("SpawnTarget", startDelay, spawnInterval);
    }


    // Update is called once per frame
    public GameObject[] TargetPrefabs;
    private float spawnRangeX = 20;
    private float spawnPosZ = 30;


    void Update()
    {

    }
    void SpawnTarget()
    {
        int TargetIndex = Random.Range(0, TargetPrefabs.Length);
        Vector3 spawnPos = new Vector3(Random.Range(-spawnRangeX, spawnRangeX), 0,spawnPosZ);
        Instantiate(TargetPrefabs[TargetIndex], spawnPos, TargetPrefabs[TargetIndex].transform.rotation);
    }
}


