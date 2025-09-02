using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Creator : MonoBehaviour
{
	public GameObject target;
	public GameObject predator;
    // Start is called before the first frame update
    void Start()
    {
        
    }
	
	public const int widthMin = -10;
	public const int widthMax = 10;
	public const int heightMin = -5;
	public const int heightMax = 5;
	
	public static Vector3 RandomPos(Vector3 relative) {
		return new Vector3(Random.Range(widthMin, widthMax) + relative.x, Random.Range(heightMin, heightMax) + relative.y, 0);
	}
	
	public static Quaternion NoRotation() {
		return new Quaternion(0, 0, 0, 0);
	}
	public void CreateTarget(Vector3 relativePos) {
		Instantiate(target, RandomPos(relativePos), NoRotation());
	}
	
	public void CreatePredator(Vector3 relative) {
		Instantiate(predator, RandomPos(relative), NoRotation());
	}
	
    // Update is called once per frame
    void Update()
    {
        
    }
}
