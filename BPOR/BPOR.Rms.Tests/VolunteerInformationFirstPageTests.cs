using System.Linq.Expressions;
using BPOR.Domain.Entities;
using BPOR.Domain.Enums;
using BPOR.Rms.Abstractions.Entities;
using BPOR.Rms.VolunteerInformation.Controllers;
using BPOR.Rms.VolunteerInformation.Data;
using BPOR.Rms.VolunteerInformation.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Routing;
using NSubstitute;

namespace BPOR.Rms.Tests;

public class VolunteerInformationFirstPageTests
{
    [Theory]
    [InlineData(StudyTypeKind.Study)]
    [InlineData(StudyTypeKind.Opportunity)]
    public async Task GetFirstPageUsesSavedStudyType(StudyTypeKind studyType)
    {
        var (controller, vipRepository, _) = CreateController(studyType);
        vipRepository.GetPage(1, Arg.Any<Expression<Func<VsiPage, VsiEditModel>>>(), Arg.Any<CancellationToken>())
            .Returns(new VsiEditModel { Description = "Existing description" });

        var result = await Execute(controller,
            () => controller.Section1_Step1(1, VipFlowMode.Create, CancellationToken.None));

        var model = Assert.IsType<VsiEditModel>(Assert.IsType<ViewResult>(result).Model);
        Assert.Equal(studyType, model.StudyKind);
        Assert.Equal("Existing description", model.Description);
    }

    [Theory]
    [InlineData(StudyTypeKind.Study, StudyTypeKind.Opportunity, "You must enter a description of your study.")]
    [InlineData(StudyTypeKind.Opportunity, StudyTypeKind.Study, "You must enter a description of your opportunity.")]
    public async Task InvalidPostUsesSavedTypeInsteadOfSubmittedType(
        StudyTypeKind studyType, StudyTypeKind submittedType, string expectedMessage)
    {
        var (controller, vipRepository, _) = CreateController(studyType);
        var submitted = new VsiEditModel { StudyKind = submittedType };

        var result = await Execute(controller, () => controller.Section1_Step1(submitted, CancellationToken.None));

        var model = Assert.IsType<VsiEditModel>(Assert.IsType<ViewResult>(result).Model);
        Assert.Equal(studyType, model.StudyKind);
        Assert.Equal(expectedMessage, controller.ModelState[nameof(VsiEditModel.Description)]!.Errors[0].ErrorMessage);
        await vipRepository.DidNotReceive().UpdateVsi(Arg.Any<int>(), Arg.Any<Action<VsiPage>>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task MissingStudyReturnsNotFoundWithoutExecutingAction()
    {
        var (controller, vipRepository, studyRepository) = CreateController(StudyTypeKind.Study);
        studyRepository.GetStudy(1, Arg.Any<CancellationToken>()).Returns((Study?)null);
        var executed = false;

        var result = await Execute(controller, () =>
        {
            executed = true;
            return Task.FromResult<IActionResult>(new OkResult());
        });

        Assert.IsType<NotFoundResult>(result);
        Assert.False(executed);
        await vipRepository.DidNotReceive().GetPage(1, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task MissingVipStillReturnsNotFound()
    {
        var (controller, vipRepository, _) = CreateController(StudyTypeKind.Study);
        vipRepository.GetPage(1, Arg.Any<CancellationToken>()).Returns((VsiPage?)null);
        var executed = false;

        var result = await Execute(controller, () =>
        {
            executed = true;
            return Task.FromResult<IActionResult>(new OkResult());
        });

        Assert.IsType<NotFoundResult>(result);
        Assert.False(executed);
    }

    [Fact]
    public async Task UnsupportedTypeThrowsOnFirstPage()
    {
        var (controller, vipRepository, _) = CreateController((StudyTypeKind)99);
        vipRepository.GetPage(1, Arg.Any<Expression<Func<VsiPage, VsiEditModel>>>(), Arg.Any<CancellationToken>())
            .Returns(new VsiEditModel());

        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => Execute(controller,
            () => controller.Section1_Step1(1, VipFlowMode.Create, CancellationToken.None)));
    }

    [Fact]
    public async Task UnsupportedTypeThrowsOnSubmission()
    {
        var (controller, _, _) = CreateController((StudyTypeKind)99);

        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => Execute(controller,
            () => controller.Section1_Step1(new VsiEditModel { Description = "Description" }, CancellationToken.None)));
    }

    [Theory]
    [InlineData(StudyTypeKind.Study, "You must enter a description of your study.")]
    [InlineData(StudyTypeKind.Opportunity, "You must enter a description of your opportunity.")]
    public async Task SummaryValidationUsesSavedType(StudyTypeKind studyType, string expectedMessage)
    {
        var (controller, _, _) = CreateController(studyType);

        var result = await Execute(controller, () => controller.Section4Postback(1, CancellationToken.None));

        var model = Assert.IsType<VsiEditModel>(Assert.IsType<ViewResult>(result).Model);
        Assert.Equal(studyType, model.StudyKind);
        Assert.Equal(expectedMessage, controller.ModelState[nameof(VsiEditModel.Description)]!.Errors[0].ErrorMessage);
    }

    private static (VolunteerInformationPageController Controller, IVipRepository VipRepository, IStudyRepository StudyRepository)
        CreateController(StudyTypeKind studyType)
    {
        var vipRepository = Substitute.For<IVipRepository>();
        vipRepository.GetPage(1, Arg.Any<CancellationToken>())
            .Returns(new VsiPage { StudyName = "Example" });
        var studyRepository = Substitute.For<IStudyRepository>();
        studyRepository.GetStudy(1, Arg.Any<CancellationToken>())
            .Returns(new Study { StudyTypeId = studyType });
        return (new VolunteerInformationPageController(vipRepository, studyRepository), vipRepository, studyRepository);
    }

    private static async Task<IActionResult> Execute(
        VolunteerInformationPageController controller, Func<Task<IActionResult>> action)
    {
        var routeData = new RouteData();
        routeData.Values["studyId"] = "1";
        var actionContext = new ActionContext(new DefaultHttpContext(), routeData, new ActionDescriptor());
        controller.ControllerContext = new ControllerContext(actionContext);
        var filters = new List<IFilterMetadata>();
        var executingContext = new ActionExecutingContext(actionContext, filters, new Dictionary<string, object?>(), controller);
        IActionResult? actionResult = null;

        await controller.OnActionExecutionAsync(executingContext, async () =>
        {
            actionResult = await action();
            return new ActionExecutedContext(actionContext, filters, controller) { Result = actionResult };
        });

        return executingContext.Result ?? actionResult!;
    }
}
