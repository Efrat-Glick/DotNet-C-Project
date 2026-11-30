using DalFacade.DalApi;
using DO;
using System.Reflection;
using Tools;

namespace Dal;

internal class DalStudent : IStudent
{

    public int Create(Student item)
    {
        //  שורה 1: מקבל שמות אוטומטיים עבור logging
        string projectName = MethodBase.GetCurrentMethod()!.DeclaringType!.FullName!;
        string funcName = MethodBase.GetCurrentMethod()!.Name;

        // שורה 2: רשום התחלה
        LogManager.WriteToLog(projectName, funcName, "Starting Create Student");

        //   שורה 3: בדוק duplicate ID
        if (DataSource.Students.Any(s => s.Id == item.Id))
            throw new DO.DalAlreadyExistsException($"Student with ID {item.Id} already exists");

        //  שורה 4: הוסף לאחסון
        DataSource.Students.Add(item);

        //   שורה 5: רשום סיום
        LogManager.WriteToLog(projectName, funcName, $"Finished Create Student with ID: {item.Id}");

        //   שורה 6: החזר ID
        return item.Id;
    }


    public Student? Read(int id)
    {
        string projectName = MethodBase.GetCurrentMethod()!.DeclaringType!.FullName!;
        string funcName = MethodBase.GetCurrentMethod()!.Name;

        LogManager.WriteToLog(projectName, funcName, $"Starting Read Student for ID: {id}");

        Student? student = DataSource.Students.FirstOrDefault(s => s.Id == id);

        LogManager.WriteToLog(projectName, funcName, $"Finished Read Student for ID: {id}");

        return student;
    }
    public Student? Read(Func<Student, bool> filter)
    {
        // מחפש את הראשון שמקיים את התנאי
        return DataSource.Students.FirstOrDefault(filter);
    }

    public List<Student?> ReadAll(Func<Student, bool>? filter = null)
    {
        string projectName = MethodBase.GetCurrentMethod()!.DeclaringType!.FullName!;
        string funcName = MethodBase.GetCurrentMethod()!.Name;

        LogManager.WriteToLog(projectName, funcName, "Starting ReadAll Students");

        List<Student?> students = filter == null
                ? DataSource.Students.Select(item => item).ToList()      // לא סינון - החזר הכל
                : DataSource.Students.Where(filter).ToList();             // סינון - החזר מתאימים

        LogManager.WriteToLog(projectName, funcName, "Finished ReadAll Students");

        return students;
    }

    public void Update(Student item)
    {
        string projectName = MethodBase.GetCurrentMethod()!.DeclaringType!.FullName!;
        string funcName = MethodBase.GetCurrentMethod()!.Name;

        LogManager.WriteToLog(projectName, funcName, $"Starting Update Student with ID: {item.Id}");

        var existing = Read(item.Id);

        if (existing == null)
            throw new DO.DalDoesNotExistException($"Student with ID {item.Id} does not exist");

        DataSource.Students.Remove(existing);

        DataSource.Students.Add(item);

        LogManager.WriteToLog(projectName, funcName, $"Finished Update Student with ID: {item.Id}");
    }

    // ========================================
    // 🗑️ DELETE - מחיקת סטודנט
    // ========================================

    /// <summary>
    /// מוחק סטודנט לפי ID
    /// 
    /// תהליך:
    /// 1. חפש את הסטודנט
    /// 2. אם לא מצא → זרוק Exception
    /// 3. הסר מרשימה
    /// 4. רשום בלוג
    /// 
    /// אזהרה:
    /// הוא צמיתות! אין Recovery!
    /// וידוא לפני מחיקה
    /// 
    /// דוגמה:
    /// try {
    ///     dal.Student.Delete(123);
    /// } catch (DalDoesNotExistException) {
    ///     Console.WriteLine("סטודנט לא קיים");
    /// }
    /// </summary>
    public void Delete(int id)
    {
        // 📍 קבל שמות אוטומטיים
        string projectName = MethodBase.GetCurrentMethod()!.DeclaringType!.FullName!;
        string funcName = MethodBase.GetCurrentMethod()!.Name;

        // 📍 רשום התחלה
        LogManager.WriteToLog(projectName, funcName, $"Starting Delete Student with ID: {id}");

        // 📍 מצא את הסטודנט
        var existing = Read(id);

        // 📍 אם לא קיים - זרוק Exception
        if (existing == null)
            throw new DO.DalDoesNotExistException($"Student with ID {id} does not exist");

        // 📍 הסר מרשימה
        DataSource.Students.Remove(existing);

        // 📍 רשום סיום
        LogManager.WriteToLog(projectName, funcName, $"Finished Delete Student with ID: {id}");
    }
}