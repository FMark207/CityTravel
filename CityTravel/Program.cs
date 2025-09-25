using System;
using System.Reflection.Metadata.Ecma335;

namespace CityTravel
{
    internal class Program
    {
        static void WriteCities(List<City> cities)
        {

            Console.WriteLine("Listin Cities:");
            for (int i = 0; i < cities.Count; i++)
            {

                    var city = cities[i];
                    Console.WriteLine($"{i + 1}. Name: {city.Name}; Population: {city.Population}; Charger: {city.Charger}; X: {city.X}; Y: {city.Y}");


            }
        }

        static void Main(string[] args)
        {
            // File Reading Section

            string filePath = "data.csv";

            List<City> cities = LoadCities(filePath);

            WriteCities(cities);

            // User Action Section

            int fuel = 100;
            City currentCity = cities[0];

            

            // Reading Function

            static List<City> LoadCities(string path)
            {
                List<City> cities = new List<City>();

                using (var reader = new StreamReader(path))
                {
                    if (!reader.EndOfStream)
                    {
                        reader.ReadLine();
                    }

                    string line;
                    while ((line = reader.ReadLine()) != null)
                    {

                        if (string.IsNullOrWhiteSpace(line)) continue;

                        var parts = line.Split(",");
                        if (parts.Length < 5) continue;

                        string name = parts[0];
                        int population = int.Parse(parts[1]);
                        bool charger = bool.Parse(parts[2]);
                        int x = int.Parse(parts[3]);
                        int y = int.Parse(parts[4]);

                        cities.Add(new City(name, population, charger, x, y));
                    }


                }

                return cities;
            }
            ;
        }
    }
}
