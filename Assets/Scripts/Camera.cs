using UnityEngine;

public class Camera : MonoBehaviour
{
    public GameObject player;
    Vector3 prePlayerPos;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(player.transform.position != prePlayerPos)
        {
            transform.position = new Vector3(player.transform.position.x, player.transform.position.y, -15);
            prePlayerPos = player.transform.position;
        }
    }
}
