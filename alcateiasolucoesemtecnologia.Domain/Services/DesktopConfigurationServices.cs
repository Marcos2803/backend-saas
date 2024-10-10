using Microsoft.AspNetCore.Http;

namespace alcateiasolucoesemtecnologia.Domain.Services
{
    public class PcSettings
    {
        public string? ComputerName { get; set; }
        public string? UserName { get; set; }
        public string? OSVersion { get; set; }
        public bool Is64BitOperatingSystem { get; set; }
        public string? ProcessorCount { get; set; }
        public string? BiosVersion { get; set; }
        public string? BiosManufacturer { get; set; }
        public string? BiosSerialNumber { get; set; }
        public string? TotalDiskSpace { get; set; }
        public string? FreeDiskSpace { get; set; }
        public string? Browser { get; set; }
    }
    public static class DesktopConfigurationServices
    {
        public static PcSettings GetPcSetting(HttpContext httpContext)
        {
            var settings = new PcSettings { 
                ComputerName = Environment.MachineName,
                UserName = Environment.UserName,
                OSVersion = Environment.OSVersion.ToString(),
                Is64BitOperatingSystem = Environment.Is64BitOperatingSystem,
                ProcessorCount = Environment.ProcessorCount.ToString(),
                Browser = httpContext.Request.Headers["User-Agent"].ToString(),
                
            };

            return settings;
        }
    }
}
