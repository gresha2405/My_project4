using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System;
public class point : MonoBehaviour
{
    public static point instance;
    public int drift_points;
    public Text points;
    // Start is called before the first frame update
    private void Awake()
    {
        instance = this;
    }
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        points.text = Convert.ToString(drift_points);
    }
}
