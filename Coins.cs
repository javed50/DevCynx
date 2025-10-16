using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class Coins : MonoBehaviour

{

    [SerializeField] TextMeshProUGUI text;
    int coins = 0;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Coin"))
        {
            coins++;
            Destroy(other.gameObject);
            text.text = "Coins" + coins;
        }
    }

}
