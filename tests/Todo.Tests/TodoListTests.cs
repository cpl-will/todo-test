
namespace Todo.Tests;

public class TodoListTests
{
    [Fact]
    public void Add_DoesNotThrow()
    {
        var app = new TodoList();

        app.Add();
    }
}
