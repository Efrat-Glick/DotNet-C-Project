# 📚 קוד דוגמאות וגיידים שימוש

## דוגמה 1: יצירת סטודנט חדש

```csharp
using DalFacade.DalApi;
using DalFacade.DO;

// קבל את DAL (Data Access Layer)
IDal dal = DalApi.Factory.Get;

// יצור סטודנט חדש עם כל הפרטים כולל Email
Student newStudent = new Student(
	Id: 123456789,              // תעודת זהות
	Name: "David Cohen",         // שם
	TestId: 1000,               // מזהה הבחינה
	Grade: 95,                  // ציון
	Email: "david@example.com"  // דוא"ל (מזהה נוסף)
);

// הוסף לבסיס הנתונים
int studentId = dal.Student.Create(newStudent);
Console.WriteLine($"Student created with ID: {studentId}");
```

---

## דוגמה 2: קריאת סטודנט

```csharp
// קרא סטודנט לפי ID
Student? student = dal.Student.Read(123456789);

if (student != null)
{
	Console.WriteLine($"Name: {student.Name}");
	Console.WriteLine($"Email: {student.Email}");
	Console.WriteLine($"Grade: {student.Grade}");
}
else
{
	Console.WriteLine("Student not found");
}
```

---

## דוגמה 3: קריאת כל הסטודנטים

```csharp
// קרא את כל הסטודנטים
List<Student?> allStudents = dal.Student.ReadAll();

foreach (var student in allStudents)
{
	if (student != null)
		Console.WriteLine($"{student.Name} - {student.Email}");
}
```

---

## דוגמה 4: חיפוש עם תנאי (Filter)

```csharp
// חיפוש סטודנט לפי שם
Student? foundStudent = dal.Student.Read(s => s.Name == "David");
Console.WriteLine($"Found: {foundStudent?.Email}");

// קבלת כל הסטודנטים שקיבלו ציון מעל 90
List<Student?> topStudents = dal.Student.ReadAll(s => s.Grade >= 90);
Console.WriteLine($"Students with grade >= 90: {topStudents.Count}");

// חיפוש לפי דוא"ל
Student? studentByEmail = dal.Student.Read(s => s.Email == "david@example.com");
Console.WriteLine($"Student: {studentByEmail?.Name}");
```

---

## דוגמה 5: עדכון סטודנט

```csharp
// יצור סטודנט עדכון (Records הם Immutable - צריך ליצור חדש)
Student updatedStudent = new Student(
	Id: 123456789,
	Name: "David Updated",
	TestId: 1001,
	Grade: 98,  // שנה ציון
	Email: "newemail@example.com"  // שנה דוא"ל
);

// שמור את השינויים
dal.Student.Update(updatedStudent);
Console.WriteLine("Student updated successfully!");
```

---

## דוגמה 6: מחיקת סטודנט

```csharp
// מחק סטודנט לפי ID
dal.Student.Delete(123456789);
Console.WriteLine("Student deleted successfully!");
```

---

## דוגמה 7: ניהול בחינות (Test)

```csharp
// יצור בחינה חדשה
Test newTest = new Test(
	Id: 0,                              // 0 = auto-increment
	Subject: Subject.Math,              // תחום
	CreatedAt: DateTime.Now,            // תאריך
	QuestionCount: 10                   // מספר שאלות
);

int testId = dal.Test.Create(newTest);
Console.WriteLine($"Test created with ID: {testId}");

// קרא בחינה
Test? test = dal.Test.Read(testId);
Console.WriteLine($"Test subject: {test?.Subject}");

// קרא את כל הבחינות של אנגלית
List<Test?> englishTests = dal.Test.ReadAll(t => t.Subject == Subject.English);
```

---

## דוגמה 8: ניהול שאלות (Question)

```csharp
// יצור שאלה חדשה
Question newQuestion = new Question(
	Id: 0,                              // auto-increment
	Subject: Subject.Math,
	Text: "What is 2 + 2?",
	Param4: 10  // פרמטר כלשהו
);

int questionId = dal.Question.Create(newQuestion);

// קרא כל שאלות המתמטיקה
List<Question?> mathQuestions = dal.Question.ReadAll(q => q.Subject == Subject.Math);
```

---

## דוגמה 9: ניהול תשובות (Answer)

