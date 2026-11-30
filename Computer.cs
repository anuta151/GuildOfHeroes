public class Computer {
    public string Model;
    public string Processor;
    public int RamSize; // в гигабайтах
    public int Price;   // в рублях

    public Computer(string model, string processor, int ramSize, int price) {
        Model = model;
        Processor = processor;
        RamSize = ramSize;
        Price = price;
    }
}