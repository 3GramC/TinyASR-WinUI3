using System;
using System.Threading.Tasks;
using Microsoft.UI.Dispatching;

namespace VoiceToText.Infrastructure;

/// <summary>
/// Helpers for marshaling work onto the UI thread in WinUI 3.
/// </summary>
public static class DispatcherHelper
{
    /// <summary>
    /// Executes the given action on the UI thread.
    /// If already on the UI thread, the action runs synchronously.
    /// </summary>
    public static void RunOnUiThread(DispatcherQueue queue, Action action)
    {
        if (queue is null)
        {
            throw new ArgumentNullException(nameof(queue));
        }

        if (action is null)
        {
            throw new ArgumentNullException(nameof(action));
        }

        if (queue.HasThreadAccess)
        {
            action();
            return;
        }

        queue.TryEnqueue(() => action());
    }

    /// <summary>
    /// Executes the given async function on the UI thread and awaits its result.
    /// </summary>
    public static Task RunOnUiThreadAsync(DispatcherQueue queue, Action action)
    {
        if (queue is null)
        {
            throw new ArgumentNullException(nameof(queue));
        }

        if (action is null)
        {
            throw new ArgumentNullException(nameof(action));
        }

        if (queue.HasThreadAccess)
        {
            action();
            return Task.CompletedTask;
        }

        var tcs = new TaskCompletionSource<object?>();

        var enqueued = queue.TryEnqueue(() =>
        {
            try
            {
                action();
                tcs.TrySetResult(null);
            }
            catch (Exception ex)
            {
                tcs.TrySetException(ex);
            }
        });

        if (!enqueued)
        {
            tcs.TrySetException(
                new InvalidOperationException("Failed to enqueue work on the UI thread."));
        }

        return tcs.Task;
    }
}