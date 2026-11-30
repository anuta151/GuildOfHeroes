public class ComputerCollection {
    public string Name { get; private set; }
    public List<Computer> Computers { get; private set; } = new List<Computer>();

    public ComputerCollection(string name) {
        Name = name;
    }
}