using UnityEngine;

public class CollectableCubes : MonoBehaviour
{
        private void Start()
        {
                GameManager.Instance.AddCollectable(gameObject);
        }

        private void OnTriggerEnter(Collider other)
        {
                if (other.TryGetComponent(out PlayerController player))
                {
                        GameManager.Instance.OnCubeCollected?.Invoke(gameObject);
                        OnPlayerEnter();
                }
        }

        private void OnPlayerEnter()
        {
                gameObject.SetActive(false);
        }
}