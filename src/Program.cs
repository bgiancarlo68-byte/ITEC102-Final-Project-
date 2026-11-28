using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

class Student
{
    public string ID;
    public string Name;
    public string Section;

    public Student(string id, string name, string section)
    {
        ID = id;
        Name = name;
        Section = section;
    }
}

class Instructor
{
    public string Name;
    public string Password;

    public Instructor(string name, string password)
    {
        Name = name;
        Password = password;
    }
}

class AttendanceRecord
{
    public string StudentID;
    public string Section;
    public string Date;
    public string Subject;
    public string ClassTime;
    public string LoginTime;
    public string Status;
    public string MarkedBy;

    public AttendanceRecord(
        string studentID,
        string section,
        string date,
        string subject,
        string classTime,
        string loginTime,
        string status,
        string markedBy)
    {
        StudentID = studentID;
        Section = section;
        Date = date;
        Subject = subject;
        ClassTime = classTime;
        LoginTime = loginTime;
        Status = status;
        MarkedBy = markedBy;
    }
}

class ClassSlot
{
    public string Subject;
    public TimeSpan Start;
    public TimeSpan End;

    public ClassSlot(string subject, int startHour, int startMinute,
                     int endHour, int endMinute)
    {
        Subject = subject;
        Start = new TimeSpan(startHour, startMinute, 0);
        End = new TimeSpan(endHour, endMinute, 0);
    }
}

class Program
{
    static List<Student> students = new List<Student>();
    static List<Instructor> instructors = new List<Instructor>();
    static List<AttendanceRecord> records = new List<AttendanceRecord>();

    static string[] sections =
    {
        "BSCS 1A",
        "BSCS 1B",
        "BSINFO 1A",
        "BSINFO 1B",
        "BSINFO 1C",
        "BSINFO 1D"
    };

    static int earlyLoginMinutes = 10;
    static int graceMinutes = 15;

    static void Main()
    {
        LoadData();

        bool running = true;

        while (running)
        {
            Console.Clear();

            Console.WriteLine("======================================");
            Console.WriteLine(" STUDENT ATTENDANCE MONITORING SYSTEM");
            Console.WriteLine("======================================");
            Console.WriteLine(DateTime.Now.ToString("MMMM dd, yyyy - hh:mm tt"));
            Console.WriteLine("--------------------------------------");
            Console.WriteLine("1. Register Student");
            Console.WriteLine("2. Register Instructor");
            Console.WriteLine("3. Instructor Login");
            Console.WriteLine("4. Student Self Check-in");
            Console.WriteLine("5. View All Students");
            Console.WriteLine("6. Search Student");
            Console.WriteLine("7. View Attendance Sheets");
            Console.WriteLine("8. Attendance Summary");
            Console.WriteLine("9. Export Attendance to CSV");
            Console.WriteLine("0. Exit");
            Console.WriteLine("--------------------------------------");
            Console.Write("Choose an option: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    RegisterStudent();
                    break;

                case "2":
                    RegisterInstructor();
                    break;

                case "3":
                    InstructorLogin();
                    break;

                case "4":
                    StudentCheckIn();
                    break;

                case "5":
                    ViewStudents();
                    break;

                case "6":
                    SearchStudent();
                    break;

                case "7":
                    ViewAttendance();
                    break;

                case "8":
                    AttendanceSummary();
                    break;

                case "9":
                    ExportCSV();
                    break;

                case "0":
                    SaveData();
                    running = false;
                    Console.WriteLine("Data saved. Goodbye!");
                    break;

                default:
                    Console.WriteLine("Invalid option.");
                    Pause();
                    break;
            }
        }
    }

    // ======================================
    // SECTION SELECTION
    // ======================================

    static string SelectSection()
    {
        Console.WriteLine("\nSELECT SECTION");

        for (int i = 0; i < sections.Length; i++)
        {
            Console.WriteLine((i + 1) + ". " + sections[i]);
        }

        Console.Write("Enter section number: ");

        int choice;

        if (!int.TryParse(Console.ReadLine(), out choice))
        {
            Console.WriteLine("Invalid section.");
            return "";
        }

        if (choice < 1 || choice > sections.Length)
        {
            Console.WriteLine("Invalid section.");
            return "";
        }

        return sections[choice - 1];
    }

