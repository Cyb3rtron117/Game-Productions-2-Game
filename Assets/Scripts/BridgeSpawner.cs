using UnityEngine;

public class BridgeSpawner : MonoBehaviour
{
    
    public GameObject bridgeSegmentPrefab;   // single segment prefab
    public Transform startPoint;             // first segment position
    public Transform endPoint;               // last segment position
    public int segmentCount = 3;             // how many pieces to spawn
    public bool spawnOnlyOnce = true;

    private GameObject[] spawnedSegments;
    private bool hasSpawned = false;

    public void SpawnBridge()
    {
        if (spawnOnlyOnce && hasSpawned) return;
        if (bridgeSegmentPrefab == null || startPoint == null || endPoint == null)
        {
            Debug.LogWarning("BridgeSpawner missing prefab/startPoint/endPoint.");
            return;
        }

        ClearExistingBridge();

        spawnedSegments = new GameObject[segmentCount];

        for (int i = 0; i < segmentCount; i++)
        {
            float t = segmentCount == 1 ? 0.5f : (float)i / (segmentCount - 1);
            Vector3 spawnPos = Vector3.Lerp(startPoint.position, endPoint.position, t);
            Quaternion spawnRot = Quaternion.LookRotation(endPoint.position - startPoint.position);

            spawnedSegments[i] = Instantiate(bridgeSegmentPrefab, spawnPos, spawnRot);
        }

        hasSpawned = true;
    }

    public void ResetSpawner()
    {
        ClearExistingBridge();
        hasSpawned = false;
    }

    private void ClearExistingBridge()
    {
        if (spawnedSegments != null)
        {
            foreach (var seg in spawnedSegments)
            {
                if (seg != null) Destroy(seg);
            }
        }
    }
}
