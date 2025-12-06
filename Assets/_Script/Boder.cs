using UnityEngine;

public class Boder : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out PlayerController player))
        {
            GameManager.Instance.OnGameOver?.Invoke();
        }
    }
}
