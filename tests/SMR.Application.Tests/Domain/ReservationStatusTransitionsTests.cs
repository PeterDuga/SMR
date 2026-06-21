using FluentAssertions;
using SMR.Domain.Enums;
using Xunit;

namespace SMR.Application.Tests.Domain;

public class ReservationStatusTransitionsTests
{
    [Theory]
    [InlineData(ReservationStatus.Scheduled, ReservationStatus.InProgress, true)]
    [InlineData(ReservationStatus.Scheduled, ReservationStatus.NoShow, true)]
    [InlineData(ReservationStatus.Scheduled, ReservationStatus.Completed, false)]
    [InlineData(ReservationStatus.InProgress, ReservationStatus.Completed, true)]
    [InlineData(ReservationStatus.InProgress, ReservationStatus.NoShow, true)]
    [InlineData(ReservationStatus.InProgress, ReservationStatus.Scheduled, false)]
    [InlineData(ReservationStatus.Completed, ReservationStatus.Scheduled, false)]
    [InlineData(ReservationStatus.Completed, ReservationStatus.InProgress, false)]
    [InlineData(ReservationStatus.NoShow, ReservationStatus.Scheduled, false)]
    public void CanTransition_FollowsTheDocumentedWorkflow(ReservationStatus from, ReservationStatus to, bool expected)
    {
        ReservationStatusTransitions.CanTransition(from, to).Should().Be(expected);
    }

    [Theory]
    [InlineData(ReservationStatus.Scheduled)]
    [InlineData(ReservationStatus.InProgress)]
    [InlineData(ReservationStatus.Completed)]
    [InlineData(ReservationStatus.NoShow)]
    public void CanTransition_AllowsSettingTheSameStatusAgain(ReservationStatus status)
    {
        ReservationStatusTransitions.CanTransition(status, status).Should().BeTrue();
    }
}
