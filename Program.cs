using HTDarsi2;

// Rectangle rectangle = new()
// {
//     width=5,
//     height=4
// };
// Console.WriteLine($"Masohat {rectangle.GetArea()}");
// Console.WriteLine($"Perimetr {rectangle.GetPerimeter()}");



// User user = new()
// {
//     FirstName=Console.ReadLine(),
//     LastName=Console.ReadLine(),
//     UserName=Console.ReadLine(),
//     Password=Console.ReadLine()
// };
// user.Login("sd", "s");
// Console.WriteLine(user.GetFullInfo());
// user.Logout();
// Console.WriteLine(user.GetFullInfo());

// Author author=new Author("Abdumubin", 18, "Tojikiston");
// author.Introduce();

Country country=new Country("Tajikistan", "Dushanbe", 9537645, "Tajik");
System.Console.WriteLine(@$"Capital:  {country.GetCapital()}
Population: {country.GetPopulation()}
Official Language: {country.GetOfficialLanguage()}");