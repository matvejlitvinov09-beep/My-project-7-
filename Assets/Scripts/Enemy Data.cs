using UnityEngine;

[CreateAssetMenu(fileName = "NewEnemy", menuName = "GameData/EnemyData")]
public class EnemyData : ScriptableObject
{
    public string enemyName;
    public int health;
    public float speed;
    public int damage;
    public float attackRange = 2f; // ← добавлено для домашки
    public Sprite enemySprite;
}