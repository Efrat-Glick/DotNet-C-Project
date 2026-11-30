# 📚 תיעוד פרויקט מערכת בחינות

## 🎯 סקירה כללית

זה פרויקט מערכת ניהול בחינות הכתוב ב-C#. המערכת מנהלת:
- **תלמידים** - הנבחנים במבחנים
- **בחינות** - המבחנים עצמם
- **שאלות** - השאלות של הבחינה
- **תשובות** - תשובות אפשריות לכל שאלה
- **קשרים בין תלמיד לשאלה** - מעקב אחרי בחירות התלמידים

---

## 📁 מבנה הפרויקט

```
DotNet-C-Project/
├── DalFacade/              # 🔌 ממשק (Interface) ו-Data Objects
│   ├── DalApi/            # ממשקים לגישה לנתונים
│   │   ├── IDal.cs        # הממשק הראשי - נכנס להכל
│   │   ├── ICrud.cs       # ממשק כללי ל-CRUD
│   │   ├── IStudent.cs    # ממשק לתלמידים
│   │   ├── ITest.cs       # ממשק לבחינות
│   │   ├── IQuestion.cs   # ממשק לשאלות
│   │   ├── IAnswer.cs     # ממשק לתשובות
│   │   ├── IStudentQuestion.cs  # ממשק לקשרים
│   │   ├── Factory.cs     # פקטורי - יוצר מופעי DAL
│   │   └── Config.cs      # הגדרות כלליות
│   │
│   └── Do/                # Data Objects - אובייקטים שמייצגים נתונים
│       ├── Student.cs     # מבנה סטודנט (עם Email כמזהה נוסף)
│       ├── Test.cs        # מבנה בחינה
│       ├── Question.cs    # מבנה שאלה
│       ├── Answer.cs      # מבנה תשובה
│       ├── StudentQuestion.cs  # מבנה קשר בין סטודנט ושאלה
│       ├── Enums.cs       # Enum של תחומים (Math, English, History)
│       └── Exceptions.cs  # Exception מותאמות
│
├── DalList/               # 💾 יישום ה-DAL (Data Access Layer)
│   ├── DalList.cs         # Singleton - המשק הראשי
│   ├── DataSource.cs      # מאגר הנתונים בזיכרון
│   ├── DalStudent.cs      # יישום CRUD לתלמידים
│   ├── DalTest.cs         # יישום CRUD לבחינות
│   ├── DalQuestion.cs     # יישום CRUD לשאלות
│   ├── DalAnswer.cs       # יישום CRUD לתשובות
│   └── DalStudentQuestion.cs  # יישום CRUD לקשרים
│
├── DalTest/               # 🧪 תוכנית בדיקה וממשק משתמש
│   ├── Program.cs         # תפריט ראשי וממשקי משתמש
│   └── Initialization.cs  # אתחול נתונים דמיים
│
├── Tools/                 # 🛠️ כלים עזר
│   └── LogManager.cs      # מנהל תיעוד (Logging)
│
└── README.md              # 📄 קובץ זה
```

---

## 🔄 זרימת העבודה

```
משתמש
  │
  ├─→ Program.cs (תפריט)
  │
  ├─→ DalList (Singleton)
  │
  ├─→ DalStudent/Test/Question/Answer/StudentQuestion
  │   (יישומי CRUD)
  │
  ├─→ DataSource
  │   (אחסון נתונים בזיכרון)
  │
  └─→ LogManager
	  (הקלטת פעולות)
```

---

## 🏗️ טכנולוגיות ודפוסים

### 1. **Design Patterns** (דפוסי עיצוב)

#### Singleton Pattern
```csharp
// DalList.cs - יש רק מופע אחד של ה-DAL
private static readonly DalList instance = new DalList();
public static DalList Instance { get { return instance; } }
```

#### Factory Pattern
```csharp
// Factory.cs - יוצר את המופע הנכון של DAL
public static IDal Get => DalList.Instance;
```

#### Generic CRUD Interface
```csharp
// ICrud<T> - ממשק כללי לכל סוגי הנתונים
public interface ICrud<T>
{
	int Create(T item);
	T? Read(int id);
	T? Read(Func<T, bool> filter);
	List<T?> ReadAll(Func<T, bool>? filter = null);
	void Update(T item);
	void Delete(int id);
}
```

### 2. **Data Objects (Records)**
כל אובייקט נתונים הוא `record` - בעל מבנה בלתי ניתן לשינוי (Immutable):

