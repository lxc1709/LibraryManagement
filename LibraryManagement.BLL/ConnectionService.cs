using LibraryManagement.DAL;
namespace LibraryManagement.BLL;
public class ConnectionService
{
    public Task<bool> TestConnectionAsync() => DatabaseTest.TestConnectionAsync();
}
