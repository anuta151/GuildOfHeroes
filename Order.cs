public class Order {
    public int Id { get; private set; }
    public Computer? AssignedComputer { get; private set; }
    public OrderStatus Status { get; private set; }

    public Order(int id) {
        Id = id;
        AssignedComputer = null;
        Status = OrderStatus.Open;
    }

    public bool TryStart(Computer comp) {
        if (Status != OrderStatus.Open) return false;
        AssignedComputer = comp;
        Status = OrderStatus.Active;
        return true;
    }

    public bool TryFinish() {
        if (Status != OrderStatus.Active) return false;
        if (AssignedComputer == null) return false;
        AssignedComputer.UpgradeRam(8);
        Status = OrderStatus.Completed;
        return true;
    }

    public bool TryCancel() {
        if (Status != OrderStatus.Open && Status != OrderStatus.Active) return false;
        Status = OrderStatus.Cancelled;
        return true;
    }

    public string GetInfo() {
        string compText = "не назначен";
        if (AssignedComputer != null) compText = AssignedComputer.Model;
        return $"Заказ №{Id}: компьютер {compText}, статус: {Status}";
    }
}