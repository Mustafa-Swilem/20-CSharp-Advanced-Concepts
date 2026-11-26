using System;

namespace Events_TemperatureSensorAlarmSystem
{
    public class TemperatureAlarmEventArgs : EventArgs
    {
        public double Temperature { get; }
        public string Location { get; }
        public string AlarmMessage { get; }

        public TemperatureAlarmEventArgs(double temperature, string location, string alarmMessage)
        {
            Temperature = temperature;
            Location = location;
            AlarmMessage = alarmMessage;
        }
    }

    public class TemperatureSensor
    {
        public event EventHandler<TemperatureAlarmEventArgs> OnTemperatureAlarm;

        private readonly string _location;
        private readonly double _criticalTemperature;

        public TemperatureSensor(string location, double criticalTemperature)
        {
            _location = location;
            _criticalTemperature = criticalTemperature;
        }

        protected virtual void RaiseTemperatureAlarm(TemperatureAlarmEventArgs e)
        {
            OnTemperatureAlarm?.Invoke(this, e);
        }

        public void DetectTemperature(double currentTemperature)
        {
            Console.WriteLine($"[{_location}] Current Temperature: {currentTemperature}°C");

            if (currentTemperature >= _criticalTemperature)
            {
                RaiseTemperatureAlarm(new TemperatureAlarmEventArgs(
                    currentTemperature,
                    _location,
                    $"ALARM in {_location}! Temperature reached {currentTemperature}°C (Critical limit: {_criticalTemperature}°C)."
                ));
            }
        }
    }

    public class AlarmSystem
    {
        public void Subscribe(TemperatureSensor sensor)
        {
            sensor.OnTemperatureAlarm += TriggerAlarm;
        }

        private void TriggerAlarm(object sender, TemperatureAlarmEventArgs e)
        {
            Console.WriteLine(e.AlarmMessage);
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            TemperatureSensor sensor = new TemperatureSensor("Server Room", 40.0);
            AlarmSystem alarmSystem = new AlarmSystem();
            alarmSystem.Subscribe(sensor);

            sensor.DetectTemperature(24.0);
            Console.WriteLine(new string('-', 40));
            sensor.DetectTemperature(45.5);
        }
    }
}