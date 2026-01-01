using System.Collections.Generic;
// 1. SQLiteを使うための呪文
using Microsoft.Data.Sqlite;

Console.WriteLine("Welcome to the Age Calculator (DB Edition)!");

// データベースファイルの場所
string connectionString = "Data Source=age_data.db";

// 2. アプリ起動時に「テーブル（表）」があるか確認し、なければ作る
InitializeDatabase();

List<int> ageHistory = new List<int>();

while (true)
{
    Console.WriteLine("\n----------------------------------");
    Console.WriteLine("Enter birth year (or type 'exit'):");
    
    string? input = Console.ReadLine();

    if (input == "exit") break;

    int birthYear;
    bool isSuccess = int.TryParse(input, out birthYear);

    if (isSuccess)
    {
        int age = CalculateAge(birthYear);
        Console.WriteLine("You are " + age + " years old.");
        ageHistory.Add(age);

        // 3. データベースに保存！
        SaveToDatabase(birthYear, age);
    }
    else
    {
        Console.WriteLine("Invalid number. Try again.");
    }
}

ShowResults(ageHistory);

// ----------------------------------------------------
// Methods
// ----------------------------------------------------

int CalculateAge(int year)
{
    return 2025 - year;
}

void ShowResults(List<int> history)
{
    Console.WriteLine("\n=== Session Summary ===");
    Console.WriteLine("You calculated " + history.Count + " people.");
    Console.WriteLine("Goodbye!");
}

// ★ DBの初期設定をするメソッド
void InitializeDatabase()
{
    // 接続を開く
    using (var connection = new SqliteConnection(connectionString))
    {
        connection.Open();

        // SQLコマンド：テーブルを作成する（もし無ければ）
        // id: 通し番号, year: 生まれた年, age: 年齢, created_at: 登録日時
        var command = connection.CreateCommand();
        command.CommandText = 
        @"
            CREATE TABLE IF NOT EXISTS history (
                id INTEGER PRIMARY KEY AUTOINCREMENT,
                year INTEGER,
                age INTEGER,
                created_at TEXT
            );
        ";
        command.ExecuteNonQuery();
    }
}

// ★ DBにデータを保存するメソッド
void SaveToDatabase(int year, int age)
{
    using (var connection = new SqliteConnection(connectionString))
    {
        connection.Open();

        var command = connection.CreateCommand();
        // SQLコマンド：データを挿入する (INSERT)
        command.CommandText = 
        @"
            INSERT INTO history (year, age, created_at)
            VALUES ($year, $age, $date);
        ";
        
        // データのセット（SQLインジェクション対策というセキュリティ技です）
        command.Parameters.AddWithValue("$year", year);
        command.Parameters.AddWithValue("$age", age);
        command.Parameters.AddWithValue("$date", DateTime.Now.ToString());

        command.ExecuteNonQuery();
        Console.WriteLine(">> Saved to Database (age_data.db)");
    }
}