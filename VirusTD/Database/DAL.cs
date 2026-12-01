using Neo4j.Driver;

namespace VirusTD.Database
{
    public class Dal
    {
        private readonly IDriver _driver;
        private const string Database = "neo4j";

        public Dal(IDriver driver)
        {
            _driver = driver;
        }

        // ... same methods, no interface
    }
}
