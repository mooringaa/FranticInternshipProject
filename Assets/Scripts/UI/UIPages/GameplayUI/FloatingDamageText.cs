using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;

public class FloatingDamageText : MonoBehaviour
{
    public TextMeshPro floatingDamageTextComponent;

    public void Initialize(float damage, Color color)
    {
        floatingDamageTextComponent.text = damage.ToString("F0");
        floatingDamageTextComponent.color = color;
        floatingDamageTextComponent.alpha = 1f;

        Sequence seq = DOTween.Sequence();
        seq.Append(transform.DOMoveY(transform.position.y + 1f, 0.9f).SetEase(Ease.OutQuad));
        seq.Join(floatingDamageTextComponent.DOFade(0f, 0.9f));
        seq.OnComplete(() => Destroy(gameObject));
    }
}
