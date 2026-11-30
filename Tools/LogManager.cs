namespace Tools
{
    //  מנהל לוגים
    public static class LogManager
    {
        //  שם תיקיית הלוגים הבסיסית
        private const string BASE_LOG_DIR = "Log";
        private static string GetCurrentMonthDirectory()
        {
            DateTime now = DateTime.Now;
            //  יוצר שם תיקייה חודשית בפורמט "MM-yyyy"
            string monthFolder = $"{now.Month:D2}-{now.Year}";
            //  מחזיר נתיב מלא: "[BaseDir]/Log/MM-yyyy"
            return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, BASE_LOG_DIR, monthFolder);
        }


        private static string GetCurrentDayFilePath()
        {

            DateTime now = DateTime.Now;

            string fileName = $"{now.Day:D2}-{now.Month:D2}-{now.Year}.log";

            string directoryPath = GetCurrentMonthDirectory();

            //  חבר לנתיב מלא
            return Path.Combine(directoryPath, fileName);
        }

        public static void WriteToLog(string projectName, string funcName, string message)
        {

            string directoryPath = GetCurrentMonthDirectory();
            string filePath = GetCurrentDayFilePath();

            //  וידוא שהתיקייה קיימת
            if (!Directory.Exists(directoryPath))
            {
                Directory.CreateDirectory(directoryPath);
            }

            // יוצר שורת לוג בפורמט: "תאריך ושעה | שם פרויקט.שם פונקציה: הודעה"
            string logEntry = $"{DateTime.Now}\t{projectName}.{funcName}:\t{message}\n";

            //  כותב לקובץ (AppendAllText יוצר אם לא קיים)
            File.AppendAllText(filePath, logEntry);
        }


        public static void CleanOldLogs()
        {

            //  קובע את הנתיב הבסיסי של תיקיית הלוגים
            string baseDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, BASE_LOG_DIR);

            // בודק אם קיים
            if (!Directory.Exists(baseDir))
            {
                return;  // אין תיקייה = אין מה לנקות
            }

            //  קובע תאריך סף (היום פחות חודשיים)
            DateTime thresholdDate = DateTime.Now.AddMonths(-2);
            //  מקבל את כל התיקיות בתיקיית הלוגים
            string[] directories = Directory.GetDirectories(baseDir);

            foreach (string dir in directories)
            {
                //מקבל את שם התיקייה בלבד (ללא הנתיב המלא)
                string dirName = new DirectoryInfo(dir).Name;

                //  מפרק את שם התיקייה לחודש ושנה
                string[] parts = dirName.Split('-');

                //  בודק אם ישנם שני חלקים (חודש ושנה) ואם הם מספרים תקינים
                if (parts.Length == 2 &&
                    int.TryParse(parts[0], out int month) &&
                    int.TryParse(parts[1], out int year))
                {
                    //  יוצר תאריך מהחודש והשנה של התיקייה
                    DateTime dirDate = new DateTime(year, month, 1);

                    //  אם התאריך של התיקייה ישן יותר מתאריך הסף, מוחק את התיקייה עם כל תוכנה
                    if (dirDate < new DateTime(thresholdDate.Year, thresholdDate.Month, 1))
                    {
                        //  מחיקת התיקייה הישנה
                        Directory.Delete(dir, true);
                    }
                }
            }
        }
    }
}