```csharp
public record Student(
	int Id,
	string Name,
	int TestId,
	int Grade,
	string Email    // מזהה נוסף שנוסף ב-30.11.2026
);
```

### 3. **Exception Handling**
שגיאות מוגדרות מבחינת המערכת:
- `DalDoesNotExistException` - כשמחפשים משהו שלא קיים
- `DalAlreadyExistsException` - כשמנסים להוסיף משהו שכבר קיים

---

## 📊 Data Objects (DO) - מבנה הנתונים

### 👤 Student (סטודנט)
```csharp
int Id                // תעודת זהות - מזהה ראשי
string Name           // שם התלמיד
int TestId            // מזהה הבחינה
int Grade             // ציון הבחינה
string Email          // דוא"ל - מזהה נוסף ✨ (חדש!)
```

### 📝 Test (בחינה)
```csharp
int Id                // מזהה בחינה (auto-increment)
Subject Subject       // תחום הבחינה (Math, English, History)
DateTime CreatedAt    // תאריך יצירה
int QuestionCount     // מספר שאלות
```

### ❓ Question (שאלה)
```csharp
int Id                // מזהה שאלה (auto-increment)
Subject Subject       // תחום השאלה
string Text           // טקסט השאלה
int Param4            // פרמטר נוסף
```

### ✅ Answer (תשובה)
```csharp
int Id                // מזהה תשובה (auto-increment)
int QuestionId        // מזהה השאלה
string Text           // טקסט התשובה
bool IsCorrect        // האם זו התשובה הנכונה
```

### 🔗 StudentQuestion (קשר סטודנט-שאלה)
```csharp
int Id                // מזהה (auto-increment)
int StudentId         // מזהה התלמיד
int TestId            // מזהה הבחינה
int QuestionId        // מזהה השאלה
int SelectedAnswerId  // התשובה שבחר התלמיד
```

---

## 🔧 ממשקי התוכנה (APIs)

### IDal - הממשק הראשי
```csharp
public interface IDal
{
	IStudent Student { get; }
	ITest Test { get; }
	IQuestion Question { get; }
	IAnswer Answer { get; }
	IStudentQuestion StudentQuestion { get; }
}
```

### הגישה לנתונים (דוגמה)
```csharp
// קבלת ה-DAL
IDal dal = DalApi.Factory.Get;

// יצירת סטודנט חדש
Student newStudent = new Student(123, "John", 1, 85, "john@email.com");
dal.Student.Create(newStudent);

// קריאת סטודנט
Student? student = dal.Student.Read(123);

// קריאת הכל
List<Student?> allStudents = dal.Student.ReadAll();

// עדכון
Student updated = new Student(123, "John Updated", 1, 90, "newemail@email.com");
dal.Student.Update(updated);

// מחיקה
dal.Student.Delete(123);
```

---

## 📋 פעולות CRUD

כל אובייקט תומך ב-5 פעולות בסיסיות:

| פעולה | תיאור | החזרה |
|-------|-------|--------|
| **Create** | הוספת אובייקט חדש | ID שהוקצה |
| **Read** | קריאת אובייקט לפי ID | האובייקט או null |
| **Read (Filter)** | קריאה עם תנאי | אובייקט ראשון או null |
| **ReadAll** | קריאת הכל (עם אפשרות סינון) | רשימה של אובייקטים |
| **Update** | עדכון אובייקט | (ללא החזרה) |
| **Delete** | מחיקת אובייקט | (ללא החזרה) |

---

## 🛠️ LogManager - מנהל הלוגים

מה הוא עושה:
- **כתיבה לקובץ לוג** - שמור קובץ לוג יומי
- **ארגון לפי חודש** - כל חודש תיקייה נפרדת (11-2026, 12-2026...)
- **ניקוי אוטומטי** - מוחק לוגים ישנים מעל 2 חודשים

### שימוש:
```csharp
// כתיבה ללוג
LogManager.WriteToLog(
	"Dal.DalStudent",           // שם הפרויקט
	"Create",                   // שם הפונקציה
	"Created student 123"       // הודעה
);

// ניקוי לוגים ישנים
LogManager.CleanOldLogs();
```

---

## 🎮 ממשק משתמש (UI Menu)

תוכנה Program.cs מספקת תפריט אינטראקטיבי:

