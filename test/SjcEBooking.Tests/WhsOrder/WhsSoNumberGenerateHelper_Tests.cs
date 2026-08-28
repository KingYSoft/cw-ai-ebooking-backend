using Facade;
using Moq;
using SjcEBooking.Application.WhsOrder;
using SjcEBooking.DomainService.Repositories;
using SjcEBooking.DomainService.Share.Repositories;
using Shouldly;
using System;
using System.Threading.Tasks;
using Xunit;

namespace SjcEBooking.Tests.WhsOrder
{
    public class WhsSoNumberGenerateHelper_Tests
    {
        [Fact]
        public async Task GenerateAsync_Should_Reject_Unmapped_Shipper_Code()
        {
            var helper = new WhsSoNumberGenerateHelper(null);

            var exception = await Should.ThrowAsync<AppException>(
                () => helper.GenerateAsync("TURK", "UNKNOWN","VCC"));

            exception.Message.ShouldBe(
                "Shipper Code [UNKNOWN] 未配置 Vendor Code 映射，无法生成 SO Number.");
        }

        [Fact]
        public async Task GenerateAsync_Should_Reject_Empty_Market()
        {
            var helper = new WhsSoNumberGenerateHelper(null);

            var exception = await Should.ThrowAsync<AppException>(
                () => helper.GenerateAsync("  ", "QPENTEPLY","VCC"));

            exception.Message.ShouldBe("Market can not be empty when generate SO Number.");
        }

        [Fact]
        public async Task RegenerateIfRequiredAsync_Should_Return_Current_Number_When_Market_And_Vendor_Are_Unchanged()
        {
            var helper = new WhsSoNumberGenerateHelper(null);
            const string currentSoNumber = "SOVCC-QPT2607TURK-01";

            var result = await helper.RegenerateIfRequiredAsync(
                currentSoNumber,
                " tur k ",
                "QPENTEPLY",
                "ORDER-PK");

            result.ShouldBe(currentSoNumber);
        }

        [Theory]
        [InlineData("SOVCC-QPT2607TURK-01", "USA", "QPENTEPLY")]
        [InlineData("SOVCC-QPT2607TURK-01", "TURK", "FIRANIHPH")]
        [InlineData("INVALID", "TURK", "QPENTEPLY")]
        public async Task RegenerateIfRequiredAsync_Should_Query_Sequence_When_Number_Must_Be_Regenerated(
            string currentSoNumber,
            string marketCode,
            string shipperCode)
        {
            var whsOrderRepository = new Mock<IWhsOrderRepository>();
            whsOrderRepository
                .Setup(x => x.GetAllReadonly())
                .Throws(new InvalidOperationException("sequence query reached"));

            var repositoryService = new Mock<IRepositoryService>();
            repositoryService
                .SetupGet(x => x.WhsOrderRepository)
                .Returns(whsOrderRepository.Object);

            var helper = new WhsSoNumberGenerateHelper(repositoryService.Object);

            var exception = await Should.ThrowAsync<InvalidOperationException>(
                () => helper.RegenerateIfRequiredAsync(
                    currentSoNumber,
                    marketCode,
                    shipperCode,
                    "ORDER-PK"));

            exception.Message.ShouldBe("sequence query reached");
        }

        [Fact]
        public async Task GenerateTemporaryAsync_Should_Query_Ebooking_Whs_Order()
        {
            var ebookingWhsOrderRepository = new Mock<IEbookingWhsOrderRepository>();
            ebookingWhsOrderRepository
                .Setup(x => x.GetAllReadonly())
                .Throws(new InvalidOperationException("temporary sequence query reached"));

            var repositoryService = new Mock<IRepositoryService>();
            repositoryService
                .SetupGet(x => x.EbookingWhsOrderRepository)
                .Returns(ebookingWhsOrderRepository.Object);

            var helper = new WhsSoNumberGenerateHelper(repositoryService.Object);

            var exception = await Should.ThrowAsync<InvalidOperationException>(
                () => helper.GenerateTemporaryAsync("VCC"));

            exception.Message.ShouldBe("temporary sequence query reached");
        }

        [Fact]
        public void BuildTemporarySoNumber_Should_Start_From_0001()
        {
            var result = WhsSoNumberGenerateHelper.BuildTemporarySoNumber("",
                new DateTime(2026, 7, 16),
                Array.Empty<string>());

            result.ShouldBe("WBVCC-2607160001");
        }

        [Fact]
        public void BuildTemporarySoNumber_Should_Use_Next_Daily_Sequence_And_Ignore_Invalid_Numbers()
        {
            var result = WhsSoNumberGenerateHelper.BuildTemporarySoNumber("",
                new DateTime(2026, 7, 16),
                new[]
                {
                    "WBVCC-2607160002",
                    "WBVCC-2607160010",
                    "WBVCC-2607159999",
                    "WBVCC-260716ABCD",
                    "WBVCC-26071600001"
                });

            result.ShouldBe("WBVCC-2607160011");
        }

        [Fact]
        public void BuildTemporarySoNumber_Should_Reject_Sequence_Overflow()
        {
            var exception = Should.Throw<AppException>(() =>
                WhsSoNumberGenerateHelper.BuildTemporarySoNumber("",
                    new DateTime(2026, 7, 16),
                    new[] { "WBVCC-2607169999" }));

            exception.Message.ShouldBe("当天临时 SO Number 序号已达到上限 9999.");
        }
    }
}
