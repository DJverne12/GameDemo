using UnityEngine;

public class ObjectInteraction : MonoBehaviour
{
    private void OnTriggerStay2D(Collider2D collision)
    {
        Debug.Log("Ik collide met" + collision.gameObject);
        if (Input.GetKeyDown(KeyCode.E) && collision.gameObject.tag == "Grave")
        {
            Debug.Log("Text wanneer je het object hebt vernietigd");
            Destroy(collision.gameObject);
        }
    }
}
