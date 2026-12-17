using UnityEngine;

public class CoinPickup : MonoBehaviour
{
    public CoinManager coinManager;

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("Touched: " + other.name);

        if (other.CompareTag("Player"))
        {
            Debug.Log("PLAYER DETECTED!");

            coinManager.AddCoin();

            Debug.Log("DIAMOND ADDED!");

            Destroy(gameObject);
        }
    }
}