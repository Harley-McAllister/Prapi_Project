using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;

public class Enemy : MonoBehaviour
{
    [SerializeField] private int Damage = 1;

    private NavMeshAgent agent;
    private Transform player;


    
    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        player = Object.FindAnyObjectByType<Player>().transform;
        
    }

    
    void Update()
    {
        agent.SetDestination(player.position);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Hit");
            Player.instance.TakeDamage(Damage);
        }

        else if (other.CompareTag("Bullet"))
        {
            Debug.Log("Ahhhh hit");
            GameManager.instance.DeactivateBulletOnCollision(other.gameObject);
            GameManager.instance.DeactivateEnemy(this.gameObject);
            
            
        }
        
    }

}
