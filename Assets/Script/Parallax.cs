using UnityEngine;

public class Parallax : MonoBehaviour
{
    public enum PossibleDirections
    {
        Left,
        Right,
        Up,
        Down,
        Forwards,
        Backwards
    }

    public float ParallaxSpeed = 1f;
    public PossibleDirections ParallaxDirection;

    private GameObject _clone;
    private Vector3 _movement;
    private Vector3 _initialPosition;
    private Vector3 _newPosition;
    private Vector3 _direction;
    private float _width;

    private void Start()
    {
        // Determine direction and calculate the size of the background
        if (ParallaxDirection == PossibleDirections.Left || ParallaxDirection == PossibleDirections.Right)
        {
            _width = GetComponent<Renderer>().bounds.size.x;
            _newPosition = new Vector3(transform.position.x + _width, transform.position.y, transform.position.z);
        }
        else if (ParallaxDirection == PossibleDirections.Up || ParallaxDirection == PossibleDirections.Down)
        {
            _width = GetComponent<Renderer>().bounds.size.y;
            _newPosition = new Vector3(transform.position.x, transform.position.y + _width, transform.position.z);
        }
        else if (ParallaxDirection == PossibleDirections.Forwards || ParallaxDirection == PossibleDirections.Backwards)
        {
            _width = GetComponent<Renderer>().bounds.size.z;
            _newPosition = new Vector3(transform.position.x, transform.position.y, transform.position.z + _width);
        }

        // Set direction vector
        switch (ParallaxDirection)
        {
            case PossibleDirections.Backwards:
                _direction = Vector3.back;
                break;
            case PossibleDirections.Forwards:
                _direction = Vector3.forward;
                break;
            case PossibleDirections.Down:
                _direction = Vector3.down;
                break;
            case PossibleDirections.Up:
                _direction = Vector3.up;
                break;
            case PossibleDirections.Left:
                _direction = Vector3.left;
                break;
            case PossibleDirections.Right:
                _direction = Vector3.right;
                break;
        }

        _initialPosition = transform.position;
        _clone = Instantiate(gameObject, _newPosition, transform.rotation);
        Destroy(_clone.GetComponent<Parallax>());  // Avoid recursive behavior on the clone
    }

    private void Update()
    {
        // Move the background and its clone
        _movement = _direction * ParallaxSpeed * Time.deltaTime;
        transform.Translate(_movement);
        _clone.transform.Translate(_movement);

        // Check if the background needs to reset its position
        if (ShouldResetPosition())
        {
            transform.Translate(-_direction * _width);
            _clone.transform.Translate(-_direction * _width);
        }
    }

    private bool ShouldResetPosition()
    {
        switch (ParallaxDirection)
        {
            case PossibleDirections.Backwards:
                return transform.position.z + _width < _initialPosition.z;
            case PossibleDirections.Forwards:
                return transform.position.z - _width > _initialPosition.z;
            case PossibleDirections.Down:
                return transform.position.y + _width < _initialPosition.y;
            case PossibleDirections.Up:
                return transform.position.y - _width > _initialPosition.y;
            case PossibleDirections.Left:
                return transform.position.x + _width < _initialPosition.x;
            case PossibleDirections.Right:
                return transform.position.x - _width > _initialPosition.x;
            default:
                return false;
        }
    }
}
