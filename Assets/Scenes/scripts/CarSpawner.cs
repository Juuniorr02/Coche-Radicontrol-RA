using UnityEngine;


public class CarSpawner : MonoBehaviour
{
    public GameObject coche;
    public GameObject placementIndicator;
    public GameObject carControls;
    public GameObject placeCarButton;


    void Start()
    {
        coche.SetActive(false);
        carControls.SetActive(false);
        placeCarButton.SetActive(true);
        placementIndicator.SetActive(true);
    }


    public void OnPlaceCarButton()
    {
        coche.SetActive(true);
        coche.transform.position = placementIndicator.transform.position;


        carControls.SetActive(true);
        placeCarButton.SetActive(false);
        placementIndicator.SetActive(false);
    }
}
