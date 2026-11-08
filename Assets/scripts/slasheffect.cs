using UnityEngine;

public class DestroySelf : MonoBehaviour
{
    void Start()
    {
        // 0.2초 뒤에 검기 오브젝트를 삭제합니다.
        Destroy(gameObject, 0.2f);
    }
}
