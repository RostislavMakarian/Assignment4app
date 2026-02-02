using System;
using System.Collections.Generic;
using System.IO;

namespace CarMaintenance
{
    internal class MaintenanceEntry
    {
        private const char FIELD_DELIMITER = '|';
        private const string FILE_NAME = "Maintenance.txt";

        private static Dictionary<int, MaintenanceEntry> all = new Dictionary<int, MaintenanceEntry>();
        private static int maxId = 0;

        public int ID { get; private set; }
        public DateTime Date { get; set; }
        public int Kilometers { get; set; }
        public string Activity { get; set; }
        public string Materials { get; set; }
        public string Company { get; set; }
        public string CompanyPhone { get; set; }
        public string CompanyEmail { get; set; }
        public int NextVisitKm { get; set; }
        public string Comments { get; set; }

        public MaintenanceEntry(DateTime date, int km, string activity, string materials,
                                 string company, string phone, string email, int nextVisit, string comments)
        {
            ID = ++maxId;
            Date = date;
            Kilometers = km;
            Activity = activity;
            Materials = materials;
            Company = company;
            CompanyPhone = phone;
            CompanyEmail = email;
            NextVisitKm = nextVisit;
            Comments = comments;

            all.Add(ID, this);
        }

        private MaintenanceEntry(string line)
        {
            string[] data = line.Split(FIELD_DELIMITER);
            ID = int.Parse(data[0]);
            if (maxId < ID) maxId = ID;

            Date = DateTime.Parse(data[1]);
            Kilometers = int.Parse(data[2]);
            Activity = data[3];
            Materials = data[4].Replace("\\n", "\n");
            Company = data[5];
            CompanyPhone = data[6];
            CompanyEmail = data[7];
            NextVisitKm = int.Parse(data[8]);
            Comments = data[9].Replace("\\n", "\n");

            all.Add(ID, this);
        }

        private string ConstructStringToSave()
        {
            string materialsEscaped = Materials.Replace("\n", "\\n");
            string commentsEscaped = Comments.Replace("\n", "\\n");

            return $"{ID}{FIELD_DELIMITER}{Date}{FIELD_DELIMITER}{Kilometers}{FIELD_DELIMITER}{Activity}{FIELD_DELIMITER}" +
                   $"{materialsEscaped}{FIELD_DELIMITER}{Company}{FIELD_DELIMITER}{CompanyPhone}{FIELD_DELIMITER}{CompanyEmail}{FIELD_DELIMITER}" +
                   $"{NextVisitKm}{FIELD_DELIMITER}{commentsEscaped}";
        }

        public static List<MaintenanceEntry> GetAllEntries() => new List<MaintenanceEntry>(all.Values);

        public static MaintenanceEntry GetByID(int id) => all.ContainsKey(id) ? all[id] : null;

        public static void RemoveByID(int id)
        {
            if (all.ContainsKey(id)) all.Remove(id);
        }

        public static void SaveAll()
        {
            using (StreamWriter writer = new StreamWriter(FILE_NAME))
            {
                foreach (var entry in all.Values)
                {
                    writer.WriteLine(entry.ConstructStringToSave());
                }
            }
        }

        public static void Load()
        {
            if (!File.Exists(FILE_NAME)) return;
            string[] lines = File.ReadAllLines(FILE_NAME);
            foreach (var line in lines)
            {
                if (!string.IsNullOrWhiteSpace(line))
                    new MaintenanceEntry(line);
            }
        }

        public static List<MaintenanceEntry> FilterByActivity(string activity)
        {
            List<MaintenanceEntry> result = new List<MaintenanceEntry>();
            foreach (var entry in all.Values)
            {
                if (entry.Activity.Equals(activity, StringComparison.OrdinalIgnoreCase))
                    result.Add(entry);
            }
            return result;
        }
    }
}

