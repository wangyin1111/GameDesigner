using Net.Share;

namespace DistributedExample
{
    public class GlobalConfig
    {
        public readonly static RequestTimeout RequestTimeoutMilliseconds = new(1000 * 60);

        public const string GatewayService = "GatewayService";
        public const string LoginService = "LoginService";
        public const string DBService = "DBService";
    }
}