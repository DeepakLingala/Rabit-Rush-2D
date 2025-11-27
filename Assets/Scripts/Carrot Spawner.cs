using UnityEngine;
using System.Collections;

public class CarrotSpawner : MonoBehaviour
{
    public GameObject carrotPrefab;
    public float spawnInterval = 2f;
    public int maxCarrots = 10;

    private int currentCarrotCount = 0;

    // Ground dimensions (centered at 0,0,0), adjust if needed
    private float groundWidth = 45f;
    private float groundDepth = 35f;
    private float groundY = 0.5f;  // Vertical position of ground surface

    void Start()
    {
        InvokeRepeating(nameof(SpawnCarrot), 1f, spawnInterval);
    }

    void SpawnCarrot()
    {
        if (currentCarrotCount >= maxCarrots) return;

        float halfWidth = groundWidth / 2f;
        float halfDepth = groundDepth / 2f;

        Vector3 spawnPos = new Vector3(
            Random.Range(-halfWidth + 1f, halfWidth - 1f),    // Slightly inset from edges
            groundY,
            Random.Range(-halfDepth + 1f, halfDepth - 1f)
        );

        GameObject carrot = Instantiate(carrotPrefab, spawnPos, Quaternion.identity);
        currentCarrotCount++;
        Destroy(carrot, 15f);
        StartCoroutine(DecreaseCountAfterDelay(15f));
    }

    IEnumerator DecreaseCountAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        currentCarrotCount--;
    }
}
