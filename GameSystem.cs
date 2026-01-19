using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using unityroom.Api;

public class GameSystem : MonoBehaviour
{
    public bool finish;
    public GameObject panel;
    public TextMeshProUGUI score_text;
    public TextMeshProUGUI highScore_text;
    public TextMeshProUGUI rate_text;
    public EyeGauge script;
    private float wait;
    public float score; 
    private int highScore;
    private float distance;
    private bool send;
    private float rate;

    void Start()
    {
        finish = false;
        send = false;
        Time.timeScale = 1;
        wait = 0;
        score = 0;
        distance = 0;
        highScore = PlayerPrefs.GetInt("HI", 0);
        highScore_text.text = highScore.ToString("00000");
    }

    void Update()
    {
        if (!finish)
        {
            // ゲームスピード変更
            Time.timeScale += 0.005f * Time.unscaledDeltaTime;
            // スコア計算
            rate = 1 + script.gauge.value / 10f;
            rate_text.text = rate.ToString("0.00");
            score += 10f * Time.unscaledDeltaTime * rate;
            score_text.text = score.ToString("00000");
            // 走行距離計算
            distance += 10f * Time.deltaTime;
        }
        else if (finish)
        {
            if(!send)
            {
                UnityroomApiClient.Instance.SendScore(1, score, ScoreboardWriteMode.HighScoreDesc);
                UnityroomApiClient.Instance.SendScore(2, distance, ScoreboardWriteMode.HighScoreDesc);
                send = true;
            }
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
                    PlayerPrefs.SetInt("HI", (int)score);
                    PlayerPrefs.Save();
                }
                
                SceneManager.LoadScene("GameScene");
            }
        }
    }
}
