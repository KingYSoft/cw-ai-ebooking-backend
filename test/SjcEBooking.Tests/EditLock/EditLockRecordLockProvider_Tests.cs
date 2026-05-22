using System;
using System.Threading.Tasks;
using Shouldly;
using SjcEBooking.Application.EditLock;
using Xunit;

namespace SjcEBooking.Tests.EditLock
{
    public class EditLockRecordLockProvider_Tests
    {
        [Fact]
        public async Task ForRecord_Should_Serialize_Work_For_The_Same_Record()
        {
            var provider = new EditLockRecordLockProvider();
            var firstEntered = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
            var allowFirstToExit = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
            var secondEnteredBeforeFirstExit = false;
            var firstExited = false;

            var first = provider.ForRecord("shipment:SHP-001", async () =>
            {
                firstEntered.SetResult();
                await allowFirstToExit.Task;
                firstExited = true;
                return 1;
            });

            await firstEntered.Task;

            var second = provider.ForRecord("shipment:SHP-001", () =>
            {
                secondEnteredBeforeFirstExit = !firstExited;
                return Task.FromResult(2);
            });

            await Task.Delay(50);
            second.IsCompleted.ShouldBeFalse();

            allowFirstToExit.SetResult();

            (await first).ShouldBe(1);
            (await second).ShouldBe(2);
            secondEnteredBeforeFirstExit.ShouldBeFalse();
        }

        [Fact]
        public async Task ForRecord_Should_Not_Serialize_Different_Records()
        {
            var provider = new EditLockRecordLockProvider();
            var firstEntered = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
            var secondEntered = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
            var allowExit = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);

            var first = provider.ForRecord("shipment:SHP-001", async () =>
            {
                firstEntered.SetResult();
                await allowExit.Task;
                return 1;
            });

            await firstEntered.Task;

            var second = provider.ForRecord("shipment:SHP-002", async () =>
            {
                secondEntered.SetResult();
                await allowExit.Task;
                return 2;
            });

            var completed = await Task.WhenAny(secondEntered.Task, Task.Delay(TimeSpan.FromSeconds(1)));
            completed.ShouldBe(secondEntered.Task);

            allowExit.SetResult();
            (await first).ShouldBe(1);
            (await second).ShouldBe(2);
        }
    }
}
