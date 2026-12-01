using Neo4j.Driver;
using System.Diagnostics;
using static System.Collections.Specialized.BitVector32;

namespace VirusTD.Database
{
    public class Dal
    {
        private readonly IDriver _driver;
        private const string Database = "c56b2214";

        public Dal(IDriver driver)
        {
            _driver = driver;
        }

        public async Task saveMapAsync(string mapName)
        {
            string mapPath = Path.Combine("Maps", mapName + ".csv"); // Construct the full path to the map file

            await using var session = _driver.AsyncSession(conf => conf.WithDatabase(Database));
            string mapLayout = File.ReadAllText(mapPath); // Read the map layout from the file
            await session.ExecuteWriteAsync(async tx =>
            {
                await tx.RunAsync(
                    """
                    CREATE (m:Map {name: $mapName, path: $mapPath, mapLayout: $mapLayout})
                    RETURN m
                    """,
                    new { mapName, mapPath, mapLayout });
            });
            Debug.WriteLine(mapName + "uploaded to database");
        }

        
        


    }
}
