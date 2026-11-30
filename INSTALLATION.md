# 🚀 הוראות התקנה, הרצה ותחזוקה

## 📋 דרישות מוקדמות (Prerequisites)

```
✅ .NET SDK 7.0 או חדש יותר
✅ Visual Studio 2019+ או VS Code
✅ Git (לגרסה ניהול)
✅ 100MB מקום בדיסק חופשי
```

### בדוק גרסת .NET

```bash
dotnet --version
# Output: 7.0.x or higher
```

---

## 🔧 התקנה (Setup)

### שלב 1: Clone הפרויקט

```bash
git clone https://github.com/Efrat-Glick/DotNet-C-Project.git
cd DotNet-C-Project
```

### שלב 2: בדוק את מבנה הקובצים

```bash
# Windows
dir /s /b *.csproj

# Linux/Mac
find . -name "*.csproj" -type f
```

**צריך לראות:**
```
DalFacade\DalFacade.csproj
DalList\DalList.csproj
DalTest\DalTest.csproj
Tools\Tools.csproj
```

### שלב 3: סגור Visual Studio

(אם פתוח)

---

## 🏗️ Build - בנייה

### בנה את כל הפרויקט

```bash
# בתיקיית הפרויקט הראשית
dotnet build

# או בנה פרויקט ספציפי
dotnet build DalFacade/DalFacade.csproj
dotnet build DalList/DalList.csproj
dotnet build Tools/Tools.csproj
dotnet build DalTest/DalTest.csproj
```

**התוצאה הצפויה:**
```
Build succeeded ✅
   0 Warning(s)
   0 Error(s)
```

---

## ▶️ הרצה (Run)

### דרך 1: Command Line

```bash
# מהתיקיית הראשית
dotnet run --project DalTest

# או מתוך התיקיה DalTest
cd DalTest
dotnet run
```

### דרך 2: Visual Studio

1. פתח `DotNet-C-Project.sln`
2. Set `DalTest` כ-Startup Project
3. לחץ F5 או Run

### דרך 3: Visual Studio Code

```bash
# פתח את התיקיה
code .

# בטרמינל בעברית
dotnet run --project DalTest
```

---

## 🎮 שימוש - כיצד להשתמש

### תפריט ראשי

```
=== Main Menu ===
0. Exit
1. Manage Students
2. Manage Tests
3. Manage Questions
4. Manage Student-Questions
5. Clean old logs
Choose an option: _
```

### דוגמה: הוספת סטודנט חדש

```
Choose an option: 1

--- Manage Students ---
0. Back to Main Menu
1. Add Student (Create)
2. View Student (Read)
3. View All Students (ReadAll)
4. Update Student (Update)
5. Delete Student (Delete)
Choose an action: 1

Enter ID (Teudat Zehut): 123456789
Enter Name: David Cohen
Enter Test ID: 1000
Enter Grade: 95
Enter Email: david@cohen.com    ← דוא"ל חדש!
Student added successfully!
```

---

## 🧪 Testing

### Unit Tests (אם קיימים)

```bash
# עם Jest/xUnit/etc
dotnet test

# עם verbose output
dotnet test -v n
```

**הערה:** הפרויקט הנוכחי אין unit tests, זה בעתידי.

---

## 📂 מיקומים חשובים

```
📁 DotNet-C-Project/
├── 📁 DalFacade/
│   ├── DalApi/
│   │   └── IDal.cs          ← הממשק הראשי
│   └── Do/
│       └── Student.cs       ← סטודנט עם Email
├── 📁 DalList/
│   ├── DataSource.cs        ← אחסון נתונים
│   └── DalStudent.cs        ← יישום CRUD
├── 📁 DalTest/
│   ├── Program.cs           ← התוכנה
│   └── Initialization.cs    ← נתוני דוגמה
├── 📁 Tools/
│   └── LogManager.cs        ← לוגים
├── 📁 Log/                  ← תיקיית לוגים (נוצרת אוטומטית)
│   └── 11-2026/
│       └── 30-11-2026.log
└── 📄 README.md             ← התחל פה!
```

---

## 🧹 ניקוי (Cleanup)

### הסר Build Artifacts

```bash
# Windows
rmdir /s /q bin
rmdir /s /q obj

# Linux/Mac
rm -rf bin obj
```

### ניקוי Logs ישנים

```bash
# דרך התפריט:
# Main Menu → 5. Clean old logs

# או בקוד:
LogManager.CleanOldLogs();  // מוחק לוגים > 2 חודשים
```

### ניקוי NuGet Cache

```bash
dotnet nuget locals all --clear
```

---

## 🔧 Troubleshooting

### בעיה 1: "dotnet: command not found"

**פתרון:**
```bash
# התקן .NET SDK מ:
# https://dotnet.microsoft.com/download

# בדוק לאחר ההתקנה:
dotnet --version
```

### בעיה 2: "Build failed with errors"

**פתרון:**
```bash
# 1. נקה artifacts
dotnet clean

# 2. בנה מחדש
dotnet build

# 3. אם עדיין שגיאה, בדוק את:
#    - .NET Version (צריך 7.0+)
#    - Project files syntax
#    - Dependencies
```

### בעיה 3: "Student.cs: Email field missing"

**פתרון:**
```bash
# זה BREAKING CHANGE!
# עדכן את הקוד הישן:

# ❌ לא יעבוד:
var s = new Student(123, "Name", 1000, 95);

# ✅ צריך להיות:
var s = new Student(123, "Name", 1000, 95, "email@example.com");
```

### בעיה 4: "Log files not created"

**פתרון:**
```bash
# 1. בדוק הרשאות תיקייה
# 2. בדוק שיש הרשאת כתיבה
# 3. תיקיית Log תיווצר אוטומטית בריצה ראשונה
# 4. בדוק:
ls Log/  # Linux/Mac
dir Log  # Windows
```

