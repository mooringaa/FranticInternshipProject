using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;

public class FloatingDamageText : MonoBehaviour
{
    public TextMeshProUGUI textMesh;

    public void Initialize(float damage, Color color)
    {
        textMesh.text = damage.ToString("F0");
        textMesh.color = color;

        textMesh.alpha = 1f;

        Sequence seq = DOTween.Sequence();
        seq.Append(transform.DOMoveY(transform.position.y + 1f, 0.8f).SetEase(Ease.OutQuad));
        seq.Join(textMesh.DOFade(0f, 0.8f));
        seq.OnComplete(() => Destroy(gameObject));
    }
}
