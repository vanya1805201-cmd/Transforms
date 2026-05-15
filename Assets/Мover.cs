using UnityEngine;

public class mover2 : MonoBehaviour
{
    private void Update()
    {
      transform.position += transform.forward * Time.deltaTime;
    }
}
