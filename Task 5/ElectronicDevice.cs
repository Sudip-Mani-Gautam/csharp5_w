using System;

public abstract class ElectronicDevice
{
    // Private fields (encapsulation)
    private string brand;
    private double price;

    // Public properties to access private fields
    public string Brand
    {
        get { return brand; }
        set { brand = value; }
    }

    public double Price
    {
        get { return price; }
        set { price = value; }
    }

    // Constructor to initialize fields
    public ElectronicDevice(string brand, double price)
    {
        this.brand = brand;
        this.price = price;
    }

    // Abstract method
    public abstract void ShowInfo();
}
 