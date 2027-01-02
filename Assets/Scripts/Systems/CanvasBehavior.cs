using UnityEngine;
using UnityEngine.UI;

public class CanvasBehavior : MonoBehaviour
{

    GameObject player;
    [SerializeField] GameObject Score;
    [SerializeField] GameObject Healt;

    Text canvasText;



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
    }

    void Update()
    {
        Score.GetComponent<Text>().text = "Level: " + player.GetComponent<PlayerControl>().level + "\nScore: " + player.GetComponent<PlayerControl>().score;
    }

}
