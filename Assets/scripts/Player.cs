using System;
// using System.Random;
// using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Player : MonoBehaviour
{
	
    // // Start is called before the first frame update
    void Start()
    {
		audioSource = GetComponent<AudioSource>();
		animator = GetComponent<Animator>();
    }
	
	private AudioSource audioSource; 
	public AudioClip deathSound;
	public AudioClip shittingSound;
	
	private Animator animator;
	
	public TMP_Text shitCounter;
	
	private int peopleShatOn = 0;
	private int maxPeopleShatOn = 10;
	
	private bool hasShatOnSomething = false;
	
	
	public bool GetHasShatOnSomething() {
		return hasShatOnSomething;
	}
	public static float Dist(float x1, float y1, float x2, float y2) {
		return (float)Math.Sqrt(Math.Pow(x1 - x2, 2) + Math.Pow(y1 - y2, 2));
	}
	
	public void Move(float dx, float dy) {
		transform.Translate(dx, dy, 0);
	}
	
	public float playerSpeed = 0.1f;
	// End float literals with f
	
	private Direction direction;
	
	protected void Animate() {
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
	
	void changeDirection(Direction f_direction) {
		direction = f_direction;
		Animate();
	}
	
    // Update is called once per frame
	
	void Shit() {
		foreach (Target currentTarget in currentTargets) {
			if (!currentTarget.GetIsShatOn()) {
				currentTarget.BeShatOn();
				++peopleShatOn;
			}
		}
		
		audioSource.PlayOneShot(shittingSound);
		
		
		
		if (touchingGameStart) {
			Debug.Log("Starting game");
			SceneManager.LoadScene("Game", LoadSceneMode.Single);
		}
		
		if (touchingExit) {
			Debug.Log("Quitting");
			Application.Quit();
		}
		
		if (peopleShatOn >= maxPeopleShatOn) {
			SceneManager.LoadScene("Win", LoadSceneMode.Single);
		}
		
		shitCounter.text = "People pooped on: " + peopleShatOn + "/" + maxPeopleShatOn;
	}
	
	
	
	
	int targetSpawningProbReciporocal = 60;
	int predatorSpawningProbReciporocal = 1000;
	void SpawnTargets() {
		if (UnityEngine.Random.Range(0, targetSpawningProbReciporocal) == 0) {
			GetComponent<Creator>().CreateTarget(transform.position);
		}
	}
	
	void SpawnPredators() {
		if (UnityEngine.Random.Range(0, predatorSpawningProbReciporocal) == 0) {
			GetComponent<Creator>().CreatePredator(transform.position);
		}
	}
	
    void Update()
    {
		Application.targetFrameRate = 60;
		// // Mouse position stuff:
		// if (Input.GetMouseButton(0)) {
		// 	Vector3 mousePos = Input.mousePosition;
		// 	mousePos = Camera.main.ScreenToWorldPoint(mousePos);
		// 	mousePos.z = 0;
		// 	Vector3 distanceVector = mousePos - transform.position;
		// 	float displacementX = Math.Abs(distanceVector.x);
		// 	float displacementY = Math.Abs(distanceVector.y);
		// 	float velocityX = distanceVector.x / (displacementX + displacementY);
		// 	float velocityY = distanceVector.y / (displacementX + displacementY);
			
		// 	velocityX *= (playerSpeed / 1.0f);
		// 	velocityY *= (playerSpeed / 1.0f);
			
		// 	if (Math.Abs(mousePos.x - transform.position.x) >= 0.1 || Math.Abs(mousePos.y - transform.position.y) >= 0.1) {
		// 		Move(velocityX, velocityY);
		// 	}
			
			
		// }
		
		Vector3 moveVector = new Vector3(0, 0, 0);
		
		if (Input.GetKey(KeyCode.UpArrow) || Input.GetKey(KeyCode.W)) {
			// transform.position.y += playerSpeed;
			// DOES NOT WORK
			
			// How to change position:
			// transform.position = new Vector3(
			// 	transform.position.x, 
			// 	transform.position.y + playerSpeed,
			// 	transform.position.z
			// );
			
			// Alternatively:
			// Vector3 speedVec = new Vector3(0, playerSpeed, 0);
			// transform.position += speedVec;
			
			// Alternatively alternatively:
			direction = Direction.UP;
			moveVector += DirectionFunctions.vectors.GetValueOrDefault(direction);
			
		}
		if (Input.GetKey(KeyCode.DownArrow) || Input.GetKey(KeyCode.S)) {
			direction = Direction.DOWN;
			moveVector += DirectionFunctions.vectors.GetValueOrDefault(direction);
		}
		if (Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.A)) {
			direction = Direction.LEFT;
			moveVector += DirectionFunctions.vectors.GetValueOrDefault(direction);
		}
		if (Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.D)) {
			direction = Direction.RIGHT;
			moveVector += DirectionFunctions.vectors.GetValueOrDefault(direction);
		}
		if (Input.GetKey(KeyCode.Space)) {
			hasShatOnSomething = true;
			if (!spaceIsDown) {
				spaceIsDown = true;	
				Shit();
			}
		}
		if (!Input.GetKey(KeyCode.Space)) {
			spaceIsDown = false;
		}
		
		moveVector = moveVector.normalized * playerSpeed;
		
		transform.Translate(moveVector);
		
		Animate();
		SpawnTargets();
		
		
    }
	
	private HashSet<Target> currentTargets = new HashSet<Target>();
	private bool spaceIsDown = false;
	private bool touchingGameStart = false;
	private bool touchingExit = false;
	public HashSet<Target> GetCurrentTargets() {
		return currentTargets;
	}
	void OnCollisionEnter2D(Collision2D other) {}
	
	private IEnumerator<WaitForSeconds> WaitToLose() {
		yield return new WaitForSeconds(1f);
		Debug.Log("Made it to lose scene");
		SceneManager.LoadScene("Lose");
	}
	void Die() {
		StartCoroutine(WaitToLose());
		audioSource.PlayOneShot(deathSound);
		GetComponent<Renderer>().enabled = false;
	}
	void OnTriggerEnter2D(Collider2D other) {
		
		if (other.gameObject.CompareTag("Play")) {
			touchingGameStart = true;
		}
		else if (other.gameObject.CompareTag("Exit")) {
			touchingExit = true;
		}
		
		Debug.Log(other.gameObject.tag);
		if (other.gameObject.CompareTag("Predator")) {
			Die();
		}
		
		Target targetImOver = other.GetComponent<Target>();
		
		if (targetImOver != null) {
			currentTargets.Add(targetImOver);
		}
	}
	
	// private IEnumerator DisableMessage() {
	// 	yield return new WaitForSeconds(1f);
	// 	textBox.SetActive(false);
	// }
	
	void OnTriggerExit2D(Collider2D other) {
		Target otherTarget = other.GetComponent<Target>();
		
		
		
		if (other.gameObject.CompareTag("Play")) {
			touchingGameStart = false;
		}
		if (other.gameObject.CompareTag("Exit")) {
			touchingExit = false;
		}
		
		
		if (otherTarget == null) {
			return;
		}
		
		if (currentTargets.Contains(otherTarget)) {
			currentTargets.Remove(otherTarget);
		}
	}
}
