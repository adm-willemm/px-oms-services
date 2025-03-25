using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BuildingBlocks.Infrastructure.Extensions
{
    public interface IApiKeyValidator
    {
        bool Validate(string apiKey);
    }
}
