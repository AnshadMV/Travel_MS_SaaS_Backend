using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuthService.Infrastructure.Service
{
    public class OAuthSettings
    {
        public GoogleOAuthSettings Google { get; set; } = default!;
    }

    public class GoogleOAuthSettings
    {
        public string ClientId { get; set; } = default!;
        public string ClientSecret { get; set; } = default!;
        public string RedirectUri { get; set; } = default!;
    }
}
