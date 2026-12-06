using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class LoadSC : MonoBehaviour
{
    [SerializeField] GeneralSC genCtr;
    [SerializeField] Text loadTips, curVersion;
    [SerializeField] Slider loadSlide;
    private float loadSpd1;

    private int curLoadCOunt;
    void Start()
    {
        curVersion.text = "v." + Application.version;
        curLoadCOunt = 0;
        StartCoroutine(RunLoadSlides());
        loadSlide.maxValue = 1;
        loadSlide.minValue = loadSlide.value = 0;
        InvokeRepeating(nameof(OnUpdateTips), 0f, 3f);
    }
    IEnumerator RunLoadSlides()
    {
        loadSpd1 = Random.Range(0.1f, 0.5f);
        loadSlide.value += loadSpd1;
        if (loadSlide.value >= 1)
        {
            StopCoroutine(RunLoadSlides());
            SceneManager.LoadScene("1.Main");
        }
        yield return new WaitForSeconds(0.5f);
        StartCoroutine(RunLoadSlides());
    }
    void OnUpdateTips()
    {
        curLoadCOunt++;
        switch (curLoadCOunt)
        {
            case 0:
                loadTips.text = "This is a NOTHING GAME";
                break;
            case 1:
                loadTips.text = "IT MEAN THIS GAME HAVE NO CONTENT!";
                break;
            case 2:
                loadTips.text = "Don't forget to water your tree";
                break;
            case 3:
                loadTips.text = "Careful worms";
                break;
            case 4:
                loadTips.text = "Apply fertilizer";
                break;
            case 5:
                loadTips.text = "Entering Game...";
                curLoadCOunt = 0;
                break;
        }
    }
}
