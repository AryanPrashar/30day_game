using UnityEngine;

public class collide_feild_scr : MonoBehaviour
{

    private float lockedY = 0f;
    private bool lockY = false;

        private void OnTriggerEnter(Collider other)
       {
           if (other.gameObject.tag == "ball")
            {
               print("ball on ground");
               lockedY = other.transform.position.y;
                lockY = true;
        }
       }
       void OnTriggerExit(Collider other)
       {
           if (other.gameObject.tag == "ball")
           {
             print("ball off ground");
             lockY = false;
        }
       }
    }
