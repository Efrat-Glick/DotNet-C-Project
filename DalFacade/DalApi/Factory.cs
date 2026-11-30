namespace DalApi;

using DalFacade.DalApi;
using System.Reflection;
using static DalApi.DalConfig;


public static class Factory
{
    //  קבלת מופע של IDal בהתאם להגדרות בקובץ התצורה
    public static IDal Get
    {
        get
        {
            //  קבלת שם ה-DAL הנבחר מתוך קובץ התצורה
            string dalType = s_dalName ?? throw new DalConfigException($"DAL name is not extracted from the configuration");

            //  קבלת שם החבילה של ה-DAL הנבחר מתוך מילון החבילות
            string dal = s_dalPackages[dalType] ?? throw new DalConfigException($"Package for {dalType} is not found in packages list in dal-config.xml");

            //  טעינת החבילה של ה-DAL הנבחר
            try { Assembly.Load(dal ?? throw new DalConfigException($"Package {dal} is null")); }
            catch (Exception ex) { throw new DalConfigException($"Failed to load {dal}.dll package", ex); }

            //  קבלת סוג המחלקה של ה-DAL הנבחר מתוך החבילה
            Type type = Type.GetType($"Dal.{dal}, {dal}") ??
                throw new DalConfigException($"Class Dal.{dal} was not found in {dal}.dll");

            //  קבלת מופע של IDal מתוך המחלקה של ה-DAL הנבחר
            return type.GetProperty("Instance", BindingFlags.Public | BindingFlags.Static)?.GetValue(null) as IDal ??
                throw new DalConfigException($"Class {dal} is not a singleton or wrong property name for Instance");
        }
    }
}

