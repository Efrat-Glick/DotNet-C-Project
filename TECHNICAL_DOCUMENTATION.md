# 🏗️ תיעוד ארכיטקטורה טכני

## סקירת שכבות (Layered Architecture)

```
┌─────────────────────────────┐
│   DalTest (Presentation)    │  תוכנה / ממשק משתמש
│   - Program.cs              │  - תפריט אינטראקטיבי
│   - Initialization.cs       │  - קלט/פלט
└──────────────┬──────────────┘
			   │
┌──────────────▼──────────────┐
│   DalFacade (Facade)        │  ממשקים ו-API
│   - IDal                    │  - חוזים (Contracts)
│   - ICrud<T>               │  - Data Objects
│   - Factory                 │  - Configuration
└──────────────┬──────────────┘
			   │
┌──────────────▼──────────────┐
│   DalList (Implementation)  │  יישום ה-DAL
│   - DalStudent, Test...    │  - CRUD Logic
│   - DataSource             │  - In-Memory Storage
└──────────────┬──────────────┘
			   │
┌──────────────▼──────────────┐
│   Tools (Utilities)         │  כלים עזר
│   - LogManager              │  - Logging
└─────────────────────────────┘
```

---

## 🔌 ממשקים (Interfaces)

### ICrud<T> - ממשק כללי לכל סוגי הנתונים

```csharp
namespace DalFacade.DalApi;

public interface ICrud<T>
{
	// 1. יצירה - הוספת אובייקט חדש
	// צריך להחזיר את ה-ID שהוקצה (עבור auto-increment)
	int Create(T item);

	// 2. קריאה - קבלת אובייקט לפי ID
	// מחזיר null אם לא קיים
	T? Read(int id);

	// 3. קריאה מותנית - חיפוש עם תנאי
	// דוגמה: Read(s => s.Name == "David")
	// מחזיר רק את הראשון שנמצא
	T? Read(Func<T, bool> filter);

	// 4. קריאת הכל - החזר רשימה של כל האובייקטים
	// ניתן להוסיף filter אופציונלי
	List<T?> ReadAll(Func<T, bool>? filter = null);

	// 5. עדכון - שינוי אובייקט קיים
	// משנה את האובייקט עם אותו ID
	void Update(T item);

	// 6. מחיקה - הסרת אובייקט לפי ID
	void Delete(int id);
}
```

### IDal - הממשק הראשי

```csharp
namespace DalFacade.DalApi;

/// <summary>
/// הממשק הראשי - נקודת הכניסה היחידה לכל פעולות הנתונים
/// משתמשים ב-Factory כדי לקבל מופע של IDal
/// </summary>
public interface IDal
{
	// תת-ממשקים לכל סוג נתונים
	IStudent Student { get; }        // ניהול תלמידים
	ITest Test { get; }              // ניהול בחינות
	IQuestion Question { get; }      // ניהול שאלות
	IAnswer Answer { get; }          // ניהול תשובות
	IStudentQuestion StudentQuestion { get; }  // ניהול קשרים
}
```

---

## 🎁 Data Objects (DO) - מבנה מפורט

### Student.cs - סטודנט

```csharp
namespace DO;

/// <summary>
/// מייצג תלמיד בזמן בחינה
/// משתמש ב-Record כדי להיות Immutable (לא ניתן לשינוי)
/// </summary>
public record Student(
	int Id,              // תעודת זהות - המזהה הראשי הייחודי
	string Name,         // שם התלמיד
	int TestId,          // מזהה הבחינה שבה משתתף
	int Grade,           // הציון שקיבל בבחינה
	string Email         // ✨ מזהה נוסף! דוא"ל לשימוש בחיפושים
)
{
	// בנאי ללא פרמטרים - משמש כברירת מחדל
	public Student() : this(0, string.Empty, 0, 0, string.Empty) { }
}
```

**שימוש:**
```csharp
// יצירת סטודנט חדש
var student = new Student(123456789, "David", 1000, 95, "david@email.com");

// גישה לשדות (Read-Only)
Console.WriteLine(student.Name);    // David
Console.WriteLine(student.Email);   // david@email.com
```

### Test.cs - בחינה

