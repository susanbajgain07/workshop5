using System;

namespace Task5;

public abstract class ElectronicDevice
{
    // Private fields for Brand and Price
    private string brand;
    private int price;

    // Public properties to access private fields
    public string Brand
    {
        get { return brand; }
        set { brand = value; }
    }

    public int Price
    {
        get { return price; }
        set { price = value; }
    }
    // Abstract method named ShowInfo to be implemented by derived classes
    public abstract void ShowInfo();

    // Constructor to initialize Brand and Price
    public ElectronicDevice(string brand, int price)
    {
        this.brand = brand;
        this.price = price;
    }
}
