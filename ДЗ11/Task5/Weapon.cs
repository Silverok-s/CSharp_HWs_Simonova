public class Weapon
{
    public Func<int, int>? DamageModifier;

    public int Attack(int baseDamage) => DamageModifier != null ? DamageModifier(baseDamage) : baseDamage;
}