### בעיה 5: "Visual Studio not recognizing projects"

**פתרון:**
```bash
# סגור VS

# מחק cache
rmdir /s /q .vs

# פתח מחדש את ה-solution
# File → Open → Select .sln file
```

---

## 🔄 Development Workflow

### יום יום

```
1. פתח Terminal
   cd DotNet-C-Project

2. בנה
   dotnet build

3. בדוק שלא יש שגיאות
   # אם יש, תקן

4. הרץ
   dotnet run --project DalTest

5. בדוק תוכנה
   # בחר אפשריות מהתפריט

6. עצור (Ctrl+C)
```

### לפני Commit

```bash
# 1. בנה מלא
dotnet build

# 2. בדוק tests (אם קיימים)
dotnet test

# 3. לוודא שלא יש שגיאות

# 4. עדכן ניסיונות אם צריך
git add .

# 5. Commit
git commit -m "תיאור השינוי"

# 6. Push
git push origin main
```

---

## 📊 Logs Location & Rotation

### איפה נשמרים הלוגים?

```
Application Directory/
└── Log/
	├── 11-2026/           ← בנובמבר
	│   ├── 30-11-2026.log
	│   ├── 29-11-2026.log
	│   └── ...
	├── 10-2026/           ← באוקטובר
	│   └── ...
	└── ...
```

### Format לוג

```
30/11/2026 15:50:38.121  Dal.DalStudent.Create:  Created student 111111111
30/11/2026 15:50:40.456  Dal.DalStudent.Read:    Read student 111111111
```

### Rotation Policy

```
✅ יומי: קובץ חדש כל יום
✅ חודשי: תיקייה חדשה כל חודש
✅ ניקוי: מחק לוגים > 2 חודשים
```

---

## 📦 Dependencies

### Project Dependencies

```
DalFacade
  ├─ (no external dependencies)
  └─ internal: DO classes

DalList
  ├─ Tools (LogManager)
  ├─ DalFacade.DalApi (interfaces)
  └─ DalFacade.DO (data objects)

DalTest
  ├─ DalFacade
  ├─ Tools
  ├─ System (Console, Reflection)
  └─ internal: Initialization

Tools
  ├─ System (File, DateTime, Path)
  └─ System.IO
```

---

## 🔐 Configuration

### dal-config.xml

```xml
<?xml version="1.0" encoding="utf-8"?>
<configuration>
	<dal>DalList</dal>
	<dal-packages>
		<DalList>DalList</DalList>
	</dal-packages>
</configuration>
```

**מיקום:** `xml/dal-config.xml`

**מטרה:** הגדר איזה DAL ליישום להשתמש

---

## 🎓 Git Workflow

### Clone

```bash
git clone https://github.com/Efrat-Glick/DotNet-C-Project.git
cd DotNet-C-Project
```

### Branching

```bash
# ראה branches
git branch -a

# צור branch חדש
git checkout -b feature/my-feature

# עבור לבחזרה
git checkout main
```

### Commits

```bash
# View history
git log --oneline -10

# View changes
git diff

# Commit
git commit -m "Add Email field to Student"

# Push
git push origin feature/my-feature
```

---

## 🚀 Performance Optimization

### Current State

```
In-Memory Storage ✅
├─ Speed: ⚡⚡⚡ מהיר מאד
├─ Scalability: ⚠️ עד RAM
├─ Concurrency: ⚠️ לא Thread-Safe
└─ Persistence: ❌ אבוד בעלייה
```

### Future Improvements

```
1. Database (SQL Server / SQLite)
   - Persistent storage
   - Better scalability
   - Thread-safe

2. Caching (Redis)
   - Faster reads
   - Distributed systems

3. Indexing
   - Faster searches
   - Better performance on large datasets
```

---

## 📞 Support & Help

### Documentation Files

```
📖 README.md                    → תחילה טובה
💻 CODE_EXAMPLES.md             → דוגמאות שימוש
🏗️ TECHNICAL_DOCUMENTATION.md   → פנים מכנית
⚡ QUICK_REFERENCE.md           → טבלאות עזר
📋 CHANGELOG.md                 → שינויים
🏗️ ARCHITECTURE.md              → דיאגרמות
🚀 INSTALLATION.md              → קובץ זה
```

### Online Resources

```
📚 C# Docs: https://learn.microsoft.com/en-us/dotnet/
📚 .NET Guide: https://learn.microsoft.com/en-us/dotnet/core/
🔧 GitHub Copilot: https://github.com/features/copilot
💬 Stack Overflow: https://stackoverflow.com/questions/tagged/c%23
```

---

## ✅ Verification Checklist

```
בדיקה על ההתקנה:

□ .NET SDK installed      (dotnet --version)
□ Solution builds         (dotnet build)
□ All projects build      (DalFacade, DalList, Tools, DalTest)
□ No compilation errors   (Build Output)
□ Student has Email field (Student.cs line 15)
□ Program runs            (dotnet run --project DalTest)
□ Menu appears            (Console output)
□ Can add student         (1 → 1 → fill in details)
□ Logs created            (Log/ folder has 11-2026/ folder)
□ Documentation present   (5 .md files in root)

כל זה OK? ✅ אתה מוכן!
```

---

## 📝 Notes

- **Backup:** תמיד backup לפני שינויים גדולים
- **Git:** השתמש ב-Git ל-version control
- **Logging:** בדוק לוגים אם משהו לא עובד
- **Testing:** כתוב tests עבור קוד חדש
- **Documentation:** שמור תיעוד עדכני

---

**עודכן ב-30.11.2026** ✨

