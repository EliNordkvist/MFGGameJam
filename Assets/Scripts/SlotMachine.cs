using NUnit.Framework;
using System.Collections;
using UnityEngine;
using System;
using System.Collections.Generic;
using Random = UnityEngine.Random;

public class SlotMachine : MonoBehaviour
{
    private EventManager eventManager;
    public List<Action> upgrades = new List<Action>();
    private bool pressedSlot = false;
    public bool canPressSlot = false;
    public Animator animator;
    private CameraShake cameraShake;
    private PlayerMovement playerMovement;
    private SlashHitboxScript slashScript;
    public Animator crankItUp;
    public Animator upgradeAnimator;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        eventManager = FindAnyObjectByType<EventManager>();
        playerMovement = FindAnyObjectByType<PlayerMovement>();
        slashScript = FindAnyObjectByType<SlashHitboxScript>();
        upgrades.Add(SpeedUpgrade);
        upgrades.Add(HealthUpgrade);
        upgrades.Add(BiggerSlash);
        cameraShake = FindAnyObjectByType<CameraShake>();
    }

    // Update is called once per frame
    void Update()
    {
        animator.SetBool("shining", canPressSlot);
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.CompareTag("SlashHitbox") && !pressedSlot && canPressSlot)
        {
            StartCoroutine(SlotActions());
        }
    }
    private void SpeedUpgrade()
    {
        upgradeAnimator.SetTrigger("speedUpgrade");
        playerMovement.speed++;
    }
    private void HealthUpgrade()
    {
        upgradeAnimator.SetTrigger("healthUpgrade");
        playerMovement.lives++;
    }
    private void BiggerSlash()
    {
        upgradeAnimator.SetTrigger("slashUpgrade");
        slashScript.slashSizeX += 0.3f;
        slashScript.slashSizeY += 0.3f;
    }
    private IEnumerator SlotActions()
    {
        cameraShake.StartCoroutine(cameraShake.Shaking());
        canPressSlot = false;
        pressedSlot = true;
        animator.SetTrigger("spin");
        yield return new WaitForSeconds(1);
        if(upgrades.Count > 0)
        {
            int randomUpgrade = Random.Range(0, upgrades.Count);
            upgrades[randomUpgrade]();
        }
        //reference the ui and play an animation that shows the powerup you get
        yield return new WaitForSeconds(2);
        crankItUp.SetTrigger("crank");
        yield return new WaitForSeconds(0.5f);
        cameraShake.StartCoroutine(cameraShake.SuperShake());
        yield return new WaitForSeconds(0.5f);
        eventManager.isSpawning = true;
        eventManager.StartCoroutine(eventManager.EnemySpawn());
        pressedSlot = false;
    }
}
