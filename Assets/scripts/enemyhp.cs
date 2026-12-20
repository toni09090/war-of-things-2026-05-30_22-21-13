using UnityEngine;
using UnityEngine.UI;

public class ehpSliderController : MonoBehaviour
{
    public Slider ehpSlider;
    private enemyhealth ph;  // 선언만 하기
   

    void Start()
    {
        // Start에서 초기화
        ph = gameObject.GetComponent<enemyhealth>();
    }

    private void Update()
    {
        if (ph != null)
        {
            ehpSlider.value = ph.GetHealthPercent();
        }
    }
}