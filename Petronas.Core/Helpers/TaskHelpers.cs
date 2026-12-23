using System.Runtime.InteropServices;
using System.Threading.Tasks;

namespace Petronas.Core.Helpers
{
    public static class TaskHelpers
    {
        private static readonly Task _defaultCompleted = (Task)Task.FromResult<TaskHelpers.AsyncVoid>(new TaskHelpers.AsyncVoid());
        private static readonly Task<object> _completedTaskReturningNull = Task.FromResult<object>((object)null);

        public static Task Canceled()
        {
            return (Task)TaskHelpers.CancelCache<TaskHelpers.AsyncVoid>.Canceled;
        }

        public static Task<TResult> Canceled<TResult>()
        {
            return TaskHelpers.CancelCache<TResult>.Canceled;
        }

        public static Task Completed()
        {
            return TaskHelpers._defaultCompleted;
        }

        public static Task FromError(System.Exception exception)
        {
            return (Task)TaskHelpers.FromError<TaskHelpers.AsyncVoid>(exception);
        }

        public static Task<TResult> FromError<TResult>(System.Exception exception)
        {
            TaskCompletionSource<TResult> completionSource = new TaskCompletionSource<TResult>();
            completionSource.SetException(exception);
            return completionSource.Task;
        }

        public static Task<object> NullResult()
        {
            return TaskHelpers._completedTaskReturningNull;
        }

        [StructLayout(LayoutKind.Sequential, Size = 1)]
        private struct AsyncVoid
        {
        }

        private static class CancelCache<TResult>
        {
            public static readonly Task<TResult> Canceled = TaskHelpers.CancelCache<TResult>.GetCancelledTask();

            private static Task<TResult> GetCancelledTask()
            {
                TaskCompletionSource<TResult> completionSource = new TaskCompletionSource<TResult>();
                completionSource.SetCanceled();
                return completionSource.Task;
            }
        }
    }
}
