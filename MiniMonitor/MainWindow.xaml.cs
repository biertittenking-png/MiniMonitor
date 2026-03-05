using LibreHardwareMonitor.Hardware;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Threading;

namespace MiniMonitor
{
    public partial class MainWindow : Window
    {

        Computer computer = new Computer()
        {
            IsCpuEnabled = true,
            IsGpuEnabled = true,
            IsMemoryEnabled = true
        };

        DispatcherTimer timer = new DispatcherTimer();

        public MainWindow()
        {
            InitializeComponent();

            computer.Open();

            timer.Interval = TimeSpan.FromSeconds(1);
            timer.Tick += UpdateStats;
            timer.Start();
        }

        private void UpdateStats(object sender, EventArgs e)
        {
            foreach (var hardware in computer.Hardware)
            {
                hardware.Update();

                if (hardware.HardwareType == HardwareType.Cpu)
                {
                    var temp = hardware.Sensors
                        .FirstOrDefault(s => s.SensorType == SensorType.Temperature);

                    if (temp != null)
                        cpuTemp.Text = $"CPU: {temp.Value:F0} °C";
                }

                if (hardware.HardwareType == HardwareType.GpuNvidia ||
                    hardware.HardwareType == HardwareType.GpuAmd)
                {
                    var temp = hardware.Sensors
                        .FirstOrDefault(s => s.SensorType == SensorType.Temperature);

                    if (temp != null)
                        gpuTemp.Text = $"GPU: {temp.Value:F0} °C";
                }

                if (hardware.HardwareType == HardwareType.Memory)
                {
                    var used = hardware.Sensors
                        .FirstOrDefault(s => s.Name.Contains("Used"));

                    if (used != null)
                        ramUsage.Text = $"RAM: {used.Value:F1} GB";
                }
            }
        }
    }
}