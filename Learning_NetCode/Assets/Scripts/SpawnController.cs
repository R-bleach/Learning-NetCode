using UnityEngine;
using System.Collections.Generic;
using DilmerGames.Core.Singletons;
using Unity.Netcode;

public class SpawnController : NetworkSingleton<SpawnController>
{
    [SerializeField]
    private GameObject objectPrefab;

    [SerializeField]
    private int maxObjectInstanceCount = 1;

    [SerializeField]
    private int numbSpawned = 0;

    private void Awake()
    {
        NetworkObjectPool.Instance.InitializePool();
    }

    private void Update()
    {
        SpawnObject();
    }

    public void SpawnObject()
    {
        if (!IsServer) return;

        for (int i = numbSpawned; i < maxObjectInstanceCount; i++)
        {
            GameObject obj = NetworkObjectPool.Instance.GetNetworkObject(objectPrefab).gameObject;
            obj.transform.position = new Vector3(Random.Range(-10, 10), 10, Random.Range(-10, 10));
            obj.GetComponent<NetworkObject>().Spawn();
            numbSpawned++;
        }
    }
}