    // ======================================
    // STUDENT REGISTRATION
    // ======================================

    static void RegisterStudent()
    {
        Console.Clear();
        Console.WriteLine("=== REGISTER STUDENT ===");

        Console.Write("Student ID: ");
        string id = Console.ReadLine().Trim();

        if (id == "")
        {
            Console.WriteLine("Student ID is required.");
            Pause();
            return;
        }

        if (FindStudent(id) != null)
        {
            Console.WriteLine("Student ID already exists.");
            Pause();
            return;
        }

        Console.Write("Student Name: ");
        string name = Console.ReadLine().Trim();

        if (name == "")
        {
            Console.WriteLine("Student name is required.");
            Pause();
            return;
        }

        string section = SelectSection();

        if (section == "")
        {
            Pause();
            return;
        }

        students.Add(new Student(id, name, section));

        SaveData();

        Console.WriteLine("\nStudent registered successfully!");
        Console.WriteLine("Assigned Section: " + section);

        Pause();
    }

    // ======================================
    // INSTRUCTOR REGISTRATION
    // ======================================

    static void RegisterInstructor()
    {
        Console.Clear();
        Console.WriteLine("=== REGISTER INSTRUCTOR ===");

        Console.Write("Instructor Name: ");
        string name = Console.ReadLine().Trim();

        if (name == "")
        {
            Console.WriteLine("Instructor name is required.");
            Pause();
            return;
        }

        for (int i = 0; i < instructors.Count; i++)
        {
            if (instructors[i].Name.ToLower() == name.ToLower())
            {
                Console.WriteLine("Instructor is already registered.");
                Pause();
                return;
            }
        }

        Console.Write("Create Password: ");
        string password = Console.ReadLine();

        if (password == "")
        {
            Console.WriteLine("Password is required.");
            Pause();
            return;
        }

        instructors.Add(new Instructor(name, password));

        SaveData();

        Console.WriteLine("\nInstructor registered successfully!");

        Pause();
    }

    // ======================================
    // INSTRUCTOR LOGIN
    // ======================================

    static void InstructorLogin()
    {
        Console.Clear();
        Console.WriteLine("=== INSTRUCTOR LOGIN ===");

        Console.Write("Instructor Name: ");
        string name = Console.ReadLine().Trim();

        Console.Write("Password: ");
        string password = Console.ReadLine();

        Instructor loggedIn = null;

        for (int i = 0; i < instructors.Count; i++)
        {
            if (instructors[i].Name.ToLower() == name.ToLower()
                && instructors[i].Password == password)
            {
                loggedIn = instructors[i];
                break;
            }
        }

        if (loggedIn == null)
        {
            Console.WriteLine("\nInvalid name or password.");
            Pause();
            return;
        }

        Console.WriteLine("\nWelcome, " + loggedIn.Name + "!");

        ManageAttendance(loggedIn.Name);
    }

    // ======================================
    // INSTRUCTOR ATTENDANCE
    // ======================================

