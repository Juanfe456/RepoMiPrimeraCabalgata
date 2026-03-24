using System.Runtime.CompilerServices;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class Coin : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;
  
   

    public string monedas;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Destroy(this.gameObject);

            gameManager.ConteoCoin(1);


            


        }
        

    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        
    }

    












}
