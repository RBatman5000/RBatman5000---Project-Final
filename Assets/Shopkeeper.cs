using UnityEngine;

public class Shopkeeper : MonoBehaviour
{
    public GameObject shopPanel;

    void Start()
    {
        shopPanel.SetActive(false);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
   
            shopPanel.SetActive(true);
        }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))

            shopPanel.SetActive(false);
    }

    public void CloseShop()
    {
        shopPanel.SetActive(false);
    }
}