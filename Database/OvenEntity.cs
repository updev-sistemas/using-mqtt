namespace Database;

public class OvenEntity : IEntity
{
    public required long Id { get; set; }
    public required string MacAddress { get; set; }
    public required DateTime TS { get; set; }
    public required double Temperature { get; set; }
    public required DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}