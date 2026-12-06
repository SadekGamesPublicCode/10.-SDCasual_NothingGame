using UnityEngine;

public class GeneralSC : Singleton<GeneralSC>
{
    [HideInInspector] GameplayControlerSC gameplayCtrl;
    [HideInInspector] MainUIController mainUICtr;
    [SerializeField] DataSC dataCtr;
    void Start()
    {
        
    }
    void Update()
    {
        
    }
}
