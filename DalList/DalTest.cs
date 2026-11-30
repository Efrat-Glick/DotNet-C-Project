using DalFacade.DalApi;
using System.Reflection;
using Tools;

namespace Dal;
//מימוש ממשק ITest עבור ניהול אובייקטי Test
internal class DalTest : ITest
{
    //  יצירת אובייקט Test חדש
    public int Create(Test item)
    {
        string projectName = MethodBase.GetCurrentMethod()!.DeclaringType!.FullName!;
        string funcName = MethodBase.GetCurrentMethod()!.Name;

        LogManager.WriteToLog(projectName, funcName, "Starting Create Test");

        if (DataSource.Tests.Any(t => t.Id == item.Id))
            throw new DO.DalAlreadyExistsException($"Test with ID {item.Id} already exists");

        DataSource.Tests.Add(item);

        LogManager.WriteToLog(projectName, funcName, $"Finished Create Test with ID: {item.Id}");
        return item.Id;
    }

    //  קריאה של אובייקט Test לפי מזהה
    public Test? Read(int id)
    {
        string projectName = MethodBase.GetCurrentMethod()!.DeclaringType!.FullName!;
        string funcName = MethodBase.GetCurrentMethod()!.Name;

        LogManager.WriteToLog(projectName, funcName, $"Starting Read Test for ID: {id}");

        Test? test = DataSource.Tests.FirstOrDefault(t => t.Id == id);

        LogManager.WriteToLog(projectName, funcName, $"Finished Read Test for ID: {id}");
        return test;
    }
    //  קריאה של אובייקט Test לפי תנאי מסנן
    public Test? Read(Func<Test, bool> filter)
    {
        return DataSource.Tests.FirstOrDefault(filter);
    }
    //  קריאה של כל האובייקטים מסוג Test, עם אפשרות לסנן
    public List<Test?> ReadAll(Func<Test, bool>? filter = null)
    {
        string projectName = MethodBase.GetCurrentMethod()!.DeclaringType!.FullName!;
        string funcName = MethodBase.GetCurrentMethod()!.Name;

        LogManager.WriteToLog(projectName, funcName, "Starting ReadAll Tests");

        List<Test?> tests = filter == null
                ? DataSource.Tests.Select(item => item).ToList()
                : DataSource.Tests.Where(filter).ToList();

        LogManager.WriteToLog(projectName, funcName, "Finished ReadAll Tests");
        return tests;
    }
    //  עדכון אובייקט Test קיים
    public void Update(Test item)
    {
        string projectName = MethodBase.GetCurrentMethod()!.DeclaringType!.FullName!;
        string funcName = MethodBase.GetCurrentMethod()!.Name;

        LogManager.WriteToLog(projectName, funcName, $"Starting Update Test with ID: {item.Id}");

        var existing = Read(item.Id);
        if (existing == null) throw new DO.DalDoesNotExistException($"Test with ID {item.Id} does not exist");
        DataSource.Tests.Remove(existing);
        DataSource.Tests.Add(item);

        LogManager.WriteToLog(projectName, funcName, $"Finished Update Test with ID: {item.Id}");
    }
    //  מחיקה של אובייקט Test לפי מזהה
    public void Delete(int id)
    {
        string projectName = MethodBase.GetCurrentMethod()!.DeclaringType!.FullName!;
        string funcName = MethodBase.GetCurrentMethod()!.Name;

        LogManager.WriteToLog(projectName, funcName, $"Starting Delete Test with ID: {id}");

        var existing = Read(id);
        if (existing == null) throw new DO.DalDoesNotExistException($"Test with ID {id} does not exist");
        DataSource.Tests.Remove(existing);

        LogManager.WriteToLog(projectName, funcName, $"Finished Delete Test with ID: {id}");
    }
}