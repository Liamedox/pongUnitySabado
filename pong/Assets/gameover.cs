using NUnit.Framework.Constraints;
using TMPro;
using UnityEngine;

public class gameover : MonoBehaviour
{
    public TextMeshProUGUI gameOverText;
    public string winner;

    private void OnCollisionEnter2D(Collision2D collision)

    {
        if (collision.gameObject.CompareTag("bola"))
        {
            gameObject.SetActive(false); //desativa a bola
            gameOverText.gameObject.SetActive(true); //ativar o texto
            gameOverText.text = $"Parabens! {winner} wins!";
            Time.timeScale = 0f; //pausa o jogo
        }
    }
}
      
