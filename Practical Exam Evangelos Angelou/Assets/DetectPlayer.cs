using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DetectPlayer : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    private void OnTriggerEnter(Collider other)
    {
        if (gameObject.CompareTag("Player"))
        {
            Debug.Log("Idenified Player");
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (gameObject.CompareTag("Player"))
        {
            Debug.Log("Lost Sight of Player");
        }
    }
}
