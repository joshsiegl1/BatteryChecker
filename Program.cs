using System;
using System.Management;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Battery Information (.NET 9.0) ===\n");

        try
        {
            // Basic Win32_Battery info
            var searcher = new ManagementObjectSearcher("SELECT * FROM Win32_Battery");
            foreach (ManagementObject obj in searcher.Get())
            {
                Console.WriteLine($"Battery Name: {obj["Name"]}");
                Console.WriteLine($"Status: {BatteryStatus((ushort)obj["BatteryStatus"])}");
                Console.WriteLine($"Estimated Charge Remaining: {obj["EstimatedChargeRemaining"]}%");
                Console.WriteLine($"Estimated RunTime: {obj["EstimatedRunTime"]} minutes");
                Console.WriteLine();
            }

            // Extended info via WMI BatteryStatus (if supported by firmware)
            var wmiSearcher = new ManagementObjectSearcher("root\\WMI", "SELECT * FROM BatteryStatus");
            foreach (ManagementObject obj in wmiSearcher.Get())
            {
                Console.WriteLine("=== Advanced Battery Telemetry ===");
                Console.WriteLine($"Discharge Rate: {obj["DischargeRate"]} mW");
                Console.WriteLine($"Charge Rate: {obj["ChargeRate"]} mW");
                Console.WriteLine($"Remaining Capacity: {obj["RemainingCapacity"]} mWh");
                Console.WriteLine($"Voltage: {obj["Voltage"]} mV");
                Console.WriteLine();
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error retrieving battery information: " + ex.Message);
        }
    }

    static string BatteryStatus(ushort statusCode)
    {
        switch (statusCode)
        {
            case 1:
                return "Discharging";
            case 2:
                return "On AC, not charging";
            case 3:
                return "Fully charged";
            case 4:
                return "Low";
            case 5:
                return "Critical";
            case 6:
                return "Charging";
            case 7:
                return "Charging on high";
            case 8:
                return "Charging on low";
            case 9:
                return "Charging and critical";
            case 10:
                return "Undefined";
            case 11:
                return "Partially charged";
            default:
                return "Battery code not picked up"; 
        }
    }
}


