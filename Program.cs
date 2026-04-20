using System;
using System.Collections.Generic;

namespace SmartHomeSimulator
{
    public interface IProgrammable
    {
        void SetSchedule(string time);
    }

    public abstract class SmartDevice
    {
        public delegate void BatteryLevelHandler(SmartDevice device);
        public event BatteryLevelHandler OnCriticalBattery;

        public string Name { get; set; }
        public bool IsOn { get; protected set; }
        public int BatteryLevel { get; protected set; }

        public SmartDevice(string name, int initialBattery)
        {
            Name = name;
            BatteryLevel = initialBattery;
        }

        public abstract void PerformAction();

        public void UseBattery(int amount)
        {
            BatteryLevel -= amount;
            Console.WriteLine($"{Name}: Baterie {BatteryLevel}%");

            if (BatteryLevel < 10 && OnCriticalBattery != null)
            {
                OnCriticalBattery(this);
            }
        }
    }

    public class SmartLight : SmartDevice
    {
        public SmartLight(string name, int battery) : base(name, battery) { }

        public override void PerformAction()
        {
            IsOn = true;
            Console.WriteLine($"{Name} s-a aprins.");
            UseBattery(5);
        }
    }

    public class Thermostat : SmartDevice, IProgrammable
    {
        public Thermostat(string name, int battery) : base(name, battery) { }

        public override void PerformAction()
        {
            Console.WriteLine($"{Name} reglează temperatura.");
            UseBattery(15);
        }

        public void SetSchedule(string time)
        {
            Console.WriteLine($"{Name} programat la ora {time}.");
        }
    }

    public class SecurityCamera : SmartDevice
    {
        public SecurityCamera(string name, int battery) : base(name, battery) { }

        public override void PerformAction()
        {
            Console.WriteLine($"{Name} înregistrează mișcare.");
            UseBattery(20);
        }
    }

    public class CentralHub
    {
        public void ConnectDevice(SmartDevice device)
        {
            device.OnCriticalBattery += HandleCriticalBattery;
        }

        private void HandleCriticalBattery(SmartDevice device)
        {
            Console.WriteLine($"[ALERTĂ HUB] Atenție! Dispozitivul {device.Name} are bateria critică!");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            CentralHub hub = new CentralHub();

            SmartLight light = new SmartLight("Bec Living", 15);
            Thermostat thermo = new Thermostat("Termostat Hol", 20);
            SecurityCamera cam = new SecurityCamera("Cameră Curte", 30);

            hub.ConnectDevice(light);
            hub.ConnectDevice(thermo);
            hub.ConnectDevice(cam);

            Console.WriteLine("--- Testare Smart Home ---");
            light.PerformAction();
            light.PerformAction();
            
            thermo.PerformAction();
            thermo.SetSchedule("22:00");

            cam.PerformAction();

            Console.ReadKey();
        }
    }
}