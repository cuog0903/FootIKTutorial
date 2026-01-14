using Unity.VisualScripting;
using UnityEngine;
//Update Random Patrol chuẩn NavMesh
//Mục tiêu bài toán:
//Sinh điểm patrol ngẫu nhiên nhưng luôn hợp lêk
//Đi tuần tra khong kẹt -> Không đứng ngu
//Có delay đứng lại -> trông có hành vi
public class SpawnPatrolPoint
{
    private Vector3[] spawnPosition;
    private int maxTry = 30;
    public Vector3[] SpawnPointAroundEnemy(Vector3 enemyPosition, float radiusPatrol, int maxSpawnPoints)
    {
        spawnPosition = new Vector3[maxSpawnPoints];
        int count = 0;
        
        while (count < maxSpawnPoints)
        {
            float enemyPosX = enemyPosition.x;
            float enemyPosZ = enemyPosition.z;
            Vector3 randomPosition = new Vector3(
                Random.Range(enemyPosX -= radiusPatrol, enemyPosX += radiusPatrol),
                0,
                Random.Range(enemyPosZ -= radiusPatrol, enemyPosZ += radiusPatrol)
            );
            spawnPosition[count] = randomPosition;
            count++;
        }
        return spawnPosition;

    }
    //Version 2: Sử dụng NavMesh.SamplePosition để đảm bảo điểm spawn nằm trên NavMesh
    public bool TryGetRandonPoint(Vector3 center, float radius, out Vector3 result)
    {
        for(int i = 1; i <= maxTry; i++)
        {
            Vector3 randomPoint = center + Random.insideUnitSphere * radius;
            randomPoint.y = center.y;
            if (UnityEngine.AI.NavMesh.SamplePosition(randomPoint, out UnityEngine.AI.NavMeshHit hit, 1.0f, UnityEngine.AI.NavMesh.AllAreas))
            {
                result = hit.position;
                return true;
            }
        }
        result = Vector3.zero;
        return false;
    }


}
