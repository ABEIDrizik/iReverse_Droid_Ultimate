using System.Threading.Tasks;

namespace SprdTools
{
    /// <summary>
    /// Represents a Spreadtrum (SPRD) device.
    /// </summary>
    public class SprdDevice
    {
        /// <summary>
        /// Simulates reading device information from a SPRD device in flash mode.
        /// </summary>
        /// <returns>A string containing the simulated device information.</returns>
        public async Task<string> ReadDeviceInfo()
        {
            // Simulate a long-running task of reading device info
            await Task.Delay(2000);

            // Simulate the device info
            return "SPRD Device Info:\n" +
                   "Manufacturer: Spreadtrum\n" +
                   "Model: SP9832E\n" +
                   "Android Version: 8.1.0\n" +
                   "Build Number: SP1A.190811.020";
        }
    }
}
