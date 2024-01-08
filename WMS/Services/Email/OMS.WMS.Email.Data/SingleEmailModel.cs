using BuildingBlocks.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace OMS.WMS.Email.Data
{
    public class SingleEmailModel
    {
        public string ToRecipient { get; set; }       
        public string FromEmail { get; set; }
        public string Body { get; set; }
        public string Subject { get; set; }
        public string[] Attachments { get; set; }
        public string Template { get; set; }      
        public PersonDto? Person { get; set; }        
    }
}
