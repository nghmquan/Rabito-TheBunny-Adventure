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
            Debug.LogError($"Thiếu vị trí điểm tới của Enemy");
            enabled = false;
            return;
        }

        pointOne = positionOne.transform.position;
        pointTwo = positionTwo.transform.position;

        targetPosition = positionOne.transform.position;
    }

    private void Update()
    {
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
