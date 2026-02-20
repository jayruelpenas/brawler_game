using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Health : MonoBehaviour
{
    public Image fill;
    public float changeSpeed = 10.0f;

    public float targetFillAmount { get; set; } = 1.0f;

    private void Update()
    {
        fill.fillAmount = Mathf.Lerp(
            fill.fillAmount,
            targetFillAmount,
            changeSpeed * Time.deltaTime
        );
    }
}
