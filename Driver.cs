using System;

public class Driver
{
    private int driverId;
    private string fullName;
    private string phoneNumber;

    public int DriverId
    {
        get { return driverId; }
        set
        {
            if (value > 0)
                driverId = value;
        }
    }

    public string FullName
    {
        get { return fullName; }
        set
        {
            if (!string.IsNullOrWhiteSpace(value))
                fullName = value;
        }
    }

    public string PhoneNumber
    {
        get { return phoneNumber; }
        set
        {
            if (!string.IsNullOrWhiteSpace(value))
                phoneNumber = value;
        }
    }

    public Driver(int driverId, string fullName, string phoneNumber)
    {
        if (driverId <= 0)
            throw new ArgumentException("DriverId must be greater than zero.");

        if (string.IsNullOrWhiteSpace(fullName))
            throw new ArgumentException("FullName cannot be null, empty, or whitespace.");

        if (string.IsNullOrWhiteSpace(phoneNumber))
            throw new ArgumentException("PhoneNumber cannot be null, empty, or whitespace.");

        DriverId = driverId;
        FullName = fullName;
        PhoneNumber = phoneNumber;
    }
}