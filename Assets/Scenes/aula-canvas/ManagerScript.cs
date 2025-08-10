using UnityEngine;
using UnityEngine.UI;

public class ManagerScript : MonoBehaviour {

    int minerios = 0;

    int valorMinerada = 2;

    public Text contador;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {

    }

    // Update is called once per frame
    void Update() {

    }

    public void minerar() {
        minerios += valorMinerada;
        updateContador();
    }

    public void upgrade(int cost) {
        if (minerios >= cost) {
            valorMinerada += 5;
            minerios -= valorMinerada + (cost / 10);
            updateContador();
        }
    
    }

    void updateContador() {
        contador.text = minerios.ToString();
    }

}
