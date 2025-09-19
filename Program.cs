// See https://aka.ms/new-console-template for more information


/* Write a console app in C# to calculate and print the Electricity bill of a given customer.

The customer id, name, and KWh(units) consumed by the user should be input from the keyboard and display the total amount to pay to the customer.

The formula is as follows:

Unit                                   Charge/unit

up to 199                              @1.20/unit

200 and above but less than 400        @1.50/unit

400 and above but less than 600        @1.80/unit

600 and above                          @2.00/unit

If bill exceeds $400 then a surcharge of 15% will be charged.

Test Data:

1001
James
800

Expected Output:
Customer IDNO: 1001
Customer Name: James
units consumed: 800
Amount Charges @$ 2.00 per unit : 1600.00
Surcharge Amount : 240.00*/

using System;

public class ElectricBill
{
    public int CustomerId { get; set; }
    public string CustomerName { get; set; }
    public double UnitsConsumed { get; set; }
    public double ChargePerUnit { get; private set; }
    public double Surcharge { get; private set; }
    public double TotalAmount { get; private set; }

    // Constructor
    public ElectricBill(int customerId, string customerName, double unitsConsumed)
    {
        CustomerId = customerId;
        CustomerName = customerName;
        UnitsConsumed = unitsConsumed;
        CalculateBill(); // do calculation immediately
    }

    // Determine charges with Tiered Rates
    private void CalculateBill()
    {
        if (UnitsConsumed < 200)
        {
            ChargePerUnit = 1.20;
        }
        else if (UnitsConsumed >= 200 && UnitsConsumed < 400)
        {
            ChargePerUnit = 1.50;
        }
        else if (UnitsConsumed >= 400 && UnitsConsumed < 600)
        {
            ChargePerUnit = 1.80;
        }
        else // 600 and above
        {
            ChargePerUnit = 2.00;
        }

        double baseAmount = UnitsConsumed * ChargePerUnit;
        TotalAmount = baseAmount;

        if (TotalAmount > 400)
        {
            Surcharge = TotalAmount * 0.15;
            TotalAmount += Surcharge;
        }
    }

    // Print the bill
    public void PrintBill()
    {
        Console.WriteLine("\nCustomer IDNO: " + CustomerId);
        Console.WriteLine("Customer Name: " + CustomerName);
        Console.WriteLine("Units Consumed: " + UnitsConsumed);
        Console.WriteLine("Amount Charges @ $" + ChargePerUnit + " per unit : " + (UnitsConsumed * ChargePerUnit).ToString("F2"));

        if (Surcharge > 0)
        {
            Console.WriteLine("Surcharge Amount : " + Surcharge.ToString("F2"));
        }
        Console.WriteLine("Total Amount to Pay : " + TotalAmount.ToString("F2"));
    }

    // Main entry point
    public static void Main(string[] args)
    {
        Console.Write("Enter Customer ID: ");
        int customerId = Convert.ToInt32(Console.ReadLine());

        Console.Write("Enter Customer Name: ");
        string customerName = Console.ReadLine();

        Console.Write("Enter Units Consumed: ");
        double unitsConsumed = Convert.ToDouble(Console.ReadLine());

        // Create object and calculate automatically
        ElectricBill bill = new ElectricBill(customerId, customerName, unitsConsumed);

        // Print the bill
        bill.PrintBill();
    }
}
