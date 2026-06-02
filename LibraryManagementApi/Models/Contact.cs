namespace LibraryManagementApi.Models;

public class Contact
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Number { get; set; }
    public string Network { get; set; }
    public DateTime CreatedAt { get; set; }
}