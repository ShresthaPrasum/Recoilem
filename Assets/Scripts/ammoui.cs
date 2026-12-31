using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class ammoUI : MonoBehaviour
{
    public Transform shotgunAmmoUIParent;

    public Transform pistolAmmoUIParent;

    public Color activeColor;

    public Color emptyColor;

    public bool disableEmptyObjects;

    public float refillFlashDuration;


    //privates
    private Image[] shotgunBullets;
    private Image[] pistolBullets;
    private Coroutine flashRoutine;


    void Awake()
    {
        shotgunBullets = CollectBulletImages(shotgunAmmoUIParent);
        pistolBullets = CollectBulletImages(pistolAmmoUIParent);
    }
    private Image[] CollectBulletImages(Transform parent)
    {
        int count = parent.childCount;
        var list  = new Image[count];
        for(int i = 0; i<count; i++)
        {
            list[i] = parent.GetChild(i).GetComponent<Image>();
        }
        return list;
    }

    public void UpdateAmmo(int shotgunLeft, int pistolLeft)
    {
        ApplyToGroup(shotgunBullets, shotgunLeft);
        ApplyToGroup(pistolBullets, pistolLeft);
    }

    public void PlayRefillFeedBack(int shotgunLeft, int pistolLeft)
    {
        UpdateAmmo(shotgunLeft, pistolLeft);

        if (flashRoutine != null){
            StopCoroutine(flashRoutine);
        }
        flashRoutine = StartCoroutine(FlashRefill());
    }

    private void ApplyToGroup(Image[] bullets, int current)
    {
        for (int i = 0; i < bullets.Length; i++)
        {
            Image img = bullets[i];
            if (img == null){
                continue;
            }

            bool hasAmmo = i < current;
            if (disableEmptyObjects)
            {
                img.gameObject.SetActive(hasAmmo);
            }
            else
            {
                img.color = hasAmmo ? activeColor : emptyColor;
            }
        }
    }


    private IEnumerator FlashRefill(){
        float prevScale = transform.localScale.x;

        transform.localScale = Vector3.one * 1.08f;

        float elapsed = 0f;

        while (elapsed < refillFlashDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = elapsed / refillFlashDuration;
            float s = Mathf.Lerp(1.08f, 1f, t);
            transform.localScale = Vector3.one * s;
            yield return null;
        }

        transform.localScale = Vector3.one * Mathf.Max(1f, prevScale);
        flashRoutine = null;
    }
}