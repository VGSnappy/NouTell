using System;
using Unity.VisualScripting;
using UnityEngine;

public class UpgradeSystem : MonoBehaviour
{
    [SerializeField] PlayerControl playerControl;

    int currentLevel = 0;

    void Start()
    {
        if (playerControl == null)
            playerControl = GetComponent<PlayerControl>();

    }


    void Update()
    {
        if (currentLevel < playerControl.level)
        {
            currentLevel = playerControl.level;
            LevelUpgrade();
        }

    }

    void LevelUpgrade()
    {
        playerControl.speed += 1f;
    }
}
