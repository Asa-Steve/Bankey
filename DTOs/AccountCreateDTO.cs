namespace Akawo.DTOs;

class AccountCreateDTO(string fullName, string pin)
{
    public string Fullname { get; set; } = fullName;
    public string Pin { get; set; } = pin;
}