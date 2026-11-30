namespace ShoppingCart.Application.UnitTests.Common.Fakes;

// Shared by the fakes of one test, so the test can check the order of calls to different ports.
public sealed class CallLog
{
    public List<string> Calls { get; } = [];

    public void Add(string call) => Calls.Add(call);
}