```
=== Main Menu ===
0. Exit
1. Manage Students      ← 👤 ניהול תלמידים
2. Manage Tests         ← 📝 ניהול בחינות
3. Manage Questions     ← ❓ ניהול שאלות
4. Manage Student-Questions  ← 🔗 ניהול קשרים
5. Clean old logs       ← 🧹 ניקוי לוגים
```

### תפריט סטודנטים כולל:
1. **הוסף סטודנט חדש** - עם ID, שם, בחינה, ציון, **דוא"ל** ✨
2. **צפה בסטודנט** - קרא לפי ID
3. **צפה בכל הסטודנטים** - רשימה מלאה
4. **עדכן סטודנט** - שנה כל הפרטים כולל דוא"ל ✨
5. **מחק סטודנט** - הסר מהמערכת

---

## 🚀 איך להתחיל

### 1. הרצת הפרויקט
```bash
dotnet run --project DalTest
```

### 2. בחירה באפשרות מהתפריט
```
Choose an option: 1
Choose an action: 1
```

### 3. הזנת נתונים
```
Enter ID (Teudat Zehut): 111111111
Enter Name: David
Enter Test ID: 1000
Enter Grade: 95
Enter Email: david@example.com   ← דוא"ל חדש!
```

---

## 📝 שינויים אחרונים (30.11.2026)

### ✨ הוספת שדה Email לסטודנט

**למה?**
- מזהה נוסף לתלמיד (בנוסף ל-ID)
- אפשרות לחיפוש ויצירת קשר דרך דוא"ל
- שיפור ניהול פרטי הקשר

**איפה עודכן?**
1. ✅ `Student.cs` - הוסף שדה Email
2. ✅ `Initialization.cs` - אתחול עם דוא"ל לדוגמה
3. ✅ `Program.cs` - תפריט עדכון לקלט דוא"ל

**דוגמה:**
```csharp
// לפני
Student s1 = new Student(111111111, "Reuven", 5, 6);

// אחרי
Student s1 = new Student(111111111, "Reuven", 5, 6, "reuven@example.com");
```

---

## 🔐 Enums (רשימות ערכים קבועים)

### Subject - תחומי בחינה
```csharp
public enum Subject
{
	Math = 0,       // מתמטיקה
	English = 1,    // אנגלית
	History = 2     // היסטוריה
}
```

---

## ⚠️ Exception Types

### DalDoesNotExistException
```csharp
// זורק כשמחפשים משהו שלא קיים
if (existing == null)
	throw new DalDoesNotExistException("Student not found");
```

### DalAlreadyExistsException
```csharp
// זורק כשמנסים ליצור משהו שכבר קיים
if (DataSource.Students.Any(s => s.Id == item.Id))
	throw new DalAlreadyExistsException("Student already exists");
```

---

## 📂 מבנה קבצי הלוג

```
Log/
├── 11-2026/           # נובמבר 2026
│   ├── 01-11-2026.log
│   ├── 02-11-2026.log
│   └── ...
├── 10-2026/           # אוקטובר 2026
│   └── ...
└── ...

# פורמט השורה בלוג:
# [TimeStamp]  [ProjectName.FunctionName]:  [Message]
# 30/11/2026 15:50:38.121  Dal.DalStudent.Create:  Created student 111111111
```

---

## 🎓 למידה וגדילה

### דפוסי עיצוב שנלמדו:
- ✅ Singleton Pattern
- ✅ Factory Pattern
- ✅ Generic Interfaces
- ✅ CRUD Operations
- ✅ Exception Handling
- ✅ Logging & Monitoring

### נושאים לשיפור עתידי:
- 🔄 Database Integration (SQL Server / SQLite)
- 🔐 Authentication & Authorization
- 📊 Reporting & Statistics
- 🧪 Unit Tests
- 🌐 Web API (ASP.NET)

---

## 👨‍💻 מידע על הפרויקט

**שנכתב ב:** C# 11+  
**Framework:** .NET  
**דפוס ארכיטקטורה:** Layered Architecture  
**תבנית נתונים:** In-Memory Data Store (DataSource)  
**עדכון אחרון:** 30.11.2026  
**מתעדכן:**
- ✨ הוסף Email field לסטודנט
- 📝 הוסף תיעוד בעברית
- 🛠️ שיפור ממשקי משתמש

---

**כל השימוש במערכת זו מתעד אוטומטית בקבצי לוג חודשיים! 📋**

