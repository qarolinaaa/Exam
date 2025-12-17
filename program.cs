using System;
using System.Collections.Generic;

interface ICommand
{
    void Execute();
    void Undo();
}

class TaskManager
{
    public void AssignUser(string user)
    {
        Console.WriteLine("Назначен пользователь: " + user);
    }

    public void RemoveUser(string user)
    {
        Console.WriteLine("Назначение пользователя отменено: " + user);
    }
}

class AssignUserCommand : ICommand
{
    private TaskManager taskManager;
    private string user;

    public AssignUserCommand(TaskManager taskManager, string user)
    {
        this.taskManager = taskManager;
        this.user = user;
    }

    public void Execute()
    {
        taskManager.AssignUser(user);
    }

    public void Undo()
    {
        taskManager.RemoveUser(user);
    }
}

class CommandManager
{
    private Stack<ICommand> history = new Stack<ICommand>();

    public void ExecuteCommand(ICommand command)
    {
        command.Execute();
        history.Push(command);
    }

    public void UndoLastCommand()
    {
        if (history.Count > 0)
        {
            ICommand command = history.Pop();
            command.Undo();
        }
    }
}

class Program
{
    static void Main()
    {
        TaskManager taskManager = new TaskManager();
        CommandManager manager = new CommandManager();

        ICommand assignUser = new AssignUserCommand(taskManager, "Каролина");

        manager.ExecuteCommand(assignUser);
        manager.UndoLastCommand();
    }
}