```csharp
namespace DO;

/// <summary>
/// מייצג בחינה במערכת
/// </summary>
public record Test(
	int Id,                  // מזהה בחינה (auto-increment מ-1000)
	Subject Subject,         // תחום הבחינה (Math/English/History)
	DateTime CreatedAt,      // תאריך יצירת הבחינה
	int QuestionCount        // כמה שאלות בבחינה
)
{
	public Test() : this(0, Subject.Math, DateTime.Now, 0) { }
}
```

### Question.cs - שאלה

```csharp
namespace DO;

/// <summary>
/// מייצג שאלה בבחינה
/// </summary>
public record Question(
	int Id,              // מזהה שאלה (auto-increment)
	Subject Subject,     // תחום השאלה
	string Text,         // טקסט השאלה
	int Param4           // פרמטר נוסף (תלוי בשימוש)
)
{
	public Question() : this(0, Subject.Math, string.Empty, 0) { }
}
```

### Answer.cs - תשובה

```csharp
namespace DO;

/// <summary>
/// מייצג תשובה אפשרית לשאלה
/// </summary>
public record Answer(
	int Id,              // מזהה תשובה (auto-increment)
	int QuestionId,      // מזהה השאלה שלה
	string Text,         // טקסט התשובה
	bool IsCorrect       // האם זו התשובה הנכונה
)
{
	public Answer() : this(0, 0, string.Empty, false) { }
}
```

### StudentQuestion.cs - קשר סטודנט-שאלה

```csharp
namespace DO;

/// <summary>
/// מעקב אחרי בחירות סטודנט בבחינה
/// מייצג שאלה מסוימת שתלמיד מסוים נשאל בה
/// </summary>
public record StudentQuestion(
	int Id,                  // מזהה רשומה (auto-increment)
	int StudentId,           // מזהה התלמיד
	int TestId,              // מזהה הבחינה
	int QuestionId,          // מזהה השאלה
	int SelectedAnswerId     // ID התשובה שבחר התלמיד
)
{
	public StudentQuestion() : this(0, 0, 0, 0, 0) { }
}
```

### Enums.cs - ערכים קבועים

```csharp
namespace Do;

/// <summary>
/// תחומי בחינה אפשריים במערכת
/// </summary>
public enum Subject
{
	Math = 0,       // מתמטיקה
	English = 1,    // אנגלית
	History = 2     // היסטוריה
}
```

---

## 🚨 ניהול שגיאות (Exceptions)

### Exceptions.cs - שגיאות מתוכננות

```csharp
namespace DO;

/// <summary>
/// זורק כאשר מחפשים אובייקט שלא קיים בבסיס הנתונים
/// 
/// דוגמה:
/// Student? student = dal.Student.Read(999);  // ID שלא קיים
/// // → DalDoesNotExistException: Student with ID 999 does not exist
/// </summary>
[Serializable]
public class DalDoesNotExistException : Exception
{
	public DalDoesNotExistException(string message) : base(message) { }
}

/// <summary>
/// זורק כאשר מנסים ליצור אובייקט עם ID שכבר קיים
/// 
/// דוגמה:
/// dal.Student.Create(student1);  // Student with ID 123
/// dal.Student.Create(student2);  // גם עם ID 123
/// // → DalAlreadyExistsException: Student with ID 123 already exists
/// </summary>
[Serializable]
public class DalAlreadyExistsException : Exception
{
	public DalAlreadyExistsException(string message) : base(message) { }
}
```

---

## 📋 יישום ה-DAL (DalList)

### DalList.cs - Singleton Pattern

```csharp
namespace Dal;

/// <summary>
/// יישום ה-DAL באמצעות רשימות בזיכרון
/// משתמש ב-Singleton Pattern - יש רק מופע אחד בכל הפרויקט
/// </summary>
internal sealed class DalList : IDal
{
	// Singleton Implementation
	private DalList() { }  // בנאי פרטי
	private static readonly DalList instance = new DalList();
	public static DalList Instance { get { return instance; } }

	// Lazy Initialization של ממשקי CRUD
	public IStudent Student => new DalStudent();
	public IQuestion Question => new DalQuestion();
	public ITest Test => new DalTest();
	public IAnswer Answer => new DalAnswer();
	public IStudentQuestion StudentQuestion => new DalStudentQuestion();
}
```

