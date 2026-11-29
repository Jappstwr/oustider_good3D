using UnityEngine;
using UnityEngine.Animations;

public class DoorDetector : MonoBehaviour
{
    public Animator DoorAnim;
    public Animator DoorAnim02;


    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider hitbox)
    {
        if (hitbox.CompareTag("Player"))
        {
            DoorAnim.SetBool("isOpen", true);
            DoorAnim02.SetBool("isOpened", true);
        }
        
      
    }
    private void OnTriggerExit(Collider hitbox)
    {
        if (hitbox.CompareTag("Player"))
        {
            DoorAnim.SetBool("isOpen", false);
            DoorAnim02.SetBool("isOpened", false);
        }
       
    }

}
