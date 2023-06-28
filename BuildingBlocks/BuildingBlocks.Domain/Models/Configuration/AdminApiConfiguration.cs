using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BuildingBlocks.Domain.Models.Configuration
{
    public class AdminConfiguration
    {
        public bool RequireHttpsMetadata { get; set; }
        public bool UseCors { get; set; } = false;
        public bool CorsAllowAnyOrigin { get; set; } = true;
        public string[] CorsAllowOrigins { get; set; } = new string[] { };
    }
}
