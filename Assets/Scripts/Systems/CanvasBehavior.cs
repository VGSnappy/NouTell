using UnityEngine;
using UnityEngine.UI;

public class CanvasBehavior : MonoBehaviour
{

    GameObject player;
    Text canvasText;



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        canvasText = gameObject.GetComponentInChildren<Text>();
        player = GameObject.FindGameObjectWithTag("Player");
    }
     void Update()
    {
        canvasText.text = "Level: " + player.GetComponent<PlayerControl>().level + "\nScore: " + player.GetComponent<PlayerControl>().score;
    }

}
