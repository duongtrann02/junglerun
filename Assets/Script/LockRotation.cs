using UnityEngine;

public class LockRotation : MonoBehaviour
{
    public Vector3 lockedRotation = Vector3.zero; 

    void LateUpdate()
    {
     
        transform.rotation = Quaternion.Euler(lockedRotation);
    }
}