    static void ManageAttendance(string instructorName)
    {
        Console.WriteLine("\n=== MANAGE ATTENDANCE ===");

        string section = SelectSection();

        if (section == "")
        {
            Pause();
            return;
        }

        Console.Write("Enter Subject Code: ");
        string subject = Console.ReadLine().Trim().ToUpper();

        if (subject == "")
        {
            Console.WriteLine("Subject code is required.");
            Pause();
            return;
        }

        List<Student> classStudents = new List<Student>();

        for (int i = 0; i < students.Count; i++)
        {
            if (students[i].Section == section)
            {
                classStudents.Add(students[i]);
            }
        }

        if (classStudents.Count == 0)
        {
            Console.WriteLine("No students registered in this section.");
            Pause();
            return;
        }

        string date = DateTime.Now.ToString("yyyy-MM-dd");
        string classTime = DateTime.Now.ToString("HH:mm");

        Console.WriteLine("\nSECTION: " + section);
        Console.WriteLine("SUBJECT: " + subject);
        Console.WriteLine("DATE: " + date);
        Console.WriteLine("--------------------------------------");
        Console.WriteLine("P = Present");
        Console.WriteLine("L = Late");
        Console.WriteLine("A = Absent");
        Console.WriteLine("S = Skip");
        Console.WriteLine("--------------------------------------");

        for (int i = 0; i < classStudents.Count; i++)
        {
            Student student = classStudents[i];

            Console.Write("\n" + student.ID + " - " + student.Name);
            Console.Write(" : ");

            string mark = Console.ReadLine().Trim().ToUpper();

            if (mark == "S" || mark == "")
            {
                continue;
            }

            if (mark != "P" && mark != "L" && mark != "A")
            {
                Console.WriteLine("Invalid attendance status.");
                continue;
            }

            string status = "";

            if (mark == "P")
                status = "Present";
            else if (mark == "L")
                status = "Late";
            else
                status = "Absent";

            AttendanceRecord existing = FindRecord(
                student.ID, date, section, subject);

            string loginTime = "--";

            if (mark == "P" || mark == "L")
            {
                loginTime = DateTime.Now.ToString("hh:mm:ss tt");
            }

            if (existing == null)
            {
                records.Add(new AttendanceRecord(
                    student.ID,
                    section,
                    date,
                    subject,
                    classTime,
                    loginTime,
                    status,
                    instructorName
                ));
            }
            else
            {
                existing.Status = status;
                existing.LoginTime = loginTime;
                existing.MarkedBy = instructorName;
            }

            SaveData();

            Console.WriteLine("Recorded: " + status);
        }

        Console.WriteLine("\nAttendance session completed.");

        Pause();
    }

    // ======================================
    // STUDENT SELF CHECK-IN
    // ======================================

    static void StudentCheckIn()
    {
        Console.Clear();
        Console.WriteLine("=== STUDENT SELF CHECK-IN ===");

        Console.Write("Enter Student ID: ");
        string id = Console.ReadLine().Trim();

        Student student = FindStudent(id);

        if (student == null)
        {
            Console.WriteLine("Student not found.");
            Pause();
            return;
        }

        Console.WriteLine("\nWelcome, " + student.Name + "!");
        Console.WriteLine("Section: " + student.Section);

        // Automatic schedule detection is currently
        // available only for BSCS 1B.

        if (student.Section != "BSCS 1B")
        {
            Console.WriteLine("\nThe timetable for this section has not been added yet.");
            Console.WriteLine("Please ask your instructor to record your attendance.");
            Pause();
            return;
        }

        DateTime now = DateTime.Now;

        List<ClassSlot> todayClasses = GetTodaySchedule();

        ClassSlot currentClass = null;

        for (int i = 0; i < todayClasses.Count; i++)
        {
            DateTime start = now.Date.Add(todayClasses[i].Start);

            DateTime openTime = start.AddMinutes(-earlyLoginMinutes);
            DateTime closeTime = start.AddMinutes(graceMinutes);

            if (now >= openTime && now <= closeTime)
            {
                currentClass = todayClasses[i];
                break;
            }
        }

        if (currentClass == null)
        {
            Console.WriteLine("\nNo class is currently open for check-in.");
            Console.WriteLine("Check-in opens 10 minutes before class.");
            Console.WriteLine("Check-in closes 15 minutes after class starts.");
            Pause();
            return;
        }

        string date = now.ToString("yyyy-MM-dd");

        AttendanceRecord existing = FindRecord(
            student.ID,
            date,
            student.Section,
            currentClass.Subject
        );

        if (existing != null)
        {
            Console.WriteLine("\nYou already have an attendance record.");
            Console.WriteLine("Status: " + existing.Status);
            Console.WriteLine("Login Time: " + existing.LoginTime);
            Pause();
            return;
        }

        DateTime classStart = now.Date.Add(currentClass.Start);

        string status;

        if (now <= classStart)
            status = "Present";
        else
            status = "Late";

        records.Add(new AttendanceRecord(
            student.ID,
            student.Section,
            date,
            currentClass.Subject,
            currentClass.Start.ToString(@"hh\:mm"),
            now.ToString("hh:mm:ss tt"),
            status,
            "Student Self Check-in"
        ));

        SaveData();

        Console.WriteLine("\nCheck-in successful!");
        Console.WriteLine("Subject: " + currentClass.Subject);
        Console.WriteLine("Status: " + status);

        Pause();
    }

