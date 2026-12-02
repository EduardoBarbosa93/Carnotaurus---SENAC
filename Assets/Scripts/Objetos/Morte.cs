using UnityEngine;

public class Morte : MonoBehaviour
{
   public bool gameover = false;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
           morte();
        }
    }

    void morte()
    {
        gameover = true;
    }

}
