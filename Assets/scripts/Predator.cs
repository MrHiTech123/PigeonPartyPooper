using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Predator : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        DoMovement();
		Animate();
    }
	
	void DoMovement() {
		AccelerateTo(player.transform.position, 1.0f);
		RotateInDirectionOf(player);
		CapSpeed();
		UpdatePosition();
	}
	
	private void CapSpeed() {
		if (velocity.magnitude > maxVelocity) {
			velocity = Vector3.ClampMagnitude(velocity, maxVelocity);
		}
	}
	
	private bool stopping = false;
	
	public static float ToDegrees(float radians) {
		radians = radians % (float)(2 * Math.PI);
		return (float)(180 / Math.PI) * radians;
	}
	public static float ToRadians(float degrees) {
		degrees = degrees % (360);
		return (float)(Math.PI / 180) * degrees;
	}
	
	float ActualAngle(Vector3 vec) {
		
		float toReturn = ToDegrees((float)Math.Atan(vec.y / vec.x));
		if (vec.x < 0) {
			toReturn += 180;
		}
		if (vec.y < 0 && vec.x > 0) {
			toReturn += 360;
		}
		return toReturn;
		
	}
	
	private float maneuverability = 0.5f;
	void RotateInDirectionOf(GameObject player) {
		
		velocity = Vector3.RotateTowards(velocity, player.transform.position - transform.position, ToRadians(maneuverability), 0);
		
		
		// I leave this code here as a monument to my attempt
		// There was a builtin method that did the same thing.
		// This was all pointless. All the pain. All the suffering. And it was right here too
		
		// if (velocity.magnitude < 0.1) {
		// 	return;
		// }
		
		// float factor = Math.Abs(velocity.x / velocity.normalized.x);
		// if (Double.IsNaN(factor)) {
		// 	factor = Math.Abs(velocity.y / velocity.normalized.y);
		// }
		
		// if (Double.IsNaN(velocity.x)) {
		// 	return;
		// } 
		
		// float velocityAngle = ActualAngle(velocity);
		// float desiredAngle = ActualAngle(transform.position - player.transform.position);
		
		
		// if (velocityAngle - desiredAngle <= 1) {
		// 	velocityAngle = desiredAngle;
		// }
		// else if (velocityAngle < desiredAngle) {
		// 	++velocityAngle;
		// }
		// else {
		// 	--velocityAngle;
		// }
		
		
		
		// Vector3 f_velocity = new Vector3(
		// 	(float)(Math.Cos(ToRadians(velocityAngle)) * factor),
		// 	(float)(Math.Sin(ToRadians(velocityAngle)) * factor),
		// 	0
		// );
		
		// Debug.Log(f_velocity);
		// Debug.Log(velocity);
		// Debug.Log(factor);
		
		
		// Debug.Log("F-vel");
		// Debug.Log(f_velocity);
		
		// velocity = f_velocity;
		
		
	}
	
	void UpdatePosition() {
		transform.Translate(velocity);
	}
	
	
	void Animate() {
		switch (direction) {
			case Direction.UP:
				animator.Play("FlyUp");
				break;
			case Direction.DOWN:
				animator.Play("FlyDown");
				break;
			case Direction.LEFT:
				animator.Play("FlyLeft");
				break;
			case Direction.RIGHT:
				animator.Play("FlyRight");
				break;
		}
	}
	private int speed;
	
	private Animator animator;
	
	public GameObject player;
	
	private Direction direction;
	private Vector3 velocity = new Vector3();
	
	private float maxVelocity = 0.15f;
	private float acceleration = 0.003f;	
	public static float Dist(float x1, float y1, float x2, float y2) {
		return (float)Math.Sqrt(Math.Pow(x1 - x2, 2) + Math.Pow(y1 - y2, 2));
	}
	
	void AccelerateDirectionally(Vector3 other, float factor, int sign) {
		
		
		
		Vector3 distanceVector = (this.transform.position - other);
		distanceVector.z = 0;
		distanceVector.Normalize();
		velocity += distanceVector * acceleration * sign * factor;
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
	
	void AccelerateAwayFrom(Vector3 other, float factor) {
		AccelerateDirectionally(other, factor, 1);
	}
	
	void AccelerateTo(Vector3 other, float factor) {
		AccelerateDirectionally(other, factor, -1);
	}
	
}