```csharp
// יצור תשובה נכונה
Answer correctAnswer = new Answer(
	Id: 0,
	QuestionId: questionId,
	Text: "4",
	IsCorrect: true
);
dal.Answer.Create(correctAnswer);

// יצור תשובות שגויות
Answer wrongAnswer1 = new Answer(0, questionId, "3", false);
Answer wrongAnswer2 = new Answer(0, questionId, "5", false);
dal.Answer.Create(wrongAnswer1);
dal.Answer.Create(wrongAnswer2);

// קרא את כל התשובות הנכונות לשאלה
List<Answer?> correctAnswers = dal.Answer.ReadAll(a => a.QuestionId == questionId && a.IsCorrect);
```

---

## דוגמה 10: מעקב בחירות סטודנט (StudentQuestion)

```csharp
// רשום שסטודנט בחר תשובה לשאלה מסוימת
StudentQuestion studentQuestion = new StudentQuestion(
	Id: 0,                      // auto-increment
	StudentId: 123456789,       // סטודנט
	TestId: 1000,              // בחינה
	QuestionId: 1,             // שאלה
	SelectedAnswerId: 101      // התשובה שבחר
);

dal.StudentQuestion.Create(studentQuestion);

// בדוק מה סטודנט בחר בשאלה מסוימת
StudentQuestion? answer = dal.StudentQuestion.Read(sq => 
	sq.StudentId == 123456789 && sq.QuestionId == 1);

Console.WriteLine($"Student selected answer: {answer?.SelectedAnswerId}");
```

---

## דוגמה 11: Error Handling (טיפול בשגיאות)

```csharp
using DalFacade.DO;

try
{
	// נסה ליצור סטודנט עם ID שכבר קיים
	Student dup = new Student(123456789, "Duplicate", 1000, 80, "dup@email.com");
	dal.Student.Create(dup);  // זה כבר קיים!
}
catch (DalAlreadyExistsException ex)
{
	Console.WriteLine($"Error: {ex.Message}");  // "Student with ID 123456789 already exists"
}

try
{
	// נסה לקרוא סטודנט שלא קיים
	Student? notFound = dal.Student.Read(999999999);
	// מחזיר null, לא שורק exception
}
catch (DalDoesNotExistException ex)
{
	Console.WriteLine($"Error: {ex.Message}");
}

try
{
	// נסה למחוק סטודנט שלא קיים
	dal.Student.Delete(999999999);  // ERROR!
}
catch (DalDoesNotExistException ex)
{
	Console.WriteLine($"Error: {ex.Message}");  // "Student with ID 999999999 does not exist"
}
```

---

## דוגמה 12: Logging - קבלת לוגים

```csharp
using Tools;

// כתוב הודעה ללוג
LogManager.WriteToLog(
	projectName: "MyApp",
	funcName: "CreateStudent",
	message: "Successfully created student 123456789"
);

// נקה לוגים ישנים (מעל 2 חודשים)
LogManager.CleanOldLogs();

// הלוגים נשמרים כאן:
// Log/11-2026/30-11-2026.log
// Log/11-2026/29-11-2026.log
// וכו'...
```

---

## דוגמה 13: Singleton Pattern - יש רק מופע אחד

```csharp
// כל קריאה ל-Factory.Get מחזירה את אותו המופע!
IDal dal1 = DalApi.Factory.Get;
IDal dal2 = DalApi.Factory.Get;

// זה אותו מופע
Console.WriteLine(ReferenceEquals(dal1, dal2));  // true ✅

// וגם קבוצות הסטודנטים זהות
dal1.Student.Create(new Student(1, "A", 1, 1, "a@a.com"));
var students = dal2.Student.ReadAll();
Console.WriteLine(students.Count);  // 1 - אנחנו רואים את אותם הנתונים
```

---

## דוגמה 14: Records - Immutability

```csharp
// יצור סטודנט
var student = new Student(123, "David", 1000, 95, "david@email.com");

// ❌ לא יכול לשנות ישירות
// student.Grade = 98;  // COMPILE ERROR!

// ✅ צור עותק חדש עם שינוי
var updatedStudent = student with { Grade = 98 };

Console.WriteLine(student.Grade);         // 95 - הישן לא השתנה
Console.WriteLine(updatedStudent.Grade);  // 98 - החדש יש שינוי
```

---

## דוגמה 15: תפריט ממשתמש - Program.cs

