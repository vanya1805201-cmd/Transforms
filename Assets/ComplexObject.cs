using UnityEngine;

public class ComplexObject : MonoBehaviour
{
    [SerializeField] private float _moveSpeed = 3f;
    [SerializeField] private float _rotationSpeed = 40f;
    [SerializeField] private float _scaleSpeed = 0.2f;

    private void Update()
    {
        transform.position += transform.forward * _moveSpeed * Time.deltaTime;
        transform.Rotate(Vector3.up * _rotationSpeed * Time.deltaTime);
        transform.localScale += Vector3.one * _scaleSpeed * Time.deltaTime;
    }
}
