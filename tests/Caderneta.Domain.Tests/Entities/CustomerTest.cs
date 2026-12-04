using Caderneta.Domain.Entities;
using FluentAssertions;
using Xunit;

namespace Caderneta.Domain.Tests.Entities;

public class CustomerTest
{
  [Fact]
  public void Should_CreateCustomer_When_DataIsValid()
  {
    var fullName = "John Doe";
    var phoneNumber = "21987654321";
    var cpf = "52998224725";
    var limitCredits = 500m;
    
    
    var customer = new Customer(fullName, phoneNumber, cpf, limitCredits);
    
    customer.Id.Should().NotBeEmpty();
    customer.FullName.Should().Be(fullName);
    customer.PhoneNumber.Should().Be(phoneNumber);
    customer.Cpf.Should().Be(cpf);
    customer.LimitCredits.Should().Be(limitCredits);
    customer.IsActive.Should().BeTrue();
    customer.CreatedAt.Should().NotBe(default);
  }
  [Fact]
  public void Should_CreateCustomer_When_CpfIsNull()
  {
    var fullName = "John Doe";
    var phoneNumber = "21987654321";
    string? cpf = null;
    var limitCredits = 500m;
    
    var customer = new Customer(
      fullName,
      phoneNumber,
      cpf,
      limitCredits);
    
    customer.Id.Should().NotBeEmpty();
    customer.FullName.Should().Be(fullName);
    customer.PhoneNumber.Should().Be(phoneNumber);
    customer.Cpf.Should().BeNull();
    customer.LimitCredits.Should().Be(limitCredits);
    customer.IsActive.Should().BeTrue();
    customer.CreatedAt.Should().NotBe(default);
  }

  [Fact]
  public void Should_SetFullName_When_NameIsValid()
  {
    var customer = new Customer();
    var fullName = "John Doe";
    
    customer.SetFullName(fullName);
    
    customer.FullName.Should().Be(fullName);
  }
  [Theory]
  [InlineData(null)]
  [InlineData("")]
  [InlineData("   ")]
  public void Should_ThrowArgumentException_When_FullNameIsInvalid(string? fullName)
  {
    var customer = new Customer();
    
    var act = () => customer.SetFullName(fullName!);
    
    act.Should().Throw<ArgumentException>()
      .WithMessage("O nome não pode ser vazio ou conter apenas espaços em branco.*")
      .Which.ParamName.Should().Be(nameof(fullName));
  }

  [Fact]
  public void Should_SetPhoneNumber_When_PhoneNumberIsValid()
  {
    var customer = new Customer();
    var phoneNumber = "21987654321";
    
    customer.SetPhoneNumber(phoneNumber);
    customer.PhoneNumber.Should().Be(phoneNumber);
  }
  
  [Theory]
  [InlineData(null)]
  [InlineData("")]  
  [InlineData("   ")]
  public void Should_ThrowArgumentException_When_PhoneNumberIsEmpty(string? phoneNumber)
  {
    var customer = new Customer();
    
    var act = () => customer.SetPhoneNumber(phoneNumber!);
    
    act.Should()
      .Throw<ArgumentException>()
      .WithMessage("O número de telefone não pode ser vazio ou conter apenas espaços em branco.*")
      .Which.ParamName.Should().Be(nameof(phoneNumber));
  }

  [Theory]
  [InlineData("123")]
  [InlineData("123456789")]
  [InlineData("123456789012")]
  [InlineData("2198765432")]
  [InlineData("abcdefghijk")]
  public void Should_ThrowArgumentException_When_PhoneNumberIsInvalid(string phoneNumber)
  {
    var customer = new Customer();
    
    var act = () => customer.SetPhoneNumber(phoneNumber);
    
    act.Should()
      .Throw<ArgumentException>()
      .WithMessage("Número de telefone inválido.*")
      .Which.ParamName.Should().Be(nameof(phoneNumber));
  }

  [Fact]
  public void Should_SetCpf_When_CpfIsValid()
  {
    var customer = new Customer();
    var cpf = "52998224725";
    
    customer.SetCpf(cpf);
    
    customer.Cpf.Should().Be(cpf);
  }

  [Fact]
  public void Should_SetCpfToNull_When_CpfIsNull()
  {
    var customer = new Customer();
    
    customer.SetCpf(null);
    
    customer.Cpf.Should().BeNull();
  }

  [Theory]
  [InlineData("")]
  [InlineData("   ")]
  [InlineData("123")]
  [InlineData("52998224724")]
  [InlineData("abcdefghijk")]
  public void Should_ThrowArgumentException_When_CpfIsInvalid(string cpf)
  {
    var customer = new Customer();
    
    var act = () => customer.SetCpf(cpf);
    
    act.Should()
      .Throw<ArgumentException>()
      .WithMessage("CPF inválido.*")
      .Which.ParamName.Should().Be(nameof(cpf));
  }

  [Theory]
  [InlineData(0)]
  [InlineData(100)]
  [InlineData(500.50)]
  public void Should_SetLimitCredits_When_ValueIsValid(decimal limitCredits)
  {
    var customer = new Customer();
    
    customer.SetLimitCredits(limitCredits);
    
    customer.LimitCredits.Should().Be(limitCredits);
  }

  [Theory]
  [InlineData(-1)]
  [InlineData(-100)]
  [InlineData(-500.50)]
  public void Should_ThrowArgumentException_When_LimitCreditsIsNegative(decimal limitCredits)
  {
    var customer = new Customer();
    
    var act = () => customer.SetLimitCredits(limitCredits);
    
    act.Should()
      .Throw<ArgumentException>()
      .WithMessage("O limite de crédito não pode ser negativo.*")
      .Which.ParamName.Should().Be(nameof(limitCredits));
  }
  
  [Fact]
  public void Should_Activate_Entity()
  {
    var customer = new Customer();
    
    customer.Activate();
    
    customer.IsActive.Should().BeTrue();
  }

  [Fact]
  public void Should_Deactivate_Entity()
  {
    var customer = new Customer();
    customer.Activate();
    
    customer.Deactivate();
    
    customer.IsActive.Should().BeFalse();
  }
}
