using Itmo.ObjectOrientedProgramming.Lab3.Creatures;

namespace Itmo.ObjectOrientedProgramming.Lab3.Modifiers;

public class MagicShield : ModifierDecorator
{
    private bool _isFirstDamage = true;

    public MagicShield(ICreature inner)
            : base(inner) { }

    public override void GetDamage(int damage)
    {
        if (_isFirstDamage)
        {
            _isFirstDamage = false;
            return;
        }

        base.GetDamage(damage);
    }

    public override ICreature Clone()
    {
        return new MagicShield(Inner.Clone());
    }
}