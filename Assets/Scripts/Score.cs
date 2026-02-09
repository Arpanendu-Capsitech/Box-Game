using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Score : MonoBehaviour
{
    public Transform Player;
    public TextMeshProUGUI scroreText;

    private float startingZ;

    void Start()
    {
        startingZ = Player.position.z; // Store initial Z position
    }

    // Update is called once per frame
    void Update()
    {
        float distanceTravelled = Player.position.z - startingZ;
        scroreText.text = distanceTravelled.ToString("0");
    }
}
