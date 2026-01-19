using UnityEngine;
using UnityEngine.UI;

public class EyeGauge : MonoBehaviour
{
    public GameObject panel;
    public SpriteRenderer cactus1;
    public SpriteRenderer cactus2;
    public SpriteRenderer cactus4;
    public SpriteRenderer goggles;
    public SpriteRenderer cactus1_s;
    public SpriteRenderer cactus2_s;
    public SpriteRenderer cactus4_s;
    public SpriteRenderer heart;
    public Animator animator;
    public Slider gauge;
    private bool close;
    private int number;

    void Start()
    {
        gauge = GetComponent<Slider>();
        gauge.value = 6f;
        close = false;
    }

    void Update()
    {
        // EyeGauge の処理
        if (Time.timeScale > 0)
        {
            if (!close)
            {
                gauge.value -= 0.6f * Time.unscaledDeltaTime;
            }
            else if (close)
            {
                gauge.value += 1.8f * Time.unscaledDeltaTime;
            }
        }
        

        // EyeClosePanel の処理
        if (Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.RightArrow))
        {
            close = true;
            panel.SetActive(true);
        }
        else if (Input.GetKeyUp(KeyCode.LeftArrow) || Input.GetKeyUp(KeyCode.RightArrow))
        {
            panel.SetActive(false);
            close = false;
        }

        //ぼかし処理
        if (gauge.value < 1)
        {
            number = 5;
            animator.SetInteger("step", number);
            cactus1.sprite = Resources.Load<Sprite>("Images/cactus/cactus1-" + number.ToString());
            cactus2.sprite = Resources.Load<Sprite>("Images/cactus/cactus2-" + number.ToString());
            cactus4.sprite = Resources.Load<Sprite>("Images/cactus/cactus4-" + number.ToString());
            goggles.sprite = Resources.Load<Sprite>("Images/goggles/goggles" + number.ToString());
            cactus1_s.sprite = Resources.Load<Sprite>("Images/cactus/cactus1-" + number.ToString());
            cactus2_s.sprite = Resources.Load<Sprite>("Images/cactus/cactus2-" + number.ToString());
            cactus4_s.sprite = Resources.Load<Sprite>("Images/cactus/cactus4-" + number.ToString());
            heart.sprite = Resources.Load<Sprite>("Images/heart/heart" + number.ToString());
        }
        else if (gauge.value < 2)
        {
            number = 4;
            animator.SetInteger("step", number);
            cactus1.sprite = Resources.Load<Sprite>("Images/cactus/cactus1-" + number.ToString());
            cactus2.sprite = Resources.Load<Sprite>("Images/cactus/cactus2-" + number.ToString());
            cactus4.sprite = Resources.Load<Sprite>("Images/cactus/cactus4-" + number.ToString());
            goggles.sprite = Resources.Load<Sprite>("Images/goggles/goggles" + number.ToString());
            cactus1_s.sprite = Resources.Load<Sprite>("Images/cactus/cactus1-" + number.ToString());
            cactus2_s.sprite = Resources.Load<Sprite>("Images/cactus/cactus2-" + number.ToString());
            cactus4_s.sprite = Resources.Load<Sprite>("Images/cactus/cactus4-" + number.ToString());
            heart.sprite = Resources.Load<Sprite>("Images/heart/heart" + number.ToString());
        }
        else if (gauge.value < 3)
        {
            number = 3;
            animator.SetInteger("step", number);
            cactus1.sprite = Resources.Load<Sprite>("Images/cactus/cactus1-" + number.ToString());
            cactus2.sprite = Resources.Load<Sprite>("Images/cactus/cactus2-" + number.ToString());
            cactus4.sprite = Resources.Load<Sprite>("Images/cactus/cactus4-" + number.ToString());
            goggles.sprite = Resources.Load<Sprite>("Images/goggles/goggles" + number.ToString());
            cactus1_s.sprite = Resources.Load<Sprite>("Images/cactus/cactus1-" + number.ToString());
            cactus2_s.sprite = Resources.Load<Sprite>("Images/cactus/cactus2-" + number.ToString());
            cactus4_s.sprite = Resources.Load<Sprite>("Images/cactus/cactus4-" + number.ToString());
            heart.sprite = Resources.Load<Sprite>("Images/heart/heart" + number.ToString());
        }
        else if (gauge.value < 4)
        {
            number = 2;
            animator.SetInteger("step", number);
            cactus1.sprite = Resources.Load<Sprite>("Images/cactus/cactus1-" + number.ToString());
            cactus2.sprite = Resources.Load<Sprite>("Images/cactus/cactus2-" + number.ToString());
            cactus4.sprite = Resources.Load<Sprite>("Images/cactus/cactus4-" + number.ToString());
            goggles.sprite = Resources.Load<Sprite>("Images/goggles/goggles" + number.ToString());
            cactus1_s.sprite = Resources.Load<Sprite>("Images/cactus/cactus1-" + number.ToString());
            cactus2_s.sprite = Resources.Load<Sprite>("Images/cactus/cactus2-" + number.ToString());
            cactus4_s.sprite = Resources.Load<Sprite>("Images/cactus/cactus4-" + number.ToString());
            heart.sprite = Resources.Load<Sprite>("Images/heart/heart" + number.ToString());
        }
        else if (gauge.value < 5)
        {
            number = 1;
            animator.SetInteger("step", number);
            cactus1.sprite = Resources.Load<Sprite>("Images/cactus/cactus1-" + number.ToString());
            cactus2.sprite = Resources.Load<Sprite>("Images/cactus/cactus2-" + number.ToString());
            cactus4.sprite = Resources.Load<Sprite>("Images/cactus/cactus4-" + number.ToString());
            goggles.sprite = Resources.Load<Sprite>("Images/goggles/goggles" + number.ToString());
            cactus1_s.sprite = Resources.Load<Sprite>("Images/cactus/cactus1-" + number.ToString());
            cactus2_s.sprite = Resources.Load<Sprite>("Images/cactus/cactus2-" + number.ToString());
            cactus4_s.sprite = Resources.Load<Sprite>("Images/cactus/cactus4-" + number.ToString());
            heart.sprite = Resources.Load<Sprite>("Images/heart/heart" + number.ToString());
        }
        else
        {
            number = 0;
            animator.SetInteger("step", number);
            cactus1.sprite = Resources.Load<Sprite>("Images/cactus/cactus1");
            cactus2.sprite = Resources.Load<Sprite>("Images/cactus/cactus2");
            cactus4.sprite = Resources.Load<Sprite>("Images/cactus/cactus4");
            goggles.sprite = Resources.Load<Sprite>("Images/goggles/goggles");
            cactus1_s.sprite = Resources.Load<Sprite>("Images/cactus/cactus1");
            cactus2_s.sprite = Resources.Load<Sprite>("Images/cactus/cactus2");
            cactus4_s.sprite = Resources.Load<Sprite>("Images/cactus/cactus4");
            heart.sprite = Resources.Load<Sprite>("Images/heart/heart");
        }
    }
}
