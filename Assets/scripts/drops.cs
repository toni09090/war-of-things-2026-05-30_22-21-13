using UnityEngine;
using System.Collections.Generic;
public class drops : MonoBehaviour
{
    [SerializeField] private GameObject itemPrefab;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void drop_item()
    {

        int randomNumber = Random.Range(1, 101);
        if (randomNumber <= 50)
        {
            // 50% 확률로 아이템 드롭
            if (itemPrefab == null)
            {
                Debug.LogError("itemPrefab이 할당되지 않았습니다!");
                return;

            }
            Instantiate(itemPrefab, transform.position, Quaternion.identity);
            Debug.Log("아이템드롭");
        }
        else
        {
            Debug.Log("아이템 드롭 없음.");
        }
    }
}
