using System.Collections;
using UnityEngine;

public class PotatoPlant : Plant
{
    [Header("Potato")]
    public Transform mound;
    public float moundGrowTime = 1f;

    private IEnumerator Start()
    {
        yield return Grow(foliage, growTime);

        Vector3 moundSize = Vector3.one * .95f;
        mound.localScale = Vector3.zero;
        mound.gameObject.SetActive(true);

        yield return Grow(mound, moundGrowTime, moundSize);
        foliage.gameObject.SetActive(false);
        ready = true;
        plot.label.text = "Сбор +" + value;
    }
}