**למה Singleton?**
- יש רק מופע אחד של ה-DAL בזיכרון
- מבטיח גישה מרכזית לכל הנתונים
- קל לעקוב אחרי המצב הגלובלי

### DataSource.cs - אחסון הנתונים

```csharp
namespace Dal;

/// <summary>
/// מאגר הנתונים בזיכרון של כל המערכת
/// משתמש ב-Static Lists כדי לאחסן את כל הנתונים
/// </summary>
internal static class DataSource
{
	// רשימות אחסון ראשיות
	internal static List<Test?> Tests { get; set; } = [];
	internal static List<Question?> Questions { get; set; } = [];
	internal static List<Answer?> Answers { get; set; } = [];
	internal static List<Student?> Students { get; set; } = [];
	internal static List<StudentQuestion?> StudentQuestions { get; set; } = [];

	// Auto-increment counters
	internal static class Config
	{
		// Test ID: יתחיל מ-1000 ויעלה (1000, 1001, 1002...)
		internal const int s_startTestId = 1000;
		private static int s_nextTestId = s_startTestId;
		internal static int NextTestId { get => s_nextTestId++; }

		// Question ID: יתחיל מ-1 ויעלה (1, 2, 3...)
		internal const int s_startQuestionId = 1;
		private static int s_nextQuestionId = s_startQuestionId;
		internal static int NextQuestionId { get => s_nextQuestionId++; }

		// StudentQuestion ID: יתחיל מ-1 ויעלה
		internal const int s_startStudentQuestionId = 1;
		private static int s_nextStudentQuestionId = s_startStudentQuestionId;
		internal static int NextStudentQuestionId { get => s_nextStudentQuestionId++; }
	}
}
```

**הערה חשובה:**
- Student ID מגיע מתעודת הזהות - לא auto-increment!
- Test/Question/StudentQuestion מקבלים ID אוטומטי

### דוגמה: DalStudent.cs

```csharp
namespace Dal;

/// <summary>
/// יישום CRUD פעולות לסטודנטים
/// </summary>
internal class DalStudent : IStudent
{
	// Create - הוסף סטודנט חדש
	public int Create(Student item)
	{
		// 1. בדיקה שה-ID לא קיים
		if (DataSource.Students.Any(s => s.Id == item.Id))
			throw new DalAlreadyExistsException($"Student with ID {item.Id} already exists");

		// 2. הוסף לרשימה
		DataSource.Students.Add(item);

		// 3. לוג (רישום בקובץ לוג)
		LogManager.WriteToLog("Dal.DalStudent", "Create", $"Created student {item.Id}");

		// 4. החזר את ה-ID
		return item.Id;
	}

	// Read - קרא סטודנט לפי ID
	public Student? Read(int id)
	{
		return DataSource.Students.FirstOrDefault(s => s.Id == id);
	}

	// Read with Filter - חיפוש עם תנאי
	public Student? Read(Func<Student, bool> filter)
	{
		return DataSource.Students.FirstOrDefault(filter);
	}

	// ReadAll - קרא הכל עם אפשרות לסינון
	public List<Student?> ReadAll(Func<Student, bool>? filter = null)
	{
		return filter == null
			? DataSource.Students.ToList()
			: DataSource.Students.Where(filter).ToList();
	}

	// Update - עדכן סטודנט
	public void Update(Student item)
	{
		// 1. מצא את הסטודנט הישן
		var existing = Read(item.Id);
		if (existing == null)
			throw new DalDoesNotExistException($"Student with ID {item.Id} does not exist");

		// 2. הסר את הישן
		DataSource.Students.Remove(existing);

		// 3. הוסף את החדש
		DataSource.Students.Add(item);

		// 4. לוג
		LogManager.WriteToLog("Dal.DalStudent", "Update", $"Updated student {item.Id}");
	}

	// Delete - מחק סטודנט
	public void Delete(int id)
	{
		var existing = Read(id);
		if (existing == null)
			throw new DalDoesNotExistException($"Student with ID {id} does not exist");

		DataSource.Students.Remove(existing);

		LogManager.WriteToLog("Dal.DalStudent", "Delete", $"Deleted student {id}");
	}
}
```

