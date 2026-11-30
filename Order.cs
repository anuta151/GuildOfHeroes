public class Order {
    public int Id { get; private set; }
    public Computer? AssignedComputer { get; private set; }
    public bool IsCompleted { get; private set; }

    public Order(int id) {
        Id = id;
        AssignedComputer = null;
        IsCompleted = false;
    }

    public bool TryStart(Computer comp) {
        if (IsCompleted) return false;
        if (AssignedComputer != null) return false;
        
        AssignedComputer = comp;
        return true;
    }

    public bool TryFinish() {
        if (IsCompleted) return false;
        if (AssignedComputer == null) return false;

        // При завершении заказа делаем апгрейд ОЗУ
        AssignedComputer.UpgradeRam(8);
        IsCompleted = true;
        return true;
    }

    public string GetInfo() {
        string compText = "не назначен";
        if (AssignedComputer != null) compText = AssignedComputer.Model;
        string doneText = IsCompleted ? "да" : "нет";
        return $"Заказ №{Id}: компьютер {compText}, выполнен: {doneText}";
    }
}