using BPOR.Domain.Entities;
using BPOR.Domain.Enums;
using BPOR.Rms.Controllers;
using BPOR.Rms.Models.Researcher;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;

namespace BPOR.Rms.Tests;

public class ResearcherBackNavigationTests
{
    [Theory]
    [InlineData(3, 2)]
    [InlineData(5, 4)]
    public async Task BackFromEmptyDetailsReturnsToPreviousQuestion(int step, int previousStep)
    {
        using var context = CreateContext();
        var controller = new ResearcherController(context, null!, NullLogger<ResearcherController>.Instance);
        var model = new ResearcherStudyFormViewModel
        {
            Step = step,
            PortfolioSubmissionStatus = SubmittedType.Yes,
            HasFunding = NihrFundingStatusType.Yes
        };

        var page = Assert.IsType<ViewResult>(await controller.SubmitStudy(model, "Back"));

        Assert.Equal(previousStep, Assert.IsType<ResearcherStudyFormViewModel>(page.Model).Step);
        Assert.True(controller.ModelState.IsValid);
    }

    [Theory]
    [InlineData(3)]
    [InlineData(5)]
    public async Task BackFromChangedDetailsRestoresUnconfirmedAnswer(int step)
    {
        using var context = CreateContext();
        var controller = new ResearcherController(context, null!, NullLogger<ResearcherController>.Instance);
        var model = new ResearcherStudyFormViewModel { Step = step, Completed = true, ShortName = "Original" };
        await controller.SubmitStudy(model, "");

        model.ShortName = "Edited";
        var page = Assert.IsType<ViewResult>(await controller.SubmitStudy(model, "Back"));
        var restored = Assert.IsType<ResearcherStudyFormViewModel>(page.Model);

        Assert.Equal(model.TotalSteps, restored.Step);
        Assert.Equal("Original", restored.ShortName);
    }

    private static ParticipantDbContext CreateContext() =>
        new(new DbContextOptionsBuilder<ParticipantDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString()).Options);
}


