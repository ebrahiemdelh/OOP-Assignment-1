// Part 1: A1:
/*
 * class is a reference type that can contain fields, properties, methods, and events. It is used to create objects that can have state and behavior.
 * Ex: public class MyClass { public int MyProperty { get; set; } } // This is a class with a property.
 * struct is a value type that can contain fields, properties, methods, and events. It is used to create lightweight objects that do not require inheritance or polymorphism.
 * Ex: public struct MyStruct { public int MyField; } // This is a struct with a field.
 */
// Part 1: A2:
/*
 * private access modifier: The member is accessible only within the class or struct in which it is declared.
 * Ex: private int @private; // This variable can only be accessed within the class it is declared in.
 * public access modifier: The member is accessible from any other code in the same assembly or another assembly that references it.
 * Ex: public int @public; // This variable can be accessed from anywhere in the code.
 */
// Part 1: A3:
/*
Click Create a new project
Choose Class Library
Select target framework (.NET 8 / .NET 6 / etc.)
Click Create
Add a new class to the project (e.g., MyClass.cs)
BUild the project to generate the DLL file
Right-click on the project in the Solution Explorer and select project reference
select class library project and click OK
*/
// Part 1: A4:
/*
 * A class library is a compiled .dll file that contains reusable classes, methods, and logic that can be used by other applications.
 * we use it for code reusability, modularity, and separation of concerns. It allows developers to create a collection of related functionality that can be easily shared and maintained across multiple projects.
 */
// Part 2: A1:
/*
 * 
 */

using OOP_Assignment_1.Models;

Console.Write("Enter Movie Name: ");
string MovieName = Console.ReadLine()!;
Console.Write("Enter Ticket Type (0 = Standard, 1 = VIP, 2 = IMAX): ");
int TicketTypeInput = int.Parse(Console.ReadLine()!);
Console.Write("Enter Seat Row (A, B, C...): ");
char SeatRow = char.Parse(Console.ReadLine()!);
Console.Write("Enter Seat Number: ");
int SeatNumber = int.Parse(Console.ReadLine()!);
Console.Write("Enter Price: ");
double Price = double.Parse(Console.ReadLine()!);
Console.Write("Enter Discount Amount: ");
double Discount = double.Parse(Console.ReadLine()!);

var ticket = new Ticket
{
    MovieName = MovieName,
    Seat = $"{SeatRow}{SeatNumber}",
    TicketType = (Ticket.Type)TicketTypeInput,
};
ticket.SetPrice(Price);

ticket.PrintTicket();
ticket.ApplyDiscount(Discount);