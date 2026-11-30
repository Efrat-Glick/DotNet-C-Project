# 🏗️ דיאגרמות ארכיטקטורה

## 📊 Architecture Diagram - שכבות

```
┌────────────────────────────────────────────────────────┐
│                   User / Console                        │
│            (המשתמש מזין קלט בתפריט)                    │
└────────────────────┬─────────────────────────────────────┘
					 │
					 ▼
┌────────────────────────────────────────────────────────┐
│          Presentation Layer - DalTest                   │
│  ┌─────────────────────────────────────────────────┐  │
│  │ Program.cs                                       │  │
│  │ - Main Menu                                     │  │
│  │ - StudentMenu / TestMenu / QuestionMenu        │  │
│  │ - Initialization.cs (נתוני דוגמה)              │  │
│  └─────────────────────────────────────────────────┘  │
│                     ◄───────────────────────────────┐  │
│  מקבל קלט        │ מחזיר תוצאות ו-הודעות           │  │
│                     ▼                              │  │
└────────────────────────────────────────────────────────┘
					 │
					 ▼
┌────────────────────────────────────────────────────────┐
│          Facade Layer - DalFacade                       │
│  ┌─────────────────────────────────────────────────┐  │
│  │ DalApi/                                         │  │
│  │  - IDal (הממשק הראשי)                           │  │
│  │  - ICrud<T> (ממשק כללי CRUD)                   │  │
│  │  - IStudent, ITest, IQuestion, IAnswer, etc.   │  │
│  │  - Factory (יוצר DAL)                          │  │
│  │  - Config (קורא הגדרות)                        │  │
│  └─────────────────────────────────────────────────┘  │
│  ┌─────────────────────────────────────────────────┐  │
│  │ Do/ (Data Objects)                             │  │
│  │  - Student (👤 סטודנט)                          │  │
│  │  - Test (📝 בחינה)                             │  │
│  │  - Question (❓ שאלה)                           │  │
│  │  - Answer (✅ תשובה)                           │  │
│  │  - StudentQuestion (🔗 קשר)                    │  │
│  │  - Enums (Subject enum)                        │  │
│  │  - Exceptions (DalException types)             │  │
│  └─────────────────────────────────────────────────┘  │
│                     ◄───────────────────────────────┐  │
│  מחזיר ממשקים  │ מחזיר אובייקטים דיטה             │  │
│                     ▼                              │  │
└────────────────────────────────────────────────────────┘
					 │
					 ▼
┌────────────────────────────────────────────────────────┐
│          Data Access Layer - DalList                    │
│  ┌─────────────────────────────────────────────────┐  │
│  │ DalList.cs                                      │  │
│  │  - Singleton Pattern (יחיד לתמיד)              │  │
│  │  - מחזיר DalStudent, DalTest, וכו'            │  │
│  └─────────────────────────────────────────────────┘  │
│  ┌─────────────────────────────────────────────────┐  │
│  │ CRUD Implementations:                          │  │
│  │  - DalStudent.cs (יישום CRUD לסטודנט)         │  │
│  │  - DalTest.cs (יישום CRUD לבחינה)             │  │
│  │  - DalQuestion.cs (יישום CRUD לשאלה)          │  │
│  │  - DalAnswer.cs (יישום CRUD לתשובה)           │  │
│  │  - DalStudentQuestion.cs (יישום CRUD לקשר)    │  │
│  └─────────────────────────────────────────────────┘  │
│  ┌─────────────────────────────────────────────────┐  │
│  │ DataSource.cs                                   │  │
│  │  - List<Student> Students (אחסון)              │  │
│  │  - List<Test> Tests (אחסון)                    │  │
│  │  - List<Question> Questions (אחסון)            │  │
│  │  - List<Answer> Answers (אחסון)                │  │
│  │  - List<StudentQuestion> StudentQuestions      │  │
│  │  - Config class (auto-increment counters)      │  │
│  └─────────────────────────────────────────────────┘  │
│                     ◄───────────────────────────────┐  │
│  מחזיר נתונים  │ שומר ומעדכן נתונים                │  │
│                     ▼                              │  │
└────────────────────────────────────────────────────────┘
					 │
					 ▼
┌────────────────────────────────────────────────────────┐
│          Utilities - Tools                              │
│  ┌─────────────────────────────────────────────────┐  │
│  │ LogManager.cs                                   │  │
│  │  - WriteToLog() (כתוב ללוג)                    │  │
│  │  - CleanOldLogs() (נקה לוגים ישנים)            │  │
│  │  - File organization (Logs folder)             │  │
│  └─────────────────────────────────────────────────┘  │
│                     ◄───────────────────────────────┐  │
│  מנהל לוגים    │ רשום כל פעולה                     │  │
│                     ▼                              │  │
└────────────────────────────────────────────────────────┘
					 │
					 ▼
┌────────────────────────────────────────────────────────┐
│          Storage - File System                          │
│  ┌─────────────────────────────────────────────────┐  │
│  │ Log/                                            │  │
│  │  ├── 11-2026/                                   │  │
│  │  │   ├── 30-11-2026.log                        │  │
│  │  │   ├── 29-11-2026.log                        │  │
│  │  │   └── ...                                   │  │
│  │  ├── 10-2026/                                   │  │
│  │  │   └── ...                                   │  │
│  │  └── ...                                       │  │
│  └─────────────────────────────────────────────────┘  │
└────────────────────────────────────────────────────────┘
```

