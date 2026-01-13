using ResignationAPI.Models;

namespace ResignationAPI.Services.Email
{
    public interface IEmailTemplateFactory
    {
        string BuildManagerApprovalEmail(ResignationRequest request, string approveUrl, string rejectUrl);
        string BuildHrApprovalEmail(ResignationRequest request, string approveUrl, string rejectUrl);
        string BuildEmployeeUpdateEmail(ResignationRequest request, string title, string message);
    }
}
