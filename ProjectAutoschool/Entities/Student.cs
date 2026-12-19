using System.ComponentModel;

public class Student
{
    public int Id { get; init; }

    [DisplayName("Имя")]
    public string FirstName { get; private set; } = string.Empty;

    [DisplayName("Фамилия")]
    public string LastName { get; private set; } = string.Empty;

    [DisplayName("Телефон")]
    public string Phone { get; private set; } = string.Empty;

    [DisplayName("Полная стоимость")]
    public decimal TotalCost { get; private set; }

    [DisplayName("Остаток долга")]
    public decimal Debt { get; private set; }  // ← должен быть private set

    [Browsable(false)]
    public int? GroupId { get; private set; }

    [DisplayName("Курсант")]
    public string FullName { get; set; } = string.Empty;

    public static Student CreateEntity(int id, string firstName, string lastName,
                                       string phone, decimal totalCost,
                                       int? groupId = null, decimal? debt = null)
    {
        return new Student
        {
            Id = id,
            FirstName = firstName ?? string.Empty,
            LastName = lastName ?? string.Empty,
            Phone = phone ?? string.Empty,
            TotalCost = totalCost,
            Debt = debt ?? totalCost,
            GroupId = groupId
        };
    }
}