# ⚡ עזר מהיר (Quick Reference)

## 🗂️ מבנה הקובצים

```
DotNet-C-Project/
├── 📄 README.md                      ← התחל מכאן!
├── 🏗️ TECHNICAL_DOCUMENTATION.md    ← תיעוד טכני
├── 💻 CODE_EXAMPLES.md              ← דוגמאות קוד
├── 📋 CHANGELOG.md                  ← יומן שינויים
├── ⚡ QUICK_REFERENCE.md            ← קובץ זה
│
├── 📁 DalFacade/                    ← ממשקים ו-Data Objects
│   ├── DalApi/
│   │   ├── IDal.cs                  ← הממשק הראשי
│   │   ├── ICrud.cs                 ← CRUD כללי
│   │   ├── IStudent.cs              ← ממשק סטודנט
│   │   ├── ITest.cs                 ← ממשק בחינה
│   │   ├── IQuestion.cs             ← ממשק שאלה
│   │   ├── IAnswer.cs               ← ממשק תשובה
│   │   ├── IStudentQuestion.cs      ← ממשק קשר
│   │   ├── Factory.cs               ← יוצר DAL
│   │   └── Config.cs                ← הגדרות
│   │
│   └── Do/                          ← Data Objects
│       ├── Student.cs               ← 👤 סטודנט
│       ├── Test.cs                  ← 📝 בחינה
│       ├── Question.cs              ← ❓ שאלה
│       ├── Answer.cs                ← ✅ תשובה
│       ├── StudentQuestion.cs       ← 🔗 קשר
│       ├── Enums.cs                 ← Enum נושאים
│       └── Exceptions.cs            ← Exception
│
├── 📁 DalList/                      ← יישום DAL
│   ├── DalList.cs                   ← Singleton
│   ├── DataSource.cs                ← אחסון נתונים
│   ├── DalStudent.cs                ← CRUD סטודנט
│   ├── DalTest.cs                   ← CRUD בחינה
│   ├── DalQuestion.cs               ← CRUD שאלה
│   ├── DalAnswer.cs                 ← CRUD תשובה
│   └── DalStudentQuestion.cs        ← CRUD קשר
│
├── 📁 DalTest/                      ← בדיקה וממשק
│   ├── Program.cs                   ← תפריט ראשי
│   └── Initialization.cs            ← נתוני דוגמה
│
└── 📁 Tools/                        ← כלים עזר
	└── LogManager.cs                ← ניהול לוגים
```

---

## 🎯 איך למצוא את מה שאני צריך?

### 🔍 אם רוצה...

| רוצה... | עבור אל... |
|---------|-----------|
| **סקירה כללית** | 📄 `README.md` |
| **דוגמאות קוד** | 💻 `CODE_EXAMPLES.md` |
| **תיעוד טכני עמוק** | 🏗️ `TECHNICAL_DOCUMENTATION.md` |
| **לראות מה השתנה** | 📋 `CHANGELOG.md` |
| **ממשק סטודנט** | 📄 `DalFacade/DalApi/IStudent.cs` |
| **ממשק בחינה** | 📄 `DalFacade/DalApi/ITest.cs` |
| **יישום CRUD** | 📄 `DalList/Dal*.cs` |
| **תפריט משתמש** | 📄 `DalTest/Program.cs` |
| **הגדרות ו-logging** | 📄 `Tools/LogManager.cs` |

---

## ⚙️ CRUD פעולות - טבלת התייחסות

```
CREATE - הוסף חדש
├─ dal.Student.Create(student)      → int ID
├─ dal.Test.Create(test)            → int ID
├─ dal.Question.Create(question)    → int ID
├─ dal.Answer.Create(answer)        → int ID
└─ dal.StudentQuestion.Create(sq)   → int ID

READ - קרא
├─ dal.Student.Read(id)             → Student? או null
├─ dal.Student.Read(filter)         → Student? או null
├─ dal.Student.ReadAll()            → List<Student?>
└─ dal.Student.ReadAll(filter)      → List<Student?>

UPDATE - עדכן
├─ dal.Student.Update(student)      → void (ללא החזרה)
└─ אחרים דומה...

DELETE - מחק
├─ dal.Student.Delete(id)           → void
└─ אחרים דומה...
```

---

## 🎓 Data Objects בעגלה

### Student (סטודנט)

```csharp
new Student(
	id: 123456789,          // תעודת זהות
	name: "David",          // שם
	testId: 1000,          // ID בחינה
	grade: 95,             // ציון
	email: "david@email.com" // דוא"ל ✨
)
```

### Test (בחינה)

```csharp
new Test(
	id: 0,                      // 0 = auto-increment
	subject: Subject.Math,      // תחום
	createdAt: DateTime.Now,    // תאריך
	questionCount: 10          // מספר שאלות
)
```

### Question (שאלה)

```csharp
new Question(
	id: 0,                      // auto-increment
	subject: Subject.Math,      // תחום
	text: "What is 2+2?",      // טקסט
	param4: 10                 // פרמטר
)
```

