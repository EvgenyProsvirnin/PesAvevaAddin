using PesAvevaAddin.Commands.Coordination.AvevaTaskManager.Models;
using System.Collections.Generic;

namespace PesAvevaAddin.Commands.Coordination.AvevaTaskManager.Infrastructure.TaskServices
{
    public interface ITaskService
    {
        bool GetTasks(out List<TaskRowContainer> tasks, out string message);

        bool CloseTask(ref TaskRowContainer task, out string message);

        bool OpenTask(ref TaskRowContainer task, out string message);

        bool CreateTask(TaskRowContainer newTask, out string message);
    }
}
