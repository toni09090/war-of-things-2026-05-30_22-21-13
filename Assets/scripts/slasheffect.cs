using UnityEngine;

public class DestroySelf : MonoBehaviour
{
    private const float ReferenceAttackRange = 3f;

    void Start()
    {
        Destroy(gameObject, 0.2f);
    }

    public void SetAttackRange(float attackRange)
    {
        Transform effect = transform.Find("slasheffect");
        if (effect == null)
        {
            Debug.LogError("slashpivot에 slasheffect 자식 오브젝트가 없습니다.", this);
            return;
        }

        float scaleFactor = attackRange / ReferenceAttackRange;
        Vector3 effectScale = effect.localScale;
        effectScale.x *= scaleFactor;
        effect.localScale = effectScale;

        Vector3 effectPosition = effect.localPosition;
        effectPosition.x *= scaleFactor;
        effect.localPosition = effectPosition;
    }
}
