using Agenda.Application.Abstractions.Authentication;
using Agenda.Domain.Common;
using Agenda.Domain.Contacts;
using Agenda.Domain.Users;
using Microsoft.EntityFrameworkCore;

namespace Agenda.Infrastructure.Persistence;

internal sealed class DemoDataSeeder(AgendaDbContext dbContext, IPasswordHasher passwordHasher, TimeProvider timeProvider)
{
    public const string DemoEmail = "demo@agenda.dev";
    public const string DemoPassword = "Demo@1234";

    private static readonly (string Name, string Email, string Phone)[] Contacts =
    [
        ("Adriana Monteiro", "adriana.monteiro@outlook.com", "11987541203"),
        ("Bruno Carvalho", "bruno.carvalho@gmail.com", "21996320187"),
        ("Camila Nogueira", "camila@nogueiraarquitetura.com.br", "3132456677"),
        ("Diego Falcão", "diego.falcao@gmail.com", "48991127365"),
        ("Elaine Prates", "elaine.prates@uol.com.br", "51984403021"),
        ("Fábio Antunes", "fabio@antunescontabil.com.br", "4133218890"),
        ("Giovana Ribeiro", "gi.ribeiro@gmail.com", "71988015542"),
        ("Henrique Sá", "henrique.sa@hotmail.com", "85997764410"),
        ("Isabela Tavares", "isabela.tavares@gmail.com", "62981459903"),
        ("João Pedro Lacerda", "jp.lacerda@gmail.com", "19992308871"),
        ("Larissa Queiroz", "larissa.queiroz@yahoo.com.br", "81986672214"),
        ("Marcelo Vidal", "marcelo@vidalengenharia.com.br", "1140028922"),
        ("Natália Brandão", "nati.brandao@gmail.com", "27999180346"),
        ("Otávio Reis", "otavio.reis@gmail.com", "92984217750")
    ];

    public async Task SeedAsync(CancellationToken cancellationToken)
    {
        if (await dbContext.Users.AnyAsync(cancellationToken))
        {
            return;
        }

        var now = timeProvider.GetUtcNow().UtcDateTime;

        var user = User.Register(
            PersonName.Create("Usuário Demo").Value,
            Email.Create(DemoEmail).Value,
            passwordHasher.Hash(DemoPassword),
            now);

        dbContext.Users.Add(user);

        dbContext.Contacts.AddRange(Contacts.Select(contact => Contact.Create(
            user.Id,
            PersonName.Create(contact.Name).Value,
            Email.Create(contact.Email).Value,
            PhoneNumber.Create(contact.Phone).Value,
            now)));

        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