---

## 🔧 Configuration & Factory

### DalConfig.cs - קריאת הגדרות

```csharp
namespace DalApi;

/// <summary>
/// קורא הגדרות מקובץ XML - dal-config.xml
/// הקובץ מגדיר איזה DAL ליישום להשתמש (DalList, Database, וכו')
/// </summary>
static class DalConfig
{
	internal static string s_dalName;  // שם ה-DAL (למשל "DalList")
	internal static Dictionary<string, string> s_dalPackages;  // מיפוי DLL

	static DalConfig()
	{
		// 1. חפש את קובץ dal-config.xml בתיקיות אב
		// 2. קרא את תוכנו (XML)
		// 3. חלץ את שם ה-DAL ותוכניות דרישה
	}
}
```

### Factory.cs - יוצר DAL

```csharp
namespace DalApi;

/// <summary>
/// Factory Pattern - יוצר את המופע הנכון של IDal
/// משתמש ב-Reflection כדי לטעון DLL דינאמית
/// </summary>
public static class Factory
{
	public static IDal Get
	{
		get
		{
			// 1. קרא מקובץ ההגדרות איזה DAL להשתמש
			string dalType = s_dalName;  // למשל "DalList"

			// 2. קבל את שם ה-DLL
			string dal = s_dalPackages[dalType];  // למשל "DalList"

			// 3. טעון את ה-DLL דינאמית
			Assembly.Load(dal);

			// 4. צור את המופע דרך Reflection
			Type type = Type.GetType($"Dal.{dal}, {dal}");
			return type.GetProperty("Instance").GetValue(null) as IDal;
		}
	}
}
```

---

## 🌳 זרימת ביצוע (Execution Flow)

```
1. Program.cs יוזם את המערכת
   ↓
2. DalApi.Factory.Get מחזיר IDal (יחיד)
   ↓
3. IDal.Student מחזיר IStudent (יחיד)
   ↓
4. DalStudent.Create(student) יוצר סטודנט חדש
   ↓
5. DataSource.Students מאחסן את הנתונים
   ↓
6. LogManager.WriteToLog רושם את הפעולה
   ↓
7. User רואה הודעת הצלחה בתוכנה
```

---

## 📊 זרימת נתונים (Data Flow)

```
Input (תפריט)
	↓
Program.cs (קבלת קלט)
	↓
בדיקות תקינות
	↓
DalList.Instance (בקש DAL)
	↓
DalStudent/Test/etc (בחר CRUD)
	↓
Create/Read/Update/Delete
	↓
DataSource.Students/Tests/etc (שנה נתונים)
	↓
LogManager (רישום)
	↓
Output (הודעה למשתמש)
```

---

## 💾 Immutability - Records

למה משתמשים ב-Records?

```csharp
// Record - לא ניתן לשינוי (Immutable)
public record Student(int Id, string Name, int TestId, int Grade, string Email);

var s1 = new Student(123, "David", 1000, 95, "david@email.com");
// s1.Name = "John";  ❌ ERROR - לא ניתן לשנות!

// יצירת סטודנט חדש עם שדה שונה
var s2 = s1 with { Grade = 98 };  // ✅ צור עותק שונה
```

**יתרונות:**
- 🔒 בטוח מפני שינויים בלתי צפויים
- 🎯 ברור כוונת המעצב
- 🔄 Easy to track changes
- 🧵 Thread-safe

---

## 🧵 Thread Safety & Concurrency

**מצב נוכחי:** ❌ NOT Thread-Safe
- DataSource משתמש ברשימות רגילות (List)
- אם שני threads יקראו/יכתבו בו זמנית → bug

**פתרון עתידי:**
```csharp
// השתמש ב-ConcurrentDictionary או Locks
private static readonly object lockObj = new object();

public void Create(Student item)
{
	lock (lockObj)  // ✅ Thread-Safe
	{
		// פעולות על נתונים
	}
}
```

---

**מסמך זה עודכן ב-30.11.2026**