```csharp
static void Main(string[] args)
{
	IDal dal = DalApi.Factory.Get;

	while (true)
	{
		Console.WriteLine("\n=== Main Menu ===");
		Console.WriteLine("1. Add Student");
		Console.WriteLine("2. View Students");
		Console.WriteLine("3. Exit");
		Console.Write("Choose: ");

		switch (Console.ReadLine())
		{
			case "1":
				Console.Write("ID: ");
				int id = int.Parse(Console.ReadLine()!);
				Console.Write("Name: ");
				string name = Console.ReadLine()!;
				Console.Write("Test ID: ");
				int testId = int.Parse(Console.ReadLine()!);
				Console.Write("Grade: ");
				int grade = int.Parse(Console.ReadLine()!);
				Console.Write("Email: ");  // ✨ חדש!
				string email = Console.ReadLine()!;

				var student = new Student(id, name, testId, grade, email);
				dal.Student.Create(student);
				Console.WriteLine("Student added!");
				break;

			case "2":
				var all = dal.Student.ReadAll();
				foreach (var s in all.Where(s => s != null))
					Console.WriteLine($"{s.Name} ({s.Email}) - Grade: {s.Grade}");
				break;

			case "3":
				return;
		}
	}
}
```

---

## דוגמה 16: Initialization - אתחול נתונים דמיים

```csharp
using DalFacade.DalApi;
using DalFacade.DO;

public static void InitializeWithSampleData()
{
	var dal = DalApi.Factory.Get;

	// 1. יצור סטודנטים
	var students = new[]
	{
		new Student(111111111, "Reuven", 1000, 85, "reuven@example.com"),
		new Student(222222222, "Shimon", 1000, 90, "shimon@example.com"),
		new Student(333333333, "Levi", 1001, 78, "levi@example.com"),
	};

	foreach (var s in students)
		dal.Student.Create(s);

	// 2. יצור בחינה
	var test = new Test(0, Subject.Math, DateTime.Now, 5);
	int testId = dal.Test.Create(test);

	// 3. יצור שאלות ותשובות
	for (int i = 1; i <= 5; i++)
	{
		var question = new Question(0, Subject.Math, $"Question {i}?", i * 10);
		int qId = dal.Question.Create(question);

		// תשובה נכונה
		var correct = new Answer(0, qId, $"Answer {i}", true);
		dal.Answer.Create(correct);

		// תשובות שגויות
		for (int j = 1; j <= 2; j++)
		{
			var wrong = new Answer(0, qId, $"Wrong {j}", false);
			dal.Answer.Create(wrong);
		}
	}

	Console.WriteLine("Sample data initialized!");
}
```

---

## 🎓 טיפים וטריקים

### 1️⃣ שימוש ב-LINQ

```csharp
// חפש את הציון הגבוה ביותר
var topGrade = dal.Student.ReadAll()
	.Where(s => s != null)
	.Max(s => s!.Grade);

// קבל סטודנטים על פי דרגה
var sorted = dal.Student.ReadAll()
	.Where(s => s != null)
	.OrderByDescending(s => s!.Grade)
	.ToList();

// קבץ לפי בחינה
var byTest = dal.Student.ReadAll()
	.Where(s => s != null)
	.GroupBy(s => s!.TestId)
	.ToList();
```

### 2️⃣ Null Handling

```csharp
// יש סכנה מ-null!
Student? student = dal.Student.Read(123);
// Console.WriteLine(student.Name);  // ❌ NullReferenceException!

// ✅ בדוק תחילה
if (student != null)
	Console.WriteLine(student.Name);

// ✅ או השתמש ב-?
Console.WriteLine(student?.Name);  // null safely
```

### 3️⃣ Validation

```csharp
// בדוק תקינות לפני יצירה
if (string.IsNullOrEmpty(email) || !email.Contains("@"))
{
	Console.WriteLine("Invalid email!");
	return;
}

if (grade < 0 || grade > 100)
{
	Console.WriteLine("Grade must be 0-100!");
	return;
}

// רק אז צור
var student = new Student(id, name, testId, grade, email);
dal.Student.Create(student);
```

### 4️⃣ Exception Handling Best Practice

```csharp
try
{
	dal.Student.Create(student);
}
catch (DalAlreadyExistsException)
{
	Console.WriteLine("This ID already exists. Try another ID.");
}
catch (Exception ex)
{
	Console.WriteLine($"Unexpected error: {ex.Message}");
	LogManager.WriteToLog("MyApp", "Create", $"Error: {ex.Message}");
}
```

---

**עודכן ב-30.11.2026** ✨

