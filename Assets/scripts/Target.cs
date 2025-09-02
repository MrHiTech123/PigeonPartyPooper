using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;
using System;

public class Target : MonoBehaviour
{
	static Player getPlayer() {
		return FindObjectOfType<Player>();
	}
	
	private Player player;
	private float fearRadius;
	
	private Vector3 destination;
	private const float fearRadiusMin = 5.0f;
	private const float fearRadiusMax = 10.0f;
	
	private Animator animator;
	private Direction direction;
	
	private bool isIdle;
	
    // Start is called before the first frame update
    void Start()
    {
		player = getPlayer();
		fearRadius = UnityEngine.Random.Range(fearRadiusMin, fearRadiusMax);
		GetNewDestination();
		animator = GetComponent<Animator>();
    }
	
	void GetNewDestination() {
		destination = new Vector3(
			UnityEngine.Random.Range(ScreenDimensions.widthMin, ScreenDimensions.widthMax),
			UnityEngine.Random.Range(ScreenDimensions.heightMin, ScreenDimensions.heightMax),
			0
		);
	}
	
	private const float speed = 0.02f;
	
	public static float Dist(float x1, float y1, float x2, float y2) {
		return (float)Math.Sqrt(Math.Pow(x1 - x2, 2) + Math.Pow(y1 - y2, 2));
	}
	public static float Dist(Vector3 v1, Vector3 v2) {
		return Dist(v1.x, v1.y, v2.x, v2.y);
	}
	
	
	
	void MoveDirectionally(Vector3 other, float factor, int sign) {
		
		if (Dist(transform.position, other) <= speed && sign < 0) {
			transform.position = other;
			isIdle = true;
			return;
		}
		
		
		
		isIdle = false;
		Vector3 distanceVector = (this.transform.position - other);
		distanceVector.z = 0;
		distanceVector.Normalize();
		transform.Translate(distanceVector * speed * sign * factor);
		direction = DirectionFunctions.GetDirection(distanceVector * sign);
				
		
		// if (other.x < transform.position.x) {
		// 	transform.Translate(speed * sign, 0, 0);
		// }
		// else if (other.x > transform.position.x) {
		// 	transform.Translate(-speed * sign, 0, 0);
		// }
		// if (other.y < transform.position.y) {
		// 	transform.Translate(0, speed * sign, 0);
		// }
		// else if (other.y > transform.position.y) {
		// 	transform.Translate(0, -speed * sign, 0);
		// }
	}
	
	void MoveAwayFrom(Vector3 other, float factor) {
		MoveDirectionally(other, factor, 1);
	}
	
	void MoveTo(Vector3 other, float factor) {
		MoveDirectionally(other, factor, -1);
	}
	void DoMovement() {
		Vector3 playerPos = player.transform.position;
		
		if (isShatOn || (player.GetHasShatOnSomething() && Dist(playerPos, transform.position) < fearRadius)) {
			MoveAwayFrom(playerPos, 1.0f);
			GetNewDestination();
		}
		else {
			MoveTo(destination, 1.0f);
		}
		if (UnityEngine.Random.Range(0.0f, 1.0f) < (1.0/6000.0)) {
			GetNewDestination(); 
		}
		
		
		
	}
	
	void AnimateDamaged() {
		if (direction == Direction.UP) {
			animator.Play("damagedUp");
		}
		else if (direction == Direction.DOWN) {
			animator.Play("damagedDown");
		}
		else if (direction == Direction.LEFT) {
			animator.Play("damagedLeft");
		}
		else if (direction == Direction.RIGHT) {
			animator.Play("damagedRight");
		}
	}
	void AnimateUndamaged() {
		if (direction == Direction.UP) {
			animator.Play("up");
		}
		else if (direction == Direction.DOWN) {
			animator.Play("down");
		}
		else if (direction == Direction.LEFT) {
			animator.Play("left");
		}
		else if (direction == Direction.RIGHT) {
			animator.Play("right");
		}
	}
	void Animate() {
		
		if (isShatOn) {
			AnimateDamaged();
		}
		else if (isIdle) {
			animator.Play("idle");
		}
		else {
			AnimateUndamaged();
		}
				
	}
	
	// Update is called once per frame
    void Update()
    {
		DoMovement();
		Animate();
    }
	
	private bool isShatOn = false;
	
	public bool GetIsShatOn() {
		return isShatOn;
	}
	
	private static Color RandColor() {
		float red = UnityEngine.Random.Range(0.0f, 255.0f);
		float green = UnityEngine.Random.Range(0.0f, 255.0f);
		float blue = UnityEngine.Random.Range(0.0f, 255.0f);
		return new Color(red, green, blue);
	}
	public void BeShatOn() {
		isShatOn = true;
		GetComponent<Renderer>().material.color = Color.white;
	}
	
	void OnTriggerEnter2D(Collider2D other) {
		// GetComponent<Renderer>().material.color = Color.black;
	}
	
}
