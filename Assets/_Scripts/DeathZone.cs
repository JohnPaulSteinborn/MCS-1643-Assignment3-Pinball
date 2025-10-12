using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DeathZone : MonoBehaviour
{
    private GameManager manager;
    private AudioSource audioSrc;

    private void Awake()
    {
        audioSrc = GetComponentInChildren<AudioSource>();
    }
    private void Start()
    {

        manager = FindObjectOfType<GameManager>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.transform.CompareTag("PlayerBall"))
        {
            //destroy the ball
            Destroy(other.gameObject);

            //tell the game manager that the ball was destroyed
            audioSrc.Play();
            manager.EndBall();
        }
    }
}
