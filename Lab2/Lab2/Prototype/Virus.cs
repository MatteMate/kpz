namespace Lab2.Prototype
{
    public class Virus : ICloneable
    {
        public string Name { get; set; }
        public string Species { get; set; }
        public double Weight { get; set; }
        public int Age { get; set; }
        public List<Virus> Children { get; set; }

        public Virus(string name, string species, double weight, int age)
        {
            Name = name;
            Species = species;
            Weight = weight;
            Age = age;
            Children = new List<Virus>();
        }

        public object Clone()
        {
            var clone = new Virus(Name, Species, Weight, Age);
            foreach (var child in Children)
            {
                clone.Children.Add((Virus)child.Clone());
            }
            return clone;
        }

        public void AddChild(Virus child)
        {
            Children.Add(child);
        }

        public void ShowFamily(int indent = 0)
        {
            string prefix = new string(' ', indent * 2);
            Console.WriteLine($"{prefix}Virus: {Name} | Species: {Species} | Weight: {Weight}g | Age: {Age} days");
            foreach (var child in Children)
            {
                child.ShowFamily(indent + 1);
            }
        }
    }
}
