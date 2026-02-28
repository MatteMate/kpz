namespace Lab3.Decorator
{
    // Base component
    public abstract class Hero
    {
        public abstract string Name { get; }
        public abstract int Attack { get; }
        public abstract int Defense { get; }
        public abstract string GetDescription();
    }

    // Concrete heroes
    public class Warrior : Hero
    {
        public override string Name => "Warrior";
        public override int Attack => 15;
        public override int Defense => 10;
        public override string GetDescription() => $"{Name} (ATK:{Attack}, DEF:{Defense})";
    }

    public class Mage : Hero
    {
        public override string Name => "Mage";
        public override int Attack => 20;
        public override int Defense => 5;
        public override string GetDescription() => $"{Name} (ATK:{Attack}, DEF:{Defense})";
    }

    public class Palladin : Hero
    {
        public override string Name => "Palladin";
        public override int Attack => 12;
        public override int Defense => 15;
        public override string GetDescription() => $"{Name} (ATK:{Attack}, DEF:{Defense})";
    }

    // Base decorator
    public abstract class InventoryDecorator : Hero
    {
        protected Hero _hero;

        protected InventoryDecorator(Hero hero)
        {
            _hero = hero;
        }

        public override string Name => _hero.Name;
    }

    // Clothing decorators
    public class ArmorDecorator : InventoryDecorator
    {
        private readonly string _armorName;
        private readonly int _defenseBonus;

        public ArmorDecorator(Hero hero, string armorName, int defenseBonus) : base(hero)
        {
            _armorName = armorName;
            _defenseBonus = defenseBonus;
        }

        public override int Attack => _hero.Attack;
        public override int Defense => _hero.Defense + _defenseBonus;
        public override string GetDescription() => $"{_hero.GetDescription()} + [{_armorName} DEF+{_defenseBonus}]";
    }

    // Weapon decorators
    public class WeaponDecorator : InventoryDecorator
    {
        private readonly string _weaponName;
        private readonly int _attackBonus;

        public WeaponDecorator(Hero hero, string weaponName, int attackBonus) : base(hero)
        {
            _weaponName = weaponName;
            _attackBonus = attackBonus;
        }

        public override int Attack => _hero.Attack + _attackBonus;
        public override int Defense => _hero.Defense;
        public override string GetDescription() => $"{_hero.GetDescription()} + [{_weaponName} ATK+{_attackBonus}]";
    }

    // Artifact decorators
    public class ArtifactDecorator : InventoryDecorator
    {
        private readonly string _artifactName;
        private readonly int _attackBonus;
        private readonly int _defenseBonus;

        public ArtifactDecorator(Hero hero, string artifactName, int attackBonus, int defenseBonus) : base(hero)
        {
            _artifactName = artifactName;
            _attackBonus = attackBonus;
            _defenseBonus = defenseBonus;
        }

        public override int Attack => _hero.Attack + _attackBonus;
        public override int Defense => _hero.Defense + _defenseBonus;
        public override string GetDescription() =>
            $"{_hero.GetDescription()} + [{_artifactName} ATK+{_attackBonus} DEF+{_defenseBonus}]";
    }
}
