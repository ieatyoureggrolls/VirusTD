using Neo4j.Driver;
using System.Diagnostics;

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
            string mapPath = Path.Combine("Maps", mapName + ".csv");
            string mapLayout = File.ReadAllText(mapPath);
            IReadOnlyList<Tuple<int, int>> path = await LoadPathAsync(mapName);
            var steps = path.Select(p => $"{p.Item1}:{p.Item2}").ToList();

            await using var session = _driver.AsyncSession(conf => conf.WithDatabase(Database));
            await session.ExecuteWriteAsync(async tx =>
            {
                await tx.RunAsync(
                    """
                    MERGE (m:Map {name: $mapName})
                    SET m.mapLayout = $mapLayout
                    MERGE (p:Path {mapName: $mapName})
                    MERGE (m)-[:HAS_PATH]->(p)
                    MERGE (p)-[:HAS_SEQUENCE]->(s:Sequence)
                    SET s.steps = $steps, s.length = size($steps)
                    """,
                    new { mapName, mapLayout, steps });
            });

            Debug.WriteLine($"{mapName} saved to database ({steps.Count} path steps)");
        }


        private static List<Tuple<int, int>> ParsePath(IEnumerable<string>? steps)
        {
            var result = new List<Tuple<int, int>>();
            if (steps is null) return result;

            //Extracts ordered pair (coords of each path cell)
            foreach (var step in steps)
            {
                var parts = step.Split(':');
                result.Add(Tuple.Create(int.Parse(parts[0]), int.Parse(parts[1])));
            }
            return result;
        }
        public async Task<List<Tuple<int, int>>> LoadPathAsync(string mapName)
        {
            //gets n4j driver
            await using var session = _driver.AsyncSession(conf => conf.WithDatabase(Database));

            //Gets connecting sequence nodes with their path nodes.
            List<string>? steps = await session.ExecuteReadAsync(async tx =>
            {
                var cursor = await tx.RunAsync(
                    """
                    MATCH (:Map {name: $mapName})-[:HAS_PATH]->(:Path)-[:HAS_SEQUENCE]->(s:Sequence)
                    RETURN s.steps AS steps
                    """,
                    new { mapName });

                var record = await cursor.SingleOrDefaultAsync();
                return record?["steps"].As<List<string>>();
            });
            //Parses the map and sequence file
            return ParsePath(steps);
        }



        public async Task<List<string>> ListMapNamesAsync()
        {
            //reads map list names
            await using var session = _driver.AsyncSession(conf => conf.WithDatabase(Database));

            return await session.ExecuteReadAsync(async tx =>
            {
                var cursor = await tx.RunAsync(
                    "MATCH (m:Map) RETURN m.name AS name ORDER BY name");
                var records = await cursor.ToListAsync();
                return records.Select(r => r["name"].As<string>()).ToList();
            });
        }
    }
}
