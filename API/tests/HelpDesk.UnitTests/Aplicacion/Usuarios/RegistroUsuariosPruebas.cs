using HelpDesk.Application.Abstracciones;
using HelpDesk.Application.Usuarios;
using HelpDesk.Domain.Entidades;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Time.Testing;
using NSubstitute;

namespace HelpDesk.UnitTests.Aplicacion.Usuarios;

public sealed class RegistroUsuariosPruebas
{
    private readonly IUsuarioRepositorio _userRepository = Substitute.For<IUsuarioRepositorio>();
    private readonly IUsuarioActual _currentUser = Substitute.For<IUsuarioActual>();
    private readonly FakeTimeProvider _timeProvider = new(new DateTimeOffset(2026, 5, 1, 10, 0, 0, TimeSpan.Zero));
    private readonly RegistroUsuarios _registry;

    public RegistroUsuariosPruebas()
    {
        _registry = new RegistroUsuarios(_userRepository, _currentUser, _timeProvider, NullLogger<RegistroUsuarios>.Instance);
    }

    [Fact]
    public async Task GetOrCreateCurrentAsync_WhenUserExists_ReturnsItWithoutAdding()
    {
        var existing = Usuario.Create("ana.perez@tecnova.com", "Ana Pérez", _timeProvider.GetUtcNow().UtcDateTime);
        _currentUser.Email.Returns("Ana.Perez@Tecnova.com");
        _userRepository.GetByEmailAsync("ana.perez@tecnova.com", Arg.Any<CancellationToken>()).Returns(existing);

        var user = await _registry.GetOrCreateCurrentAsync(CancellationToken.None);

        Assert.Same(existing, user);
        _userRepository.DidNotReceive().Add(Arg.Any<Usuario>());
    }

    [Fact]
    public async Task GetOrCreateCurrentAsync_WhenUserDoesNotExist_RegistersItWithDerivedName()
    {
        _currentUser.Email.Returns("luis.gomez@tecnova.com");
        _userRepository.GetByEmailAsync(Arg.Any<string>(), Arg.Any<CancellationToken>()).Returns((Usuario?)null);

        var user = await _registry.GetOrCreateCurrentAsync(CancellationToken.None);

        Assert.Equal("luis.gomez@tecnova.com", user.Email);
        Assert.Equal("Luis Gomez", user.DisplayName);
        Assert.Equal(_timeProvider.GetUtcNow().UtcDateTime, user.CreatedAt);
        _userRepository.Received(1).Add(user);
    }

    [Theory]
    [InlineData("maria_lopez@tecnova.com", "Maria Lopez")]
    [InlineData("soporte@tecnova.com", "Soporte")]
    [InlineData("x@tecnova.com", "x@tecnova.com")]
    public void BuildDisplayName_UsesLocalPartOfEmail(string email, string expected)
    {
        Assert.Equal(expected, RegistroUsuarios.BuildDisplayName(email));
    }
}
