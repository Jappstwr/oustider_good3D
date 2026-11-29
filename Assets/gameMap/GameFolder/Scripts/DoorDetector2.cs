using UnityEngine;

public class DoorDetector2 : MonoBehaviour
{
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
            DoorAnim02.SetBool("isOpened", true);
        }
    }
    private void OnTriggerExit(Collider hitbox)
    {
        if (hitbox.CompareTag("Player"))
        {
            DoorAnim02.SetBool("isOpened", false);
        }

    }

}
