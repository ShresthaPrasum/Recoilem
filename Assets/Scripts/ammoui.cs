using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class ammoUI : MonoBehaviour
{
    public Transform shotgunAmmoUIParent;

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

}