using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Title : MonoBehaviour
{
    public AudioClip SE_start;
    public AudioClip SE_mode;
    private AudioSource audioSource;
    public SpriteRenderer ptera;
    public SpriteRenderer goggles;
    public SpriteRenderer cactus1;
    public SpriteRenderer cactus4;
    private bool go, secret;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        go = false;
        secret = false;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.I) && !secret)
        {
            audioSource.PlayOneShot(SE_mode);
            secret = true;
        }
        else if(Input.GetKeyDown(KeyCode.I) && secret)
        {
            audioSource.PlayOneShot(SE_mode);
            secret = false;
        }

        if (!secret)
        {
            ptera.sprite = Resources.Load<Sprite>("Images/ptera/ptera1");
            cactus1.sprite = Resources.Load<Sprite>("Images/cactus/cactus1");
            cactus4.sprite = Resources.Load<Sprite>("Images/cactus/cactus4");
            goggles.sprite = Resources.Load<Sprite>("Images/goggles/goggles");

            if ((Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.Space)) && !go)
            {
                go = true;
                StartCoroutine("start");
            }
        }
        else if (secret)
        {
            ptera.sprite = Resources.Load<Sprite>("Images/ptera/ptera1-5");
            cactus1.sprite = Resources.Load<Sprite>("Images/cactus/cactus1-5");
            cactus4.sprite = Resources.Load<Sprite>("Images/cactus/cactus4-5");
            goggles.sprite = Resources.Load<Sprite>("Images/goggles/goggles5");

            if ((Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.Space)) && !go)
            {
                go = true;
                StartCoroutine("start_secret");
            }
        }
    }

    IEnumerator start()
    {
        audioSource.Stop();
        audioSource.PlayOneShot(SE_start);
        yield return new WaitForSeconds(1);
        SceneManager.LoadScene(1);
    }

    IEnumerator start_secret()
    {
        audioSource.Stop();
        audioSource.PlayOneShot(SE_start);
        yield return new WaitForSeconds(1);
        SceneManager.LoadScene("Secret");
    }
}
