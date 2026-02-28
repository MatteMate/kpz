namespace Lab2.Builder
{
    // Product
    public class Character
    {
        public string Name { get; set; } = "";
        public string Type { get; set; } = "";
        public int Height { get; set; }
        public string Build { get; set; } = "";
        public string HairColor { get; set; } = "";
        public string EyeColor { get; set; } = "";
        public string Clothing { get; set; } = "";
        public List<string> Inventory { get; set; } = new();
        public List<string> Deeds { get; set; } = new();
        public string SpecialAbility { get; set; } = "";

        public void ShowInfo()
        {
            Console.WriteLine($"\n=== {Type}: {Name} ===");
            Console.WriteLine($"Height: {Height} cm");
            Console.WriteLine($"Build: {Build}");
            Console.WriteLine($"Hair: {HairColor}");
            Console.WriteLine($"Eyes: {EyeColor}");
            Console.WriteLine($"Clothing: {Clothing}");
            Console.WriteLine($"Inventory: {string.Join(", ", Inventory)}");
            Console.WriteLine($"Special Ability: {SpecialAbility}");
            Console.WriteLine($"Deeds: {string.Join(", ", Deeds)}");
        }
    }

    // Builder interface
    public interface ICharacterBuilder
    {
        ICharacterBuilder SetName(string name);
        ICharacterBuilder SetHeight(int height);
        ICharacterBuilder SetBuild(string build);
        ICharacterBuilder SetHairColor(string color);
        ICharacterBuilder SetEyeColor(string color);
        ICharacterBuilder SetClothing(string clothing);
        ICharacterBuilder AddInventoryItem(string item);
        ICharacterBuilder SetSpecialAbility(string ability);
        ICharacterBuilder AddDeed(string deed);
        Character Build();
    }

    // Concrete Builder: Hero
    public class HeroBuilder : ICharacterBuilder
    {
        private Character _character = new() { Type = "Hero" };

        public ICharacterBuilder SetName(string name) { _character.Name = name; return this; }
        public ICharacterBuilder SetHeight(int height) { _character.Height = height; return this; }
        public ICharacterBuilder SetBuild(string build) { _character.Build = build; return this; }
        public ICharacterBuilder SetHairColor(string color) { _character.HairColor = color; return this; }
        public ICharacterBuilder SetEyeColor(string color) { _character.EyeColor = color; return this; }
        public ICharacterBuilder SetClothing(string clothing) { _character.Clothing = clothing; return this; }
        public ICharacterBuilder AddInventoryItem(string item) { _character.Inventory.Add(item); return this; }
        public ICharacterBuilder SetSpecialAbility(string ability) { _character.SpecialAbility = ability; return this; }

        public ICharacterBuilder AddGoodDeed(string deed)
        {
            _character.Deeds.Add($"[Good] {deed}");
            return this;
        }

        public ICharacterBuilder AddDeed(string deed) { return AddGoodDeed(deed); }

        public Character Build()
        {
            var result = _character;
            _character = new Character { Type = "Hero" };
            return result;
        }
    }

    // Concrete Builder: Enemy
    public class EnemyBuilder : ICharacterBuilder
    {
        private Character _character = new() { Type = "Enemy" };

        public ICharacterBuilder SetName(string name) { _character.Name = name; return this; }
        public ICharacterBuilder SetHeight(int height) { _character.Height = height; return this; }
        public ICharacterBuilder SetBuild(string build) { _character.Build = build; return this; }
        public ICharacterBuilder SetHairColor(string color) { _character.HairColor = color; return this; }
        public ICharacterBuilder SetEyeColor(string color) { _character.EyeColor = color; return this; }
        public ICharacterBuilder SetClothing(string clothing) { _character.Clothing = clothing; return this; }
        public ICharacterBuilder AddInventoryItem(string item) { _character.Inventory.Add(item); return this; }
        public ICharacterBuilder SetSpecialAbility(string ability) { _character.SpecialAbility = ability; return this; }

        public ICharacterBuilder AddEvilDeed(string deed)
        {
            _character.Deeds.Add($"[Evil] {deed}");
            return this;
        }

        public ICharacterBuilder AddDeed(string deed) { return AddEvilDeed(deed); }

        public Character Build()
        {
            var result = _character;
            _character = new Character { Type = "Enemy" };
            return result;
        }
    }

    // Director
    public class CharacterDirector
    {
        public Character CreateDreamHero(HeroBuilder builder)
        {
            return (Character)builder
                .SetName("Arthas the Brave")
                .SetHeight(185)
                .SetBuild("Athletic")
                .SetHairColor("Golden")
                .SetEyeColor("Blue")
                .SetClothing("Shining Plate Armor")
                .AddInventoryItem("Holy Sword")
                .AddInventoryItem("Shield of Light")
                .AddInventoryItem("Healing Potion x5")
                .SetSpecialAbility("Divine Shield")
                .AddDeed("Saved the village from dragon")
                .AddDeed("Healed the sick villagers")
                .AddDeed("Protected the kingdom from invasion")
                .Build();
        }

        public Character CreateArchEnemy(EnemyBuilder builder)
        {
            return (Character)builder
                .SetName("Malachar the Dark")
                .SetHeight(200)
                .SetBuild("Massive")
                .SetHairColor("Black")
                .SetEyeColor("Red")
                .SetClothing("Dark Obsidian Armor")
                .AddInventoryItem("Cursed Blade")
                .AddInventoryItem("Amulet of Shadows")
                .AddInventoryItem("Poison Vial x3")
                .SetSpecialAbility("Shadow Strike")
                .AddDeed("Destroyed the ancient forest")
                .AddDeed("Enslaved the mountain dwarves")
                .AddDeed("Cursed the river of life")
                .Build();
        }
    }
}
