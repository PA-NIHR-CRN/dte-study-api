using System.Linq.Expressions;
using BPOR.Domain.Entities;
using BPOR.Domain.Enums;
using BPOR.Rms.Abstractions.Entities;
using BPOR.Rms.VolunteerInformation.Controllers;
using BPOR.Rms.VolunteerInformation.Data;
using BPOR.Rms.VolunteerInformation.Models;
using Microsoft.AspNetCore.Mvc;
using NSubstitute;

namespace BPOR.Rms.Tests;

public class VolunteerInformationFirstPageTests
{
    [Theory]
    [InlineData(StudyTypeKind.Study, false)]
    [InlineData(StudyTypeKind.Opportunity, true)]
    public async Task GetFirstPageUsesSavedStudyType(StudyTypeKind studyType, bool isOpportunity)
    {
        var vipRepository = Substitute.For<IVipRepository>();
        vipRepository.GetPage(1, Arg.Any<Expression<Func<VsiPage, VsiEditModel>>>(), Arg.Any<CancellationToken>())
            .Returns(new VsiEditModel { Description = "Existing description" });
        var studyRepository = Substitute.For<IStudyRepository>();
        studyRepository.GetStudy(1, Arg.Any<CancellationToken>())
            .Returns(new Study { StudyTypeId = studyType });
        var controller = new VolunteerInformationPageController(vipRepository);

        var result = await controller.Section1_Step1(1, VipFlowMode.Create, studyRepository, CancellationToken.None);

        var model = Assert.IsType<VsiEditModel>(Assert.IsType<ViewResult>(result).Model);
        Assert.Equal(isOpportunity, model.IsOpportunity);
        Assert.Equal("Existing description", model.Description);
    }

    [Theory]
    [InlineData(StudyTypeKind.Study, false, "You must enter a description of your study.")]
    [InlineData(StudyTypeKind.Opportunity, true, "You must enter a description of your opportunity.")]
    public async Task InvalidPostUsesSavedTypeInsteadOfSubmittedType(
        StudyTypeKind studyType, bool isOpportunity, string expectedMessage)
    {
        var vipRepository = Substitute.For<IVipRepository>();
        var studyRepository = Substitute.For<IStudyRepository>();
        studyRepository.GetStudy(1, Arg.Any<CancellationToken>())
            .Returns(new Study { StudyTypeId = studyType });
        var controller = new VolunteerInformationPageController(vipRepository);
        controller.ViewBag.Context = new VsiEditContext { StudyId = 1 };
        var submitted = new VsiEditModel { IsOpportunity = !isOpportunity };

        var result = await controller.Section1_Step1(submitted, studyRepository, CancellationToken.None);

        var model = Assert.IsType<VsiEditModel>(Assert.IsType<ViewResult>(result).Model);
        Assert.Equal(isOpportunity, model.IsOpportunity);
        Assert.Equal(expectedMessage, controller.ModelState[nameof(VsiEditModel.Description)]!.Errors[0].ErrorMessage);
        await vipRepository.DidNotReceive().UpdateVsi(Arg.Any<int>(), Arg.Any<Action<VsiPage>>(), Arg.Any<CancellationToken>());
    }
}
