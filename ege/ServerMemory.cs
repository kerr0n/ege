namespace ege;

public class ServerMemory
{
    private int capacityKb;
    public int UsedKb { get; private set; }

    public ServerMemory(int capacityKb)
    {
        this.capacityKb = capacityKb;
        this.UsedKb = 0;
    }

    public void Store(Request request)
    {
        throw new NotImplementedException();
    }

    public int GetTwoBackupSum()
    {
        throw new NotImplementedException();
    }
}
