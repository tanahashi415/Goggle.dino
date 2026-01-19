using UnityEngine;

public class Item : MonoBehaviour
{
    // Enemy
    public GameObject ptera;
    public GameObject cactus1;
    public GameObject cactus2;
    public GameObject cactus4;
    public GameObject cactus1_s;
    public GameObject cactus2_s;
    public GameObject cactus4_s;
    // Item
    public GameObject heart;
    public GameObject goggles;
    // BackGround
    public GameObject cloud;
    //
    public GameObject none;

    private GameObject enemy, item;
    private Vector2 target_enemy, target_cloud, target_item;
    private int rnd_enemy, rnd_item;
    private float position_y_enemy, position_y_cloud, position_y_item;
    private float speed_enemy, speed_cloud;
    private float scale;
    private bool active_enemy, active_cloud, active_item, wait;
    private float border = 13f;

    void Start()
    {
        active_enemy = false;
        active_cloud = false;
        active_item = false;
        wait = false;
    }

    void Update()
    {
        // 敵の管理
        if(!active_enemy)
        {
            rnd_enemy = Random.Range(1, 5);

            if (rnd_enemy == 1)
            {
                enemy = ptera;
                position_y_enemy = Random.Range(-2.0f, 2.0f);
                speed_enemy = 20f;
            }
            else
            {
                if (rnd_enemy == 2)
                {
                    enemy = cactus1;
                }
                else if (rnd_enemy == 3)
                {
                    enemy = cactus2;
                }
                else if (rnd_enemy == 4)
                {
                    enemy = cactus4;
                }
                
                scale = Random.Range(0.05f, 0.07f);
                enemy.transform.localScale = new Vector2(scale, scale);
                position_y_enemy = 15f * scale -3.45f;
                speed_enemy = 20f;
            }

            enemy.transform.position = new Vector2(border, position_y_enemy);
            target_enemy = new Vector2(-border, position_y_enemy);
            active_enemy = true;
            enemy.SetActive(true);
        }
        else if (active_enemy)
        {
            enemy.transform.position = Vector2.MoveTowards(enemy.transform.position, target_enemy, speed_enemy * Time.deltaTime);
            
            if (enemy.transform.position.x < -border + 0.1f)
            {
                active_enemy = false;
            }
            else if (enemy.transform.position.x < 0)
            {
                wait = true;
            }
        }


        if (!active_cloud)
        {
            speed_cloud = Random.Range(5f, 10f);
            position_y_cloud = Random.Range(2.5f, 3.5f);
            cloud.transform.position = new Vector2(border, position_y_cloud);
            target_cloud = new Vector2(-border, position_y_cloud);
            active_cloud = true;
            cloud.SetActive(true);
        }
        else if (active_cloud)
        {
            cloud.transform.position = Vector2.MoveTowards(cloud.transform.position, target_cloud, speed_cloud * Time.deltaTime);

            if (cloud.transform.position.x < -border + 0.1f)
            {
                active_cloud = false;
                cloud.SetActive(false);
            }
        }


        // アイテムの管理
        if (wait)
        {
            if (!active_item)
            {
                rnd_item = Random.Range(1, 16);

                if (rnd_item == 1)
                {
                    item = goggles;
                    position_y_item = -2.7f;
                }
                else if(rnd_item == 2)
                {
                    item = heart;
                    position_y_item = Random.Range(-2.0f, 2.0f);
                }
                else if (rnd_item >= 13)
                {
                    if (rnd_item == 13)
                    {
                        item = cactus1_s;
                    }
                    else if (rnd_item == 14)
                    {
                        item = cactus2_s;
                    }
                    else if (rnd_item == 15)
                    {
                        item = cactus4_s;
                    }
                    position_y_item = -2.7f;
                }
                else
                {
                    item = none;
                }
                
                item.transform.position = new Vector2(border, position_y_item);
                target_item = new Vector2(-border, position_y_item);
                active_item = true;
                item.SetActive(true);
            }
            else if (active_item)
            {
                item.transform.position = Vector2.MoveTowards(item.transform.position, target_item, 20f * Time.deltaTime);

                if (item.transform.position.x < -border + 0.1f)
                {
                    active_item = false;
                    item.SetActive(false);
                }
            }
        }
        
    }
}
