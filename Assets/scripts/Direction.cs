using System.Collections.Generic;
using UnityEngine;
using System;
public enum Direction {
	UP,
	DOWN,
	LEFT,
	RIGHT,
}
public static class DirectionFunctions {
	public static Dictionary<Direction, Vector3> vectors = new Dictionary<Direction, Vector3>();
	static DirectionFunctions() {
		vectors.Add(Direction.UP, new Vector3(0, 1, 0));
		vectors.Add(Direction.DOWN, new Vector3(0, -1, 0));
		vectors.Add(Direction.LEFT, new Vector3(-1, 0, 0));
		vectors.Add(Direction.RIGHT, new Vector3(1, 0, 0));
	}
	private static Vector3 zeroVector = new Vector3(1, 0, 0);
	private static Vector3 fortyFiveVector = new Vector3(1, 1, 0).normalized;
	public static float GetAngle(Vector3 to) {
		return Vector3.Angle(zeroVector, to);
	}
	public static Direction GetDirection(Vector3 vector3) {
		bool goingUp = vector3.y > 0;
		bool goingRight = vector3.x > 0;
		
		if (Math.Abs(vector3.y) > Math.Abs(vector3.x)) {
			return goingUp? Direction.UP : Direction.DOWN;
		}
		else {
			return goingRight? Direction.RIGHT : Direction.LEFT;
		}
		
	}
	
}