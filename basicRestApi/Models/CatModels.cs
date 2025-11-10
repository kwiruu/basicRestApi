namespace basicRestApi.Models;

public class Cat
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Age { get; set; }
    public int LivesLeft { get; set; }
    public string Breed { get; set; } = string.Empty;
}