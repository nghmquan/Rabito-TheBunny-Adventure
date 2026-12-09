using UnityEngine;

public class EnemyMoving : MonoBehaviour
{
    [SerializeField] private Enemy enemy;
    [SerializeField] private GameObject positionOne;
    [SerializeField] private GameObject positionTwo;

    private Vector3 targetPosition;
    private Vector3 pointOne;
    private Vector3 pointTwo;

    private void Start()
    {
        if(enemy == null)
        {
            enemy = GetComponentInParent<Enemy>();
        }

        if(positionOne == null || positionTwo == null)
        {
            Debug.LogError($"Missing enemy arrival point location");
            enabled = false;
            return;
        }

        pointOne = positionOne.transform.position;
        pointTwo = positionTwo.transform.position;

        targetPosition = positionOne.transform.position;
    }

    private void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.IsPaused)
        {
            return;
        }

        Move();
    }

    private void Move()
    {

        enemy.transform.position = Vector3.MoveTowards(enemy.transform.position, targetPosition, enemy.Speed * Time.deltaTime);


        if (Vector2.Distance(enemy.transform.position, targetPosition) < 0.5f)
        {
            targetPosition = targetPosition == pointOne ? pointTwo : pointOne;
        }
    }
}
