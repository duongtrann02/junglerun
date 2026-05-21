using UnityEngine;
using UnityEngine.UI;

public class ParallaxOffset : MonoBehaviour
{
    public float Speed = 0.5f;
    private Renderer _renderer;
    private RawImage _rawImage;
    private Vector2 _newOffset;
    private float _position;
    private float yOffset;

    private void Start()
    {
       
        _renderer = GetComponent<Renderer>();
        _rawImage = GetComponent<RawImage>();
    }

    private void Update()
    {
        if (_renderer != null || _rawImage != null)
        {
           
            _position += Speed * Time.deltaTime;
            if (_position > 1f)
            {
                _position -= 1f;
            }

            _newOffset.x = _position;
            _newOffset.y = yOffset;

            
            if (_renderer != null)
            {
                _renderer.material.mainTextureOffset = _newOffset;
            }

            if (_rawImage != null)
            {
                _rawImage.material.mainTextureOffset = _newOffset;
            }
        }
    }
}
