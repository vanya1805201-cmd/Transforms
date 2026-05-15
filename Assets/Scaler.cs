using UnityEngine;

public class Scaler : MonoBehaviour
{
  [SerializeField] private float _speed = 0.5f;
    private void Update()
    {
     transform.localScale += Vector3.one * (_speed * Time.deltaTime);
    }
}   
