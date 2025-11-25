using System;
using Task5;

namespace Task5;

public class ElectronicStore
{
    // Maintain a list of ElectronicDevice objects.
    private List<ElectronicDevice> _devices = new List<ElectronicDevice>();

    // AddDevice method
    public void AddDevice(ElectronicDevice device)
    {
        _devices.Add(device);
        Console.WriteLine($"Added device: {device.Brand} {device.Price}");
    }

    // RemoveDevice method
    public void RemoveDevice(ElectronicDevice device)
    {
        if (_devices.Remove(device))
        {
            Console.WriteLine($"Removed device: {device.Brand} {device.Price}");
        }
        else
        {
            Console.WriteLine("Device not found in store.");
        }
    }

    // ShowAllDeviceDetails method
    public void ShowAllDeviceDetails()
    {
        Console.WriteLine("\n--- All Devices in Store ---");
        foreach (var device in _devices)
        {
            // Call the common ShowInfo() method
            device.ShowInfo();

            // Downcast and call child specific methods too (Hint from question)
            if (device is Laptop laptop)
            {
                laptop.TurnOnBattery();
            }
            else if (device is Smartphone smartphone)
            {
                smartphone.EnableCamera();
            }
        }
        Console.WriteLine("----------------------------");
    }
}