    // ======================================
    // BSCS 1B SCHEDULE
    // ======================================

    static List<ClassSlot> GetTodaySchedule()
    {
        List<ClassSlot> today = new List<ClassSlot>();

        switch (DateTime.Now.DayOfWeek)
        {
            case DayOfWeek.Monday:
                today.Add(new ClassSlot("ITEC 101", 8, 0, 9, 0));
                today.Add(new ClassSlot("GEC 102", 10, 0, 12, 0));
                today.Add(new ClassSlot("ITEC 102", 13, 0, 14, 0));
                today.Add(new ClassSlot("PI 100", 15, 0, 16, 0));
                break;

            case DayOfWeek.Tuesday:
                today.Add(new ClassSlot("GEC 102", 10, 0, 11, 0));
                today.Add(new ClassSlot("KOMFIL", 12, 0, 13, 0));
                today.Add(new ClassSlot("GEC 101", 13, 0, 15, 0));
                today.Add(new ClassSlot("ITEC 102", 15, 0, 16, 0));
                break;

            case DayOfWeek.Wednesday:
                today.Add(new ClassSlot("ITEC 101", 8, 0, 9, 0));
                today.Add(new ClassSlot("GEC 101", 9, 0, 10, 0));
                today.Add(new ClassSlot("PATHFIT", 10, 0, 12, 0));
                today.Add(new ClassSlot("ITEC 102", 13, 0, 16, 0));
                today.Add(new ClassSlot("ITEC 101", 16, 0, 17, 0));
                break;

            case DayOfWeek.Thursday:
                today.Add(new ClassSlot("KOMFIL", 10, 0, 12, 0));
                today.Add(new ClassSlot("PI 100", 13, 0, 15, 0));
                break;
        }

        return today;
    }

    // ======================================
    // VIEW ALL STUDENTS
    // ======================================

    static void ViewStudents()
    {
        Console.Clear();
        Console.WriteLine("=== REGISTERED STUDENTS ===");

        if (students.Count == 0)
        {
            Console.WriteLine("No registered students.");
        }

        for (int i = 0; i < students.Count; i++)
        {
            Console.WriteLine(
                students[i].ID + " | " +
                students[i].Name + " | " +
                students[i].Section
            );
        }

        Pause();
    }

    // ======================================
    // SEARCH STUDENT
    // ======================================

    static void SearchStudent()
    {
        Console.Clear();
        Console.WriteLine("=== SEARCH STUDENT ===");

        Console.Write("Enter Student ID: ");
        string id = Console.ReadLine().Trim();

        Student student = FindStudent(id);

        if (student == null)
        {
            Console.WriteLine("Student not found.");
            Pause();
            return;
        }

        Console.WriteLine("\nStudent ID: " + student.ID);
        Console.WriteLine("Name: " + student.Name);
        Console.WriteLine("Section: " + student.Section);

        Console.WriteLine("\nATTENDANCE HISTORY");

        bool found = false;

        for (int i = 0; i < records.Count; i++)
        {
            if (records[i].StudentID == student.ID)
            {
                found = true;

                Console.WriteLine(
                    records[i].Date + " | " +
                    records[i].Subject + " | " +
                    records[i].LoginTime + " | " +
                    records[i].Status
                );
            }
        }

        if (!found)
        {
            Console.WriteLine("No attendance records found.");
        }

        Pause();
    }

    // ======================================
    // VIEW ATTENDANCE SHEETS
    // ======================================