---

## 🔄 Data Flow - זרימת הנתונים

```
Input (תפריט)
│
├─ StudentMenu() בחר "1. Add Student"
│  │
│  ├─ קלט: ID, Name, TestId, Grade, Email
│  │
│  └─ Validation: בדוק תקינות
│
└─ Create Action
   │
   ├─ Program.cs יוזם Student object
   │  Student newStudent = new Student(...)
   │
   └─ קרא ל-DAL
	  │
	  ├─ dal.Student.Create(newStudent)
	  │  │
	  │  └─ DalStudent.Create()
	  │     │
	  │     ├─ בדוק אם ID קיים
	  │     │
	  │     ├─ DataSource.Students.Add()
	  │     │
	  │     ├─ LogManager.WriteToLog()
	  │     │
	  │     └─ החזר ID
	  │
	  ├─ הודעת הצלחה "Student added!"
	  │
	  └─ חזור לתפריט
```

---

## 🎯 Class Diagram - יחסים בין Classes

```
┌──────────────────────┐
│      IDal            │◄─── Factory.Get
├──────────────────────┤
│ Student: IStudent    │
│ Test: ITest          │
│ Question: IQuestion  │
│ Answer: IAnswer      │
│ StudentQuestion:...  │
└──────────────────────┘
	  ▲    ▲    ▲    ▲    ▲
	  │    │    │    │    │
	  │    │    │    │    └─── IStudentQuestion
	  │    │    │    └─────── IAnswer
	  │    │    └──────────── IQuestion
	  │    └───────────────── ITest
	  └────────────────────── IStudent
		   │
		   └─ extends ICrud<T>

				▲
				│
		┌───────┴────────┐
		│                │
	 IStudent        ITest
		│                │
		│                │
   DalStudent        DalTest
		│                │
		└────────┬───────┘
				 │
			DalList (Singleton)
				 │
			DataSource (Shared)
				 │
		┌────────┴─────────┐
		│                  │
	List<Student>      List<Test>
	List<Question>  List<Answer>
	List<StudentQuestion>
```

---

## 🔀 CRUD Flow - זרימת CRUD

```
					┌──────────────┐
					│  Program.cs  │
					└──────┬───────┘
						   │
		┌──────────────────┼──────────────────┐
		│                  │                  │
		▼                  ▼                  ▼
	CREATE             READ              UPDATE
		│                  │                  │
		▼                  ▼                  ▼
  دالStudent.Create   DalStudent.Read   DalStudent.Update
  - Check exists      - Find by ID      - Find old
  - Add to list       - Return result   - Remove old
  - Log action        - Log action      - Add new
  - Return ID         - Return item     - Log action
		│                  │                  │
		└──────────────────┼──────────────────┘
						   │
					┌──────▼──────┐
					│ DataSource   │
					│ Shared Data  │
					└──────┬──────┘
						   │
					  ┌────▼────┐
					  │ Logging  │
					  │ (Files)  │
					  └──────────┘

					DELETE
					   │
					   ▼
				DalStudent.Delete
				- Find item
				- Remove from list
				- Log action
```

---

## 🎪 Object Lifecycle - חיי אובייקט

```
1. CREATION
   Student s = new Student(123, "David", 1000, 95, "david@email.com")
   │
   ├─ Records are immutable (לא ניתן לשינוי)
   ├─ All fields must be provided
   └─ No nulls allowed (unless string)

2. PERSISTENCE
   dal.Student.Create(s)
   │
   ├─ Stored in DataSource.Students
   ├─ Logged in LogManager
   └─ ID returned

3. RETRIEVAL
   var student = dal.Student.Read(123)
   │
   ├─ Located in DataSource
   ├─ Returned to caller
   └─ Logged in LogManager

4. MODIFICATION
   var updated = s with { Grade = 98 }
   dal.Student.Update(updated)
   │
   ├─ Create new instance (Record immutability)
   ├─ Replace old with new
   ├─ Logged in LogManager
   └─ No validation here

5. DELETION
   dal.Student.Delete(123)
   │
   ├─ Located and removed
   ├─ Logged in LogManager
   └─ No recovery possible
```

