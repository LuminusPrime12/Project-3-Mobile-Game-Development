using System;


[Serializable]
public class SaveData
{
    public int Attempts = 0;      // total runs started
    public float BestTime = 0f;   // fastest escape in seconds (0 = never escaped)
    public int Wins = 0;          // total escapes
    public int Deaths = 0;        // total times the robot was destroyed
}