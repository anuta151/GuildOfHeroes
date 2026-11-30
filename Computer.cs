public class Computer {
    public string Model;
    public string Processor;
    
    private int _ramSize;
    public int RamSize {
        get { return _ramSize; }
        private set {
            if (value < 0) _ramSize = 0;
            else _ramSize = value;
        }
    }
    
    public int Price;

    public Computer(string model, string processor, int ramSize, int price) {
        Model = model;
        Processor = processor;
        RamSize = ramSize; // Пройдет через проверку в set
        Price = price;
    }

    public void UpgradeRam(int additionalRam) {
        if (additionalRam <= 0) return;
        RamSize += additionalRam;
    }
}