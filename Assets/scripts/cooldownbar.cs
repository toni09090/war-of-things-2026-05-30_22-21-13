using UnityEngine;
using UnityEngine.UI;

public class CooldownSliderController : MonoBehaviour
{
    public Slider cdSlider;
    private playerattack pa;  // 선언만 하기

    void Start()
    {
        // Start에서 초기화
        pa = gameObject.GetComponent<playerattack>();
    }

    private void Update()
    {
        if (pa != null)
        {
            cdSlider.value = pa.GetAttackCooldownPercent();
        }
    }
}
