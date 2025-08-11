using System.IO;
using System.Xml.Serialization;
using System.Text.Json;
public class Project
{
  public class Person
  {
    public required string UserName { get; set; }
    public int UserAge { get; set; }
  }

  static void Main()
  {
    Person samplePerson = new() { UserName = "Alice", UserAge = 30 };

    // Binary serialization
    using FileStream fs = new("person.dat", FileMode.Create);
    BinaryWriter writer = new(fs);
    writer.Write(samplePerson.UserName);
    writer.Write(samplePerson.UserAge);

    Console.WriteLine("Binary serialization complete.");

    // XML serialization 
    XmlSerializer xmlSerializer = new(typeof(Person));
    using StreamWriter writerXml = new("person.xml");
    xmlSerializer.Serialize(writerXml, samplePerson);

    Console.WriteLine("XML serialization complete.");

    // JSON serialization
    string jsongString = JsonSerializer.Serialize(samplePerson);
    File.WriteAllText("person.json", jsongString);

    Console.WriteLine("JSON serialization complete.");
  }
}