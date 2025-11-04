using UnityEngine;

public class Coin : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        Debug.Log("Triggered by: " + other.name);

        if (other.CompareTag("Player"))
        {
            Debug.Log("Coin collected!");
            GameManager.instance.AddScore(1);
            Destroy(gameObject);
        }
    }
}
