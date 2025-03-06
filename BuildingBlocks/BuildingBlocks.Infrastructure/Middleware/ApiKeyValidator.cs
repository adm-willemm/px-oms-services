using BuildingBlocks.Infrastructure.Extensions;
using Castle.Core.Configuration;
using Castle.Core.Logging;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using ZstdSharp.Unsafe;

namespace BuildingBlocks.Infrastructure.Middleware
{
    public class ApiKeyValidator : IApiKeyValidator
    {
        private readonly Microsoft.Extensions.Configuration.IConfiguration _configuration;
        private readonly ILogger _logger;

        public ApiKeyValidator(Microsoft.Extensions.Configuration.IConfiguration configuration, ILogger logger)
        {
            _configuration = configuration;
            _logger = logger;
        }

        public bool Validate(string apiKey)
        {
            try
            {
                var year = Convert.ToInt32(apiKey.Substring(0, 4));
                var month = Convert.ToInt32(apiKey.Substring(4, 2));
                var day = Convert.ToInt32(apiKey.Substring(6, 2));
                var hour = Convert.ToInt32(apiKey.Substring(8, 2));
                var min = Convert.ToInt32(apiKey.Substring(10, 2));


                DateTime validDate = new DateTime(year, month, day, hour, min, 0);
                var clientKey = _configuration.GetSection("API").GetValue<string>("winsApiKey");
                var clientSecret = _configuration.GetSection("API").GetValue<string>("winsSecret");
                var apiKeyExpirationDuration = _configuration.GetSection("API").GetValue<int>("expirationDuration");

                if (DateTime.UtcNow > validDate.AddMinutes(apiKeyExpirationDuration))
                    return false;

                var correlation = apiKey.Split("|")[0];
                var passphrase = apiKey.Split("|")[1];

                var hash = new HMACSHA256(Encoding.ASCII.GetBytes(correlation + clientSecret)); //Secret;
                var passHash = hash.ComputeHash(Encoding.ASCII.GetBytes(clientKey.ToString())); //Key
                var comparerPhrase = Convert.ToBase64String(passHash);

                if (passphrase != comparerPhrase)
                    return false;

                return true;
            }
            catch(Exception e)
            {
                _logger.Error(e.Message, e);
                return false;
            }
        }        
    }
}
