using System.Reflection;
using FluentAssertions;
using TouristItineraries.Application.Common;
using TouristItineraries.Application.Experiences;
using TouristItineraries.Application.Itineraries;
using TouristItineraries.Domain.Common;
using TouristItineraries.Domain.Experiences;
using TouristItineraries.Domain.Itineraries;
using TouristItineraries.Tests.Unit.Itineraries;
using Xunit;

namespace TouristItineraries.Tests.Unit.Experiences;

[Trait("Story", "US08")]
public sealed class CopyProposalTests
{
    private static readonly DateTimeOffset CreatedAt = new(2026, 12, 16, 10, 0, 0, TimeSpan.Zero);
    private static readonly DateTimeOffset CopiedAt = new(2026, 12, 16, 14, 30, 0, TimeSpan.Zero);

    [Theory]
    [InlineData(ProposalStatus.PendingApproval)]
    [InlineData(ProposalStatus.Approved)]
    [InlineData(ProposalStatus.Rejected)]
    [InlineData(ProposalStatus.Withdrawn)]
    [Trait("AC", "AC01")]
    public void US08_AC01_CopyTo_FromAnyProposalStatusToDifferentOpenItinerary_SucceedsAsPendingApproval(
        ProposalStatus sourceStatus)
    {
        var sourceItinerary = CreateOpenItinerary("Abbeys", 2);
        var targetItinerary = CreateOpenItinerary("Coastal Trail", 3);
        var source = CreatePaidProposal(sourceItinerary, sourceItinerary.Stops[0].Id, sourceItinerary.Stops[1].Id, sourceStatus);

        var copyResult = source.CopyTo(
            targetItinerary,
            targetItinerary.Stops[1].Id,
            targetItinerary.Stops[2].Id,
            "operator-1",
            InheritedDetails(source),
            CopiedAt);

        copyResult.IsSuccess.Should().BeTrue();
        copyResult.Value.Id.Should().NotBe(source.Id);
        copyResult.Value.ItineraryId.Should().Be(targetItinerary.Id);
        copyResult.Value.FromStopId.Should().Be(targetItinerary.Stops[1].Id);
        copyResult.Value.ToStopId.Should().Be(targetItinerary.Stops[2].Id);
        copyResult.Value.Status.Should().Be(ProposalStatus.PendingApproval);
        copyResult.Value.OperatorId.Should().Be("operator-1");
        source.Status.Should().Be(sourceStatus);
    }

