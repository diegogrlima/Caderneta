using System.Text.RegularExpressions;

namespace Caderneta.Domain.Entities;

public partial class Customer
{
    
    public Guid Id { get; private set; }
    
    public string FullName { get; private set; } = string.Empty;
    
    public string PhoneNumber { get; private set; } = string.Empty;
    
    public string? Cpf { get; private set; }
    
    public decimal LimitCredits { get; private set; }
    
    public bool IsActive { get; private set; }
    
    public DateTimeOffset CreatedAt { get; private set; }
    
    public Customer() {}

    public Customer(string fullName, string phoneNumber, string? cpf, decimal limitCredits)
    {
        Id = Guid.NewGuid();

        SetFullName(fullName);
        SetPhoneNumber(phoneNumber);
        SetCpf(cpf);
        SetLimitCredits(limitCredits);
        Activate();
        
        CreatedAt = DateTimeOffset.UtcNow;
    }

    public void SetFullName(string fullName)
    {
        if (string.IsNullOrWhiteSpace(fullName))
        {
            throw new ArgumentException("O nome não pode ser vazio ou conter apenas espaços em branco.", nameof(fullName));
        }

        FullName = fullName.Trim();
    }

    public void SetPhoneNumber(string phoneNumber)
    {
        if (string.IsNullOrWhiteSpace(phoneNumber))
        {
            throw new ArgumentException(
                "O número de telefone não pode ser vazio ou conter apenas espaços em branco.",
                nameof(phoneNumber));
        }

        phoneNumber = phoneNumber.Trim();

        if (!PhoneNumberRegex().IsMatch(phoneNumber))
        {
            throw new ArgumentException(
                "Número de telefone inválido.",
                nameof(phoneNumber));
        }

        PhoneNumber = phoneNumber;
    }

    public void SetCpf(string? cpf)
    {
        if (cpf is null)
        {
            Cpf = null;
            return;
        }

        cpf = cpf.Trim();

        if (!CpfRegex().IsMatch(cpf) || !IsValidCpf(cpf))
        {
            throw new ArgumentException(
                "CPF inválido.",
                nameof(cpf));
        }

        Cpf = cpf;
    }

    private static bool IsValidCpf(string cpf)
    {
        if (cpf.Distinct().Count() == 1)
        {
            return false;
        }

        var digits = cpf.Select(c => c - '0').ToArray();

        for (var verifierIndex = 9; verifierIndex <= 10; verifierIndex++)
        {
            var sum = 0;
            for (var i = 0; i < verifierIndex; i++)
            {
                sum += digits[i] * (verifierIndex + 1 - i);
            }

            var remainder = sum % 11;
            var expectedDigit = remainder < 2 ? 0 : 11 - remainder;

            if (digits[verifierIndex] != expectedDigit)
            {
                return false;
            }
        }

        return true;
    }
    public void SetLimitCredits(decimal limitCredits)
    {
        if (limitCredits < 0)
        {
            throw new ArgumentException(
                "O limite de crédito não pode ser negativo.",
                nameof(limitCredits));
        }

        LimitCredits = limitCredits;
    }

    public void Activate() => IsActive = true;
    
    public void Deactivate() => IsActive = false;

    [GeneratedRegex(@"^[1-9]{2}(?:[2-5]\d{7}|9\d{8})$")]
    private static partial Regex PhoneNumberRegex();

    [GeneratedRegex(@"^\d{11}$")]
    private static partial Regex CpfRegex();
}