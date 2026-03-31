using Demo.Data.Projects;
using XCode.DataAccessLayer;
using XCode.Membership;

Console.WriteLine("Hello, World!");
String connStr = "Server=127.0.0.1;Port=3306;Database=sys;Uid=root;Pwd=root";
DAL.AddConnStr("Zero", connStr, null, "NovaDb");
DAL.AddConnStr("Log", connStr, null, "NovaDb");
DAL.AddConnStr("Membership", connStr, null, "NovaDb");

var dal = DAL.Create("Zero");
Role.Meta.Session.InitData();
var count = Role.Meta.Count;
var dd =Role.FindAll();
Console.WriteLine(count);
Console.ReadLine();