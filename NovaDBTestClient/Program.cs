using Demo.Data.Projects;
using XCode.DataAccessLayer;

Console.WriteLine("Hello, World!");
String connStr = "Server=127.0.0.1;Port=3306;Database=sys;Uid=root;Pwd=root";
DAL.AddConnStr("Zero", connStr, null, "NovaDb");
var dd = Product.FindAll();
Console.WriteLine(dd.Count);
Console.ReadLine();