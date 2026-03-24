using JetBrains.Annotations;
using NUnit.Framework.Interfaces;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] private float vidaJugador = 100;
    [SerializeField] private PlayerController player;
    [SerializeField] private UIManager uiManager;
    [SerializeField] private int monedas;
    
    [SerializeField] private TMP_Text textoMonedas;

    


    public void SumarVida(int cura) 
    {

        if (vidaJugador < 100) 
        {
            vidaJugador += cura;
            uiManager.ColorBarraDeVida(Color.green);
        
            uiManager.FillamountBarraDeVida(vidaJugador / 100f);
            ActualizarBarraDeVida();

        }
        else
        {
            vidaJugador = 100;
            Debug.Log("no cura");
        }

   
    }


    public void RestarVida(int dano)
    {
        

        if ( vidaJugador > 0)
        {
            uiManager.ColorBarraDeVida(Color.red);

            vidaJugador -= dano;

            uiManager.FillamountBarraDeVida(vidaJugador / 100f);
            ActualizarBarraDeVida();



            if (vidaJugador <= 0)
            {
                Destroy(player.gameObject);
                Debug.Log("Se muriooo");
            }
            

            
        }

       
        else

        {

            vidaJugador = 0;


            Debug.Log("Jugador Muerto");

            Destroy(GameObject.FindGameObjectWithTag("Player"));

        }
    }

    public void ActualizarBarraDeVida()
    {
        if (vidaJugador >= 80)
        {
            uiManager.ColorBarraDeVida(Color.green);
        }

        if (vidaJugador < 80)

        {
            uiManager.ColorBarraDeVida(Color.orange);

        }

        if (vidaJugador == 20)
        {

            uiManager.ColorBarraDeVida(Color.orange);
        }

        if (vidaJugador < 20)
        {
            uiManager.ColorBarraDeVida(Color.darkRed);
        }


        
    }

    public void ConteoCoin (int coin)
    {
        monedas += coin;

        textoMonedas.text = " " + monedas;

        
    }

    








}







