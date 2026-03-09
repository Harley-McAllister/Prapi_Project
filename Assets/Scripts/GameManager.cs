using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [SerializeField] public GameObject playerObject;
    [SerializeField] private GameObject spawnPoint;
    public ObjectPool bulletPool;
    public ObjectPool enemyPool;
    public float bulletSpeed = 10f;
    private float maxPoolSize = 5;
    private float numSpawned = 0;
    private int numKilled = 0;
    private int bulletSpawned = 0;
    public int TotalKills = 0;
    public static GameManager instance;

    private void Start()
    {
        instance = this;
    }



    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Mouse0))
        {
            if (bulletSpawned < 7)
            {
                Shoot();
                bulletSpawned++;
            }
        }

        if (numKilled % 5 == 0 && numKilled != 0) 
        {
            numKilled = 0;
            maxPoolSize += 5;
        }
        
        if (numSpawned <= maxPoolSize - 1)
        {
            GameObject enemy = enemyPool.GetObject();
            enemy.transform.position = spawnPoint.transform.position;
            numSpawned++;
        }

        
    }



    void Shoot() 
    {
        GameObject bullet = bulletPool.GetObject();
        bullet.transform.position = playerObject.transform.position - new Vector3(-3,0,1);
        bullet.transform.rotation = playerObject.transform.rotation;

        Rigidbody rb = bullet.GetComponent<Rigidbody>();

        if (rb != null)
        {
            rb.linearVelocity = bullet.transform.forward * bulletSpeed;
        }

        StartCoroutine(DeactivateBullet(bullet));
    }


    public IEnumerator DeactivateBullet(GameObject bullet)
    { 
        yield return new WaitForSeconds(2f);
        bulletPool.ReturnObject(bullet);
        bulletSpawned -= 1;
    }

    public IEnumerator DeactivateBulletOnCollision(GameObject bullet)
    {
        bulletPool.ReturnObject(bullet);
        bulletSpawned -= 1;
        return null;
    }

    public IEnumerator DeactivateEnemy(GameObject enemy)
    {
        Debug.Log("This should deactivate the enemy, pretty please");
        enemyPool.ReturnObject(enemy);
        numSpawned--;
        numKilled++;
        TotalKills++;
        Debug.Log(numKilled);
        return null;
    }

    public void GameOverScreen()
    {
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
        SceneManager.LoadScene(1);
    }

    public void RestartGame()
    {
        Debug.Log("Game Restarted");
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
        Player.instance.SetHealth(10);
        numSpawned = 0;
        numKilled = 0;
        TotalKills = 0;
        SceneManager.LoadScene(0);
    }
}

