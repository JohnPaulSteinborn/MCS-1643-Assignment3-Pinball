using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LaneSensor : MonoBehaviour
{
    public int points = 25;

    private AudioSource audioSrc;
    private void Awake()
    {
        audioSrc = GetComponentInChildren<AudioSource>();
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.transform.CompareTag("PlayerBall"))
        {
            audioSrc.Play();
            ScoreManager.AddScore(points);
        }
    }
}