### Answer (תשובה)

```csharp
new Answer(
	id: 0,                      // auto-increment
	questionId: 1,             // ID שאלה
	text: "4",                 // טקסט תשובה
	isCorrect: true            // נכונה/שגויה
)
```

### StudentQuestion (קשר)

```csharp
new StudentQuestion(
	id: 0,                      // auto-increment
	studentId: 123,            // ID סטודנט
	testId: 1000,              // ID בחינה
	questionId: 1,             // ID שאלה
	selectedAnswerId: 101      // ID תשובה שנבחרה
)
```

---

## 🔥 Shortcuts - ל-Developers

### טעון את DAL במהירות:
```csharp
using DalFacade.DalApi;
IDal dal = DalApi.Factory.Get;
```

### חיפוש במהירות:
```csharp
dal.Student.Read(s => s.Email == "email@email.com")
dal.Student.ReadAll(s => s.Grade >= 90)
dal.Question.ReadAll(q => q.Subject == Subject.Math)
```

### שמור לוג:
```csharp
LogManager.WriteToLog("MyApp", "MyFunction", "My message");
```

### טיפול בשגיאות:
```csharp
try { dal.Student.Create(student); }
catch (DalAlreadyExistsException) { /* הטיפול */ }
catch (DalDoesNotExistException) { /* הטיפול */ }
```

---

## 🚨 שגיאות נפוצות

| שגיאה | סיבה | פתרון |
|-------|------|--------|
| `Object reference not set` | null Student | בדוק ב-`if (student != null)` |
| `Student already exists` | ID שכבר קיים | בחר ID אחר |
| `Student not found` | ID לא קיים | בדוק את ה-ID |
| `Missing Email` | Records צריכים Email | הוסף Email בבנאי |
| `Compile Error` | Student ללא Email | עדכן את הקוד הישן |

---

## 📊 Enum - נושאים

```csharp
Subject.Math      // = 0
Subject.English   // = 1
Subject.History   // = 2
```

---

## 🎮 ממשק המשתמש

```
=== Main Menu ===
0. Exit
1. Manage Students      ← 👤 תלמידים
2. Manage Tests         ← 📝 בחינות
3. Manage Questions     ← ❓ שאלות
4. Manage Student-Questions  ← 🔗 קשרים
5. Clean old logs       ← 🧹 ניקוי
```

**כל תפריט תתי מכיל:**
1. Add (Create)
2. View (Read)
3. View All (ReadAll)
4. Update (Update)
5. Delete (Delete)

---

## 📂 מיקום לוגים

```
Log/
├── 11-2026/
│   ├── 30-11-2026.log
│   ├── 29-11-2026.log
│   └── ...
└── 10-2026/
	└── ...

פורמט שורה:
[TimeStamp]  [ProjectName.FunctionName]:  [Message]
```

---

## 🔗 Inheritance / Interface Hierarchy

```
ICrud<T>
  ├── IStudent (extends ICrud<Student>)
  ├── ITest (extends ICrud<Test>)
  ├── IQuestion (extends ICrud<Question>)
  ├── IAnswer (extends ICrud<Answer>)
  └── IStudentQuestion (extends ICrud<StudentQuestion>)

IDal
  ├── Student: IStudent
  ├── Test: ITest
  ├── Question: IQuestion
  ├── Answer: IAnswer
  └── StudentQuestion: IStudentQuestion
```

---

## 🎯 Singleton Flow

```
Main
  ↓
DalApi.Factory.Get
  ↓
DalConfig (קרא XML)
  ↓
DalList.Instance (יחיד לתמיד)
  ↓
Shared DataSource (נתונים משותפים)
```

---

## 💡 טיפים שימושיים

| טיפ | כיצד |
|-----|------|
| **בדוק קיום** | `var student = dal.Student.Read(id); if (student != null)` |
| **חזור על הכל** | `foreach (var s in dal.Student.ReadAll().Where(x => x != null))` |
| **חפש תנאי** | `dal.Student.ReadAll(s => s.Grade >= 90)` |
| **Sort** | `dal.Student.ReadAll().OrderBy(s => s!.Grade).ToList()` |
| **Count** | `dal.Student.ReadAll().Count()` |
| **Empty?** | `dal.Student.ReadAll().Count() == 0` |

---

## 🏃 Get Started בעקום שנייה

```bash
# 1. פתח הפרויקט
# 2. קרא את README.md
# 3. ריצה: dotnet run --project DalTest
# 4. בחר אפשרות מהתפריט
# 5. בחן CODE_EXAMPLES.md לדוגמאות
```

---

## 📞 זקוק לעזרה?

1. 📖 **קרא README.md** - סקירה כללית
2. 💻 **בדוק CODE_EXAMPLES.md** - דוגמאות
3. 🏗️ **ראה TECHNICAL_DOCUMENTATION.md** - עמוק טכני
4. 📋 **בדוק CHANGELOG.md** - שינויים אחרונים

---

**עודכן ב-30.11.2026** ✨