    static void ViewAttendance()
    {
        Console.Clear();
        Console.WriteLine("=== ATTENDANCE SHEETS ===");

        Console.WriteLine("1. View All Records");
        Console.WriteLine("2. Filter by Section and Subject");
        Console.Write("Choose: ");

        string choice = Console.ReadLine();

        string section = "";
        string subject = "";

        if (choice == "2")
        {
            section = SelectSection();

            if (section == "")
            {
                Pause();
                return;
            }

            Console.Write("Enter Subject Code: ");
            subject = Console.ReadLine().Trim().ToUpper();
        }
        else if (choice != "1")
        {
            Console.WriteLine("Invalid option.");
            Pause();
            return;
        }

        Console.WriteLine("\nDATE | SECTION | SUBJECT | STUDENT ID | LOGIN TIME | STATUS");

        bool found = false;

        for (int i = 0; i < records.Count; i++)
        {
            AttendanceRecord r = records[i];

            if (choice == "2")
            {
                if (r.Section != section || r.Subject != subject)
                {
                    continue;
                }
            }

            found = true;

            Console.WriteLine(
                r.Date + " | " +
                r.Section + " | " +
                r.Subject + " | " +
                r.StudentID + " | " +
                r.LoginTime + " | " +
                r.Status
            );
        }

        if (!found)
        {
            Console.WriteLine("No matching attendance records.");
        }

        Pause();
    }

    // ======================================
    // ATTENDANCE SUMMARY
    // ======================================

    static void AttendanceSummary()
    {
        Console.Clear();
        Console.WriteLine("=== ATTENDANCE SUMMARY ===");

        int present = 0;
        int late = 0;
        int absent = 0;

        for (int i = 0; i < records.Count; i++)
        {
            if (records[i].Status == "Present")
                present++;
            else if (records[i].Status == "Late")
                late++;
            else if (records[i].Status == "Absent")
                absent++;
        }

        Console.WriteLine("Registered Students: " + students.Count);
        Console.WriteLine("Total Attendance Records: " + records.Count);
        Console.WriteLine("Present: " + present);
        Console.WriteLine("Late: " + late);
        Console.WriteLine("Absent: " + absent);

        Console.WriteLine("\nPER-STUDENT SUMMARY");

        for (int i = 0; i < students.Count; i++)
        {
            int studentPresent = 0;
            int studentLate = 0;
            int studentAbsent = 0;

            for (int j = 0; j < records.Count; j++)
            {
                if (records[j].StudentID == students[i].ID)
                {
                    if (records[j].Status == "Present")
                        studentPresent++;
                    else if (records[j].Status == "Late")
                        studentLate++;
                    else if (records[j].Status == "Absent")
                        studentAbsent++;
                }
            }

            Console.WriteLine(
                students[i].Name +
                " | Present: " + studentPresent +
                " | Late: " + studentLate +
                " | Absent: " + studentAbsent
            );
        }

        Pause();
    }

    // ======================================
    // CSV EXPORT
    // ======================================

    static void ExportCSV()
    {
        Console.Clear();
        Console.WriteLine("=== EXPORT ATTENDANCE TO CSV ===");

        if (records.Count == 0)
        {
            Console.WriteLine("No attendance records to export.");
            Pause();
            return;
        }

        Console.Write("Enter file name: ");
        string fileName = Console.ReadLine().Trim();

        if (fileName == "")
        {
            Console.WriteLine("File name is required.");
            Pause();
            return;
        }

        if (!fileName.EndsWith(".csv"))
        {
            fileName += ".csv";
        }

        List<string> lines = new List<string>();

        lines.Add("Student ID,Student Name,Section,Date,Subject,Class Time,Login Time,Status,Marked By");

        for (int i = 0; i < records.Count; i++)
        {
            AttendanceRecord r = records[i];
            Student student = FindStudent(r.StudentID);

            string studentName = "";

            if (student != null)
                studentName = student.Name;

            lines.Add(
                CSVValue(r.StudentID) + "," +
                CSVValue(studentName) + "," +
                CSVValue(r.Section) + "," +
                CSVValue(r.Date) + "," +
                CSVValue(r.Subject) + "," +
                CSVValue(r.ClassTime) + "," +
                CSVValue(r.LoginTime) + "," +
                CSVValue(r.Status) + "," +
                CSVValue(r.MarkedBy)
            );
        }

        string path = Path.Combine(
            Environment.CurrentDirectory,
            fileName
        );

        File.WriteAllLines(path, lines);

        Console.WriteLine("\nCSV file exported successfully!");
        Console.WriteLine("Location: " + path);

        Pause();
    }

