using UnityEngine;

public class Shopkeeper : MonoBehaviour
{
    public GameObject shopPanel;

    private void Start()
    {
        shopPanel.SetActive(false);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            shopPanel.SetActive(true);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            shopPanel.SetActive(false);
        }
    }
}