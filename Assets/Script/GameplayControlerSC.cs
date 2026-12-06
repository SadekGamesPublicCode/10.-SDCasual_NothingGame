using UnityEngine;
using UnityEngine.InputSystem.iOS;

public class GameplayControlerSC : MonoBehaviour
{
    [HideInInspector] DataSC dataCtr;

    int treeGrowState;
    void Start()
    {
        dataCtr = GameObject.Find("GenMN").GetComponent<DataSC>();
        GetGameplayOnInit();
        InvokeRepeating(nameof(OnGenerateRandomEvents), 300f, 300f);
    }
    private void GetGameplayOnInit()
    {
        treeGrowState = dataCtr.pTreeGrowState;
    }
    private void OnGenerateRandomEvents()
    {
        int randomEvent = Random.Range(0, 10);
        if (randomEvent <= 5)
        {
            //Worm Infected
        }
        else if (randomEvent > 10)
        {
            //Lack of nutrient
        }
    }
    public void OnHandleWatering()
    {
        dataCtr.UpdateWaterTimeCount(1);
        //update ui
    }
}
