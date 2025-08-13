using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class WinManager : MonoBehaviour
{
    private int itemCount;
    private bool audioPlaying = false;
    private Animator animator;
    private AudioManager audioManager;

    void Start()
    {
        animator = GetComponent<Animator>();
        audioManager = GameObject.FindGameObjectWithTag("Audio").GetComponent<AudioManager>();
    }
    void Update()
    {
        itemCount = GameObject.FindGameObjectsWithTag("Trash").Length;

        if (itemCount == 0)
        {
            animator.SetTrigger("Win");

            if (audioPlaying == false)
            {
                audioManager.PlaySFX(audioManager.victory);
                audioPlaying = true;
            }
        }
    }
}
