using UnityEngine;

public class Move : MonoBehaviour
{
    public float moveSpeed = 5f;
    private bool isMovingUp = true; 

    private void Update()
    {
       
        float verticalInput = isMovingUp ? 1f : -1f;
        transform.Translate(Vector2.up * moveSpeed * verticalInput * Time.deltaTime);

       
        if (Input.GetKeyDown(KeyCode.Space))
        {
            isMovingUp = !isMovingUp;
        }
    }
}
