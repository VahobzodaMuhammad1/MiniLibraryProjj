namespace Application.DTOs;

public class UpdateAuthorDTO
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Country { get; set; }
}
