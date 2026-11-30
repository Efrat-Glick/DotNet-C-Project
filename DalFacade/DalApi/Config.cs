

namespace DalApi;

using System.Xml.Linq;

static class DalConfig
{
    //  שם ה-DAL הנבחר מתוך קובץ התצורה
    internal static string s_dalName;
    //  מילון שמכיל את שמות החבילות של ה-DAL השונים
    internal static Dictionary<string, string> s_dalPackages;
    //  אתחול סטטי של DalConfig
    static DalConfig()
    {
        DirectoryInfo? dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir != null && !File.Exists(Path.Combine(dir.FullName, "xml", "dal-config.xml")))
            dir = dir.Parent;
        if (dir == null)
            throw new DalConfigException("dal-config.xml file is not found");
        XElement dalConfig = XElement.Load(Path.Combine(dir.FullName, "xml", "dal-config.xml"));
        s_dalName =
           dalConfig.Element("dal")?.Value ?? throw new DalConfigException("<dal> element is missing");

        var packages = dalConfig.Element("dal-packages")?.Elements() ??
  throw new DalConfigException("<dal-packages> element is missing");
        s_dalPackages = packages.ToDictionary(p => "" + p.Name, p => p.Value);
    }
}
//  חריגות מותאמות אישית עבור DalConfig
[Serializable]
public class DalConfigException : Exception
{
    public DalConfigException(string msg) : base(msg) { }
    public DalConfigException(string msg, Exception ex) : base(msg, ex) { }
}
