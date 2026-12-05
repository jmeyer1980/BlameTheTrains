using UnityEngine;
using UnityEditor;
using System;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "LevelData", menuName = "CheckmateExpress/Level Data", order = 1)]
public class LevelScriptableObject : ScriptableObject
{
    [Header("Level Settings")]
    public int boardSize = 6;
    
    [TextArea]
    public List<string[]> grid = new List<string[]>();
    
    [Header("Train Configuration")]
    public List<TrainData> trains = new List<TrainData>();
    
    [Header("Level Progression")]
    public string lesson;
    public string goal;
    public int moveLimit = 15;
    
    [Serializable]
    public class TrainData
    {
        public int id;
        public Vector2Int startingPosition;
        public string type;
        public string beamDirection;
    }
}