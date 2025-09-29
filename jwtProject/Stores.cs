using System.Collections.Generic;

public static class UserStore
{
    public static List<User> Users = new List<User>();
}

public static class TaskStore
{
    public static List<TaskItem> Tasks = new List<TaskItem>();
    public static int IdCounter = 1;
}
