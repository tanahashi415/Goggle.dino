using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class Tutorial : MonoBehaviour
{
    public GameObject cactus1;
    public GameObject cactus2;
    public GameObject cactus4;
    public GameObject ptera;
    public GameObject goggles;
    public GameObject heart;
    public GameObject welcome_text;
    public GameObject jump_text;
    public GameObject sit_text;
    public GameObject score_explain_text;
    public GameObject ScoreBoard;
    public GameObject eyeGauge;
    public GameObject eyeGauge_explain_text;
    public GameObject heart_text;
    public GameObject heart_get_text;
    public GameObject close_text;
    public GameObject vision_text;
    public GameObject goggles_text;
    public GameObject gameover_text;
    public GameObject scoreRate;
    public GameObject panel;
    public EyeGauge script;
    private Animator animator;
    private AudioSource audioSource;
    public AudioClip SE_heart;
    public AudioClip SE_jump;
    public AudioClip SE_goggles;
    public AudioClip SE_miss;
    public AudioClip BGM_miss;
    public TextMeshProUGUI score_text;
    public TextMeshProUGUI rate_text;
    private Vector2 target;
    private float score, wait, rate;
    private bool jump, score_appear, score_explain, score_on, eyeGauge_appear, eyeGauge_explain, heart_get, goggles_get, gameover, finish, rate_on;
    private float border = 13f;
    private int step;

    void Start()
    {
        jump = false;
        score_appear = false;
        score_explain = true;
        score_on = false;
        eyeGauge_appear = false;
        eyeGauge_explain = true;
        heart_get = false;
        goggles_get = false;
        gameover = false;
        finish = false;
        rate_on = false;
        step = 0;
        wait = 0;
        audioSource = GetComponent<AudioSource>();
        animator = GetComponent<Animator>();
        score = 0;
    }

    void Update()
    {
        // チュートリアルスキップ
        if (Input.GetKeyDown(KeyCode.S))
        {
            SceneManager.LoadScene("GameScene");
        }

        // チュートリアルへようこそ
        if (step == 0)
        {
            welcome_text.SetActive(true);

            if (Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.Space))
            {
                welcome_text.SetActive(false);
                cactus1.SetActive(true);
                cactus1.transform.position = new Vector2(border, -2.25f);
                target = new Vector2(-border, -2.25f);
                step = 1;
            }
        }
        // ジャンプの説明
        else if (step == 1)
        {
            cactus1.transform.position = Vector2.MoveTowards(cactus1.transform.position, target, 15f * Time.deltaTime);

            if (cactus1.transform.position.x < -3 && !jump)
            {
                Time.timeScale = 0;
                jump_text.SetActive(true);

                if (Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.Space))
                {
                    Time.timeScale = 1;
                    StartCoroutine("Jump");
                    audioSource.PlayOneShot(SE_jump);
                    jump = true;
                    jump_text.SetActive(false);
                }
            }

            if (cactus1.transform.position.x < -border + 1)
            {
                cactus1.SetActive(false);
                ptera.SetActive(true);
                ptera.transform.position = new Vector2(border, -1);
                target = new Vector2(-border, -1);
                step = 2;
            }
        }
        // しゃがみの説明
        else if (step == 2)
        {
            ptera.transform.position = Vector2.MoveTowards(ptera.transform.position, target, 15f * Time.deltaTime);

            if (ptera.transform.position.x < -3)
            {
                sit_text.SetActive(true);

                if (Input.GetKey(KeyCode.DownArrow))
                {
                    animator.SetBool("sit", true);
                    Time.timeScale = 1;
                }
                else
                {
                    animator.SetBool("sit", false);
                    Time.timeScale = 0;
                }
            }

            if (ptera.transform.position.x < -border + 1)
            {
                sit_text.SetActive(false);
                animator.SetBool("sit", false);
                ptera.SetActive(false);
                step = 3;
            }
        }
        // スコアの説明
        else if (step == 3)
        {
            if (!score_appear)
            {
                StartCoroutine("Score");
                score_appear = true;
            }

            if (!score_explain)
            {
                Time.timeScale = 0;
                score_explain_text.SetActive(true);

                if (Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.Space))
                {
                    Time.timeScale = 1;
                    score_explain = true;
                    score_explain_text.SetActive(false);
                    score_on = true;
                    StartCoroutine("Wait");
                }
            }
        }
        // ハートの説明
        else if (step == 4)
        {
            heart.transform.position = Vector2.MoveTowards(heart.transform.position, target, 15f * Time.deltaTime);

            if (heart.transform.position.x < -3 && !heart_get)
            {
                Time.timeScale = 0;
                heart_text.SetActive(true);

                if (Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.Space))
                {
                    Time.timeScale = 1;
                    heart_text.SetActive(false);
                    heart_get = true;
                }
            }
        }
        // 涙ゲージの説明
        else if (step == 5)
        {
            if (!eyeGauge_appear)
            {
                StartCoroutine("Eye");
                eyeGauge_appear = true;
            }

            if (!eyeGauge_explain)
            {
                eyeGauge_explain_text.SetActive(true);

                if (script.gauge.value <= 3)
                {
                    eyeGauge_explain = true;
                    eyeGauge_explain_text.SetActive(false);
                    step++;
                }
            }
        }
        // まばたきの説明
        else if (step == 6)
        {
            close_text.SetActive(true);

            if (script.gauge.value == 6)
            {
                close_text.SetActive(false);
                ptera.SetActive(true);
                ptera.transform.position = new Vector2(9.3f, 2f);
                cactus1.SetActive(true);
                cactus1.transform.position = new Vector2(-4f, -2.25f);
                cactus2.SetActive(true);
                cactus2.transform.position = new Vector2(0f, -2.25f);
                cactus4.SetActive(true);
                cactus4.transform.position = new Vector2(8f, -2.25f);
                heart.SetActive(true);
                heart.transform.position = new Vector2(-9.3f, 0f);
                goggles.SetActive(true);
                goggles.transform.position = new Vector2(4f, -2.7f);
                step++;
            }
        }
        // 視界とスコア倍率の説明
        else if (step == 7)
        {
            vision_text.SetActive(true);
            scoreRate.SetActive(true);
            rate_on = true;

            if (Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.Space))
            {
                ptera.SetActive(false);
                cactus1.SetActive(false);
                cactus2.SetActive(false);
                cactus4.SetActive(false);
                heart.SetActive(false);
                target = new Vector2(-border, -2.7f);
                vision_text.SetActive(false);
                step++;
            }

        }
        // ゴーグルの説明
        else if (step == 8)
        {
            goggles.transform.position = Vector2.MoveTowards(goggles.transform.position, target, 15f * Time.deltaTime);

            if (goggles.transform.position.x < -3 && !goggles_get)
            {
                Time.timeScale = 0;
                goggles_text.SetActive(true);

                if (Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.Space))
                {
                    Time.timeScale = 1;
                    goggles_text.SetActive(false);
                    goggles_get = true;
                }
            }
        }
        // ゲームオーバーの説明
        else if (step == 9)
        {
            cactus4.transform.position = Vector2.MoveTowards(cactus4.transform.position, target, 15f * Time.deltaTime);

            if (cactus4.transform.position.x < -3 && !gameover)
            {
                Time.timeScale = 0;
                gameover_text.SetActive(true);
                wait += 1f * Time.unscaledDeltaTime;

                if ((Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.Space)) && wait > 0.2f)
                {
                    Time.timeScale = 1;
                    gameover_text.SetActive(false);
                    gameover = true;
                    wait = 0;
                }
            }
        }


        if (finish)
        {
            // ゲーム修了
            Time.timeScale = 0;
            panel.SetActive(true);
            wait += 1f * Time.unscaledDeltaTime;
            script.gauge.value = 6;

            // リトライ処理
            if ((Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.Space)) && wait > 0.2f)
            {
                SceneManager.LoadScene("GameScene");
            }
        }
        

        if (score_on)
        {
            if (rate_on)
            {
                rate = 1 + script.gauge.value / 10f;
                score += 10f * Time.deltaTime * rate;
                rate_text.text = rate.ToString("0.00");
            }
            else
            {
                score += 10f * Time.deltaTime;
            }
            score_text.text = score.ToString("00000");
        }
    }



    IEnumerator Jump()
    {
        animator.SetBool("jump", true);
        yield return null;
        animator.SetBool("jump", false);
    }

    IEnumerator Score()
    {
        ScoreBoard.SetActive(true);
        yield return new WaitForSeconds(0.25f);
        ScoreBoard.SetActive(false);
        yield return new WaitForSeconds(0.25f);
        ScoreBoard.SetActive(true);
        yield return new WaitForSeconds(0.25f);
        ScoreBoard.SetActive(false);
        yield return new WaitForSeconds(0.25f);
        ScoreBoard.SetActive(true);
        yield return new WaitForSeconds(0.25f);
        ScoreBoard.SetActive(false);
        yield return new WaitForSeconds(0.25f);
        ScoreBoard.SetActive(true);
        yield return new WaitForSeconds(0.25f);
        score_explain = false;
    }

    IEnumerator Eye()
    {
        eyeGauge.SetActive(true);
        yield return new WaitForSeconds(0.25f);
        eyeGauge.SetActive(false);
        yield return new WaitForSeconds(0.25f);
        eyeGauge.SetActive(true);
        yield return new WaitForSeconds(0.25f);
        eyeGauge.SetActive(false);
        yield return new WaitForSeconds(0.25f);
        eyeGauge.SetActive(true);
        yield return new WaitForSeconds(0.25f);
        eyeGauge.SetActive(false);
        yield return new WaitForSeconds(0.25f);
        eyeGauge.SetActive(true);
        yield return new WaitForSeconds(0.25f);
        eyeGauge_explain = false;
    }

    IEnumerator Wait()
    {
        yield return new WaitForSeconds(2f);
        if (step == 3)
        {
            heart.SetActive(true);
            heart.transform.position = new Vector2(border, -2);
            target = new Vector2(-border, -2);
        }
        step++;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            animator.SetTrigger("miss");
            audioSource.Stop();
            audioSource.PlayOneShot(SE_miss);
            audioSource.PlayOneShot(BGM_miss);
            script.gauge.value = 6f;
            finish = true;
        }

        if (other.gameObject.name == "Goggles")
        {
            audioSource.PlayOneShot(SE_goggles);
            script.gauge.value = 6f;
            other.gameObject.SetActive(false);
            cactus4.SetActive(true);
            cactus4.transform.position = new Vector2(border, -2.25f);
            target = new Vector2(-border, -2.25f);
            step++;
        }

        if (other.gameObject.name == "Heart")
        {
            audioSource.PlayOneShot(SE_heart);
            score += 100f;
            StartCoroutine("Get");
            other.gameObject.SetActive(false);
        }
    }

    IEnumerator Get()
    {
        heart_get_text.SetActive(true);
        yield return new WaitForSeconds(1);
        heart_get_text.SetActive(false);
        step++;
    }
}
