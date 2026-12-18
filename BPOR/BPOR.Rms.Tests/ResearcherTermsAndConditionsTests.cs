using BPOR.Rms.Controllers;
using BPOR.Rms.Models.Researcher;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;

namespace BPOR.Rms.Tests;

public class ResearcherTermsAndConditionsTests
{
    [Fact]
    public async Task BackFromStudyInformationKeepsTermsChecked()
    {
        var controller = new ResearcherController(null!, null!, NullLogger<ResearcherController>.Instance);
        var terms = new ResearcherTermsAndConditionsViewModel { AgreedToTermsAndConditions = true };

        var start = Assert.IsType<RedirectToActionResult>(controller.TermsAndConditions(terms));
        Assert.Equal(true, start.RouteValues!["AgreedToTermsAndConditions"]);

        var back = Assert.IsType<RedirectToActionResult>(await controller.SubmitStudy(
            new ResearcherStudyFormViewModel { AgreedToTermsAndConditions = true }, "Back"));
        Assert.Equal(nameof(ResearcherController.TermsAndConditions), back.ActionName);

        var page = Assert.IsType<ViewResult>(controller.TermsAndConditions(
            (bool)back.RouteValues!["AgreedToTermsAndConditions"]!));
        Assert.True(Assert.IsType<ResearcherTermsAndConditionsViewModel>(page.Model).AgreedToTermsAndConditions);
    }
}
