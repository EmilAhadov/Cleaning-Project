using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

public class ObjectPool : MonoBehaviour
{
    [Serializable]
    public struct Pool
    {
        public List<GameObject> pooledObjects;
        public GameObject objectPrefab;
        public int poolSize;


    }
    
    [SerializeField] private Pool[] pools = null;

    [SerializeField] private GameObject parentObject;


    private void Awake()
    {
        for (int j = 0; j < pools.Length; j++)
        {
            pools[j].pooledObjects = new List<GameObject>();

            for (int i = 0; i < pools[j].poolSize; i++)
            {
                GameObject obj = Instantiate(pools[j].objectPrefab);
                obj.SetActive(false);
                obj.transform.SetParent(parentObject.transform, true);

                pools[j].pooledObjects.Add(obj);
            }
        }
    }

    public GameObject GetPooledObject(int objectType)
    {
        if (objectType >= pools.Length)
        {
            return null;
        }

        GameObject obj = pools[objectType].pooledObjects[0];
        pools[objectType].pooledObjects.Remove(obj);

        obj.SetActive(true);

        pools[objectType].pooledObjects.Add(obj);

        return obj;
    }

    public GameObject GetPooledObject(int objectType, Vector3 spawnPos)
    {
        if (objectType >= pools.Length)
        {
            return null;
        }

        GameObject obj = pools[objectType].pooledObjects[0];
        pools[objectType].pooledObjects.Remove(obj);

        obj.SetActive(true);
        obj.transform.position = spawnPos;
        pools[objectType].pooledObjects.Add(obj);


        return obj;
    }

    public GameObject GetPooledObject(int objectType, Vector3 spawnPos, Quaternion spawnRotation)
    {
        if (objectType >= pools.Length)
        {
            return null;
        }

        GameObject obj = pools[objectType].pooledObjects[0];
        pools[objectType].pooledObjects.Remove(obj);

        obj.SetActive(true);
        obj.transform.position = spawnPos;
        obj.transform.rotation = spawnRotation;
        pools[objectType].pooledObjects.Add(obj);


        return obj;
    }

    public List<GameObject> ReturnPoolList(int index)
    {
        return pools[index].pooledObjects;
    }


}

