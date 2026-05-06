using UnityEngine;

public class CowSpawner : MonoBehaviour
{
    public GameObject cowPrefab;   // prefab sapi
    public Transform spawnPoint;   // titik spawn
    public float spawnInterval = 5f; // jeda antar spawn (detik)
    public float cowLifetime = 10f;  // berapa lama sapi hidup sebelum despawn

    private float timer;

    void Update()
    {
        timer -= Time.deltaTime;

        if (timer <= 0f)
        {
            SpawnCow();
            timer = spawnInterval; // reset timer
        }
    }

    void SpawnCow()
    {
        // Spawn sapi di posisi spawnPoint
        GameObject cow = Instantiate(cowPrefab, spawnPoint.position, Quaternion.identity);

        // Despawn setelah cowLifetime detik
        Destroy(cow, cowLifetime);
    }
}
