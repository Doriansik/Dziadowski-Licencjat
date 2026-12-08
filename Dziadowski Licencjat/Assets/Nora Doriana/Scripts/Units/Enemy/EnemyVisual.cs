using UnityEngine;

public class EnemyVisual : MonoBehaviour
{
    [SerializeField] private EnemyManager enemyManager;
    [SerializeField] private Transform spawnPoint;

    private GameObject currentEnemyObject;

    private void OnEnable()
    {
        if (enemyManager != null)
        {
            enemyManager.OnEnemySpawned += SpawnEnemyVisual;
        }
    }

    private void OnDisable()
    {
        if (enemyManager != null)
        {
            enemyManager.OnEnemySpawned -= SpawnEnemyVisual;
        }
    }

    private void SpawnEnemyVisual(EnemyInstance enemyInstance)
    {
        if (currentEnemyObject != null)
        {
            Destroy(currentEnemyObject);
        }

        if (enemyInstance.BaseEnemy.enemyPrefab == null)
        {
            return;
        }

        Transform targetParent = spawnPoint != null ? spawnPoint : transform;
        currentEnemyObject = Instantiate(enemyInstance.BaseEnemy.enemyPrefab, targetParent.position, Quaternion.identity, targetParent);

        EnemyAnimator enemyAnimator = currentEnemyObject.GetComponentInChildren<EnemyAnimator>();
        if (enemyAnimator != null)
        {
            enemyAnimator.Bind(enemyInstance);
        }
    }
}