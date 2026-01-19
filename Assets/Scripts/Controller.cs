using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class Controller : MonoBehaviour
{
    public GameSystem script;
    public EyeGauge sc;
    public GameObject text;
    private Animator animator;

    public AudioClip SE_jump;
    public AudioClip SE_heart;
    public AudioClip SE_goggles;
    public AudioClip SE_miss;
    public AudioClip BGM_miss;
    private AudioSource audioSource;

    void Start()
    {
        animator = GetComponent<Animator>();
        animator.SetBool("sit", false);
        animator.SetBool("jump", false);
        audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.DownArrow))
        {
            animator.SetBool("sit", true);
        }
        else if (Input.GetKeyUp(KeyCode.DownArrow))
        {
            animator.SetBool("sit", false);
        }

        if (Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.Space))
        {
            animator.SetBool("jump", true);
            audioSource.PlayOneShot(SE_jump);
        }
        else if (Input.GetKeyUp(KeyCode.UpArrow) || Input.GetKeyUp(KeyCode.Space))
        {
            animator.SetBool("jump", false);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            animator.SetTrigger("miss");
            audioSource.Stop();
            audioSource.PlayOneShot(SE_miss);
            audioSource.PlayOneShot(BGM_miss);
            sc.gauge.value = 6f;
            script.finish = true;
        }

        if (other.gameObject.name == "Goggles")
        {
            audioSource.PlayOneShot(SE_goggles);
            sc.gauge.value = 6f;
            other.gameObject.SetActive(false);
        }

        if (other.gameObject.name == "Heart")
        {
            audioSource.PlayOneShot(SE_heart);
            script.score += 100f;
            StartCoroutine("wait");
            other.gameObject.SetActive(false);
        }
    }

    IEnumerator wait()
    {
        text.SetActive(true);
        yield return new WaitForSeconds(1);
        text.SetActive(false);
    }

}