    static string CSVValue(string value)
    {
        return "\"" + value.Replace("\"", "\"\"") + "\"";
    }

    // ======================================
    // FIND STUDENT
    // ======================================

    static Student FindStudent(string id)
    {
        for (int i = 0; i < students.Count; i++)
        {
            if (students[i].ID.ToLower() == id.ToLower())
            {
                return students[i];
            }
        }

        return null;
    }

    // ======================================
    // FIND ATTENDANCE RECORD
    // ======================================

    static AttendanceRecord FindRecord(
        string studentID,
        string date,
        string section,
        string subject)
    {
        for (int i = 0; i < records.Count; i++)
        {
            AttendanceRecord r = records[i];

            if (r.StudentID == studentID &&
                r.Date == date &&
                r.Section == section &&
                r.Subject == subject)
            {
                return r;
            }
        }

        return null;
    }

    // ======================================
    // SAVE DATA
    // ======================================

    static void SaveData()
    {
        List<string> studentLines = new List<string>();
        List<string> instructorLines = new List<string>();
        List<string> attendanceLines = new List<string>();

        for (int i = 0; i < students.Count; i++)
        {
            studentLines.Add(
                Clean(students[i].ID) + "|" +
                Clean(students[i].Name) + "|" +
                Clean(students[i].Section)
            );
        }

        for (int i = 0; i < instructors.Count; i++)
        {
            instructorLines.Add(
                Clean(instructors[i].Name) + "|" +
                Clean(instructors[i].Password)
            );
        }

        for (int i = 0; i < records.Count; i++)
        {
            AttendanceRecord r = records[i];

            attendanceLines.Add(
                Clean(r.StudentID) + "|" +
                Clean(r.Section) + "|" +
                Clean(r.Date) + "|" +
                Clean(r.Subject) + "|" +
                Clean(r.ClassTime) + "|" +
                Clean(r.LoginTime) + "|" +
                Clean(r.Status) + "|" +
                Clean(r.MarkedBy)
            );
        }

        File.WriteAllLines("students.txt", studentLines);
        File.WriteAllLines("instructors.txt", instructorLines);
        File.WriteAllLines("attendance.txt", attendanceLines);
    }

    // ======================================
    // LOAD DATA
    // ======================================

    static void LoadData()
    {
        if (File.Exists("students.txt"))
        {
            string[] lines = File.ReadAllLines("students.txt");

            for (int i = 0; i < lines.Length; i++)
            {
                string[] parts = lines[i].Split('|');

                if (parts.Length == 3)
                {
                    students.Add(new Student(
                        parts[0], parts[1], parts[2]
                    ));
                }
            }
        }

        if (File.Exists("instructors.txt"))
        {
            string[] lines = File.ReadAllLines("instructors.txt");

            for (int i = 0; i < lines.Length; i++)
            {
                string[] parts = lines[i].Split('|');

                if (parts.Length == 2)
                {
                    instructors.Add(new Instructor(
                        parts[0], parts[1]
                    ));
                }
            }
        }

        if (File.Exists("attendance.txt"))
        {
            string[] lines = File.ReadAllLines("attendance.txt");

            for (int i = 0; i < lines.Length; i++)
            {
                string[] parts = lines[i].Split('|');

                if (parts.Length == 8)
                {
                    records.Add(new AttendanceRecord(
                        parts[0],
                        parts[1],
                        parts[2],
                        parts[3],
                        parts[4],
                        parts[5],
                        parts[6],
                        parts[7]
                    ));
                }
            }
        }
    }

    static string Clean(string value)
    {
        return value.Replace("|", "/")
                    .Replace("\n", " ")
                    .Replace("\r", " ");
    }

    // ======================================
    // PAUSE
    // ======================================

    static void Pause()
    {
        Console.WriteLine("\nPress Enter to continue...");
        Console.ReadLine();
    }
}
