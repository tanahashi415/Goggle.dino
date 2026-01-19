using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class Secret : MonoBehaviour
{
    public bool finish;
    public GameObject panel;
    public TextMeshProUGUI score_text;
    public TextMeshProUGUI highScore_text;
    public EyeGauge script;
    private float wait;
    public float score; 
    private int highScore;
    private float distance;

    void Start()
    {
        finish = false;    
        Time.timeScale = 1;
        wait = 0;
        score = 0;
        distance = 0;
        highScore = PlayerPrefs.GetInt("Secret", 0);
        highScore_text.text = highScore.ToString("00000");
    }

    void Update()
    {
        if (!finish)
        {
            // ゲームスピード変更
            Time.timeScale += 0.015f * Time.unscaledDeltaTime;
            script.gauge.value = 0;
            // スコア計算
            score += 20f * Time.unscaledDeltaTime;
            score_text.text = score.ToString("00000");
            // 走行距離計算
            distance += 10f * Time.deltaTime;
        }
        else if (finish)
        {
            // ゲーム修了
            Time.timeScale = 0;
            panel.SetActive(true);
            wait += 1f * Time.unscaledDeltaTime;

            // リトライ処理
            if ((Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.Space)) && wait > 0.2f)
            {
                // ハイスコア更新
                if (score > highScore)
                {
                    PlayerPrefs.SetInt("Secret", (int)score);
                    PlayerPrefs.Save();
                }

                SceneManager.LoadScene("Secret");
            }
        }
    }
}
