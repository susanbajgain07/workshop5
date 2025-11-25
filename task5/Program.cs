using Task5;

namespace Task5;
public class Program
{
    public static void Main(string[] args)
    {
        // ElectronicsStore object
        ElectronicStore store = new ElectronicStore();

        Laptop laptop1 = new Laptop("Dell", 80000);
        Smartphone phone1 = new Smartphone("Samsung", 50000);

        // Add them to the store
        store.AddDevice(laptop1);
        store.AddDevice(phone1);
        // Call ShowAllDeviceDetails to display info and child-specific behavior
        store.ShowAllDeviceDetails();
    }
}