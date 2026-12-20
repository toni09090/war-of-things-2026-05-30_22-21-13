using UnityEngine;

public class NewMonoBehaviourScript : MonoBehaviour
{
    public Transform player;  // 플레이어 오브젝트
    public Vector2 offset = new Vector2(0, 0); 
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (player == null)
        {
            player = GameObject.FindGameObjectWithTag("Player").transform;
        }
    }

    // Update is called once per frame
    void Update()
    {
        transform.position = new Vector3(player.position.x + offset.x, player.position.y + offset.y, transform.position.z);
    }
}
