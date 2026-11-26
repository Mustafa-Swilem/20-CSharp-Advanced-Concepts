using System;

namespace Events_TemperatureMonitorThresholdAlerts
{
    public class TemperatureAlertEventArgs : EventArgs
    {
        public double CurrentTemperature { get; }
        public double Threshold { get; }
        public string AlertMessage { get; }

        public TemperatureAlertEventArgs(double currentTemperature, double threshold, string alertMessage)
        {
            CurrentTemperature = currentTemperature;
            Threshold = threshold;
            AlertMessage = alertMessage;
        }
    }

    public class TemperatureMonitor
    {
        public event EventHandler<TemperatureAlertEventArgs> OnThresholdExceeded;

        private readonly double _threshold;

        public TemperatureMonitor(double threshold)
        {
            _threshold = threshold;
        }

        protected virtual void RaiseThresholdExceeded(TemperatureAlertEventArgs e)
        {
            OnThresholdExceeded?.Invoke(this, e);
        }

        public void CheckTemperature(double temperature)
        {
            Console.WriteLine($"Reading temperature: {temperature}°C");

            if (temperature > _threshold)
            {
                RaiseThresholdExceeded(new TemperatureAlertEventArgs(
                    temperature,
                    _threshold,
                    $"Warning! Temperature ({temperature}°C) exceeded threshold ({_threshold}°C)."
                ));
            }
        }
    }

    public class AlertNotifier
    {
        public void Subscribe(TemperatureMonitor monitor)
        {
            monitor.OnThresholdExceeded += HandleAlert;
        }

        private void HandleAlert(object sender, TemperatureAlertEventArgs e)
        {
            Console.WriteLine(e.AlertMessage);
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            TemperatureMonitor monitor = new TemperatureMonitor(35.0);
            AlertNotifier notifier = new AlertNotifier();
            notifier.Subscribe(monitor);

            monitor.CheckTemperature(28.5);
            Console.WriteLine(new string('-', 35));
            monitor.CheckTemperature(41.0);
        }
    }
}