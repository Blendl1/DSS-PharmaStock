using PharmaStock.Application.Common;

namespace PharmaStock.Tests.Fakes;

public class FakeCurrentUser : ICurrentUser
{
    public string UserName { get; set; } = "tester";
}
