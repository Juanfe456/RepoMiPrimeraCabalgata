using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    [SerializeField] private Image _barraDeVida;
    

    private void Start()
    {
        _barraDeVida.color = Color.green;
        _barraDeVida.fillAmount = 1;
    }


   public void ColorBarraDeVida(Color color)
    {
        _barraDeVida.color = color;
    }

    public void FillamountBarraDeVida (float fillAmount)
    {
        _barraDeVida.fillAmount = fillAmount;
    }

   
}
