public class tigre : Animal {
    public tigre(string name, int age) : base(name, "Tigre", age) {}
    public void Roar() {
        Console.WriteLine($"{Name} the {Species} roars!");
    }
}