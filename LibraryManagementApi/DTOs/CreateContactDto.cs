namespace LibraryManagementApi.DTOs;

public class CreateContactDto
{
    public string Name { get; set; }
    public string Number { get; set; }
    public string Network { get; set; }
    public DateTime CreatedAt { get; set; }
}