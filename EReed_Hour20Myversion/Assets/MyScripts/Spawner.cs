using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    public GameObject powerupPrefab;
    public GameObject[] obstaclePrefabs;
    public float spawnCycle = .5f;

    GameManager manager;
    float elapsedTime;
    bool spawnPowerup = true;

    void Start()
    {
        manager = GetComponent<GameManager>();
    }

    void Update()
    {
        elapsedTime += Time.deltaTime;

        if (elapsedTime > spawnCycle)
        {
            GameObject temp;

            if (spawnPowerup)
            {
                if (powerupPrefab == null)
                {
                    Debug.LogError("Powerup Prefab is not assigned.");
                    return;
                }

                temp = Instantiate(powerupPrefab);
            }
            else
            {
                if (obstaclePrefabs == null || obstaclePrefabs.Length == 0)
                {
                    Debug.LogError("No obstacle prefabs are assigned.");
                    return;
                }

                int obstacleIndex = Random.Range(0, obstaclePrefabs.Length);
                temp = Instantiate(obstaclePrefabs[obstacleIndex]);
            }

            Vector3 position = temp.transform.position;
            position.x = Random.Range(-3f, 3f);
            temp.transform.position = position;

            Collidable col = temp.GetComponent<Collidable>();

            if (col == null)
            {
                Debug.LogError("The spawned prefab does not have a Collidable component.");
                Destroy(temp);
                return;
            }

            col.manager = manager;

            elapsedTime = 0;
            spawnPowerup = !spawnPowerup;
        }
    }
}
