using System.IO;
using System.Linq;

namespace XYZ;

public class SaveProgres
{
    public Dictionary<string, int> Players = new();

    public SaveProgres()
    {
        if (File.Exists("save.txt"))
        {
            var lines = File.ReadAllLines("save.txt");

            foreach (var line in lines)
            {
                var parts = line.Split(':');
                Players[parts[0]] = int.Parse(parts[1]);
            }
        }
    }
}