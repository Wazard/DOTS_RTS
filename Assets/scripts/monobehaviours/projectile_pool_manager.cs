using Unity.Entities;
using UnityEngine;

public class bullet_pool_manager : MonoBehaviour
{
    [SerializeField]private GameObject[] bullet_prefabs;
    [SerializeField] private  int pool_size = 20; // Total number of bullets in the pool
    private GameObject[] pool;
    private int[] current_indexes;

    void Awake()
    {
        pool = new GameObject[pool_size * bullet_prefabs.Length];
        current_indexes = new int[bullet_prefabs.Length];

        for (int i = 0; i < bullet_prefabs.Length; i++)
        {
            for (int j = 0; j < pool_size; j++)
            {
                pool[i * pool_size + j] = Instantiate(bullet_prefabs[i]);
                pool[i * pool_size + j].SetActive(false);
            }
            current_indexes[i] = 0;
        }
    }

    /*public GameObject GetBullet(projectile_type type)
    {
        int index = (int)type;
        int start_index = index * pool_size;
        int current_index = current_indexes[index];

        GameObject bullet = pool[start_index + current_index];
        bullet.SetActive(true);

        current_indexes[index] = (current_indexes[index] + 1) % pool_size;

        return bullet;
    }

    public void ReturnBullet(GameObject bullet, projectile_type type)
    {
        bullet.SetActive(false);
    }*/
}
