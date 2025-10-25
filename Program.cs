
using System.Data;
using Npgsql;



string stringConnection = "Host=localhost;Port=5432;Username=postgres;Password=1zz4tull0_;Database=firstProject";
var service = new ApartmentService(stringConnection);
service.CreateTable();
while (true)
{
      Console.Write(@"
1. Add new apartment
2. Delete apartment
3. Update price
4. Show by area
5. Show all apartments
6. Exit
Choose option: ");

      int option = Convert.ToInt32(Console.ReadLine());

      if (option == 1) service.Insert();
      else if (option == 2) service.Delete();
      else if (option == 3) service.Update();
      else if (option == 4) service.ShowByArea();
      else if (option == 5) service.ShowAll();
      else if (option == 6) break;
}


// public class Apartment
// {
//       public decimal Area { get; set; }
//       public int Floor { get; set; }
//       public int Room { get; set; }
//       public decimal Price { get; set; }
//       public int RoomNumber { get; set; }
// }

public class ApartmentService
{
      private string _connectionString;

      // public ApartmentService() { }
      public ApartmentService(string connectionString)
      {
            _connectionString = connectionString;
      }
      public void CreateTable()
      {
            using var connection = new NpgsqlConnection(_connectionString);
            connection.Open();
            string createQuery = @"
                CREATE TABLE IF NOT EXISTS apartment(
                    id SERIAL PRIMARY KEY,
                    area DECIMAL,
                    floor INT,
                    room INT,
                    price DECIMAL,
                    roomNumber INT
                );
            ";
            using var command = new NpgsqlCommand(createQuery, connection);
            command.ExecuteNonQuery();
      }

      public void Insert()
      {
            using var connection = new NpgsqlConnection(_connectionString);
            connection.Open();

            Console.WriteLine("Enter area:");
            decimal area = Convert.ToDecimal(Console.ReadLine());

            Console.WriteLine("Enter floor:");
            int floor = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Enter rooms:");
            int room = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Enter price:");
            decimal price = Convert.ToDecimal(Console.ReadLine());

            Console.WriteLine("Enter number of the room:");
            int roomNumber = Convert.ToInt32(Console.ReadLine());

            string insertQuery = $@"
                INSERT INTO apartment(area, floor, room, price, roomNumber)
                VALUES ({area}, {floor}, {room}, {price}, {roomNumber})
            ";
            using var command = new NpgsqlCommand(insertQuery, connection);
            command.ExecuteNonQuery();
      }

      public void Delete()
      {
            using var connection = new NpgsqlConnection(_connectionString);
            connection.Open();

            Console.WriteLine("Enter number of the room you're gonna delete:");
            int roomNumber = Convert.ToInt32(Console.ReadLine());

            string deleteQuery = $"DELETE FROM apartment WHERE roomNumber = {roomNumber}";
            using var command = new NpgsqlCommand(deleteQuery, connection);
            command.ExecuteNonQuery();
      }

      public void Update()
      {
            using var connection = new NpgsqlConnection(_connectionString);
            connection.Open();

            Console.WriteLine("Enter number of the room you're gonna change its price:");
            int roomNumber = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter new price:");
            decimal price = Convert.ToDecimal(Console.ReadLine());

            string updateQuery = $"UPDATE apartment SET price = {price} WHERE roomNumber = {roomNumber}";
            using var command = new NpgsqlCommand(updateQuery, connection);
            command.ExecuteNonQuery();
      }

      public void ShowByArea()
      {
            using var connection = new NpgsqlConnection(_connectionString);
            connection.Open();

            Console.Write(@"
Choose an option
1. area < 48
2. area is between 48 - 60
3. area is between 60 - 70
4. area > 70
---------------------------------------
Enter a number:
");

            int a = Convert.ToInt32(Console.ReadLine());
            string query = "";
            if (a == 1)
            {
                  query = @"
                        SELECT *
                        FROM apartment
                        WHERE area < 48;
                  ";
            }
            else if (a == 2)
            {
                  query = @"
                        SELECT *
                        FROM apartment
                        WHERE area BETWEEN 48 AND 60;
                  ";
            }
            else if(a == 3)
            {
                  query = @"
                        SELECT *
                        FROM apartment
                        WHERE area BETWEEN 60 AND 70;
                  ";
            }
            else if(a == 4)
            {
                  query = @"
                        SELECT *
                        FROM apartment
                        WHERE area > 70;
                  ";
            }

            using var command = new NpgsqlCommand(query, connection);
            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                  Console.WriteLine($"ID: {reader["id"]}, Area: {reader["area"]}, Floor: {reader["floor"]}, Room: {reader["room"]}, Price: {reader["price"]}, RoomNumber: {reader["roomNumber"]}");
            }
      }

      public void ShowAll()
      {
            using var connection = new NpgsqlConnection(_connectionString);
            connection.Open();

            const string commandText = "SELECT * FROM apartment";
            DataSet dataSet = new DataSet();
            NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(commandText, connection);
            adapter.Fill(dataSet);

            DataTable table = dataSet.Tables[0];

            foreach (DataColumn item in table.Columns)
            {
                  Console.Write($"{item}\t");
            }
            Console.WriteLine();
            Console.WriteLine("---------------------------------------------------");

            foreach (DataRow item in table.Rows)
            {
                  var cells = item.ItemArray;
                  foreach (var cell in cells)
                  {
                        Console.Write($"{cell}\t");
                  }
                  Console.WriteLine();
            }
      }
}
