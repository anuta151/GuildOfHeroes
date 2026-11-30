public class Computer {
    public string Model;
    public string Processor;
    public int RamSize;
    public int Price;

    public Computer(string model, string processor, int ramSize, int price) {
        Model = model;
        Processor = processor;
        RamSize = ramSize;
        Price = price;
    }

    
    public void UpgradeRam(int additionalRam) {
        if (additionalRam <= 0) {
            return; 
        }
        RamSize += additionalRam;
    }
}