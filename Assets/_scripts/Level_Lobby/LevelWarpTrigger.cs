using System;
using UnityEngine;

public class LevelWarpTrigger : MonoBehaviour
{
    [SerializeField] Levels WarpTarget;

    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Player"))
        {
            GameManager.instance.Warp(WarpTarget);
        }
    }
}
