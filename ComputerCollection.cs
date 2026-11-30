public class ComputerCollection {
    private List<Computer> _computers = new List<Computer>();

    public string Name { get; private set; }

    public int Count {
        get { return _computers.Count; }
    }

    public ComputerCollection(string name) {
        Name = name;
    }

    public bool AddComputer(Computer comp) {
        if (FindByModel(comp.Model) != null) {
            return false;
        }
        _computers.Add(comp);
        return true;
    }

    public Computer? FindByModel(string model) {
        if (string.IsNullOrWhiteSpace(model)) return null;
        string searchModel = model.Trim();

        foreach (Computer comp in _computers) {
            if (string.Equals(comp.Model, searchModel, StringComparison.OrdinalIgnoreCase)) {
                return comp;
            }
        }
        return null;
    }

    public bool RemoveComputer(string model) {
        Computer? comp = FindByModel(model);
        if (comp == null) return false;
        return _computers.Remove(comp);
    }

    public List<Computer> GetComputers() {
        List<Computer> result = new List<Computer>();
        foreach (Computer comp in _computers) {
            result.Add(comp);
        }
        return result;
    }

    public int CountWithRam(int minimumRam) {
        int count = 0;
        foreach (Computer comp in _computers) {
            if (comp.RamSize >= minimumRam) {
                count++;
            }
        }
        return count;
    }

    // НОВЫЙ МЕТОД: Проверяем, занят ли компьютер прямо сейчас
    public bool IsBusy(Computer comp, List<Order> allOrders) {
        foreach (Order order in allOrders) {
            if (order.Status == OrderStatus.Active && order.AssignedComputer == comp) {
                return true;
            }
        }
        return false;
    }
}