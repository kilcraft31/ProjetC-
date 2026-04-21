namespace ConsoleApp2
{
    internal class Employe
    {
        public string Name { get; set; }
        public int Age { get; set; }
        public string Position { get; set; }
        public Employe(string name, int age, string position) {
            Name = name;
            Age = age;
            Position = position;
        }
        public void WorkToZoo() {
            Console.WriteLine($"{Name} is working as a zoo.");
        }

    }
}