    [Fact]
    [Trait("AC", "AC01")]
    public async Task US08_AC01_CopyHandler_ToAnotherSegmentOfSameOpenItinerary_SucceedsWhenTargetItineraryOmitted()
    {
        var itineraryStore = new FakeItineraryStore();
        var proposalStore = new FakeProposalStore();
        var itinerary = CreateOpenItinerary("Abbeys", 3);
        itineraryStore.Items.Add(itinerary);
        var source = CreatePaidProposal(itinerary, itinerary.Stops[0].Id, itinerary.Stops[1].Id, ProposalStatus.Approved);
        proposalStore.Items.Add(source);

        var handler = CreateHandler(itineraryStore, proposalStore, "operator-1", "Operator", CopiedAt);
        var result = await handler.HandleAsync(
            source.Id,
            new CopyProposalRequest(null, itinerary.Stops[1].Id, itinerary.Stops[2].Id),
            CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value.ItineraryId.Should().Be(itinerary.Id);
        result.Value.Experience.FromStopId.Should().Be(itinerary.Stops[1].Id);
        result.Value.Experience.ToStopId.Should().Be(itinerary.Stops[2].Id);
        result.Value.Status.Should().Be(nameof(ProposalStatus.PendingApproval));
        proposalStore.SaveCalls.Should().Be(1);
    }

    [Fact]
    [Trait("AC", "AC02")]
    public async Task US08_AC02_CopyHandler_WithoutOverrides_InheritsAllOriginalFieldsAndSchedule()
    {
        var itineraryStore = new FakeItineraryStore();
        var proposalStore = new FakeProposalStore();
        var sourceItinerary = CreateOpenItinerary("Abbeys", 2);
        var targetItinerary = CreateOpenItinerary("Hills", 2);
        itineraryStore.Items.AddRange([sourceItinerary, targetItinerary]);
        var source = CreatePaidProposal(sourceItinerary, sourceItinerary.Stops[0].Id, sourceItinerary.Stops[1].Id, ProposalStatus.Approved);
        proposalStore.Items.Add(source);

        var handler = CreateHandler(itineraryStore, proposalStore, "operator-1", "Operator", CopiedAt);
        var result = await handler.HandleAsync(
            source.Id,
            new CopyProposalRequest(targetItinerary.Id, targetItinerary.Stops[0].Id, targetItinerary.Stops[1].Id),
            CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value.Experience.Title.Should().Be(source.Title);
        result.Value.Experience.Description.Should().Be(source.Description);
        result.Value.Experience.LocationLabel.Should().Be(source.LocationLabel);
        result.Value.Experience.Latitude.Should().Be(source.Coordinates.Latitude);
        result.Value.Experience.Longitude.Should().Be(source.Coordinates.Longitude);
        result.Value.Experience.Pricing.Should().Be(source.Pricing.ToString());
        result.Value.Experience.PriceEur.Should().Be(source.PriceEur);
        result.Value.Experience.DurationMinutes.Should().Be(source.DurationMinutes);
        result.Value.Experience.Schedule.Should().Equal(
            new WeeklyTimeSlotResponse("Monday", new TimeOnly(9, 0), new TimeOnly(11, 0)),
            new WeeklyTimeSlotResponse("Wednesday", new TimeOnly(14, 0), new TimeOnly(16, 30)));
    }

    [Fact]
    [Trait("AC", "AC02")]
    public async Task US08_AC02_CopyHandler_WithValidOverridesAndOptionalClearing_AppliesChanges()
    {
        var itineraryStore = new FakeItineraryStore();
        var proposalStore = new FakeProposalStore();
        var sourceItinerary = CreateOpenItinerary("Abbeys", 2);
        var targetItinerary = CreateOpenItinerary("Hills", 2);
        itineraryStore.Items.AddRange([sourceItinerary, targetItinerary]);
        var source = CreatePaidProposal(sourceItinerary, sourceItinerary.Stops[0].Id, sourceItinerary.Stops[1].Id, ProposalStatus.Approved);
        proposalStore.Items.Add(source);

        var handler = CreateHandler(itineraryStore, proposalStore, "operator-1", "Operator", CopiedAt);
        var result = await handler.HandleAsync(
            source.Id,
            new CopyProposalRequest(
                targetItinerary.Id,
                targetItinerary.Stops[0].Id,
                targetItinerary.Stops[1].Id,
                Title: "Free Abbey Visit",
                Description: "Shortened free intro tour",
                Latitude: 44.1,
                Longitude: 12.9,
                Pricing: "Free",
                Schedule: [],
                ClearLocationLabel: true,
                ClearDurationMinutes: true),
            CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value.Experience.Title.Should().Be("Free Abbey Visit");
        result.Value.Experience.Description.Should().Be("Shortened free intro tour");
        result.Value.Experience.LocationLabel.Should().BeNull();
        result.Value.Experience.Latitude.Should().Be(44.1);
        result.Value.Experience.Longitude.Should().Be(12.9);
        result.Value.Experience.Pricing.Should().Be(nameof(ExperiencePricing.Free));
        result.Value.Experience.PriceEur.Should().Be(0m);
        result.Value.Experience.DurationMinutes.Should().BeNull();
        result.Value.Experience.Schedule.Should().BeEmpty();
    }

    [Fact]
    [Trait("AC", "AC02")]
    public async Task US08_AC02_CopyHandler_WithInvalidUS07Overrides_ReturnsValidationErrorsWithoutSaving()
    {
        var itineraryStore = new FakeItineraryStore();
        var proposalStore = new FakeProposalStore();
        var sourceItinerary = CreateOpenItinerary("Abbeys", 2);
        var targetItinerary = CreateOpenItinerary("Hills", 2);
        itineraryStore.Items.AddRange([sourceItinerary, targetItinerary]);
        var source = CreatePaidProposal(sourceItinerary, sourceItinerary.Stops[0].Id, sourceItinerary.Stops[1].Id, ProposalStatus.PendingApproval);
        proposalStore.Items.Add(source);

        var handler = CreateHandler(itineraryStore, proposalStore, "operator-1", "Operator", CopiedAt);
        var invalidFields = await handler.HandleAsync(
            source.Id,
            new CopyProposalRequest(
                targetItinerary.Id,
                targetItinerary.Stops[0].Id,
                targetItinerary.Stops[1].Id,
                Title: "   ",
                Description: "",
                Latitude: 91,
                Pricing: "Paid",
                PriceEur: -5,
                DurationMinutes: 0),
            CancellationToken.None);

        invalidFields.IsFailure.Should().BeTrue();
        invalidFields.Errors.Select(error => error.Code).Should().BeEquivalentTo(
            "proposal.title.required",
            "proposal.description.required",
            "proposal.latitude.out_of_range",
            "proposal.priceEur.invalid",
            "proposal.durationMinutes.invalid");

        var overlappingSchedule = await handler.HandleAsync(
            source.Id,
            new CopyProposalRequest(
                targetItinerary.Id,
                targetItinerary.Stops[0].Id,
                targetItinerary.Stops[1].Id,
                Schedule:
                [
                    new("Monday", new TimeOnly(9, 0), new TimeOnly(11, 0)),
                    new("Monday", new TimeOnly(10, 30), new TimeOnly(12, 0))
                ]),
            CancellationToken.None);

        overlappingSchedule.IsFailure.Should().BeTrue();
        overlappingSchedule.Errors.Should().ContainSingle(error => error.Code == "proposal.schedule.invalid");
        proposalStore.SaveCalls.Should().Be(0);
    }

    [Fact]
    [Trait("AC", "AC03")]
    public async Task US08_AC03_CopyHandler_ValidCopy_PersistsNewPendingProposalAndLeavesOriginalUnchanged()
    {
        var itineraryStore = new FakeItineraryStore();
        var proposalStore = new FakeProposalStore();
        var sourceItinerary = CreateOpenItinerary("Abbeys", 2);
        var targetItinerary = CreateOpenItinerary("Coast", 2);
        itineraryStore.Items.AddRange([sourceItinerary, targetItinerary]);
        var source = CreatePaidProposal(sourceItinerary, sourceItinerary.Stops[0].Id, sourceItinerary.Stops[1].Id, ProposalStatus.Approved);
        proposalStore.Items.Add(source);

        var handler = CreateHandler(itineraryStore, proposalStore, "operator-1", "Operator", CopiedAt);
        var result = await handler.HandleAsync(
            source.Id,
            new CopyProposalRequest(targetItinerary.Id, targetItinerary.Stops[0].Id, targetItinerary.Stops[1].Id, Title: "Coastal Tour"),
            CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value.Status.Should().Be(nameof(ProposalStatus.PendingApproval));
        result.Value.OperatorId.Should().Be("operator-1");
        result.Value.CreatedAtUtc.Should().Be(CopiedAt);
        result.Value.CopiedAtUtc.Should().Be(CopiedAt);
        result.Value.SourceProposalId.Should().Be(source.Id);

        source.Status.Should().Be(ProposalStatus.Approved);
        source.Title.Should().Be("Abbey Tasting");
        source.PriceEur.Should().Be(25m);
        source.UpdatedAtUtc.Should().Be(CreatedAt);
        source.SourceProposalId.Should().BeNull();
        source.CopiedAtUtc.Should().BeNull();
        proposalStore.Items.Should().HaveCount(2);
    }

    [Fact]
    [Trait("AC", "AC04")]
    public async Task US08_AC04_CopyHandler_SameSegmentAsSource_ReturnsConflictWithExplanatoryMessageWithoutSaving()
    {
        var itineraryStore = new FakeItineraryStore();
        var proposalStore = new FakeProposalStore();
        var itinerary = CreateOpenItinerary("Abbeys", 2);
        itineraryStore.Items.Add(itinerary);
        var source = CreatePaidProposal(itinerary, itinerary.Stops[0].Id, itinerary.Stops[1].Id, ProposalStatus.PendingApproval);
        proposalStore.Items.Add(source);

        var handler = CreateHandler(itineraryStore, proposalStore, "operator-1", "Operator", CopiedAt);
        var result = await handler.HandleAsync(
            source.Id,
            new CopyProposalRequest(itinerary.Id, itinerary.Stops[0].Id, itinerary.Stops[1].Id),
            CancellationToken.None);

        result.IsFailure.Should().BeTrue();
        result.Errors.Should().ContainSingle(error =>
            error.Type == ErrorType.Conflict &&
            error.Code == "proposal.copy.same_segment" &&
            error.Message.Contains("same segment", StringComparison.OrdinalIgnoreCase));
        proposalStore.SaveCalls.Should().Be(0);
        proposalStore.Items.Should().ContainSingle();
    }

    [Theory]
    [InlineData(null, "Operator", false, false, false, false, ErrorType.Unauthorized, "auth.unauthorized")]
    [InlineData("operator-1", null, false, false, false, false, ErrorType.Unauthorized, "auth.unauthorized")]
    [InlineData("operator-1", "Editor", false, false, false, false, ErrorType.Forbidden, "auth.forbidden")]
    [InlineData("other-operator", "Operator", false, false, false, false, ErrorType.Forbidden, "proposal.forbidden")]
    [InlineData("operator-1", "Operator", true, false, false, false, ErrorType.NotFound, "proposal.not_found")]
    [InlineData("operator-1", "Operator", false, true, false, false, ErrorType.NotFound, "itinerary.not_found")]
    [InlineData("operator-1", "Operator", false, false, true, false, ErrorType.Validation, "proposal.segment.invalid")]
    [InlineData("operator-1", "Operator", false, false, false, true, ErrorType.Conflict, "itinerary.participation_closed")]
    [Trait("AC", "AC05")]
    public async Task US08_AC05_CopyHandler_AuthOwnershipMissingSegmentOrClosedTarget_FailsWithoutSaving(
        string? operatorId,
        string? role,
        bool unknownSource,
        bool unknownTarget,
        bool nonexistentSegment,
        bool closedTarget,
        ErrorType expectedType,
        string expectedCode)
    {
        var itineraryStore = new FakeItineraryStore();
        var proposalStore = new FakeProposalStore();
        var sourceItinerary = CreateOpenItinerary("Abbeys", 2);
        var targetItinerary = closedTarget ? CreateClosedPublishedItinerary("Closed Route", 2) : CreateOpenItinerary("Target", 3);
        itineraryStore.Items.AddRange([sourceItinerary, targetItinerary]);
        var source = CreatePaidProposal(sourceItinerary, sourceItinerary.Stops[0].Id, sourceItinerary.Stops[1].Id, ProposalStatus.PendingApproval);
        proposalStore.Items.Add(source);

        var handler = CreateHandler(itineraryStore, proposalStore, operatorId, role, CopiedAt);
        var request = new CopyProposalRequest(
            unknownTarget ? Guid.NewGuid() : targetItinerary.Id,
            nonexistentSegment ? Guid.NewGuid() : targetItinerary.Stops[0].Id,
            targetItinerary.Stops[1].Id);

        var result = await handler.HandleAsync(
            unknownSource ? Guid.NewGuid() : source.Id,
            request,
            CancellationToken.None);

        result.IsFailure.Should().BeTrue();
        result.Errors.Should().ContainSingle(error => error.Type == expectedType && error.Code == expectedCode);
        proposalStore.SaveCalls.Should().Be(0);
        proposalStore.Items.Should().ContainSingle();
    }

    [Fact]
    [Trait("AC", "AC06")]
    public void US08_AC06_Copy_PreservesSourceLinkAndTimestampAndRemainsIndependentOnMutation()
    {
        var sourceItinerary = CreateOpenItinerary("Abbeys", 2);
        var targetItinerary = CreateOpenItinerary("Coast", 2);
        var source = CreatePaidProposal(sourceItinerary, sourceItinerary.Stops[0].Id, sourceItinerary.Stops[1].Id, ProposalStatus.Approved);

        var copy = source.CopyTo(
            targetItinerary,
            targetItinerary.Stops[0].Id,
            targetItinerary.Stops[1].Id,
            "operator-1",
            InheritedDetails(source),
            CopiedAt).Value;

        copy.SourceProposalId.Should().Be(source.Id);
        copy.CopiedAtUtc.Should().Be(CopiedAt);
        copy.Schedule.Should().NotBeSameAs(source.Schedule);
        copy.Schedule.Zip(source.Schedule)
            .Should().AllSatisfy(pair => ReferenceEquals(pair.First, pair.Second).Should().BeFalse());

        source.ChangePrice(ExperiencePricing.Paid, 40m, CopiedAt.AddMinutes(10)).IsSuccess.Should().BeTrue();
        copy.PriceEur.Should().Be(25m);
        copy.UpdatedAtUtc.Should().Be(CopiedAt);

        copy.ChangePrice(ExperiencePricing.Free, 0m, CopiedAt.AddMinutes(20)).IsSuccess.Should().BeTrue();
        source.Pricing.Should().Be(ExperiencePricing.Paid);
        source.PriceEur.Should().Be(40m);
        source.Status.Should().Be(ProposalStatus.PendingApproval);
        source.UpdatedAtUtc.Should().Be(CopiedAt.AddMinutes(10));
    }

    private static CopyProposalHandler CreateHandler(
        IItineraryStore itineraryStore,
        IProposalStore proposalStore,
        string? operatorId,
        string? role,
        DateTimeOffset now) =>
        new(itineraryStore, proposalStore, new FakeOperatorUser(operatorId, role), new FixedTimeProvider(now));

    private static Itinerary CreateOpenItinerary(string title, int stopCount)
    {
        var itinerary = CreateClosedPublishedItinerary(title, stopCount);
        itinerary.SetParticipationStatus(ParticipationStatus.Open, CreatedAt).IsSuccess.Should().BeTrue();
        return itinerary;
    }

    private static Itinerary CreateClosedPublishedItinerary(string title, int stopCount)
    {
        var itinerary = Itinerary.Create("editor-1", title, "Heritage", "Walking route", "Marche", "Walking", "2h", CreatedAt).Value;
        for (var i = 1; i <= stopCount; i++)
        {
            itinerary.AddStop($"Stop {i}", $"Description {i}", 43.0 + i * 0.1, 13.0 + i * 0.1, CreatedAt).IsSuccess.Should().BeTrue();
        }

        itinerary.Publish(CreatedAt).IsSuccess.Should().BeTrue();
        return itinerary;
    }

    private static ExperienceProposal CreatePaidProposal(
        Itinerary itinerary,
        Guid fromStopId,
        Guid toStopId,
        ProposalStatus status)
    {
        WeeklyTimeSlot[] schedule =
        [
            new(DayOfWeek.Monday, new TimeOnly(9, 0), new TimeOnly(11, 0)),
            new(DayOfWeek.Wednesday, new TimeOnly(14, 0), new TimeOnly(16, 30))
        ];
        var details = new ExperienceDetails(
            "Abbey Tasting",
            "Guided wine and local food tasting.",
            "Cloister garden",
            43.6011,
            13.3144,
            ExperiencePricing.Paid,
            25m,
            90,
            schedule);
        var proposal = ExperienceProposal.Create(itinerary, fromStopId, toStopId, "operator-1", details, CreatedAt).Value;
        if (status != ProposalStatus.PendingApproval)
        {
            var property = typeof(ExperienceProposal).GetProperty(
                nameof(ExperienceProposal.Status),
                BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
            property!.SetValue(proposal, status);
        }

        return proposal;
    }

    private static ExperienceDetails InheritedDetails(ExperienceProposal source) =>
        new(
            source.Title,
            source.Description,
            source.LocationLabel,
            source.Coordinates.Latitude,
            source.Coordinates.Longitude,
            source.Pricing,
            source.PriceEur,
            source.DurationMinutes,
            source.Schedule);

    private sealed class FakeOperatorUser(string? operatorId, string? role) : ICurrentUser
    {
        public string? EditorId => null;
        public string? OperatorId => operatorId;
        public string? Role => role;
        public bool IsAuthenticatedEditor => false;
    }

    private sealed class FakeProposalStore : IProposalStore
    {
        public List<ExperienceProposal> Items { get; } = [];
        public int SaveCalls { get; private set; }

        public Task<Result> AddWhileParticipationOpenAsync(ExperienceProposal proposal, CancellationToken cancellationToken)
        {
            SaveCalls++;
            Items.Add(proposal);
            return Task.FromResult(Result.Success());
        }

        public Task<ExperienceProposal?> FindAsync(Guid id, CancellationToken cancellationToken) =>
            Task.FromResult(Items.SingleOrDefault(x => x.Id == id));

        public Task<Result> SavePriceAsync(CancellationToken cancellationToken) =>
            Task.FromResult(Result.Success());
    }
}
