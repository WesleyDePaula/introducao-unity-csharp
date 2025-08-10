using System;
using UnityEngine;
using UnityEngine.UI;

public class Manager : MonoBehaviour
{

    public InputField inputNomeJG1;
    public InputField inputNumeroJG1;
    public InputField inputParImparJG1;

    public Text textNumeroJG2;

    public Text mensagemVencerdor;

    public void jogar() {
        int numeroJG2 = sortearNumeroJG2();

        var somaNumeros = int.Parse(inputNumeroJG1.text) + numeroJG2;
        Boolean isPar = verificarPar(somaNumeros);

        if (isPar == "Par".Equals(inputParImparJG1.text, StringComparison.OrdinalIgnoreCase)) {
            mensagemVencerdor.text = $"{somaNumeros} é um número {inputParImparJG1.text}, portanto {inputNomeJG1.text} venceu!";
            return;
        }

        mensagemVencerdor.text = $"{somaNumeros} é um número {(isPar ? "Par" : "Impar")}, portanto PC venceu!";

    }

    private Boolean verificarPar(int numeroAVerificar) {
        return (numeroAVerificar % 2) == 0;
    }

    private int sortearNumeroJG2() {
        int numero = UnityEngine.Random.Range(1, 100);
        textNumeroJG2.text = numero.ToString();
        return numero;
    }
}
