using System.Collections.Generic;
using UnityEngine;

public class DistanceSpawner : MonoBehaviour
{
    public enum GapOrigins
    {
        Spawner,
        LastSpawnedObject
    }

    [Header("Prefabs to Spawn")]
    public List<GameObject> objectsToSpawn;

    [Header("Gap between objects")]
    public GapOrigins GapOrigin = GapOrigins.Spawner;

    public Vector3 MinimumGap = new Vector3(1f, 1f, 1f);
    public Vector3 MaximumGap = new Vector3(2f, 2f, 2f);

    [Space(10f)]
    [Header("Y Clamp")]
    public float MinimumYClamp = -5f;
    public float MaximumYClamp = 5f;

    [Header("Z Clamp")]
    public float MinimumZClamp = -5f;
    public float MaximumZClamp = 5f;

    [Header("Spawn Settings")]
    public bool spawnRotatedToDirection = true;
    public string playerTag = "Player";
    public float spawnInterval = 2f;
    public float initialMoveSpeed = 1f;
    public float speedIncreaseRate = 0.1f; // Rate at which speed increases over time

    private List<Transform> _spawnedObjects = new List<Transform>();
    private float _timeSinceLastSpawn;
    private GameObject _player;
    private float _moveSpeed; // To store the increasing speed over time

    private void Start()
    {
        if (objectsToSpawn == null || objectsToSpawn.Count == 0)
        {
            Debug.LogError("No objects set to spawn!");
            return;
        }

        _player = GameObject.FindGameObjectWithTag(playerTag);

        if (_player == null)
        {
            Debug.LogError("No player found with tag: " + playerTag);
        }

        _moveSpeed = initialMoveSpeed; // Initialize move speed
    }

    private void Update()
    {
        _timeSinceLastSpawn += Time.deltaTime;

        if (_timeSinceLastSpawn >= spawnInterval)
        {
            CheckSpawn();
            _timeSinceLastSpawn = 0f;
        }

        // Gradually increase move speed
        _moveSpeed += speedIncreaseRate * Time.deltaTime;

        MoveSpawnedObjects();
    }

    private void CheckSpawn()
    {
        if (_player == null) return;

        float distanceToPlayer = Vector3.Distance(_player.transform.position, transform.position);

        if (_spawnedObjects.Count == 0 || !IsActive(_spawnedObjects[_spawnedObjects.Count - 1]))
        {
            SpawnObject(transform.position + GetRandomGap());
        }
        else if (distanceToPlayer > GetNextSpawnDistance())
        {
            Vector3 spawnPosition = transform.position;
            SpawnObject(spawnPosition);
        }
    }

    private void SpawnObject(Vector3 spawnPosition)
    {
        GameObject prefabToSpawn = objectsToSpawn[UnityEngine.Random.Range(0, objectsToSpawn.Count)];
        GameObject newObject = Instantiate(prefabToSpawn, spawnPosition, Quaternion.identity);

        if (spawnRotatedToDirection)
        {
            newObject.transform.rotation = transform.rotation;
        }

        if (_spawnedObjects.Count > 0)
        {
            Transform lastSpawnedTransform = _spawnedObjects[_spawnedObjects.Count - 1];

            if (GapOrigin == GapOrigins.LastSpawnedObject)
            {
                Vector3 gap = GetRandomGap();
                gap.y = Mathf.Clamp(gap.y, MinimumYClamp, MaximumYClamp);
                gap.z = Mathf.Clamp(gap.z, MinimumZClamp, MaximumZClamp);
                newObject.transform.position = lastSpawnedTransform.position + gap;
            }
            else
            {
                newObject.transform.position += GetRandomGap();
            }
        }

        _spawnedObjects.Add(newObject.transform);
    }

    private void MoveSpawnedObjects()
    {
        for (int i = _spawnedObjects.Count - 1; i >= 0; i--)
        {
            if (IsActive(_spawnedObjects[i]))
            {
                // Use the increasing move speed
                _spawnedObjects[i].Translate(-_moveSpeed * Time.deltaTime, 0, 0);
            }
            else
            {
                _spawnedObjects.RemoveAt(i);
            }
        }
    }

    private bool IsActive(Transform obj)
    {
        return obj != null && obj.gameObject.activeInHierarchy;
    }

    private float GetNextSpawnDistance()
    {
        return UnityEngine.Random.Range(MinimumGap.x, MaximumGap.x);
    }

    private Vector3 GetRandomGap()
    {
        return new Vector3(
            UnityEngine.Random.Range(MinimumGap.x, MaximumGap.x),
            UnityEngine.Random.Range(MinimumGap.y, MaximumGap.y),
            UnityEngine.Random.Range(MinimumGap.z, MaximumGap.z)
        );
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireCube(transform.position, MinimumGap);

        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(transform.position, MaximumGap);
    }
}
