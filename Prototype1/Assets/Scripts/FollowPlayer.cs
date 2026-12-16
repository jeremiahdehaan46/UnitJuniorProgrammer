using UnityEngine;

public class FollowPlayer : MonoBehaviour
{
    public GameObject Player;

    // Start is called before the first frame update
    void Start()
    {
        // Initialization logic here if needed
    }

    // Update is called once per frame
    void Update()
    {
        if (Player != null)
        {
            transform.position = Player.transform.position;
        }
    }
}