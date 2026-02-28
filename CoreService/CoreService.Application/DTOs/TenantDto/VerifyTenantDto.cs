using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreService.Application.DTOs.TenantDto
{
    public class VerifyTenantDto
    {

        [DefaultValue("agency@gmail.com")]
        public string Email { get; set; } = default!;
        [DefaultValue("9400300166")]

        public string? PhoneNumber { get; set; }
        [DefaultValue("https://api.demo.com/contact")]

        public string? DocumentUrl { get; set; }
        [DefaultValue("licence")]

        public string? DocumentType { get; set; }

        public DateTime? DocumentExpiry { get; set; }
        [DefaultValue("Signature")]

        public string? VerificationText { get; set; }
        [System.Text.Json.Serialization.JsonIgnore]

        public byte VerificationLevel { get; set; }
    }

}
