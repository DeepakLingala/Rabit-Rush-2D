using UnityEngine;
using System.Collections;

public class StoneSpawner : MonoBehaviour
{
    public GameObject stonePrefab;
    public float spawnInterval = 3f;
    public int maxStones = 5;

    private int currentStoneCount = 0;

    // Ground dimensions (centered at 0,0,0), adjust if needed
    private float groundWidth = 45f;
    private float groundDepth = 35f;
    private float groundY = 0.5f;  // Ground's top surface Y

    void Start()
    {
        InvokeRepeating(nameof(SpawnStone), 2f, spawnInterval);
    }

    void SpawnStone()
    {
        if (currentStoneCount >= maxStones) return;

        float halfWidth = groundWidth / 2f;
        float halfDepth = groundDepth / 2f;

        Vector3 spawnPos = new Vector3(
            Random.Range(-halfWidth + 1f, halfWidth - 1f),
            groundY,
            Random.Range(-halfDepth + 1f, halfDepth - 1f)
        );

        GameObject stone = Instantiate(stonePrefab, spawnPos, Quaternion.identity);
        currentStoneCount++;
        Destroy(stone, 10f);
        StartCoroutine(DecreaseCountAfterDelay(10f));
    }

    IEnumerator DecreaseCountAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        currentStoneCount--;
    }
}
