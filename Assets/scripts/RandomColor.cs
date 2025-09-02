using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RandomColor : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
		BecomeRandomColor();
    }
	
	protected static Color RandColor() {
		float red = Random.Range(0.0f, 255.0f);
		float green = Random.Range(0.0f, 255.0f);
		float blue = Random.Range(0.0f, 255.0f);
		return new Color(red, green, blue);
	}
	
	
	void BecomeRandomColor() {
		GetComponent<Renderer>().material.color = Color.black;
	}
	
    // Update is called once per frame
    void Update()
    {
		// Debug.Log("Hello world");
		BecomeRandomColor();
    }
	
}
