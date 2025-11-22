using UnityEngine;


public class DoorOpener : MonoBehaviour
{
   private Animator doorAnimator;


   void Start()
   {
       // Get the Animator component attached to the same GameObject as this script
       doorAnimator = GetComponent<Animator>();
   }


   private void OnTriggerEnter(Collider other)
   {
       // chequear si el objeto que colisiona tiene el tag "Player" o el componente PlayerController
       bool esJugador = other.CompareTag("Player") || other.GetComponent<PlayerController>() != null;
       
       if (esJugador)
       {
           if (doorAnimator != null)
           {
               // Trigger the Door_Open animation
               doorAnimator.SetTrigger("Door_Open");
           }
       }
   }
}