using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerTeleport : MonoBehaviour
{
    public GameObject player;
    public GameObject teleportTo;
    public bool canTeleport = true;

    public void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && canTeleport)
        {
            teleportTo.GetComponent<PlayerTeleport>().canTeleport = false;
            player.transform.position = teleportTo.transform.position;
            player.GetComponent<PlayerMovement>().StopMovement();
        }
    }

    public void OnTriggerExit2D(Collider2D collision)
    {
        if(collision.CompareTag("Player"))
        {
            canTeleport = true;
            player.GetComponent<PlayerMovement>().AllowMovement();
        }
    }
}