---

## 🌳 Namespace Hierarchy

```
namespace DO
│
├─ Student (record)
├─ Test (record)
├─ Question (record)
├─ Answer (record)
├─ StudentQuestion (record)
├─ Subject (enum)
├─ DalDoesNotExistException
└─ DalAlreadyExistsException

namespace DalFacade.DalApi
│
├─ IDal (interface - main entry point)
├─ ICrud<T> (generic interface)
├─ IStudent (interface)
├─ ITest (interface)
├─ IQuestion (interface)
├─ IAnswer (interface)
├─ IStudentQuestion (interface)
├─ Factory (static class)
├─ Config (static class)
└─ DalConfigException

namespace Dal
│
├─ DalList (singleton implementation of IDal)
├─ DalStudent (implementation of IStudent)
├─ DalTest (implementation of ITest)
├─ DalQuestion (implementation of IQuestion)
├─ DalAnswer (implementation of IAnswer)
├─ DalStudentQuestion (implementation of IStudentQuestion)
└─ DataSource (static class with shared lists)

namespace Tools
│
└─ LogManager (static logging utility)
```

---

## 📡 Communication Patterns

### 1. Singleton Pattern (DalList)

```
App Start
   │
   ├─ first call: DalApi.Factory.Get
   │  └─ creates DalList instance
   │
   ├─ second call: DalApi.Factory.Get
   │  └─ returns SAME instance
   │
   └─ all calls share same DataSource
```

### 2. Factory Pattern (DalApi.Factory)

```
DalApi.Factory.Get
   │
   ├─ Read dal-config.xml
   │
   ├─ Load DLL dynamically
   │
   ├─ Use Reflection to find type
   │
   └─ Return singleton instance
```

### 3. Generic Interface Pattern (ICrud<T>)

```
ICrud<T> works with ANY type:
   │
   ├─ ICrud<Student>
   ├─ ICrud<Test>
   ├─ ICrud<Question>
   ├─ ICrud<Answer>
   └─ ICrud<StudentQuestion>

Each type gets same operations:
   ├─ Create(T) → int
   ├─ Read(int) → T?
   ├─ Read(Func<T,bool>) → T?
   ├─ ReadAll(Func<T,bool>?) → List<T?>
   ├─ Update(T) → void
   └─ Delete(int) → void
```

---

## 🔐 Security & Validation

```
Input Validation
   │
   ├─ User enters data in Program.cs
   │
   ├─ Type check (int.TryParse)
   │
   ├─ Range check (email validation)
   │
   └─ Create Student object

Persistence Validation
   │
   ├─ DalStudent.Create()
   │
   ├─ Check ID uniqueness
   │  ├─ Duplicate? → DalAlreadyExistsException
   │  └─ OK? → continue
   │
   └─ Store in DataSource

Retrieval Validation
   │
   ├─ DalStudent.Read(id)
   │
   ├─ Find in DataSource
   │  ├─ Found? → return Student
   │  └─ Not found? → return null
   │
   └─ Caller decides what to do with null
```

---

## 🧪 Testing Points

```
1. UNIT TESTS (per class)
   ├─ DalStudent CRUD operations
   ├─ Record creation & immutability
   └─ Exception throwing

2. INTEGRATION TESTS
   ├─ Student → StudentQuestion relationships
   ├─ Full CRUD workflow
   └─ Logging integration

3. ACCEPTANCE TESTS
   ├─ Menu navigation
   ├─ User input/output
   └─ Data persistence

4. ERROR TESTS
   ├─ Duplicate ID handling
   ├─ Not found handling
   └─ Invalid input handling
```

---

## 📈 Scalability Notes

```
Current: In-Memory (DataSource)
   ├─ Fast ✅
   ├─ Limited to RAM
   ├─ Data lost on exit
   └─ Not thread-safe ⚠️

Future: Database Integration
   ├─ Persistent storage
   ├─ Scalable
   ├─ Thread-safe
   └─ Potential performance cost

Future: Web API
   ├─ Distributed access
   ├─ Multiple clients
   └─ Authentication needed
```

---

**דיאגרמות עודכנו ב-30.11.2026** ✨

