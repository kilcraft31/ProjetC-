public class Zoo {

    public bool IsOpen { get; set; }
    public string Name { get; set; }
    public List<Animal> Animals { get; set; }
    public Zoo(string name) {
        Name = name;
        Animals = new List<Animal>();
    }
    public void AddAnimal(Animal animal) {
        Animals.Add(animal);
    }
    public void DisplayAnimals() {
        Console.WriteLine($"Animals in {Name}:");
        foreach (var animal in Animals) {
            Console.WriteLine($"- {animal.Name} ({animal.Species})");
        }
    }
    public void Open() {
        IsOpen = true;
        Console.WriteLine($"{Name} is now open.");
    }
    public void Close() {
        IsOpen = false;
        Console.WriteLine($"{Name} is now closed.");
    }

    public void Meeting() {
    
    
    }







    }



