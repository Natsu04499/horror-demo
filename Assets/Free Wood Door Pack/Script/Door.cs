using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace DoorScript
{
    [RequireComponent(typeof(AudioSource))]
    [RequireComponent(typeof(Collider))]

public class Door : MonoBehaviour {
    public bool open;
    public float smooth = 1.0f;
    float DoorOpenAngle = -90.0f;
    float DoorCloseAngle = 0.0f;
    public AudioSource asource;
    public AudioClip openDoor,closeDoor;
    private bool isPlayerNearby = false;
    private Collider doorCollider;

    // Use this for initialization
    void Start () {
        asource = GetComponent<AudioSource> ();
        doorCollider = GetComponent<Collider>();
    }
    
    // Update is called once per frame
    void Update () {
        if (isPlayerNearby && Input.GetKeyDown(KeyCode.E)) // Change 'E' to any key you prefer
        {
            OpenDoor();
        }

        if (open)
        {
            var target = Quaternion.Euler (0, DoorOpenAngle, 0);
            transform.localRotation = Quaternion.Slerp(transform.localRotation, target, Time.deltaTime * 5 * smooth);
            doorCollider.enabled = false; // Disable the collider when the door is open
    
        }
        else
        {
            var target1= Quaternion.Euler (0, DoorCloseAngle, 0);
            transform.localRotation = Quaternion.Slerp(transform.localRotation, target1, Time.deltaTime * 5 * smooth);
            doorCollider.enabled = true; // Enable the collider when the door is closed
    
        }  
    }

    void OnTriggerEnter(Collider other) {
        if (other.CompareTag("Player")) {
            isPlayerNearby = true;
        }
    }

    void OnTriggerExit(Collider other) {
        if (other.CompareTag("Player")) {
            isPlayerNearby = false;
        }
    }

    public void OpenDoor(){
        open =!open;
        asource.clip = open?openDoor:closeDoor;
        asource.Play ();
    }
}
}