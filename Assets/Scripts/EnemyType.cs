// DATA CLASS: a normal C# class (not a MonoBehaviour) that describes one kind of enemy.
public class EnemyType
{
    // Private fields
    private string name;
    private int damage;
    private float speed;
    private float attackDelay;

    // Constructor with parameters
    public EnemyType(string name, int damage, float speed, float attackDelay)
    {
        this.name = name;
        this.damage = damage < 0 ? 0 : damage;
        this.speed = speed < 0f ? 0f : speed;
        this.attackDelay = attackDelay < 0.1f ? 0.1f : attackDelay;
    }

    // Properties (read only)
    public string Name
    {
        get { return name; }
    }

    public int Damage
    {
        get { return damage; }
    }

    public float Speed
    {
        get { return speed; }
    }

    public float AttackDelay
    {
        get { return attackDelay; }
    }

    public string Describe()
    {
        return name + " (damage " + damage + ", speed " + speed + ", hits every " + attackDelay + "s)";
    }
}
