using UnityEngine;
using UnityEngine.InputSystem;

public class TeleporterTrigger : MonoBehaviour
{
    [SerializeField] TeleporterRoom Room;
    [SerializeField] Transform target;

    public void SetTarget(TeleporterRoom targetRoom)
    {
        target = targetRoom.GetSpawnPoint();
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Player"))
        {
            Debug.Log("Triggered");
            other.gameObject.GetComponent<CharacterController>().enabled = false;
            other.gameObject.GetComponent<PlayerInput>().enabled = false;

            other.transform.position = target.position;  

            other.gameObject.GetComponent<CharacterController>().enabled = true;
            other.gameObject.GetComponent<PlayerInput>().enabled = true;
        }
    }
}
