using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform player; 
    public float smoothSpeed = 0.125f; 
    private Vector3 offset; 
    private Vector3 velocity = Vector3.zero; 
    private bool isGameOver = false; 

    private void Start()
    {
     
        if (player != null)
        {
          
            offset = transform.position - player.position;
        }
    }

    private void LateUpdate()
    {
       
        if (isGameOver)
        {
           
            return; 
        }

       
        if (player == null)
        {
          
            isGameOver = true;
            return; 
        }

        
        Vector3 desiredPosition = player.position + offset;

       
        Vector3 smoothedPosition = Vector3.SmoothDamp(transform.position, desiredPosition, ref velocity, smoothSpeed);

      
        transform.position = smoothedPosition;
    }

    public void OnGameOver()
    {
       
        isGameOver = true;
    }
}
